using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.LocalData.SaveFiles;
using ToriStudio.SaveFiles;
using ToriStudio.SceneTransitions;

namespace Framework2DSample
{
    /// <summary>
    /// 起動。順番は基底が決めていて、ここは間を埋めるだけ: 保存データを読む → 部品を渡す → 最初の画面を決める
    /// </summary>
    public sealed class AppBootEntryPoint : AppBootEntryPointBase
    {
        private readonly AppBoot _boot;
        private readonly LocalDataFacade _localData;

        public AppBootEntryPoint(IObjectResolver resolver, AppBoot boot, LocalDataFacade localData)
            : base(resolver)
        {
            _boot = boot;
            _localData = localData;
        }

        protected override UniTask PrepareAsync(CancellationToken token)
        {
            // 平文で保存するので鍵は要らない（CipherFileSaveStore を使うなら SaveCipher を渡す）
            var saveFiles = new SaveFilesFacade(new SaveFilesContext(Application.persistentDataPath, cipher: null));
            _localData.Initialize(new BestScoreRepository(new PlainFileSaveStore(saveFiles)));
            _boot.SoundBackend.Initialize();
            return UniTask.CompletedTask;
        }

        protected override AppBootParts GetParts()
        {
            return new AppBootParts(
                _boot.gameObject,
                _boot.ScreenSheetFacade,
                _boot.SoundBackend,
                _boot.FadeTransition,
                new WindowPrefabLoader(_boot.ResultWindowPrefab));
        }

        protected override SceneTransitionData CreateFirstSceneData()
        {
            return new TitleSceneData();
        }
    }
}
