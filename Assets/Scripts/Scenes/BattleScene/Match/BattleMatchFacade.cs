using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Match
{
    /// <summary>
    /// 対戦（Match）の窓口。決着までを打ち切れる形で走らせることと、結果の知らせ・戻り先への受け渡しを持つ。
    /// いつ決着し、どちらが勝ったかは戦闘の決まり（BattleProgress）で、司令塔（Scope の BattleFlow）が渡す。
    /// </summary>
    public sealed class BattleMatchFacade
    {
        private readonly BattleRunUseCase _runUseCase = new BattleRunUseCase();
        private readonly BattleFinishUseCase _finishUseCase;

        public bool IsDecided => _runUseCase.IsDecided;

        public BattleMatchFacade(BattleMatchContext context)
        {
            _finishUseCase = new BattleFinishUseCase(_runUseCase, context);
        }

        // 打ち切られたら true
        public UniTask<bool> RunAbortableAsync(Func<CancellationToken, UniTask> runTurns, CancellationToken ct)
        {
            return _runUseCase.RunAsync(runTurns, ct);
        }

        public BattleResult Decide(bool isVictory, bool isDeckExhausted, int tokenBonusPercent, int tokensSpent)
        {
            return _finishUseCase.Decide(isVictory, isDeckExhausted, tokenBonusPercent, tokensSpent);
        }

        public void Leave(BattleResult result) => _finishUseCase.Leave(result);

        public void Surrender() => _runUseCase.Surrender();

        public void LeaveTutorialBattle() => _finishUseCase.LeaveTutorialBattle();

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // 負ける側の HP は呼ぶ側が先に 0 にしておく。以降は通常の決着と同じ流れになる
        public void DebugAbort() => _runUseCase.Abort();
#endif
    }
}
