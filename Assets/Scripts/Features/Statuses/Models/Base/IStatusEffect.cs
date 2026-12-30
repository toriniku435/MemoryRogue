using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// ユニットに付く状態効果1つ。値の種類ごとの割り込みフックとターン・カードのフックを持ち、どれも関心の無いものは素通しにする。
    /// 重ねがけの振る舞い（OnDuplicated）は効果ごとに決める。
    /// </summary>
    public interface IStatusEffect
    {
        string Id { get; }

        int Value { get; }

        bool IsExpired { get; }

        // value はHPの変動量（マイナスで減少）なので、ダメージにだけ関心のある効果はプラスを素通しすること。
        // 関心の無い type もそのまま返すこと（StatusEffectBase の既定実装がそうなっている）
        int OnHpChange(HpChangeType type, int value);

        int OnStaminaChange(StaminaChangeType type, int value);

        // 与える側の割り込み（強化バフなど）。value は大きさ（プラス）で、符号は持たない
        int OnDealtValue(DealtValueType type, int value);

        // value は割り込み前の上限。関心の無い type はそのまま返すこと
        int OnStatLimit(StatLimitType type, int value);

        // 「次に実行するカード」に効く効果は、ここで既に付いていた分だけを対象にする
        // （そのカード自身が付けた効果を、そのカードで使い切らないように）
        void OnCardExecutionStart();

        CardDestination OnCardDestination(CardDestination destination);

        // 行き先を決めたあと。使い切る効果はここで IsExpired を立てる
        void OnCardExecutionEnd();

        void OnTurnStart(UnitStatusModel owner);

        void OnTurnEnd(UnitStatusModel owner);

        // true を返すとその効果は付かない（ウイルス無効など）
        bool BlocksStatusEffect(IStatusEffect incoming);

        // 加算・上書き・無視など、重複時の振る舞いは効果ごとに決める
        void OnDuplicated(int value);

        bool IsSameEffect(IStatusEffect other);

        // カードで付いたものではなく生まれつきの性質か。フォーマットでも消えない
        bool IsTrait { get; }
    }
}
