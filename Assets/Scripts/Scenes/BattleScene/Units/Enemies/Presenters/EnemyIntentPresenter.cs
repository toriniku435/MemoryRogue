using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Foundation.Interaction;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 敵1体の次の行動を予告スロットに出し、停止で行わない分は暗くし、倒れたら隠す。
    /// スロットを指す（タッチではタップする）と、そのカードを CardPreviewModel に出す。
    /// </summary>
    public sealed class EnemyIntentPresenter : PresenterBase
    {
        private readonly BattleEnemy _enemy;
        private readonly BattleEnemyIntentView _view;
        private readonly CardPreviewModel _previewModel;
        private readonly bool _isTouch;

        // 同じカードが並んでも区別できるよう、スロットごとの持ち主の目印
        private readonly List<object> _slotOwners = new List<object>();

        public EnemyIntentPresenter(
            BattleEnemy enemy,
            BattleEnemyIntentView view,
            CardPreviewModel previewModel,
            InteractionMode interactionMode)
        {
            _isTouch = interactionMode == InteractionMode.Touch;
            _enemy = enemy;
            _view = view;
            _previewModel = previewModel;
        }

        protected override void OnInitialize()
        {
            for (int i = 0; i < _view.SlotCount; i++)
            {
                _slotOwners.Add(new object());
            }

            _view.SlotHovered.Subscribe(HandleSlotHovered).AddTo(Disposables);
            _view.SlotUnhovered.Subscribe(HandleSlotUnhovered).AddTo(Disposables);
            _view.SlotClicked.Subscribe(HandleSlotClicked).AddTo(Disposables);
            _enemy.Status.StatusEffects.Changed.Subscribe(_ => Sync()).AddTo(Disposables);
            _enemy.Status.HpChanged.Subscribe(_ => Sync()).AddTo(Disposables);
            _enemy.PlannedCards.Subscribe(_ => Sync()).AddTo(Disposables);
        }

        protected override void OnLocaleChanged() => Sync();

        private void Sync()
        {
            var plan = _enemy.PlannedCards.CurrentValue;
            if (_enemy.IsDefeated || plan.Count == 0)
            {
                _view.SetVisible(false);
                return;
            }

            int actionCount = _enemy.AllowedActionCount;
            var actions = new List<(string, Sprite, bool)>(plan.Count);
            for (int i = 0; i < plan.Count; i++)
            {
                actions.Add((CardTextHelper.GetName(plan[i]), plan[i].Illustration, i < actionCount));
            }

            _view.SetVisible(true);
            _view.SetHeader(LocalizationHelper.GetUiText(UiTextKey.IntentHeader));
            _view.SetActions(actions);
        }

        private void HandleSlotHovered(int index)
        {
            if (!_isTouch)
            {
                ShowSlot(index);
            }
        }

        private void HandleSlotClicked(int index)
        {
            if (_isTouch)
            {
                ShowSlot(index);
            }
        }

        private void ShowSlot(int index)
        {
            var plan = _enemy.PlannedCards.CurrentValue;
            if (index < 0 || index >= plan.Count) return;
            _previewModel.Show(_slotOwners[index], plan[index]);
        }

        private void HandleSlotUnhovered(int index)
        {
            if (_isTouch) return;
            if (index < 0 || index >= _slotOwners.Count) return;
            _previewModel.Hide(_slotOwners[index]);
        }
    }
}
