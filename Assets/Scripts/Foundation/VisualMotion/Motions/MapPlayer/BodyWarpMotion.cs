using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// キャラクターが転送で消える・戻る見た目。消えるときは横一線に潰れながら明滅して薄れ、
    /// 戻るときは横一線から開く。どちらも明滅は FlickerSettings で決める。
    /// </summary>
    [Serializable]
    public sealed class BodyWarpMotion
    {
        [SerializeField] private RectTransform _body;
        [SerializeField] private CanvasGroup _bodyGroup;
        [SerializeField][Min(1f)] private float _lineStretch = 1.3f;
        [SerializeField][Range(0f, 1f)] private float _lineThickness = 0.04f;
        [SerializeField] private FlickerSettings _departFlicker = new FlickerSettings(0.35f, 0.3f);
        [SerializeField] private FlickerSettings _arriveFlicker = new FlickerSettings(0.35f, 0.4f);

        public void Show()
        {
            Set(1f, 1f, 1f);
        }

        public void ApplyDissolve(float progress)
        {
            Set(
                Mathf.Lerp(1f, _lineStretch, progress),
                Mathf.Lerp(1f, _lineThickness, EasingHelper.InQuad(progress)),
                (1f - progress) * _departFlicker.Evaluate());
        }

        public void ApplyAssemble(float progress)
        {
            float open = EasingHelper.OutQuad(progress);
            float flicker = progress < 0.6f ? _arriveFlicker.Evaluate() : 1f;
            Set(Mathf.Lerp(_lineStretch, 1f, open), Mathf.Lerp(_lineThickness, 1f, open), flicker);
        }

        private void Set(float scaleX, float scaleY, float alpha)
        {
            _body.localScale = new Vector3(scaleX, scaleY, 1f);
            if (_bodyGroup != null)
            {
                _bodyGroup.alpha = alpha;
            }
        }
    }
}
