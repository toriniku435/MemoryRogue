namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵が1ターン分の行動を決めるときの戦況（決めるのはプレイヤーの番の頭）。使わない Picker は無視してよい。
    /// default は「HP満タン・味方なし・1ターン目」として扱う。
    /// </summary>
    public readonly struct EnemyPickContext
    {
        public int CurrentHp { get; }
        public int MaxHp { get; }

        // 自分以外
        public int LivingAllyCount { get; }

        // 1始まり。0 は不明
        public int TurnNumber { get; }

        // 味方がいるターンを終えると 0 に戻る
        public int TurnsAlone { get; }

        // この戦闘の乱数。無ければ Picker が自分のものを使う
        public System.Random Random { get; }

        // 最大HPが分からなければ 100
        public int HpPercent => MaxHp <= 0 ? 100 : CurrentHp * 100 / MaxHp;

        public EnemyPickContext(
            int currentHp,
            int maxHp,
            int livingAllyCount,
            int turnNumber,
            int turnsAlone,
            System.Random random = null)
        {
            CurrentHp = currentHp;
            MaxHp = maxHp;
            LivingAllyCount = livingAllyCount;
            TurnNumber = turnNumber;
            TurnsAlone = turnsAlone;
            Random = random;
        }
    }
}
