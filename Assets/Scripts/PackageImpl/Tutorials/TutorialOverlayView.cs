using System;
using R3;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Foundation.Views;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.PackageImpl.Tutorials
{
    /// <summary>
    /// チュートリアルの画面（GameBoot の常駐の部品で、システムのシート）。強調する UI の周りを暗くして穴に枠を出し、
    /// 空いている側に吹き出しを出す。下の要素を押させるので背面の入力は止めない（Block Behind Input はオフ）。
    /// 目印の位置は毎フレーム引き直す。何を出すか・いつ進むかは知らない（TutorialFacade が決める）。
    /// </summary>
    public sealed class TutorialOverlayView : ManagedComponentBase, ITutorialView
    {
        private const float HolePadding = 10f;
        private const float BubbleMargin = 26f;
        private const float ScreenMargin = 24f;

        [SerializeField] private Canvas _canvas;
        [SerializeField] private RectTransform _root;
        // 待つだけの手では隠す
        [SerializeField] private GameObject _visual;
        [SerializeField] private RectTransform _dimTop;
        [SerializeField] private RectTransform _dimBottom;
        [SerializeField] private RectTransform _dimLeft;
        [SerializeField] private RectTransform _dimRight;
        [SerializeField] private RectTransform _frame;
        [SerializeField] private ClickArea _clickCatcher;
        // クリックで進む手では、吹き出しを押しても次へ進む
        [SerializeField] private ClickArea _bubbleClickArea;
        [SerializeField] private RectTransform _bubble;
        [SerializeField] private CommonText _bubbleText;
        [SerializeField] private CommonText _nextHint;
        [SerializeField] private CommonText _counterText;
        [SerializeField] private CommonButton _skipButton;
        [SerializeField] private CommonText _skipLabel;
        [SerializeField] private TutorialOverlayMotion _motion = new TutorialOverlayMotion();

        private Func<RectTransform> _target;
        private TutorialBubbleSide _side;
        private bool _hasStep;
        private bool _clickToAdvance;
        // スキップの確認ウインドウを出している間は引っ込めて、下の画面を触れるようにする
        private bool _suspended;
        private readonly Vector3[] _corners = new Vector3[4];

        public event Action NextRequested;

        public event Action SkipRequested;

        protected override void OnInitialize()
        {
            _motion.Bind(_bubble);
            _clickCatcher.Clicked.Subscribe(_ => HandleClicked());
            if (_bubbleClickArea != null)
            {
                _bubbleClickArea.Clicked.Subscribe(_ => HandleBubbleClicked());
            }
            _skipButton.RegisterClick(HandleSkip);
            HideStep();
        }

        protected override void OnLateUpdate()
        {
            if (!_hasStep) return;
            // 場面の切り替えの間は、遷移の覆い（チュートリアルより上のシステムのシート）が隠す
            bool show = !_suspended;
            if (_visual.activeSelf != show)
            {
                _visual.SetActive(show);
            }
            if (!show) return;

            Layout();
            _motion.Tick(Time.unscaledDeltaTime, Time.unscaledTime);
        }

        public void SetLabels(string skip, string next)
        {
            _skipLabel.SetText(skip);
            _nextHint.SetText(next);
        }

        // target は毎フレーム引き直す（null なら強調しない）。clickToAdvance でなければ穴の中だけ操作できる
        public void ShowStep(
            Func<RectTransform> target,
            string text,
            TutorialBubbleSide side,
            bool clickToAdvance,
            string counter)
        {
            _target = target;
            _side = side;
            _hasStep = true;
            _clickToAdvance = clickToAdvance;
            _bubbleText.SetText(text);
            _counterText.SetText(counter);
            _nextHint.gameObject.SetActive(clickToAdvance);
            _clickCatcher.gameObject.SetActive(clickToAdvance);
            _motion.OpenBubble();
            LayoutRebuilder.ForceRebuildLayoutImmediate(_bubble);
            Layout();
        }

        public void HideStep()
        {
            _hasStep = false;
            _target = null;
            _visual.SetActive(false);
        }

        public void Clear()
        {
            _suspended = false;
            HideStep();
        }

        public void SetSuspended(bool suspended)
        {
            _suspended = suspended;
            if (suspended)
            {
                _visual.SetActive(false);
            }
        }

        private void HandleClicked()
        {
            if (_hasStep)
            {
                NextRequested?.Invoke();
            }
        }

        // 吹き出しは画面の手前にあって奥のクリックを受け止めてしまうので、クリックで進む手ならここでも進める
        private void HandleBubbleClicked()
        {
            if (_hasStep && _clickToAdvance)
            {
                NextRequested?.Invoke();
            }
        }

        private void HandleSkip()
        {
            SkipRequested?.Invoke();
        }

        private void Layout()
        {
            var size = _root.rect.size;
            float halfW = size.x / 2f, halfH = size.y / 2f;
            var targetRect = _target?.Invoke();
            Rect hole = default;
            bool hasHole = targetRect != null && targetRect.gameObject.activeInHierarchy && TryGetLocalRect(
                targetRect,
                out hole);

            if (!hasHole)
            {
                // 強調するものが無い（まだ出ていない）: 全体を暗くして吹き出しを真ん中に。
                // 出来事を待つ手なら、操作できないと進めないので暗くしない
                bool dim = _clickCatcher.gameObject.activeSelf;
                SetDim(_dimTop, -halfW, halfW, -halfH, halfH, dim);
                SetDim(_dimBottom, 0, 0, 0, 0, false);
                SetDim(_dimLeft, 0, 0, 0, 0, false);
                SetDim(_dimRight, 0, 0, 0, 0, false);
                _frame.gameObject.SetActive(false);
                PlaceBubble(new Rect(0, 0, 0, 0), centered: true, halfW, halfH);
                return;
            }

            hole = new Rect(
                hole.xMin - HolePadding,
                hole.yMin - HolePadding,
                hole.width + HolePadding * 2,
                hole.height + HolePadding * 2);
            SetDim(_dimTop, -halfW, halfW, hole.yMax, halfH, true);
            SetDim(_dimBottom, -halfW, halfW, -halfH, hole.yMin, true);
            SetDim(_dimLeft, -halfW, hole.xMin, hole.yMin, hole.yMax, true);
            SetDim(_dimRight, hole.xMax, halfW, hole.yMin, hole.yMax, true);
            _frame.gameObject.SetActive(true);
            _frame.anchoredPosition = hole.center;
            _frame.sizeDelta = hole.size + new Vector2(12f, 12f);
            PlaceBubble(hole, centered: false, halfW, halfH);
        }

        private void SetDim(RectTransform dim, float xMin, float xMax, float yMin, float yMax, bool active)
        {
            bool show = active && xMax > xMin && yMax > yMin;
            if (dim.gameObject.activeSelf != show)
            {
                dim.gameObject.SetActive(show);
            }
            if (!show) return;
            dim.anchoredPosition = new Vector2((xMin + xMax) / 2f, (yMin + yMax) / 2f);
            dim.sizeDelta = new Vector2(xMax - xMin, yMax - yMin);
        }

        private void PlaceBubble(Rect hole, bool centered, float halfW, float halfH)
        {
            var bubbleSize = _bubble.rect.size;
            Vector2 pos;
            if (centered)
            {
                pos = Vector2.zero;
            }
            else
            {
                var side = _side;
                if (side == TutorialBubbleSide.Auto)
                {
                    float below = hole.yMin - (-halfH);
                    float above = halfH - hole.yMax;
                    float right = halfW - hole.xMax;
                    float left = hole.xMin - (-halfW);
                    float needV = bubbleSize.y + BubbleMargin + ScreenMargin;
                    float needH = bubbleSize.x + BubbleMargin + ScreenMargin;
                    side = below >= needV ? TutorialBubbleSide.Below
                        : above >= needV ? TutorialBubbleSide.Above
                        : right >= needH ? TutorialBubbleSide.Right
                        : TutorialBubbleSide.Left;
                }

                switch (side)
                {
                    case TutorialBubbleSide.Above:
                        pos = new Vector2(hole.center.x, hole.yMax + BubbleMargin + bubbleSize.y / 2f);
                        break;
                    case TutorialBubbleSide.Left:
                        pos = new Vector2(hole.xMin - BubbleMargin - bubbleSize.x / 2f, hole.center.y);
                        break;
                    case TutorialBubbleSide.Right:
                        pos = new Vector2(hole.xMax + BubbleMargin + bubbleSize.x / 2f, hole.center.y);
                        break;
                    default:
                        pos = new Vector2(hole.center.x, hole.yMin - BubbleMargin - bubbleSize.y / 2f);
                        break;
                }
            }

            pos.x = Mathf.Clamp(
                pos.x,
                -halfW + ScreenMargin + bubbleSize.x / 2f,
                halfW - ScreenMargin - bubbleSize.x / 2f);
            pos.y = Mathf.Clamp(
                pos.y,
                -halfH + ScreenMargin + bubbleSize.y / 2f,
                halfH - ScreenMargin - bubbleSize.y / 2f);
            _bubble.anchoredPosition = pos;
        }

        // キャンバスやカメラが違ってもよいよう、目印の四隅を画面座標を経てこのキャンバスの座標へ直す
        private bool TryGetLocalRect(RectTransform target, out Rect rect)
        {
            rect = default;
            var targetCanvas = target.GetComponentInParent<Canvas>();
            if (targetCanvas == null) return false;
            targetCanvas = targetCanvas.rootCanvas;
            var targetCamera = targetCanvas.worldCamera;
            var myCamera = _canvas.worldCamera;

            target.GetWorldCorners(_corners);
            Vector2 min = new Vector2(
                float.MaxValue,
                float.MaxValue), max = new Vector2(float.MinValue, float.MinValue);
            foreach (var corner in _corners)
            {
                var screen = RectTransformUtility.WorldToScreenPoint(targetCamera, corner);
                if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _root,
                    screen,
                    myCamera,
                    out var local)) return false;
                min = Vector2.Min(min, local);
                max = Vector2.Max(max, local);
            }
            rect = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            return rect.width > 1f && rect.height > 1f;
        }
    }
}
