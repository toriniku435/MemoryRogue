using System;
using System.Collections.Generic;
using System.Linq;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// パックを開けた結果のウインドウ（購入の結果、ファーストビルド）。開封 → 裏向きのカードをレアリティの低い順にめくる、
    /// を見せ、カーソルを合わせたカードを右に大きく出す。何を開けたかは知らず、タイトルとボタンの文字は呼び出し側が入れる。
    /// 演出はどこをクリックしても飛ばせる。登場の動きと喧嘩しないよう、カードの並べ方はスクリプトで決める（Layout Group は使わない）。
    /// </summary>
    public sealed class PackOpeningWindowView : ManagedComponentBase
    {
        [SerializeField] private WindowTransition _transition;
        [SerializeField] private RectTransform _cardArea;
        [SerializeField] private PackOpeningCardView _cardPrefab;
        [SerializeField] private CardDetailView _detailView;
        [SerializeField] private CommonText _titleText;
        [SerializeField] private CommonButton _closeButton;
        [SerializeField] private CommonText _closeLabel;
        [SerializeField] private PackOpeningView _install;
        // カードより手前に置く
        [SerializeField] private ClickArea _skipArea;
        [SerializeField] private GamePalette _palette;

        [SerializeField] private CardRevealMotion _reveal = new CardRevealMotion();

        [SerializeField][Min(0f)] private float _spacing = 18f;
        [SerializeField][Min(0.1f)] private float _maxCardScale = 0.8f;
        // ドット絵フォントが読めなくなる大きさ
        [SerializeField][Min(0f)] private float _minDescriptionScale = 0.67f;

        private readonly List<PackOpeningCardView> _cardViews = new List<PackOpeningCardView>();
        private readonly List<CardData> _cards = new List<CardData>();

        private bool _isSequencing;
        private bool _cardsShown;

        public CommonText TitleText => _titleText;
        public CommonButton CloseButton => _closeButton;
        public CommonText CloseLabel => _closeLabel;

        public bool IsOpen => gameObject.activeSelf && !_transition.IsClosing;

        protected override void OnInitialize()
        {
            if (_skipArea != null)
            {
                _skipArea.Clicked.Subscribe(_ => Skip());
            }
        }

        protected override void OnUpdate()
        {
            if (_reveal.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime)))
            {
                FinishSequence();
            }
        }

        public void Show(IReadOnlyList<CardData> cards, Action<CardData> onHovered, Action<CardData> onUnhovered)
        {
            _transition.PlayOpen();
            _detailView.gameObject.SetActive(false);

            // 良いカードほど後でめくる（同じレアリティは出た順のまま）
            _cards.Clear();
            _cards.AddRange(cards.Select((card, index) => (card, index)).OrderBy(x => (int)x.card.Rarity).ThenBy(x => x.index).Select(x => x.card));
            cards = _cards;

            while (_cardViews.Count < cards.Count)
            {
                var cardView = ManagedComponentInitializeHelper.Instantiate(_cardPrefab, _cardArea);
                _cardViews.Add(cardView);
            }

            Vector2 cardSize = ((RectTransform)_cardPrefab.transform).rect.size;
            float scale = GridFitHelper.FitScale(
                cards.Count,
                _cardArea.rect.size,
                cardSize,
                _spacing,
                _maxCardScale,
                out int columns);

            for (int i = 0; i < _cardViews.Count; i++)
            {
                var view = _cardViews[i];
                bool active = i < cards.Count;
                view.gameObject.SetActive(active);
                if (!active) continue;

                var card = cards[i];
                view.Bind(card, () => onHovered.Invoke(card), () => onUnhovered.Invoke(card));
                view.RectTransform.localScale = new Vector3(scale, scale, 1f);
                view.SetDescriptionVisible(scale >= _minDescriptionScale);
                view.RectTransform.anchoredPosition = GridFitHelper.PositionOf(
                    i,
                    cards.Count,
                    columns,
                    cardSize * scale,
                    _spacing);
                view.gameObject.SetActive(false);
            }

            _closeButton.gameObject.SetActive(false);
            if (_skipArea != null)
            {
                _skipArea.gameObject.SetActive(true);
            }
            _isSequencing = true;
            _cardsShown = false;
            _reveal.Stop();

            int maxTier = cards.Count == 0 ? 0 : cards.Max(card => (int)card.Rarity);
            _install.Play(maxTier, StartReveal);
        }

        public void Hide()
        {
            _isSequencing = false;
            _reveal.Stop();
            _install.Hide();
            _transition.HideImmediate();
        }

        public void Close()
        {
            if (!gameObject.activeSelf || _transition.IsClosing) return;

            int order = 0;
            for (int i = _cardViews.Count - 1; i >= 0; i--)
            {
                if (!_cardViews[i].gameObject.activeSelf) continue;
                _cardViews[i].PlayDisappear(_reveal.DisappearDelay(order));
                order++;
            }
            _detailView.Hide();
            _transition.PlayClose(null);
        }

        public void ShowDetail(CardData cardData)
        {
            _detailView.Show(cardData);
        }

        public void HideDetail()
        {
            _detailView.Hide();
        }

        public void RefreshTexts()
        {
            foreach (var view in _cardViews)
            {
                if (view.gameObject.activeSelf && view.CardData != null)
                {
                    view.SetCardData(view.CardData);
                }
            }
            if (_detailView.gameObject.activeSelf && _detailView.CardData != null)
            {
                _detailView.SetCardData(_detailView.CardData);
            }
        }

        private void StartReveal()
        {
            _install.Hide();
            ShowCards(faceDown: true);

            int count = _cards.Count;
            _reveal.Play(count);
            for (int i = 0; i < count; i++)
            {
                var view = _cardViews[i];
                int tier = (int)_cards[i].Rarity;
                _reveal.NextReveal(tier, out float delay, out float charge);
                var color = _palette.GetColor(_cards[i].Rarity);
                view.PlayReveal(delay, charge, color, tier > 0, () => HandleCardFlipped(view, tier, color));
            }
        }

        private void ShowCards(bool faceDown)
        {
            if (_cardsShown) return;
            _cardsShown = true;
            for (int i = 0; i < _cards.Count; i++)
            {
                _cardViews[i].gameObject.SetActive(true);
                _cardViews[i].PlayAppear(faceDown ? _reveal.AppearDelay(i) : 0f, faceDown);
            }
        }

        private void HandleCardFlipped(PackOpeningCardView view, int tier, Color color)
        {
            SePlayer.PlaySe(SeId.CardFlip);
            _reveal.Burst(view.transform.position, tier, color);
        }

        private void Skip()
        {
            if (!_isSequencing) return;
            SePlayer.PlaySe(SeId.Click);
            _install.Skip();
            ShowCards(faceDown: false);
            for (int i = 0; i < _cards.Count; i++)
            {
                var rarity = _cards[i].Rarity;
                _cardViews[i].RevealImmediately(_palette.GetColor(rarity), rarity > CardRarity.Normal);
            }
            FinishSequence();
        }

        private void FinishSequence()
        {
            _isSequencing = false;
            _reveal.Stop();
            if (_skipArea != null)
            {
                _skipArea.gameObject.SetActive(false);
            }
            _closeButton.gameObject.SetActive(true);
        }
    }
}
