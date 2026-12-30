using System;
using UnityEngine;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// ウインドウのプレハブのルートに付ける組み立て役の基底。Initialize(TData) で Presenter を作らせ、初期化してから必ず HideImmediate する。
    /// Initialize は生成の直後、プレハブの Start より前に呼ばれるので、組み立てはすべてそこで行うこと。
    /// </summary>
    public abstract class WindowInitializerBase<TData, TPresenter> : MonoBehaviour, IWindowInitializer
        where TData : WindowInitDataBase
        where TPresenter : class, IWindowPresenterBase
    {
        private TPresenter _presenter;

        IWindowPresenterBase IWindowInitializer.Presenter => _presenter;

        // このウインドウの Presenter を、プレハブの View（SerializeField）と data から組み立てる。Initialize は基底が呼ぶ
        protected abstract TPresenter Initialize(TData data);

        void IWindowInitializer.Initialize(WindowInitDataBase data)
        {
            if (_presenter != null) throw new InvalidOperationException($"{GetType().Name} は初期化済みです");
            if (!(data is TData typed)) throw new ArgumentException(
                $"{GetType().Name} は {typeof(TData).Name} で初期化します（渡されたのは {data?.GetType().Name ?? "null"}）",
                nameof(data));

            _presenter = Initialize(typed);
            _presenter.Initialize();
            _presenter.HideImmediate();
        }

        void IWindowInitializer.Dispose()
        {
            _presenter?.Dispose();
            _presenter = null;
        }
    }
}
