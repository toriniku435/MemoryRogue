using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘シーンの入口: 司令塔（IBattleFlow）に戦闘を始めさせて進行を回し、シーンを出るとき（Dispose）に止める。
    /// つなぐ順番も始める順番も司令塔が持ち、ここは窓口に触れない。どの司令塔かは BattleModuleFactory が選ぶ。
    /// </summary>
    public sealed class BattleSceneEntry : GameSceneEntryBase<BattleSceneTransitionData>, IDisposable
    {
        private readonly IBattleFlow _flow;
        private readonly IObjectResolver _resolver;
        private readonly CancellationTokenSource _loopCancellation = new CancellationTokenSource();

        // デバッグ機能はリリースビルドに無いので、型を引数に書かずにコンテナから引く
        public BattleSceneEntry(IBattleFlow flow, IObjectResolver resolver, SceneEntryContext context)
            : base(context)
        {
            _flow = flow;
            _resolver = resolver;
        }

        protected override async UniTask OnEnterAsync(CancellationToken token)
        {
            await _flow.InitializeAsync(token);
            _flow.StartAsync(_loopCancellation.Token).Forget();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _resolver.Resolve<BattleDebugCommands>();
#endif
        }

        public override void OnRevealed()
        {
        }

        public void Dispose()
        {
            _loopCancellation.Cancel();
            _loopCancellation.Dispose();
        }
    }
}
