using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ブロックを、ユニットの前に張られるエネルギーの壁として見せる。値の増減から演出と音、ひびの数を選ぶ。
    /// ブロックの仕組みそのものは知らない。
    /// </summary>
    public sealed class BattleBlockBarrierView : ManagedComponentBase
    {
        // 軽い順に並べる
        [SerializeField] private Graphic[] _cracks;
        [SerializeField] private CommonText _valueText;
        [SerializeField] private ParticleSystem _hitParticle;
        [SerializeField] private ParticleSystem _shatterParticle;
        [SerializeField] private BlockBarrierMotion _motion = new BlockBarrierMotion();

        private int _value;
        // ひびの進み具合の基準（張ってから今までの最大値）
        private int _peak;

        protected override void OnInitialize()
        {
            _motion.Bind();
        }

        protected override void OnUpdate()
        {
            bool shattered = _motion.Tick(MotionTimeHelper.Cap(Time.deltaTime), _value == 0);
            _motion.Apply(_value, _peak);
            if (shattered)
            {
                gameObject.SetActive(false);
            }
        }

        public void SetValue(int value, bool animate)
        {
            _motion.Bind();
            int previous = _value;
            _value = Mathf.Max(0, value);

            if (_value > 0)
            {
                ReactToRemaining(previous, animate);
            }
            else
            {
                ReactToGone(previous, animate);
            }

            if (_valueText != null)
            {
                _valueText.SetText(_value.ToString());
            }
            UpdateCracks();
            _motion.Apply(_value, _peak);
        }

        private void ReactToRemaining(int previous, bool animate)
        {
            if (previous == 0)
            {
                // 新しく張ったので、ひびの基準も張り直す
                _peak = _value;
                gameObject.SetActive(true);
                _motion.StartOpen(animate);
                if (animate)
                {
                    SePlayer.PlaySe(SeId.BlockGain);
                }
                return;
            }

            if (_value > previous)
            {
                _peak = Mathf.Max(_peak, _value);
                if (!animate) return;
                _motion.StartPulse();
                SePlayer.PlaySe(SeId.BlockGain);
                return;
            }

            if (_value == previous || !animate) return;
            _motion.StartHit();
            if (_hitParticle != null)
            {
                _hitParticle.Play();
            }
            SePlayer.PlaySe(SeId.BlockAbsorb);
        }

        private void ReactToGone(int previous, bool animate)
        {
            if (!animate)
            {
                gameObject.SetActive(false);
                return;
            }
            if (previous == 0) return;

            _motion.StartShatter();
            if (_shatterParticle != null)
            {
                _shatterParticle.Play();
            }
            SePlayer.PlaySe(SeId.BlockBreak);
        }

        private void UpdateCracks()
        {
            if (_cracks == null) return;
            float damaged = _peak > 0 ? 1f - (float)_value / _peak : 0f;
            for (int i = 0; i < _cracks.Length; i++)
            {
                float threshold = (i + 1f) / (_cracks.Length + 1f);
                if (_cracks[i] != null)
                {
                    _cracks[i].gameObject.SetActive(_value > 0 && damaged >= threshold);
                }
            }
        }
    }
}
