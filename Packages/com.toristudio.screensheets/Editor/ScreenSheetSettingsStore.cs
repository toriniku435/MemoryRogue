using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>
    /// どの ScreenSheetSettings を使うかと、その書き換え。EditorBuildSettings の設定オブジェクトとして覚え（clone した先でも同じものを使う）、
    /// ビルドに入るよう Preloaded Assets にも置く。何も無ければ既定で作る。
    /// </summary>
    internal static class ScreenSheetSettingsStore
    {
        internal const string DefaultAssetPath = "Assets/Settings/ScreenSheetSettings.asset";
        internal static readonly string[] DefaultLayerNames = { "Back", "BackEffect", "Front", "FrontEffect" };

        internal static ScreenSheetSettings Get()
        {
            EditorBuildSettings.TryGetConfigObject(ScreenSheetSettings.ConfigKey, out ScreenSheetSettings settings);
            return settings;
        }

        // 登録された設定。無ければプロジェクトにある設定を、それも無ければ既定で作って登録する
        internal static ScreenSheetSettings GetOrCreate()
        {
            var settings = Get();
            if (settings == null)
            {
                var guid = AssetDatabase.FindAssets("t:" + nameof(ScreenSheetSettings)).FirstOrDefault();
                settings = guid != null ? AssetDatabase.LoadAssetAtPath<ScreenSheetSettings>(AssetDatabase.GUIDToAssetPath(guid)) : CreateDefault();
                Debug.Log($"ScreenSheet の設定に {AssetDatabase.GetAssetPath(settings)} を使います");
            }
            Register(settings);
            FillLayerNames(settings);
            return settings;
        }

        // 使う設定にし、Preloaded Assets に置く（ほかの ScreenSheetSettings は外す）
        internal static void Register(ScreenSheetSettings settings)
        {
            if (Get() != settings)
            {
                EditorBuildSettings.AddConfigObject(ScreenSheetSettings.ConfigKey, settings, true);
            }

            var preloaded = PlayerSettings.GetPreloadedAssets();
            var next = preloaded.Where(asset => asset != null && !(asset is ScreenSheetSettings)).Append(settings).ToArray();
            if (!preloaded.SequenceEqual(next))
            {
                PlayerSettings.SetPreloadedAssets(next);
                AssetDatabase.SaveAssets();
            }
        }

        // 層（名前と ID、奥から手前の順）を書き換える
        internal static void SetLayers(ScreenSheetSettings settings, string[] names, int[] ids)
        {
            var so = new SerializedObject(settings);
            SetArray(so.FindProperty("_sheetLayerNames"), names.Length, (p, i) => p.stringValue = names[i]);
            SetArray(so.FindProperty("_sheetLayers"), ids.Length, (p, i) => p.intValue = ids[i]);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        internal static void SetMaxSheetCount(ScreenSheetSettings settings, int count)
        {
            var so = new SerializedObject(settings);
            so.FindProperty("_maxSheetCount").intValue = Mathf.Max(1, count);
            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            AssetDatabase.SaveAssetIfDirty(settings);
        }

        // 名前を持つ前の設定や、層だけ書き換えられた設定に、今の Tags and Layers から名前を埋める
        private static void FillLayerNames(ScreenSheetSettings settings)
        {
            var ids = settings.SheetLayers;
            var names = settings.SheetLayerNames;
            if (names.Length == ids.Length && names.All(n => !string.IsNullOrEmpty(n))) return;

            var filled = ids.Select((id, i) => i < names.Length && !string.IsNullOrEmpty(names[i]) ? names[i]
                : SortingLayer.IsValid(id) ? SortingLayer.IDToName(id) : $"Layer{i}").ToArray();
            SetLayers(settings, filled, ids);
        }

        private static ScreenSheetSettings CreateDefault()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DefaultAssetPath));
            var settings = ScriptableObject.CreateInstance<ScreenSheetSettings>();
            AssetDatabase.CreateAsset(settings, DefaultAssetPath);

            // 同じ名前の層がもうあれば、その ID を使う（その層を付けたアセットが繋がったままになる）
            var existing = ScreenSheetSortingLayerSync.ReadLayers();
            var ids = new int[DefaultLayerNames.Length];
            for (int i = 0; i < ids.Length; i++)
            {
                var match = existing.FirstOrDefault(l => l.Name == DefaultLayerNames[i]);
                ids[i] = match.Name != null ? (int)match.Id : (int)ScreenSheetSortingLayerSync.NewTemplateId(ids.Select(id => (uint)id));
            }
            SetLayers(settings, DefaultLayerNames, ids);
            return settings;
        }

        private static void SetArray(SerializedProperty array, int length, System.Action<SerializedProperty, int> set)
        {
            array.arraySize = length;
            for (int i = 0; i < length; i++)
            {
                set(array.GetArrayElementAtIndex(i), i);
            }
        }
    }
}
