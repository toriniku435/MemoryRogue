using UnityEditor;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>SortingLayer を設定どおりに作り直すメニュー</summary>
    public static class ScreenSheetSortingLayerMenu
    {
        [MenuItem("Tools/ScreenSheet/Settings")]
        public static void Open() => SettingsService.OpenProjectSettings(ScreenSheetSettingsProvider.Path);
    }
}
