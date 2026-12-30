using System.Linq;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Scope;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// BattleLogRecorder のテスト。
    /// </summary>
    public sealed class BattleLogRecorderTests
    {
        private UnitStatusModel _player;
        private UnitStatusModel _enemy;
        private BattleLogModel _log;
        private BattleLogRecorder _recorder;

        [SetUp]
        public void SetUp()
        {
            _player = new UnitStatusModel(maxHp: 30, maxStamina: 3);
            _enemy = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            _log = new BattleLogModel();
            _recorder = new BattleLogRecorder(_log, _player, null, new[] { (_enemy, (EnemyData)null) });
            _recorder.Initialize();
        }

        [TearDown]
        public void TearDown()
        {
            _recorder.Dispose();
        }

        // 同じ敵が2体いれば、手前から A・B の札になる（文章にする側はユニットの並びを知らない）
        [Test]
        public void SameEnemyTwice_IsLabelledFromTheFront()
        {
            var data = ScriptableObject.CreateInstance<EnemyData>();
            var front = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            var back = new UnitStatusModel(maxHp: 20, maxStamina: 0);
            var log = new BattleLogModel();
            var recorder = new BattleLogRecorder(log, _player, null, new[] { (front, data), (back, data) });
            recorder.Initialize();

            foreach (var unit in new[] { front, back, _player })
            {
                unit.StatusEffects.Add(new StunStatusEffect(turns: 1));
            }
            foreach (var unit in new[] { front, back, _player })
            {
                unit.ResolveTurnStartEffects();
            }
            recorder.Dispose();

            var stunned = log.Entries.Where(e => e.Kind == BattleLogKind.Stunned).ToList();
            Assert.AreEqual("A", stunned[0].Subject.Suffix);
            Assert.AreEqual("B", stunned[1].Subject.Suffix);
            Assert.AreSame(data, stunned[1].Subject.Enemy);
            Assert.IsTrue(stunned[2].Subject.IsPlayer);
            Assert.IsFalse(stunned[0].Subject.IsPlayer);
        }

        // カードを使ったら、その後の変化はその使用者の行動として記録される（敵味方の色分けに使う）
        [Test]
        public void CardUse_ThenDamage_RecordsTheUserAsActor()
        {
            var card = ScriptableObject.CreateInstance<CardData>();

            _recorder.RecordCardUsed(_player, card, _enemy);
            _enemy.ChangeHp(HpChangeType.TakeAttackDamage, -6);

            CollectionAssert.AreEqual(new[] { BattleLogKind.CardUsed, BattleLogKind.Damage }, Kinds());
            var damage = _log.Entries[1];
            Assert.AreSame(_player, damage.Actor.Status);
            Assert.AreSame(_enemy, damage.Subject.Status);
            Assert.AreEqual(6, damage.Amount);
            Assert.AreSame(_enemy, _log.Entries[0].Target.Status);
        }

        // 自分に使ったカードは対象を書かない（「あなたの「ブロック」→ あなた」とは出さない）
        [Test]
        public void CardUsedOnSelf_HasNoTarget()
        {
            _recorder.RecordCardUsed(_player, ScriptableObject.CreateInstance<CardData>(), _player);

            Assert.IsNull(_log.Entries[0].Target);
        }

        [Test]
        public void Heal_IsRecordedAsHeal()
        {
            _player.ChangeHp(HpChangeType.TakeAttackDamage, -10);
            _player.ChangeHp(HpChangeType.Heal, 4);

            Assert.AreEqual(BattleLogKind.Heal, _log.Entries.Last().Kind);
            Assert.AreEqual(4, _log.Entries.Last().Amount);
        }

        // ブロックが吸収した分は「ブロック -n」、抜けた分だけがダメージ。使い切ったブロックが消えても重ねて書かない
        [Test]
        public void BlockAbsorption_RecordsBlockLossThenRemainingDamage()
        {
            _player.StatusEffects.Add(new BlockStatusEffect(5));

            _player.ChangeHp(HpChangeType.TakeAttackDamage, -8);
            _player.ResolveTurnStartEffects(); // 使い切ったブロックが掃除される

            // 付与には詳しい説明が続くが、0 まで使い切った減少には付けない
            CollectionAssert.AreEqual(
                new[] { BattleLogKind.StatusGained, BattleLogKind.StatusDetail, BattleLogKind.StatusChanged, BattleLogKind.Damage },
                Kinds());
            Assert.AreEqual(-5, _log.Entries[2].Amount);
            Assert.AreEqual(3, _log.Entries[3].Amount);
        }

        // 状態効果のフックの中の HP の変化は継続効果によるもので、そのターンの主の行動として書く
        [Test]
        public void TurnEnd_DamageIsRecordedAsOverTime()
        {
            _recorder.RecordPlayerTurn(1);
            _player.StatusEffects.Add(new PoisonStatusEffect(2));
            _player.ResolveTurnEndEffects();
            _player.ChangeHp(HpChangeType.TakeAttackDamage, -1);

            var overTime = _log.Entries.Single(e => e.Kind == BattleLogKind.DamageOverTime);
            Assert.AreSame(_player, overTime.Actor.Status);
            Assert.AreEqual(BattleLogKind.Damage, _log.Entries.Last().Kind);
        }

        // 継続ダメージには、それを起こした状態効果が付く（ログで「ウイルスで2ダメージ」と書くため）
        [Test]
        public void TurnEnd_VirusDamage_RecordsTheVirusAsItsCause()
        {
            _player.StatusEffects.Add(new PoisonStatusEffect(2));

            _player.ResolveTurnEndEffects();

            var damage = _log.Entries.First(e => e.Kind == BattleLogKind.DamageOverTime);
            Assert.IsInstanceOf<PoisonStatusEffect>(damage.Effect);
            Assert.AreEqual(2, damage.Amount);
        }

        // 停止して何もしなかった敵でも、その後の継続効果の行はその敵の色になる
        [Test]
        public void Stunned_FollowingOverTimeLines_AreTheStunnedUnits()
        {
            _enemy.StatusEffects.Add(new StunStatusEffect(turns: 1));
            _recorder.RecordEnemyTurn();
            _enemy.ResolveTurnStartEffects();
            _enemy.StatusEffects.Add(new PoisonStatusEffect(2));
            _enemy.ResolveTurnEndEffects();

            var overTime = _log.Entries.Single(e => e.Kind == BattleLogKind.DamageOverTime);
            Assert.AreSame(_enemy, overTime.Actor.Status);
        }

        // 状態効果のフックの外で起きた変化は、継続効果にしない
        [Test]
        public void DamageOutsideStatusEffectHook_IsNotOverTime()
        {
            _player.ChangeHp(HpChangeType.TakePoisonDamage, -2);

            Assert.AreEqual(BattleLogKind.Damage, _log.Entries[0].Kind);
            Assert.IsNull(_log.Entries[0].Effect);
        }

        [Test]
        public void HpReachingZero_RecordsDefeated()
        {
            _enemy.ChangeHp(HpChangeType.TakeAttackDamage, -50);

            CollectionAssert.AreEqual(new[] { BattleLogKind.Damage, BattleLogKind.Defeated }, Kinds());
            Assert.AreEqual(20, _log.Entries[0].Amount);
        }

        // 時間制の効果は、付いたときと消えたときだけ書く（残りターンが減るたびには書かない）
        [Test]
        public void TimedEffect_CountdownIsNotRecorded()
        {
            // 停止は動けないターンごとに1行残るので、ここでは使わない
            _enemy.StatusEffects.Add(new MemoryBoostStatusEffect(turns: 2, amount: 4));
            _enemy.ResolveTurnStartEffects();
            _enemy.ResolveTurnEndEffects();
            _enemy.ResolveTurnStartEffects();
            _enemy.ResolveTurnEndEffects();

            CollectionAssert.AreEqual(new[] { BattleLogKind.StatusGained, BattleLogKind.StatusDetail, BattleLogKind.StatusRemoved }, Kinds());
        }

        // 詳しい説明には、記録した時点の値を控える（効果のインスタンスは後で値が変わるため）
        [Test]
        public void StatusDetail_KeepsTheValuesAtThatMoment()
        {
            var stun = new StunStatusEffect(turns: 2);
            _enemy.StatusEffects.Add(stun);
            _player.StatusEffects.Add(new MemoryBoostStatusEffect(turns: 3, amount: 4));
            _enemy.ResolveTurnStartEffects();
            _enemy.ResolveTurnEndEffects(); // 停止の残りターンが 1 に減る

            var stunDetail = _log.Entries.First(e => e.Kind == BattleLogKind.StatusDetail && e.Effect == stun);
            Assert.AreEqual(2, stunDetail.Amount);

            var boostDetail = _log.Entries.Last(e => e.Kind == BattleLogKind.StatusDetail);
            Assert.AreEqual(3, boostDetail.Amount);
            Assert.AreEqual(4, boostDetail.EffectAmount);
        }

        // 値が増えた（重ねがけ）ときも、増えたあとの値で説明を添える
        [Test]
        public void StatusIncrease_AddsDetailWithTheNewValue()
        {
            _player.StatusEffects.Add(new BlockStatusEffect(5));
            _player.StatusEffects.Add(new BlockStatusEffect(3));

            CollectionAssert.AreEqual(
                new[] { BattleLogKind.StatusGained, BattleLogKind.StatusDetail, BattleLogKind.StatusChanged, BattleLogKind.StatusDetail },
                Kinds());
            Assert.AreEqual(8, _log.Entries[3].Amount);
        }

        [Test]
        public void TurnHeaders_AreRecorded()
        {
            _recorder.RecordPlayerTurn(3);
            _recorder.RecordEnemyTurn();

            CollectionAssert.AreEqual(new[] { BattleLogKind.PlayerTurn, BattleLogKind.EnemyTurn }, Kinds());
            Assert.AreEqual(3, _log.Entries[0].Amount);
            Assert.IsNull(_log.Entries[0].Actor);
        }

        // 番を始めた時点で1回も動けなければ、記録係が自分で「停止」を書く
        [Test]
        public void TurnStarted_WhileStunned_RecordsStunned()
        {
            _enemy.StatusEffects.Add(new StunStatusEffect(turns: 1));

            _enemy.ResolveTurnStartEffects();

            var stunned = _log.Entries.Single(e => e.Kind == BattleLogKind.Stunned);
            Assert.AreSame(_enemy, stunned.Actor.Status);
            Assert.AreSame(_enemy, stunned.Subject.Status);
        }

        [Test]
        public void TurnStarted_WithoutStun_RecordsNothing()
        {
            _enemy.ResolveTurnStartEffects();

            Assert.IsFalse(_log.Entries.Any(e => e.Kind == BattleLogKind.Stunned));
        }

        [Test]
        public void Dispose_StopsRecording()
        {
            _recorder.Dispose();

            _enemy.ChangeHp(HpChangeType.TakeAttackDamage, -3);

            Assert.AreEqual(0, _log.Entries.Count);
        }

        private BattleLogKind[] Kinds() => _log.Entries.Select(e => e.Kind).ToArray();
    }
}
