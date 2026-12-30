using UnityEngine;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>
    /// 効果音1つぶんの素材と鳴らし方。鳴らすたびに引くので、ごみを出さないよう struct にしてある。
    /// </summary>
    public readonly struct SeSound
    {
        public readonly AudioClip Clip;
        public readonly float Volume;
        public readonly float PitchJitter;
        public readonly AudioClip Clip2;
        public readonly float Volume2;
        public readonly float Delay2;

        public SeSound(
            AudioClip clip,
            float volume,
            float pitchJitter = 0f,
            AudioClip clip2 = null,
            float volume2 = 1f,
            float delay2 = 0f)
        {
            Clip = clip;
            Volume = volume;
            PitchJitter = pitchJitter;
            Clip2 = clip2;
            Volume2 = volume2;
            Delay2 = delay2;
        }
    }
}
