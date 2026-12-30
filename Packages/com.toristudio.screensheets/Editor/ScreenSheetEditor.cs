using UnityEditor;
using UnityEngine;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>ScreenSheet のインスペクタ。ポストプロセスを使わないシートでは、その設定項目を出さない</summary>
    [CustomEditor(typeof(ScreenSheet))]
    public sealed class ScreenSheetEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var options = serializedObject.FindProperty("_options");
            EditorGUILayout.PropertyField(options.FindPropertyRelative("_skipBehind"));
            EditorGUILayout.PropertyField(options.FindPropertyRelative("_blurBehind"));
            EditorGUILayout.PropertyField(options.FindPropertyRelative("_blockBehindInput"));

            var postProcess = options.FindPropertyRelative("_postProcess");
            EditorGUILayout.PropertyField(postProcess);
            if (postProcess.boolValue)
            {
                using (new EditorGUI.IndentLevelScope())
                {
                    DrawOverride(options, "_overridePostProcessUntil", "_postProcessUntilLayer");
                    DrawOverride(options, "_overrideVolumeProfile", "_volumeProfile");
                }
            }

            serializedObject.ApplyModifiedProperties();

            var sheet = (ScreenSheet)target;
            if (Application.isPlaying)
            {
                EditorGUILayout.Space();
                int index = ScreenSheetFacade.Instance.IndexOf(sheet);
                EditorGUILayout.LabelField(
                    "Index",
                    index != ScreenSheetConstant.NoIndex ? index.ToString() : (ScreenSheetFacade.Instance.IsActive(sheet) ? "上限超過" : "無効"));
            }
            EditorGUILayout.HelpBox(
                "ポストプロセスの層とプロファイルは、上書きしなければ ScreenSheetFacade（カメラのプレハブ）の既定を使います。",
                MessageType.None);
            EditorGUILayout.HelpBox(
                "このオブジェクトの配下がひとつのシートです（別の ScreenSheet の配下を除く）。シーンでは、描画に関わるものをすべてこの子に置きます。",
                MessageType.None);
        }

        private void DrawOverride(SerializedProperty options, string toggleName, string valueName)
        {
            var toggle = options.FindPropertyRelative(toggleName);
            EditorGUILayout.PropertyField(toggle);
            if (!toggle.boolValue) return;
            using (new EditorGUI.IndentLevelScope())
            {
                EditorGUILayout.PropertyField(options.FindPropertyRelative(valueName));
            }
        }
    }
}
