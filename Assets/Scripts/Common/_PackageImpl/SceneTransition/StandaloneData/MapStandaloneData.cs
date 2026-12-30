using UnityEngine;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// マップを単体で再生したときのデータ（戦闘から戻っていない、ふつうに開いた状態）。
    /// </summary>
    [CreateAssetMenu(menuName = "Standalone Scene Data/Map", fileName = "MapStandaloneData")]
    public sealed class MapStandaloneData : StandaloneSceneDataBase<MapSceneTransitionData>
    {
        public override string SceneName => SceneTransition.SceneName.Map;

        protected override MapSceneTransitionData CreateData() => new MapSceneTransitionData();
    }
}
