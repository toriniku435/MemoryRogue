using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 敵が自分の番に何をどれだけするかの規則: 停止で減った行動、グリッチの割り込みの抽選、味方を狙うカードの対象。
    /// いつ・どの順で動かすかは BattleProgress、効果を当てるのは CardEffectApplyUseCase。
    /// </summary>
    public sealed class EnemyActionUseCase
    {
        private readonly UnitStatusModel _player;
        private readonly EnemyPartyModel _party;
        private readonly CardEffectApplyUseCase _effectUseCase;
        private readonly System.Random _random;

        public EnemyActionUseCase(
            UnitStatusModel player,
            EnemyPartyModel party,
            CardEffectApplyUseCase effectUseCase,
            System.Random random)
        {
            _player = player;
            _party = party;
            _effectUseCase = effectUseCase;
            _random = random;
        }

        // 番を始めた（ResolveTurnStartEffects）後に1回だけ呼ぶ。停止で減っていれば予定の先頭からその回数だけ。
        // グリッチの抽選もここで済ませ、当たった行動の前に割り込みを差し込む（予定に無いので行動予告には出ない不意打ち）
        public IReadOnlyList<EnemyTurnAction> RollTurnActions(UnitStatusModel enemy)
        {
            var planned = _party.PlannedActionsOf(enemy);
            int count = _party.AllowedActionCountOf(enemy);
            var glitch = FindGlitch(enemy);
            var actions = new List<EnemyTurnAction>(count);
            for (int i = 0; i < count; i++)
            {
                if (RollsGlitch(glitch))
                {
                    actions.Add(new EnemyTurnAction(glitch.InterruptCard, targetsSelf: true));
                }
                actions.Add(new EnemyTurnAction(planned[i], targetsSelf: false));
            }
            return actions;
        }

        // 味方を狙うカード（ボットの修復）は、番の途中で一番弱っている味方が変わるので、撃つときに選ぶ
        public void Execute(EnemyTurnAction action, UnitStatusModel enemy)
        {
            var card = action.Card;
            var target = action.TargetsSelf ? enemy
                : card.ChoosesAlly ? (_party.FindWeakestLiving() ?? enemy)
                : _player;
            _effectUseCase.ExecuteEnemyCard(card, enemy, target);
        }

        private bool RollsGlitch(GlitchStatusEffect glitch)
        {
            if (glitch == null || glitch.InterruptCard == null || glitch.Amount <= 0) return false;
            return _random.Next(100) < glitch.Amount;
        }

        private GlitchStatusEffect FindGlitch(UnitStatusModel unit)
        {
            foreach (var effect in unit.StatusEffects)
            {
                if (effect is GlitchStatusEffect glitch && !glitch.IsExpired)
                {
                    return glitch;
                }
            }
            return null;
        }
    }
}
