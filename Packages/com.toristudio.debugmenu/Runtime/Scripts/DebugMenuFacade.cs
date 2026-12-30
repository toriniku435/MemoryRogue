#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using UnityEngine;

namespace ToriStudio.DebugMenu
{
    /// <summary>
    /// デバッグパネルの入口。項目は AddCommand / AddIntCommand で足し、戻り値を Dispose して外す（Initialize の前は何もしない）。
    /// エディタと Development Build にしか無いので、使う側も #if UNITY_EDITOR || DEVELOPMENT_BUILD で囲むこと。作るのも持つのも使う側
    /// </summary>
    public sealed class DebugMenuFacade : IDisposable
    {
        private DebugMenuService _service;
        private DebugMenuOverlay _overlay;

        public void Initialize(Transform parent)
        {
            Dispose();
            _service = new DebugMenuService();
            _overlay = DebugMenuOverlay.Create(parent, _service);
        }

        // デバッグ機能のボタンを1つ足す。戻り値を Dispose すると外れる
        public IDisposable AddCommand(string label, Action action)
        {
            if (_service == null) return DebugMenuService.EmptyRegistration;
            return _service.AddCommand(label, action);
        }

        // 数値の入力欄つきのボタンを1つ足す。押すと入力欄の値（0以上の整数）を渡して呼ぶ。戻り値を Dispose すると外れる
        public IDisposable AddIntCommand(string label, int defaultValue, Action<int> action)
        {
            if (_service == null) return DebugMenuService.EmptyRegistration;
            return _service.AddIntCommand(label, defaultValue, action);
        }

        public void Dispose()
        {
            if (_overlay != null)
            {
                UnityEngine.Object.Destroy(_overlay.gameObject);
            }
            _overlay = null;
            _service = null;
        }
    }
}
#endif
