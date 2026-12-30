using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// 初期化データから、生成するウインドウのプレハブを読み込む方法。WindowHostingFacade.Initialize で差し込む。
    /// LoadAsync で返したプレハブは、1つにつき1回 Release される。
    /// </summary>
    public interface IWindowPrefabLoader
    {
        // data のウインドウのプレハブ。無ければ null（エラーとして扱う）。token は Handler の Dispose で取り消される
        UniTask<GameObject> LoadAsync(WindowInitDataBase data, CancellationToken token);

        // LoadAsync で返したプレハブを使い終えた（Handler の Dispose、または生成に失敗した）
        void Release(WindowInitDataBase data, GameObject prefab);
    }
}
