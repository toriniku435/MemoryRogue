using System;
using System.Threading;
using UnityEngine;

namespace ToriStudio.WindowHosting
{
    /// <summary>
    /// ウインドウ生成の入口。Create に初期化データを渡すと Handler がすぐ返り、ウインドウはプレハブが届いてから生成される（揃うのは Handler.WaitReadyAsync で待つ）。
    /// 差し込み（Initialize）と寿命を持ち、中身は WindowHostingService に任せる。作るのも持つのも使う側
    /// </summary>
    public sealed class WindowHostingFacade : IDisposable
    {
        private WindowHostingService _service;
        private CancellationTokenSource _lifetime;

        // onInstantiated: 生成した直後、Initializer より前に呼ぶ（DI の注入など、使う側の準備を差し込む口）
        public void Initialize(IWindowPrefabLoader loader, Action<GameObject> onInstantiated = null)
        {
            if (loader == null) throw new ArgumentNullException(nameof(loader));
            Dispose();
            _lifetime = new CancellationTokenSource();
            _service = new WindowHostingService(loader, onInstantiated);
        }

        public WindowHandler<TShowData> Create<TShowData>(
            WindowInitData<TShowData> data,
            Transform parent) where TShowData : WindowShowData
        {
            return _service.Create(data, parent, _lifetime.Token);
        }

        public void Dispose()
        {
            if (_lifetime == null) return;
            _lifetime.Cancel();
            _lifetime.Dispose();
            _lifetime = null;
            _service = null;
        }
    }
}
