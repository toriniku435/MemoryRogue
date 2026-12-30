using System.IO;
using UnityEditor;
using ToriStudio.Framework2D.VContainer.Editor;
using ToriStudio.MemoryRogue.Common.Boot;

namespace ToriStudio.MemoryRogue.Editor
{
    /// <summary>
    /// 再生したとき、起動の後に入るシーンを BootTarget に書いておく。入るのはツールバーで選んだシーン（PlayModeStartSceneToolbar）か、無ければ開いているシーン。
    /// 再生を BootScene から始めるのはフレームワークの BootScenePlayMode で、ここは行き先をやりとりするだけ。
    /// </summary>
    [InitializeOnLoad]
    public static class BootPlayModeSetup
    {
        static BootPlayModeSetup()
        {
            BootScenePlayMode.TargetSceneSelector = PlayModeStartSceneToolbar.SelectedScenePath;
            BootScenePlayMode.OnTargetDecided += WriteTarget;
        }

        private static void WriteTarget(string scenePath)
        {
            if (scenePath == null)
            {
                SessionState.EraseString(BootTarget.EditorKey);
                return;
            }
            SessionState.SetString(BootTarget.EditorKey, Path.GetFileNameWithoutExtension(scenePath));
        }
    }
}
