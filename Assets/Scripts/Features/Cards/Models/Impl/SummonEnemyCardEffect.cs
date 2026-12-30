using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 敵専用。味方の敵（_enemy）を最大HP _hp で戦場に出す。効果は2体のユニットしか知らないので、実際に出すのは実行する側で、
    /// ここは何を・どれだけのHPで出すかを持つだけ。
    /// </summary>
    [SpecId("SummonEnemy", "特殊/敵を召喚（敵用）")]
    public sealed class SummonEnemyCardEffect : CardEffectBase
    {
        private readonly EnemyData _enemy;
        private readonly int _hp;

        public EnemyData Enemy => _enemy;
        public int Hp => _hp;

        // 自分の側に味方を出す
        public override bool TargetsOpponent => false;

        public SummonEnemyCardEffect(
            [SpecAsset("召喚する敵")] EnemyData enemy,
            [SpecInt("HP", Min = 1, Default = 25)] int hp)
        {
            _enemy = enemy;
            _hp = hp;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["summonHp"] = _hp;
        }
    }
}
