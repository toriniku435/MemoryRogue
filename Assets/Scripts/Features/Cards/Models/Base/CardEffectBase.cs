using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// カードの効果の基底。どちら側に効くかと説明文の数値は、新しい効果で書き忘れないよう abstract にしてある。
    /// </summary>
    public abstract class CardEffectBase : ICardEffect
    {
        // カテゴリを足したときに書き忘れないよう、virtual ではなく abstract にしている
        public abstract bool TargetsOpponent { get; }

        // 全体に作用するのは例外
        public virtual bool TargetsAllOpponents => false;

        // 味方を選んで作用するのも例外（敵の味方回復）
        public virtual bool ChoosesAlly => false;

        protected abstract void OnExecute(UnitStatusModel user, UnitStatusModel target);

        public void Execute(UnitStatusModel user, UnitStatusModel target)
        {
            OnExecute(user, target);
        }

        public abstract void AddDescriptionValues(IDictionary<string, object> values);
    }
}