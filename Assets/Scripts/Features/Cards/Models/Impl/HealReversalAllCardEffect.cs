using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 敵味方すべてのユニットの回復を _turns ターンの間ダメージに反転する（カーネルパニック）。
    /// 相手側は実行する側が1体ずつ呼び、使用者にも付ける（呼ばれるたびに付くが、重ねがけは長い方を残すだけ）。
    /// </summary>
    [SpecId("HealReversalAll", "相手の状態/全体の回復反転")]
    public sealed class HealReversalAllCardEffect : OpponentStatusCardEffectBase
    {
        private readonly int _turns;

        public override bool TargetsAllOpponents => true;

        public HealReversalAllCardEffect([SpecInt("ターン数", Min = 1, Default = 1)] int turns)
        {
            _turns = turns;
        }

        protected override IStatusEffect CreateStatusEffect() => new HealReversalStatusEffect(_turns);

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            base.OnExecute(user, target);
            user.StatusEffects.Add(CreateStatusEffect());
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["panicTurns"] = _turns;
        }
    }
}
