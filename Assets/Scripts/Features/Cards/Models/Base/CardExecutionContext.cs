using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// プレイヤーがカードを実行するときの、2体のユニットだけでは分からない事情（IExecutionContextCardEffect に渡す）。
    /// 組み立てるのは実行する側。
    /// </summary>
    public sealed class CardExecutionContext
    {
        // 手札に残っているカードの数
        public int HandCount { get; }

        // 使用者が先頭
        public IReadOnlyList<UnitStatusModel> AllUnits { get; }

        // 召喚で戻ってきた敵は、倒すたびに数える
        public int DefeatedEnemyCount { get; }

        public CardExecutionContext(
            int handCount,
            IReadOnlyList<UnitStatusModel> allUnits,
            int defeatedEnemyCount = 0)
        {
            HandCount = handCount < 0 ? 0 : handCount;
            AllUnits = allUnits ?? new UnitStatusModel[0];
            DefeatedEnemyCount = defeatedEnemyCount < 0 ? 0 : defeatedEnemyCount;
        }
    }

    /// <summary>
    /// 手札の数や敵味方すべてのユニットを見て効く効果。プレイヤーが実行するときは Execute の代わりに ExecuteWithContext が呼ばれ、
    /// 事情の分からない場面（敵が使うなど）では普通に Execute が呼ばれる。
    /// </summary>
    public interface IExecutionContextCardEffect
    {
        void ExecuteWithContext(UnitStatusModel user, UnitStatusModel target, CardExecutionContext context);
    }

    /// <summary>
    /// 使うのにトークンを払う効果（クラウドバースト）。払えるかの判定と支払いは実行する側が行い、ここは額を持つだけ。
    /// 積むときに払い、負けても戻らない。
    /// </summary>
    public interface ITokenCostCardEffect
    {
        int TokenCost { get; }
    }
}
