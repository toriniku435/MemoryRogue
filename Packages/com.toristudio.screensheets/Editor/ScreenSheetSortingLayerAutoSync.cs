using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>
    /// SortingLayer を設定どおりに保つ（Tags and Layers で直接変えられたものは戻す）。スクリプトの読み込み、設定の保存・インポートのときに走る。
    /// Tags and Layers の変更には通知が無いので、1秒ごとに並びを見比べる。
    /// </summary>
    [InitializeOnLoad]
    internal sealed class ScreenSheetSortingLayerAutoSync : AssetPostprocessor
    {
        private const double WatchInterval = 1.0;

        private static double _nextWatch;
        private static string _lastSignature;

        static ScreenSheetSortingLayerAutoSync()
        {
            Schedule();
            EditorApplication.update += Watch;
        }

        internal static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || EditorApplication.isCompiling || EditorApplication.isUpdating) return;

            var settings = ScreenSheetSettingsStore.GetOrCreate();
            var changes = ScreenSheetSortingLayerSync.Apply(settings);
            _lastSignature = Signature();
            if (!changes.Any) return;

            string message = "ScreenSheet の SortingLayer を設定どおりにしました。SortingLayer は Project Settings > Screen Sheet で変更してください";
            if (changes.Added.Count > 0)
            {
                message += $"\n追加 {changes.Added.Count}: {string.Join(", ", changes.Added.Take(8))}";
            }
            if (changes.Removed.Count > 0)
            {
                message += $"\n削除 {changes.Removed.Count}: {string.Join(", ", changes.Removed.Take(8))}";
            }
            if (changes.Renamed.Count > 0)
            {
                message += $"\n改名: {string.Join(", ", changes.Renamed.Take(8))}";
            }
            if (changes.Reordered)
            {
                message += "\n並びを直しました";
            }
            if (changes.Removed.Count > 0 || changes.Reordered)
            {
                Debug.LogWarning(message);
            }
            else
            {
                Debug.Log(message);
            }
        }

        /// <summary>
        /// エディタで編集したアセットの保存は再インポートを起こさないので、保存はここで拾う
        /// </summary>
        private sealed class SaveHook : AssetModificationProcessor
        {
            private static string[] OnWillSaveAssets(string[] paths)
            {
                if (paths.Any(IsSettings))
                {
                    Schedule();
                }
                return paths;
            }
        }

        private static void OnPostprocessAllAssets(
            string[] imported,
            string[] deleted,
            string[] moved,
            string[] movedFrom)
        {
            if (imported.Any(IsSettings))
            {
                Schedule();
            }
        }

        private static bool IsSettings(string path) => AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(ScreenSheetSettings);

        private static void Watch()
        {
            if (EditorApplication.timeSinceStartup < _nextWatch) return;
            _nextWatch = EditorApplication.timeSinceStartup + WatchInterval;

            string signature = Signature();
            if (_lastSignature != null && signature != _lastSignature)
            {
                Schedule();
            }
            _lastSignature = signature;
        }

        private static string Signature() => string.Join("|", SortingLayer.layers.Select(l => l.id + ":" + l.name));

        // 読み込みの途中では AssetDatabase を触れないので、終わってから
        private static void Schedule()
        {
            EditorApplication.delayCall -= Run;
            EditorApplication.delayCall += Run;
        }
    }
}
