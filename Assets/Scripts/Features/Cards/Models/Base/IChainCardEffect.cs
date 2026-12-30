using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Cards
{
    /// <summary>
    /// 順番どおりに続けて使うと成立するカードの1段（エクスプロイトチェーン）。強すぎないよう、成立したら連なりをまとめてパージする。
    /// 効果は山札を知らないので、連なりを覚えてパージするのは実行する側（BattleCardExecuteUseCase）。
    /// </summary>
    public interface IChainCardEffect
    {
        // ここから数え直す
        bool StartsChain { get; }

        // 実行する前に聞く（最後の段で、直前の段まで進んでいるか）
        bool CompletesChain(UnitStatusModel user);
    }
}
