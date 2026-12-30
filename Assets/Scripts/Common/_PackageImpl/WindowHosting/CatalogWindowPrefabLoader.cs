using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// WindowCatalog から WindowId でプレハブを引くローダー。GameBoot が作って WindowHostingFacade に渡す。
    /// カタログが全プレハブを参照しているので読み込みはその場で済み、解放するものも無い。
    /// </summary>
    public sealed class CatalogWindowPrefabLoader : IWindowPrefabLoader
    {
        private readonly WindowCatalog _catalog;

        public CatalogWindowPrefabLoader(WindowCatalog catalog)
        {
            _catalog = catalog;
        }

        public UniTask<GameObject> LoadAsync(WindowInitDataBase data, CancellationToken token)
        {
            if (!(data is ICatalogWindowData catalogData)) throw new ArgumentException(
                $"{data.GetType().Name} が ICatalogWindowData を実装していません",
                nameof(data));
            if (_catalog == null) throw new InvalidOperationException("WindowCatalog がありません（GameBoot の _windowCatalog）");
            return UniTask.FromResult(_catalog.Find(catalogData.Id));
        }

        public void Release(WindowInitDataBase data, GameObject prefab)
        {
        }
    }
}
