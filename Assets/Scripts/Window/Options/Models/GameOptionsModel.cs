using System;
using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Foundation.Settings;

namespace ToriStudio.MemoryRogue.Window.Options.Models
{
    /// <summary>
    /// オプションの「編集中の値」。開いたときの値（Original*）から変えていき、反映するまで GameSettings には触らない
    /// （キャンセルは編集を捨てるだけで済む）。項目を足すときは、値と Set・既定値を足し、IsDirty / IsDefault の比較にも加える。
    /// </summary>
    public sealed class GameOptionsModel
    {
        // 途中の半端な値を作らないよう、値はここで丸める
        public const float VolumeStep = 0.05f;
        public const float BattleSpeedStep = 0.25f;

private readonly IReadOnlyList<string> _localeCodes;

        public float OriginalBgmVolume { get; }
        public float OriginalSeVolume { get; }
        public float OriginalBattleSpeed { get; }
        public string OriginalLocaleCode { get; }
        public bool OriginalFullscreen { get; }

        public float BgmVolume { get; private set; }
        public float SeVolume { get; private set; }
        public float BattleSpeed { get; private set; }
        public string LocaleCode { get; private set; }
        public bool Fullscreen { get; private set; }

        public bool IsDirty =>
            !Same(
                BgmVolume,
                OriginalBgmVolume) || !Same(SeVolume, OriginalSeVolume) || !Same(BattleSpeed, OriginalBattleSpeed)
            || LocaleCode != OriginalLocaleCode || Fullscreen != OriginalFullscreen;

        // 言語は数えない（戻すと読めない言語になりかねないので、「デフォルトに戻す」でも変えない）
        public bool IsDefault =>
            Same(BgmVolume, GameSettings.DefaultVolume) && Same(SeVolume, GameSettings.DefaultVolume)
            && Same(BattleSpeed, GameSettings.DefaultBattleSpeed) && Fullscreen == GameSettings.DefaultFullscreen;

        private readonly Subject<Unit> _changed = new Subject<Unit>();
        public Observable<Unit> Changed => _changed;

        // 選べる言語に無ければ、先頭の言語として扱う
        public GameOptionsModel(
            float bgmVolume,
            float seVolume,
            float battleSpeed,
            IReadOnlyList<string> localeCodes,
            string localeCode,
            bool fullscreen)
        {
            _localeCodes = localeCodes ?? new string[0];
            OriginalBgmVolume = SnapVolume(bgmVolume);
            OriginalSeVolume = SnapVolume(seVolume);
            OriginalBattleSpeed = SnapSpeed(battleSpeed);
            OriginalLocaleCode = IndexOfLocale(localeCode) >= 0 || _localeCodes.Count == 0 ? localeCode : _localeCodes[0];
            OriginalFullscreen = fullscreen;

            BgmVolume = OriginalBgmVolume;
            SeVolume = OriginalSeVolume;
            BattleSpeed = OriginalBattleSpeed;
            LocaleCode = OriginalLocaleCode;
            Fullscreen = OriginalFullscreen;
        }

        public void SetBgmVolume(float volume) => Change(SnapVolume(volume), BgmVolume, v => BgmVolume = v);
        public void SetSeVolume(float volume) => Change(SnapVolume(volume), SeVolume, v => SeVolume = v);
        public void SetBattleSpeed(float speed) => Change(SnapSpeed(speed), BattleSpeed, v => BattleSpeed = v);

        public void StepLocale(int step)
        {
            if (_localeCodes.Count == 0 || step == 0) return;

            int index = Math.Max(0, IndexOfLocale(LocaleCode));
            int next = ((index + step) % _localeCodes.Count + _localeCodes.Count) % _localeCodes.Count;
            if (_localeCodes[next] == LocaleCode) return;

            LocaleCode = _localeCodes[next];
            _changed.OnNext(Unit.Default);
        }

        public void SetFullscreen(bool fullscreen)
        {
            if (Fullscreen == fullscreen) return;
            Fullscreen = fullscreen;
            _changed.OnNext(Unit.Default);
        }

        // 言語は戻さない
        public void ResetToDefault()
        {
            bool changed = !IsDefault;
            BgmVolume = SnapVolume(GameSettings.DefaultVolume);
            SeVolume = SnapVolume(GameSettings.DefaultVolume);
            BattleSpeed = SnapSpeed(GameSettings.DefaultBattleSpeed);
            Fullscreen = GameSettings.DefaultFullscreen;
            if (changed)
            {
                _changed.OnNext(Unit.Default);
            }
        }

        private int IndexOfLocale(string code)
        {
            for (int i = 0; i < _localeCodes.Count; i++)
            {
                if (_localeCodes[i] == code) return i;
            }
            return -1;
        }

        private void Change(float value, float current, Action<float> set)
        {
            if (Same(value, current)) return;
            set.Invoke(value);
            _changed.OnNext(Unit.Default);
        }

        private float SnapVolume(float volume)
        {
            return (float)Math.Round(Math.Clamp(volume, 0f, 1f) / VolumeStep) * VolumeStep;
        }

        private float SnapSpeed(float speed)
        {
            float clamped = Math.Clamp(speed, GameSettings.MinBattleSpeed, GameSettings.MaxBattleSpeed);
            return (float)Math.Round(clamped / BattleSpeedStep) * BattleSpeedStep;
        }

        private bool Same(float a, float b) => Math.Abs(a - b) < 0.001f;
    }
}
