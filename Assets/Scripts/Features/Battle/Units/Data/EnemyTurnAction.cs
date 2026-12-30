using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 敵の番の1回の行動: 撃つカードと、自分に撃つか（グリッチの割り込み）。
    /// 自分に撃たない行動の対象（プレイヤーか、一番弱っている味方か）は、実行するときに決める。
    /// </summary>
    public readonly struct EnemyTurnAction
    {
        public CardData Card { get; }
        public bool TargetsSelf { get; }

        public EnemyTurnAction(CardData card, bool targetsSelf)
        {
            Card = card;
            TargetsSelf = targetsSelf;
        }
    }
}
