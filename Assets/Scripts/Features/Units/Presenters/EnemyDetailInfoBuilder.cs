using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵詳細ウインドウに見せる敵1種類ぶん（EnemyDetailInfo）を、今の言語で組み立てる（マップの敵詳細とエネミーコレクション）。
    /// 数字とカードはデータから、特徴の文はテーブルから引くので、敵を調整しても表示がずれない。強さの上乗せがあれば上乗せ後の値にする。
    /// </summary>
    public static class EnemyDetailInfoBuilder
    {
        // まだ出会っていない敵の名前
        public const string UnknownName = "？？？";

        // 同じ敵をまとめて「x2」を添える
        public static List<EnemyDetailInfo> CreateGrouped(
            IEnumerable<EnemyData> lineup,
            EnemyStrength strength,
            AssetLoader assetLoader)
        {
            return lineup
                .Where(enemy => enemy != null)
                .GroupBy(enemy => enemy)
                .Select(group => Create(group.Key, group.Count(), strength, assetLoader))
                .ToList();
        }

        // まだ出会っていない敵。見た目は黒い影にするので立ち絵は渡し、名前・数字・特徴・カードは伏せる
        public static EnemyDetailInfo CreateUnknown(EnemyData enemy, AssetLoader assetLoader)
        {
            return new EnemyDetailInfo(
                enemy.Portrait,
                assetLoader.Get(enemy.Visual),
                UnknownName,
                1,
                "HP ???",
                LocalizationHelper.GetUiText(UiTextKey.EnemyUnknown),
                "",
                new EnemyDetailCardInfo[0],
                isDiscovered: false);
        }

        public static EnemyDetailInfo Create(
            EnemyData enemy,
            int count,
            EnemyStrength strength,
            AssetLoader assetLoader)
        {
            strength ??= EnemyStrength.None;
            string actions = enemy.MinActionCount == enemy.MaxActionCount
                ? enemy.MaxActionCount.ToString()
                : $"{enemy.MinActionCount}-{enemy.MaxActionCount}";
            string stats = $"HP {strength.ApplyToMaxHp(enemy.MaxHp)}   {string.Format(LocalizationHelper.GetUiText(UiTextKey.EnemyActionCount), actions)}";

            // 出やすさの調整で同じカードを複数持っていても、1回だけ載せる
            var cards = (enemy.Cards ?? new CardData[0])
                .Where(card => card != null)
                .Distinct()
                .Select(card => new EnemyDetailCardInfo(
                    card.Illustration,
                    CardTextHelper.GetName(card),
                    CardTextHelper.GetDescription(card)))
                .ToList();

            var effects = enemy.CreateInitialStatusEffects().Select(StatusEffectTextHelper.GetName).ToList();
            if (strength.AttackBonus > 0)
            {
                effects.Add($"{StatusEffectTextHelper.GetName(new LayerBoostStatusEffect(strength.AttackBonus))} +{strength.AttackBonus}");
            }

            return new EnemyDetailInfo(
                enemy.Portrait,
                assetLoader.Get(enemy.Visual),
                EnemyTextHelper.GetName(enemy),
                count,
                stats,
                EnemyTextHelper.GetDescription(enemy),
                string.Join(" / ", effects),
                cards);
        }
    }
}
