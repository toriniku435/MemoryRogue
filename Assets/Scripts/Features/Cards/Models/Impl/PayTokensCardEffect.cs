using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Specs;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 使うのに _tokenCost トークンを払う（クラウドバースト）。払うのは積むときで負けても戻らず、
    /// 支払いは実行する側が行うので、実行したときには何もしない。
    /// </summary>
    [SpecId("PayTokens", "コスト/トークンを払う")]
    public sealed class PayTokensCardEffect : CardEffectBase, ITokenCostCardEffect
    {
        private readonly int _tokenCost;

        public int TokenCost => _tokenCost;

        // 対象はほかの効果が決める
        public override bool TargetsOpponent => false;

        public PayTokensCardEffect([SpecInt("払うトークン", Min = 0, Default = 100)] int tokenCost)
        {
            _tokenCost = tokenCost;
        }

        protected override void OnExecute(UnitStatusModel user, UnitStatusModel target)
        {
        }

        public override void AddDescriptionValues(IDictionary<string, object> values)
        {
            values["tokenCost"] = _tokenCost;
        }
    }
}
