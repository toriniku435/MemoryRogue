using System;
using System.Collections.Generic;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// いくつもの Presenter を作った順に初期化して持ち、逆順に破棄する（Facade が中の Presenter をまとめて持つのに使う）。
    /// 後から作った Presenter が先に作ったものを前提にするので、破棄は必ず逆順。
    /// </summary>
    public sealed class PresenterGroup : IDisposable
    {
        private readonly List<PresenterBase> _presenters = new List<PresenterBase>();

        public T Add<T>(T presenter) where T : PresenterBase
        {
            presenter.Initialize();
            _presenters.Add(presenter);
            return presenter;
        }

        public void Dispose()
        {
            for (int i = _presenters.Count - 1; i >= 0; i--)
            {
                _presenters[i].Dispose();
            }
            _presenters.Clear();
        }
    }
}
