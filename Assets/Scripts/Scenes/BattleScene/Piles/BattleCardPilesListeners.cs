using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの置き場（Piles）の知らせのうち、向け先選び以外のもの。届け先は司令塔 BattleFlow が始めるときに BattleModuleConnector で決める。
    /// 一覧を開くか、ログに書くかは知らせるだけで決めない。
    /// </summary>
    public sealed class BattleCardPilesListeners
    {
        // 捨て札以外（次の手札・パージ）へ行ったときだけ
        public Action<CardData, CardDestination> OnCardDisposed { get; }
        // 積んだときだけ。戻した・実行したときは来ない
        public Action OnCardQueued { get; }
        // その山の開いた時点の写しを添える
        public Action<IReadOnlyList<CardData>> OnDiscardPileClicked { get; }
        public Action<IReadOnlyList<CardData>> OnPurgeClicked { get; }

        public BattleCardPilesListeners(
            Action<CardData, CardDestination> onCardDisposed,
            Action onCardQueued,
            Action<IReadOnlyList<CardData>> onDiscardPileClicked,
            Action<IReadOnlyList<CardData>> onPurgeClicked)
        {
            OnCardDisposed = onCardDisposed;
            OnCardQueued = onCardQueued;
            OnDiscardPileClicked = onDiscardPileClicked;
            OnPurgeClicked = onPurgeClicked;
        }
    }
}
