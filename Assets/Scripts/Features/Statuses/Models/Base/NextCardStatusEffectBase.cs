namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 「次に実行するカード」に1回だけ効いて消える効果の基底（ループバック・マルチスレッド）。付けたカード自身は
    /// OnCardExecutionStart を通っていないので準備ができず、効かないし消えもしない。次のカードで準備ができ、使い切って消える。
    /// ターンをまたいでも残る。
    /// </summary>
    public abstract class NextCardStatusEffectBase : StatusEffectBase
    {
        protected bool IsArmed { get; private set; }

        protected NextCardStatusEffectBase(int value) : base(value)
        {
        }

        public override void OnCardExecutionStart()
        {
            IsArmed = true;
        }

        public override void OnCardExecutionEnd()
        {
            if (!IsArmed) return;

            IsArmed = false;
            IsExpired = true;
        }
    }
}
