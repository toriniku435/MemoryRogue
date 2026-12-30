using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// カードを片方のリストからもう片方のパネルへ引いて落とす間の見た目（ゴーストと、落とせるパネルの光）と、どこで離したかの判定。
    /// 今ドラッグしてよいかはウインドウが、落としたカードを移してよいかは Presenter が決める。
    /// </summary>
    public sealed class DeckEditCardDrag
    {
        private readonly Transform _ghostParent;
        private readonly DeckEditDropArea _ownedArea;
        private readonly DeckEditDropArea _deckArea;
        private readonly CardDragMotion _motion;

        private CardData _card;
        private DeckEditDropArea _target;

        // 最初のドラッグで行の写しから作って使い回す
        private DeckEditCardView _ghost;
        private CanvasGroup _ghostGroup;

        public DeckEditCardDrag(
            Transform ghostParent,
            DeckEditDropArea ownedArea,
            DeckEditDropArea deckArea,
            CardDragMotion motion)
        {
            _ghostParent = ghostParent;
            _ownedArea = ownedArea;
            _deckArea = deckArea;
            _motion = motion;
        }

        public bool TryBegin(DeckEditCardView source, PointerEventData eventData)
        {
            if (source.CardData == null) return false;

            bool fromDeck = source.transform.IsChildOf(_deckArea.List);
            if (!fromDeck && !source.transform.IsChildOf(_ownedArea.List)) return false;

            _card = source.CardData;
            _target = fromDeck ? _ownedArea : _deckArea;
            ShowGhost(source);
            _motion.ShowTarget(_target.Highlight);
            Move(eventData);
            return true;
        }

        public void Move(PointerEventData eventData)
        {
            if (_card == null) return;

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                (RectTransform)_ghostParent,
                eventData.position,
                eventData.pressEventCamera,
                out var world))
            {
                _ghost.transform.position = world;
            }
            _motion.SetHovered(_target.Highlight, IsOverTarget(eventData));
        }

        // 落とせる場所で離したときだけ true。どちらにしてもドラッグは終わる
        public bool TryDrop(PointerEventData eventData, out CardData card, out DeckEditDropArea target)
        {
            card = _card;
            target = _target;
            bool dropped = _card != null && IsOverTarget(eventData);
            Cancel();
            return dropped;
        }

        public void Cancel()
        {
            _card = null;
            _target = null;
            if (_ghost != null)
            {
                _ghost.gameObject.SetActive(false);
            }
            _motion.HideTarget(_ownedArea.Highlight);
            _motion.HideTarget(_deckArea.Highlight);
        }

        private void ShowGhost(DeckEditCardView source)
        {
            if (_ghost == null)
            {
                CreateGhost(source);
            }

            var rect = (RectTransform)_ghost.transform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = ((RectTransform)source.transform).rect.size;
            rect.localScale = Vector3.one;
            _motion.ApplyGhost(_ghostGroup);

            // 動くのは1個ずつなので、枚数は x1 と見せる
            _ghost.Bind(source.CardData, 1, false, null);
            _ghost.gameObject.SetActive(true);
            _ghost.transform.SetAsLastSibling();
        }

        // 下のパネルの判定の邪魔をしないよう、入力は受けない
        private void CreateGhost(DeckEditCardView source)
        {
            _ghost = ManagedComponentInitializeHelper.Instantiate(source, _ghostParent);
            _ghost.name = "DragGhost";
            _ghostGroup = _ghost.GetComponent<CanvasGroup>();
            if (_ghostGroup == null)
            {
                _ghostGroup = _ghost.gameObject.AddComponent<CanvasGroup>();
            }
            _ghostGroup.blocksRaycasts = false;
            _ghostGroup.interactable = false;
        }

        private bool IsOverTarget(PointerEventData eventData)
        {
            return _target.Panel.gameObject.activeInHierarchy &&
                   RectTransformUtility.RectangleContainsScreenPoint(
                       _target.Panel,
                       eventData.position,
                       eventData.pressEventCamera);
        }
    }
}
