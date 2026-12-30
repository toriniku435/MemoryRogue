using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// プレイヤーがターン中に実行リストを組む操作（カードを使えるか確かめる、対象の決まったカードを積む、パージする手札を選ぶ、戻す、並べ替える、実行を求める）。
    /// 確かめることと積むことは、断る理由の判定と積むときの支払いを共有するので1つにまとめてある。どこへ向けるかも、断る理由をどう見せるかも決めない。
    /// </summary>
    public sealed class BattleCardQueueUseCase
    {
        private readonly UnitStatusModel _player;
        private readonly BattleCardPilesModel _piles;
        private readonly CardSelectionModel _selectionModel;
        private readonly BattleTokenModel _tokens;

        public BattleCardQueueUseCase(UnitStatusModel player, BattleCardPilesModel piles, BattleTokenModel tokens)
        {
            _player = player;
            _piles = piles;
            _selectionModel = piles.Selection;
            _tokens = tokens;
        }

        public CardQueueRefusal GetRefusal(CardData cardData)
        {
            if (_piles.ExecutionQueue.IsFull) return CardQueueRefusal.QueueFull;
            if (!CanAfford(cardData)) return CardQueueRefusal.NotEnoughMemory;
            if (!_tokens.CanPay(cardData.TokenCost)) return CardQueueRefusal.NotEnoughTokens;
            if (cardData.HandPurgeCount > 0 && _piles.HandCount <= 1) return CardQueueRefusal.NoHandCardToPurge;
            return CardQueueRefusal.None;
        }

        public bool CanSelectCard(CardData cardData)
        {
            return GetRefusal(cardData) == CardQueueRefusal.None;
        }

        // 積んだ時点でスタミナを払うので、今払えるかを見るだけで積み上がった分も込みの判定になる
        public bool CanAfford(CardData cardData)
        {
            return _player.Stamina.CurrentValue >= cardData.Cost;
        }

        // 使えるかは GetRefusal で、向けられる相手かは BattleTargetResolver で確かめてある。パージするカードは、ここから手札の選択に入る。
        // 同じカードが手札に複数あると CardData では押された1枚を区別できないので、どの1枚かは handIndex で受け取る
        public bool Queue(CardData cardData, int handIndex, UnitStatusModel target)
        {
            if (cardData == null || target == null) return false;

            if (cardData.HandPurgeCount > 0)
            {
                _selectionModel.BeginPurgeChoice(cardData, target, cardData.HandPurgeCount, handIndex);
                return true;
            }

            return AddCommand(cardData, target, null, handIndex, null);
        }

        // purgeHandIndices は purgeCards と同じ並びの手札の位置。無ければ先頭から抜く
        public bool ConfirmPurgeChoice(IReadOnlyList<CardData> purgeCards, IReadOnlyList<int> purgeHandIndices = null)
        {
            var choice = _selectionModel.PurgeChoice.CurrentValue;
            if (choice == null || purgeCards == null) return false;
            if (purgeCards.Count < 1 || purgeCards.Count > choice.Capacity) return false;
            var cardData = choice.Card;

            // 同じカードが複数あり得るので、数で確かめる（積むカード自身の1枚は先に取っておく）
            var available = new List<CardData>(_piles.HandCards);
            if (!available.Remove(cardData)) return false;
            foreach (var card in purgeCards)
            {
                if (!available.Remove(card)) return false;
            }

            var target = choice.Target;
            int handIndex = _selectionModel.PendingHandIndex;
            _selectionModel.Clear();
            return AddCommand(cardData, target, purgeCards, handIndex, purgeHandIndices);
        }

        public void CancelPurgeChoice()
        {
            _selectionModel.Clear();
        }

        public void ReturnQueuedCardToHand(int index)
        {
            var queued = _piles.ReturnToHand(index);
            if (queued == null) return;

            // 消費と対になる返却なので Gain 扱い（消費に割り込む効果ができたら、返却の扱いもそこで考えること）
            _player.ChangeStamina(StaminaChangeType.Gain, queued.Card.Cost);
            _tokens.Refund(queued.Card.TokenCost);
        }

        public void SwapQueuedCards(int index, int otherIndex)
        {
            _piles.ExecutionQueue.Swap(index, otherIndex);
        }

        // 1枚ずつの間合いは画面が持つので、ここは実行を求めるだけ
        public void RequestExecute()
        {
            _selectionModel.Clear();
            _piles.ExecutionQueue.RequestExecute();
        }

        // 積めたときだけ払い、メモリーと同じくトークンも積んだ時点で払う
        private bool AddCommand(
            CardData cardData,
            UnitStatusModel target,
            IReadOnlyList<CardData> purgeCards,
            int handIndex,
            IReadOnlyList<int> purgeHandIndices)
        {
            var copy = purgeCards != null ? new List<CardData>(purgeCards) : null;
            var removals = new List<(CardData Card, int Index)> { (cardData, handIndex) };
            if (copy != null)
            {
                for (int i = 0; i < copy.Count; i++)
                {
                    int index = purgeHandIndices != null && i < purgeHandIndices.Count ? purgeHandIndices[i] : -1;
                    removals.Add((copy[i], index));
                }
            }
            if (!_piles.TryQueue(new QueuedCard(cardData, target, copy), removals)) return false;

            _player.ChangeStamina(StaminaChangeType.Consume, -cardData.Cost);
            _tokens.Pay(cardData.TokenCost);
            return true;
        }
    }
}
