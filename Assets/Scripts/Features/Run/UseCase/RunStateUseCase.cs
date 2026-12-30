using System;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ランの状態を書き換える決まり: 始まりの持ち物を配り、戦闘の結果・デッキ編集・買い物・ユニット強化を反映し、終わりに成績を出す。
    /// 保存も画面もシーンも知らない（それはマップの MapRunUseCase）ので、遊ばずにランを進めることもできる。
    /// </summary>
    public sealed class RunStateUseCase
    {
        private readonly RunState _run;
        private readonly RunBalance _balance;
        private readonly RunRuleModel _rule;
        private readonly Random _random;

        public RunStateUseCase(RunState run, RunBalance balance, RunRuleModel rule, Random random)
        {
            _run = run;
            _balance = balance;
            _rule = rule;
            _random = random;
        }

        // デッキが空のとき（ランの最初）だけ開ける。開けていなければ空を返す
        public CardData[] InitializeDeckIfNeeded()
        {
            if (!_run.Deck.IsEmpty) return new CardData[0];

            var firstBuild = _balance.OpenFirstBuild(_random);
            var owned = _balance.StartOwnedCards.Where(card => card != null).Concat(firstBuild).ToArray();
            _run.Deck.Initialize(AutoDeckBuilder.Build(owned, _balance.CreateAutoDeckRule()), owned);
            return firstBuild;
        }

        public void InitializeTokensAndUnitIfNeeded()
        {
            if (!_run.Token.IsInitialized)
            {
                _run.Token.Initialize(_balance.StartTokens);
            }
            if (!_run.Unit.IsInitialized)
            {
                _run.Unit.Initialize(_balance.StartMaxHp, _balance.StartMaxMemory);
            }
        }

        // result が null（戦闘から戻ってきたのでない）なら何もしない
        public StageOutcome ApplyBattleResult(BattleResult result)
        {
            if (result == null) return StageOutcome.None;

            // 戦闘中にカードで払ったトークンは、勝っても負けても戻らない
            _run.Token.Set(_run.Token.Tokens - result.TokensSpent);

            int stageIndex = _run.Progress.CurrentStageIndex;
            var stage = _rule.GetStage(stageIndex);

            // 最後のステージに勝ったら、先が無いので報酬も移動の演出も無く、エンディング / リザルトへ進む
            if (result.IsVictory && stage != null && _rule.IsCompleted(stageIndex + 1))
            {
                _run.Progress.AdvanceStage();
                return new StageOutcome(null, null, stage, completedNow: true);
            }

            var reward = stage != null ? GiveReward(stage, result) : null;
            if (result.IsVictory)
            {
                _run.Progress.AdvanceStage();
                return new StageOutcome(stageIndex, reward, stage, completedNow: false);
            }

            // チャレンジは負けたらリザルトへ進むので、バックアップブーストは数えない
            if (!_rule.EndsOnDefeat)
            {
                _run.Progress.RecordBackupBoost();
            }
            return new StageOutcome(null, reward, null, completedNow: false);
        }

        public void ApplyDeckSaved(CardData[][] decks, int activeIndex)
        {
            _run.Deck.SetDecks(decks, activeIndex);
        }

        // シングル購入は1種類あたりの上限をラン全体で数えるので、何を買ったかも残す
        public void ApplyShopPurchase(CardData[] purchased, CardData[] singles, int remainingTokens)
        {
            _run.Deck.AddOwnedCards(purchased);
            _run.Deck.AddPurchasedSingles(singles);
            _run.Token.Set(remainingTokens);
        }

        public void ApplyUnitUpgrade(int tokens, int maxHp, int maxMemory)
        {
            _run.Token.Set(tokens);
            _run.Unit.Set(maxHp, maxMemory);
        }

        // 残したトークンとバックアップブーストの回数で決まる
        public CampaignResult CalculateResult()
        {
            return CampaignResultCalculator.Calculate(
                _run.Token.Tokens,
                _run.Progress.BackupBoostCount,
                _balance.CreateScoreRule());
        }

        private StageReward GiveReward(StagePlan stage, BattleResult result)
        {
            var reward = stage.CreateReward(result.IsVictory);
            // マイニングの上乗せは、負けたときの支援には乗せない
            if (result.IsVictory)
            {
                reward = reward.WithTokenBonus(result.TokenBonusPercent);
            }
            _run.Token.Add(reward.Tokens);
            if (reward.Card != null)
            {
                _run.Deck.AddOwnedCards(new[] { reward.Card });
            }
            return reward;
        }
    }
}
