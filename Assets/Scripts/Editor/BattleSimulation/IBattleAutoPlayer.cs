using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// シミュレーションで、プレイヤーの代わりに1ターン分のカードを選ぶ。
    /// 本編の画面と同じく BattleRules.QueueUseCase で積むだけで、実行はしない。乱数は使わない（同じシードなら同じ戦闘にするため）。
    /// </summary>
    public interface IBattleAutoPlayer
    {
        void QueueCards(BattleRules rules);
    }
}
