using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>
    /// SoundLibrary から引く既定のローダー。読み込みはその場で終わり、手放すものも無い。
    /// SoundLibrary 全体の音量は、ここで各行の音量に掛けて返す。
    /// </summary>
    public sealed class SoundLibraryClipLoader : ISoundClipLoader
    {
        private readonly SoundLibrary _library;

        public SoundLibraryClipLoader(SoundLibrary library)
        {
            _library = library;
        }

        public UniTask PreloadSeAsync(CancellationToken token) => UniTask.CompletedTask;

        public bool TryFindSe(string id, out SeSound sound)
        {
            var entry = _library.FindSe(id);
            if (entry == null)
            {
                sound = default;
                return false;
            }
            float master = _library.SeVolume;
            sound = new SeSound(
                entry.Clip,
                entry.Volume * master,
                entry.PitchJitter,
                entry.Clip2,
                entry.Volume2 * master,
                entry.Delay2);
            return true;
        }

        public UniTask<BgmSound> LoadBgmAsync(string id, CancellationToken token)
        {
            var entry = _library.FindBgm(id);
            return UniTask.FromResult(entry == null ? null : new BgmSound(
                entry.Clip,
                entry.Volume * _library.BgmVolume));
        }

        public void ReleaseBgm(string id)
        {
        }
    }
}
