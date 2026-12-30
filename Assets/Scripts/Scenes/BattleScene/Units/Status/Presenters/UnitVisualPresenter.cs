using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ユニットの動く見た目を立ち絵の枠に作り、そのユニットがカードを使ったら行動アニメを始める。
    /// 被弾と倒れた表示は UnitPresenter → BattleUnitStatusView が見た目へ流す。
    /// </summary>
    public sealed class UnitVisualPresenter : PresenterBase
    {
        private readonly UnitStatusModel _unit;
        private readonly BattleUnitStatusView _view;
        private readonly UnitVisualDefinition _definition;
        private readonly CurrentActionModel _currentAction;

        public UnitVisualPresenter(
            UnitStatusModel unit,
            BattleUnitStatusView view,
            UnitVisualDefinition definition,
            CurrentActionModel currentAction)
        {
            _unit = unit;
            _view = view;
            _definition = definition;
            _currentAction = currentAction;
        }

        protected override void OnInitialize()
        {
            _view.ApplyVisual(_definition);
            _view.SetDefeated(_unit.CurrentHp == 0);
            _currentAction.ActionStarted.Subscribe(action => HandleActionStarted(action.User)).AddTo(Disposables);
        }

        protected override void OnLocaleChanged() { }

        private void HandleActionStarted(UnitStatusModel user)
        {
            if (user == _unit)
            {
                _view.PlayAction();
            }
        }
    }
}
