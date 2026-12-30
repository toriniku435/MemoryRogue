using System;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// Handler と WindowInitializerBase が、各ウインドウの Presenter の型を知らずに動かすための約束。
    /// </summary>
    public interface IWindowPresenterBase : IDisposable
    {
        bool IsOpen { get; }

        // 購読と最初の同期。WindowInitializerBase が組み立てた直後に1回呼ぶ
        void Initialize();

        void Close();

        // 動きなしで閉じる。初期化の直後に WindowInitializerBase が必ず呼ぶ
        void HideImmediate();
    }

    /// <summary>開くときに TArg を受け取るウインドウ（何も要らないウインドウは EmptyShowData）</summary>
    public interface IWindowPresenter<in TArg> : IWindowPresenterBase
    {
        void Open(TArg arg);
    }
}
