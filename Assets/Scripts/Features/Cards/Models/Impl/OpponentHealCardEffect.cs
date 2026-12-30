using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 相手の HP を回復する。そのままでは敵を助けるだけだが、回復の反転が付いた相手にはダメージになる。
    /// 回復量を増やす効果は使用者側、反転は受ける側で効く。
    /// </summary>
    [SpecId("OpponentHeal", "回復/対象を回復")]
    public sealed class OpponentHealCardEffect : CardEffectBase
    {
        private readonly int _healAmount;

        public override bool TargetsOpponent => true;

        public OpponentHealCardEffect([SpecInt("回復量", Min = 0)] int healAmount)
        {
            _healAmount = healAmount;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            if (_healAmount <= 0) return;

            int heal = user.StatusEffects.CalculateDealtValue(DealtValueType.Heal, _healAmount);
            if (heal > 0)
            {
                target.ChangeHp(HpChangeType.Heal, heal);
            }
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["enemyHeal"] = _healAmount;
        }
    }
}
