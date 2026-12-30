using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Foundation.MasterData;
using ToriStudio.MemoryRogue.Foundation.Settings;

namespace ToriStudio.MemoryRogue.PackageImpl.LocalData
{
    /// <summary>
    /// このゲームが LocalDataFacade に登録するリポジトリと、それを引く口（拡張メソッド）。
    /// 進捗とクリア記録は暗号化する保存先、設定は平文の保存先に置く。
    /// </summary>
    public static class GameLocalData
    {
        public static LocalDataRepositoryBase[] CreateRepositories(
            ISaveStore cipherStore,
            ISaveStore plainStore,
            MasterDataManager masterData)
        {
            return new LocalDataRepositoryBase[]
            {
                new GameSettingsRepository(plainStore),
                new ClearRecordRepository(cipherStore),
                new RunStateRepository(cipherStore, masterData),
            };
        }

        public static RunStateRepository Runs(this LocalDataFacade manager)
        {
            return manager.Get<RunStateRepository>();
        }

        public static RunState Run(this LocalDataFacade manager)
        {
            return manager.Get<RunStateRepository>().Current;
        }

        public static ClearRecordRepository ClearRecords(this LocalDataFacade manager)
        {
            return manager.Get<ClearRecordRepository>();
        }

        public static GameSettings Settings(this LocalDataFacade manager)
        {
            return manager.Get<GameSettingsRepository>().Data;
        }

        public static void SaveSettings(this LocalDataFacade manager)
        {
            manager.Get<GameSettingsRepository>().Save();
        }
    }
}
