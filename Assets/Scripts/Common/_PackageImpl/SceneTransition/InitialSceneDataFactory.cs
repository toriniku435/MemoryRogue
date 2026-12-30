using System.Collections.Generic;
using UnityEngine;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.Logging;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// 起動の後、最初の画面へ持って入るデータを、シーンごとのアセット（StandaloneSceneDataBase）から作る。
    /// 仮データのアセットはエディタと開発ビルドでだけ使い、リリースでは UsedInRelease のもの（タイトル）だけを使う。アセットの無いシーンはエラー。
    /// </summary>
    public sealed class InitialSceneDataFactory
    {
        private readonly Dictionary<string, StandaloneSceneDataBase> _sources = new Dictionary<string, StandaloneSceneDataBase>();

        public IReadOnlyDictionary<string, StandaloneSceneDataBase> Sources => _sources;

        public InitialSceneDataFactory(IEnumerable<StandaloneSceneDataBase> sources)
        {
            foreach (var source in sources)
            {
                if (source == null) continue;
#if !(UNITY_EDITOR || DEVELOPMENT_BUILD)
                if (!source.UsedInRelease) continue;
#endif
                if (_sources.ContainsKey(source.SceneName))
                {
                    Debug.LogError(
                        $"{source.SceneName} のデータが2つあります（{_sources[source.SceneName].name} と {source.name}）。先のものを使います",
                        source);
                    continue;
                }
                _sources[source.SceneName] = source;
            }
        }

        public bool TryCreate(string sceneName, out SceneTransitionData data)
        {
            data = null;
            if (!_sources.TryGetValue(sceneName, out var source))
            {
                Debug.LogError($"{sceneName} へ最初に入るときのデータがありません（StandaloneSceneDataBase のアセットを作り、GameBoot に並べてください）");
                return false;
            }
            data = source.Create();
            GameLog.Info($"--- 起動が済んだので、{source.name} のデータを持って {sceneName} に入ります ---");
            return true;
        }
    }
}
