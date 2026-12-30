using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Window.EnemyCollection.Presenters
{
    /// <summary>
    /// エネミーコレクションを受け持つ Presenter。敵詳細と同じウインドウで、出会う敵をすべて並べ、選んだ敵の詳細（強さの上乗せ無し）を出す。
    /// まだ出会っていない敵は影と「？？？」で伏せる（出会ったかは開くたびに聞き直す）。影も動く見た目から作るので、読み終えてから開く。
    /// </summary>
    public sealed class EnemyCollectionPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly EnemyDetailWindowView _view;
        private readonly IReadOnlyList<EnemyData> _enemyData;
        private readonly Func<ISet<string>> _getDiscoveredIds;
        private readonly AssetLoader _assetLoader;
        private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();
        private ISet<string> _discoveredIds = new HashSet<string>();

        private List<EnemyDetailInfo> _enemies = new List<EnemyDetailInfo>();
        private int _selectedIndex;
        private bool _isLoading;

        public bool IsOpen => _view.IsOpen;

        // 開くたびに聞き直す
        public EnemyCollectionPresenter(
            EnemyDetailWindowView view,
            IReadOnlyList<EnemyData> enemies,
            Func<ISet<string>> getDiscoveredIds,
            AssetLoader assetLoader)
        {
            _view = view;
            _enemyData = enemies ?? new EnemyData[0];
            _getDiscoveredIds = getDiscoveredIds;
            _assetLoader = assetLoader;
        }

        protected override void OnInitialize()
        {
            _view.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            _view.EnemyClicked.Subscribe(HandleEnemyClicked).AddTo(Disposables);
            ApplyLabels();
        }

        protected override void OnDispose()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }

        // 選んでいる敵はそのまま引き直す
        protected override void OnLocaleChanged()
        {
            ApplyLabels();
            if (_view.IsOpen)
            {
                Rebuild();
            }
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            if (_isLoading) return;
            OpenAsync(_cancellation.Token).Forget();
        }

        public void Close()
        {
            _view.Close();
        }

        private async UniTaskVoid OpenAsync(CancellationToken token)
        {
            _isLoading = true;
            try
            {
                await _assetLoader.LoadAsync(_enemyData, token);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            finally
            {
                _isLoading = false;
            }

            _selectedIndex = 0;
            _discoveredIds = _getDiscoveredIds.Invoke() ?? new HashSet<string>();
            if (!Rebuild()) return;
            _view.Open();
        }

        private void ApplyLabels()
        {
            _view.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.EnemyCollection),
                LocalizationHelper.GetUiText(UiTextKey.EnemyCards),
                LocalizationHelper.GetUiText(UiTextKey.Close));
        }

        private bool Rebuild()
        {
            _enemies = new List<EnemyDetailInfo>();
            foreach (var enemy in _enemyData)
            {
                _enemies.Add(_discoveredIds.Contains(enemy.Id)
                    ? EnemyDetailInfoBuilder.Create(enemy, 1, EnemyStrength.None, _assetLoader)
                    : EnemyDetailInfoBuilder.CreateUnknown(enemy, _assetLoader));
            }
            if (_enemies.Count == 0) return false;

            _selectedIndex = Mathf.Clamp(_selectedIndex, 0, _enemies.Count - 1);
            _view.SetEnemies(_enemies);
            _view.ShowSelected(_selectedIndex, _enemies[_selectedIndex]);
            return true;
        }

        private void HandleEnemyClicked(int index)
        {
            if (index < 0 || index >= _enemies.Count || index == _selectedIndex) return;
            _selectedIndex = index;
            _view.ShowSelected(_selectedIndex, _enemies[_selectedIndex]);
        }
    }
}
