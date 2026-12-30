using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ToriStudio.SoundPlayback.UnityAudio
{
    /// <summary>
    /// AudioSource で鳴らすバックエンド。効果音は数本を順番に使い回し、BGM は2本でクロスフェードする（どれも 2D の音）。
    /// シーンをまたいで残るオブジェクトに付け、Initialize してから SoundPlaybackFacade に渡す。素材は ISoundClipLoader から引く。
    /// </summary>
    public sealed class AudioSourceSoundBackend : MonoBehaviour, ISoundBackend
    {
        private const int VoiceCount = 10;

        [SerializeField] private SoundLibrary _library;
        [SerializeField][Min(0f)] private float _bgmCrossfade = 0.8f;
        // 同じ効果音をこれより短い間隔では重ねない（ホバーの連続などで音が団子にならないように）
        [SerializeField][Min(0f)] private float _seMinInterval = 0.04f;

        private ISoundClipLoader _loader;
        private readonly CancellationTokenSource _lifetime = new CancellationTokenSource();

        private AudioSource[] _voices;
        private string[] _voiceIds;
        private int _nextVoice;
        private readonly Dictionary<string, float> _lastPlayed = new Dictionary<string, float>();
        private float _seVolume = 1f;

        private AudioSource[] _bgmSources;
        private readonly string[] _bgmSourceIds = new string[2];
        private int _activeBgm;
        // 切り替えるたびに増やす。読み込みの途中で次の切り替えが来たら、遅れて届いた曲は鳴らさずに手放す
        private int _bgmRequest;
        // 今の曲の音量（設定の BGM 音量を掛ける前）
        private float _currentBgmVolume;
        private float _bgmVolume = 1f;
        private float _fadeProgress = 1f;

        // 鳴っている（切り替え先の）曲。テスト用
        internal string ActiveBgmId => _bgmSourceIds[_activeBgm];

        // 素材の読み方を決める。null なら _library を直接引く
        public void Initialize(ISoundClipLoader loader = null)
        {
            _loader = loader ?? (_library != null ? new SoundLibraryClipLoader(_library) : null);
            if (_loader == null)
            {
                Debug.LogError($"{name}: Sound Library もローダーも無いため、音を鳴らしません", this);
                return;
            }
            _voices = new AudioSource[VoiceCount];
            _voiceIds = new string[VoiceCount];
            for (int i = 0; i < VoiceCount; i++)
            {
                _voices[i] = NewSource(loop: false);
            }
            _bgmSources = new[] { NewSource(loop: true), NewSource(loop: true) };
        }

        // 効果音の素材を読み込む。終わるまでは効果音が鳴らないことがある
        public UniTask PreloadAsync(CancellationToken token)
        {
            return _loader == null ? UniTask.CompletedTask : _loader.PreloadSeAsync(token);
        }

        public void PlaySe(string id)
        {
            if (_loader == null || !_loader.TryFindSe(id, out var sound) || sound.Clip == null) return;

            float now = Time.unscaledTime;
            if (_lastPlayed.TryGetValue(id, out float last) && now - last < _seMinInterval) return;
            _lastPlayed[id] = now;

            float pitch = 1f + UnityEngine.Random.Range(-sound.PitchJitter, sound.PitchJitter);
            PlayVoice(id, sound.Clip, sound.Volume * _seVolume, pitch, 0f);
            if (sound.Clip2 != null)
            {
                PlayVoice(id, sound.Clip2, sound.Volume2 * _seVolume, pitch, sound.Delay2);
            }
        }

        public void StopSe(string id)
        {
            if (_voices == null) return;
            for (int i = 0; i < _voices.Length; i++)
            {
                if (_voiceIds[i] == id)
                {
                    _voices[i].Stop();
                }
            }
        }

        public void PlayBgm(string id)
        {
            if (_loader == null) return;
            int request = ++_bgmRequest;
            if (id == null)
            {
                StartCrossfade(null, null);
                return;
            }
            LoadAndPlayBgmAsync(id, request).Forget();
        }

        public void SetVolume(SoundCategory category, float volume)
        {
            if (category == SoundCategory.Bgm)
            {
                _bgmVolume = volume;
            }
            else
            {
                _seVolume = volume;
            }
        }

        // 設定の BGM 音量は毎フレーム掛け直す（オプションで動かしたら、鳴っている曲にもすぐ効く）
        internal void Tick(float deltaTime)
        {
            if (_bgmSources == null) return;
            var next = _bgmSources[_activeBgm];
            if (_fadeProgress >= 1f)
            {
                next.volume = _currentBgmVolume * _bgmVolume;
                return;
            }

            float duration = Mathf.Max(0.01f, _bgmCrossfade);
            _fadeProgress = Mathf.Min(1f, _fadeProgress + Mathf.Min(deltaTime, 1f / 15f) / duration);

            var previous = _bgmSources[1 - _activeBgm];
            next.volume = _currentBgmVolume * _bgmVolume * _fadeProgress;
            previous.volume *= 1f - _fadeProgress;
            if (_fadeProgress >= 1f)
            {
                StopBgmSource(1 - _activeBgm);
            }
        }

        private AudioSource NewSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }

        private void PlayVoice(string id, AudioClip clip, float volume, float pitch, float delay)
        {
            var voice = _voices[_nextVoice];
            _voiceIds[_nextVoice] = id;
            _nextVoice = (_nextVoice + 1) % _voices.Length;
            voice.Stop();
            voice.clip = clip;
            voice.volume = volume;
            voice.pitch = pitch;
            if (delay > 0f)
            {
                voice.PlayDelayed(delay);
            }
            else
            {
                voice.Play();
            }
        }

        private async UniTaskVoid LoadAndPlayBgmAsync(string id, int request)
        {
            BgmSound sound;
            try
            {
                sound = await _loader.LoadBgmAsync(id, _lifetime.Token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception e)
            {
                Debug.LogException(e, this);
                return;
            }

            if (sound == null) return;
            if (request != _bgmRequest || _lifetime.IsCancellationRequested)
            {
                _loader.ReleaseBgm(id);
                return;
            }
            StartCrossfade(id, sound);
        }

        // 切り替え先は、前の曲を流していなかった方の AudioSource。そこに残っている曲（さらに前の、フェード途中の曲）はここで止めて手放す
        private void StartCrossfade(string id, BgmSound sound)
        {
            _activeBgm = 1 - _activeBgm;
            var next = _bgmSources[_activeBgm];
            StopBgmSource(_activeBgm);
            _bgmSourceIds[_activeBgm] = id;
            if (sound != null)
            {
                next.clip = sound.Clip;
                next.volume = 0f;
                next.Play();
                _currentBgmVolume = sound.Volume;
            }
            else
            {
                _currentBgmVolume = 0f;
            }
            _fadeProgress = 0f;
        }

        private void StopBgmSource(int index)
        {
            var source = _bgmSources[index];
            source.Stop();
            source.clip = null;
            var id = _bgmSourceIds[index];
            _bgmSourceIds[index] = null;
            if (id != null)
            {
                _loader.ReleaseBgm(id);
            }
        }

        private void Update()
        {
            Tick(Time.unscaledDeltaTime);
        }

        private void OnDestroy()
        {
            _lifetime.Cancel();
            _lifetime.Dispose();
            if (_bgmSources == null || _loader == null) return;
            for (int i = 0; i < _bgmSources.Length; i++)
            {
                var id = _bgmSourceIds[i];
                _bgmSourceIds[i] = null;
                if (id != null)
                {
                    _loader.ReleaseBgm(id);
                }
            }
        }
    }
}
