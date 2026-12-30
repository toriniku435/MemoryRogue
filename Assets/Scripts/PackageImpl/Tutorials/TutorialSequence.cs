using System.Collections.Generic;
using UnityEngine;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Foundation.GameData;
using ToriStudio.MemoryRogue.Foundation.MasterData;

namespace ToriStudio.MemoryRogue.PackageImpl.Tutorials
{
    /// <summary>
    /// チュートリアルの手順（1つの画面ぶん）。手を差し込む・並べ替える・消すのは、このアセットの編集だけで済む。
    /// 文言は TutorialText テーブル、強調する場所はシーンの TutorialAnchor が持つ。
    /// シーンをまたぐときは ID（アセットの名前）で渡し、TutorialCatalog から引き直す
    /// </summary>
    [CreateAssetMenu(fileName = "NewTutorialSequence", menuName = "Tutorial/TutorialSequence")]
    [DataCategory("チュートリアル", 70)]
    public sealed class TutorialSequence : GameDataAsset, IMasterData
    {
        // テストが目印の ID をこのシーンから探すのに使う
        [SerializeField] private string _sceneName;

        [SerializeField] private TutorialStep[] _steps = new TutorialStep[0];

        public string Id => name;
        public string SceneName => _sceneName;
        public IReadOnlyList<TutorialStep> Steps => _steps ?? new TutorialStep[0];
    }
}
