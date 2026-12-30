using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 戦場のユニット（Units）の窓口。プレイヤーと敵の表示、対象の選び方を組み立て、外が要る操作だけを中継する。
    /// 敵の並び・行動・効果の当て方は戦闘のルール（Features の BattleRules）で、モデルは Context で受け取る。表示は Connect の後に作る。
    /// 中のモデルや Presenter は渡さない。ほかの窓口は知らず、モジュールどうしは Scope がつなぐ。
    /// </summary>
    public sealed class BattleUnitsFacade : IDisposable
    {
        private readonly UnitStatusModel _player;
        private readonly BattleUnitsContext _context;
        private readonly PlayerData _playerData;
        private readonly EnemyPartyModel _enemies;
        private readonly UnitViews _views;
        private readonly PriorityTargetModel _priorityTarget;
        private readonly BattleTargetResolver _targets;

        private IDisposable _targetPickerSubscription;
        private BattleUnitsPresenterRoot _display;

        // 生成を待つ枠・倒れた敵も含む、手前から順。この並びがそのまま行動順
        public IReadOnlyList<UnitStatusModel> Enemies => _enemies.Statuses;

        public UnitStatusModel Player => _player;

        // 表示を作る前（Monitor を組み立てるとき）にも読まれるので、ビューに貼る前のデータを先に見る
        public Sprite PlayerPortrait => _playerData != null && _playerData.Portrait != null
            ? _playerData.Portrait
            : _views.PlayerStatusView.PortraitSprite;

        public BattleUnitsFacade(BattleUnitsContext context)
        {
            _context = context;
            _player = context.Player;
            _playerData = context.PlayerData;
            _views = context.Views;
            _enemies = context.Enemies;
            _priorityTarget = context.PriorityTarget;
            _targets = context.Targets;
        }

        public void Connect(BattleUnitsConnections connections)
        {
            var targetSelect = new BattleTargetSelectUseCase(
                connections.PendingCard,
                _targets.CanTarget,
                connections.OnTargetChosen,
                _priorityTarget);
            _display = new BattleUnitsPresenterRoot(_context, connections, targetSelect);
            _targetPickerSubscription =
                _views.TargetPicker.PointerOverChanged.Subscribe(connections.OnTargetPickerPointerOverChanged);
        }

        public void Dispose()
        {
            _targetPickerSubscription?.Dispose();
            _display?.Dispose();
            _display = null;
        }

        // InitializeDisplay の前に呼ぶ
        public UniTask LoadVisualsAsync(CancellationToken token) => _display.LoadVisualsAsync(token);

        public void InitializeDisplay() => _display.Initialize();

        // 選ばせる必要があれば null
        public UnitStatusModel ChooseTarget(CardData cardData, bool usePriority)
        {
            return _targets.ChooseTarget(cardData, usePriority);
        }

        public EnemyData EnemyDataOf(UnitStatusModel enemy) => _enemies.DataOf(enemy);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // 負ける側の HP を 0 にする（打ち切りは Turn）
        public void DebugDefeatLosingSide(bool isVictory)
        {
            if (!isVictory)
            {
                // 即死はオーバーチャージに肩代わりされない（プレイヤーは即死無効を持たない）
                _player.ChangeHp(HpChangeType.InstantKill, -_player.CurrentHp);
                return;
            }

            // ボスは即死無効なので貫通ダメージで倒す
            foreach (var enemy in _enemies.Statuses)
            {
                if (enemy.CurrentHp > 0)
                {
                    enemy.ChangeHp(HpChangeType.TakePiercingDamage, -enemy.CurrentHp);
                }
            }
        }
#endif
    }
}
