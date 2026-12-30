using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 勝利したときに受け取るトークンを _percent % 増やす（マイニング）。
    /// 使用者に TokenBonusStatusEffect を付けるだけで、実際に増やすのは戦闘の結果を受け取るマップ。
    /// </summary>
    [SpecId("TokenBonus", "特殊/トークンボーナス")]
    public sealed class TokenBonusCardEffect : CardEffectBase
    {
        private readonly int _percent;

        public override bool TargetsOpponent => false;

        public TokenBonusCardEffect([SpecInt("ボーナス(%)", Min = 1, Default = 50)] int percent)
        {
            _percent = percent;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
            user.StatusEffects.Add(new TokenBonusStatusEffect(_percent));
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["tokenBonus"] = _percent;
        }
    }
}
