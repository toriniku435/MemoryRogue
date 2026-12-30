using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Common.Views
{
    /// <summary>
    /// トークンの数字。増えるときは刻みながら上がり、上がりきったらアイコンが弾む（動きは TokenCounterMotion）。
    /// いくつにするかは呼ぶ側が決め、ここは表示・刻みの音・終わりの通知を持つ。
    /// </summary>
    public sealed class TokenCounterView : ManagedComponentBase
    {
        [SerializeField] private CommonText _valueText;
        // {0} に値が入る（"+{0}" なら獲得量の表示になる）
        [SerializeField] private string _format = "{0}";
        // 同じ音の連打は鳴らす側で間引かれる
        [SerializeField] private SeId _tickSe = SeId.TokenTick;
        [SerializeField] private TokenCounterMotion _motion = new TokenCounterMotion();

        private int _to;
        private bool _isCounting;
        private int _shown = int.MinValue;
        private Action _onFinished;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);
            if (_isCounting)
            {
                Show(_motion.AdvanceCount(dt, out bool isDone), playTick: true);
                if (isDone)
                {
                    Finish();
                }
            }
            _motion.TickPulse(dt);
        }

        public void SetValue(int value)
        {
            _isCounting = false;
            _onFinished = null;
            _to = value;
            Show(value, playTick: false);
        }

        // 上がりきったら onFinished を呼ぶ
        public void CountTo(int value, Action onFinished = null)
        {
            int from = _shown == int.MinValue ? 0 : _shown;
            _to = value;
            _onFinished = onFinished;
            _isCounting = from != value;
            if (!_isCounting)
            {
                Finish();
                return;
            }
            _motion.BeginCount(from, value);
        }

        public void Finish()
        {
            if (!_isCounting && _onFinished == null) return;
            _isCounting = false;
            Show(_to, playTick: false);
            _motion.Pulse();

            var onFinished = _onFinished;
            _onFinished = null;
            onFinished?.Invoke();
        }

        private void Show(int value, bool playTick)
        {
            if (value == _shown) return;
            _shown = value;
            _valueText.SetText(string.Format(_format, value));
            if (playTick)
            {
                SePlayer.PlaySe(_tickSe);
            }
        }
    }
}
