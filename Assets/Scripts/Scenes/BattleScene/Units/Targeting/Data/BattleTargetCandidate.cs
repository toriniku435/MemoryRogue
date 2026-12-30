using UnityEngine;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 対象の候補一覧に並べうるユニット1体（状態と立ち絵）。今選べるかは、その都度判定に聞く。
    /// </summary>
    public sealed class BattleTargetCandidate
    {
        public UnitStatusModel Status { get; }
        public Sprite Portrait { get; }

        public BattleTargetCandidate(UnitStatusModel status, Sprite portrait)
        {
            Status = status;
            Portrait = portrait;
        }
    }
}
