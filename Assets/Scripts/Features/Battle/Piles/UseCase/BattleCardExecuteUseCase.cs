using System;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 積んだカードを1つずつ取り出し、何を何回当てるかを決め、当て終えたら行き先へ送る（預かった手札のパージ、エクスプロイトチェーン、マルチスレッド、リドゥ）。
    /// 効果を当てるのは CardEffectApplyUseCase で、間に挟んで呼ぶのは QueuedCardRunner。呼ばれる順は Take → Prepare → Finish
    /// </summary>
    public sealed class BattleCardExecuteUseCase
    {
        private readonly UnitStatusModel _player;
        private readonly BattleCardPilesModel _piles;
        private readonly BattleTokenModel _tokens;
        private readonly CardHistoryModel _history;

        // 捨て札以外へ行ったときだけ。預かっていた手札のパージや、成立したチェーンの段でも飛ぶ
        public event Action<CardData, CardDestination> OnCardDisposed;

        public bool IsDeckExhausted => _piles.IsExhausted;

        public BattleCardExecuteUseCase(
            UnitStatusModel player,
            BattleCardPilesModel piles,
            BattleTokenModel tokens,
            CardHistoryModel history)
        {
            _player = player;
            _piles = piles;
            _tokens = tokens;
            _history = history;
        }

        // 実行待ちが空なら null
        public PlayerCardExecution Take()
        {
            var queued = _piles.TakeNextQueuedCard();
            if (queued == null) return null;

            _player.BeginCardExecution();
            return new PlayerCardExecution(queued.Card, queued.Target, queued.PurgeCards);
        }

        // 使った知らせ（ログの行）より後に呼ぶ: 預かった手札のパージはその下に並ぶ
        public void Prepare(PlayerCardExecution execution)
        {
            PurgeSetAsideCards(execution);
            RestartChainIfFirstStep(execution.Card);
            // 当てるとチェーンの状態が消えるので、成立するかは当てる前に決める
            var (isChainStep, completesChain) = JudgeChain(execution.Card);
            int repeat = CalculateRepeat();
            PlanApply(execution, isChainStep, completesChain, repeat);
        }

        // lastTarget は最後に当てた相手（倒れて振り直していればその相手）。リドゥが繰り返す相手として覚える
        public void Finish(PlayerCardExecution execution, UnitStatusModel lastTarget)
        {
            RememberForRedo(execution, lastTarget);
            var destination = DecideDestination(execution);
            UpdateChain(execution);
            SendAway(execution.Card, destination);
            // 次のコマンドに効く効果（ループバック、マルチスレッド）は行き先を決め終えてから使い切る
            _player.EndCardExecution();
        }

        // マルチスレッドで繰り返しても1回だけ
        private void PurgeSetAsideCards(PlayerCardExecution execution)
        {
            foreach (var card in execution.PurgeCards)
            {
                _piles.Send(card, CardDestination.Purge);
                OnCardDisposed?.Invoke(card, CardDestination.Purge);
            }
        }

        private void RestartChainIfFirstStep(CardData card)
        {
            foreach (var effect in card.Effects)
            {
                if (effect is IChainCardEffect chain && chain.StartsChain)
                {
                    _history.ClearChain();
                }
            }
        }

        private (bool isStep, bool completes) JudgeChain(CardData card)
        {
            bool isStep = false;
            bool completes = false;
            foreach (var effect in card.Effects)
            {
                if (!(effect is IChainCardEffect chain)) continue;
                isStep = true;
                if (chain.CompletesChain(_player))
                {
                    completes = true;
                }
            }
            return (isStep, completes);
        }

        private int CalculateRepeat()
        {
            return Math.Max(1, _player.StatusEffects.CalculateLimit(StatLimitType.CardRepeat, 1));
        }

        // リドゥは前のコマンドに差し替え、繰り返す回数ぶんのトークンをここで払う
        private void PlanApply(PlayerCardExecution execution, bool isChainStep, bool completesChain, int repeat)
        {
            if (execution.RepeatsPrevious)
            {
                execution.SetPlan(
                    _history.PreviousCard,
                    _history.PreviousTarget,
                    _history.PreviousPurgedCount,
                    PayForRedo(repeat),
                    _piles.HandCount,
                    isChainStep,
                    completesChain);
                return;
            }
            execution.SetPlan(
                execution.Card,
                null,
                execution.PurgeCards.Count,
                repeat,
                _piles.HandCount,
                isChainStep,
                completesChain);
        }

        private void RememberForRedo(PlayerCardExecution execution, UnitStatusModel lastTarget)
        {
            if (execution.RepeatsPrevious) return;
            _history.RememberPrevious(execution.Card, lastTarget, execution.PurgeCards.Count);
        }

        // ループバック・マルチスレッドで変わる。チェーンが成立したら必ずパージ
        private CardDestination DecideDestination(PlayerCardExecution execution)
        {
            var card = execution.Card;
            var destination = _player.StatusEffects.CalculateCardDestination(
                card.PurgeOnUse ? CardDestination.Purge : CardDestination.Discard);
            return execution.CompletesChain ? CardDestination.Purge : destination;
        }

        // 成立したら前の段もパージ、途中の段なら覚えて次を待つ
        private void UpdateChain(PlayerCardExecution execution)
        {
            if (execution.CompletesChain)
            {
                PurgeChainCards();
                return;
            }
            if (execution.IsChainStep)
            {
                _history.AddChainStep(execution.Card);
            }
        }

        private void SendAway(CardData card, CardDestination destination)
        {
            _piles.Send(card, destination);
            if (destination != CardDestination.Discard)
            {
                OnCardDisposed?.Invoke(card, destination);
            }
        }

        private void PurgeChainCards()
        {
            foreach (var card in _history.ChainCards)
            {
                if (!_piles.PurgeFromDiscardOrReturning(card)) continue;
                OnCardDisposed?.Invoke(card, CardDestination.Purge);
            }
            _history.ClearChain();
        }

        // トークンは繰り返すたびに払い、払えなくなった回からは不発。払える回数を返す
        private int PayForRedo(int repeat)
        {
            var previous = _history.PreviousCard;
            if (previous == null) return 0;

            int tokenCost = previous.TokenCost;
            for (int i = 0; i < repeat; i++)
            {
                if (!_tokens.CanPay(tokenCost)) return i;

                _tokens.Pay(tokenCost);
            }
            return repeat;
        }
    }
}
