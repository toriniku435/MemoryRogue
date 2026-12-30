using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using R3;
using UnityEditor;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// シミュレータ: 同じ条件とシードで同じ結果になること、どのカードを入れても最後まで回ること、結果の集計。
    /// 本物のカードと敵を使うが、勝率そのものは調整で変わるので確かめない。
    /// </summary>
    public sealed class BattleSimulationTests
    {
        private readonly BattleSimulationRunner _runner = new BattleSimulationRunner(new OneTurnBattleAutoPlayer());

        [Test]
        public void SameCondition_GivesTheSameResults()
        {
            var condition = NewCondition(Repeat("Attack", 10).Concat(Repeat("Block", 10)), trialCount: 20);

            var first = _runner.Run(condition).ToList();

            CollectionAssert.AreEqual(first, _runner.Run(condition).ToList());
            Assert.AreEqual(first[7], _runner.RunOne(condition, first[7].Seed), "シードから1戦だけを繰り返せる");
        }

        // プレイヤーのカードを全種類入れて、例外や積み残しで止まらないことを見る
        [Test]
        public void EveryCard_CanBePlayed()
        {
            var condition = NewCondition(LoadAll<CardData>(), trialCount: 10);

            Assert.AreEqual(10, _runner.Run(condition).Count());
        }

        // メモリーが足りるなら、防ぐ必要の無い敵には攻撃を積む
        [Test]
        public void AutoPlayer_QueuesAttacks_WithinTheLimits()
        {
            var rules = new BattleRules(NewCondition(Repeat("Attack", 20), trialCount: 1).CreateSetup(0));
            new BattleProgress(rules).StartPlayerTurn();

            new OneTurnBattleAutoPlayer().QueueCards(rules);

            Assert.AreEqual(BattleCardPilesModel.MaxQueuedCards, rules.Piles.ExecutionQueue.Count);
            Assert.GreaterOrEqual(rules.Player.Stamina.CurrentValue, 0);
        }

        // 組み合わせて使うカードは、効く順番で積む
        [TestCase("Multithread", "StrongAttack")]
        [TestCase("ReversePatch", "RepairPacket")]
        [TestCase("PortScan", "PrivilegeEscalation", "Terminate")]
        public void AutoPlayer_QueuesCombosInOrder(params string[] combo)
        {
            var hand = combo.Select(Load<CardData>).Concat(Repeat("Block", BattleCardPilesModel.MaxHandSize - combo.Length));
            var rules = new BattleRules(NewCondition(hand, trialCount: 1).CreateSetup(0));
            new BattleProgress(rules).StartPlayerTurn();

            new OneTurnBattleAutoPlayer().QueueCards(rules);

            var queued = rules.Piles.ExecutionQueue.Cards.Select(queuedCard => queuedCard.Card.name).ToList();
            CollectionAssert.AreEqual(combo, queued.Where(combo.Contains).ToList());
            Assert.AreEqual(
                combo.Length - 1,
                queued.IndexOf(combo[combo.Length - 1]) - queued.IndexOf(combo[0]),
                "間にほかのカードを挟まない");
        }

        // 敵のHPが減った分は、ウイルスなど後から効くものも含めて、必ずどれかのカードの分になる
        [Test]
        public void CardStats_CountEveryDamageToTheEnemies()
        {
            var deck = Repeat("Attack", 8)
                .Concat(Repeat("Poison", 4))
                .Concat(Repeat("Worm", 4))
                .Concat(Repeat("CodeInjection", 4));
            long lostHp = 0;
            var stats = new BattleCardStats();
            var runner = new BattleSimulationRunner(new OneTurnBattleAutoPlayer());
            runner.OnBattleStarting += stats.Watch;
            runner.OnBattleStarting += (rules, _) =>
            {
                foreach (var enemy in rules.Enemies.Statuses)
                {
                    int before = enemy.CurrentHp;
                    enemy.HpChanged.Subscribe(hp =>
                    {
                        lostHp += System.Math.Max(0, before - hp.Current);
                        before = hp.Current;
                    });
                }
            };

            _ = runner.Run(NewCondition(deck, trialCount: 10)).Count();

            Assert.AreEqual(10, stats.BattleCount);
            Assert.AreEqual(lostHp, stats.TotalDamage);
            Assert.Greater(stats.DamageOf(Load<CardData>("Poison")), 0, "ウイルスのダメージは、付けたカードの分になる");
            Assert.Greater(stats.UseCountOf(Load<CardData>("Attack")), 0);
        }

        [Test]
        public void Report_SummarizesTheResults()
        {
            var report = new BattleSimulationReport(new[]
            {
                new BattleSimulationResult(0, BattleSimulationOutcome.Victory, 4, 30),
                new BattleSimulationResult(1, BattleSimulationOutcome.Victory, 6, 50),
                new BattleSimulationResult(2, BattleSimulationOutcome.Defeat, 8, 0),
                new BattleSimulationResult(3, BattleSimulationOutcome.TimedOut, 100, 70),
            });

            Assert.AreEqual(0.5f, report.WinRate);
            Assert.AreEqual(29.5f, report.AverageTurnCount);
            Assert.AreEqual(40f, report.AverageRemainingHpOnVictory, "勝った戦闘だけの平均");
            Assert.AreEqual(1, report.CountOf(BattleSimulationOutcome.TimedOut));
            Assert.Less(report.WinRateLow, 0.5f);
            Assert.Greater(report.WinRateHigh, 0.5f);
        }

        [Test]
        public void Turns_AreCountedByOutcome_WithoutTheUndecided()
        {
            var turns = new BattleTurnDistribution(new[]
            {
                new BattleSimulationResult(0, BattleSimulationOutcome.Victory, 4, 30),
                new BattleSimulationResult(1, BattleSimulationOutcome.Victory, 6, 50),
                new BattleSimulationResult(2, BattleSimulationOutcome.Defeat, 6, 0),
                new BattleSimulationResult(3, BattleSimulationOutcome.DeckExhausted, 7, 10),
                new BattleSimulationResult(4, BattleSimulationOutcome.TimedOut, 100, 70),
            });

            CollectionAssert.AreEqual(new[] { 4, 5, 6, 7 }, turns.Bins.Select(bin => bin.FirstTurn).ToList());
            CollectionAssert.AreEqual(new[] { 1, 0, 1, 0 }, turns.Bins.Select(bin => bin.VictoryCount).ToList());
            CollectionAssert.AreEqual(new[] { 0, 0, 1, 1 }, turns.Bins.Select(bin => bin.LossCount).ToList());
            Assert.AreEqual(1, turns.TimedOutCount);
            Assert.AreEqual(4, turns.VictoryMedian);
        }

        // 長引く戦闘が混ざっても、棒の数は抑えて1戦も落とさない
        [Test]
        public void Turns_WithALongTail_AreGrouped()
        {
            var turns = new BattleTurnDistribution(Enumerable.Range(1, 99)
                .Select(turn => new BattleSimulationResult(turn, BattleSimulationOutcome.Victory, turn, 1))
                .ToList());

            Assert.LessOrEqual(turns.Bins.Count, 25);
            Assert.AreEqual(99, turns.Bins.Sum(bin => bin.Count));
            Assert.AreEqual(1, turns.Bins[0].FirstTurn);
            Assert.AreEqual(5, turns.Bins[0].LastTurn);
        }

        [Test]
        public void Report_WithNoResults_IsZero()
        {
            var report = new BattleSimulationReport(new BattleSimulationResult[0]);

            Assert.AreEqual(0f, report.WinRate);
            Assert.AreEqual(0f, report.AverageTurnCount);
            Assert.IsEmpty(report.Turns.Bins);
        }

        [Test]
        public void PresetList_KeepsOnePerName_InOrder()
        {
            var presets = new BattleSimulationPresetList();
            presets.Put(NewPreset("B", maxHp: 100));
            presets.Put(NewPreset("A", maxHp: 200));
            presets.Put(NewPreset("B", maxHp: 300));

            CollectionAssert.AreEqual(new[] { "A", "B" }, presets.Items.Select(preset => preset.Name).ToList());
            Assert.AreEqual(300, presets.Find("B").MaxHp, "同じ名前は置き換える");

            presets.Remove("B");
            Assert.IsNull(presets.Find("B"));
        }

        [Test]
        public void PresetList_FindsTheSameCondition_WhateverTheName()
        {
            var presets = new BattleSimulationPresetList();
            presets.Put(NewPreset("A", maxHp: 100));

            Assert.AreEqual("A", presets.FindSameCondition(NewPreset("", maxHp: 100)).Name);
            Assert.IsNull(presets.FindSameCondition(NewPreset("", maxHp: 101)));
        }

        private BattleSimulationPreset NewPreset(string name, int maxHp)
        {
            return new BattleSimulationPreset(name, null, maxHp, 10, 500, 100, 1, Repeat("Attack", 2));
        }

        private BattleSimulationCondition NewCondition(IEnumerable<CardData> deck, int trialCount)
        {
            return new BattleSimulationCondition(
                deck.ToList(),
                new[] { Load<EnemyData>("Trojan"), Load<EnemyData>("Spyware") },
                EnemyStrength.None,
                maxHp: 200,
                maxMemory: 12,
                tokens: 500,
                trialCount,
                baseSeed: 1);
        }

        private IEnumerable<CardData> Repeat(string name, int count) => Enumerable.Repeat(Load<CardData>(name), count);

        private T Load<T>(string name) where T : UnityEngine.Object => LoadAll<T>().First(asset => asset.name == name);

        private List<T> LoadAll<T>() where T : UnityEngine.Object
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();
        }
    }
}
