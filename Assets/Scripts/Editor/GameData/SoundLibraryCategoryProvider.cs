using System;
using ToriStudio.SoundPlayback.UnityAudio;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// サウンドの割り当て（パッケージの SoundLibrary）をデータ編集ウインドウに並べる。
    /// </summary>
    internal sealed class SoundLibraryCategoryProvider : IGameDataCategoryProvider
    {
        public string Label => "サウンド";

        public int Order => 130;

        public Type AssetType => typeof(SoundLibrary);
    }
}
