using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// WindowHostingFacade の中身。Handler をすぐ返し、プレハブを非同期に読み込んで生成・初期化し、閉じた状態で置く。
    /// 結果（揃った・失敗・取りやめ）は Handler の WaitReadyAsync に届ける。失敗はここではログに出さない（待つ側が受けて出す）。
    /// </summary>
    internal sealed class WindowHostingService
    {
        private readonly IWindowPrefabLoader _loader;
        private readonly Action<GameObject> _onInstantiated;

        public WindowHostingService(IWindowPrefabLoader loader, Action<GameObject> onInstantiated = null)
        {
            _loader = loader;
            _onInstantiated = onInstantiated;
        }

        public WindowHandler<TShowData> Create<TShowData>(
            WindowInitData<TShowData> data,
            Transform parent,
            CancellationToken lifetime) where TShowData : WindowShowData
        {
            var handler = new WindowHandler<TShowData>();
            StartHosting(
                data,
                parent,
                handler,
                presenter => presenter is IWindowPresenter<TShowData>,
                $"IWindowPresenter<{typeof(TShowData).Name}>",
                lifetime);
            return handler;
        }

        private void StartHosting(
            WindowInitDataBase data,
            Transform parent,
            WindowHandlerBase handler,
            Func<IWindowPresenterBase, bool> canShow,
            string expected,
            CancellationToken lifetime)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            var token = handler.BeginLoading(lifetime);
            // 読み込みがその場で済めば（同期のローダー）、生成と初期化もこの呼び出しの中で済む
            HostAsync(data, parent, handler, canShow, expected, token).Forget();
        }

        private async UniTask HostAsync(
            WindowInitDataBase data,
            Transform parent,
            WindowHandlerBase handler,
            Func<IWindowPresenterBase, bool> canShow,
            string expected,
            CancellationToken token)
        {
            GameObject prefab;
            try
            {
                prefab = await _loader.LoadAsync(data, token);
            }
            catch (OperationCanceledException)
            {
                handler.SetCanceled();
                return;
            }
            catch (Exception e)
            {
                handler.SetFailed(e);
                return;
            }

            if (prefab == null)
            {
                handler.SetFailed(new InvalidOperationException($"{data.GetType().Name} のウインドウのプレハブが読み込めませんでした"));
                return;
            }

            // 読み込んでいる間に Handler が破棄された（シーンを抜けた）: 生成せずに返す
            if (handler.IsDisposed || token.IsCancellationRequested || parent == null)
            {
                _loader.Release(data, prefab);
                handler.SetCanceled();
                return;
            }

            try
            {
                Build(data, prefab, parent, handler, canShow, expected, () => _loader.Release(data, prefab));
            }
            catch (Exception e)
            {
                _loader.Release(data, prefab);
                handler.SetFailed(e);
            }
        }

        // 開くときに Handler が Presenter を IWindowPresenter<TShowData> として呼ぶので、合わなければ生成の時点で止める
        private void Build(
            WindowInitDataBase data,
            GameObject prefab,
            Transform parent,
            WindowHandlerBase handler,
            Func<IWindowPresenterBase, bool> canShow,
            string expected,
            Action release)
        {
            var instance = Object.Instantiate(prefab, parent, false);
            var initializer = instance.GetComponentInChildren<IWindowInitializer>(true);
            if (initializer == null)
            {
                WindowHandlerBase.DestroyObject(instance);
                throw new InvalidOperationException($"{prefab.name}（{data.GetType().Name}）に IWindowInitializer がありません");
            }

            try
            {
                _onInstantiated?.Invoke(instance);
                initializer.Initialize(data);
            }
            catch
            {
                initializer.Dispose();
                WindowHandlerBase.DestroyObject(instance);
                throw;
            }

            if (!canShow.Invoke(initializer.Presenter))
            {
                initializer.Dispose();
                WindowHandlerBase.DestroyObject(instance);
                throw new InvalidOperationException($"{prefab.name}（{data.GetType().Name}）の Presenter が {expected} を実装していません");
            }
            handler.Bind(instance, initializer, release);
        }
    }
}
