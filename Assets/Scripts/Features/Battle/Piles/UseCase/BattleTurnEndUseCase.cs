namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// プレイヤーのターンの片付け: 手札と残ったカードを捨て札へ送り、このターンの選択と記憶（リドゥ・チェーン）を忘れる。
    /// メモリーを戻すのと状態効果のターンの処理（UnitStatusModel.ResolveTurnEndEffects）はターンの決まりなので、BattleProgress が呼ぶ
    /// </summary>
    public sealed class BattleTurnEndUseCase
    {
        private readonly BattleCardPilesModel _piles;
        private readonly CardHistoryModel _history;

        public BattleTurnEndUseCase(BattleCardPilesModel piles, CardHistoryModel history)
        {
            _piles = piles;
            _history = history;
        }

        public void DiscardHandAndQueue()
        {
            _piles.Selection.Clear();
            _history.ForgetTurn();

            _piles.DiscardLeftoverQueuedCards();
            _piles.DiscardHand();
        }
    }
}
