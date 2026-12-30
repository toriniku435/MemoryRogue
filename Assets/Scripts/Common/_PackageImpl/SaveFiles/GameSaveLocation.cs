using System.IO;
using UnityEngine;
using ToriStudio.SaveFiles;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SaveFiles
{
    /// <summary>
    /// このゲームのセーブを置くフォルダ（Application.persistentDataPath/save）と、そこを読み書きする窓口をこのゲームの鍵で作る。
    /// キャンペーンも設定も同じフォルダに置く。
    /// </summary>
    public static class GameSaveLocation
    {
        public static string Directory => Path.Combine(Application.persistentDataPath, "save");

        public static SaveFilesFacade CreateFacade() => new SaveFilesFacade(new SaveFilesContext(
            Directory,
            GameSaveCipher.Default));
    }
}
