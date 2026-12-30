using System;
using UnityEngine;
using ToriStudio.SceneTransitions;
using ToriStudio.ScreenSheets;
using ToriStudio.SoundPlayback;
using ToriStudio.WindowHosting;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 起動（AppBootEntryPointBase）が順に準備する、常駐の部品。Root はそれらの共通の親（根のスコープと同じ物）で、その下へ注入してから準備する。
    /// 遷移の見た目がコンポーネントなら、その下の Managed の部品も遷移に渡す前に準備する
    /// </summary>
    public sealed class AppBootParts
    {
        public GameObject Root { get; }

        public ScreenSheetFacade ScreenSheetFacade { get; }

        public ISoundBackend SoundBackend { get; }

        public ISceneTransitionHandle SceneTransitionHandle { get; }

        public IWindowPrefabLoader WindowPrefabLoader { get; }

        public AppBootParts(
            GameObject root,
            ScreenSheetFacade screenSheetFacade,
            ISoundBackend soundBackend,
            ISceneTransitionHandle sceneTransitionHandle,
            IWindowPrefabLoader windowPrefabLoader)
        {
            if (root == null) throw new ArgumentNullException(nameof(root));
            if (screenSheetFacade == null) throw new ArgumentNullException(nameof(screenSheetFacade));
            if (windowPrefabLoader == null) throw new ArgumentNullException(nameof(windowPrefabLoader));
            Root = root;
            ScreenSheetFacade = screenSheetFacade;
            SoundBackend = soundBackend;
            SceneTransitionHandle = sceneTransitionHandle;
            WindowPrefabLoader = windowPrefabLoader;
        }
    }
}
