using UnityEditor;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>
    /// 設定アセットのインスペクタ。層を変えると SortingLayer も作り直すので、ここでは書き換えさせず Project Settings > Screen Sheet へ案内する。
    /// </summary>
    [CustomEditor(typeof(ScreenSheetSettings))]
    internal sealed class ScreenSheetSettingsEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            if (ScreenSheetSettingsStore.Get() != target)
            {
                EditorGUILayout.HelpBox(
                    "この設定は使われていません（使われるのは Project Settings > Screen Sheet の設定アセット）",
                    MessageType.Warning);
            }
            else
            {
                EditorGUILayout.HelpBox("Project Settings > Screen Sheet で編集します", MessageType.Info);
            }
            if (UnityEngine.GUILayout.Button("Project Settings を開く"))
            {
                SettingsService.OpenProjectSettings(ScreenSheetSettingsProvider.Path);
            }
        }
    }
}
