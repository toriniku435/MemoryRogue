
namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// タッチでの手札の操作: 1回目のタップで説明を出して浮かせ、浮いている1枚をもう一度タップすると使う。
    /// 説明は別のものをタップするまで出し続け、下ろすのは何も無い所のタップ（BattleCancelAreaView）。
    /// カーソルの出入りは使わない（指が触れた・離れた瞬間に enter / exit が来て、離しただけで説明が消えてしまう）。
    /// </summary>
    internal sealed class TouchHandInteraction : IHandInteraction
    {
        private readonly IHandOperations _hand;

        public TouchHandInteraction(IHandOperations hand)
        {
            _hand = hand;
        }

        public void OnCardPointerChanged(BattleCardView view, bool isOver) { }

        public void OnCardDwelled(BattleCardView view) { }

        public void OnPickerPointerChanged(bool isOver) { }

        public void OnLiftedChanged(BattleCardView lifted) { }

        public void OnCardClicked(BattleCardView view)
        {
            _hand.ShowPreview(view);
            if (!_hand.CanOperate(view)) return;

            if (_hand.IsChoosingPurge)
            {
                _hand.TogglePurgeMark(view);
                return;
            }

            // 使えないカードの理由は2回目のタップで出す（1回目は浮かせて見せるだけ）
            if (view == _hand.PendingView || view == _hand.InspectedView)
            {
                _hand.Play(view);
                return;
            }

            if (_hand.NeedsTargetChoice(view))
            {
                _hand.Select(view);
            }
            else
            {
                _hand.Inspect(view);
            }
        }

        public void Dispose() { }
    }
}
