using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘1回の始まりの条件。画面のことは含まない。ここから BattleRules がモデルとユースケースを組み立てる。
    /// </summary>
    public sealed class BattleSetup
    {
        public UnitStatusModel Player { get; }
        public CardData[] Deck { get; }
        // チュートリアルは手順がデッキの並びに合わせてあるので切らない
        public bool ShuffleDeck { get; }
        public int Tokens { get; }
        public IReadOnlyList<EnemyData> Enemies { get; }
        public EnemyStrength EnemyStrength { get; }
        // 戦場に並べられる敵の数。超えた分は出さない（生成される敵の控えも含む）
        public int EnemySlotCount { get; }
        // 戦闘の運はすべてここから引く。条件とシードが同じで、同じ操作をすれば、同じ戦闘になる
        public System.Random Random { get; }

        public BattleSetup(
            UnitStatusModel player,
            CardData[] deck,
            bool shuffleDeck,
            int tokens,
            IReadOnlyList<EnemyData> enemies,
            EnemyStrength enemyStrength,
            int enemySlotCount,
            System.Random random)
        {
            Player = player;
            Deck = deck;
            ShuffleDeck = shuffleDeck;
            Tokens = tokens;
            Enemies = enemies;
            EnemyStrength = enemyStrength;
            EnemySlotCount = enemySlotCount;
            Random = random;
        }
    }
}
