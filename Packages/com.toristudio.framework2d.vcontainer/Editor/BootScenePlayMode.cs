using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ToriStudio.Framework2D.VContainer.Editor
{
    /// <summary>
    /// どのシーンを開いていても、再生を起動のシーンから始める。根のスコープはそこにしか無く、ほかのシーンから始めると組み上がらないため。
    /// 起動のシーンはパッケージが持ち、Build Settings の先頭にある（BootSceneRegistration）。起動の後にどこへ入るかはアプリが決め、ここは候補を伝えるだけ。
    /// </summary>
    [InitializeOnLoad]
    public static class BootScenePlayMode
    {
        // Test Framework が PlayMode テストのたびに作って開くシーン
        private const string TestScenePrefix = "Assets/InitTestScene";

        // 起動の後に入れたいシーンのパス。設定しないか空を返せば、開いているシーン
        public static Func<string> TargetSceneSelector { get; set; }

        // 起動の後に入るシーンのパス。起動から始めないときと、行き先が無いとき（起動のシーン自身、無題のシーン）は null
        public static event Action<string> OnTargetDecided;

        static BootScenePlayMode()
        {
            // ほかの InitializeOnLoad が TargetSceneSelector を設定し終えてから決める
            EditorApplication.delayCall += Prepare;
            EditorSceneManager.activeSceneChangedInEditMode += (_, _) => Refresh();
            EditorSceneManager.sceneOpened += (_, _) => Refresh();
            EditorSceneManager.sceneSaved += _ => Refresh();
            EditorBuildSettings.sceneListChanged += Prepare;
            EditorApplication.playModeStateChanged += state =>
            {
                if (state != PlayModeStateChange.ExitingEditMode) return;
                Prepare();
                BootSettingsStore.FillRootScope(BootSettingsStore.GetOrCreate());
            };
        }

        private static void Prepare()
        {
            BootSettingsStore.GetOrCreate();
            BootSceneRegistration.KeepFirst();
            Refresh();
        }

        // TargetSceneSelector の答えが変わったら呼ぶ
        public static void Refresh()
        {
            var buildScenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToList();
            var (bootPath, targetPath) = Decide(
                buildScenes,
                EditorSceneManager.GetActiveScene().path,
                TargetSceneSelector?.Invoke());
            EditorSceneManager.playModeStartScene = bootPath == null ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(bootPath);
            OnTargetDecided?.Invoke(targetPath);
        }

        // Build Settings に無いシーンは遷移で入れないので、起動せずそのまま再生する（Boot が null）。
        // 保存していない無題のシーンは別で、行き先を決めずに起動する: プロジェクトを初めて開いた直後はこれで、そのまま再生すると空の画面になる。
        // PlayMode テスト中は選んだシーンに入らない（テストの進行役がいるシーンを離れると、テストが終わらない）
        internal static (string Boot, string Target) Decide(IReadOnlyList<string> buildScenes, string openPath, string selectedPath)
        {
            bool usesOpenScene = string.IsNullOrEmpty(selectedPath) || openPath.StartsWith(TestScenePrefix, StringComparison.Ordinal);
            string target = usesOpenScene ? openPath : selectedPath;
            bool isUntitled = string.IsNullOrEmpty(target);
            if (buildScenes.Count == 0 || (!isUntitled && !buildScenes.Contains(target))) return (null, null);

            string boot = buildScenes[0];
            if (isUntitled) return (boot, null);
            return (boot, target == boot ? null : target);
        }
    }
}
