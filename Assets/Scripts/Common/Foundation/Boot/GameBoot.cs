using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.ScreenSheets;
using ToriStudio.SoundPlayback.UnityAudio;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Common.Views;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Common.Boot
{
    /// <summary>
    /// 常駐するものの参照（GameBoot.prefab の根）。部品はその子、マスターデータ・ウインドウの一覧・最初の画面のデータはアセット。
    /// 参照を持つだけで、初期化の順番は GameBootEntryPoint、登録は GameLifetimeScope が受け持つ。
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class GameBoot : ComponentBase
    {
        [SerializeField] private ScreenSheetFacade _screenSheetFacade;
        [SerializeField, FormerlySerializedAs("_soundPlayer")] private AudioSourceSoundBackend _soundBackend;
        [SerializeField] private GlitchSceneTransitionEffect _sceneTransitionEffect;
        [SerializeField] private MessageToast _messageToast;
        [SerializeField] private TutorialOverlayView _tutorialOverlay;
        [SerializeField] private WindowDissolveBurst _windowDissolveBurst;
        [SerializeField] private WindowCatalog _windowCatalog;
        // ここから参照されることで、載っているアセットはシーンを切り替えても解放されない
        [SerializeField] private MasterDataCatalog[] _masterDataCatalogs;
        // タイトル以外は、エディタでそのシーンを開いて再生したとき用の仮データ
        [SerializeField] private StandaloneSceneDataBase[] _standaloneScenes;
        // 戦闘とマップの両方が使う。動く見た目は AssetReference なので、常駐しても軽い
        [SerializeField] private PlayerData _playerData;

        public ScreenSheetFacade ScreenSheetFacade => _screenSheetFacade;
        public AudioSourceSoundBackend SoundBackend => _soundBackend;
        public GlitchSceneTransitionEffect SceneTransitionEffect => _sceneTransitionEffect;
        public MessageToast MessageToast => _messageToast;
        public TutorialOverlayView TutorialOverlay => _tutorialOverlay;
        public WindowDissolveBurst WindowDissolveBurst => _windowDissolveBurst;
        public WindowCatalog WindowCatalog => _windowCatalog;
        public IReadOnlyList<MasterDataCatalog> MasterDataCatalogs => _masterDataCatalogs;
        public IReadOnlyList<StandaloneSceneDataBase> StandaloneScenes => _standaloneScenes;
        public PlayerData PlayerData => _playerData;
    }
}
