using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using ToriStudio.ScreenSheets;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// このゲームがスクリーンシートをどう使うかの決まり。仕組みそのものの決まりは ToriStudio.ScreenSheets.Tests の ScreenSheetSetupTests にある。
    /// 仕組みの internal には触れない（シートの設定は SerializedObject で読む）
    /// </summary>
    public sealed class GameScreenSheetSetupTests
    {
        private const string BootPrefabPath = "Assets/Prefabs/Boot/GameBoot.prefab";

        // ウインドウ（WindowTransition）は、親に ScreenSheet を持ち、そこに overrideSorting の Canvas と Raycaster がある
        [Test]
        public void EveryWindow_HasAScreenSheet_WithItsOwnCanvasAndRaycaster()
        {
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) continue;
                foreach (var transition in root.GetComponentsInChildren<WindowTransition>(true))
                {
                    var sheet = transition.GetComponentInParent<ScreenSheet>(true);
                    Assert.IsNotNull(sheet, $"{path} の {transition.name}: 親に ScreenSheet がありません");
                    var canvas = sheet.GetComponent<Canvas>();
                    Assert.IsNotNull(canvas, $"{path}: ScreenSheet に Canvas がありません（親の SortingLayer を継いでしまう）");
                    Assert.IsTrue(
                        new SerializedObject(canvas).FindProperty("m_OverrideSorting").boolValue,
                        $"{path}: ScreenSheet の Canvas の Override Sorting が OFF です");
                    Assert.IsNotNull(
                        sheet.GetComponent<GraphicRaycaster>(),
                        $"{path}: ScreenSheet に GraphicRaycaster がありません（クリックが届かない）");
                }
            }
        }

        [Test]
        public void EveryBuildScene_HasExactlyOneScreenSheet()
        {
            string guid = ScriptGuid(typeof(ScreenSheet));
            foreach (var path in GameBuildScenes.EnteredScenePaths())
            {
                int count = Regex.Matches(File.ReadAllText(path), $@"m_Script: {{fileID: 11500000, guid: {guid}").Count;
                Assert.AreEqual(1, count, $"{path} の ScreenSheet の数");
            }
        }

        // シーンのシートはスコープ（SceneLifetimeScopeBase._screenSheet）が有効にする。未設定だと画面が描かれない
        [Test]
        public void EveryBuildScene_ScopeHoldsItsScreenSheet()
        {
            foreach (var path in GameBuildScenes.EnteredScenePaths())
            {
                var match = Regex.Match(File.ReadAllText(path), @"_screenSheet: {fileID: (-?\d+)");
                Assert.IsTrue(match.Success, $"{path}: スコープに Screen Sheet の欄がありません");
                Assert.AreNotEqual("0", match.Groups[1].Value, $"{path}: スコープの Screen Sheet が未設定です");
            }
        }

        // システムのシートは下から描く順に並べる: ウインドウを閉じた粒はチュートリアルの暗幕の下、
        // チュートリアルの暗幕の上でもトーストが読め、シーン遷移はすべてを覆う。
        // 設定はすべてオフ（常に一番上にあるので、オンだと下のシートすべての入力を止めたり、ぼかしたりしてしまう）
        [Test]
        public void SystemSheets_AreInDrawOrder_WithEveryOptionOff()
        {
            var manager = AssetDatabase.LoadAssetAtPath<GameObject>(BootPrefabPath).GetComponentInChildren<ScreenSheetFacade>(true);
            var property = new SerializedObject(manager).FindProperty("_systemSheets");
            var sheets = Enumerable.Range(
                0,
                property.arraySize).Select(i => (ScreenSheet)property.GetArrayElementAtIndex(i).objectReferenceValue).ToArray();
            CollectionAssert.AllItemsAreNotNull(sheets, "_systemSheets に空きがあります");
            CollectionAssert.AreEqual(
                new[] { "WindowDissolveBurst", "TutorialOverlay", "MessageToast", "SceneTransitionEffect" },
                sheets.Select(sheet => sheet.name).ToArray(),
                "システムのシートの並び（下から描く順）");

            foreach (var sheet in sheets)
            {
                var options = new SerializedObject(sheet);
                foreach (var field in new[] { "_skipBehind", "_blurBehind", "_postProcess", "_blockBehindInput" })
                {
                    Assert.IsFalse(
                        options.FindProperty("_options." + field).boolValue,
                        $"{sheet.name}: システムのシートの {field} はオフにする");
                }
            }
        }

        private string ScriptGuid(System.Type type)
        {
            var script = AssetDatabase.FindAssets($"t:MonoScript {type.Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .First(path => Path.GetFileNameWithoutExtension(path) == type.Name);
            return AssetDatabase.AssetPathToGUID(script);
        }
    }
}
