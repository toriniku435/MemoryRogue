using R3;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// デッキ編集（コマンドビルド）のウインドウ（DeckEditWindow.prefab）。所持リスト・デッキリスト・拡大表示、デッキのタブとボタンを持つ。
    /// 編集中の誤操作で捨てないよう、背面のクリックでは閉じない。何を並べるか・閉じるかは Presenter が決める。
    /// ドラッグの見た目と離した場所の判定は DeckEditCardDrag に任せ、移してよいかと実際に移すのは Presenter。
    /// </summary>
    public sealed class DeckEditWindowView : WindowViewBase
    {
        [SerializeField] private CommonText _titleText;

        [SerializeField] private CommonScrollList _ownedList;
        [SerializeField] private CommonScrollList _deckList;
        [SerializeField] private DeckEditSubView _subView;

        [SerializeField] private CommonText _ownedHeaderLabel;
        [SerializeField] private CommonText _deckHeaderLabel;
        [SerializeField] private DeckEditCountView _deckCountView;

        [SerializeField] private CommonButton _cancelButton;
        [SerializeField] private CommonText _cancelLabel;
        [SerializeField] private CommonButton _saveButton;
        [SerializeField] private CommonText _saveLabel;
        [SerializeField] private CommonButton _autoButton;
        [SerializeField] private CommonText _autoLabel;

        // アクティブの札とアクティブにするボタンは同じ場所に、どちらか一方を出す
        [SerializeField] private DeckSlotTabView[] _deckTabs;
        [SerializeField] private GameObject _activeLabel;
        [SerializeField] private CommonText _activeLabelText;
        [SerializeField] private CommonButton _activateButton;
        [SerializeField] private CommonText _activateLabel;
        [SerializeField] private CommonButton _clearButton;

        // 並びは DeckEditLayout の順
        [SerializeField] private CommonButton[] _layoutButtons;
        [SerializeField] private CommonText[] _layoutLabels;
        [SerializeField] private RectTransform _ownedPanel;
        [SerializeField] private RectTransform _deckPanel;
        [SerializeField] private RectTransform _deckTabsRoot;
        [SerializeField] private GameObject _deckSummary;
        [SerializeField] private CommonText _deckSummaryName;
        [SerializeField] private DeckEditCountView _deckSummaryCount;
        // 押されたら何をするかは EnemyDetailPresenter が決める
        [SerializeField] private CommonButton _enemyDetailButton;
        [SerializeField] private CommonText _enemyDetailLabel;
        // ポインタが乗ると濃くなる
        [SerializeField] private Graphic _ownedDropHighlight;
        [SerializeField] private Graphic _deckDropHighlight;
        [SerializeField] private CardDragMotion _dragMotion = new CardDragMotion();
        [SerializeField] private GamePalette _palette;

        // 最初に覚える
        private Vector2 _ownedPosition, _ownedSize, _deckPosition, _deckSize, _tabsPosition;
        private bool _layoutCaptured;
        private DeckEditLayout _layout = DeckEditLayout.Both;

        private DeckEditDropArea _deckArea;
        private DeckEditCardDrag _cardDrag;

        private readonly Subject<Unit> _cancelClicked = new Subject<Unit>();
        public Observable<Unit> CancelClicked => _cancelClicked;

        private readonly Subject<Unit> _saveClicked = new Subject<Unit>();
        public Observable<Unit> SaveClicked => _saveClicked;

        private readonly Subject<Unit> _autoClicked = new Subject<Unit>();
        public Observable<Unit> AutoClicked => _autoClicked;

        private readonly Subject<Unit> _activateClicked = new Subject<Unit>();
        public Observable<Unit> ActivateClicked => _activateClicked;

        private readonly Subject<Unit> _clearClicked = new Subject<Unit>();
        public Observable<Unit> ClearClicked => _clearClicked;

        private readonly Subject<int> _deckTabClicked = new Subject<int>();
        public Observable<int> DeckTabClicked => _deckTabClicked;

        private readonly Subject<DeckEditLayout> _layoutClicked = new Subject<DeckEditLayout>();
        public Observable<DeckEditLayout> LayoutClicked => _layoutClicked;

        private readonly Subject<CardData> _cardDroppedToDeck = new Subject<CardData>();
        public Observable<CardData> CardDroppedToDeck => _cardDroppedToDeck;

        private readonly Subject<CardData> _cardDroppedToOwned = new Subject<CardData>();
        public Observable<CardData> CardDroppedToOwned => _cardDroppedToOwned;

        public CommonScrollList OwnedList => _ownedList;
        public CommonButton EnemyDetailButton => _enemyDetailButton;
        public CommonText EnemyDetailLabel => _enemyDetailLabel;
        public CommonScrollList DeckList => _deckList;
        public DeckEditSubView SubView => _subView;
        public DeckEditCountView DeckCountView => _deckCountView;

        public int DeckTabCount => _deckTabs.Length;

        protected override void OnInitialize()
        {
            _cancelButton.RegisterClick(HandleCancel);
            _saveButton.RegisterClick(HandleSave);
            _autoButton.RegisterClick(HandleAuto);
            _activateButton.RegisterClick(HandleActivate);
            _clearButton.RegisterClick(HandleClear);
            foreach (var tab in _deckTabs)
            {
                tab.Clicked.Subscribe(HandleDeckTabClicked);
            }
            for (int i = 0; i < _layoutButtons.Length; i++)
            {
                var layout = (DeckEditLayout)i;
                _layoutButtons[i].RegisterClick(() => HandleLayoutClicked(layout));
            }
            _deckArea = new DeckEditDropArea(_deckList.transform, _deckPanel, _deckDropHighlight);
            _cardDrag = new DeckEditCardDrag(
                Dialog.transform,
                new DeckEditDropArea(_ownedList.transform, _ownedPanel, _ownedDropHighlight),
                _deckArea,
                _dragMotion);
            CaptureLayout();
        }

        protected override void OnClosing()
        {
            CancelCardDrag();
        }

        public void SetLayoutTexts(string[] layoutLabels)
        {
            for (int i = 0; i < _layoutLabels.Length && i < layoutLabels.Length; i++)
            {
                _layoutLabels[i].SetText(layoutLabels[i]);
            }
        }

        // 片方のリストだけのときは、そのパネルを2つのパネルを合わせた範囲に広げ、リストの列数を幅に合わせる。
        public void SetLayout(DeckEditLayout layout)
        {
            CaptureLayout();
            CancelCardDrag();
            _layout = layout;
            float left = _ownedPosition.x - _ownedSize.x / 2f;
            float right = _deckPosition.x + _deckSize.x / 2f;
            var widePosition = new Vector2((left + right) / 2f, _deckPosition.y);
            var wideSize = new Vector2(right - left, _deckSize.y);
            bool ownedWide = layout == DeckEditLayout.OwnedOnly;
            bool deckWide = layout == DeckEditLayout.DeckOnly;

            _ownedPanel.gameObject.SetActive(!deckWide);
            _deckPanel.gameObject.SetActive(!ownedWide);
            _deckSummary.SetActive(ownedWide);

            Place(_ownedPanel, ownedWide ? widePosition : _ownedPosition, ownedWide ? wideSize : _ownedSize);
            Place(_deckPanel, deckWide ? widePosition : _deckPosition, deckWide ? wideSize : _deckSize);
            _deckTabsRoot.anchoredPosition = new Vector2(
                layout == DeckEditLayout.Both ? _tabsPosition.x : widePosition.x,
                _tabsPosition.y);

            if (!deckWide)
            {
                _ownedList.FitColumnsToWidth();
            }
            if (!ownedWide)
            {
                _deckList.FitColumnsToWidth();
            }

            for (int i = 0; i < _layoutLabels.Length; i++)
            {
                _layoutLabels[i].color = _palette.GetTabColor(i == (int)layout);
            }
        }

        public void ShowDeckSummary(string deckName, int count, int max)
        {
            _deckSummaryName.SetText(deckName);
            _deckSummaryCount.SetCount(count, max);
        }

        public void SetTexts(
            string title,
            string ownedHeader,
            string cancel,
            string save,
            string auto,
            string activeLabel,
            string activate)
        {
            _titleText.SetText(title);
            _ownedHeaderLabel.SetText(ownedHeader);
            _cancelLabel.SetText(cancel);
            _saveLabel.SetText(save);
            _autoLabel.SetText(auto);
            _activeLabelText.SetText(activeLabel);
            _activateLabel.SetText(activate);
        }

        // 見出しの横は、アクティブなら札、そうでなければアクティブにするボタン。
        public void ShowDecks(string deckHeader, int selectedIndex, int activeIndex)
        {
            _deckHeaderLabel.SetText(deckHeader);
            for (int i = 0; i < _deckTabs.Length; i++)
            {
                _deckTabs[i].Show(i, i == selectedIndex, i == activeIndex);
            }
            _activeLabel.SetActive(selectedIndex == activeIndex);
            _activateButton.gameObject.SetActive(selectedIndex != activeIndex);
        }

        public void Open()
        {
            PlayOpen();
        }

        // 片方のリストしか見えないときは移す先が無いので、すべて表示のときだけ始める。始めなかったらスクロールとして扱う。
        public bool TryBeginCardDrag(DeckEditCardView source, PointerEventData eventData)
        {
            return IsOpen && _layout == DeckEditLayout.Both && _cardDrag.TryBegin(source, eventData);
        }

        public void DragCard(PointerEventData eventData)
        {
            _cardDrag.Move(eventData);
        }

        public void EndCardDrag(PointerEventData eventData)
        {
            if (!_cardDrag.TryDrop(eventData, out var card, out var target) || !IsOpen) return;
            if (target == _deckArea)
            {
                _cardDroppedToDeck.OnNext(card);
            }
            else
            {
                _cardDroppedToOwned.OnNext(card);
            }
        }

        public void CancelCardDrag()
        {
            _cardDrag.Cancel();
        }

        public void SetClearInteractable(bool interactable)
        {
            _clearButton.interactable = interactable;
        }

        private void CaptureLayout()
        {
            if (_layoutCaptured) return;
            _layoutCaptured = true;
            _ownedPosition = _ownedPanel.anchoredPosition;
            _ownedSize = _ownedPanel.sizeDelta;
            _deckPosition = _deckPanel.anchoredPosition;
            _deckSize = _deckPanel.sizeDelta;
            _tabsPosition = _deckTabsRoot.anchoredPosition;
        }

        private void Place(RectTransform panel, Vector2 position, Vector2 size)
        {
            panel.anchoredPosition = position;
            panel.sizeDelta = size;
        }

        // 閉じている途中の押下は受け付けない
        private void HandleCancel()
        {
            if (IsOpen)
            {
                _cancelClicked.OnNext(Unit.Default);
            }
        }

        private void HandleSave()
        {
            if (IsOpen)
            {
                _saveClicked.OnNext(Unit.Default);
            }
        }

        private void HandleAuto()
        {
            if (IsOpen)
            {
                _autoClicked.OnNext(Unit.Default);
            }
        }

        private void HandleActivate()
        {
            if (IsOpen)
            {
                _activateClicked.OnNext(Unit.Default);
            }
        }

        private void HandleClear()
        {
            if (IsOpen)
            {
                _clearClicked.OnNext(Unit.Default);
            }
        }

        private void HandleDeckTabClicked(int index)
        {
            if (IsOpen)
            {
                _deckTabClicked.OnNext(index);
            }
        }

        private void HandleLayoutClicked(DeckEditLayout layout)
        {
            if (IsOpen)
            {
                _layoutClicked.OnNext(layout);
            }
        }
    }
}
