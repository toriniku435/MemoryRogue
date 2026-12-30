using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Window.CardShop.Views
{
    /// <summary>
    /// ショップのウインドウ（CardShopWindow.prefab）。左に一覧（パック / シングルのタブ）、右に購入パネル、右上にトークン。
    /// 買ったものを見せる開封のウインドウ（_resultView）は同じプレハブの中にあり、自分の ScreenSheet で一番上に出る。
    /// 背面のクリックでは閉じない。閉じるボタンで閉じたいことを伝えるだけで、閉じるのは Presenter。
    /// </summary>
    public sealed class CardShopWindowView : WindowViewBase
    {
        [SerializeField] private CommonScrollList _packList;
        [SerializeField] private CommonScrollList _singleList;
        [SerializeField] private CardShopPurchaseView _purchaseView;
        [SerializeField] private PackOpeningWindowView _resultView;

        [SerializeField] private CommonText _tokensText;
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonButton _closeButton;
        [SerializeField] private CommonText _closeLabel;

        [SerializeField] private CommonButton _packTabButton;
        [SerializeField] private CommonText _packTabLabel;
        [SerializeField] private CommonButton _singleTabButton;
        [SerializeField] private CommonText _singleTabLabel;
        [SerializeField] private CommonText _listDeco;
        [SerializeField] private GamePalette _palette;

        private readonly Subject<Unit> _closeClicked = new Subject<Unit>();
        public Observable<Unit> CloseClicked => _closeClicked;

        public CommonScrollList PackList => _packList;
        public CommonScrollList SingleList => _singleList;
        public CardShopPurchaseView PurchaseView => _purchaseView;
        public PackOpeningWindowView ResultView => _resultView;
        public CommonText TokensText => _tokensText;
        public CommonText TitleText => _titleText;
        public CommonText CloseLabel => _closeLabel;
        public CommonButton PackTabButton => _packTabButton;
        public CommonText PackTabLabel => _packTabLabel;
        public CommonButton SingleTabButton => _singleTabButton;
        public CommonText SingleTabLabel => _singleTabLabel;
        public CommonText ListDeco => _listDeco;

        protected override void OnInitialize()
        {
            _closeButton.RegisterClick(HandleClose);
        }

        public void Open()
        {
            PlayOpen();
        }

        public void SetPackTabSelected(bool isPackTab)
        {
            _packTabLabel.color = _palette.GetTabColor(isPackTab);
            _singleTabLabel.color = _palette.GetTabColor(!isPackTab);
        }

        private void HandleClose()
        {
            if (IsOpen)
            {
                _closeClicked.OnNext(Unit.Default);
            }
        }
    }
}
