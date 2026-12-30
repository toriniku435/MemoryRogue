using System;

namespace ToriStudio.LocalData
{
    /// <summary>
    /// 端末に残すデータの窓口。リポジトリを Initialize で受け取ってまとめて読み、型で引かせる（Get）。
    /// 登録と読み込みの決まりは LocalDataService で、ここは受け渡すだけ。
    /// </summary>
    public sealed class LocalDataFacade : IDisposable
    {
        private readonly LocalDataService _service = new LocalDataService();

        public void Initialize(params LocalDataRepositoryBase[] repositories)
        {
            _service.RegisterAndLoad(repositories);
        }

        public T Get<T>() where T : LocalDataRepositoryBase
        {
            return _service.Get<T>();
        }

        public void Dispose()
        {
            _service.Clear();
        }
    }
}
