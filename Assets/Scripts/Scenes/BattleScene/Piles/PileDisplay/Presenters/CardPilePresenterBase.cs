using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの山（手札・山札・捨て札・パージ）の Presenter の基底。山の変化と言語切り替えで Sync を呼ぶ。
    /// 何をどう表示するかは派生クラスの Sync が決める。
    /// </summary>
    public abstract class CardPilePresenterBase : PresenterBase
    {
        protected readonly CardPileModel Pile;

        protected CardPilePresenterBase(CardPileModel cardPileModel)
        {
            Pile = cardPileModel;
        }

        protected override void OnInitialize()
        {
            Pile.CardAdded.Subscribe(_ => Sync(Pile)).AddTo(Disposables);
            Pile.CardRemoved.Subscribe(_ => Sync(Pile)).AddTo(Disposables);
            Pile.Cleared.Subscribe(_ => Sync(Pile)).AddTo(Disposables);

            Sync(Pile);
        }

        protected sealed override void OnLocaleChanged()
        {
            Sync(Pile);
        }

        protected abstract void Sync(CardPileModel cardPileModel);
    }
}
