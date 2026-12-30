using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// ユニットの HP と状態効果の変化を見張り、差分から Shared のバトルログを書き起こす。カードの効果はログを知らないので、効果が増えてもここは直さない。
    /// ターンの区切り・カードの使用・停止は、司令塔（BattleFlow）が Record* を呼ぶ。ユニットは名前とアイコンの札（BattleLogUnit）にして書くので、
    /// 文章にする Monitor はユニットを知らない。どの記録にも誰の行動の結果か（Actor）を付け、表示側はそれで敵味方を色分けする
    /// </summary>
    public sealed class BattleLogRecorder : IDisposable
    {
        private readonly BattleLogModel _log;
        private readonly UnitStatusModel _player;
        private readonly List<UnitStatusModel> _units = new List<UnitStatusModel>();
        private readonly Dictionary<UnitStatusModel, BattleLogUnit> _labels = new Dictionary<UnitStatusModel, BattleLogUnit>();

        private readonly Dictionary<UnitStatusModel, int> _lastHp = new Dictionary<UnitStatusModel, int>();
        private readonly Dictionary<UnitStatusModel, Dictionary<string, (IStatusEffect Effect, int Value)>> _lastEffects =
            new Dictionary<UnitStatusModel, Dictionary<string, (IStatusEffect Effect, int Value)>>();
        private readonly CompositeDisposable _subscriptions = new CompositeDisposable();

        // 行の色（敵味方）を決める。番の見出し・カードの使用・停止で入れ替わり、その後の結果や継続効果の行はこの色になる
        private UnitStatusModel _actor;

        private static Dictionary<string, (IStatusEffect Effect, int Value)> Snapshot(UnitStatusModel unit)
        {
            var map = new Dictionary<string, (IStatusEffect Effect, int Value)>();
            foreach (var effect in unit.StatusEffects)
            {
                map[effect.Id] = (effect, effect.Value);
            }
            return map;
        }

        // 敵は手前から並び、召喚を待つ枠も含む
        public BattleLogRecorder(
            BattleLogModel log,
            UnitStatusModel player,
            Sprite playerIcon,
            IReadOnlyList<(UnitStatusModel Status, EnemyData Data)> enemies)
        {
            _log = log;
            _player = player;
            AddLabel(new BattleLogUnit(player, true, null, "", playerIcon));

            var counts = new Dictionary<EnemyData, int>();
            foreach (var (_, data) in enemies)
            {
                if (data == null) continue;
                counts[data] = counts.TryGetValue(data, out int count) ? count + 1 : 1;
            }
            var used = new Dictionary<EnemyData, int>();
            foreach (var (status, data) in enemies)
            {
                string suffix = "";
                if (data != null && counts[data] > 1)
                {
                    int index = used.TryGetValue(data, out int u) ? u : 0;
                    used[data] = index + 1;
                    suffix = ((char)('A' + index)).ToString();
                }
                AddLabel(new BattleLogUnit(status, false, data, suffix, data != null ? data.Portrait : null));
            }
        }

        public void Initialize()
        {
            foreach (var unit in _units)
            {
                _lastHp[unit] = unit.CurrentHp;
                _lastEffects[unit] = Snapshot(unit);

                var captured = unit;
                unit.HpChanged.Subscribe(hp => HandleHpChanged(captured, hp.Current)).AddTo(_subscriptions);
                unit.StatusEffects.Changed.Subscribe(_ => DiffEffects(captured)).AddTo(_subscriptions);
                unit.StatusEffects.ValuesChanged.Subscribe(_ => DiffEffects(captured)).AddTo(_subscriptions);
                unit.TurnStarted.Subscribe(_ => HandleTurnStarted(captured)).AddTo(_subscriptions);
                // 召喚で戻ったのは回復でも状態効果の消滅でもないので、記録だけ今の状態に合わせる
                unit.Revived.Subscribe(_ =>
                {
                    _lastHp[captured] = captured.CurrentHp;
                    _lastEffects[captured] = Snapshot(captured);
                }).AddTo(_subscriptions);
            }
        }

        public void Dispose()
        {
            _subscriptions.Dispose();
        }

        public void RecordPlayerTurn(int turnNumber)
        {
            // 何も積まずに実行しても、この番の継続効果の行はプレイヤーの色にする
            _actor = _player;
            _log.Add(new BattleLogEntry(BattleLogKind.PlayerTurn, amount: turnNumber));
        }

        public void RecordEnemyTurn()
        {
            _actor = null;
            _log.Add(new BattleLogEntry(BattleLogKind.EnemyTurn));
        }

        public void RecordCardUsed(UnitStatusModel user, CardData card, UnitStatusModel target)
        {
            _actor = user;
            var label = LabelOf(user);
            _log.Add(new BattleLogEntry(BattleLogKind.CardUsed, label, label, target == user ? null : LabelOf(target), card));
        }

        public void RecordCardDisposed(CardData card, CardDestination destination)
        {
            var kind = destination == CardDestination.Purge ? BattleLogKind.CardPurged : BattleLogKind.CardReturned;
            var actor = LabelOf(_actor);
            _log.Add(new BattleLogEntry(kind, actor, actor, card: card));
        }

        public void RecordDeckExhausted()
        {
            _log.Add(new BattleLogEntry(BattleLogKind.DeckExhausted));
        }

        private void AddLabel(BattleLogUnit label)
        {
            _units.Add(label.Status);
            _labels[label.Status] = label;
        }

        private BattleLogUnit LabelOf(UnitStatusModel unit)
        {
            if (unit == null) return null;
            return _labels.TryGetValue(unit, out var label) ? label : null;
        }

        private void HandleHpChanged(UnitStatusModel unit, int current)
        {
            // ブロックの吸収は値が減るだけで通知が来ないので、HP の変化のたびに状態効果の差分を先に書く
            DiffEffects(unit);

            int delta = current - _lastHp[unit];
            _lastHp[unit] = current;
            if (delta == 0) return;

            // 状態効果のフックの中で起きた変化だけが原因の効果を持つので、それで継続効果かを見分ける
            var source = unit.LastHpChangeSource;
            bool overTime = source != null;
            if (delta < 0)
            {
                Add(overTime ? BattleLogKind.DamageOverTime : BattleLogKind.Damage, unit, source, -delta);
                if (current == 0)
                {
                    Add(BattleLogKind.Defeated, unit);
                }
            }
            else
            {
                Add(overTime ? BattleLogKind.HealOverTime : BattleLogKind.Heal, unit, source, delta);
            }
        }

        private void DiffEffects(UnitStatusModel unit)
        {
            var before = _lastEffects[unit];
            var after = Snapshot(unit);

            foreach (var pair in after)
            {
                var (effect, value) = pair.Value;
                if (!before.TryGetValue(pair.Key, out var old))
                {
                    if (value > 0)
                    {
                        Add(BattleLogKind.StatusGained, unit, effect, value);
                        AddDetail(unit, effect, value);
                    }
                    continue;
                }

                // 時間制の効果は残りターンが減るだけなので、付いたときと消えたときだけ書く
                if (value == old.Value || effect is TimedStatusEffectBase) continue;
                Add(BattleLogKind.StatusChanged, unit, effect, value - old.Value);
                if (value > 0)
                {
                    AddDetail(unit, effect, value);
                }
            }

            foreach (var pair in before)
            {
                // 0 まで減ってから消えたもの（使い切ったブロック）は、減った時点で書いてある
                if (!after.ContainsKey(pair.Key) && pair.Value.Value > 0)
                {
                    Add(BattleLogKind.StatusRemoved, unit, pair.Value.Effect);
                }
            }

            _lastEffects[unit] = after;
        }

        private void Add(BattleLogKind kind, UnitStatusModel subject, IStatusEffect effect = null, int amount = 0)
        {
            _log.Add(new BattleLogEntry(kind, LabelOf(_actor), LabelOf(subject), effect: effect, amount: amount));
        }

        // 番を始めた時点で1回も動けない（停止）。止まったユニットのこの番の継続効果の行も、そのユニットの色にする
        private void HandleTurnStarted(UnitStatusModel unit)
        {
            if (unit.StatusEffects.CalculateLimit(StatLimitType.ActionCount, 1) > 0) return;

            _actor = unit;
            var label = LabelOf(unit);
            _log.Add(new BattleLogEntry(BattleLogKind.Stunned, label, label));
        }

        private void AddDetail(UnitStatusModel subject, IStatusEffect effect, int value)
        {
            int effectAmount = effect is TimedStatusEffectBase timed ? timed.Amount : 0;
            _log.Add(new BattleLogEntry(
                BattleLogKind.StatusDetail,
                LabelOf(_actor),
                LabelOf(subject),
                effect: effect,
                amount: value,
                effectAmount: effectAmount));
        }
    }
}
