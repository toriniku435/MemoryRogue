using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 敵味方すべてのユニットから、カードで付いた効果をすべて消す（ブロックも。フォーマット）。
    /// 生まれつきの性質（IStatusEffect.IsTrait）は消えない。事情の分からない場面（敵が使う）では対象と使用者から消す。
    /// </summary>
    [SpecId("Format", "特殊/フォーマット")]
    public sealed class FormatCardEffect : CardEffectBase, IExecutionContextCardEffect
    {
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            Clear(user);
            if (target != user)
            {
                Clear(target);
            }
        }

        public void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context)
        {
            foreach (var unit in context.AllUnits)
            {
                Clear(unit);
            }
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
        }

        private void Clear(UnitStatusModel unit)
        {
            unit?.StatusEffects.Remove(effect => !effect.IsTrait);
        }
    }
}
