using System;
using System.Collections;
using System.Collections.Generic;
using R3;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 1体のユニットに付いている状態効果の一覧と、値を一覧の割り込みに通す入口。同じ Id の効果は2つ持たない。
    /// HP・スタミナそのものと、ターンやカードの区切りでいつ掃除するかは持ち主（UnitStatusModel）が受け持つ。
    /// </summary>
    public sealed class StatusEffectListModel : IReadOnlyList<IStatusEffect>
    {
        private readonly List<IStatusEffect> _effects = new List<IStatusEffect>();

        public int Count => _effects.Count;

        public IStatusEffect this[int index] => _effects[index];

        // 中身が増減したときだけ届く（値の変化では届かない）
        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        // 同じ効果が重ねられて値だけが変わったときに届く。割り込みで値が減った場合は持ち主の HpChanged で分かるので届かない
        private readonly Subject<Unit> _valuesChanged = new Subject<Unit>();
        public Observable<Unit> ValuesChanged => _valuesChanged;

        // 重なった場合は既にあった方（値は重ねた後のもの）
        private readonly Subject<IStatusEffect> _applied = new Subject<IStatusEffect>();
        public Observable<IStatusEffect> Applied => _applied;

        // 値は付かなかった効果
        private readonly Subject<IStatusEffect> _blocked = new Subject<IStatusEffect>();
        public Observable<IStatusEffect> Blocked => _blocked;

        public int BlockValue
        {
            get
            {
                int total = 0;
                foreach (var effect in _effects)
                {
                    if (effect is BlockStatusEffect)
                    {
                        total += effect.Value;
                    }
                }
                return total;
            }
        }

        public int OverchargeValue
        {
            get
            {
                foreach (var effect in _effects)
                {
                    if (effect is OverchargeStatusEffect overcharge) return overcharge.Value;
                }
                return 0;
            }
        }

        public IEnumerator<IStatusEffect> GetEnumerator()
        {
            return _effects.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(IStatusEffect effect)
        {
            // 無効化する効果が付いていれば、付けずに終わる（ウイルス無効など）
            foreach (var existingEffect in _effects)
            {
                if (existingEffect.BlocksStatusEffect(effect))
                {
                    _blocked.OnNext(effect);
                    return;
                }
            }

            // 重複時の振る舞いは効果自身に任せる
            foreach (var existingEffect in _effects)
            {
                if (!existingEffect.IsSameEffect(effect)) continue;
                existingEffect.OnDuplicated(effect.Value);
                _valuesChanged.OnNext(Unit.Default);
                _applied.OnNext(existingEffect);
                return;
            }
            _effects.Add(effect);
            _changed.OnNext(Unit.Default);
            _applied.OnNext(effect);
        }

        // 1つでも取り除いたら通知し、取り除いた数を返す
        public int Remove(Predicate<IStatusEffect> match)
        {
            int removed = _effects.RemoveAll(match);
            if (removed > 0)
            {
                _changed.OnNext(Unit.Default);
            }
            return removed;
        }

        // 切れた効果を外し、外したかを返す。外れたことで変わる上限を合わせ直すのは持ち主
        public bool RemoveExpired()
        {
            return Remove(effect => effect.IsExpired) > 0;
        }

        // 召喚で生き返らせるとき。回復と同じ扱いにしないよう通知しない（持ち主の Revived で全体を描き直す）
        public void ClearSilently()
        {
            _effects.Clear();
        }

        // どの上限を持つかはルール側が決めるので、元の値は呼び出し側が渡す
        public int CalculateLimit(StatLimitType type, int value)
        {
            int finalValue = value;
            foreach (var effect in _effects)
            {
                finalValue = effect.OnStatLimit(type, finalValue);
            }
            return finalValue;
        }

        // 与える側の割り込み。強化バフをカード効果ごとに書かずに済ませるための入口
        public int CalculateDealtValue(DealtValueType type, int value)
        {
            int finalValue = value;
            foreach (var effect in _effects)
            {
                finalValue = effect.OnDealtValue(type, finalValue);
            }
            return finalValue;
        }

        public int InterceptHpChange(HpChangeType type, int amount)
        {
            int finalAmount = amount;
            foreach (var effect in _effects)
            {
                finalAmount = effect.OnHpChange(type, finalAmount);
            }
            return finalAmount;
        }

        public int InterceptStaminaChange(StaminaChangeType type, int amount)
        {
            int finalAmount = amount;
            foreach (var effect in _effects)
            {
                finalAmount = effect.OnStaminaChange(type, finalAmount);
            }
            return finalAmount;
        }

        // 「次に実行するカード」に効く効果が、このカードに向けて準備する
        public void NotifyCardExecutionStart()
        {
            foreach (var effect in _effects)
            {
                effect.OnCardExecutionStart();
            }
        }

        public CardDestination CalculateCardDestination(CardDestination destination)
        {
            foreach (var effect in _effects)
            {
                destination = effect.OnCardDestination(destination);
            }
            return destination;
        }

        public void NotifyCardExecutionEnd()
        {
            foreach (var effect in _effects)
            {
                effect.OnCardExecutionEnd();
            }
        }

        // リフレクション。付いた順に減らし、尽きたものは次の掃除で外れる。バリアの表示とログが追えるよう値の変化として通知する
        public int SpendBlock(int amount)
        {
            int spent = 0;
            foreach (var effect in _effects)
            {
                if (spent >= amount) break;
                if (effect is BlockStatusEffect block)
                {
                    spent += block.Spend(amount - spent);
                }
            }
            if (spent > 0)
            {
                _valuesChanged.OnNext(Unit.Default);
            }
            return spent;
        }

        // 値が減っただけでは通知しない（ブロックと同じ。持ち主の HpChanged で分かる）
        public int AbsorbByOvercharge(int damage)
        {
            foreach (var effect in _effects)
            {
                if (effect is OverchargeStatusEffect overcharge) return overcharge.Absorb(damage);
            }
            return 0;
        }
    }
}
