using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ボタンの波紋: カーソルを合わせている間は縁と同じ形の輪が外へ広がり、押すと押した位置から円の波紋がボタンの中に広がって面が光る。
    /// 押せない間はボタン全体を暗くし、輪も出さない。輪と波紋は数個を使い回す（空いている＝一番古いものから）。
    /// </summary>
    [Serializable]
    public sealed class ButtonRippleMotion
    {
        // 押せない間に暗くする対象（ボタン全体）
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField][Range(0f, 1f)] private float _disabledAlpha = 0.4f;
        [SerializeField] private Color _color = new Color(0f, 0.94f, 1f, 1f);

        [Header("カーソルを合わせたときの輪")]
        // アンカーはボタンいっぱい、ピボットは中央に置くこと
        [SerializeField] private RectTransform[] _echoes;
        [SerializeField][Min(0.05f)] private float _echoInterval = 0.55f;
        [SerializeField][Min(0.05f)] private float _echoDuration = 0.6f;
        [SerializeField] private float _echoScale = 1.25f;

        [Header("押したときの波紋")]
        // ボタンの形のマスクの子にしておく
        [SerializeField] private RectTransform _rippleArea;
        [SerializeField] private RectTransform[] _ripples;
        [SerializeField] private Graphic _flash;
        [SerializeField][Min(0.05f)] private float _rippleDuration = 0.55f;
        [SerializeField][Min(0.05f)] private float _flashDuration = 0.2f;

        [NonSerialized] private float[] _echoAges;
        [NonSerialized] private float[] _echoScales;
        [NonSerialized] private float[] _rippleAges;
        // 押した位置ごとに違う
        [NonSerialized] private float[] _rippleMaxSizes;
        [NonSerialized] private bool _isHovered;
        [NonSerialized] private float _echoTimer;
        [NonSerialized] private float _flashAge = float.MaxValue;

        public void Prepare()
        {
            _echoAges = NewAges(_echoes);
            _echoScales = new float[_echoAges.Length];
            _rippleAges = NewAges(_ripples);
            _rippleMaxSizes = new float[_rippleAges.Length];
            Hide();
        }

        public void SetHovered(bool isHovered)
        {
            _isHovered = isHovered;
            if (isHovered)
            {
                _echoTimer = 0f; // 合わせた瞬間に1つ目を出す
            }
        }

        public void Press(Vector2 screenPosition, Camera eventCamera)
        {
            if (_rippleArea != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _rippleArea,
                screenPosition,
                eventCamera,
                out var local))
            {
                int i = OldestIndex(_rippleAges);
                if (i < 0) return;
                var rect = _rippleArea.rect;
                _ripples[i].anchoredPosition = local - rect.center;
                _rippleAges[i] = 0f;
                _rippleMaxSizes[i] = FarthestCornerDistance(rect, local) * 2f;
            }

            _flashAge = 0f;
            SpawnEcho(1.5f);
        }

        public void Tick(float deltaTime, bool isInteractable)
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = isInteractable ? 1f : _disabledAlpha;
            }

            if (_isHovered && isInteractable)
            {
                _echoTimer -= deltaTime;
                if (_echoTimer <= 0f)
                {
                    _echoTimer = _echoInterval;
                    SpawnEcho(1f);
                }
            }

            UpdateEchoes(deltaTime);
            UpdateRipples(deltaTime);
            UpdateFlash(deltaTime);
        }

        public void Hide()
        {
            _isHovered = false;
            if (_echoAges != null)
            {
                for (int i = 0; i < _echoAges.Length; i++)
                {
                    _echoAges[i] = float.MaxValue;
                }
                foreach (var e in _echoes)
                {
                    if (e != null)
                    {
                        e.gameObject.SetActive(false);
                    }
                }
            }
            if (_rippleAges != null)
            {
                for (int i = 0; i < _rippleAges.Length; i++)
                {
                    _rippleAges[i] = float.MaxValue;
                }
                foreach (var r in _ripples)
                {
                    if (r != null)
                    {
                        r.gameObject.SetActive(false);
                    }
                }
            }
            _flashAge = float.MaxValue;
            if (_flash != null)
            {
                _flash.color = new Color(_color.r, _color.g, _color.b, 0f);
            }
        }

        private void SpawnEcho(float strength)
        {
            int i = OldestIndex(_echoAges);
            if (i < 0) return;
            _echoAges[i] = 0f;
            _echoScales[i] = 1f + (_echoScale - 1f) * strength;
        }

        // 縁の形のまま全体を拡大するので、斜めの辺の角度は崩れない
        private void UpdateEchoes(float deltaTime)
        {
            for (int i = 0; i < _echoAges.Length; i++)
            {
                _echoAges[i] += deltaTime;
                float p = _echoAges[i] / _echoDuration;
                bool visible = p < 1f;
                _echoes[i].gameObject.SetActive(visible);
                if (!visible) continue;

                float eased = EasingHelper.OutQuad(p);
                _echoes[i].localScale = Vector3.one * Mathf.Lerp(1f, _echoScales[i], eased);
                SetAlpha(_echoes[i], 0.9f * (1f - p));
            }
        }

        private void UpdateRipples(float deltaTime)
        {
            if (_rippleArea == null) return;
            for (int i = 0; i < _rippleAges.Length; i++)
            {
                _rippleAges[i] += deltaTime;
                float p = _rippleAges[i] / _rippleDuration;
                bool visible = p < 1f;
                _ripples[i].gameObject.SetActive(visible);
                if (!visible) continue;

                // ボタンは背が低く、急に広げると一瞬で上下にはみ出して見えなくなるので、ゆるやかに広げる
                float eased = EasingHelper.OutQuad(p);
                float size = Mathf.Lerp(8f, _rippleMaxSizes[i], eased);
                _ripples[i].sizeDelta = new Vector2(size, size);
                SetAlpha(_ripples[i], 0.8f * (1f - p));
            }
        }

        private void UpdateFlash(float deltaTime)
        {
            if (_flash == null) return;
            _flashAge += deltaTime;
            var color = _color;
            color.a = _flashAge < _flashDuration ? 0.45f * (1f - _flashAge / _flashDuration) : 0f;
            _flash.color = color;
        }

        private void SetAlpha(RectTransform target, float alpha)
        {
            var graphic = target.GetComponent<Graphic>();
            if (graphic == null) return;
            var color = _color;
            color.a = alpha;
            graphic.color = color;
        }

        private float FarthestCornerDistance(Rect rect, Vector2 point)
        {
            float dx = Mathf.Max(Mathf.Abs(point.x - rect.xMin), Mathf.Abs(point.x - rect.xMax));
            float dy = Mathf.Max(Mathf.Abs(point.y - rect.yMin), Mathf.Abs(point.y - rect.yMax));
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        private float[] NewAges(RectTransform[] items)
        {
            var ages = new float[items != null ? items.Length : 0];
            for (int i = 0; i < ages.Length; i++)
            {
                ages[i] = float.MaxValue;
            }
            return ages;
        }

        private int OldestIndex(float[] ages)
        {
            int best = -1;
            float bestAge = -1f;
            for (int i = 0; i < ages.Length; i++)
            {
                if (ages[i] > bestAge)
                {
                    bestAge = ages[i];
                    best = i;
                }
            }
            return best;
        }
    }
}
