using UnityEngine;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>BGM 1曲ぶんの素材と音量。ISoundClipLoader.LoadBgmAsync が返す</summary>
    public sealed class BgmSound
    {
        public AudioClip Clip { get; }
        public float Volume { get; }

        public BgmSound(AudioClip clip, float volume)
        {
            Clip = clip;
            Volume = volume;
        }
    }
}
