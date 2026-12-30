using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 開封演出の前半の全体: 差し込む → 読み込む（光が中身の一番高い段へ上がっていく）→ エピックは 99% で溜める → 光になって弾ける。
    /// 段ごとの色と一番高い段は外から受け取る。パック・光・輪・衝撃それぞれの見た目は各 Motion が持つ。
    /// </summary>
    [Serializable]
    public sealed class PackInstallMotion
    {
        private const int RareTier = 1;
        private const int EpicTier = 2;
        private const float RarePromoteAt = 0.4f;
        private const float EpicPromoteAt = 0.75f;
        private const float HoldProgress = 0.99f;

        [SerializeField] private RectTransform _progressFill;
        [SerializeField] private PackBodyMotion _body;
        [SerializeField] private PackGlowMotion _glow;
        [SerializeField] private PackRingMotion _rings;
        [SerializeField] private PackImpactMotion _impact;
        [SerializeField] private PackTierColors _tierColors;

        [Header("長さ（秒）")]
        [SerializeField][Min(0.01f)] private float _insertDuration = 0.45f;
        [SerializeField][Min(0.01f)] private float _loadDuration = 1.3f;
        [SerializeField][Min(0f)] private float _epicHoldDuration = 0.45f;
        [SerializeField][Min(0.01f)] private float _releaseDuration = 0.35f;

        [NonSerialized] private Color[] _colors;
        [NonSerialized] private int _maxTier;
        [NonSerialized] private int _tier;
        [NonSerialized] private float _phaseTime;
        [NonSerialized] private float _now;
        [NonSerialized] private PackInstallEvent _events;

        public PackInstallPhase Phase { get; private set; }

        // 0〜1
        public float Progress { get; private set; }

        // colors は段（0 ノーマル, 1 レア, 2 エピック）ごとの色、maxTier は中身の一番高い段。time は光の脈打ちに使う
        public void Play(int maxTier, Color[] colors, float time)
        {
            _maxTier = maxTier;
            _colors = colors;
            _tier = 0;
            _now = time;
            _impact.Reset();
            _rings.Reset();
            _body.Show();
            Next(PackInstallPhase.Insert);
            Apply();
        }

        public void Stop()
        {
            Phase = PackInstallPhase.Idle;
            _impact.ClearBurst();
        }

        public PackInstallEvent Tick(float deltaTime, float time)
        {
            if (Phase == PackInstallPhase.Idle) return PackInstallEvent.None;

            _now = time;
            _phaseTime += deltaTime;
            _impact.Tick(deltaTime);
            _rings.Tick(deltaTime);
            _events = PackInstallEvent.None;
            Apply();
            return _events;
        }

        private void Apply()
        {
            switch (Phase)
            {
                case PackInstallPhase.Insert:
                    ApplyInsert();
                    break;
                case PackInstallPhase.Load:
                    ApplyLoad();
                    break;
                case PackInstallPhase.Hold:
                    ApplyHold();
                    break;
                case PackInstallPhase.Release:
                    ApplyRelease();
                    break;
            }

            var color = TierColor();
            _glow.Apply(color, _tier, GlowStage(), _now);
            _rings.Apply(color, _tier);
            _impact.Apply(color);
        }

        private void ApplyInsert()
        {
            float p = Mathf.Clamp01(_phaseTime / _insertDuration);
            _body.ApplyInsert(p);
            SetProgress(0f);
            if (p < 1f) return;
            Pulse(0.6f, 0.35f);
            Next(PackInstallPhase.Load);
            _events |= PackInstallEvent.Inserted;
        }

        private void ApplyLoad()
        {
            float p = Mathf.Clamp01(_phaseTime / _loadDuration);
            float progress = PackOpeningPacingHelper.LoadProgress(p);
            if (_maxTier >= RareTier && _tier < RareTier && progress >= RarePromoteAt)
            {
                Promote(RareTier);
                _events |= PackInstallEvent.PromotedToRare;
            }
            if (_maxTier >= EpicTier && _tier < EpicTier && progress >= EpicPromoteAt)
            {
                Promote(EpicTier);
                _impact.Hit(0f, 1f);
                _events |= PackInstallEvent.PromotedToEpic;
            }
            _body.ApplyCharge(_tier);

            if (p < 1f)
            {
                SetProgress(progress);
                return;
            }
            if (_maxTier >= EpicTier)
            {
                SetProgress(HoldProgress);
                Next(PackInstallPhase.Hold);
                return;
            }
            Release();
        }

        private void ApplyHold()
        {
            SetProgress(HoldProgress);
            _body.ApplyOverflow();
            _impact.Hit(0f, 0.6f);
            if (_phaseTime < _epicHoldDuration) return;
            Release();
        }

        private void ApplyRelease()
        {
            float p = Mathf.Clamp01(_phaseTime / _releaseDuration);
            _body.ApplyRelease(p);
            if (p < 1f) return;
            Phase = PackInstallPhase.Idle;
            _body.Hide();
            _events |= PackInstallEvent.Finished;
        }

        private void Release()
        {
            SetProgress(1f);
            Pulse(1f, 0.6f + _tier * 0.3f);
            _impact.BurstOnRelease(TierColor(), _tier);
            Next(PackInstallPhase.Release);
            _events |= PackInstallEvent.Released;
        }

        private void Promote(int tier)
        {
            _tier = tier;
            Pulse(0.8f, 0.4f + tier * 0.25f);
            _impact.BurstOnPromote(TierColor(), tier);
        }

        private void Pulse(float flash, float shake)
        {
            _impact.Hit(flash, shake);
            _rings.Spawn();
        }

        private PackGlowStage GlowStage()
        {
            if (Phase == PackInstallPhase.Insert) return PackGlowStage.Insert;
            if (Phase == PackInstallPhase.Release) return PackGlowStage.Release;
            return PackGlowStage.Charge;
        }

        private Color TierColor() => _tierColors.Evaluate(_colors[_tier], _tier, _now);

        private void SetProgress(float progress)
        {
            Progress = Mathf.Clamp01(progress);
            if (_progressFill != null)
            {
                _progressFill.anchorMax = new Vector2(Progress, 1f);
            }
        }

        private void Next(PackInstallPhase phase)
        {
            Phase = phase;
            _phaseTime = 0f;
        }
    }
}
