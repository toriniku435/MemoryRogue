using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using ToriStudio.SceneTransitions;
using ToriStudio.SoundPlayback;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// アプリの起動の順番。根のスコープ（RootLifetimeScope）のエントリポイントで、起動のシーンを開くと一度だけ走り、済んだら最初の画面へ遷移する。
    /// 順番は PrepareAsync（データ）→ 常駐の部品（注入、カメラ（ScreenSheetFacade）が先、音、遷移、ウインドウ）→ InitializeParts → LoadAsync → 最初の画面。
    /// StartAsync は virtual にしない: アプリが部品の準備を飛ばしたり順番を変えたりできないように。アプリが書くのは間の hook だけ
    /// </summary>
    public abstract class AppBootEntryPointBase : IAsyncStartable
    {
        private readonly IObjectResolver _resolver;
        private readonly SoundPlaybackFacade _sound;
        private readonly SceneTransitionFacade _sceneTransition;
        private readonly WindowHostingFacade _windowHosting;

        protected AppBootEntryPointBase(IObjectResolver resolver)
        {
            _resolver = resolver;
            _sound = resolver.Resolve<SoundPlaybackFacade>();
            _sceneTransition = resolver.Resolve<SceneTransitionFacade>();
            _windowHosting = resolver.Resolve<WindowHostingFacade>();
        }

        // 部品より先に要るもの（マスターデータ、保存データ、画面の設定など）
        protected virtual UniTask PrepareAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        protected abstract AppBootParts GetParts();

        // カメラ・音・遷移・ウインドウの準備が済んだ後。アプリ固有の常駐の部品（トーストなど）をここで準備する
        protected virtual void InitializeParts()
        {
        }

        // 最初の画面へ入る前に待つもの（音の先読み、言語など）
        protected virtual UniTask LoadAsync(CancellationToken token)
        {
            return UniTask.CompletedTask;
        }

        // null なら遷移しない（作れない理由はアプリの側でログに出す）
        protected abstract SceneTransitionData CreateFirstSceneData();

        public async UniTask StartAsync(CancellationToken token)
        {
            await PrepareAsync(token);

            var parts = GetParts();
            // 部品は効果音などを注入で受け取るので、準備より先に注入する
            ComponentInjectionRoot.Attach(parts.Root, _resolver);
            // 常駐の画面をカメラにつなぐので、ほかの部品より先に初期化する
            parts.ScreenSheetFacade.Initialize();
            _sound.Initialize(parts.SoundBackend);
            if (parts.SceneTransitionHandle is Component handle)
            {
                ManagedComponentInitializeHelper.InitializeUnder(handle.transform);
            }
            _sceneTransition.Initialize(parts.SceneTransitionHandle, new LifetimeScopeSceneEnterHook());
            // ウインドウは生成したところで（Initializer の前に）根のコンテナから注入し、Managed の部品を準備する
            _windowHosting.Initialize(
                parts.WindowPrefabLoader,
                instance => ManagedComponentInitializeHelper.InjectAndInitializeUnder(instance, _resolver));
            InitializeParts();

            await LoadAsync(token);

            var data = CreateFirstSceneData();
            if (data == null) return;
            _sceneTransition.LoadScene(data);
        }
    }
}
