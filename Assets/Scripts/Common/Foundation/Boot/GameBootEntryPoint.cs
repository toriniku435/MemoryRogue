using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Localization.Settings;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.LocalData.SaveFiles;
using ToriStudio.SceneTransitions;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SaveFiles;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Common.Settings;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using ToriStudio.DebugMenu;
#endif

namespace ToriStudio.MemoryRogue.Common.Boot
{
    /// <summary>
    /// ゲームの起動。順番は基底（AppBootEntryPointBase）が決め、ここはその間を埋める。マスターデータが先（中断したランはカードを ID で持つ）。
    /// 窓口（〜Manager）はここで片付けない: 終わるときに壊れる順は決まっておらず、後に残ったシーンが使えなくなるため。
    /// </summary>
    public sealed class GameBootEntryPoint : AppBootEntryPointBase
    {
        private readonly GameBoot _boot;
        private readonly MasterDataManager _masterData;
        private readonly LocalDataFacade _localData;
        private readonly SoundPlayer _soundPlayer;
        private readonly TutorialFacade _tutorial;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private readonly DebugMenuFacade _debugMenu;
#endif

        public GameBootEntryPoint(
            IObjectResolver resolver,
            GameBoot boot,
            MasterDataManager masterData,
            LocalDataFacade localData,
            SoundPlayer soundPlayer,
            TutorialFacade tutorial
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            , DebugMenuFacade debugMenu
#endif
            ) : base(resolver)
        {
            _boot = boot;
            _masterData = masterData;
            _localData = localData;
            _soundPlayer = soundPlayer;
            _tutorial = tutorial;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            _debugMenu = debugMenu;
#endif
        }

        protected override UniTask PrepareAsync(CancellationToken token)
        {
            _masterData.Initialize(_boot.MasterDataCatalogs);
            var saveFiles = GameSaveLocation.CreateFacade();
            _localData.Initialize(GameLocalData.CreateRepositories(
                new CipherFileSaveStore(saveFiles),
                new PlainFileSaveStore(saveFiles),
                _masterData));
            GameSettingsApplier.ApplyDisplay(_localData.Settings());
            GameSettingsApplier.ApplyFrameRate();
            _boot.SoundBackend.Initialize();
            return UniTask.CompletedTask;
        }

        protected override AppBootParts GetParts()
        {
            return new AppBootParts(
                _boot.gameObject,
                _boot.ScreenSheetFacade,
                _boot.SoundBackend,
                _boot.SceneTransitionEffect,
                new CatalogWindowPrefabLoader(_boot.WindowCatalog));
        }

        protected override void InitializeParts()
        {
            _soundPlayer.ApplyVolumeSettings();
            ManagedComponentInitializeHelper.InitializeUnder(_boot.MessageToast.transform);
            ManagedComponentInitializeHelper.InitializeUnder(_boot.TutorialOverlay.transform);
            var tutorialTexts = new GameTutorialTextSource();
            tutorialTexts.Initialize();
            _tutorial.Initialize(_boot.TutorialOverlay, tutorialTexts);
            ManagedComponentInitializeHelper.InitializeUnder(_boot.WindowDissolveBurst.transform);
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // プレハブに入れるとリリースビルドにも残るので、コードで足す
            _debugMenu.Initialize(_boot.transform);
#endif
        }

        protected override async UniTask LoadAsync(CancellationToken token)
        {
            await _boot.SoundBackend.PreloadAsync(token);
            await ApplySavedLocaleAsync(token);
            await WaitForLocalizationTables();
        }

        protected override SceneTransitionData CreateFirstSceneData()
        {
            var factory = new InitialSceneDataFactory(_boot.StandaloneScenes);
            return factory.TryCreate(BootTarget.SceneName, out var data) ? data : null;
        }

        // 完了の通知の中で当てると入れ子になって例外になるので、通知は使わずに初期化を待ってから当てる。
        // 当てると新しい言語のテーブルの読み込みが始まるので、WebGL はこの後で待つ
        private async UniTask ApplySavedLocaleAsync(CancellationToken token)
        {
            if (string.IsNullOrEmpty(_localData.Settings().LocaleCode)) return;
            var initialization = LocalizationSettings.InitializationOperation;
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                await UniTask.WaitUntil(() => initialization.IsDone, cancellationToken: token);
            }
            else
            {
                initialization.WaitForCompletion();
            }
            GameSettingsApplier.ApplyLocale(_localData.Settings());
        }

        // WebGL は文字列テーブルの読み込みを同期で待てず、シーンの組み立ては文字列を同期で引くので、読み終わるまで待つ
        private UniTask WaitForLocalizationTables()
        {
            if (!LocaleTableHelper.MustWaitForTables) return UniTask.CompletedTask;
            var source = new UniTaskCompletionSource();
            LocaleTableHelper.WhenTablesReady(() => source.TrySetResult());
            return source.Task;
        }
    }
}
