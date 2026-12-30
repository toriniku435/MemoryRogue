using UnityEngine;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.Settings;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// ゲーム全体の設定（GameSettings）を settings.json にしまう。改ざんされても困らないので、平文の保存先に人が読める JSON で置く。
    /// 無い・壊れている・新しすぎる版なら初期値から始まる。
    /// </summary>
    public sealed class GameSettingsRepository : SingleLocalDataRepository<GameSettings>
    {
        public const string FileName = "settings.json";

        public GameSettingsRepository(ISaveStore store) : base(FileName, store)
        {
        }

        protected override GameSettings CreateDefault()
        {
            return new GameSettings();
        }

        protected override string Serialize(GameSettings settings)
        {
            var data = new GameSettingsData
            {
                battleSpeed = settings.BattleSpeed,
                bgmVolume = settings.BgmVolume,
                seVolume = settings.SeVolume,
                locale = settings.LocaleCode,
                fullscreen = settings.Fullscreen,
                tutorialSeen = settings.HasSeenTutorial,
            };
            return JsonUtility.ToJson(data, prettyPrint: true);
        }

        protected override bool TryDeserialize(string text, out GameSettings settings)
        {
            settings = null;
            if (!LocalDataJson.TryFromJson(text, FileName, out GameSettingsData data)) return false;
            if (data.version > GameSettingsData.CurrentVersion) return false;

            settings = new GameSettings();
            settings.SetBattleSpeed(data.battleSpeed);
            settings.SetBgmVolume(data.bgmVolume);
            settings.SetSeVolume(data.seVolume);
            settings.SetLocaleCode(data.locale);
            settings.SetFullscreen(data.fullscreen);
            settings.SetHasSeenTutorial(data.tutorialSeen);
            return true;
        }
    }
}
