using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Match
{
    /// <summary>
    /// 対戦（Match）の窓口を作るのに要るもの。BattleMatchFacade のコンストラクタに渡す。
    /// Match はほかのモジュールに頼まないので Connections は無く、判断に要る事実は司令塔（Scope の BattleFlow）が渡す。
    /// </summary>
    public sealed class BattleMatchContext
    {
        public ISceneNavigator SceneNavigator { get; }
        // null（単体で再生した）なら、この画面に留まる
        public Func<BattleResult, SceneTransitionData> CreateReturnData { get; }

        public BattleMatchContext(ISceneNavigator sceneNavigator, Func<BattleResult, SceneTransitionData> createReturnData)
        {
            SceneNavigator = sceneNavigator;
            CreateReturnData = createReturnData;
        }
    }
}
