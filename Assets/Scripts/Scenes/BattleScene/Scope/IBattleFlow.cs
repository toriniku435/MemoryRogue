using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘の進め方の差し替え口。入口（BattleSceneEntry）は戦闘を始めさせて回させるだけで、どう進めるかは知らない。
    /// ふつうの戦闘とその変種（節目のフックを上書きする TutorialBattleFlow など）は BattleFlow、進め方そのものが違う戦闘はこれを別に実装する。
    /// </summary>
    public interface IBattleFlow : IDisposable
    {
        UniTask InitializeAsync(CancellationToken token);

        UniTaskVoid StartAsync(CancellationToken ct);
    }
}
