using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 戦場のユニットの表示の Presenter を作って持ち、逆順に破棄する。判断は中の Presenter・UseCase・Service が持つ。
    /// 動く見た目はアイコンも替えるので、アイコンを使う候補一覧より先に作る。
    /// </summary>
    public sealed class BattleUnitsPresenterRoot : IDisposable
    {
        private readonly BattleUnitsContext _context;
        private readonly BattleUnitsConnections _connections;
        private readonly BattleTargetSelectUseCase _targetSelect;
        private readonly BattleUnitVisualService _visuals;
        private readonly PresenterGroup _presenters = new PresenterGroup();

        public BattleUnitsPresenterRoot(
            BattleUnitsContext context,
            BattleUnitsConnections connections,
            BattleTargetSelectUseCase targetSelect)
        {
            _context = context;
            _connections = connections;
            _targetSelect = targetSelect;
            _visuals = new BattleUnitVisualService(context.AssetLoader, context.PlayerData, context.Enemies);
        }

        // 生成される敵の分も含めて Initialize の前に読む（戦闘の途中では何も読まない）
        public UniTask LoadVisualsAsync(CancellationToken token) => _visuals.LoadAsync(token);

        public void Initialize()
        {
            var views = _context.Views;
            var sePlayer = _context.SePlayer;
            _presenters.Add(new EnemySlotPresenter(_context.Enemies, views.EnemyStatusViews, sePlayer));
            AddUnit(
                _context.Player,
                views.PlayerStatusView,
                null,
                _context.PlayerData != null ? _context.PlayerData.Portrait : null,
                _visuals.PlayerVisual);
            var enemies = _context.Enemies.Enemies;
            for (int i = 0; i < enemies.Count; i++)
            {
                AddUnit(
                    enemies[i].Status,
                    views.EnemyStatusViews[i],
                    enemies[i],
                    enemies[i].Data.Portrait,
                    _visuals.EnemyVisual(enemies[i]));
            }

            _presenters.Add(new BattleTargetPickerPresenter(
                _connections.PendingCard,
                _context.Focus,
                views.TargetPicker,
                _context.Player,
                _context.Enemies,
                views,
                canBeTargeted: _targetSelect.CanSelectTarget,
                onTargetPicked: _targetSelect.Pick,
                pendingCardAnchor: _connections.PendingCardAnchor));
            _presenters.Add(new PriorityTargetPresenter(
                _context.PriorityTarget,
                _context.Enemies,
                views.EnemyStatusViews,
                sePlayer));
            _presenters.Add(new BattleActionPresenter(_context.Player, _context.CurrentAction, sePlayer));
        }

        public void Dispose()
        {
            _presenters.Dispose();
        }

        // enemy が null ならプレイヤー（名前と行動予告は出さない）。portrait が null ならシーンに置いた絵のまま
        private void AddUnit(
            UnitStatusModel status,
            BattleUnitStatusView view,
            BattleEnemy enemy,
            Sprite portrait,
            UnitVisualDefinition visual)
        {
            _presenters.Add(new UnitPresenter(
                status,
                view,
                _connections.PendingCard,
                _context.Focus,
                showStamina: enemy == null,
                portrait: portrait,
                enemyData: enemy?.Data,
                canBeTargeted: _targetSelect.CanSelectTarget,
                onTargetClicked: _targetSelect.Click,
                sePlayer: _context.SePlayer,
                currentActionCard: () => _context.CurrentAction.Card));
            if (enemy != null && view.IntentView != null)
            {
                _presenters.Add(new EnemyIntentPresenter(
                    enemy,
                    view.IntentView,
                    _context.Preview,
                    _context.InteractionMode));
            }
            if (_context.InteractionMode == InteractionMode.Touch)
            {
                _presenters.Add(new StatusEffectTapPresenter(view, _context.Preview));
            }
            _presenters.Add(new UnitVisualPresenter(status, view, visual, _context.CurrentAction));
        }
    }
}
