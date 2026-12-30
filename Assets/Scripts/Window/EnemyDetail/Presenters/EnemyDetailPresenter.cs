using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Window.EnemyDetail.Presenters
{
    /// <summary>
    /// 敵詳細のウインドウを受け持つ Presenter。次に戦うステージの敵を並べ（同じ敵は1枠にまとめて「x2」）、選んだ敵の詳細を出す。
    /// 中身は EnemyDetailInfoBuilder が組む。開いてから1枚絵が動く見た目に変わらないよう、見た目を読み終えてから開く。
    /// </summary>
    public sealed class EnemyDetailPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly EnemyDetailWindowView _window;
        // 全部踏破した後は null
        private readonly Func<StagePlan> _currentStage;
        private readonly AssetLoader _assetLoader;
        private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();

        private List<EnemyDetailInfo> _enemies = new List<EnemyDetailInfo>();
        private int _selectedIndex;
        private bool _isLoading;

        public bool IsOpen => _window.IsOpen;

        public EnemyDetailPresenter(EnemyDetailWindowView window, Func<StagePlan> currentStage, AssetLoader assetLoader)
        {
            _window = window;
            _currentStage = currentStage;
            _assetLoader = assetLoader;
        }

        protected override void OnInitialize()
        {
            _window.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            _window.EnemyClicked.Subscribe(HandleEnemyClicked).AddTo(Disposables);
            ApplyLabels();
        }

        protected override void OnDispose()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
            if (_window.IsOpen)
            {
                Rebuild();
            }
        }

        public void HideImmediate()
        {
            _window.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            if (_window.IsOpen || _isLoading) return;
            OpenAsync(_cancellation.Token).Forget();
        }

        public void Close()
        {
            _window.Close();
        }

        private void ApplyLabels()
        {
            _window.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.EnemyDetail),
                LocalizationHelper.GetUiText(UiTextKey.EnemyCards),
                LocalizationHelper.GetUiText(UiTextKey.Close));
        }

        private async UniTaskVoid OpenAsync(CancellationToken token)
        {
            var stage = _currentStage.Invoke();
            if (stage == null) return;

            _isLoading = true;
            try
            {
                await _assetLoader.LoadAsync(stage.Enemies, token);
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
            if (!Rebuild()) return;
            _window.Open();
        }

        private void HandleEnemyClicked(int index)
        {
            if (index < 0 || index >= _enemies.Count || index == _selectedIndex) return;
            _selectedIndex = index;
            _window.ShowSelected(_selectedIndex, _enemies[_selectedIndex]);
        }

        private bool Rebuild()
        {
            var stage = _currentStage.Invoke();
            if (stage == null) return false;

            _enemies = EnemyDetailInfoBuilder.CreateGrouped(stage.Enemies, stage.Strength, _assetLoader);
            if (_enemies.Count == 0) return false;

            _selectedIndex = UnityEngine.Mathf.Clamp(_selectedIndex, 0, _enemies.Count - 1);
            _window.SetEnemies(_enemies);
            _window.ShowSelected(_selectedIndex, _enemies[_selectedIndex]);
            return true;
        }
    }
}
