using UnityEngine;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// バトルログに書く「誰か」の札。書き起こす側（Scope の BattleLogRecorder）がユニットごとに1つ作り、
    /// 文章にする側（Monitor）はこれだけで名前とアイコンを出せるので、ユニットの並びを知らなくてよい。
    /// </summary>
    public sealed class BattleLogUnit
    {
        public UnitStatusModel Status { get; }
        public bool IsPlayer { get; }
        // 敵だけ。名前を引く
        public EnemyData Enemy { get; }
        // 同じ敵が2体以上いるときに、手前から A・B… を付けて見分ける。ほかは空
        public string Suffix { get; }
        public Sprite Icon { get; }

        public BattleLogUnit(UnitStatusModel status, bool isPlayer, EnemyData enemy, string suffix, Sprite icon)
        {
            Status = status;
            IsPlayer = isPlayer;
            Enemy = enemy;
            Suffix = suffix;
            Icon = icon;
        }
    }
}
