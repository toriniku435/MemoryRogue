using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.TitleScene.Models;
using ToriStudio.MemoryRogue.TitleScene.ScriptableObjects;
using ToriStudio.MemoryRogue.TitleScene.UseCase;
using ToriStudio.MemoryRogue.TitleScene.Views;

namespace ToriStudio.MemoryRogue.TitleScene.Services
{
    /// <summary>
    /// タイトルのウインドウを作って持ち、開く。ウインドウからウインドウへの流れ（破棄したら選択を開く、コレクションの中身）も持つ。
    /// 確認ダイアログを最初に作るので、それを使うウインドウより後に片付く。
    /// </summary>
    public sealed class TitleWindowService : WindowServiceBase
    {
        private readonly TitleRunUseCase _runUseCase;
        private readonly TitleRecordModel _recordModel;
        private readonly RunBalance _balance;
        private readonly ChallengeCatalog _challengeCatalog;
        private readonly CardCollectionData _cardCollection;
        private readonly EnemyCollectionData _enemyCollection;
        private readonly AssetLoader _assetLoader;

        private WindowHandler<ConfirmShowData> _confirmWindow;
        private WindowHandler<CampaignResumeShowData> _resumeWindow;
        private WindowHandler<EmptyShowData> _episodeWindow;
        private WindowHandler<EmptyShowData> _challengeWindow;
        private WindowHandler<EmptyShowData> _cardCollectionWindow;
        private WindowHandler<EmptyShowData> _enemyCollectionWindow;
        private WindowHandler<EmptyShowData> _collectionWindow;
        private WindowHandler<EmptyShowData> _optionsWindow;

        public TitleWindowService(
            IWindowHost windowHost,
            TitleSceneViewHolder viewHolder,
            TitleRunUseCase runUseCase,
            TitleRecordModel recordModel,
            RunBalance balance,
            ChallengeCatalog challengeCatalog,
            CardCollectionData cardCollection,
            EnemyCollectionData enemyCollection,
            AssetLoader assetLoader)
            : base(windowHost, viewHolder.PopupCanvas)
        {
            _runUseCase = runUseCase;
            _recordModel = recordModel;
            _balance = balance;
            _challengeCatalog = challengeCatalog;
            _cardCollection = cardCollection;
            _enemyCollection = enemyCollection;
            _assetLoader = assetLoader;
        }

        // ほかのウインドウが受け取るので、確認ダイアログが先
        protected override void CreateWindows()
        {
            CreateConfirmWindow();
            CreateResumeWindow();
            CreateEpisodeWindow();
            CreateChallengeWindow();
            CreateCardCollectionWindow();
            CreateEnemyCollectionWindow();
            CreateOptionsWindow();
            CreateCollectionWindow();
        }

        public void OpenResume(RunState data)
        {
            _resumeWindow.Show(new CampaignResumeShowData(data));
        }

        public void OpenEpisodeSelect()
        {
            _episodeWindow.Show();
        }

        public void OpenChallengeSelect()
        {
            _challengeWindow.Show();
        }

        public void OpenCollection()
        {
            _collectionWindow.Show();
        }

        public void OpenOptions()
        {
            _optionsWindow.Show();
        }

        private void CreateConfirmWindow()
        {
            _confirmWindow = Create(new ConfirmDialogInitData());
        }

        private void CreateResumeWindow()
        {
            _resumeWindow = Create(new CampaignResumeInitData(_confirmWindow, _runUseCase.Resume, DiscardProgress));
        }

        private void CreateEpisodeWindow()
        {
            _episodeWindow = Create(new EpisodeSelectInitData(
                _confirmWindow,
                _recordModel.IsEpisodeUnlocked,
                _recordModel.GetRequiredEpisode,
                _runUseCase.StartNewCampaign,
                _recordModel.GetBestRank));
        }

        private void CreateChallengeWindow()
        {
            _challengeWindow = Create(new ChallengeSelectInitData(
                _challengeCatalog,
                _confirmWindow,
                _runUseCase.StartNewChallenge,
                _recordModel.IsChallengeCleared,
                _recordModel.GetChallengeBestLayer));
        }

        private void CreateCardCollectionWindow()
        {
            // 絞り込みのタブは、マーケットのチップと同じ並び
            var packs = _balance.ShopPacks;
            _cardCollectionWindow = Create(new CardCollectionInitData(
                packs,
                _cardCollection.CreateAllCards(packs),
                _recordModel.LoadDiscoveredCardIds));
        }

        private void CreateEnemyCollectionWindow()
        {
            _enemyCollectionWindow = Create(new EnemyCollectionInitData(
                _enemyCollection.Enemies,
                _recordModel.LoadDiscoveredEnemyIds,
                _assetLoader));
        }

        private void CreateOptionsWindow()
        {
            _optionsWindow = Create(new GameOptionsInitData(_confirmWindow, DeleteUserData));
        }

        private void CreateCollectionWindow()
        {
            _collectionWindow = Create(new MenuWindowInitData(
                UiTextKey.Collection,
                null,
                new MenuItemData(UiTextKey.CollectionCards, _cardCollectionWindow.Show),
                new MenuItemData(UiTextKey.CollectionEnemies, _enemyCollectionWindow.Show)));
        }

        private void DiscardProgress(RunState data)
        {
            _runUseCase.Discard(data);
            if (data.RunMode.IsChallenge)
            {
                OpenChallengeSelect();
            }
            else
            {
                OpenEpisodeSelect();
            }
        }

        private void DeleteUserData()
        {
            _runUseCase.DeleteUserData();
        }
    }
}
