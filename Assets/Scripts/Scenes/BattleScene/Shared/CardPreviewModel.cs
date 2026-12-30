using R3;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// 詳細を大きく見せているカードと、それを見せている持ち主（owner）。Piles と Units が書き、詳細パネルが読む。
    /// owner を持つのは、隣へ移ったとき「新しい方の Enter → 古い方の Exit」の順で来ても新しい方を消さないため。
    /// タッチでは説明を開いている1つでもあり、状態効果は card を null にして owner だけ持つ。
    /// </summary>
    public sealed class CardPreviewModel
    {
        // 持ち主が先に変わり、カードはそのあと
        private readonly ReactiveProperty<object> _owner = new ReactiveProperty<object>();
        public ReadOnlyReactiveProperty<object> Owner => _owner;

        private readonly ReactiveProperty<CardData> _card = new ReactiveProperty<CardData>();
        public ReadOnlyReactiveProperty<CardData> Card => _card;

        public void Show(object owner, CardData card)
        {
            _owner.Value = owner;
            _card.Value = card;
        }

        // 見せているのがその owner のときだけ消す
        public void Hide(object owner)
        {
            if (_owner.Value != owner || owner == null) return;
            Clear();
        }

        public void Clear()
        {
            _owner.Value = null;
            _card.Value = null;
        }
    }
}
