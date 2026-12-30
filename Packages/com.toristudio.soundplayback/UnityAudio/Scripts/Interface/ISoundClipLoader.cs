using System.Threading;
using Cysharp.Threading.Tasks;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>
    /// AudioSourceSoundBackend が鳴らす素材をどこから読むか。効果音は PreloadSeAsync でまとめて読み、TryFindSe で同期に引く。
    /// BGM は LoadBgmAsync で読み、null でなかった読み込み1回につき ReleaseBgm がちょうど1回呼ばれる（数えるのはローダー）。
    /// </summary>
    public interface ISoundClipLoader
    {
        UniTask PreloadSeAsync(CancellationToken token);

        bool TryFindSe(string id, out SeSound sound);

        // その曲が無ければ null
        UniTask<BgmSound> LoadBgmAsync(string id, CancellationToken token);

        void ReleaseBgm(string id);
    }
}
