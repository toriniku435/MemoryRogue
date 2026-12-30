using System;
using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// デッキ編集（コマンドビルド）。開くたびに、そのときの所持カードとデッキから編集を始める。
    /// </summary>
    public sealed class DeckEditInitData : WindowInitData<EmptyShowData>, ICatalogWindowData
    {
        public WindowId Id => WindowId.DeckEdit;

        // 同じものは個数分並べる
        public Func<IReadOnlyList<CardData>> GetOwnedCards { get; }

        public Func<IReadOnlyList<IReadOnlyList<CardData>>> GetDecks { get; }

        public Func<int> GetActiveIndex { get; }

        // null ならこの画面の既定の割合で組む
        public AutoDeckRule AutoDeckRule { get; }

        public WindowHandler<ConfirmShowData> Confirm { get; }

        // 編集後のデッキの一覧, アクティブな番号
        public Action<CardData[][], int> OnSaved { get; }

        // 同じウインドウをマップからも開くので、開くのは呼ぶ側
        public Action OnEnemyDetailClicked { get; }

        // 全部踏破した後は見せる相手がいない。開くたびに見る
        public Func<bool> CanOpenEnemyDetail { get; }

        public DeckEditInitData(
            Func<IReadOnlyList<CardData>> getOwnedCards,
            Func<IReadOnlyList<IReadOnlyList<CardData>>> getDecks,
            Func<int> getActiveIndex,
            AutoDeckRule autoDeckRule,
            WindowHandler<ConfirmShowData> confirm,
            Action<CardData[][], int> onSaved,
            Action onEnemyDetailClicked,
            Func<bool> canOpenEnemyDetail)
        {
            GetOwnedCards = getOwnedCards;
            GetDecks = getDecks;
            GetActiveIndex = getActiveIndex;
            AutoDeckRule = autoDeckRule;
            Confirm = confirm;
            OnSaved = onSaved;
            OnEnemyDetailClicked = onEnemyDetailClicked;
            CanOpenEnemyDetail = canOpenEnemyDetail;
        }
    }
}
