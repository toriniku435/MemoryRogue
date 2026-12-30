using System;
using System.Collections.Generic;
using System.Runtime.ExceptionServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンが使うウインドウを CreateWindows でまとめて作り、CreateWindowsAsync で揃うまで待つ（揃ってから覆いを外す）。
    /// 揃わなかったものは例外にする（シーンへの入り方が受けて遷移へ渡す）。Dispose は作った順の逆: 共用の確認ダイアログを最初に作れば、それを使うウインドウより後に片付く。
    /// </summary>
    public abstract class WindowServiceBase : IDisposable
    {
        private readonly IWindowHost _windowHost;
        private readonly Transform _parent;
        private readonly List<WindowHandlerBase> _handlers = new List<WindowHandlerBase>();
        private bool _isCreated;

        // parent はウインドウを置く先（シーンの PopupCanvas）
        protected WindowServiceBase(IWindowHost windowHost, Transform parent)
        {
            _windowHost = windowHost;
            _parent = parent;
        }

        // Create は同期でハンドラを返すので、ほかのウインドウの初期化データにその Show をそのまま渡せる（読み込みは並んで進む）
        protected abstract void CreateWindows();

        protected WindowHandler<TShowData> Create<TShowData>(WindowInitData<TShowData> data) where TShowData : WindowShowData
        {
            var handler = _windowHost.Create(data, _parent);
            _handlers.Add(handler);
            return handler;
        }

        public async UniTask CreateWindowsAsync(CancellationToken token)
        {
            if (_isCreated) throw new InvalidOperationException($"{GetType().Name} のウインドウはもう作られています");
            _isCreated = true;
            CreateWindows();

            // WhenAll は最初の例外しか投げないので、ここで全部集めてから投げる
            var failures = new List<Exception>();
            var waits = new UniTask[_handlers.Count];
            for (int i = 0; i < _handlers.Count; i++)
            {
                waits[i] = WaitReadyAsync(_handlers[i], failures, token);
            }
            await UniTask.WhenAll(waits);
            token.ThrowIfCancellationRequested();

            if (failures.Count == 1) ExceptionDispatchInfo.Capture(failures[0]).Throw();
            if (failures.Count > 1) throw new AggregateException(
                $"{GetType().Name} のウインドウが {failures.Count} 個揃いませんでした",
                failures);
        }

        public void Dispose()
        {
            // 1つが例外を投げても残りは片付ける。止めると、残ったウインドウの購読（言語の切り替えなど）が残り続ける
            for (int i = _handlers.Count - 1; i >= 0; i--)
            {
                try
                {
                    _handlers[i].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
            _handlers.Clear();
        }

        private async UniTask WaitReadyAsync(
            WindowHandlerBase handler,
            List<Exception> failures,
            CancellationToken token)
        {
            try
            {
                await handler.WaitReadyAsync(token);
            }
            catch (OperationCanceledException)
            {
                // シーンを抜けた: 呼んだ側で token から投げ直す
            }
            catch (Exception exception)
            {
                failures.Add(exception);
            }
        }
    }
}
