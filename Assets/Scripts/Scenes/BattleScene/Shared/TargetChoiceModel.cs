using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// 対象を選ばれるのを待っているカード。Piles（浮かせる）・Units（候補一覧と強調）・Monitor（詳細）が読む。
    /// 書くのは Scope の司令塔 BattleTargetingFlow だけで、持つのは BattleModuleFactory。パージする手札の選択は Piles のもの。
    /// </summary>
    public sealed class TargetChoiceModel
    {
        private readonly ReactiveProperty<CardData> _pendingCard = new ReactiveProperty<CardData>();
        public ReadOnlyReactiveProperty<CardData> PendingCard => _pendingCard;

        // 同じカードが手札に複数あるとき、押された1枚を Piles が見分ける番号。中身は Piles にしか意味が無い
        public int HandIndex { get; private set; } = -1;

        public bool IsChoosing => _pendingCard.Value != null;

        public void Begin(CardData card, int handIndex)
        {
            HandIndex = handIndex;
            _pendingCard.Value = card;
        }

        public void Clear()
        {
            _pendingCard.Value = null;
        }
    }
}
