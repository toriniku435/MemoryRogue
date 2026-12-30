using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Build Settings の有効なシーンのうち、遷移で入る画面（BootScene を除く）。BootScene は起動するだけで、入口も画面も持たない
    /// </summary>
    internal static class GameBuildScenes
    {
        public static IEnumerable<string> EnteredScenePaths()
        {
            return EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .Where(path => Path.GetFileNameWithoutExtension(path) != SceneName.Boot);
        }
    }
}
