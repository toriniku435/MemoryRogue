using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// ブロックの効果の基底。素のブロック量を使用者の強化などを通して、使用者自身に付ける。
    /// </summary>
    public abstract class BlockCardEffectBase : CardEffectBase
    {
        public override bool TargetsOpponent => false;

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            GainBlock(user, CalculateBlockAmount(user, target));
        }

        // 実行時の事情で量が決まる効果もここを通す
        protected void GainBlock(UnitStatusModel user, int baseBlockAmount)
        {
            if (baseBlockAmount <= 0) return;

            var blockAmount = user.StatusEffects.CalculateDealtValue(DealtValueType.Block, baseBlockAmount);
            if (blockAmount > 0)
            {
                user.StatusEffects.Add(new BlockStatusEffect(blockAmount));
            }
        }

        protected abstract int CalculateBlockAmount(UnitStatusModel user, UnitStatusModel target);
    }
}