using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.ScreenSheets;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Common.Views
{
    /// <summary>
    /// ウインドウの出入りの動き。ゲーム内のウインドウはすべてこれで開閉し、出方・消え方をそろえる（開くと横一線から開き、
    /// 閉じると押した瞬間から線に潰れて電子の粒になって散る）。このオブジェクトの表示/非表示がウインドウの開閉そのもの。
    /// 開き始めにプレハブのルートの ScreenSheet を有効にして一番上の番号を取り、閉じ終わり（OnDisable）で外す。
    /// ぼかしはそのシートの blurBehind で決まる。散る粒は共通の WindowDissolveBurst に出させる。動きそのものは WindowFrameMotion。
    /// </summary>
    public sealed class WindowTransition : ManagedComponentBase
    {
        [SerializeField] private WindowFrameMotion _frame = new WindowFrameMotion();
        [SerializeField] private SeId _openSe = SeId.WindowOpen;
        [SerializeField] private SeId _closeSe = SeId.WindowClose;

        private Action _onClosed;
        private ScreenSheet _sheet;
        private bool _sheetResolved;

        // プレハブのルート。無ければ null
        public ScreenSheet Sheet
        {
            get
            {
                if (!_sheetResolved)
                {
                    _sheetResolved = true;
                    _sheet = GetComponentInParent<ScreenSheet>(true);
                    if (_sheet == null)
                    {
                        Debug.LogError($"{name}: ScreenSheet が親にありません。ウインドウが描かれません", this);
                    }
                }
                return _sheet;
            }
        }

        public bool IsClosing => _frame.IsClosing;

        protected override void OnInitialize()
        {
        }

        protected override void OnUpdate()
        {
            switch (_frame.Tick(MotionTimeHelper.Cap(Time.unscaledDeltaTime)))
            {
                case WindowFrameEvent.Vanishing:
                    WindowDissolveBurst.Play(_frame.Window);
                    break;
                case WindowFrameEvent.Closed:
                    gameObject.SetActive(false);
                    var callback = _onClosed;
                    _onClosed = null;
                    callback?.Invoke();
                    break;
            }
        }

        public void PlayOpen()
        {
            gameObject.SetActive(true);
            if (Sheet != null)
            {
                Sheet.Activate();
            }
            SePlayer.PlaySe(_openSe);
            _frame.PlayOpen();
        }

        // 閉じている途中なら何もしない
        public void PlayClose(Action onClosed)
        {
            if (!gameObject.activeSelf || IsClosing) return;
            _onClosed = onClosed;
            SePlayer.PlaySe(_closeSe);
            _frame.PlayClose();
        }

        public void HideImmediate()
        {
            gameObject.SetActive(false);
            _frame.Stop();
        }

        // 閉じ終わったとき・シーンを抜けるときは、重なりからも抜く
        private void OnDisable()
        {
            if (Sheet != null)
            {
                Sheet.Deactivate();
            }
        }
    }
}
