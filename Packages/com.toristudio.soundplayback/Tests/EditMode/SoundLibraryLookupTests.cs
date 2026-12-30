using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.SoundPlayback.UnityAudio;

namespace ToriStudio.SoundPlayback.Tests
{
    /// <summary>
    /// SoundLibraryLookup のテスト。
    /// </summary>
    public sealed class SoundLibraryLookupTests
    {
        private SoundLibrary _library;
        private AudioClip _first;
        private AudioClip _second;

        [SetUp]
        public void SetUp()
        {
            _library = ScriptableObject.CreateInstance<SoundLibrary>();
            _first = AudioClip.Create("first", 1, 1, 44100, false);
            _second = AudioClip.Create("second", 1, 1, 44100, false);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_first);
            Object.DestroyImmediate(_second);
            Object.DestroyImmediate(_library);
        }

        [Test]
        public void FindSe_UsesTheFirstRow_AndSkipsRowsWithoutAClip()
        {
            SetField("_se", new[]
            {
                new SoundLibrary.SeEntry { Id = "Heal", Clip = null },
                new SoundLibrary.SeEntry { Id = "Hit", Clip = _first },
                new SoundLibrary.SeEntry { Id = "Hit", Clip = _second },
            });

            Assert.AreSame(_first, _library.FindSe("Hit").Clip);
            Assert.IsNull(_library.FindSe("Heal"));
            Assert.IsNull(_library.FindSe("NoSuchSound"));
            Assert.IsNull(_library.FindSe(null));
        }

        [Test]
        public void ClipLoader_MultipliesTheLibraryVolume()
        {
            SetField("_seVolume", 0.5f);
            SetField("_bgmVolume", 0.25f);
            SetField("_se", new[] { new SoundLibrary.SeEntry { Id = "Hit", Clip = _first, Volume = 0.8f, Clip2 = _second, Volume2 = 0.4f } });
            SetField("_bgm", new[] { new SoundLibrary.BgmEntry { Id = "Map", Clip = _first, Volume = 0.8f } });
            var loader = new SoundLibraryClipLoader(_library);

            Assert.IsTrue(loader.TryFindSe("Hit", out var se));
            Assert.AreEqual(0.4f, se.Volume, 1e-5f);
            Assert.AreEqual(0.2f, se.Volume2, 1e-5f);
            Assert.IsFalse(loader.TryFindSe("Heal", out _));

            var bgm = loader.LoadBgmAsync("Map", default).GetAwaiter().GetResult();
            Assert.AreSame(_first, bgm.Clip);
            Assert.AreEqual(0.2f, bgm.Volume, 1e-5f);
            Assert.IsNull(loader.LoadBgmAsync("Title", default).GetAwaiter().GetResult());
        }

        private void SetField(string name, object value)
        {
            typeof(SoundLibrary).GetField(
                name,
                BindingFlags.Instance | BindingFlags.NonPublic).SetValue(_library, value);
        }
    }
}
