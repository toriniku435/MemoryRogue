using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 持ち主のターンを決まった回数だけ効いて消える効果の基底。Value は残りターン数で、数えるのは効いたまま始まった持ち主のターンだけ。
    /// だから自分で付けた効果も、相手のターン中に付けられた効果も「次の持ち主のターンから Value ターン」になる。
    /// 停止を重ねて相手を永久に止められないよう、重ねがけは残りターンの長い方を残すだけで足し合わせない。
    /// </summary>
    public abstract class TimedStatusEffectBase : StatusEffectBase
    {
        private bool _isActiveThisTurn;

        // 残りターン数は Value
        public int Amount { get; }

        protected TimedStatusEffectBase(int turns, int amount) : base(turns)
        {
            Amount = amount;
        }

        public override void OnDuplicated(int value)
        {
            if (value > Value)
            {
                Value = value;
            }
        }

        public override void OnTurnStart(UnitStatusModel owner)
        {
            _isActiveThisTurn = true;
        }

        public override void OnTurnEnd(UnitStatusModel owner)
        {
            if (!_isActiveThisTurn) return;

            _isActiveThisTurn = false;
            Value--;
            if (Value <= 0)
            {
                Value = 0;
                IsExpired = true;
            }
        }
    }
}
