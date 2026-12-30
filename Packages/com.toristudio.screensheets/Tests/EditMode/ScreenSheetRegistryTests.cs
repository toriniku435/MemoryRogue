using NUnit.Framework;

namespace ToriStudio.ScreenSheets.Tests.EditMode
{
    /// <summary>
    /// 番号はレジストリの並びの位置。新しく有効になったものは一番上に積み、途中が抜けたら上が詰まる
    /// </summary>
    public sealed class ScreenSheetRegistryTests
    {
        /// <summary>
        /// 番号の変化を記録するシート（テスト用）。
        /// </summary>
        private sealed class FakeSheet : IScreenSheetEntry
        {
            public ScreenSheetOptions Options { get; } = new ScreenSheetOptions();
            public bool IsDestroyed => false;
            public int Index { get; private set; } = ScreenSheetConstant.NoIndex;
            public void OnIndexChanged(int index) => Index = index;
        }

        [Test]
        public void Register_GivesIndicesInOpenOrder()
        {
            var registry = CreateRegistry();
            var scene = new FakeSheet();
            var window = new FakeSheet();
            registry.Register(scene);
            registry.Register(window);

            Assert.AreEqual(0, scene.Index);
            Assert.AreEqual(1, window.Index);
            CollectionAssert.AreEqual(new IScreenSheetEntry[] { scene, window }, registry.GetEntries());
        }

        [Test]
        public void Unregister_ClosesTheGap()
        {
            var registry = CreateRegistry();
            var a = new FakeSheet();
            var b = new FakeSheet();
            var c = new FakeSheet();
            registry.Register(a);
            registry.Register(b);
            registry.Register(c);
            registry.Unregister(b);

            Assert.AreEqual(ScreenSheetConstant.NoIndex, b.Index);
            Assert.AreEqual(1, c.Index);
            Assert.AreEqual(1, registry.IndexOf(c));
        }

        [Test]
        public void RegisterAgain_MovesToTheTop()
        {
            var registry = CreateRegistry();
            var dialog = new FakeSheet();
            var window = new FakeSheet();
            registry.Register(dialog);
            registry.Register(window);
            registry.Register(dialog);

            Assert.AreEqual(0, window.Index);
            Assert.AreEqual(1, dialog.Index);
            CollectionAssert.AreEqual(new IScreenSheetEntry[] { window, dialog }, registry.GetEntries());
        }

        // システムのシートは登録した順に一番上に残り、ふつうのシートはその直下に積まれる（番号は共通なので、ずれる）
        [Test]
        public void SystemSheets_StayOnTop_InTheirOrder()
        {
            var registry = CreateRegistry();
            var toast = new FakeSheet();
            var transition = new FakeSheet();
            registry.RegisterSystem(toast);
            registry.RegisterSystem(transition);

            var scene = new FakeSheet();
            var window = new FakeSheet();
            registry.Register(scene);
            registry.Register(window);
            CollectionAssert.AreEqual(new IScreenSheetEntry[] { scene, window, toast, transition }, registry.GetEntries());
            Assert.AreEqual(3, transition.Index);

            registry.Unregister(window);
            Assert.AreEqual(1, toast.Index);
            Assert.AreEqual(2, transition.Index);

            // 有効にし直しても、システムのシートの上には出ない
            registry.Register(scene);
            CollectionAssert.AreEqual(new IScreenSheetEntry[] { scene, toast, transition }, registry.GetEntries());
        }

        // 実際に使う設定から作る（同時に持てるシートの数とレイヤーが要る）
        private ScreenSheetRegistry CreateRegistry()
        {
            var settings = ScreenSheetSettings.Current;
            Assert.IsNotNull(settings, "ScreenSheetSettings が登録されていません");
            return new ScreenSheetRegistry(new SortingLayerTable(settings));
        }
    }
}
