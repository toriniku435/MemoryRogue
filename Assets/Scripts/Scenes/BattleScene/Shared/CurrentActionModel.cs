using R3;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Shared
{
    /// <summary>
    /// いま処理中のカードとその使い手。書くのは Scope の司令塔 BattleFlow だけで、持つのは BattleModuleFactory。
    /// Units が読み、HP の数字の原因と使い手の行動アニメ、敵の行動の効果音に使う。継続効果（ウイルスなど）の間は空にしておき、そちらは状態効果の名前で出す。
    /// </summary>
    public sealed class CurrentActionModel
    {
        // 同じ使い手が同じカードを続けて使っても毎回届く
        private readonly Subject<(UnitStatusModel User, CardData Card)> _actionStarted = new Subject<(UnitStatusModel User, CardData Card)>();
        public Observable<(UnitStatusModel User, CardData Card)> ActionStarted => _actionStarted;

        public CardData Card { get; private set; }
        public UnitStatusModel User { get; private set; }

        public void Set(UnitStatusModel user, CardData card)
        {
            User = user;
            Card = card;
            _actionStarted.OnNext((user, card));
        }

        public void Clear()
        {
            User = null;
            Card = null;
        }
    }
}
