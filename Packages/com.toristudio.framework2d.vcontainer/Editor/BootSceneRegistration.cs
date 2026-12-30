using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace ToriStudio.Framework2D.VContainer.Editor
{
    /// <summary>
    /// パッケージの起動のシーンを Build Settings の先頭に保つ（外したり並べ替えたりしても戻す）。アプリは起動のシーンを作らず、並びも気にしなくてよい。
    /// 出すプレハブが決まらないままのビルドは、起動できない物ができるだけなので止める。
    /// </summary>
    internal sealed class BootSceneRegistration : IPreprocessBuildWithReport
    {
        internal const string ScenePath = "Packages/com.toristudio.framework2d.vcontainer/Runtime/Assets/Scenes/BootScene.unity";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            var settings = BootSettingsStore.GetOrCreate();
            BootSettingsStore.FillRootScope(settings);
            if (settings.RootScope == null)
            {
                throw new BuildFailedException($"{AssetDatabase.GetAssetPath(settings)} の Root Scope に、RootLifetimeScope を継いだスコープを根に付けたプレハブを設定してください");
            }
        }

        internal static void KeepFirst()
        {
            var scenes = EditorBuildSettings.scenes;
            if (scenes.Length > 0 && scenes[0].enabled && scenes[0].path == ScenePath) return;

            EditorBuildSettings.scenes = scenes
                .Where(scene => scene.path != ScenePath)
                .Prepend(new EditorBuildSettingsScene(ScenePath, true))
                .ToArray();
            // エディタの中だけの変更で終わると、ファイルに載らず、ほかの環境へ渡らない
            AssetDatabase.SaveAssets();
        }
    }
}
