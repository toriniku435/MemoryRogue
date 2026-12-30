using System;
using System.Collections.Generic;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 対象選択中に、選んだカードのすぐ上へ対象の候補一覧を出し、指した候補を TargetFocusModel に書く。
    /// 選べるかの判定と選んだ後の扱いは、ユニットのクリックと同じ Func / Action に任せる。
    /// </summary>
    public sealed class BattleTargetPickerPresenter : PresenterBase
    {
        private readonly ReadOnlyReactiveProperty<CardData> _pendingCard;
        private readonly TargetFocusModel _focusModel;
        private readonly BattleTargetPickerView _view;
        private readonly UnitStatusModel _player;
        private readonly EnemyPartyModel _enemies;
        private readonly UnitViews _unitViews;
        // 画面の左から: プレイヤー、敵（手前から順）
        private readonly List<BattleTargetCandidate> _candidates = new List<BattleTargetCandidate>();

        private readonly Func<UnitStatusModel, bool> _canBeTargeted;
        private readonly Action<UnitStatusModel> _onTargetPicked;
        private readonly Func<RectTransform> _pendingCardAnchor;

        public BattleTargetPickerPresenter(
            ReadOnlyReactiveProperty<CardData> pendingCard,
            TargetFocusModel focusModel,
            BattleTargetPickerView view,
            UnitStatusModel player,
            EnemyPartyModel enemies,
            UnitViews unitViews,
            Func<UnitStatusModel, bool> canBeTargeted,
            Action<UnitStatusModel> onTargetPicked,
            Func<RectTransform> pendingCardAnchor)
        {
            _pendingCard = pendingCard;
            _focusModel = focusModel;
            _view = view;
            _player = player;
            _enemies = enemies;
            _unitViews = unitViews;
            _canBeTargeted = canBeTargeted;
            _onTargetPicked = onTargetPicked;
            _pendingCardAnchor = pendingCardAnchor;
        }

        protected override void OnInitialize()
        {
            _candidates.Add(new BattleTargetCandidate(_player, _unitViews.PlayerStatusView.PortraitSprite));
            var enemies = _enemies.Enemies;
            for (int i = 0; i < enemies.Count; i++)
            {
                _candidates.Add(new BattleTargetCandidate(
                    enemies[i].Status,
                    _unitViews.EnemyStatusViews[i].PortraitSprite));
            }
            _view.Hide();
            _pendingCard.Subscribe(HandlePendingCardChanged).AddTo(Disposables);
        }

        protected override void OnLocaleChanged()
        {
        }

        private void HandlePendingCardChanged(CardData pendingCard)
        {
            if (pendingCard == null || _pendingCardAnchor.Invoke() == null)
            {
                _view.Hide();
                return;
            }

            var targets = new List<BattleTargetCandidate>();
            foreach (var candidate in _candidates)
            {
                if (_canBeTargeted.Invoke(candidate.Status))
                {
                    targets.Add(candidate);
                }
            }

            if (targets.Count == 0)
            {
                _view.Hide();
                return;
            }

            _view.SetOptionCount(targets.Count);
            for (int i = 0; i < targets.Count; i++)
            {
                var target = targets[i];
                _view.GetOption(i).Bind(
                    target.Portrait,
                    $"{target.Status.CurrentHp}/{target.Status.MaxHp}",
                    onClicked: () => _onTargetPicked.Invoke(target.Status),
                    onHoverChanged: isHovered => HandleHoverChanged(target.Status, isHovered));
            }

            // 同じカードの別の1枚へ選び直しても PendingCard は変わらず通知も来ないので、目印は毎フレーム聞き直させる
            _view.Show(_pendingCardAnchor);
        }

        private void HandleHoverChanged(UnitStatusModel target, bool isHovered)
        {
            if (isHovered)
            {
                _focusModel.Focus(target);
            }
            else
            {
                _focusModel.Unfocus(target);
            }
        }
    }
}
