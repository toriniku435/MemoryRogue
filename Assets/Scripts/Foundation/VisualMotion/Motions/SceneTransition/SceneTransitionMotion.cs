using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// シーン遷移の見た目: 横に割った帯が左右から互い違いに滑り込んで覆い、反対側へ抜けて明ける。動いている間はノイズの帯がチラつく。
    /// 覆った後の「// LOADING」は、待ちが _loadingDelay を超えたときだけ出す（すぐ終わる遷移で一瞬ちらつかないように）。
    /// 文字の書き換え（点滅するカーソル）と入力の受け止めは View が持つ。
    /// </summary>
    [Serializable]
    public sealed class SceneTransitionMotion
    {
        // 上から順に画面の高さを等分した段に置く（アンカーで割るので画面の比率に依らない）
        [SerializeField] private RectTransform[] _slices;
        [SerializeField] private Graphic[] _glitchBars;
        [SerializeField] private Color[] _glitchColors = { Color.cyan, Color.magenta, Color.yellow };

        [Header("ローディング表示")]
        [SerializeField] private CanvasGroup _loadingGroup;
        [SerializeField] private RectTransform _progressFill;
        [SerializeField][Min(0f)] private float _loadingDelay = 0.2f;
        [SerializeField] private FlickerSettings _loadingFlicker = new FlickerSettings(0.4f, 0.3f);

        [Header("時間")]
        [SerializeField][Min(0.01f)] private float _sliceDuration = 0.22f;
        // グリッチっぽくバラバラに入る
        [SerializeField][Min(0f)] private float _sliceStagger = 0.12f;
        [SerializeField][Min(0.01f)] private float _glitchInterval = 0.04f;
        // 帯の位置はアンカー（画面に対する 0〜1）、大きさはピクセル
        [SerializeField] private NoiseBarSettings _noise = new NoiseBarSettings(
            0.6f,
            new Vector2(0f, 1f),
            new Vector2(0f, 1f),
            new Vector2(80f, 480f),
            new Vector2(3f, 10f));

        [NonSerialized] private float[] _delays;
        [NonSerialized] private float[] _directions;
        [NonSerialized] private float _glitchTimer;
        [NonSerialized] private float _time;
        [NonSerialized] private bool _covering;

        public bool IsFinished => _time >= _sliceDuration + _sliceStagger;

        // covering: 画面の外 → 定位置（覆う）/ 定位置 → 反対側の外（明ける）。direction は入ってくる側（-1 左、1 右）
        public static float SliceOffset(float progress, float direction, float width, bool covering)
        {
            float p = Mathf.Clamp01(progress);
            return covering
                ? direction * width * (1f - p) * (1f - p) * (1f - p)
                : -direction * width * p * p;
        }

        public void Begin(bool covering, MotionRandom random = null)
        {
            var r = random ?? MotionRandom.Shared;
            int count = _slices?.Length ?? 0;
            _delays ??= new float[count];
            _directions ??= new float[count];
            for (int i = 0; i < count; i++)
            {
                _delays[i] = r.Range(0f, _sliceStagger);
                _directions[i] = i % 2 == 0 ? -1f : 1f;
            }
            _covering = covering;
            _time = 0f;
        }

        public void Advance(float deltaTime, float width)
        {
            _time += deltaTime;
            ApplySlices(_time, width);
            TickGlitch(deltaTime);
        }

        public void Finish(float width)
        {
            ApplySlices(float.MaxValue, width);
            HideGlitch();
        }

        // waited は覆い終わってからの実時間。文字の書き換えは View
        public bool ApplyLoading(float waited, float progress)
        {
            if (waited < _loadingDelay)
            {
                _loadingGroup.alpha = 0f;
                return false;
            }

            // 出てきた直後は少しチラつかせる（ほかのサイバー演出とそろえる）
            _loadingGroup.alpha = waited - _loadingDelay < 0.12f ? _loadingFlicker.Evaluate() : 1f;
            _progressFill.anchorMax = new Vector2(Mathf.Clamp01(progress), _progressFill.anchorMax.y);
            return true;
        }

        public void HideLoading()
        {
            _loadingGroup.alpha = 0f;
        }

        public void HideGlitch()
        {
            if (_glitchBars == null) return;
            foreach (var bar in _glitchBars)
            {
                bar.gameObject.SetActive(false);
            }
        }

        private void ApplySlices(float time, float width)
        {
            if (_slices == null || _delays == null) return;
            for (int i = 0; i < _slices.Length; i++)
            {
                float p = (time - _delays[i]) / _sliceDuration;
                _slices[i].anchoredPosition = new Vector2(SliceOffset(p, _directions[i], width, _covering), 0f);
            }
        }

        private void TickGlitch(float deltaTime)
        {
            if (_glitchBars == null) return;
            _glitchTimer -= deltaTime;
            if (_glitchTimer > 0f) return;
            _glitchTimer = _glitchInterval;

            foreach (var bar in _glitchBars)
            {
                bool show = _noise.TryScatter(Vector2.one, Vector2.one, _glitchColors, out var noise);
                bar.gameObject.SetActive(show);
                if (!show) continue;
                var rt = bar.rectTransform;
                rt.anchorMin = rt.anchorMax = noise.Position;
                rt.sizeDelta = noise.Size;
                bar.color = noise.Color;
            }
        }
    }
}
