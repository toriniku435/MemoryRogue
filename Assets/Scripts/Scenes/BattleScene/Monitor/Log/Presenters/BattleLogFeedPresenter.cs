using System.Collections.Generic;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// 行動中のログ（上部中央）を開閉し、行を流す。いつ開け閉めするかは司令塔が窓口を通して命じる。
    /// 見せるのは開いた時点の直近のターンの区切りから先。行の文章は BattleLogFormatter が作る
    /// </summary>
    public sealed class BattleLogFeedPresenter : PresenterBase
    {
        private readonly BattleLogModel _log;
        private readonly BattleLogFeedView _view;
        private readonly BattleLogFormatter _formatter;
        private readonly List<BattleLogLine> _lines = new List<BattleLogLine>();

        private bool _isShowing;
        private int _startIndex;

        public BattleLogFeedPresenter(BattleLogModel log, BattleLogFeedView view, BattleLogFormatter formatter)
        {
            _log = log;
            _view = view;
            _formatter = formatter;
        }

        protected override void OnInitialize()
        {
            _log.Added.Subscribe(HandleAdded).AddTo(Disposables);
            _view.HideImmediate();
        }

        protected override void OnLocaleChanged()
        {
            if (_isShowing)
            {
                Refresh(animateNewest: false);
            }
        }

        public void Open()
        {
            if (_isShowing) return;

            _isShowing = true;
            _startIndex = LastTurnHeaderIndex();
            _view.Open();
            Refresh(animateNewest: false);
        }

        public void Close()
        {
            if (!_isShowing) return;

            _isShowing = false;
            _view.Close();
        }

        private void HandleAdded(BattleLogEntry entry)
        {
            if (_isShowing)
            {
                Refresh(animateNewest: true);
            }
        }

        private void Refresh(bool animateNewest)
        {
            var entries = _log.Entries;
            int from = System.Math.Max(_startIndex, entries.Count - _view.MaxRows);
            _lines.Clear();
            for (int i = from; i < entries.Count; i++)
            {
                _lines.Add(_formatter.Format(entries[i]));
            }
            _view.SetLines(_lines, animateNewest);
        }

        private int LastTurnHeaderIndex()
        {
            var entries = _log.Entries;
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                if (entries[i].Kind == BattleLogKind.PlayerTurn || entries[i].Kind == BattleLogKind.EnemyTurn) return i;
            }
            return 0;
        }
    }
}
