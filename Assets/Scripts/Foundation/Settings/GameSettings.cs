using System;

namespace ToriStudio.MemoryRogue.Foundation.Settings
{
    /// <summary>
    /// ゲーム全体の設定。起動時に GameSettingsRepository（settings.json）から読み、オプションで反映したときに書き出す。
    /// 画面モードと言語は値を持つだけで、当てるのは GameSettingsApplier。
    /// </summary>
    public sealed class GameSettings
    {
        public const float MinBattleSpeed = 0.5f;
        public const float MaxBattleSpeed = 3f;
        public const float DefaultBattleSpeed = 1.5f;

        public const float DefaultVolume = 1f;
        public const bool DefaultFullscreen = true;

        // 待ち時間を割る倍率（1 で元の長さ、2 で半分）
        public float BattleSpeed { get; private set; } = DefaultBattleSpeed;

        // 音ごとの音量と全体の調整（SoundLibrary）に掛ける
        public float BgmVolume { get; private set; } = DefaultVolume;

        // 0〜1
        public float SeVolume { get; private set; } = DefaultVolume;

        // 空ならローカライズの既定の選び方に任せる
        public string LocaleCode { get; private set; } = "";

        public bool Fullscreen { get; private set; } = DefaultFullscreen;

        // 見たことがあれば、新しく始めたときに「見ますか？」を聞かない
        public bool HasSeenTutorial { get; private set; }

        public void SetBattleSpeed(float speed)
        {
            BattleSpeed = Math.Clamp(speed, MinBattleSpeed, MaxBattleSpeed);
        }

        public void SetBgmVolume(float volume)
        {
            BgmVolume = Math.Clamp(volume, 0f, 1f);
        }

        public void SetSeVolume(float volume)
        {
            SeVolume = Math.Clamp(volume, 0f, 1f);
        }

        public void SetLocaleCode(string code)
        {
            LocaleCode = code ?? "";
        }

        public void SetFullscreen(bool fullscreen)
        {
            Fullscreen = fullscreen;
        }

        public void SetHasSeenTutorial(bool seen)
        {
            HasSeenTutorial = seen;
        }
    }
}
