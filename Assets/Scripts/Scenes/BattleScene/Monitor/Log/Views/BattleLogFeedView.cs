using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Common.VisualMotion;
using ToriStudio.MemoryRogue.Window.BattleLog.Views;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// 行動中に上部中央に出すログ。最新の数行を下詰めで並べ、新しい行はちらつきながら入る。
    /// 閉じるときは最後の行が読めるよう少し待ってから潰れる。何を出すかは BattleLogFeedPresenter が決める
    /// </summary>
    public sealed class BattleLogFeedView : ManagedComponentBase
    {
        [SerializeField] private RectTransform _panel;
        [SerializeField] private CanvasGroup _panelGroup;
        [SerializeField] private RectTransform _rowParent;
        [SerializeField] private BattleLogRowView _rowPrefab;
        [SerializeField][Min(1)] private int _maxRows = 7;
        [SerializeField] private float _rowHeight = 36f;

        [SerializeField] private LineOpenMotion _openMotion = new LineOpenMotion(0.12f, 0.03f);
        [SerializeField][Min(0f)] private float _closeDelay = 0.8f;
        [SerializeField] private FlickerInMotion _newRow = new FlickerInMotion(new FlickerInSettings(0.15f, 20f, 0.3f));

        private readonly List<BattleLogRowView> _rows = new List<BattleLogRowView>();
        private float _closeTimer = -1f;
        private bool _isShown;

        public int MaxRows => _maxRows;

        protected override void OnInitialize()
        {
            _openMotion.Bind(_panel, _panelGroup);
        }

        protected override void OnUpdate()
        {
            float dt = MotionTimeHelper.Cap(Time.unscaledDeltaTime);
            if (_closeTimer >= 0f)
            {
                _closeTimer -= dt;
                if (_closeTimer < 0f)
                {
                    _openMotion.Close();
                }
            }
            if (_openMotion.Tick(dt))
            {
                HideImmediate();
                return;
            }

            _newRow.Tick(dt);
        }

        public void Open()
        {
            gameObject.SetActive(true);
            _closeTimer = -1f;
            if (_isShown && !_openMotion.IsClosing) return;
            _isShown = true;
            _openMotion.Open();
        }

        public void Close()
        {
            if (!_isShown || _openMotion.IsClosing || _closeTimer >= 0f) return;
            _closeTimer = _closeDelay;
        }

        public void HideImmediate()
        {
            _closeTimer = -1f;
            _isShown = false;
            gameObject.SetActive(false);
        }

        public void SetLines(IReadOnlyList<BattleLogLine> lines, bool animateNewest)
        {
            int start = Mathf.Max(0, lines.Count - _maxRows);
            int count = lines.Count - start;

            while (_rows.Count < count)
            {
                var created = ManagedComponentInitializeHelper.Instantiate(_rowPrefab, _rowParent);
                _rows.Add(created);
            }

            for (int i = 0; i < _rows.Count; i++)
            {
                var row = _rows[i];
                bool active = i < count;
                row.gameObject.SetActive(active);
                if (!active) continue;

                row.Bind(lines[start + i]);
                row.RectTransform.anchoredPosition = new Vector2(0f, (count - 1 - i) * _rowHeight);
                SetRowAlpha(row, 1f);
            }

            _newRow.Play(count > 0 && animateNewest ? _rows[count - 1].GetComponent<CanvasGroup>() : null);
        }

        private void SetRowAlpha(BattleLogRowView row, float alpha)
        {
            var group = row.GetComponent<CanvasGroup>();
            if (group != null)
            {
                group.alpha = alpha;
            }
        }
    }
}
