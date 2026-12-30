using System;
using System.Collections.Generic;
using System.Linq;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ユニット1体の HP・メモリー・名前・状態効果・ブロックの表示と、その変化の演出と効果音を受け持つ。
    /// 対象に選べるかの判断と、クリックされた後の扱いは受け取った Func / Action に任せる。
    /// </summary>
    public sealed class UnitPresenter : PresenterBase
    {
        private readonly ISePlayer _sePlayer;
        private readonly UnitStatusModel _unitStatusModel;
        private readonly BattleUnitStatusView _unitStatusView;
        private readonly ReadOnlyReactiveProperty<CardData> _pendingCard;
        private readonly TargetFocusModel _focusModel;
        private readonly bool _showStamina;
        // null ならシーンに置いてある絵のまま
        private readonly Sprite _portrait;
        // プレイヤーは null（名前を出さない）
        private readonly EnemyData _enemyData;
        private readonly Func<UnitStatusModel, bool> _canBeTargeted;
        private readonly Action<UnitStatusModel> _onTargetClicked;
        // ダメージの数字に原因を添えるのに使う（null を返してよい）
        private readonly Func<CardData> _currentActionCard;

        private int _lastHp;

        public UnitPresenter(
            UnitStatusModel unitStatusModel,
            BattleUnitStatusView unitStatusView,
            ReadOnlyReactiveProperty<CardData> pendingCard,
            TargetFocusModel focusModel,
            bool showStamina,
            Sprite portrait,
            EnemyData enemyData,
            Func<UnitStatusModel, bool> canBeTargeted,
            Action<UnitStatusModel> onTargetClicked,
            ISePlayer sePlayer,
            Func<CardData> currentActionCard = null)
        {
            _sePlayer = sePlayer;
            _currentActionCard = currentActionCard;
            _unitStatusModel = unitStatusModel;
            _unitStatusView = unitStatusView;
            _pendingCard = pendingCard;
            _focusModel = focusModel;
            _showStamina = showStamina;
            _portrait = portrait;
            _enemyData = enemyData;
            _canBeTargeted = canBeTargeted;
            _onTargetClicked = onTargetClicked;
        }

        protected override void OnInitialize()
        {
            _unitStatusModel.HpChanged.Subscribe(hp => HandleHpChanged(hp.Current, hp.Max)).AddTo(Disposables);
            _unitStatusModel.Stamina.Skip(1).Subscribe(HandleStaminaChanged).AddTo(Disposables);
            _unitStatusModel.StatusEffects.Changed.Subscribe(_ => HandleStatusEffectsChanged()).AddTo(Disposables);
            _unitStatusModel.StatusEffects.ValuesChanged.Subscribe(_ => HandleStatusEffectValuesChanged()).AddTo(Disposables);
            _unitStatusModel.StatusEffects.Applied.Subscribe(HandleStatusEffectApplied).AddTo(Disposables);
            _unitStatusModel.StatusEffects.Blocked.Subscribe(HandleStatusEffectBlocked).AddTo(Disposables);
            _unitStatusModel.Revived.Subscribe(_ => HandleRevived()).AddTo(Disposables);
            _unitStatusView.TargetClicked.Subscribe(_ => HandleTargetClicked()).AddTo(Disposables);

            _unitStatusView.SetStaminaActive(_showStamina);
            _unitStatusView.SetPortrait(_portrait);
            SyncName();
            _pendingCard.Subscribe(HandlePendingCardChanged).AddTo(Disposables);
            _focusModel.FocusedTarget.Subscribe(HandleFocusedTargetChanged).AddTo(Disposables);
            _unitStatusView.SetHp(_unitStatusModel.CurrentHp, _unitStatusModel.MaxHp);
            _unitStatusView.SetDefeated(_unitStatusModel.CurrentHp == 0);
            _lastHp = _unitStatusModel.CurrentHp;
            if (_showStamina)
            {
                _unitStatusView.SetStamina(_unitStatusModel.Stamina.CurrentValue, _unitStatusModel.MaxStamina);
            }

            SyncStatusEffects();
            _unitStatusView.SetBlock(_unitStatusModel.StatusEffects.BlockValue, animate: false);
        }

        protected override void OnLocaleChanged()
        {
            SyncStatusEffects();
            SyncName();
        }

        // 見た目と挙動がずれないよう、選べるかは受け付け側と同じ判定を使う
        private void HandlePendingCardChanged(CardData pendingCard)
        {
            _unitStatusView.SetTargetSelectable(_canBeTargeted.Invoke(_unitStatusModel));
        }

        private void HandleFocusedTargetChanged(UnitStatusModel focused)
        {
            _unitStatusView.SetTargetFocused(focused == _unitStatusModel);
        }

        // 選べないユニットのクリックは報告先が弾くので、ここでは判定しない
        private void HandleTargetClicked()
        {
            _onTargetClicked.Invoke(_unitStatusModel);
        }

        private void SyncStatusEffects()
        {
            var displayData = new List<StatusEffectDisplayData>();
            foreach (var statusEffect in _unitStatusModel.StatusEffects)
            {
                displayData.Add(new StatusEffectDisplayData(
                    FormatNameWithValue(statusEffect),
                    StatusEffectTextHelper.GetDescription(statusEffect)));
            }

            _unitStatusView.SetStatusHeader(LocalizationHelper.GetUiText(UiTextKey.StatusHeader));
            _unitStatusView.SetStatusEffects(displayData);
        }

        // 値を持たない効果（無効化など）は名前だけ
        private string FormatNameWithValue(IStatusEffect effect)
        {
            string name = StatusEffectTextHelper.GetName(effect);
            return effect.Value != 0 ? $"{name} {effect.Value}" : name;
        }

        private void HandleStatusEffectsChanged()
        {
            SyncStatusEffects();
            SyncBlock();
            SyncStamina();
        }

        // メモリー増設が付いた・切れたときは最大値が変わる
        private void SyncStamina()
        {
            if (!_showStamina) return;
            _unitStatusView.SetStamina(_unitStatusModel.Stamina.CurrentValue, _unitStatusModel.MaxStamina);
        }

        private void SyncName()
        {
            _unitStatusView.SetName(_enemyData != null ? EnemyTextHelper.GetName(_enemyData) : null);
        }

        private void HandleStatusEffectValuesChanged()
        {
            SyncStatusEffects();
            SyncBlock();
        }

        // 吸収で減ったときは HP 変化の通知（吸収し切って HP が減らなくても来る）で、それ以外は状態効果の通知で呼ばれる
        private void SyncBlock()
        {
            _unitStatusView.SetBlock(_unitStatusModel.StatusEffects.BlockValue, animate: true);
        }

        // 生成で戦場に戻ったときは、回復の演出を出さずに描き直す
        private void HandleRevived()
        {
            _unitStatusView.SetHp(_unitStatusModel.CurrentHp, _unitStatusModel.MaxHp);
            _unitStatusView.SetDefeated(_unitStatusModel.CurrentHp == 0);
            _lastHp = _unitStatusModel.CurrentHp;
            SyncStatusEffects();
            _unitStatusView.SetBlock(_unitStatusModel.StatusEffects.BlockValue, animate: false);
        }

        private void HandleHpChanged(int currentHp, int maxHp)
        {
            int delta = currentHp - _lastHp;
            _unitStatusView.SetHp(currentHp, maxHp);
            _unitStatusView.PlayHpChanged(delta, DescribeHpChangeCause(delta));
            PlayHpChangedSe(delta);
            SyncBlock();
            _unitStatusView.SetDefeated(currentHp == 0);
            _lastHp = currentHp;
        }

        // 継続効果ならその効果、そうでなければ今使われているカード。回復が反転したときは反転させた効果も添える
        private string DescribeHpChangeCause(int delta)
        {
            string cause = null;
            var source = _unitStatusModel.LastHpChangeSource;
            if (source != null)
            {
                cause = StatusEffectTextHelper.GetName(source);
            }
            else
            {
                var card = _currentActionCard?.Invoke();
                if (card != null)
                {
                    cause = CardTextHelper.GetName(card);
                }
            }

            if (_unitStatusModel.LastHpChangeType == HpChangeType.Heal && delta < 0)
            {
                var reversal = _unitStatusModel.StatusEffects.FirstOrDefault(e => e.Id == HealReversalStatusEffect.EffectId);
                if (reversal != null)
                {
                    string reversalName = StatusEffectTextHelper.GetName(reversal);
                    cause = cause != null ? $"{cause}（{reversalName}）" : reversalName;
                }
            }
            return cause;
        }

        private void PlayHpChangedSe(int delta)
        {
            if (delta > 0)
            {
                _sePlayer.PlaySe(SeId.Heal);
            }
            else if (delta < 0)
            {
                _sePlayer.PlaySe(_unitStatusModel.LastHpChangeType == HpChangeType.TakePoisonDamage ? SeId.VirusTick : SeId.Hit);
            }
        }

        private void HandleStatusEffectApplied(IStatusEffect effect)
        {
            _unitStatusView.PlayStatusText(FormatNameWithValue(effect), isBlocked: false);
            // ブロックは BattleBlockBarrierView が自分の音を鳴らす
            if (!(effect is BlockStatusEffect))
            {
                _sePlayer.PlaySe(SeId.StatusApply);
            }
        }

        private void HandleStatusEffectBlocked(IStatusEffect effect)
        {
            string text = string.Format(
                LocalizationHelper.GetUiText(UiTextKey.StatusBlocked),
                StatusEffectTextHelper.GetName(effect));
            _unitStatusView.PlayStatusText(text, isBlocked: true);
            _sePlayer.PlaySe(SeId.Error);
        }

        private void HandleStaminaChanged(int stamina)
        {
            _unitStatusView.SetStamina(stamina, _unitStatusModel.MaxStamina);
        }
    }
}
