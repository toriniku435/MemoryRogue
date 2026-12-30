using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Logging;
using ToriStudio.MemoryRogue.Foundation.Message;
using ToriStudio.MemoryRogue.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.BattleScene.Match
{
    /// <summary>
    /// 決着を知らせ、戦闘の結果（BattleResult）を戻り先のシーンへ渡す。どこへ戻るかは遷移元が CreateReturnData で決める。
    /// 戻り先が無い（単体で再生した）なら、この画面に留まる。結果を読ませる間合いは司令塔（Scope の BattleFlow）が取る。
    /// </summary>
    public sealed class BattleFinishUseCase
    {
        private readonly BattleRunUseCase _run;
        private readonly ISceneNavigator _sceneNavigator;
        private readonly Func<BattleResult, SceneTransitionData> _createReturnData;

        public BattleFinishUseCase(BattleRunUseCase run, BattleMatchContext context)
        {
            _run = run;
            _sceneNavigator = context.SceneNavigator;
            _createReturnData = context.CreateReturnData;
        }

        // 勝敗は戦闘の決まりで決まっていて、ここで足すのは、あきらめたら負けということだけ。
        // トークンの上乗せが勝ったときだけ効くかは受け取る側が決める
        public BattleResult Decide(bool isVictory, bool isDeckExhausted, int tokenBonusPercent, int tokensSpent)
        {
            isVictory = isVictory && !_run.IsSurrendered;
            MessageUseCase.ShowMessage(LocalizationHelper.GetUiText(ResultTextKey(isVictory, isDeckExhausted)));
            return new BattleResult(isVictory, tokenBonusPercent, tokensSpent);
        }

        public void Leave(BattleResult result)
        {
            if (_createReturnData == null)
            {
                GameLog.Info("--- 戻り先が指定されていないため、この画面に留まります ---");
                return;
            }
            _sceneNavigator.LoadScene(_createReturnData.Invoke(result));
        }

        // 練習の戦闘をスキップしたら負けとして戻る（マップは練習の結果を使わない）
        public void LeaveTutorialBattle()
        {
            Leave(new BattleResult(false));
        }

        private UiTextKey ResultTextKey(bool isVictory, bool isDeckExhausted)
        {
            if (isVictory) return UiTextKey.BattleVictory;
            if (_run.IsSurrendered) return UiTextKey.BattleDefeatSurrendered;
            if (isDeckExhausted) return UiTextKey.BattleDefeatDeckExhausted;
            return UiTextKey.BattleDefeat;
        }
    }
}
