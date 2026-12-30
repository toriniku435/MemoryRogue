using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 実行中のプレイヤーのカード1つ。何をどの相手に何回当てるかは BattleCardExecuteUseCase が決め、当てるのは CardEffectApplyUseCase。
    /// Take → Prepare → Finish の順に渡す。Prepare より前は当てる中身がまだ決まっていない。
    /// </summary>
    public sealed class PlayerCardExecution
    {
        public CardData Card { get; }
        // 積んだときの対象。倒れていれば当てる側が振り直す
        public UnitStatusModel Target { get; }
        public IReadOnlyList<CardData> PurgeCards { get; }
        public bool RepeatsPrevious => Card.RepeatsPrevious;

        // リドゥなら前のカード。繰り返すものが無い・払えないときは ApplyCount が 0
        public CardData AppliedCard { get; private set; }
        // リドゥは毎回前のカードの対象へ当てる。それ以外は前の回に当てた相手へ続ける
        public UnitStatusModel PreviousTarget { get; private set; }
        public int AppliedPurgeCount { get; private set; }
        public int ApplyCount { get; private set; }
        public int HandCount { get; private set; }

        // 実行すると段の記録が消えるので、成立するかは Prepare で（当てる前に）決めておく
        internal bool IsChainStep { get; private set; }
        internal bool CompletesChain { get; private set; }

        internal PlayerCardExecution(CardData card, UnitStatusModel target, IReadOnlyList<CardData> purgeCards)
        {
            Card = card;
            Target = target;
            PurgeCards = purgeCards;
        }

        internal void SetPlan(
            CardData appliedCard,
            UnitStatusModel previousTarget,
            int appliedPurgeCount,
            int applyCount,
            int handCount,
            bool isChainStep,
            bool completesChain)
        {
            AppliedCard = appliedCard;
            PreviousTarget = previousTarget;
            AppliedPurgeCount = appliedPurgeCount;
            ApplyCount = applyCount;
            HandCount = handCount;
            IsChainStep = isChainStep;
            CompletesChain = completesChain;
        }
    }
}
