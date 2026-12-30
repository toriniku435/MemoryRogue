using System;
using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ブロックの壁の動き: 張ると横一線から開き、重ねると膨らみ、吸収すると揺れ、0 になると横に広がりながら潰れて消える。
    /// どれも光ってから戻る。削れるほど薄くなるので、値と張ってからの最大値は View から受け取る
    /// </summary>
    [Serializable]
    public sealed class BlockBarrierMotion
    {
        [SerializeField] private RectTransform _wall;
        [SerializeField] private Graphic _wallGraphic;
        [SerializeField] private Color _wallColor = Color.white;
        [SerializeField] private Color _flashColor = new Color(0.8f, 1f, 1f, 1f);
        [SerializeField][Min(0.01f)] private float _openDuration = 0.18f;
        [SerializeField][Min(0.01f)] private float _hitDuration = 0.25f;
        [SerializeField][Min(0.01f)] private float _shatterDuration = 0.3f;
        [SerializeField] private float _hitShake = 12f;

        [NonSerialized] private bool _isBound;
        [NonSerialized] private Vector2 _wallOrigin;
        [NonSerialized] private float _openTime = float.MaxValue;
        [NonSerialized] private float _hitTime = float.MaxValue;
        [NonSerialized] private float _shatterTime = float.MaxValue;
        [NonSerialized] private float _pulseTime = float.MaxValue;

        /// <summary>
        /// 1フレーム分の計算結果。
        /// </summary>
        public struct Frame
        {
            public Vector2 Scale;
            public Vector2 Offset;
            public float Flash;
            public float Alpha;
        }

        // 動かす前の位置に揺れを足すため、最初に一度覚える
        public void Bind()
        {
            if (_isBound || _wall == null) return;
            _isBound = true;
            _wallOrigin = _wall.anchoredPosition;
        }

        // animate でなければ開く演出は出さず、砕けている途中なら止めるだけ
        public void StartOpen(bool animate)
        {
            _shatterTime = float.MaxValue;
            _openTime = animate ? 0f : float.MaxValue;
        }

        public void StartPulse()
        {
            _pulseTime = 0f;
        }

        public void StartHit()
        {
            _hitTime = 0f;
        }

        public void StartShatter()
        {
            _shatterTime = 0f;
        }

        // 砕け終わったら true を一度だけ返す
        public bool Tick(float deltaTime, bool isGone)
        {
            _openTime += deltaTime;
            _hitTime += deltaTime;
            _pulseTime += deltaTime;
            if (_shatterTime == float.MaxValue) return false;
            _shatterTime += deltaTime;
            if (!isGone || _shatterTime < _shatterDuration) return false;
            _shatterTime = float.MaxValue;
            return true;
        }

        public Frame Evaluate(int value, int peak)
        {
            var frame = new Frame { Scale = Vector2.one, Offset = Vector2.zero, Flash = 0f };

            if (_openTime < _openDuration)
            {
                float p = _openTime / _openDuration;
                frame.Scale.y = CrtLineHelper.OpenScale(p, 0.05f);
                frame.Flash = 1f - p;
            }

            if (_pulseTime < _hitDuration)
            {
                float p = _pulseTime / _hitDuration;
                float s = 1f + 0.08f * PulseHelper.Swell(p);
                frame.Scale *= s;
                frame.Flash = Mathf.Max(frame.Flash, 1f - p);
            }

            if (_hitTime < _hitDuration)
            {
                float p = _hitTime / _hitDuration;
                frame.Offset = GlitchHelper.Shake(_hitShake * (1f - p));
                frame.Flash = Mathf.Max(frame.Flash, 1f - p);
            }

            if (value == 0 && _shatterTime < _shatterDuration)
            {
                float p = _shatterTime / _shatterDuration;
                frame.Scale = new Vector2(Mathf.Lerp(1f, 1.25f, p), Mathf.Lerp(1f, 0.02f, p * p));
                frame.Offset = GlitchHelper.Shake(_hitShake * (1f - p));
                frame.Flash = 1f - p;
            }

            if (value == 0)
            {
                frame.Alpha = 1f - Mathf.Clamp01(_shatterTime / _shatterDuration);
            }
            else
            {
                // 壊れかけに見えるよう、削れるほど少し薄くする
                float integrity = peak > 0 ? Mathf.Clamp01((float)value / peak) : 1f;
                frame.Alpha = Mathf.Lerp(0.55f, 1f, integrity);
            }
            return frame;
        }

        public void Apply(int value, int peak)
        {
            if (_wall == null) return;
            var frame = Evaluate(value, peak);
            _wall.localScale = new Vector3(frame.Scale.x, frame.Scale.y, 1f);
            _wall.anchoredPosition = _wallOrigin + frame.Offset;

            if (_wallGraphic == null) return;
            var color = Color.Lerp(_wallColor, _flashColor, frame.Flash);
            color.a = _wallColor.a * frame.Alpha;
            _wallGraphic.color = color;
        }
    }
}
