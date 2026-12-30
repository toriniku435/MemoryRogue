using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// カードの対象を決める: 選ぶ余地が無いときの対象、クリックだけで使うときの狙い先（ChooseTarget）、選べる対象か、倒れていたときの振り直し。
    /// 敵の並びは EnemyPartyModel に Func で聞くだけで、敵を保持しない。
    /// </summary>
    public sealed class BattleTargetResolver
    {
        private readonly UnitStatusModel _player;
        private readonly Func<UnitStatusModel, UnitStatusModel> _findAlternativeTarget;
        // 渡されなければ全体攻撃も選んだ1体にだけ当たる（テストなどで敵の並びを用意しない場合）
        private readonly Func<IReadOnlyList<UnitStatusModel>> _getLivingOpponents;
        private readonly Func<UnitStatusModel> _getPriorityOpponent;

        // 敵の並びを聞けないときは null
        public IReadOnlyList<UnitStatusModel> LivingOpponents => _getLivingOpponents?.Invoke();

        public BattleTargetResolver(
            UnitStatusModel player,
            Func<UnitStatusModel, UnitStatusModel> findAlternativeTarget,
            Func<IReadOnlyList<UnitStatusModel>> getLivingOpponents,
            Func<UnitStatusModel> getPriorityOpponent)
        {
            _player = player;
            _findAlternativeTarget = findAlternativeTarget;
            _getLivingOpponents = getLivingOpponents;
            _getPriorityOpponent = getPriorityOpponent;
        }

        // 相手に効くカードは、全体に効くか生きている敵が1体だけなら決まる。選ぶ必要があれば null
        public UnitStatusModel FindAutoTarget(CardData cardData)
        {
            if (!cardData.TargetsOpponent) return _player;

            var living = LivingOpponents;
            if (living == null || living.Count == 0) return null;
            if (living.Count == 1) return living[0];

            foreach (var effect in cardData.Effects)
            {
                if (effect != null && effect.TargetsOpponent && !effect.TargetsAllOpponents) return null;
            }
            return living[0];
        }

        // 選ばせずに向ける相手。usePriority なら、選ぶ余地があっても優先ターゲットに向ける。選ばせる必要があれば null
        public UnitStatusModel ChooseTarget(CardData cardData, bool usePriority)
        {
            return FindAutoTarget(cardData) ?? (usePriority ? FindFrontOpponent() : null);
        }

        public UnitStatusModel FindFrontOpponent()
        {
            var living = LivingOpponents;
            if (living == null || living.Count == 0) return null;

            var priority = _getPriorityOpponent?.Invoke();
            if (priority != null)
            {
                foreach (var unit in living)
                {
                    if (unit == priority) return priority;
                }
            }
            return living[0];
        }

        public bool CanTarget(CardData cardData, UnitStatusModel target)
        {
            if (target.CurrentHp == 0) return false;
            return cardData.TargetsOpponent != (target == _player);
        }

        // 代わりが見つからない（全滅済みなど）ときは元の対象のまま撃つ（BattleProgress は全滅したら次のカードへ進まない）
        public UnitStatusModel Resolve(UnitStatusModel target)
        {
            if (target.CurrentHp > 0) return target;

            return _findAlternativeTarget?.Invoke(target) ?? target;
        }

        // プレイヤーが先頭。敵の並びを聞けないとき（テストなど）は、対象だけを足す
        public List<UnitStatusModel> AllLivingUnits(UnitStatusModel target)
        {
            var units = new List<UnitStatusModel> { _player };
            var living = LivingOpponents;
            if (living != null)
            {
                units.AddRange(living);
            }
            else if (target != null && target != _player)
            {
                units.Add(target);
            }
            return units;
        }
    }
}
