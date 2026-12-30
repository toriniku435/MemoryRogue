using System.Collections.Generic;
using NUnit.Framework;

namespace ToriStudio.SoundPlayback.Tests
{
    /// <summary>
    /// SoundPlaybackService のテスト。
    /// </summary>
    public sealed class SoundPlaybackServiceTests
    {
        /// <summary>
        /// 頼まれたことを記録する鳴らし方（テスト用）。
        /// </summary>
        private sealed class FakeBackend : ISoundBackend
        {
            public readonly List<string> Calls = new List<string>();

            public void PlaySe(string id) => Calls.Add($"se:{id}");
            public void StopSe(string id) => Calls.Add($"stop:{id}");
            public void PlayBgm(string id) => Calls.Add($"bgm:{id ?? "-"}");
            public void SetVolume(SoundCategory category, float volume) => Calls.Add($"vol:{category}:{volume}");
        }

        private FakeBackend _backend;
        private SoundPlaybackService _service;

        [SetUp]
        public void SetUp()
        {
            _backend = new FakeBackend();
            _service = new SoundPlaybackService(_backend);
        }

        [Test]
        public void PlayBgm_SameTrackTwice_IsPassedOnOnce()
        {
            _service.PlayBgm("Map");
            _service.PlayBgm("Map");
            _service.PlayBgm("Battle");

            CollectionAssert.AreEqual(new[] { "bgm:Map", "bgm:Battle" }, _backend.Calls);
        }

        [Test]
        public void PlayBgm_NullOrEmptyBeforeAnyTrack_DoesNothing_ThenStopsAfterOne()
        {
            _service.PlayBgm(null);
            _service.PlayBgm("");
            _service.PlayBgm("Map");
            _service.PlayBgm("");

            CollectionAssert.AreEqual(new[] { "bgm:Map", "bgm:-" }, _backend.Calls);
        }

        [Test]
        public void Se_EmptyId_IsIgnored()
        {
            _service.PlaySe(null);
            _service.PlaySe("");
            _service.StopSe("");
            _service.PlaySe("Hit");
            _service.StopSe("Hit");

            CollectionAssert.AreEqual(new[] { "se:Hit", "stop:Hit" }, _backend.Calls);
        }

        // 効果音だけ使う側は ISePlayer として受け取る。マネージャーを通したものが、Initialize の前は捨てられ、後はバックエンドに届く
        [Test]
        public void Facade_AsSePlayer_ReachesTheBackendOnlyAfterInitialize()
        {
            var facade = new SoundPlaybackFacade();
            ISePlayer player = facade;
            player.PlaySe("Early");

            facade.Initialize(_backend);
            player.PlaySe("Hit");
            player.StopSe("Hit");

            CollectionAssert.AreEqual(new[] { "se:Hit", "stop:Hit" }, _backend.Calls);
        }

        [Test]
        public void SetVolume_IsClampedAndPassedOnOnlyWhenChanged()
        {
            _service.SetVolume(SoundCategory.Bgm, 1.5f);
            _service.SetVolume(SoundCategory.Bgm, 1f);
            _service.SetVolume(SoundCategory.Se, -1f);
            _service.SetVolume(SoundCategory.Se, 0.5f);

            CollectionAssert.AreEqual(new[] { "vol:Bgm:1", "vol:Se:0", "vol:Se:0.5" }, _backend.Calls);
        }

        [Test]
        public void Facade_BeforeInitialize_DoesNothing()
        {
            var facade = new SoundPlaybackFacade();

            Assert.DoesNotThrow(() =>
            {
                facade.PlaySe("Hit");
                facade.PlayBgm("Map");
                facade.SetVolume(SoundCategory.Se, 0.5f);
            });
        }

        [Test]
        public void Facade_AfterDispose_StopsForwarding()
        {
            var facade = new SoundPlaybackFacade();
            try
            {
                facade.Initialize(_backend);
                facade.PlaySe("Hit");
                facade.Dispose();
                facade.PlaySe("Hit");

                CollectionAssert.AreEqual(new[] { "se:Hit" }, _backend.Calls);
            }
            finally
            {
                facade.Dispose();
            }
        }
    }
}
