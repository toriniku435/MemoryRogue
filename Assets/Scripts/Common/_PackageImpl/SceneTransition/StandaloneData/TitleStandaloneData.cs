using UnityEngine;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// タイトルへ最初に入るときのデータ。リリースでも起動の後に入る最初の画面なので、本番で使う。
    /// </summary>
    [CreateAssetMenu(menuName = "Standalone Scene Data/Title", fileName = "TitleStandaloneData")]
    public sealed class TitleStandaloneData : StandaloneSceneDataBase<TitleSceneTransitionData>
    {
        public override string SceneName => SceneTransition.SceneName.Title;
        public override bool UsedInRelease => true;

        protected override TitleSceneTransitionData CreateData() => new TitleSceneTransitionData();
    }
}
