using System.Collections.Generic;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// 戦闘の山の一覧に出す山。
    /// </summary>
    public enum BattlePileKind
    {
        Discard,
        Purge,
    }

    /// <summary>
    /// 山の一覧を開くときに渡すもの。中身は開いた時点の写しで、開いている間に山が変わっても直さない（開き直せば新しくなる）。
    /// </summary>
    public sealed class BattlePileShowData : WindowShowData
    {
        public BattlePileKind Pile { get; }
        public IReadOnlyList<CardData> Cards { get; }

        public BattlePileShowData(BattlePileKind pile, IReadOnlyList<CardData> cards)
        {
            Pile = pile;
            Cards = cards;
        }
    }
}
