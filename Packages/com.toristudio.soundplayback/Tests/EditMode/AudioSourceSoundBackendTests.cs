using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.SoundPlayback.UnityAudio;

namespace ToriStudio.SoundPlayback.Tests
{
    /// <summary>
    /// BGM の読み込みと手放し。読み込み1回につき手放し1回、切り替えの途中で届いた曲は鳴らさずに手放す
    /// </summary>
    public sealed class AudioSourceSoundBackendTests
    {
        /// <summary>
        /// 読み込みと解放の順を記録するローダー（テスト用）。
        /// </summary>
        private sealed class FakeLoader : ISoundClipLoader
        {
            public readonly Dictionary<string, UniTaskCompletionSource<BgmSound>> Pending = new Dictionary<string, UniTaskCompletionSource<BgmSound>>();
            public readonly List<string> Released = new List<string>();
            public bool Immediate = true;

            public UniTask PreloadSeAsync(CancellationToken token) => UniTask.CompletedTask;

            public bool TryFindSe(string id, out SeSound sound)
            {
                sound = default;
                return false;
            }

            public UniTask<BgmSound> LoadBgmAsync(string id, CancellationToken token)
            {
                if (Immediate) return UniTask.FromResult(new BgmSound(null, 1f));
                var source = new UniTaskCompletionSource<BgmSound>();
                Pending[id] = source;
                return source.Task;
            }

            public void ReleaseBgm(string id) => Released.Add(id);
        }

        private GameObject _go;
        private AudioSourceSoundBackend _backend;
        private FakeLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject(nameof(AudioSourceSoundBackendTests));
            _backend = _go.AddComponent<AudioSourceSoundBackend>();
            _loader = new FakeLoader();
            _backend.Initialize(_loader);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_go);
        }

        [Test]
        public void Switching_ReleasesThePreviousTrack_WhenTheCrossfadeEnds()
        {
            _backend.PlayBgm("Map");
            FinishCrossfade();
            _backend.PlayBgm("Battle");

            Assert.AreEqual("Battle", _backend.ActiveBgmId);
            CollectionAssert.IsEmpty(_loader.Released);

            FinishCrossfade();
            CollectionAssert.AreEqual(new[] { "Map" }, _loader.Released);
        }

        [Test]
        public void Switching_DuringACrossfade_ReleasesTheTrackBeforeThat()
        {
            _backend.PlayBgm("Title");
            _backend.PlayBgm("Map");
            _backend.PlayBgm("Battle");

            CollectionAssert.AreEqual(new[] { "Title" }, _loader.Released);
            Assert.AreEqual("Battle", _backend.ActiveBgmId);
        }

        [Test]
        public void ATrackArrivingAfterTheNextSwitch_IsReleasedWithoutPlaying()
        {
            _loader.Immediate = false;
            _backend.PlayBgm("Map");
            _backend.PlayBgm("Battle");

            _loader.Pending["Map"].TrySetResult(new BgmSound(null, 1f));
            CollectionAssert.AreEqual(new[] { "Map" }, _loader.Released);
            Assert.IsNull(_backend.ActiveBgmId);

            _loader.Pending["Battle"].TrySetResult(new BgmSound(null, 1f));
            Assert.AreEqual("Battle", _backend.ActiveBgmId);
        }

        // OnDestroy での手放しは、EditMode では OnDestroy が呼ばれる保証が無いので、ここでは見ていない
        [Test]
        public void Stopping_ReleasesTheTrackOnceFadedOut()
        {
            _backend.PlayBgm("Map");
            _backend.PlayBgm(null);
            Assert.IsNull(_backend.ActiveBgmId);
            FinishCrossfade();
            CollectionAssert.AreEqual(new[] { "Map" }, _loader.Released);
        }

        // 1回に進む時間には上限がある（重いフレームでフェードが飛ばないように）ので、終わるまで何度も進める
        private void FinishCrossfade()
        {
            for (int i = 0; i < 60; i++)
            {
                _backend.Tick(0.05f);
            }
        }
    }
}
