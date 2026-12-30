using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// 状態効果の名前と説明の文、ログに出す書式。
    /// どのテーブルをどの ID で引くかはここだけが知り、呼ぶ側はデータを渡す。
    /// </summary>
    public static class StatusEffectTextHelper
    {
        public const string NameTable = "StatusEffectName";
        public const string DescriptionTable = "StatusEffectDescription";
        public const string LogDetailTable = "StatusEffectLogDetail";

        public static string GetName(IStatusEffect statusEffect)
        {
            return LocalizationHelper.GetLocalizedString(NameTable, statusEffect.Id);
        }

        public static string GetDescription(IStatusEffect statusEffect)
        {
            return LocalizationHelper.GetLocalizedString(DescriptionTable, statusEffect.Id);
        }

        // {0}: 値・残りターン、{1}: 時間制の効果の効きの大きさ。説明と違って、値を埋めて読む前提の文
        public static string GetLogDetail(IStatusEffect statusEffect)
        {
            return LocalizationHelper.GetLocalizedString(LogDetailTable, statusEffect.Id);
        }
    }
}
