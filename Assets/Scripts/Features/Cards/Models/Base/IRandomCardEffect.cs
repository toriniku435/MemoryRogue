using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 運で結果が変わる効果（ブルートフォース）。敵味方どちらが使うときも、Execute の代わりに ExecuteWithRandom が呼ばれる。
    /// 乱数を自分で作ると同じシードで同じ戦闘にならないので、実行する側から受け取る。
    /// </summary>
    public interface IRandomCardEffect
    {
        void ExecuteWithRandom(UnitStatusModel user, UnitStatusModel target, System.Random random);
    }
}
