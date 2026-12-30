using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.ScreenSheets;
using ToriStudio.SoundPlayback.UnityAudio;

namespace Framework2DSample
{
    /// <summary>
    /// ゲームの間ずっと残る部品の参照（AppBoot.prefab の根）。参照を持つだけで、準備の順番は AppBootEntryPoint と基底が持つ
    /// </summary>
    public sealed class AppBoot : ComponentBase
    {
        [SerializeField] private ScreenSheetFacade _screenSheetFacade;
        [SerializeField] private AudioSourceSoundBackend _soundBackend;
        [SerializeField] private FadeTransition _fadeTransition;
        [SerializeField] private GameObject _resultWindowPrefab;

        public ScreenSheetFacade ScreenSheetFacade => _screenSheetFacade;
        public AudioSourceSoundBackend SoundBackend => _soundBackend;
        public FadeTransition FadeTransition => _fadeTransition;
        public GameObject ResultWindowPrefab => _resultWindowPrefab;
    }
}
