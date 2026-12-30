using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 状態効果の基底。効果は IsExpired を立てない限り持続し、ワンショット効果は役目を終えたら自分で立てる（BlockStatusEffect など）。
    /// アセット（EnemyData）には Spec で置き、[SpecId] の付いた型だけがそこで選べる。戦闘中に値が変わるので、生成は毎回新しく行う。
    /// </summary>
    public abstract class StatusEffectBase : IStatusEffect
    {
        // ローカライズの見出し・説明を引くキーでもある
        public abstract string Id { get; }

        public virtual int MaxValue => int.MaxValue;

        public int Value { get; protected set; }

        public bool IsExpired { get; protected set; }

        // 生まれつきの性質（無効化・耐性など）は override して true にする
        public virtual bool IsTrait => false;

        protected StatusEffectBase(int value)
        {
            Value = value;
        }

        // 強化・継続ダメージ（筋力・ウイルス・ワーム）の重ね掛け。大きい方を残して 1 増やすので、伸びるが加算ほどは伸びない
        protected void StackPlusOne(int value)
        {
            long next = (long)(value > Value ? value : Value) + 1;
            Value = next > MaxValue ? MaxValue : (int)next;
        }

        public virtual int OnHpChange(HpChangeType type, int value) => value;
        public virtual int OnStaminaChange(StaminaChangeType type, int value) => value;
        public virtual int OnDealtValue(DealtValueType type, int value) => value;
        public virtual int OnStatLimit(StatLimitType type, int value) => value;

        public virtual void OnCardExecutionStart() { }
        public virtual CardDestination OnCardDestination(CardDestination destination) => destination;
        public virtual void OnCardExecutionEnd() { }

        public virtual bool BlocksStatusEffect(IStatusEffect incoming) => false;

        public virtual void OnTurnStart(UnitStatusModel owner) { }
        public virtual void OnTurnEnd(UnitStatusModel owner) { }

        // 永続効果は加算すると重ね掛けで際限なく伸びるので、大きい方を残すのをゲーム全体の決まりにしている。
        // 決まりの外にあるのは、消費されて尽きるブロック（加算）と、時間制の効果（長い方の持続を残す）で、それぞれ override している
        public virtual void OnDuplicated(int value)
        {
            if (value <= Value) return;

            Value = value > MaxValue ? MaxValue : value;
        }

        public bool IsSameEffect(IStatusEffect other)
        {
            return other != null && Id == other.Id;
        }
    }
}
