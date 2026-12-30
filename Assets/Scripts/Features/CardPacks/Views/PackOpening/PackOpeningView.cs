using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Common.VisualMotion;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Palette;

namespace ToriStudio.MemoryRogue.Features.CardPacks
{
    /// <summary>
    /// 開封演出の前半: パックをソケットに差し込み、読み込みが終わると光になって弾ける。光は中身の一番高いレアリティへ
    /// 段階的に上がる（エピックは 99% で一瞬止まって溜める）。何が出るかを決めるのは CardPackOpener、
    /// 動きは PackInstallMotion で、ここは音と文字を合わせ、終わりを知らせる。
    /// </summary>
    public sealed class PackOpeningView : ManagedComponentBase
    {
        [SerializeField] private RectTransform _root;
        [SerializeField] private CommonText _progressText;
        [SerializeField] private CommonText _statusText;
        [SerializeField] private PackInstallMotion _motion = new PackInstallMotion();
        [SerializeField] private GamePalette _palette;

        private Action _onFinished;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            if (_motion.Phase == PackInstallPhase.Idle) return;

            var events = _motion.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime), Time.unscaledTime);
            ApplyTexts();
            PlaySounds(events);
            if ((events & PackInstallEvent.Finished) == 0) return;

            var callback = _onFinished;
            _onFinished = null;
            callback?.Invoke();
        }

        // maxTier は中身の一番高いレアリティ（0 ノーマル, 1 レア, 2 エピック）
        public void Play(int maxTier, Action onFinished)
        {
            _onFinished = onFinished;
            _root.gameObject.SetActive(true);
            _motion.Play(
                Mathf.Clamp(maxTier, (int)CardRarity.Normal, (int)CardRarity.Epic),
                new[]
                {
                    _palette.GetColor(CardRarity.Normal),
                    _palette.GetColor(CardRarity.Rare),
                    _palette.GetColor(CardRarity.Epic),
                },
                Time.unscaledTime);
            ApplyTexts();
        }

        // 呼び出し側が続きを飛ばすので、onFinished はここでは呼ばない
        public void Skip()
        {
            _onFinished = null;
            Hide();
        }

        public void Hide()
        {
            // 溜めている音が残らないように
            if (_motion.Phase != PackInstallPhase.Idle)
            {
                SePlayer.StopSe(SeId.PackOpenCharge);
            }
            _root.gameObject.SetActive(false);
            _motion.Stop();
        }

        private void PlaySounds(PackInstallEvent events)
        {
            if ((events & PackInstallEvent.Inserted) != 0)
            {
                SePlayer.PlaySe(SeId.PackOpenCharge);
            }
            if ((events & PackInstallEvent.PromotedToRare) != 0)
            {
                SePlayer.PlaySe(SeId.PackOpenPromote);
            }
            if ((events & PackInstallEvent.PromotedToEpic) != 0)
            {
                SePlayer.PlaySe(SeId.PackOpenPromoteEpic);
            }
            if ((events & PackInstallEvent.Released) != 0)
            {
                SePlayer.StopSe(SeId.PackOpenCharge);
            }
        }

        private void ApplyTexts()
        {
            if (_progressText != null)
            {
                _progressText.SetText($"{Mathf.FloorToInt(_motion.Progress * 100f):00}%");
            }
            if (_statusText != null)
            {
                _statusText.SetText(StatusOf(_motion.Phase));
            }
        }

        private string StatusOf(PackInstallPhase phase)
        {
            switch (phase)
            {
                case PackInstallPhase.Insert: return "// INSERTING";
                case PackInstallPhase.Load: return "// INSTALLING";
                case PackInstallPhase.Hold: return "// OVERFLOW";
                default: return "// COMPLETE";
            }
        }
    }
}
