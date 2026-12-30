using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// バトルログの1件。何が起きたかをデータのまま持ち、文章にするのは Monitor の BattleLogFormatter
    /// （表示の言語が変わっても引き直せるように）
    /// </summary>
    public sealed class BattleLogEntry
    {
        public BattleLogKind Kind { get; }
        // 誰の行動の結果か（色分けに使う）。ターンの区切りでは null
        public BattleLogUnit Actor { get; }
        public BattleLogUnit Subject { get; }
        // CardUsed のみ。使用者自身なら null
        public BattleLogUnit Target { get; }
        public CardData Card { get; }
        public IStatusEffect Effect { get; }
        public int Amount { get; }
        // StatusDetail のみ: 時間制の効果の大きさ。効果のインスタンスは戦闘中に変わるので、記録した時点の値を控える
        public int EffectAmount { get; }

        public BattleLogEntry(
            BattleLogKind kind,
            BattleLogUnit actor = null,
            BattleLogUnit subject = null,
            BattleLogUnit target = null,
            CardData card = null,
            IStatusEffect effect = null,
            int amount = 0,
            int effectAmount = 0)
        {
            Kind = kind;
            Actor = actor;
            Subject = subject;
            Target = target;
            Card = card;
            Effect = effect;
            Amount = amount;
            EffectAmount = effectAmount;
        }
    }
}
