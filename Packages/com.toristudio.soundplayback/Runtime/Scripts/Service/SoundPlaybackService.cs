using System;

namespace ToriStudio.SoundPlayback
{
    /// <summary>
    /// どのバックエンドでも変わらない決まりごと。同じ曲への切り替えと空の ID は伝えず（シーンを行き来しても曲が頭に戻らない）、
    /// 音量は 0〜1 に収めて、変わったときだけ伝える。
    /// </summary>
    internal sealed class SoundPlaybackService
    {
        private readonly ISoundBackend _backend;
        private readonly float?[] _volumes = new float?[Enum.GetValues(typeof(SoundCategory)).Length];
        private string _currentBgm;

        public SoundPlaybackService(ISoundBackend backend)
        {
            _backend = backend;
        }

        public void PlaySe(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            _backend.PlaySe(id);
        }

        public void StopSe(string id)
        {
            if (string.IsNullOrEmpty(id)) return;
            _backend.StopSe(id);
        }

        public void PlayBgm(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                id = null;
            }
            if (id == _currentBgm) return;
            _currentBgm = id;
            _backend.PlayBgm(id);
        }

        public void SetVolume(SoundCategory category, float volume)
        {
            volume = Math.Clamp(volume, 0f, 1f);
            int index = (int)category;
            if (_volumes[index] == volume) return;
            _volumes[index] = volume;
            _backend.SetVolume(category, volume);
        }
    }
}
