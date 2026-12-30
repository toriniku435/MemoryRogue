using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘1回分のモデルとユースケースを、始まりの条件（BattleSetup）から組み立てて持つ。画面は要らない。
    /// 組み立てるだけで、どの順に進めるかは BattleProgress。
    /// </summary>
    public sealed class BattleRules
    {
        public UnitStatusModel Player { get; }
        public BattleCardPilesModel Piles { get; }
        public BattleTokenModel Tokens { get; }
        public EnemyPartyModel Enemies { get; }
        public PriorityTargetModel PriorityTarget { get; }
        public BattleTargetResolver Targets { get; }
        public System.Random Random { get; }

        public BattleDrawUseCase DrawUseCase { get; }
        public BattleCardQueueUseCase QueueUseCase { get; }
        public BattleCardExecuteUseCase ExecuteUseCase { get; }
        public BattleTurnEndUseCase TurnEndUseCase { get; }
        public CardEffectApplyUseCase EffectUseCase { get; }
        public EnemyActionUseCase EnemyActionUseCase { get; }

        public BattleRules(BattleSetup setup)
        {
            Random = setup.Random;
            Player = setup.Player;
            // 敵が溜めると、満タンでの自己修復で強くなってしまうので、プレイヤーだけ
            Player.CanOvercharge = true;

            Piles = CreatePiles(setup);
            Tokens = new BattleTokenModel(setup.Tokens);
            Enemies = BattleEnemyFactory.CreateParty(setup.Enemies, setup.EnemyStrength, setup.EnemySlotCount);
            PriorityTarget = new PriorityTargetModel(Enemies.GetLivingStatuses);
            Targets = new BattleTargetResolver(
                Player,
                Enemies.FindNextLivingTarget,
                Enemies.GetLivingStatuses,
                () => PriorityTarget.Current);

            var history = new CardHistoryModel();
            DrawUseCase = new BattleDrawUseCase(Player, Piles);
            QueueUseCase = new BattleCardQueueUseCase(Player, Piles, Tokens);
            ExecuteUseCase = new BattleCardExecuteUseCase(Player, Piles, Tokens, history);
            TurnEndUseCase = new BattleTurnEndUseCase(Piles, history);
            EffectUseCase = new CardEffectApplyUseCase(Player, Targets, Enemies, Random);
            EnemyActionUseCase = new EnemyActionUseCase(Player, Enemies, EffectUseCase, Random);
        }

        private BattleCardPilesModel CreatePiles(BattleSetup setup)
        {
            var deck = new CardPileModel(setup.Deck);
            // 渡されたデッキは並べた順のままなので、最初の手札が毎回同じにならないよう切っておく
            if (setup.ShuffleDeck)
            {
                deck.Shuffle(Random);
            }
            return new BattleCardPilesModel(
                deck,
                new CardPileModel(new CardData[0]),
                new CardPileModel(new CardData[0]),
                random: Random);
        }
    }
}
