using System;
using NUnit.Framework;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// パッケージに渡す ID は値の名前（SoundLibrary の行も値の名前で持っている）。先に並べた名前の表が enum とずれていないか
    /// </summary>
    public sealed class SoundPlayerTests
    {
        [Test]
        public void NameOf_MatchesEveryEnumName()
        {
            foreach (SeId id in Enum.GetValues(typeof(SeId)))
            {
                Assert.AreEqual(id.ToString(), SoundPlayer.NameOf(id));
            }
            foreach (BgmId id in Enum.GetValues(typeof(BgmId)))
            {
                Assert.AreEqual(id.ToString(), SoundPlayer.NameOf(id));
            }
        }
    }
}
