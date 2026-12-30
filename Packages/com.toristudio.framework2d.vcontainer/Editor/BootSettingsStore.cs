using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToriStudio.Framework2D.VContainer.Editor
{
    /// <summary>
    /// どの BootSettings を使うか。EditorBuildSettings の設定オブジェクトとして覚え（clone した先でも同じものを使う）、ビルドに入るよう Preloaded Assets にも置く。
    /// 無ければ作り、出すプレハブは候補が1つだけなら自動で選ぶ。
    /// </summary>
    internal static class BootSettingsStore
    {
        private const string DefaultAssetPath = "Assets/Settings/BootSettings.asset";

        internal static BootSettings GetOrCreate()
        {
            var settings = BootSettings.Current;
            if (settings == null)
            {
                settings = AssetDatabase.FindAssets("t:" + nameof(BootSettings))
                    .Select(guid => AssetDatabase.LoadAssetAtPath<BootSettings>(AssetDatabase.GUIDToAssetPath(guid)))
                    .FirstOrDefault(asset => asset != null);
                if (settings == null)
                {
                    settings = CreateDefault();
                }
                EditorBuildSettings.AddConfigObject(BootSettings.ConfigKey, settings, true);
                Debug.Log($"起動の設定に {AssetDatabase.GetAssetPath(settings)} を使います");
            }
            Preload(settings);
            return settings;
        }

        // プレハブをすべて開いて探すので、未設定のとき（再生とビルドの直前）だけ呼ぶ
        internal static void FillRootScope(BootSettings settings)
        {
            if (settings.RootScope != null) return;

            var candidates = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" })
                .Select(guid => AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(prefab => prefab != null)
                .Select(prefab => prefab.GetComponent<RootLifetimeScopeBase>())
                .Where(scope => scope != null)
                .ToList();
            if (candidates.Count != 1) return;

            var serialized = new SerializedObject(settings);
            serialized.FindProperty("_rootScope").objectReferenceValue = candidates[0];
            serialized.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(settings);
            Debug.Log($"起動で出すプレハブに {AssetDatabase.GetAssetPath(candidates[0])} を選びました", settings);
        }

        private static BootSettings CreateDefault()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DefaultAssetPath));
            var settings = ScriptableObject.CreateInstance<BootSettings>();
            AssetDatabase.CreateAsset(settings, DefaultAssetPath);
            return settings;
        }

        private static void Preload(BootSettings settings)
        {
            var preloaded = PlayerSettings.GetPreloadedAssets();
            if (preloaded.Contains(settings)) return;

            PlayerSettings.SetPreloadedAssets(
                preloaded.Where(asset => asset != null && !(asset is BootSettings)).Append(settings).ToArray());
            AssetDatabase.SaveAssets();
        }
    }
}
