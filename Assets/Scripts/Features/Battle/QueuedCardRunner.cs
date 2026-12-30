using System;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 積んだカードを1つ実行する手順: 取り出す → 相手を決める → 知らせる → 当てる中身を決める → 当てる → 送り先へ。
    /// 持つのは順番だけで、各段の中身はユースケースのもの。いつ実行するかも知らない。
    /// </summary>
    public sealed class QueuedCardRunner
    {
        private readonly UnitStatusModel _player;
        private readonly BattleCardExecuteUseCase _executeUseCase;
        private readonly BattleTargetResolver _targets;
        private readonly CardEffectApplyUseCase _effectUseCase;

        // 使い手・カード・対象。効果を当てる前に飛ぶ
        public event Action<UnitStatusModel, CardData, UnitStatusModel> OnCardExecuting;

        public QueuedCardRunner(
            UnitStatusModel player,
            BattleCardExecuteUseCase executeUseCase,
            BattleTargetResolver targets,
            CardEffectApplyUseCase effectUseCase)
        {
            _player = player;
            _executeUseCase = executeUseCase;
            _targets = targets;
            _effectUseCase = effectUseCase;
        }

        // 実行待ちが空なら false
        public bool ExecuteNext()
        {
            var queued = _executeUseCase.Take();
            if (queued == null) return false;

            var target = _targets.Resolve(queued.Target);
            // Prepare より先: 預かった手札のパージの行が、使った行の下に並ぶ
            OnCardExecuting?.Invoke(_player, queued.Card, target);

            _executeUseCase.Prepare(queued);
            _executeUseCase.Finish(queued, ApplyRepeatedly(queued, target));
            return true;
        }

        // 最後に当てた相手を返す
        private UnitStatusModel ApplyRepeatedly(PlayerCardExecution queued, UnitStatusModel target)
        {
            var lastTarget = target;
            for (int i = 0; i < queued.ApplyCount; i++)
            {
                // 繰り返す間に倒れていれば、当てる側が狙い直す。リドゥは毎回前のカードの対象へ
                var aim = queued.RepeatsPrevious ? queued.PreviousTarget : lastTarget;
                lastTarget = _effectUseCase.ApplyPlayerCard(
                    queued.AppliedCard,
                    aim,
                    queued.HandCount,
                    queued.AppliedPurgeCount,
                    skipChainSteps: queued.RepeatsPrevious);
            }
            return lastTarget;
        }
    }
}
