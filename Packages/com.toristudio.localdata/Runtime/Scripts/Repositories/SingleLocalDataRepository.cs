namespace ToriStudio.LocalData
{
    /// <summary>
    /// 1つの保存名に1つの中身（TData）をしまうリポジトリ。読めなければ CreateDefault から始まる。
    /// 保存する形との変換は Serialize / TryDeserialize を上書きして決める（既定は TData をそのまま JsonUtility で）。
    /// </summary>
    public abstract class SingleLocalDataRepository<TData> : LocalDataRepositoryBase where TData : class
    {
        private TData _data;

        public TData Data => _data ??= CreateDefault();

        protected SingleLocalDataRepository(string key, ISaveStore store) : base(key, store)
        {
        }

        protected abstract TData CreateDefault();

        protected virtual string Serialize(TData data)
        {
            return UnityEngine.JsonUtility.ToJson(data);
        }

        protected virtual bool TryDeserialize(string text, out TData data)
        {
            return LocalDataJson.TryFromJson(text, Key, out data);
        }

        public override void Load()
        {
            _data = Store.TryRead(Key, out var text) && TryDeserialize(text, out var data) ? data : CreateDefault();
        }

        public void Save()
        {
            Store.Write(Key, Serialize(Data));
        }

        // 中身は初期値に戻す
        public void Delete()
        {
            Store.Delete(Key);
            _data = CreateDefault();
        }
    }
}
