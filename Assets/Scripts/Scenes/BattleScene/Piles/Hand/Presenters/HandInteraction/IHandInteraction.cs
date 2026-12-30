using System;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// 手札への入力（カーソル・クリック・タップ）でどの操作を呼ぶかを決める。マウスとタッチで差し替える。
    /// 操作そのものは IHandOperations（手札の Presenter）が持つ。
    /// </summary>
    internal interface IHandInteraction : IDisposable
    {
        void OnCardPointerChanged(BattleCardView view, bool isOver);

        void OnCardDwelled(BattleCardView view);

        void OnCardClicked(BattleCardView view);

        void OnPickerPointerChanged(bool isOver);

        // 並べ直すたびに呼ばれる（変わっていないこともある）
        void OnLiftedChanged(BattleCardView lifted);
    }

    /// <summary>
    /// 入力の解釈（IHandInteraction）から呼ぶ、手札の操作。どの1枚を選び、浮かせ、使うかの状態は実装側が持つ。
    /// </summary>
    internal interface IHandOperations
    {
        bool IsChoosingPurge { get; }

        BattleCardView PendingView { get; }

        BattleCardView InspectedView { get; }

        bool CanOperate(BattleCardView view);

        bool NeedsTargetChoice(BattleCardView view);

        // 使えなければ理由を出して、浮かせて見せる
        void Play(BattleCardView view);

        void Select(BattleCardView view);

        void Inspect(BattleCardView view);

        // 浮かせて見せているだけの1枚なら下ろす
        void Lower(BattleCardView view);

        void TogglePurgeMark(BattleCardView view);

        void ShowPreview(BattleCardView view);

        void HidePreview(BattleCardView view);

        void CancelTargetSelection();
    }
}
