namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 勝利したときに受け取るトークンを Value % 増やす（マイニング）。戦闘中は何もせず、戦闘の結果として読まれるだけ。
    /// 使ったカードはパージされデッキに入れた数までしか積めないので、使うたびに上乗せする。
    /// </summary>
    public class TokenBonusStatusEffect : StatusEffectBase
    {
        public const string EffectId = "TokenBonus";

        public override string Id => EffectId;

        public TokenBonusStatusEffect(int percent) : base(percent)
        {
        }

        public override void OnDuplicated(int value)
        {
            if (value <= 0) return;

            Value = Value > MaxValue - value ? MaxValue : Value + value;
        }
    }
}
