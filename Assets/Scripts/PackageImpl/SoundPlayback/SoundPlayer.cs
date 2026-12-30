using ToriStudio.LocalData;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Foundation.Sound;
using ToriStudio.MemoryRogue.PackageImpl.LocalData;

namespace ToriStudio.MemoryRogue.PackageImpl.SoundPlayback
{
    /// <summary>
    /// このゲームの BGM と音量の入口。BgmId を値の名前（SoundLibrary の行の名前）にしてパッケージに渡し、設定の音量を伝える。
    /// 効果音は ISePlayer と SeIdExtensions で鳴らす。パッケージは設定を読まないので、設定の音量を変えたら ApplyVolumeSettings を呼ぶこと。
    /// </summary>
    public sealed class SoundPlayer
    {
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
            _soundPlayback.PlayBgm(id == BgmId.None ? null : SoundIdNames.NameOf(id));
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

        private void SetVolumes(float bgm, float se)
        {
            _soundPlayback.SetVolume(SoundCategory.Bgm, bgm);
            _soundPlayback.SetVolume(SoundCategory.Se, se);
        }
    }
}
