using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// テスト用に、戦闘のカードまわりのユースケースを BattleRules と同じ組み合わせで作る。
    /// 引く・積む・実行する・ターンを終えるを1つのテストで続けて行うので、モデルを共有した4つを揃えて渡す（積むまでは司令塔の手順を写した BattleTargetingDriver、実行は本編と同じ QueuedCardRunner）
    /// </summary>
    public sealed class BattleCardRig
    {
        public BattleCardPilesModel Piles { get; }
        public ExecutionQueueModel ExecutionQueue { get; }
        public BattleTokenModel Tokens { get; }
        public BattleDrawUseCase Draw { get; }
        public BattleCardQueueUseCase Queue { get; }
        public BattleTargetingDriver Targeting { get; }
        public TargetChoiceModel Choice => Targeting.Choice;
        public QueuedCardRunner Execute { get; }
        public BattleCardExecuteUseCase ExecuteUseCase { get; }
        public BattleTurnEndUseCase TurnEnd { get; }

        public BattleCardRig(
            UnitStatusModel player,
            CardPileModel deck,
            CardPileModel hand,
            CardPileModel discard,
            ExecutionQueueModel executionQueue,
            CardSelectionModel selection,
            Func<UnitStatusModel, UnitStatusModel> findAlternativeTarget,
            Func<IReadOnlyList<UnitStatusModel>> getLivingOpponents = null,
            CardPileModel purge = null,
            int tokens = 0,
            Func<UnitStatusModel> getPriorityOpponent = null)
        {
            Piles = new BattleCardPilesModel(deck, hand, discard, purge, selection, executionQueue);
            ExecutionQueue = executionQueue;
            Tokens = new BattleTokenModel(tokens);
            var history = new CardHistoryModel();
            var resolver = new BattleTargetResolver(
                player,
                findAlternativeTarget,
                getLivingOpponents,
                getPriorityOpponent);
            // 効果を当てるのは Units なので、シーンと同じく Units のユースケースに当てさせる（敵の並びは使わない）
            var effects = new CardEffectApplyUseCase(
                player,
                resolver,
                new EnemyPartyModel(new BattleEnemy[0]),
                new Random(0));

            Draw = new BattleDrawUseCase(player, Piles);
            Queue = new BattleCardQueueUseCase(player, Piles, Tokens);
            Targeting = new BattleTargetingDriver(Queue, resolver);
            ExecuteUseCase = new BattleCardExecuteUseCase(player, Piles, Tokens, history);
            Execute = new QueuedCardRunner(player, ExecuteUseCase, resolver, effects);
            TurnEnd = new BattleTurnEndUseCase(Piles, history);
        }
    }
}
