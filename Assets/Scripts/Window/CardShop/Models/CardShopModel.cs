using R3;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Window.CardShop.Models
{
    /// <summary>
    /// ショップの左のタブ。パック（何が出るかはお楽しみ）か、カードを選んで1つずつ買うシングルか。
    /// </summary>
    public enum ShopTab
    {
        Packs,
        Singles,
    }

    /// <summary>
    /// ショップの画面の状態（タブ、選択、買う個数）。値段・残りの数・買えるかは CardPurchaseModel に聞くので、
    /// ボタンの活性と実際の購入がズレない。
    /// </summary>
    public sealed class CardShopModel
    {
        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        public CardPurchaseModel Purchase { get; }

        public ShopTab Tab { get; private set; } = ShopTab.Packs;

        // シングルを選んでいるときは null
        public CardPackData SelectedPack { get; private set; }

        // パックを選んでいるときは null
        public CardData SelectedSingle { get; private set; }

        public int Quantity { get; private set; } = 1;

        public int TotalPrice => Quantity *
            (SelectedPack != null ? Purchase.PriceOf(SelectedPack) : Purchase.PriceOfSingle(SelectedSingle));

        public bool CanBuy => CanBuyCount(Quantity);

        public bool CanIncreaseQuantity => CanBuyCount(Quantity + 1);

        public bool CanDecreaseQuantity => Quantity > 1;

        public CardShopModel(CardPurchaseModel purchase)
        {
            Purchase = purchase;
        }

        // 見えていないものを買わないよう、選んでいたものは外す
        public void SetTab(ShopTab tab)
        {
            if (Tab == tab) return;

            Tab = tab;
            Select(null, null);
        }

        public void SelectPack(CardPackData pack)
        {
            if (SelectedPack == pack && SelectedSingle == null) return;
            Select(pack, null);
        }

        public void SelectSingle(CardData card)
        {
            if (SelectedSingle == card && SelectedPack == null) return;
            Select(null, card);
        }

        public void IncreaseQuantity()
        {
            if (!CanIncreaseQuantity) return;

            Quantity++;
            _changed.OnNext(Unit.Default);
        }

        public void DecreaseQuantity()
        {
            if (!CanDecreaseQuantity) return;

            Quantity--;
            _changed.OnNext(Unit.Default);
        }

        public CardData[] Buy()
        {
            if (!CanBuy) return new CardData[0];

            var bought = SelectedPack != null
                ? Purchase.BuyPack(SelectedPack, Quantity)
                : Purchase.BuySingle(SelectedSingle, Quantity);

            // 残りトークン（と残り数）で買える個数に収まるよう、選び直させる
            Quantity = 1;
            _changed.OnNext(Unit.Default);
            return bought;
        }

        private bool CanBuyCount(int quantity)
        {
            return SelectedPack != null
                ? Purchase.CanBuyPack(SelectedPack, quantity)
                : Purchase.CanBuySingle(SelectedSingle, quantity);
        }

        private void Select(CardPackData pack, CardData single)
        {
            SelectedPack = pack;
            SelectedSingle = single;
            Quantity = 1;
            _changed.OnNext(Unit.Default);
        }
    }
}
