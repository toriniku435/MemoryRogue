using System;
using UnityEngine;
using UnityEngine.EventSystems;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 実行リストに並ぶ1枚。クリックと左右の入れ替えを知らせ、指している間だけ入れ替えボタンを出す。どこへ置くかは Presenter が決める。
    /// ボタンはこのカードの矩形の内側に置いてある（uGUI の enter/exit は階層をさかのぼるので、子のボタンへ移っても OnPointerExit は飛ばない）
    /// </summary>
    public sealed class QueuedCardView : CardView, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private CommonButton _moveLeftButton;
        [SerializeField] private CommonButton _moveRightButton;
        [SerializeField] private QueuedCardWriteEffectView _writeEffect;
        [SerializeField] private BattleCardMotionView _motion;

        private Action _onClicked;
        private Action<bool> _onHoverChanged;
        private Action _onMoveLeft;
        private Action _onMoveRight;
        private bool _canMoveLeft;
        private bool _canMoveRight;
        private bool _isHovered;
        // タッチでは出入りが指の触れた瞬間と離した瞬間にしか来ないので使わず、矢印はタップで選んだ間（_isPinned）に出す
        private bool _hoverEnabled = true;
        private bool _isPinned;

        public bool IsExiting => _motion != null && _motion.IsExiting;

        protected override void OnInitialize()
        {
            base.OnInitialize();
            // 押された時点の並び順で動かしたいので、デリゲートを都度読み直す
            _moveLeftButton.RegisterClick(() => _onMoveLeft?.Invoke());
            _moveRightButton.RegisterClick(() => _onMoveRight?.Invoke());
        }

        public void Bind(
            CardData cardData,
            Action onClicked,
            Action onMoveLeft,
            Action onMoveRight,
            Action<bool> onHoverChanged)
        {
            _onClicked = onClicked;
            _onHoverChanged = onHoverChanged;
            _onMoveLeft = onMoveLeft;
            _onMoveRight = onMoveRight;
            SetCardData(cardData);
        }

        // 使い回しで取り出したときに、前回の退場の見た目を戻してから置く
        public void Place(Vector2 position)
        {
            if (_motion == null)
            {
                RectTransform.anchoredPosition = position;
                return;
            }
            _motion.ResetForReuse();
            _motion.SnapTo(position);
        }

        public void MoveToSlot(Vector2 position)
        {
            if (_motion != null)
            {
                _motion.MoveTo(position);
            }
            else
            {
                RectTransform.anchoredPosition = position;
            }
            if (_writeEffect != null)
            {
                _writeEffect.PlayRewrite();
            }
        }

        public void PlayExit(Vector2 destination, CardExitStyle style, Action onComplete)
        {
            _isPinned = false;
            SetHovered(false);
            if (_writeEffect != null)
            {
                _writeEffect.Stop();
            }
            if (_motion == null)
            {
                onComplete?.Invoke();
                return;
            }
            _motion.PlayExit(destination, style, 0f, onComplete);
        }

        public void SetMovable(bool canMoveLeft, bool canMoveRight)
        {
            _canMoveLeft = canMoveLeft;
            _canMoveRight = canMoveRight;
            ApplyButtonVisibility();
        }

        public void SetHoverEnabled(bool isEnabled)
        {
            _hoverEnabled = isEnabled;
            if (!isEnabled)
            {
                SetHovered(false);
            }
        }

        public void SetPinned(bool isPinned)
        {
            _isPinned = isPinned;
            ApplyButtonVisibility();
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (IsExiting || !_hoverEnabled) return;
            SetHovered(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHovered(false);
        }

        // ボタンを押した場合はボタン側がクリックを受け取るので、ここには来ない
        public void OnPointerClick(PointerEventData eventData)
        {
            if (IsExiting) return;
            _onClicked?.Invoke();
        }

        // 隠れていた枠が表示された＝実行リストに新しく差し込まれた
        private void OnEnable()
        {
            if (_writeEffect != null)
            {
                _writeEffect.PlayInsert();
            }
        }

        // 使い回しで非アクティブにされたときは OnPointerExit が飛ばないので、ここでホバー状態を落とす
        private void OnDisable()
        {
            _isPinned = false;
            SetHovered(false);
        }

        private void SetHovered(bool isHovered)
        {
            bool changed = _isHovered != isHovered;
            _isHovered = isHovered;
            ApplyButtonVisibility();
            if (changed)
            {
                _onHoverChanged?.Invoke(isHovered);
            }
        }

        private void ApplyButtonVisibility()
        {
            bool showsArrows = _isHovered || _isPinned;
            _moveLeftButton.gameObject.SetActive(showsArrows && _canMoveLeft);
            _moveRightButton.gameObject.SetActive(showsArrows && _canMoveRight);
        }
    }
}
