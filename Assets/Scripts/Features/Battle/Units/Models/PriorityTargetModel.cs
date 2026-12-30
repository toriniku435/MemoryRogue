using System;
using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// カードをクリックしただけで使うときに狙う敵（優先ターゲット）を持つ。
    /// 選んでいない、または選んだ敵が倒れたときは、生きている中で一番手前の敵になる。
    /// </summary>
    public sealed class PriorityTargetModel
    {
        private readonly Func<IReadOnlyList<UnitStatusModel>> _getLivingOpponents;

        // 倒れていても覚えておくので、今狙う敵（Current）とは限らない
        private readonly ReactiveProperty<UnitStatusModel> _chosen = new ReactiveProperty<UnitStatusModel>();
        public ReadOnlyReactiveProperty<UnitStatusModel> Chosen => _chosen;

        // 生きている敵がいなければ null
        public UnitStatusModel Current
        {
            get
            {
                var living = _getLivingOpponents?.Invoke();
                if (living == null || living.Count == 0) return null;
                var chosen = _chosen.Value;
                return chosen != null && Contains(living, chosen) ? chosen : living[0];
            }
        }

        public int LivingCount => _getLivingOpponents?.Invoke()?.Count ?? 0;

        public PriorityTargetModel(Func<IReadOnlyList<UnitStatusModel>> getLivingOpponents)
        {
            _getLivingOpponents = getLivingOpponents;
        }

        // 敵でない・倒れている・すでに優先ターゲットなら何もせず false
        public bool Select(UnitStatusModel unit)
        {
            if (unit == null) return false;
            var living = _getLivingOpponents?.Invoke();
            if (living == null || !Contains(living, unit) || unit == Current) return false;

            _chosen.Value = unit;
            return true;
        }

        private bool Contains(IReadOnlyList<UnitStatusModel> units, UnitStatusModel unit)
        {
            for (int i = 0; i < units.Count; i++)
            {
                if (units[i] == unit) return true;
            }
            return false;
        }
    }
}
