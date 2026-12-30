using System;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（Piles）と、向け先の司令塔 BattleTargetingFlow とのやりとり: 対象を待っているカードと選ばせる必要があるかを読み、手札で選んだカードを知らせる。
    /// 中身は BattleTargetingFlow が作る。決まった対象で積むのも、司令塔が窓口の Queue を呼んで頼む。
    /// </summary>
    public sealed class BattleCardPilesTargetingAccess
    {
        public ReadOnlyReactiveProperty<CardData> PendingCard { get; }
        public Func<CardData, bool> NeedsTargetChoice { get; }
        // 使えるのは確かめてある。手札の何枚目か（同じカードが複数あるときの見分け）も添える
        public Action<CardData, int> OnPlayRequested { get; }
        public Action<CardData, int> OnTargetChoiceRequested { get; }
        public Action OnTargetChoiceCancelled { get; }

        public BattleCardPilesTargetingAccess(
            ReadOnlyReactiveProperty<CardData> pendingCard,
            Func<CardData, bool> needsTargetChoice,
            Action<CardData, int> onPlayRequested,
            Action<CardData, int> onTargetChoiceRequested,
            Action onTargetChoiceCancelled)
        {
            PendingCard = pendingCard;
            NeedsTargetChoice = needsTargetChoice;
            OnPlayRequested = onPlayRequested;
            OnTargetChoiceRequested = onTargetChoiceRequested;
            OnTargetChoiceCancelled = onTargetChoiceCancelled;
        }
    }
}
