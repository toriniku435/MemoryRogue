namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵の強さの上乗せ（最大HPの倍率と攻撃ダメージの上乗せ）。戦闘はこれを当てはめるだけで、どのモードの何階層の値かは知らない。
    /// </summary>
    public sealed class EnemyStrength
    {
        // ストーリー
        public static readonly EnemyStrength None = new EnemyStrength(100, 0);

        // 100 でそのまま
        public int HpPercent { get; }

        // 階層ブーストの状態効果として付ける
        public int AttackBonus { get; }

        public EnemyStrength(int hpPercent, int attackBonus)
        {
            HpPercent = hpPercent < 1 ? 1 : hpPercent;
            AttackBonus = attackBonus < 0 ? 0 : attackBonus;
        }

        // 端数は切り捨て、1 以上
        public int ApplyToMaxHp(int maxHp)
        {
            long scaled = (long)maxHp * HpPercent / 100;
            if (scaled < 1) return 1;
            return scaled > int.MaxValue ? int.MaxValue : (int)scaled;
        }
    }
}
