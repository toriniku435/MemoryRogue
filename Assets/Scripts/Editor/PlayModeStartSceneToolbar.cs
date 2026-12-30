using System.IO;
using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;
using ToriStudio.Framework2D.VContainer.Editor;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.Editor
{
    /// <summary>
    /// 再生ボタンの隣に置く「起動の後にどのシーンに入るか」のプルダウン。再生はいつも BootScene から始まり（フレームワークの BootScenePlayMode）、
    /// 起動が済むと選んだシーンへ遷移する。編集中のシーンは開いたままで、止めれば編集中のシーンに戻る。
    /// 「開いているシーン」を選べば、開いているシーンに入る。
    /// 候補は Build Settings に入っている（有効な）シーン。選んだものはプロジェクトごとに覚えておき、Editor を開き直しても保つ
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeStartSceneToolbar
    {
        private const string ElementPath = "MemoryRogue/Play Start Scene";

        // EditorPrefs はマシン全体で共有なので、プロジェクトの場所を混ぜてプロジェクトごとに分ける
        private static string PrefsKey => "ToriStudio.MemoryRogue.PlayModeStartScene." + Application.dataPath;

        static PlayModeStartSceneToolbar()
        {
            // 覚えていたシーンが消えていたら、開いているシーンに戻す
            EditorApplication.delayCall += ForgetMissingScene;
        }

        public static string SelectedScenePath()
        {
            return EditorPrefs.GetString(PrefsKey, string.Empty);
        }

        [MainToolbarElement(ElementPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        public static MainToolbarElement CreateElement()
        {
            var icon = EditorGUIUtility.IconContent("SceneAsset Icon").image as Texture2D;
            var content = new MainToolbarContent(CurrentLabel(), icon, "再生したとき、起動の後に入るシーン");
            return new MainToolbarDropdown(content, ShowMenu);
        }

        private static void ShowMenu(Rect rect)
        {
            string current = SelectedScenePath();
            var menu = new GenericMenu();
            menu.AddItem(new GUIContent("開いているシーン"), string.IsNullOrEmpty(current), () => Select(null));
            menu.AddSeparator("");

            foreach (var scene in EditorBuildSettings.scenes)
            {
                if (!scene.enabled || string.IsNullOrEmpty(scene.path)) continue;
                string path = scene.path;
                if (Path.GetFileNameWithoutExtension(path) == SceneName.Boot) continue;
                menu.AddItem(
                    new GUIContent(Path.GetFileNameWithoutExtension(path)),
                    path == current,
                    () => Select(path));
            }

            menu.DropDown(rect);
        }

        private static void Select(string scenePath)
        {
            EditorPrefs.SetString(PrefsKey, scenePath ?? string.Empty);
            BootScenePlayMode.Refresh();
            MainToolbar.Refresh(ElementPath);
        }

        private static void ForgetMissingScene()
        {
            string path = SelectedScenePath();
            if (!string.IsNullOrEmpty(path) && AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                Select(null);
            }
        }

        private static string CurrentLabel()
        {
            string path = SelectedScenePath();
            return string.IsNullOrEmpty(path) ? "開いているシーン" : Path.GetFileNameWithoutExtension(path);
        }
    }
}
