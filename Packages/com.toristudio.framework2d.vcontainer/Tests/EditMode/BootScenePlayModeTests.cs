using NUnit.Framework;
using ToriStudio.Framework2D.VContainer.Editor;

namespace ToriStudio.Framework2D.VContainer.Tests.EditMode
{
    /// <summary>
    /// 再生をどこから始め、起動の後にどのシーンへ入るかの決まり。
    /// </summary>
    public sealed class BootScenePlayModeTests
    {
        private const string Boot = "Assets/Boot.unity";
        private const string Title = "Assets/Title.unity";
        private const string Play = "Assets/Play.unity";
        private const string Outside = "Assets/Sandbox.unity";
        private const string TestScene = "Assets/InitTestScene123.unity";

        [TestCase(Play, null, Boot, Play, Description = "開いているシーンへ")]
        [TestCase(Play, "", Boot, Play, Description = "選んでいないのと同じ")]
        [TestCase(Play, Title, Boot, Title, Description = "選んだシーンへ")]
        [TestCase(Outside, Title, Boot, Title, Description = "開いているのが Build Settings に無くても、選んだシーンへ")]
        [TestCase(Boot, null, Boot, null, Description = "起動のシーンなら行き先は無い")]
        [TestCase(Outside, null, null, null, Description = "Build Settings に無いシーンは、そのまま再生する")]
        [TestCase(TestScene, Title, null, null, Description = "PlayMode テストは、選んだシーンに入らない")]
        [TestCase("", null, Boot, null, Description = "無題のシーン（初めて開いた直後）は、行き先を決めずに起動する")]
        [TestCase("", Title, Boot, Title, Description = "無題のシーンでも、選んだシーンへ")]
        public void Decide_StartsFromTheBootScene(string open, string selected, string boot, string target)
        {
            Assert.AreEqual((boot, target), BootScenePlayMode.Decide(new[] { Boot, Title, Play }, open, selected));
        }

        [Test]
        public void Decide_WithNoBuildScene_PlaysTheOpenScene()
        {
            Assert.AreEqual(((string)null, (string)null), BootScenePlayMode.Decide(new string[0], Title, null));
            Assert.AreEqual(((string)null, (string)null), BootScenePlayMode.Decide(new string[0], "", null));
        }
    }
}
