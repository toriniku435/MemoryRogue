using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.Logging;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;

namespace ToriStudio.MemoryRogue.MapScene.RunRule
{
    /// <summary>
    /// マップから出ていくこと: 戦闘へ送り出す、踏破してエンディング / リザルトへ進む、中断してタイトルへ戻る。
    /// 戦闘から戻るデータの作り方も持つ。ランの状態の書き換えは MapRunUseCase に任せる。
    /// </summary>
    public sealed class MapStageTransitionUseCase
    {
        private readonly LocalDataFacade _localData;
        private readonly ISceneNavigator _sceneNavigator;
        private readonly RunRuleModel _rule;
        private readonly RunStateUseCase _stateUseCase;
        private readonly MapRunUseCase _runUseCase;

        // 戻り先のデータの作り方は戦闘のシーンで呼ばれるので static（このマップのオブジェクトは掴まない）
        public static Func<BattleResult, SceneTransitionData> ReturnToMap { get; } = result => new MapSceneTransitionData(result);

        // 結果は使わず、チュートリアルはそこで終わる
        public static Func<BattleResult, SceneTransitionData> ReturnFromPracticeBattle { get; } =
            result => new MapSceneTransitionData(result, MapTutorialEntry.AfterPracticeBattle);

        private RunState Run => _localData.Run();

        public MapStageTransitionUseCase(
            LocalDataFacade localData,
            ISceneNavigator sceneNavigator,
            RunRuleModel rule,
            RunStateUseCase stateUseCase,
            MapRunUseCase runUseCase)
        {
            _localData = localData;
            _sceneNavigator = sceneNavigator;
            _rule = rule;
            _stateUseCase = stateUseCase;
            _runUseCase = runUseCase;
        }

        public void StartStage()
        {
            var stage = _rule.GetStage(Run.Progress.CurrentStageIndex);
            if (stage == null)
            {
                MessageUseCase.ShowMessage(LocalizationHelper.GetUiText(UiTextKey.AllStagesCleared));
                return;
            }

            // 戻り先のデータの作り方を渡すので、戦闘側はマップの存在を知らないまま結果を返せる
            var createReturnData = _rule.EndsOnDefeat ? CreateReturnToMapOrEndChallenge(_localData) : ReturnToMap;
            var parameter = new BattleSceneTransitionData(
                Run.Unit.CreateStatus(),
                Run.Deck.Deck,
                stage.Enemies,
                createReturnData,
                enemyStrength: stage.Strength,
                tokens: Run.Token.Tokens,
                bgm: stage.Bgm);

            // タイトルのエネミーコレクションに出す
            _localData.ClearRecords().RecordDiscoveredEnemies(stage.Enemies);
            _sceneNavigator.LoadScene(parameter);
        }

        // 成績はここで確定させ、エンディング → リザルトへ同じ結果を渡していく（どちらも計算はしない）
        public void CompleteCampaign()
        {
            if (!_rule.HasStory)
            {
                _sceneNavigator.LoadScene(FinishChallenge(_localData, cleared: true));
                return;
            }

            var result = _stateUseCase.CalculateResult();
            GameLog.Info($"--- キャンペーン踏破: スコア{result.Score}（トークン{result.RemainingTokens} / バックアップ{result.BackupBoostCount}回）ランク{result.Rank} ルート{result.Route} ---");
            LoadEnding(result);
        }

        public void LoadEnding(CampaignResult result)
        {
            _localData.ClearRecords().RecordClear(result, Run.Progress.EpisodeIndex, Run.Deck.OwnedCards);
            _localData.Runs().Delete(RunMode.Campaign);
            _sceneNavigator.LoadScene(new EndingSceneTransitionData(result));
        }

        public void Suspend()
        {
            _runUseCase.SaveIfAllowed();
            GameLog.Info("--- 中断してタイトルへ戻る ---");
            _sceneNavigator.LoadScene(new TitleSceneTransitionData());
        }

        // 掴んでよいのは、シーンをまたいで残る LocalDataFacade だけ
        private static Func<BattleResult, SceneTransitionData> CreateReturnToMapOrEndChallenge(LocalDataFacade localData)
        {
            return result => result.IsVictory ? new MapSceneTransitionData(result) : FinishChallenge(
                localData,
                cleared: false);
        }

        // 負けたときは戦闘のシーンで呼ばれるので static
        private static ChallengeResultTransitionData FinishChallenge(LocalDataFacade localData, bool cleared)
        {
            var run = localData.Run();
            var challenge = run.RunMode.Challenge;
            int reachedLayer = run.ReachedLayer(cleared);
            int previousBest = localData.ClearRecords().RecordChallenge(
                challenge,
                reachedLayer,
                cleared,
                run.Deck.OwnedCards);
            localData.Runs().Delete(RunMode.Challenge);
            GameLog.Info($"--- チャレンジ {challenge} 終了: {reachedLayer}階層{(cleared ? "（踏破）" : "")}（これまでの最高 {previousBest}階層）---");
            return new ChallengeResultTransitionData(challenge, reachedLayer, cleared, previousBest);
        }
    }
}
