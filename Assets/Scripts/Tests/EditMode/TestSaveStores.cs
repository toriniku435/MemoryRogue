using ToriStudio.LocalData;
using ToriStudio.LocalData.SaveFiles;
using ToriStudio.SaveFiles;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SaveFiles;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// テスト用に、一時フォルダへ書く保存先を GameBoot と同じ組み立てで作る（本物の persistentDataPath は使わない）。
    /// CreateLocalData で、このゲームのリポジトリを登録した LocalDataFacade を作る
    /// </summary>
    internal static class TestSaveStores
    {
        public static SaveFilesFacade Files(string directory)
        {
            return new SaveFilesFacade(new SaveFilesContext(directory, GameSaveCipher.Default));
        }

        public static ISaveStore Cipher(string directory)
        {
            return new CipherFileSaveStore(Files(directory));
        }

        public static ISaveStore Plain(string directory)
        {
            return new PlainFileSaveStore(Files(directory));
        }

        // directory を渡さなければ、何も読まず書かない保存先で。masterData を渡さなければ、空の一覧で
        public static LocalDataFacade CreateLocalData(string directory = null, MasterDataManager masterData = null)
        {
            var cipher = directory != null ? Cipher(directory) : NullSaveStore.Instance;
            var plain = directory != null ? Plain(directory) : NullSaveStore.Instance;
            var localData = new LocalDataFacade();
            localData.Initialize(GameLocalData.CreateRepositories(
                cipher,
                plain,
                masterData ?? new MasterDataManager()));
            return localData;
        }
    }
}
