using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 使用者の今のブロックと同じだけのダメージ（リフレクション）。撃ったあと、ブロックは半分（切り捨て）になる。
    /// ブロックは持ち越されるので、減らさないと溜めて撃ち続けるだけでボスにも勝ててしまう。
    /// </summary>
    [SpecId("BlockStrike", "攻撃/ブロック量で攻撃")]
    public sealed class BlockStrikeCardEffect : AttackCardEffectBase
    {
        protected override int CalculateDamage(
            UnitStatusModel user,
            UnitStatusModel target) => user.StatusEffects.BlockValue;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            int block = user.StatusEffects.BlockValue;
            DealDamage(user, target, block);
            user.StatusEffects.SpendBlock(block - block / 2);
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
        }
    }
}
