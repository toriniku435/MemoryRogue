using System;
using ToriStudio.WindowHosting;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 確認ウインドウで1つ尋ねる内容と、答えを受け取るコールバック。
    /// </summary>
    public sealed class ConfirmShowData : WindowShowData
    {
        public string Message { get; }
        // null か空なら出さない
        public string Detail { get; }
        public string OkLabel { get; }
        public string CancelLabel { get; }
        public Action OnOk { get; }
        // キャンセルか背面のクリック
        public Action OnCancel { get; }
        // false なら背面のクリックは何もしない（どちらかのボタンで答えさせる）
        public bool CancelOnBackground { get; }

        public ConfirmShowData(
            string message,
            string detail,
            string okLabel,
            string cancelLabel,
            Action onOk,
            Action onCancel = null,
            bool cancelOnBackground = true)
        {
            CancelOnBackground = cancelOnBackground;
            Message = message;
            Detail = detail;
            OkLabel = okLabel;
            CancelLabel = cancelLabel;
            OnOk = onOk;
            OnCancel = onCancel;
        }
    }
}
