using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// 生成した1つのウインドウを開閉する口。WindowHostingFacade.Create が返し、使い終えたら Dispose する。
    /// 読み込みが済むまで（IsReady が false の間）は IsOpen が false で、Show / Hide はエラーをログに出して何もしない。
    /// 揃うのを待つのは WaitReadyAsync。読み込みや初期化の失敗はそこへ例外として届き、ほかでは出ない（待たない側は Show のエラーで気づく）。
    /// </summary>
    public abstract class WindowHandlerBase : IDisposable
    {
        private GameObject _instance;
        private IWindowInitializer _initializer;
        private Action _release;
        private CancellationTokenSource _loading;
        private bool _isDisposed;
        private readonly UniTaskCompletionSource _ready = new UniTaskCompletionSource();

        internal bool IsDisposed => _isDisposed;

        // プレハブを読み込んで生成し、初期化が済んだ
        public bool IsReady => _initializer != null;

        public bool IsOpen => IsReady && _initializer.Presenter.IsOpen;

        private protected IWindowPresenterBase Presenter => _initializer.Presenter;

        // 作るのは窓口だけ。種類（WindowHandler<TShowData>）もこのパッケージの中だけで決める
        private protected WindowHandlerBase()
        {
        }

        private protected bool EnsureReady(string operation)
        {
            if (IsReady) return true;
            Debug.LogError($"{GetType().Name}: ウインドウがまだ揃っていないので {operation} できません（{(_isDisposed ? "破棄済み" : "読み込み中か、読み込みに失敗した")}）");
            return false;
        }

        internal CancellationToken BeginLoading(CancellationToken lifetime)
        {
            _loading = CancellationTokenSource.CreateLinkedTokenSource(lifetime);
            return _loading.Token;
        }

        internal void Bind(GameObject instance, IWindowInitializer initializer, Action release)
        {
            _instance = instance;
            _initializer = initializer;
            _release = release;
            _ready.TrySetResult();
        }

        internal void SetFailed(Exception exception)
        {
            _ready.TrySetException(exception);
        }

        internal void SetCanceled()
        {
            _ready.TrySetCanceled();
        }

        // 揃うまで待つ。失敗していれば例外、揃う前に破棄されれば OperationCanceledException。何度待ってもよい
        public UniTask WaitReadyAsync(CancellationToken token)
        {
            return _ready.Task.AttachExternalCancellation(token);
        }

        public void Hide()
        {
            if (!EnsureReady(nameof(Hide))) return;
            _initializer.Presenter.Close();
        }

        public void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;

            _ready.TrySetCanceled();
            _loading?.Cancel();
            _loading?.Dispose();
            _loading = null;

            _initializer?.Dispose();
            _initializer = null;
            // シーンを抜けるときはシーンと一緒に壊れているので、残っているときだけ
            if (_instance != null)
            {
                DestroyObject(_instance);
            }
            _instance = null;
            _release?.Invoke();
            _release = null;
        }

        // EditMode（テスト）では Destroy が使えない
        internal static void DestroyObject(Object target)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(target);
            }
            else
            {
                Object.DestroyImmediate(target);
            }
        }
    }

    /// <summary>開くときに TShowData を渡すウインドウ（何も要らなければ EmptyShowData）</summary>
    public sealed class WindowHandler<TShowData> : WindowHandlerBase where TShowData : WindowShowData
    {
        internal WindowHandler()
        {
        }

        public void Show(TShowData data)
        {
            if (!EnsureReady(nameof(Show))) return;
            ((IWindowPresenter<TShowData>)Presenter).Open(data);
        }
    }

    /// <summary>EmptyShowData のウインドウを Show() で開くための拡張</summary>
    public static class WindowHandlerExtensions
    {
        // 開くときに何も要らないウインドウを開く（Action として渡すときもメソッドグループで書けるように）
        public static void Show(this WindowHandler<EmptyShowData> handler)
        {
            handler.Show(EmptyShowData.Instance);
        }
    }
}
