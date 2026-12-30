using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 積むときにプレイヤーが手札から選んだカードをパージし、その数で効く効果。選ばせて預かりパージするのは実行する側で、
    /// ここには実際にパージした数を渡して ExecuteWithPurged を呼ぶ。手札の無い場面（敵が使うなど）では普通に Execute が呼ばれる。
    /// </summary>
    public interface IHandPurgeCardEffect
    {
        int HandPurgeCount { get; }

        // 0..HandPurgeCount
        void ExecuteWithPurged(UnitStatusModel user, UnitStatusModel target, int purgedCount);
    }
}
