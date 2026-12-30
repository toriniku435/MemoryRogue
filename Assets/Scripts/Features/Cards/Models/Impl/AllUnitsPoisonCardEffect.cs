using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 敵味方すべてのユニットにウイルスを感染させる（ゼロデイ）。強い代わりに使用者も削られる。
    /// プレイヤーが使うと生きているユニットすべてに付け、事情の分からない場面（敵が使う）では対象と使用者に付ける。
    /// </summary>
    [SpecId("AllUnitsPoison", "ウイルス/全ユニットに感染")]
    public sealed class AllUnitsPoisonCardEffect : PoisonCardEffectBase, IExecutionContextCardEffect
    {
        private readonly int _poison;

        // 誰かを選んで付けるのではないので、対象選びは自分側
        public override bool TargetsOpponent => false;

        public AllUnitsPoisonCardEffect([SpecInt("ウイルス量", Min = 0, Default = 8)] int poison)
        {
            _poison = poison;
        }

        protected override int CalculatePoisonAmount(UnitStatusModel user, UnitStatusModel target) => _poison;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            base.OnExecute(user, target);
            if (target != user)
            {
                base.OnExecute(user, user);
            }
        }

        public void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context)
        {
            foreach (var unit in context.AllUnits)
            {
                base.OnExecute(user, unit);
            }
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["allPoison"] = _poison;
        }
    }
}
