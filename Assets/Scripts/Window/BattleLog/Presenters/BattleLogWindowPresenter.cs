using System;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.BattleLog.Views;

namespace ToriStudio.MemoryRogue.Window.BattleLog.Presenters
{
    /// <summary>
    /// 全ログのウインドウを受け持つ Presenter。開いたら一番下（最新）まで送り、増えたログは一番下を見ていたときだけ追いかける
    /// （上へ戻って読んでいる途中に、勝手に下へ飛ばないように）。ログそのものは開くときに渡される読み口で読むだけ。
    /// </summary>
    public sealed class BattleLogWindowPresenter : PresenterBase, IWindowPresenter<BattleLogShowData>
    {
        private readonly BattleLogWindowView _view;

        private BattleLogShowData _log;
        private IDisposable _addedSubscription;

        public bool IsOpen => _view.IsOpen;

        public BattleLogWindowPresenter(BattleLogWindowView view)
        {
            _view = view;
        }

        protected override void OnInitialize()
        {
            _view.List.Initialize(BindRow);
            _view.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            ApplyLabels();
        }

        protected override void OnDispose()
        {
            _view.List.Dispose();
            _addedSubscription?.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
            if (_view.IsOpen)
            {
                _view.List.Refresh();
            }
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(BattleLogShowData data)
        {
            if (_view.IsOpen) return;

            _log = data;
            _addedSubscription?.Dispose();
            _addedSubscription = data.Added.Subscribe(_ => HandleAdded());
            _view.Open();
            _view.List.SetItemCount(_log.GetCount.Invoke());
            _view.List.ScrollToEnd();
        }

        public void Close()
        {
            _view.Close();
        }

        private void ApplyLabels()
        {
            string title = LocalizationHelper.GetUiText(UiTextKey.BattleLog);
            _view.SetTexts(title, LocalizationHelper.GetUiText(UiTextKey.Close));
        }

        private void HandleAdded()
        {
            if (!_view.IsOpen) return;

            bool followEnd = _view.List.IsAtEnd;
            _view.List.SetItemCount(_log.GetCount.Invoke());
            if (followEnd)
            {
                _view.List.ScrollToEnd();
            }
        }

        private void BindRow(int index, RectTransform item)
        {
            item.GetComponent<BattleLogRowView>().Bind(_log.GetLine.Invoke(index));
        }
    }
}
