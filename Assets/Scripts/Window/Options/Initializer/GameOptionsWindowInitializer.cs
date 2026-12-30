using UnityEngine;
using VContainer;
using ToriStudio.LocalData;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Options.Presenters;
using ToriStudio.MemoryRogue.Window.Options.Views;

namespace ToriStudio.MemoryRogue.Window.Options.Initializer
{
    /// <summary>
    /// オプション（GameOptionsWindow.prefab）のコンポジションルート。設定と音は根のコンテナから注入され、
    /// 初期化データには開く側が決めることだけを載せる。
    /// </summary>
    public sealed class GameOptionsWindowInitializer : WindowInitializerBase<GameOptionsInitData, GameOptionsPresenter>
    {
        [SerializeField] private GameOptionsWindowView _view;

        private LocalDataFacade _localData;
        private SoundPlayer _soundPlayer;

        protected override GameOptionsPresenter Initialize(GameOptionsInitData data)
        {
            return new GameOptionsPresenter(_view, _localData, _soundPlayer, data.Confirm, data.OnDeleteUserData);
        }

        [Inject]
        public void Construct(LocalDataFacade localData, SoundPlayer soundPlayer)
        {
            _localData = localData;
            _soundPlayer = soundPlayer;
        }
    }
}
