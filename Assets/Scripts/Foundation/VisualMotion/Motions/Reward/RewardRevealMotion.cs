using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 報酬ウインドウで報酬が現れる見た目。カードは放射光を背負って横一線からチラつきながら開き、白く光ってから落ち着き、
    /// 開き終えた縁はレアリティの色でゆっくり脈打つ。カードが無いときは放射光だけ（勝ちはトークンの金、負けは支援の緑）。
    /// </summary>
    [Serializable]
    public sealed class RewardRevealMotion
    {
        [SerializeField] private RectTransform _card;
        [SerializeField] private Image _cardGlow;
        [SerializeField] private Image _cardFlash;
        [SerializeField] private Image _rays;

        [SerializeField] private Color _tokenRaysColor = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _backupRaysColor = new Color(0.62f, 1f, 0.2f, 1f);
        [SerializeField][Range(0f, 1f)] private float _raysAlpha = 0.28f;
        [SerializeField] private float _raysSpeed = 18f;
        [SerializeField][Min(0.01f)] private float _cardOpenDuration = 0.22f;
        [SerializeField][Min(0.01f)] private float _flashDuration = 0.4f;
        [SerializeField] private PulseSettings _glowPulse = new PulseSettings(PulseShape.Wave, 3f, 0.55f);

        [NonSerialized] private Color _glowColor;

        // cardColor はカードのレアリティの色。カードが無いときは使わない
        public void Prepare(bool hasCard, bool isVictory, Color cardColor, Vector2 cardPosition, Vector2 raysPosition)
        {
            _card.gameObject.SetActive(hasCard);
            _card.anchoredPosition = cardPosition;
            _glowColor = cardColor;
            var raysColor = hasCard ? _glowColor : (isVictory ? _tokenRaysColor : _backupRaysColor);
            _rays.rectTransform.anchoredPosition = raysPosition;
            _rays.color = ColorHelper.WithAlpha(raysColor, 0f);
            ApplyReveal(0f);
        }

        public void SpinRays(float time)
        {
            _rays.rectTransform.localEulerAngles = new Vector3(0f, 0f, -time * _raysSpeed);
        }

        // 0 以下ならまだ何も見せない
        public void ApplyReveal(float t)
        {
            float open = Mathf.Clamp01(t / _cardOpenDuration);
            bool flicker = open < 1f && Mathf.FloorToInt(t * 40f) % 3 == 0;

            _card.localScale = new Vector3(1f, CrtLineHelper.OpenScale(open, 0.03f), 1f);
            _cardGlow.color = ColorHelper.WithAlpha(_glowColor, t > 0f ? (flicker ? 0.3f : 1f) : 0f);

            float flash = t <= 0f ? 0f : 1f - Mathf.Clamp01(t / _flashDuration);
            _cardFlash.color = ColorHelper.WithAlpha(Color.white, flash * flash);

            _rays.color = ColorHelper.WithAlpha(_rays.color, Mathf.Clamp01(t / 0.3f) * _raysAlpha);
        }

        public void ApplyRevealed()
        {
            ApplyReveal(Mathf.Max(_cardOpenDuration, _flashDuration, 0.3f));
        }

        public void ApplyIdle(float time)
        {
            if (!_card.gameObject.activeSelf) return;
            _cardGlow.color = ColorHelper.WithAlpha(_glowColor, _glowPulse.Evaluate(time));
        }
    }
}
