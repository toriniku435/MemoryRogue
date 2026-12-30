using System;
using ToriStudio.LocalData;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback
{
    /// <summary>
    /// このゲームの BGM と音量の入口。BgmId を値の名前（SoundLibrary の行の名前）にしてパッケージに渡し、設定の音量を伝える。
    /// 効果音は ISePlayer と SeIdExtensions で鳴らす。パッケージは設定を読まないので、設定の音量を変えたら ApplyVolumeSettings を呼ぶこと。
    /// </summary>
    public sealed class SoundPlayer
    {
        // 鳴らすたびに ToString で文字列を作らないよう、値の名前を先に並べておく（SeId / BgmId は 0 からの連番）
        private static readonly string[] SeNames = BuildNames<SeId>();
        private static readonly string[] BgmNames = BuildNames<BgmId>();

        private readonly SoundPlaybackFacade _soundPlayback;
        private readonly LocalDataFacade _localData;

        public SoundPlayer(SoundPlaybackFacade soundPlayback, LocalDataFacade localData)
        {
            _soundPlayback = soundPlayback;
            _localData = localData;
        }

        // 同じ曲なら続きをそのまま流す。None で止める
        public void PlayBgm(BgmId id)
        {
            _soundPlayback.PlayBgm(id == BgmId.None ? null : NameOf(id));
        }

        // 設定を変えずにその音量で鳴らす（0〜1）。編集を終えたら EndVolumePreview で設定の値に戻す
        public void PreviewVolumes(float bgm, float se)
        {
            SetVolumes(bgm, se);
        }

        public void EndVolumePreview()
        {
            ApplyVolumeSettings();
        }

        public void ApplyVolumeSettings()
        {
            var settings = _localData.Settings();
            SetVolumes(settings.BgmVolume, settings.SeVolume);
        }

        internal static string NameOf(SeId id) => Lookup(SeNames, (int)id, id);

        internal static string NameOf(BgmId id) => Lookup(BgmNames, (int)id, id);

        private void SetVolumes(float bgm, float se)
        {
            _soundPlayback.SetVolume(SoundCategory.Bgm, bgm);
            _soundPlayback.SetVolume(SoundCategory.Se, se);
        }

        private static string Lookup<TId>(string[] names, int index, TId id) where TId : struct, Enum
        {
            return index >= 0 && index < names.Length && names[index] != null ? names[index] : id.ToString();
        }

        private static string[] BuildNames<TId>() where TId : struct, Enum
        {
            var values = (TId[])Enum.GetValues(typeof(TId));
            int max = 0;
            foreach (var value in values)
            {
                max = Math.Max(max, Convert.ToInt32(value));
            }
            var names = new string[max + 1];
            foreach (var value in values)
            {
                names[Convert.ToInt32(value)] = value.ToString();
            }
            return names;
        }
    }
}
