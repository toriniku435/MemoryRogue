using System;
using System.Linq;
using R3;
using ToriStudio.MemoryRogue.Features.Statuses;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// ユニット1体（プレイヤー・敵）の HP とスタミナ。値の変動はすべて付いている状態効果（StatusEffects）の割り込みを通してから当てる。
    /// 状態効果の一覧そのものは StatusEffectListModel、どの上限を持つか・いつターンを回すかはユニットの外（ルール側）が決める。
    /// </summary>
    public class UnitStatusModel
    {
        // その間に起きた HP 変動の原因として記録する
        private IStatusEffect _runningEffect;

        public int MaxHp { get; private set; }
        public int CurrentHp { get; private set; }
        public int BaseMaxStamina { get; private set; }

        public int MaxStamina => Math.Max(0, StatusEffects.CalculateLimit(StatLimitType.MaxStamina, BaseMaxStamina));

        private readonly ReactiveProperty<int> _stamina;
        public ReadOnlyReactiveProperty<int> Stamina => _stamina;

        public StatusEffectListModel StatusEffects { get; } = new StatusEffectListModel();

        // 購読側が、何による変動かを知るため
        public HpChangeType LastHpChangeType { get; private set; }

        // ターンのフックの中で起きた変動を起こした状態効果（ウイルス・リジェネなど）。それ以外なら null
        public IStatusEffect LastHpChangeSource { get; private set; }

        // HPが満タンのときの自己修復などでボスが強くなりすぎるので、プレイヤーだけが溜める。戦闘側が有効にする
        public bool CanOvercharge { get; set; }

        // 値が同じでも変動を通すたびに届く（ブロックが吸い切った 0 ダメージも、表示とログが「攻撃を受けた」として拾うため）
        private readonly Subject<(int Current, int Max)> _hpChanged = new Subject<(int Current, int Max)>();
        public Observable<(int Current, int Max)> HpChanged => _hpChanged;

        // HP の変化としては届かないので、表示側はこれで全体を描き直す
        private readonly Subject<Unit> _revived = new Subject<Unit>();
        public Observable<Unit> Revived => _revived;

        // ターン始めの効果をすべて解決し、切れた効果を取り除いたあとに届く
        private readonly Subject<Unit> _turnStarted = new Subject<Unit>();
        public Observable<Unit> TurnStarted => _turnStarted;

        // ターン終わりの効果をすべて解決したあとに届く（効果で倒れても届く）
        private readonly Subject<Unit> _turnEnded = new Subject<Unit>();
        public Observable<Unit> TurnEnded => _turnEnded;

        public UnitStatusModel(int maxHp, int maxStamina)
        {
            MaxHp = maxHp;
            CurrentHp = maxHp;
            BaseMaxStamina = maxStamina;
            _stamina = new ReactiveProperty<int>(maxStamina);
        }

        public void RestoreStamina()
        {
            _stamina.Value = MaxStamina;
        }

        // 増減は amount の符号が持つ（マイナスで消費）。type はどの割り込みを通すかだけを決める
        public void ChangeStamina(StaminaChangeType type, int amount)
        {
            int finalAmount = StatusEffects.InterceptStaminaChange(type, amount);
            _stamina.Value = Math.Clamp(_stamina.Value + finalAmount, 0, MaxStamina);
        }

        public void BeginCardExecution()
        {
            StatusEffects.NotifyCardExecutionStart();
        }

        // このカードで使い切った効果を取り除く
        public void EndCardExecution()
        {
            StatusEffects.NotifyCardExecutionEnd();
            RemoveExpiredStatusEffects();
        }

        public void ResolveTurnStartEffects()
        {
            // 写しを回す: フックの中の回復が最大HPを超えると、オーバーチャージが一覧に加わるため
            foreach (var effect in StatusEffects.ToArray())
            {
                _runningEffect = effect;
                effect.OnTurnStart(this);
            }
            _runningEffect = null;
            RemoveExpiredStatusEffects();
            _turnStarted.OnNext(Unit.Default);
        }

        public void ResolveTurnEndEffects()
        {
            // 写しを回す: フックの中の回復が最大HPを超えると、オーバーチャージが一覧に加わるため
            foreach (var effect in StatusEffects.ToArray())
            {
                _runningEffect = effect;
                effect.OnTurnEnd(this);
            }
            _runningEffect = null;
            RemoveExpiredStatusEffects();
            _turnEnded.OnNext(Unit.Default);
        }

        // ダメージも回復もここを通る。増減は amount の符号が持つので、状態効果が符号を反転させれば回復をダメージにできる。
        // type はどの割り込みを通すかだけを決め、毒が攻撃用の軽減まで受けるような取り違えを防ぐため呼び出し側が明示する
        public void ChangeHp(HpChangeType type, int amount)
        {
            int finalAmount = StatusEffects.InterceptHpChange(type, amount);

            // オーバーチャージは割り込み（ブロックなど）をすべて通った後に、HPより先に減る。
            // 即死はHPを確実に0にする処理なので肩代わりさせない
            if (finalAmount < 0 && type != HpChangeType.InstantKill)
            {
                finalAmount += StatusEffects.AbsorbByOvercharge(-finalAmount);
            }

            long next = (long)CurrentHp + finalAmount;
            CurrentHp = (int)Math.Clamp(next, 0, MaxHp);
            LastHpChangeType = type;
            LastHpChangeSource = _runningEffect;
            _hpChanged.OnNext((CurrentHp, MaxHp));

            // HPの変化を通知した後に付けるので、ログは「回復」→「付いた」の順になる。
            // 回復反転で符号が変わった回復はここに来ない
            if (CanOvercharge && finalAmount > 0 && next > MaxHp)
            {
                StatusEffects.Add(new OverchargeStatusEffect((int)Math.Min(next - MaxHp, int.MaxValue), MaxHp));
            }
        }

        // 敵の召喚。回復ではないので割り込み（回復反転など）は通さず、回復の数字やログを出さないよう Revived だけを流す
        public void Revive()
        {
            StatusEffects.ClearSilently();
            CurrentHp = MaxHp;
            _revived.OnNext(Unit.Default);
        }

        // メモリー増設が切れて最大値が下がったときは、今のスタミナも新しい最大値に収める
        private void RemoveExpiredStatusEffects()
        {
            if (!StatusEffects.RemoveExpired()) return;

            if (_stamina.Value > MaxStamina)
            {
                _stamina.Value = MaxStamina;
            }
        }
    }
}
