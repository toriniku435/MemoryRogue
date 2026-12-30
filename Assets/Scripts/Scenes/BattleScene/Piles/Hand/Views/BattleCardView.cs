using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札のカードの表示と、クリック・ホバーを Presenter へ流すこと。選べるかどうかの判断は持たない。
    /// 押されたのがどの1枚かは Presenter が View ごとに作るコールバックが知る。動きは _motion に任せる。
    /// 止まってから _onHovered を流すのは、対象一覧へカーソルを動かす途中で隣のカードをかすめても選択が移らないため。
    /// </summary>
    public sealed class BattleCardView : CardView, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private BattleCardMotionView _motion;
        [SerializeField][Min(0f)] private float _hoverDwell = 0.1f;

        [SerializeField] private Graphic _disabledOverlay;
        [SerializeField] private Color _costNormalColor = Color.white;
        [SerializeField] private GamePalette _palette;
        [SerializeField] private GameObject _purgeMark;

        private Action _onClicked;
        private Action _onHovered;
        private Action<bool> _onHoverChanged;
        private bool _isHovered;
        private float _hoverTime;
        private bool _hasReportedHover;

        public bool IsExiting => _motion != null && _motion.IsExiting;

        protected override void OnUpdate()
        {
            if (!_isHovered || _hasReportedHover || IsExiting) return;

            _hoverTime += Time.unscaledDeltaTime;
            if (_hoverTime < _hoverDwell) return;

            _hasReportedHover = true;
            _onHovered?.Invoke();
        }

        public void Bind(CardData cardData, Action onClicked, Action onHovered, Action<bool> onHoverChanged)
        {
            _onClicked = onClicked;
            _onHovered = onHovered;
            _onHoverChanged = onHoverChanged;
            SetCardData(cardData);
        }

        public void ResetForReuse()
        {
            if (_motion != null)
            {
                _motion.ResetForReuse();
            }
        }

        public void MoveTo(Vector2 position)
        {
            if (_motion != null)
            {
                _motion.MoveTo(position);
            }
            else
            {
                RectTransform.anchoredPosition = position;
            }
        }

        public void PlayEnter(Vector2 from, Vector2 to, float delay)
        {
            if (_motion != null)
            {
                _motion.PlayEnter(from, to, delay);
            }
            else
            {
                RectTransform.anchoredPosition = to;
            }
        }

        public void PlayExit(Vector2 destination, CardExitStyle style, float delay, Action onComplete)
        {
            if (_motion == null)
            {
                onComplete?.Invoke();
                return;
            }
            SetHovered(false);
            _motion.PlayExit(destination, style, delay, onComplete);
        }

        public void SetSelected(bool isSelected)
        {
            if (_motion != null)
            {
                _motion.SetSelected(isSelected);
            }
        }

        public void SetPlayable(bool isPlayable, bool isCostShort)
        {
            if (_disabledOverlay != null)
            {
                _disabledOverlay.gameObject.SetActive(!isPlayable);
            }
            CostText.color = isCostShort ? _palette.Unmet : _costNormalColor;
        }

        public void SetPurgeMarked(bool isMarked)
        {
            if (_purgeMark != null)
            {
                _purgeMark.SetActive(isMarked);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsExiting) return;
            _onClicked?.Invoke();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _hoverTime = 0f;
            _hasReportedHover = false;
            SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHovered(false);
        }

        // 使い回しで非表示になると OnPointerExit が来ないので、ここで落とす
        private void OnDisable()
        {
            SetHovered(false);
        }

        private void SetHovered(bool isHovered)
        {
            if (_isHovered == isHovered) return;
            _isHovered = isHovered;
            _onHoverChanged?.Invoke(isHovered);
        }
    }
}
