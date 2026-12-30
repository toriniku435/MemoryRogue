using System;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// プレイヤーのターンの初めに手札（手札）を引く。何枚引くかを決め、束の間の移動は BattleCardPilesModel に任せる
    /// </summary>
    public sealed class BattleDrawUseCase
    {
        private readonly UnitStatusModel _player;
        private readonly BattleCardPilesModel _piles;

        public BattleDrawUseCase(UnitStatusModel player, BattleCardPilesModel piles)
        {
            _player = player;
            _piles = piles;
        }

        public void Draw()
        {
            // 減らす効果が重なっても最低1枚は引くが、バッファロック（DrawCap）はその後に掛かるので 0 枚にもなる
            int handSize = Math.Max(
                1,
                _player.StatusEffects.CalculateLimit(StatLimitType.HandSize, BattleCardPilesModel.MaxHandSize));
            handSize = Math.Min(handSize, _player.StatusEffects.CalculateLimit(StatLimitType.DrawCap, int.MaxValue));

            _piles.Draw(handSize);
        }
    }
}
