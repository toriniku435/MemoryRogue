using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// リザルトの大きな文字（ランク・到達階層）の見せ方: 見出しを出して溜め、横一線から開き、残像と走査線を走らせてデコードし、
    /// 確定したら閃光と、段階（tier 0〜3）に応じた輪・放射光・虹色を出す。揺らさない（デジタルに組み上がる見せ方）。
    /// 文字そのもの（でたらめな文字列）は View が書き、ここは位置・色・大きさだけを動かす。Bind を先に呼ぶこと。
    /// </summary>
    [Serializable]
    public sealed class RankDecodeMotion
    {
        private const float CaptionFadeDuration = 0.2f;
        private const float SettleDuration = 0.25f;
        private const float ScrambleStep = 0.035f;
        private const float OpenDuration = 0.12f;
        private const float GhostOffset = 8f;
        private const float RingDuration = 0.7f;
        private const float RingInterval = 0.09f;
        private const float FlashDuration = 0.35f;
        private const float RaysSpeed = 16f;
        // A以上は、確定したあとも時々だけ短くグリッチする（タイトルロゴと同じ考え方）
        private const float IdleGlitchInterval = 3f;
        private const float IdleGlitchDuration = 0.12f;

        // 「ランク」「到達階層」の見出し
        [SerializeField] private CanvasGroup _rankCaption;
        [SerializeField] private RectTransform _rankRoot;
        [SerializeField] private CanvasGroup _rankGroup;
        [SerializeField] private Image _scanBar;
        [SerializeField] private Image _rankRays;
        [SerializeField] private Image[] _rankRings;
        [SerializeField] private Image _screenFlash;

        private static readonly float[] SuspenseByTier = { 0.3f, 0.45f, 0.7f, 1f };
        private static readonly float[] DecodeByTier = { 0.3f, 0.45f, 0.65f, 0.9f };
        private static readonly float[] JitterByTier = { 4f, 6f, 10f, 14f };
        private static readonly float[] FlashByTier = { 0f, 0.08f, 0.15f, 0.25f };
        private static readonly int[] RingsByTier = { 0, 1, 2, 3 };

        [NonSerialized] private Graphic _text;
        [NonSerialized] private Graphic _ghostCyan;
        [NonSerialized] private Graphic _ghostMagenta;
        [NonSerialized] private Vector2 _textOrigin;

        // 文字は View が書き換えるので、参照は View から受け取る
        public void Bind(Graphic text, Graphic ghostCyan, Graphic ghostMagenta)
        {
            _text = text;
            _ghostCyan = ghostCyan;
            _ghostMagenta = ghostMagenta;
            _textOrigin = text.rectTransform.anchoredPosition;
        }

        // 段階が高いほど、溜めもデコードも長い
        public bool IsSuspenseDone(float t, int tier) => t >= SuspenseByTier[tier];

        public bool IsDecodeDone(float t, int tier) => t >= DecodeByTier[tier];

        public bool IsSettled(float t) => t >= SettleDuration;

        public void Hide(Color rankColor)
        {
            _rankCaption.alpha = 0f;
            _rankGroup.alpha = 0f;
            _rankRoot.localScale = Vector3.one;
            _text.color = rankColor;
            SetGhosts(0f, 0f);
            _scanBar.gameObject.SetActive(false);
            _rankRays.color = ColorHelper.WithAlpha(rankColor, 0f);
            _screenFlash.color = ColorHelper.WithAlpha(Color.white, 0f);
            foreach (var ring in _rankRings)
            {
                ring.gameObject.SetActive(false);
            }
        }

        public void ApplySuspense(float t)
        {
            _rankCaption.alpha = Mathf.Clamp01(t / CaptionFadeDuration);
        }

        public void StartDecode(Color rankColor)
        {
            _rankCaption.alpha = 1f;
            _scanBar.gameObject.SetActive(true);
            _scanBar.color = ColorHelper.WithAlpha(rankColor, 0.8f);
        }

        public RankDecodeFrame ApplyDecode(float t, int tier, int textLength)
        {
            float duration = DecodeByTier[tier];
            float open = Mathf.Clamp01(t / OpenDuration);
            _rankRoot.localScale = new Vector3(1f, CrtLineHelper.OpenScale(open, 0.04f), 1f);

            int step = Mathf.FloorToInt(t / ScrambleStep);
            _rankGroup.alpha = step % 3 == 0 ? 0.45f : 1f;

            // 後半で左から1文字ずつ確定する
            int locked = Mathf.FloorToInt(textLength * Mathf.Clamp01((t - duration * 0.4f) / (duration * 0.6f)));

            float amp = JitterByTier[tier] * (1f - Mathf.Clamp01(t / duration));
            float jitter = PixelSnapHelper.Snap(GlitchHelper.StepNoise(step) * amp, 2f);
            _text.rectTransform.anchoredPosition = _textOrigin + new Vector2(jitter, 0f);
            SetGhosts(GhostOffset + Mathf.Abs(jitter), step % 2 == 0 ? 0.7f : 0.35f);

            var area = _rankRoot.rect;
            float y = Mathf.Lerp(area.yMax, area.yMin, Mathf.Clamp01(t / duration));
            _scanBar.rectTransform.anchoredPosition = new Vector2(0f, y);
            return new RankDecodeFrame(step, locked);
        }

        public void ApplyRevealed(int tier, Color rankColor)
        {
            _rankCaption.alpha = 1f;
            _rankRoot.localScale = Vector3.one;
            _rankGroup.alpha = 1f;
            _text.rectTransform.anchoredPosition = _textOrigin;
            _text.color = rankColor;
            SetGhosts(0f, 0f);
            _scanBar.gameObject.SetActive(false);
            for (int i = 0; i < _rankRings.Length; i++)
            {
                _rankRings[i].gameObject.SetActive(i < RingsByTier[tier]);
            }
        }

        public void ApplyAfterReveal(float t, int tier, Color rankColor)
        {
            _screenFlash.color = ColorHelper.WithAlpha(
                Color.white,
                FlashByTier[tier] * (1f - Mathf.Clamp01(t / FlashDuration)));

            for (int i = 0; i < _rankRings.Length; i++)
            {
                var ring = _rankRings[i];
                if (!ring.gameObject.activeSelf) continue;
                float rt = Mathf.Clamp01((t - i * RingInterval) / RingDuration);
                float s = Mathf.Lerp(0.3f, 2.6f + i * 0.4f, EasingHelper.OutQuad(rt));
                ring.rectTransform.localScale = new Vector3(s, s, 1f);
                ring.color = ColorHelper.WithAlpha(rankColor, rt <= 0f ? 0f : (1f - rt));
            }

            if (tier < 2) return;

            _rankRays.rectTransform.localEulerAngles = new Vector3(0f, 0f, -t * RaysSpeed);
            _rankRays.color = ColorHelper.WithAlpha(
                _rankRays.color,
                Mathf.Clamp01(t / 0.3f) * (tier >= 3 ? 0.45f : 0.3f));

            float cycle = Mathf.Repeat(t, IdleGlitchInterval);
            if (t > 1f && cycle < IdleGlitchDuration)
            {
                int step = Mathf.FloorToInt(t / ScrambleStep);
                float jitter = PixelSnapHelper.Snap(GlitchHelper.StepNoise(step) * JitterByTier[tier] * 0.5f, 2f);
                _text.rectTransform.anchoredPosition = _textOrigin + new Vector2(jitter, 0f);
                SetGhosts(GhostOffset, 0.5f);
            }
            else
            {
                _text.rectTransform.anchoredPosition = _textOrigin;
                SetGhosts(0f, 0f);
            }

            var color = tier >= 3 ? Color.HSVToRGB(PulseHelper.Cycle01(t, 0.35f), 0.55f, 1f) : rankColor;
            _text.color = color;
            _rankRays.color = ColorHelper.WithAlpha(color, _rankRays.color.a);
        }

        private void SetGhosts(float offset, float alpha)
        {
            _ghostCyan.rectTransform.anchoredPosition = _textOrigin + new Vector2(-offset, 0f);
            _ghostMagenta.rectTransform.anchoredPosition = _textOrigin + new Vector2(offset, 0f);
            _ghostCyan.color = ColorHelper.WithAlpha(_ghostCyan.color, alpha);
            _ghostMagenta.color = ColorHelper.WithAlpha(_ghostMagenta.color, alpha);
        }
    }

    /// <summary>
    /// デコード中の1フレームで、何文字目まで確定させ、でたらめな文字をいつ入れ替えるか。
    /// </summary>
    public readonly struct RankDecodeFrame
    {
        public int Step { get; }
        public int Locked { get; }

        public RankDecodeFrame(int step, int locked)
        {
            Step = step;
            Locked = locked;
        }
    }
}
