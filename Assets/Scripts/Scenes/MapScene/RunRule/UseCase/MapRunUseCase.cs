using System;
using System.Linq;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップでランの状態を書き換え、節目で保存する。書き換えの決まりは RunStateUseCase が持ち、ここは保存と記録（ログ）を受け持つ。
    /// 画面は持たない（何を見せるかは StageOutcome などで返す）。
    /// </summary>
    public sealed class MapRunUseCase
    {
        private readonly LocalDataFacade _localData;
        private readonly RunRuleModel _rule;
        private readonly RunStateUseCase _stateUseCase;
        private readonly Func<bool> _isInMapWalkthrough;

        private RunState Run => _localData.Run();

        // チュートリアルは次も最初から。踏破後はクリア記録を書いて進捗を消すので、その前に終了したら最終ステージの前から再開できるように
        private bool CanSave => !_isInMapWalkthrough.Invoke() && !_rule.IsCompleted(Run.Progress.CurrentStageIndex);

        public MapRunUseCase(
            LocalDataFacade localData,
            RunRuleModel rule,
            RunStateUseCase stateUseCase,
            Func<bool> isInMapWalkthrough)
        {
            _localData = localData;
            _rule = rule;
            _stateUseCase = stateUseCase;
            _isInMapWalkthrough = isInMapWalkthrough;
        }

        // デッキが空のとき（ランの最初）だけ開ける。開けていなければ空を返す
        public CardData[] InitializeDeckIfNeeded()
        {
            var firstBuild = _stateUseCase.InitializeDeckIfNeeded();
            if (firstBuild.Length > 0)
            {
                GameLog.Info($"--- ファーストビルド: {firstBuild.Length}個 → デッキ{Run.Deck.Deck.Length}枚 / 所持{Run.Deck.OwnedCards.Length}枚で開始 ---");
            }
            return firstBuild;
        }

        public void InitializeTokensAndUnitIfNeeded()
        {
            _stateUseCase.InitializeTokensAndUnitIfNeeded();
        }

        // result が null（戦闘から戻ってきたのでない）なら何もしない
        public StageOutcome ApplyBattleResult(BattleResult result)
        {
            var outcome = _stateUseCase.ApplyBattleResult(result);
            if (result != null)
            {
                GameLog.Info($"--- {Describe(outcome, result)}（{Run.Progress.CurrentStageIndex + 1}マス目 / トークン{Run.Token.Tokens} / バックアップブースト{Run.Progress.BackupBoostCount}回）---");
            }
            return outcome;
        }

        public void ApplyDeckSaved(CardData[][] decks, int activeIndex)
        {
            _stateUseCase.ApplyDeckSaved(decks, activeIndex);
            GameLog.Info($"--- デッキを更新（アクティブはデッキ{activeIndex + 1:00}、{Run.Deck.Deck.Length}枚）---");
            SaveIfAllowed();
        }

        public void ApplyShopPurchase(CardData[] purchased, CardData[] singles, int remainingTokens)
        {
            _stateUseCase.ApplyShopPurchase(purchased, singles, remainingTokens);
            GameLog.Info($"--- {purchased.Length}個購入: {string.Join(", ", purchased.Select(card => card.Id))}（所持{Run.Deck.OwnedCards.Length}個 / 残りトークン{remainingTokens}）---");
            SaveIfAllowed();
        }

        public void ApplyUnitUpgrade(int tokens, int maxHp, int maxMemory)
        {
            _stateUseCase.ApplyUnitUpgrade(tokens, maxHp, maxMemory);
            GameLog.Info($"--- ユニット強化: HP{maxHp} / メモリー{maxMemory}（残りトークン{tokens}）---");
            SaveIfAllowed();
        }

        public void SaveIfAllowed()
        {
            if (CanSave)
            {
                SaveProgress();
            }
        }

        private void SaveProgress()
        {
            _localData.Runs().SaveCurrent(_rule.SavedStageCount);
            _localData.ClearRecords().RecordDiscoveredCards(Run.Deck.OwnedCards);
            GameLog.Info("--- 進捗を保存 ---");
        }

        private string Describe(StageOutcome outcome, BattleResult result)
        {
            if (outcome.CompletedNow) return "最後のステージに勝利（報酬は無し）";

            string card = outcome.Reward?.Card != null ? $" / カード {outcome.Reward.Card.Id}" : "";
            return $"{(result.IsVictory ? "勝利、報酬" : "敗北、支援")}: トークン+{outcome.Reward?.Tokens ?? 0}{card} / 戦闘で払った分 -{result.TokensSpent}";
        }
    }
}
