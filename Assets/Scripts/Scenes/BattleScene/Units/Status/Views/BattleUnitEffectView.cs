using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ユニットの HP・状態効果が変わったときの演出（揺れ・色フラッシュ・数字・パーティクル）と、数字の使い回し。
    /// 何を出すかは BattleUnitStatusView から渡される。各参照は未設定でもその演出が出ないだけ。
    /// </summary>
    public sealed class BattleUnitEffectView : ManagedComponentBase
    {
        [Header("揺れ・フラッシュ")]
        [SerializeField] private UnitHitMotion _hitMotion = new UnitHitMotion();
        [SerializeField] private Graphic _flashTarget;

        [Header("数字")]
        [SerializeField] private BattleFloatingNumberView _floatingNumberPrefab;
        [SerializeField] private RectTransform _floatingNumberParent;
        [SerializeField] private UnitFloatingTextMotion _textMotion = new UnitFloatingTextMotion();

        [Header("パーティクル")]
        [SerializeField] private ParticleSystem _damageParticle;
        [SerializeField] private ParticleSystem _healParticle;

        // あればフラッシュと倒れたときの色はそちらに掛け、無ければ _flashTarget に掛ける
        private IUnitVisual _colorTarget;

        private readonly List<BattleFloatingNumberView> _floatingNumbers = new List<BattleFloatingNumberView>();
        private Color _baseColor = Color.white;

        private bool HasColorTarget => _colorTarget != null || _flashTarget != null;

        protected override void OnInitialize()
        {
            _hitMotion.Initialize();
            if (_flashTarget != null)
            {
                _baseColor = _flashTarget.color;
            }
        }

        protected override void OnUpdate()
        {
            _hitMotion.TickShake(Time.deltaTime);
            if (_hitMotion.TickFlash(Time.deltaTime, _baseColor, out var color))
            {
                ApplyColor(color);
            }
        }

        public void PlayHpChanged(int delta, string cause)
        {
            if (delta == 0) return;

            bool isDamage = delta < 0;
            ShowText(
                UnitFloatingTextMotion.FormatHpDelta(delta),
                cause,
                _textMotion.HpColor(delta),
                _textMotion.NextNumberPosition());
            _hitMotion.Play(isDamage, HasColorTarget);

            var particle = isDamage ? _damageParticle : _healParticle;
            if (particle != null)
            {
                particle.Play();
            }
        }

        public void PlayStatusText(string text, bool isBlocked)
        {
            if (string.IsNullOrEmpty(text)) return;
            ShowText(
                string.Empty,
                text,
                _textMotion.StatusColor(isBlocked),
                _textMotion.NextStatusPosition(Time.unscaledTime));
        }

        // フラッシュの戻り先の色もこれに合わせる
        public void SetBaseColor(Color color)
        {
            _baseColor = color;
            if (!_hitMotion.IsFlashing)
            {
                ApplyColor(color);
            }
        }

        public void SetColorTarget(IUnitVisual visual)
        {
            _colorTarget = visual;
            ApplyColor(_hitMotion.IsFlashing ? _hitMotion.FlashColor : _baseColor);
        }

        private void ApplyColor(Color color)
        {
            if (_colorTarget != null)
            {
                _colorTarget.SetColor(color);
            }
            else if (_flashTarget != null)
            {
                _flashTarget.color = color;
            }
        }

        private void ShowText(string text, string cause, Color color, Vector2 position)
        {
            if (_floatingNumberPrefab == null || _floatingNumberParent == null) return;

            var view = _floatingNumbers.Find(v => !v.IsPlaying);
            if (view == null)
            {
                view = ManagedComponentInitializeHelper.Instantiate(_floatingNumberPrefab, _floatingNumberParent);
                _floatingNumbers.Add(view);
            }
            view.Play(text, cause, color, position);
        }
    }
}
