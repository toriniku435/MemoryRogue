using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 味方1体（使用者自身を含む）の target を回復する。敵が使うときは一番弱っている味方が target になる（ChoosesAlly）。
    /// プレイヤーには味方がいないので、使えば自分を選ぶことになる。
    /// </summary>
    [SpecId("AllyHeal", "回復/味方を回復（敵用）")]
    public sealed class AllyHealCardEffect : CardEffectBase
    {
        private readonly int _healAmount;

        public override bool TargetsOpponent => false;

        public override bool ChoosesAlly => true;

        public AllyHealCardEffect([SpecInt("回復量", Min = 0)] int healAmount)
        {
            _healAmount = healAmount;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            if (_healAmount <= 0 || target == null) return;

            // 回復量を増やす効果は使用者側（与える値）、回復の反転は受ける側（ChangeHp）で効く
            int heal = user.StatusEffects.CalculateDealtValue(DealtValueType.Heal, _healAmount);
            if (heal > 0)
            {
                target.ChangeHp(HpChangeType.Heal, heal);
            }
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["allyHeal"] = _healAmount;
        }
    }
}
