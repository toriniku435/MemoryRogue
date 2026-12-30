using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 処理中のカード（Shared の CurrentActionModel）が始まったのを聞き、敵の行動なら効果音を鳴らす。
    /// 行動アニメは UnitVisualPresenter、プレイヤーのカードの実行音は実行リストの Presenter が受け持つ。
    /// </summary>
    public sealed class BattleActionPresenter : PresenterBase
    {
        private readonly ISePlayer _sePlayer;
        private readonly UnitStatusModel _player;
        private readonly CurrentActionModel _currentAction;

        public BattleActionPresenter(UnitStatusModel player, CurrentActionModel currentAction, ISePlayer sePlayer)
        {
            _sePlayer = sePlayer;
            _player = player;
            _currentAction = currentAction;
        }

        protected override void OnInitialize()
        {
            _currentAction.ActionStarted
                .Where(action => action.User != _player)
                .Subscribe(_ => _sePlayer.PlaySe(SeId.EnemyAction))
                .AddTo(Disposables);
        }

        protected override void OnDispose() { }

        protected override void OnLocaleChanged() { }
    }
}
