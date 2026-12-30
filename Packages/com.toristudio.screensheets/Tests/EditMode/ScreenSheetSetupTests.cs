using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace ToriStudio.ScreenSheets.Tests
{
    /// <summary>
    /// シート（ScreenSheet）ごとの描画は、アセットの設定の組み合わせで成り立っている。
    /// どれも崩れてもエラーにならず、何かが描かれなくなるだけなので、ここで縛る。
    /// 調べるのはビルドに入るもの（Build Settings のシーン、Resources、Preloaded Assets とその依存先）。
    /// フォルダ名に頼らないのでどのプロジェクトでも使え、使っていない素材を巻き込まない。
    /// シーンは EditMode で開くと作業中のシーンを巻き込むので、YAML のテキストで見る
    /// </summary>
    public sealed class ScreenSheetSetupTests
    {
        // パスではなく GUID で持つ（パッケージに移ってもそのまま見つかる）
        private const string RendererGuid = "4ea2675417257a048985ce142a71e5f9";
        private const string CameraPrefabGuid = "6f14bfee9b8fe754485ac641209ce43f";

        private static IEnumerable<(string path, GameObject root)> BuildPrefabs()
        {
            foreach (var path in BuildAssets().Where(p => p.EndsWith(".prefab")))
            {
                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root != null)
                {
                    yield return (path, root);
                }
            }
        }

        [Test]
        public void Settings_ListExistingDistinctLayers()
        {
            var settings = Settings();
            Assert.IsNotEmpty(settings.SheetLayers, "ScreenSheetSettings の層が空です");
            foreach (int id in settings.SheetLayers)
            {
                Assert.IsTrue(SortingLayer.IsValid(id), $"ScreenSheetSettings の層に存在しない SortingLayer（{id}）があります");
            }
            Assert.AreEqual(
                settings.SheetLayers.Length,
                settings.SheetLayers.Distinct().Count(),
                "ScreenSheetSettings の層が重複しています");
            Assert.IsFalse(
                settings.SheetLayers.Any(id => SortingLayerNameHelper.IsRuntimeName(SortingLayer.IDToName(id))),
                "ランタイムレイヤーを層にはできません");
        }

        // 描く順は Tags and Layers の定義順そのもの。決まりとして守るのは、描画が前提にしている向きだけ:
        // テンプレートは最初のランタイムレイヤーより下（描かれない）、ランタイムは番号順・層の順
        [Test]
        public void SortingLayers_KeepTheOrderTheDrawingNeeds()
        {
            var settings = Settings();
            var names = settings.SheetLayers.Select(SortingLayer.IDToName).ToArray();
            int firstRuntime = LayerValue(SortingLayerNameHelper.RuntimeName(names[0], 0));
            foreach (var template in names)
            {
                Assert.Less(LayerValue(template), firstRuntime, $"層の {template} は最初のランタイムレイヤーより下に置く（描かれない位置）");
            }

            int previous = int.MinValue;
            for (int i = 0; i < settings.Layout.MaxSheetCount; i++)
            {
                foreach (var template in names)
                {
                    string name = SortingLayerNameHelper.RuntimeName(template, i);
                    int value = LayerValue(name);
                    Assert.Greater(value, previous, $"{name} がひとつ前のランタイムレイヤーより下にあります（番号順・層の順に並べる）");
                    previous = value;
                }
            }
        }

        // ポストプロセスの区切りは、そのシートの層から選ぶ（それ以外は「最後の層まで」として扱われ、気づけない）
        [Test]
        public void EveryPostProcessUntil_IsASheetLayer()
        {
            var allowed = new HashSet<int>(Settings().SheetLayers) { 0 };
            foreach (var path in BuildPrefabsAndScenes())
            {
                foreach (Match match in Regex.Matches(
                    System.IO.File.ReadAllText(path),
                    @"_postProcessUntilLayer: (-?\d+)"))
                {
                    int id = int.Parse(match.Groups[1].Value);
                    Assert.IsTrue(
                        allowed.Contains(id),
                        $"{path}: Post Process Until が層ではありません（{SortingLayer.IDToName(id)}）");
                }
            }
        }

        [Test]
        public void Renderer_DrawsNothingByDefault_AndHasTheScreenSheetFeature()
        {
            var data = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(AssetDatabase.GUIDToAssetPath(RendererGuid));
            Assert.IsNotNull(data, "ScreenSheet の UniversalRenderer が見つかりません");
            Assert.AreEqual(
                0,
                data.opaqueLayerMask.value,
                "Opaque Layer Mask は Nothing にする（描くのは ScreenSheetRendererFeature だけ）");
            Assert.AreEqual(0, data.transparentLayerMask.value, "Transparent Layer Mask は Nothing にする");

            var feature = data.rendererFeatures.OfType<ScreenSheetRendererFeature>().SingleOrDefault();
            Assert.IsNotNull(feature, "ScreenSheetRendererFeature がありません");
            Assert.IsTrue(feature.isActive, "ScreenSheetRendererFeature が無効です");
            Assert.IsNotNull(
                new SerializedObject(feature).FindProperty("_blurShader").objectReferenceValue,
                "ぼかしのシェーダーが未設定です");
        }

        [Test]
        public void CameraPrefab_IsComplete()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(CameraPrefabGuid));
            Assert.IsNotNull(prefab, "ScreenSheetCamera のプレハブが見つかりません");
            Assert.IsNotNull(prefab.GetComponent<Camera>());
            Assert.IsNotNull(prefab.GetComponent<AudioListener>(), "シーンにカメラを置かないので、AudioListener はこのカメラが持つ");
            Assert.IsNotNull(
                prefab.GetComponent<ScreenSheetInputBlocker>(),
                "背面のシートの入力を止める ScreenSheetInputBlocker は、カメラと一緒に常駐させる（EventSystem に Raycaster として登録される）");
            var cameraData = prefab.GetComponent<UniversalAdditionalCameraData>();
            Assert.IsNotNull(cameraData);
            Assert.IsTrue(cameraData.renderPostProcessing, "ポストプロセスは常に ON（切り替えると見た目が揺れる）");

            var so = new SerializedObject(prefab.GetComponent<ScreenSheetFacade>());
            Assert.IsNotNull(so.FindProperty("_volume").objectReferenceValue, "Volume が未設定です");
        }

        [Test]
        public void Settings_AreReadInBuilds_AndComplete()
        {
            var settings = Settings();
            CollectionAssert.Contains(
                PlayerSettings.GetPreloadedAssets(),
                settings,
                "ScreenSheetSettings が Preloaded Assets にありません（ビルドで読まれない）");
            Assert.IsNotNull(settings.WarmupProfile, "ウォームアップ用のプロファイルが未設定です");
            Assert.IsNotNull(settings.DefaultVolumeProfile, "ポストプロセスの既定のプロファイルが未設定です");
            Assert.IsTrue(
                settings.SheetLayers.Contains(settings.DefaultPostProcessUntilLayer),
                "ポストプロセスの既定の層が、ScreenSheetSettings の層ではありません");
        }

        // ウォームアップに無いエフェクトをシートが使うと、初めて使ったときにシェーダーの読み込みで止まる
        [Test]
        public void WarmupProfile_CoversEverySheetsProfile()
        {
            var warmup = Settings().WarmupProfile;
            var warmupTypes = new HashSet<System.Type>(warmup.components.Where(c => c.active).Select(c => c.GetType()));

            foreach (var profile in SheetProfiles())
            {
                foreach (var component in profile.components.Where(c => c.active))
                {
                    Assert.IsTrue(
                        warmupTypes.Contains(component.GetType()),
                        $"{profile.name} の {component.GetType().Name} がウォームアップ用のプロファイル（{warmup.name}）にありません");
                }
            }
        }

        // あとから生成されるプレハブは、生成先のシートの番号へ自分で置き換える（ScreenSheetBinder）
        [Test]
        public void EveryPrefabWithCanvasOrRenderer_IsUnderASheetOrBinder()
        {
            foreach (var (path, root) in BuildPrefabs())
            {
                var drawn = root.GetComponentsInChildren<Canvas>(true).Cast<Component>().Concat(root.GetComponentsInChildren<Renderer>(true));
                foreach (var component in drawn)
                {
                    bool covered = component.GetComponentInParent<ScreenSheet>(true) != null || component.GetComponentInParent<ScreenSheetBinder>(true) != null;
                    Assert.IsTrue(
                        covered,
                        $"{path} の {component.name}（{component.GetType().Name}）: 親に ScreenSheet も ScreenSheetBinder もありません");
                }
            }
        }

        [Test]
        public void NoAsset_UsesRuntimeOrUnknownSortingLayers()
        {
            var allowed = new HashSet<int>(SortingLayer.layers.Where(layer => !SortingLayerNameHelper.IsRuntimeName(layer.name)).Select(layer => layer.id));

            foreach (var path in BuildPrefabsAndScenes())
            {
                foreach (Match match in Regex.Matches(System.IO.File.ReadAllText(path), @"m_SortingLayerID: (-?\d+)"))
                {
                    int id = int.Parse(match.Groups[1].Value);
                    Assert.IsTrue(
                        allowed.Contains(id),
                        $"{path}: SortingLayer {SortingLayer.IDToName(id)}（{id}）は使えません。テンプレートのレイヤーにしてください");
                }
            }
        }

        // Overlay はカメラの描画を通らないので、SortingLayer も RendererFeature も効かない
        [Test]
        public void NoCanvas_IsScreenSpaceOverlay()
        {
            foreach (var path in BuildPrefabsAndScenes())
            {
                foreach (var block in Regex.Split(
                    System.IO.File.ReadAllText(path),
                    @"^--- ",
                    RegexOptions.Multiline).Where(b => Regex.IsMatch(b, @"^!u!223 ")))
                {
                    Assert.IsFalse(
                        Regex.IsMatch(block, @"^\s*m_RenderMode: 0\s*$", RegexOptions.Multiline),
                        $"{path}: Screen Space - Overlay の Canvas があります");
                }
            }
        }

        private int LayerValue(string name)
        {
            int id = SortingLayer.NameToID(name);
            Assert.IsTrue(
                SortingLayer.IsValid(id),
                $"SortingLayer {name} がありません。Project Settings > Screen Sheet で作ってください");
            return SortingLayer.GetLayerValueFromID(id);
        }

        private ScreenSheetSettings Settings()
        {
            var settings = ScreenSheetSettings.Current;
            Assert.IsNotNull(settings, "ScreenSheetSettings が登録されていません（Project Settings > Screen Sheet）");
            return settings;
        }

        private IEnumerable<VolumeProfile> SheetProfiles()
        {
            var defaultProfile = Settings().DefaultVolumeProfile;
            var profiles = new HashSet<VolumeProfile>();
            if (defaultProfile != null)
            {
                profiles.Add(defaultProfile);
            }
            foreach (var (_, root) in BuildPrefabs())
            {
                foreach (var sheet in root.GetComponentsInChildren<ScreenSheet>(true))
                {
                    var profile = sheet.Options.VolumeProfileOr(null);
                    if (sheet.Options.PostProcess && profile != null)
                    {
                        profiles.Add(profile);
                    }
                }
            }
            // シーンの ScreenSheet は YAML から、上書きする Volume Profile の GUID を拾う（上書きしないシーンは空にしてある）
            foreach (var scene in BuildScenes())
            {
                foreach (Match match in Regex.Matches(
                    System.IO.File.ReadAllText(scene),
                    @"_volumeProfile: {fileID: \d+, guid: (\w+)"))
                {
                    var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(AssetDatabase.GUIDToAssetPath(match.Groups[1].Value));
                    if (profile != null)
                    {
                        profiles.Add(profile);
                    }
                }
            }
            return profiles;
        }

        private static IEnumerable<string> BuildScenes() => EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path);

        // ビルドに入るもの: 有効なシーン、Resources 配下、Preloaded Assets と、そのすべての依存先
        private static string[] BuildAssets()
        {
            var roots = BuildScenes()
                .Concat(AssetDatabase.GetAllAssetPaths().Where(p => p.StartsWith("Assets/") && p.Contains("/Resources/")))
                .Concat(PlayerSettings.GetPreloadedAssets().Where(o => o != null).Select(AssetDatabase.GetAssetPath))
                .Where(p => !string.IsNullOrEmpty(p))
                .Distinct()
                .ToArray();
            return AssetDatabase.GetDependencies(roots, true);
        }

        private IEnumerable<string> BuildPrefabsAndScenes() => BuildAssets().Where(p => p.EndsWith(".prefab") || p.EndsWith(".unity"));
    }
}
