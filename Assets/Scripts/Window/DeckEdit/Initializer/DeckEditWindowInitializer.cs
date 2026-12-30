using UnityEngine;
using VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.DeckEdit.Presenters;
using ToriStudio.MemoryRogue.Window.DeckEdit.Views;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Initializer
{
    /// <summary>
    /// デッキ編集（DeckEditWindow.prefab）のコンポジションルート。Presenter を作るだけ。
    /// </summary>
    public sealed class DeckEditWindowInitializer : WindowInitializerBase<DeckEditInitData, DeckEditPresenter>
    {
        [SerializeField] private DeckEditWindowView _view;

        // ウインドウを生成したところで注入される
        private ISePlayer _sePlayer = NullSePlayer.Instance;

        protected override DeckEditPresenter Initialize(DeckEditInitData data)
        {
            return new DeckEditPresenter(_view, data, _sePlayer);
        }

        [Inject]
        public void InjectSePlayer(ISePlayer sePlayer)
        {
            _sePlayer = sePlayer ?? NullSePlayer.Instance;
        }
    }
}
