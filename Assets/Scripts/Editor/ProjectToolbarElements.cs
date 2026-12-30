using System.Reflection;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEditor.Toolbars;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Editor
{
    /// <summary>
    /// このプロジェクトのツールバー要素（起動シーンのプルダウン、Game Data ボタン）を、Editor を開くたび（スクリプトの再読み込みのたび）に表示へ戻す。
    /// ツールバーの要素は各自の右クリックで隠れてしまい、それはマシンごとに保存されるので、ここで全員そろえる。
    /// Unity 6.3 は表示を切り替える公開 API を持たないため、内部の MainToolbar.TryGetOverlay をリフレクションで呼ぶ。見つからなければ警告だけ出して何もしない。
    /// </summary>
    [InitializeOnLoad]
    public static class ProjectToolbarElements
    {
        // 起動直後はツールバーがまだ無いので、出てくるまで少し待つ
        private const double GiveUpSeconds = 10;

        private static readonly string[] Paths =
        {
            "MemoryRogue/Play Start Scene",
            "MemoryRogue/Game Data",
        };

        private static double _startTime;

        static ProjectToolbarElements()
        {
            _startTime = EditorApplication.timeSinceStartup;
            EditorApplication.update += TryShow;
        }

        private static void TryShow()
        {
            var tryGetOverlay = typeof(MainToolbar).GetMethod(
                "TryGetOverlay",
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
            if (tryGetOverlay == null)
            {
                EditorApplication.update -= TryShow;
                Debug.LogWarning("[ProjectToolbarElements] MainToolbar.TryGetOverlay が見つかりません。ツールバーの要素は右クリックから表示してください。");
                return;
            }

            if (!TryShowAll(tryGetOverlay) && EditorApplication.timeSinceStartup - _startTime < GiveUpSeconds) return;

            EditorApplication.update -= TryShow;
        }

        private static bool TryShowAll(MethodInfo tryGetOverlay)
        {
            foreach (var path in Paths)
            {
                var args = new object[] { path, null };
                if (!(bool)tryGetOverlay.Invoke(null, args)) return false;
                if (args[1] is Overlay overlay && !overlay.displayed)
                {
                    overlay.displayed = true;
                }
            }
            return true;
        }
    }
}
