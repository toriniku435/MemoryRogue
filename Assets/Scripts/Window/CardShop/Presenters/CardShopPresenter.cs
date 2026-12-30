using System;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.CardShop.Models;
using ToriStudio.MemoryRogue.Window.CardShop.Views;

namespace ToriStudio.MemoryRogue.Window.CardShop.Presenters
{
    /// <summary>
    /// マップの「ショップ」ウインドウ（パック / シングルのタブと購入パネル）を受け持つ Presenter。「買えるか」などはすべてモデルに聞く。
    /// 開くたびに初期化データの Func で今のトークンと持ち物を読んでモデルを作り直し、買うたびに onPurchased で結果を伝える。
    /// 保存先への書き戻しはマップ側の仕事で、この Presenter はリポジトリを知らない。
    /// </summary>
    public sealed class CardShopPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly CardShopWindowView _view;
        private readonly CardShopInitData _data;
        private readonly Action<CardData[], CardData[], int> _onPurchased;

        private CardShopModel _model;
        private IDisposable _modelSubscription;

        public bool IsOpen => _view.IsOpen;

        public CardShopPresenter(CardShopWindowView window, CardShopInitData data)
        {
            _view = window;
            _data = data;
            _onPurchased = data.OnPurchased;
        }

        protected override void OnInitialize()
        {
            _view.CloseClicked.Subscribe(_ => Close()).AddTo(Disposables);

            _view.PackList.Initialize(BindPackItem);
            _view.SingleList.Initialize(BindSingleItem);
            _view.PurchaseView.IncreaseButton.RegisterClick(HandleIncrease);
            _view.PurchaseView.DecreaseButton.RegisterClick(HandleDecrease);
            _view.PurchaseView.BuyButton.RegisterClick(HandleBuy);
            _view.ResultView.CloseButton.RegisterClick(HandleResultClose);
            _view.PackTabButton.RegisterClick(HandlePackTab);
            _view.SingleTabButton.RegisterClick(HandleSingleTab);

            _view.PurchaseView.Hide();
            _view.ResultView.Hide();
            ApplyLabels();
        }

        protected override void OnDispose()
        {
            ReleaseModel();

            _view.PackList.Dispose();
            _view.SingleList.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
            if (_model != null)
            {
                Sync();
            }
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            if (_view.IsOpen) return;
            ReleaseModel();
            _model = new CardShopModel(new CardPurchaseModel(
                _data.Packs,
                _data.GetTokens.Invoke(),
                new System.Random(),
                _data.PriceMultiplier,
                _data.SingleRule,
                _data.GetPurchasedSingles.Invoke(),
                _data.GetOwnedCards.Invoke()));
            _modelSubscription = _model.Changed.Subscribe(_ => HandleModelChanged());

            _view.ResultView.Hide();
            _view.Open();
            _view.PackList.SetItemCount(_model.Purchase.Packs.Count);
            _view.SingleList.SetItemCount(_model.Purchase.Singles.Count);
            _view.PackList.ScrollToStart();
            _view.SingleList.ScrollToStart();
            Sync();
        }

        // 買ったものはその都度伝えてあるので、閉じるだけでよい
        public void Close()
        {
            _view.Close();
        }

        private void ApplyLabels()
        {
            string title = LocalizationHelper.GetUiText(UiTextKey.CardShop);
            _view.TitleText.SetText(title);
            _view.CloseLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Close));
            _view.PurchaseView.BuyLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Buy));
            _view.ResultView.TitleText.SetText(LocalizationHelper.GetUiText(UiTextKey.AcquiredCards));
            _view.ResultView.CloseLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.Close));
            _view.ResultView.RefreshTexts();
        }

        private void ReleaseModel()
        {
            if (_model == null) return;
            _modelSubscription.Dispose();
            _model = null;
        }

        private void Sync()
        {
            _view.TokensText.SetText($"{LocalizationHelper.GetUiText(UiTextKey.Tokens)}  {_model.Purchase.Tokens}");

            SyncTabs();
            _view.PackList.Refresh();
            _view.SingleList.Refresh();
            SyncPurchaseView();
        }

        private void SyncTabs()
        {
            bool packs = _model.Tab == ShopTab.Packs;
            _view.PackTabLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.PackTab));
            _view.SingleTabLabel.SetText(LocalizationHelper.GetUiText(UiTextKey.SingleTab));
            _view.SetPackTabSelected(packs);
            // 見出しの飾りは英語のまま（ローカライズしない）
            _view.ListDeco.SetText(packs ? "// CHIPS" : "// SINGLES");
            _view.PurchaseView.SetEmptyHint(packs ? "// SELECT A CHIP" : "// SELECT A COMMAND");
            _view.PackList.gameObject.SetActive(packs);
            _view.SingleList.gameObject.SetActive(!packs);
        }

        private void SyncPurchaseView()
        {
            if (_model.SelectedPack != null)
            {
                var pack = _model.SelectedPack;
                _view.PurchaseView.Show(
                    CardPackTextHelper.GetName(pack),
                    string.Format(LocalizationHelper.GetUiText(UiTextKey.PackOpeningInfo), pack.CardCount),
                    CardPackTextHelper.GetDescription(pack),
                    pack.Illustration,
                    _model.Quantity,
                    _model.TotalPrice,
                    canIncrease: _model.CanIncreaseQuantity,
                    canDecrease: _model.CanDecreaseQuantity,
                    canBuy: _model.CanBuy);
                return;
            }

            if (_model.SelectedSingle != null)
            {
                var card = _model.SelectedSingle;
                // 例: 「レア  コスト3  残り 2/3  所持 4」
                string info = string.Format(
                    LocalizationHelper.GetUiText(UiTextKey.SingleInfo),
                    RarityName(card.Rarity),
                    card.Cost,
                    _model.Purchase.RemainingOf(card),
                    _model.Purchase.SingleLimit,
                    _model.Purchase.OwnedCountOf(card));
                _view.PurchaseView.Show(
                    CardTextHelper.GetName(card),
                    info,
                    CardTextHelper.GetDescription(card),
                    card.Illustration,
                    _model.Quantity,
                    _model.TotalPrice,
                    canIncrease: _model.CanIncreaseQuantity,
                    canDecrease: _model.CanDecreaseQuantity,
                    canBuy: _model.CanBuy,
                    deckLimit: card.MaxCopiesInDeck,
                    deckLimitLabel: card.MaxCopiesInDeck > 0 ? string.Format(
                        LocalizationHelper.GetUiText(UiTextKey.DeckLimit),
                        card.MaxCopiesInDeck) : null);
                return;
            }

            _view.PurchaseView.Hide();
        }

        private string RarityName(CardRarity rarity)
        {
            switch (rarity)
            {
                case CardRarity.Rare: return LocalizationHelper.GetUiText(UiTextKey.RarityRare);
                case CardRarity.Epic: return LocalizationHelper.GetUiText(UiTextKey.RarityEpic);
                default: return LocalizationHelper.GetUiText(UiTextKey.RarityNormal);
            }
        }

        private void BindPackItem(int index, RectTransform item)
        {
            var pack = _model.Purchase.Packs[index];
            item.GetComponent<CardPackView>().Bind(
                pack,
                CardPackTextHelper.GetName(pack),
                pack == _model.SelectedPack,
                _model.Purchase.PriceOf(pack),
                _model.Purchase.PriceOf(pack) <= _model.Purchase.Tokens,
                HandlePackClicked);
        }

        private void BindSingleItem(int index, RectTransform item)
        {
            var card = _model.Purchase.Singles[index];
            int remaining = _model.Purchase.RemainingOf(card);
            bool soldOut = remaining <= 0;
            string stock = soldOut
                ? LocalizationHelper.GetUiText(UiTextKey.SoldOut)
                : string.Format(LocalizationHelper.GetUiText(UiTextKey.SingleStock), remaining, _model.Purchase.SingleLimit);
            stock += "   " + string.Format(
                LocalizationHelper.GetUiText(UiTextKey.SingleOwned),
                _model.Purchase.OwnedCountOf(card));
            item.GetComponent<SingleCardView>().Bind(
                card,
                CardTextHelper.GetName(card),
                card == _model.SelectedSingle,
                $"{_model.Purchase.PriceOfSingle(card)} TKN",
                _model.Purchase.PriceOfSingle(card) <= _model.Purchase.Tokens,
                stock,
                soldOut,
                HandleSingleClicked);
        }

        private void HandlePackTab()
        {
            if (_model == null) return;
            _model.SetTab(ShopTab.Packs);
        }

        private void HandleSingleTab()
        {
            if (_model == null) return;
            _model.SetTab(ShopTab.Singles);
        }

        private void HandlePackClicked(CardPackData pack)
        {
            if (_model == null) return;
            _model.SelectPack(pack);
        }

        private void HandleSingleClicked(CardData card)
        {
            if (_model == null) return;
            _model.SelectSingle(card);
        }

        private void HandleIncrease()
        {
            if (_model == null) return;
            _model.IncreaseQuantity();
        }

        private void HandleDecrease()
        {
            if (_model == null) return;
            _model.DecreaseQuantity();
        }

        private void HandleBuy()
        {
            if (_model == null || !_view.IsOpen) return;

            bool isSingle = _model.SelectedPack == null;
            var bought = _model.Buy();
            if (bought.Length == 0) return;

            _view.ResultView.Show(bought, HandleResultCardHovered, HandleResultCardUnhovered);
            _onPurchased.Invoke(bought, isSingle ? bought : new CardData[0], _model.Purchase.Tokens);
        }

        private void HandleResultCardHovered(CardData card)
        {
            _view.ResultView.ShowDetail(card);
        }

        private void HandleResultCardUnhovered(CardData card)
        {
            _view.ResultView.HideDetail();
        }

        private void HandleResultClose()
        {
            _view.ResultView.Close();
        }

        private void HandleModelChanged()
        {
            Sync();
        }
    }
}
