using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// ウインドウの View の基底。開閉の動き（WindowTransition）を持ち、開いているかと閉じ方をそろえる。
    /// 開き方は渡すものがウインドウごとに違うので派生が決め、PlayOpen を呼ぶ。いつ開閉するかは Presenter が決める。
    /// </summary>
    public abstract class WindowViewBase : ManagedComponentBase
    {
        [SerializeField] private WindowTransition _dialog;

        // 閉じる動きの間は、もう開いていないものとして扱う（二度押しを伝えない）
        public bool IsOpen => _dialog.gameObject.activeSelf && !_dialog.IsClosing;

        protected WindowTransition Dialog => _dialog;

        protected void PlayOpen()
        {
            _dialog.PlayOpen();
        }

        // Close と HideImmediate のどちらでも、閉じる直前に呼ぶ
        protected virtual void OnClosing()
        {
        }

        public void Close(Action onClosed = null)
        {
            OnClosing();
            _dialog.PlayClose(onClosed);
        }

        public void HideImmediate()
        {
            OnClosing();
            _dialog.HideImmediate();
        }
    }
}
