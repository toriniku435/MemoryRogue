using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// シミュレーションの条件。1戦ごとのシードは BaseSeed + 何戦目か（0始まり）なので、結果のシードから1戦だけを繰り返せる。
    /// </summary>
    public sealed class BattleSimulationCondition
    {
        // BattleScene が並べられる敵の数（UnitViews.EnemyStatusViews）に揃える
        private const int EnemySlotCount = 2;

        public IReadOnlyList<CardData> Deck { get; }
        public IReadOnlyList<EnemyData> Enemies { get; }
        public EnemyStrength EnemyStrength { get; }
        public int MaxHp { get; }
        public int MaxMemory { get; }
        public int Tokens { get; }
        public int TrialCount { get; }
        public int BaseSeed { get; }

        public BattleSimulationCondition(
            IReadOnlyList<CardData> deck,
            IReadOnlyList<EnemyData> enemies,
            EnemyStrength enemyStrength,
            int maxHp,
            int maxMemory,
            int tokens,
            int trialCount,
            int baseSeed)
        {
            Deck = new List<CardData>(deck);
            Enemies = new List<EnemyData>(enemies);
            EnemyStrength = enemyStrength;
            MaxHp = maxHp;
            MaxMemory = maxMemory;
            Tokens = tokens;
            TrialCount = trialCount;
            BaseSeed = baseSeed;
        }

        public BattleSetup CreateSetup(int seed)
        {
            return new BattleSetup(
                new UnitStatusModel(MaxHp, MaxMemory),
                new List<CardData>(Deck).ToArray(),
                shuffleDeck: true,
                Tokens,
                Enemies,
                EnemyStrength,
                EnemySlotCount,
                new System.Random(seed));
        }
    }
}
