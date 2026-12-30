using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using ToriStudio.ScreenSheets.Editor;
using Layer = ToriStudio.ScreenSheets.Editor.ScreenSheetSortingLayerPlanner.Layer;

namespace ToriStudio.ScreenSheets.Tests.EditMode
{
    /// <summary>
    /// ScreenSheetSortingLayerPlanner のテスト。
    /// </summary>
    public sealed class ScreenSheetSortingLayerPlannerTests
    {
        private static readonly Layer[] Templates = { new Layer("Back", 10), new Layer("Front", 20) };

        [Test]
        public void Plan_IsDefault_Templates_ThenRuntimeInSheetAndLayerOrder()
        {
            var existing = new List<Layer> { new Layer("Default", 0), new Layer("Back", 10), new Layer("Front", 20) };

            var plan = ScreenSheetSortingLayerPlanner.Plan(existing, Templates, 2);

            Assert.AreEqual(
                "Default,Back,Front,Runtime_Back_0,Runtime_Front_0,Runtime_Back_1,Runtime_Front_1",
                Names(plan));
            Assert.AreEqual("0,10,20,0,0,0,0", Ids(plan), "ランタイムレイヤーは新しく作る（0）");
        }

        [Test]
        public void Plan_DropsEveryLayerTheSettingsDoNotOwn()
        {
            var existing = new List<Layer>
            {
                new Layer("Default", 0), new Layer("Mine", 5), new Layer("Back", 10), new Layer("Front", 20),
                new Layer("Runtime_Back_0", 30), new Layer("Runtime_Front_0", 31), new Layer("Runtime_Back_1", 32),
            };

            var plan = ScreenSheetSortingLayerPlanner.Plan(existing, Templates, 1);

            Assert.AreEqual("Default,Back,Front,Runtime_Back_0,Runtime_Front_0", Names(plan));
            Assert.AreEqual("0,10,20,30,31", Ids(plan), "残るものは ID を引き継ぐ");
        }

        [Test]
        public void Plan_KeepsIds_WhenATemplateIsRenamed()
        {
            var existing = new List<Layer>
            {
                new Layer("Default", 0), new Layer("Back", 10), new Layer("Front", 20),
                new Layer("Runtime_Back_0", 30), new Layer("Runtime_Front_0", 31),
            };
            var renamed = new[] { new Layer("World", 10), new Layer("Front", 20) };

            var plan = ScreenSheetSortingLayerPlanner.Plan(existing, renamed, 1);

            Assert.AreEqual("Default,World,Front,Runtime_World_0,Runtime_Front_0", Names(plan));
            Assert.AreEqual("0,10,20,30,31", Ids(plan));
        }

        [Test]
        public void Plan_RecreatesADeletedTemplate_WithItsId()
        {
            var existing = new List<Layer> { new Layer("Default", 0), new Layer("Front", 20) };

            var plan = ScreenSheetSortingLayerPlanner.Plan(existing, Templates, 0);

            Assert.AreEqual("Default,Back,Front", Names(plan));
            Assert.AreEqual("0,10,20", Ids(plan));
        }

        [Test]
        public void Diff_ReportsAddedRemovedRenamedAndReordered()
        {
            var existing = new List<Layer>
            {
                new Layer("Default", 0), new Layer("Front", 20), new Layer("Back", 10), new Layer("Mine", 5),
            };
            var plan = ScreenSheetSortingLayerPlanner.Plan(existing, new[] { new Layer(
                "World",
                10), new Layer("Front", 20) }, 1);

            var changes = ScreenSheetSortingLayerPlanner.Diff(existing, plan);

            CollectionAssert.AreEqual(new[] { "Runtime_World_0", "Runtime_Front_0" }, changes.Added);
            CollectionAssert.AreEqual(new[] { "Mine" }, changes.Removed);
            CollectionAssert.AreEqual(new[] { "Back → World" }, changes.Renamed);
            Assert.IsTrue(changes.Reordered);
        }

        [Test]
        public void Diff_IsEmpty_WhenAlreadyAsPlanned()
        {
            var existing = new List<Layer>
            {
                new Layer("Default", 0), new Layer("Back", 10), new Layer("Front", 20),
                new Layer("Runtime_Back_0", 30), new Layer("Runtime_Front_0", 31),
            };

            var changes = ScreenSheetSortingLayerPlanner.Diff(
                existing,
                ScreenSheetSortingLayerPlanner.Plan(existing, Templates, 1));

            Assert.IsFalse(changes.Any);
        }

        private string Names(IEnumerable<Layer> layers) => string.Join(",", layers.Select(l => l.Name));

        private string Ids(IEnumerable<Layer> layers) => string.Join(",", layers.Select(l => l.Id));
    }
}
