namespace ToriStudio.LocalData
{
    /// <summary>
    /// LocalDataFacade に登録する、端末に残すデータの塊ひとつ分。Key（保存名）と保存先（ISaveStore）を持つ。
    /// 読み込みは LocalDataFacade.Initialize がまとめて呼び、中身の形は派生が決める。
    /// </summary>
    public abstract class LocalDataRepositoryBase
    {
        public string Key { get; }

        protected ISaveStore Store { get; }

        protected LocalDataRepositoryBase(string key, ISaveStore store)
        {
            Key = key;
            Store = store ?? NullSaveStore.Instance;
        }

        public abstract void Load();
    }
}
