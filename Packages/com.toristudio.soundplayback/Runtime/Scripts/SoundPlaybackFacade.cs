using System;
using UnityEngine;

namespace ToriStudio.SoundPlayback
{
    /// <summary>
    /// 音を鳴らす入口。鳴らし方は Initialize で渡す ISoundBackend が持ち、ここは決まりごと（SoundPlaybackService）に渡すだけ。
    /// Initialize の前は何もしない。作るのも持つのも使う側（ゲームなら DI のスコープ）。効果音だけ使う側には ISePlayer として渡す
    /// </summary>
    public sealed class SoundPlaybackFacade : ISePlayer, IDisposable
    {
        private SoundPlaybackService _service;

        public void Initialize(ISoundBackend backend)
        {
            Dispose();
            if (backend == null)
            {
                Debug.LogError("SoundPlaybackFacade: バックエンドが無いので、音を鳴らしません");
                return;
            }
            _service = new SoundPlaybackService(backend);
        }

        public void PlaySe(string id) => _service?.PlaySe(id);

        public void StopSe(string id) => _service?.StopSe(id);

        // BGM を切り替える。同じ曲なら続きをそのまま流す。null で止める
        public void PlayBgm(string id) => _service?.PlayBgm(id);

        // 分類ごとの音量（0〜1）。変わったときだけバックエンドに伝わる
        public void SetVolume(SoundCategory category, float volume) => _service?.SetVolume(category, volume);

        public void Dispose()
        {
            _service = null;
        }
    }
}
