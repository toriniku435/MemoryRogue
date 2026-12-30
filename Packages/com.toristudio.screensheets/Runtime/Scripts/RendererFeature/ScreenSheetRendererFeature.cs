using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// シートごとに描く RendererFeature。Renderer の Layer Mask は Nothing なので、描くのはすべてここで、ScreenSheetFacade の計画に従う。
    /// ぼかしは Dual Kawase。この Renderer を使うのは ScreenSheetFacade のカメラだけで、シーンビューなどは既定の Renderer で描かれる。
    /// </summary>
    public sealed class ScreenSheetRendererFeature : ScriptableRendererFeature
    {
        [SerializeField] private Shader _blurShader;

        [Tooltip("縮小・拡大の往復回数。増やすほどぼけ幅が広がる")]
        [SerializeField][Range(1, 4)] private int _iterations = 2;

        [Tooltip("1回あたりのサンプル間隔。ぼけ幅の細かい調整に使う")]
        [SerializeField][Range(0.5f, 4f)] private float _offset = 1.5f;

        private Material _blurMaterial;
        private StepPass _beforePostProcess;
        private StepPass _afterPostProcess;

        protected override void Dispose(bool disposing)
        {
            CoreUtils.Destroy(_blurMaterial);
            _blurMaterial = null;
        }

        public override void Create()
        {
            CoreUtils.Destroy(_blurMaterial);
            _blurMaterial = _blurShader != null ? CoreUtils.CreateEngineMaterial(_blurShader) : null;

            _beforePostProcess = new StepPass(
                "ScreenSheet.BeforePostProcess",
                _blurMaterial,
                _iterations,
                _offset) { renderPassEvent = RenderPassEvent.BeforeRenderingPostProcessing };
            _afterPostProcess = new StepPass(
                "ScreenSheet.AfterPostProcess",
                _blurMaterial,
                _iterations,
                _offset) { renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing };
        }

        public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
        {
            var cameraData = renderingData.cameraData;
            if (cameraData.cameraType == CameraType.Preview || cameraData.cameraType == CameraType.Reflection) return;

            if (!cameraData.camera.TryGetComponent<ScreenSheetFacade>(out var facade)) return;

            var plan = facade.Plan;
            if (!plan.BeforePostProcess.IsEmpty)
            {
                _beforePostProcess.Pass = plan.BeforePostProcess;
                renderer.EnqueuePass(_beforePostProcess);
            }
            if (!plan.AfterPostProcess.IsEmpty)
            {
                _afterPostProcess.Pass = plan.AfterPostProcess;
                renderer.EnqueuePass(_afterPostProcess);
            }
        }

        /// <summary>
        /// 描画計画のうち、ポストプロセスの前か後の1回分を描くパス。
        /// </summary>
        private sealed class StepPass : ScriptableRenderPass
        {
            private const int DownPass = 0;
            private const int UpPass = 1;
            private const int UpBlendPass = 2;

            // UIのシェーダーにはLightModeが無い（SRPDefaultUnlit として扱われる）。パーティクルは UniversalForward
            private static readonly List<ShaderTagId> ShaderTags = new List<ShaderTagId>
            {
                new ShaderTagId("SRPDefaultUnlit"),
                new ShaderTagId("UniversalForward"),
                new ShaderTagId("UniversalForwardOnly"),
            };

            private static readonly int BlurOffsetId = Shader.PropertyToID("_BlurOffset");
            private static readonly int TexelSizeId = Shader.PropertyToID("_BlurTexelSize");

            // RenderGraph に渡すパスとテクスチャの名前。毎フレーム文字列をつながないよう、先に作っておく
            private readonly string _drawName;
            private readonly string _blurName;
            private readonly string _stencilName;
            private readonly string[] _downNames;
            private readonly string[] _upNames;
            private readonly Material _material;
            private readonly int _iterations;
            private readonly float _offset;
            private readonly List<Vector2Int> _sizes = new List<Vector2Int>();

            public ScreenSheetDrawPass Pass;

            public StepPass(string name, Material material, int iterations, float offset)
            {
                _drawName = name + ".Draw";
                _blurName = name + ".Blur";
                _stencilName = name + ".Stencil";
                _downNames = new string[iterations];
                _upNames = new string[iterations];
                for (int i = 0; i < iterations; i++)
                {
                    _downNames[i] = "ScreenSheetBlurDown" + i;
                    _upNames[i] = "ScreenSheetBlurUp" + i;
                }
                _material = material;
                _iterations = iterations;
                _offset = offset;
                profilingSampler = new ProfilingSampler(name);
                // ぼかしでカメラの色を読むため
                requiresIntermediateTexture = true;
            }

            public override void RecordRenderGraph(RenderGraph renderGraph, ContextContainer frameData)
            {
                var resourceData = frameData.Get<UniversalResourceData>();
                var color = resourceData.activeColorTexture;
                if (!color.IsValid() || Pass == null) return;

                var stencil = CreateStencil(renderGraph, color);
                var ranges = Pass.Ranges;
                for (int i = 0; i < ranges.Count; i++)
                {
                    if (i == Pass.BlurInsertRangeIndex)
                    {
                        TryAddBlur(renderGraph, color);
                    }
                    AddDraw(renderGraph, frameData, color, stencil, ranges[i].Lower, ranges[i].Upper);
                }
            }

            private void TryAddBlur(RenderGraph renderGraph, TextureHandle color)
            {
                if (_material != null)
                {
                    AddBlur(renderGraph, color);
                }
            }

            private void AddDraw(
                RenderGraph renderGraph,
                ContextContainer frameData,
                TextureHandle color,
                TextureHandle stencil,
                short lowerLayerValue,
                short upperLayerValue)
            {
                var renderingData = frameData.Get<UniversalRenderingData>();
                var cameraData = frameData.Get<UniversalCameraData>();
                var lightData = frameData.Get<UniversalLightData>();

                var drawing = RenderingUtils.CreateDrawingSettings(
                    ShaderTags,
                    renderingData,
                    cameraData,
                    lightData,
                    SortingCriteria.CommonTransparent);
                var filtering = new FilteringSettings(RenderQueueRange.all) { sortingLayerRange = new SortingLayerRange(
                    lowerLayerValue,
                    upperLayerValue) };
                var listParams = new RendererListParams(renderingData.cullResults, drawing, filtering);

                using var builder = renderGraph.AddRasterRenderPass<DrawPassData>(_drawName, out var passData);
                passData.RendererList = renderGraph.CreateRendererList(listParams);
                builder.UseRendererList(passData.RendererList);
                builder.SetRenderAttachment(color, 0);
                // uGUI の Mask はステンシルで切り抜くので、深度・ステンシルが無いと黙って効かなくなる
                builder.SetRenderAttachmentDepth(stencil, AccessFlags.ReadWrite);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc((DrawPassData data, RasterGraphContext context) => context.cmd.DrawRendererList(data.RendererList));
            }

            private void AddBlur(RenderGraph renderGraph, TextureHandle source)
            {
                var sourceDescriptor = renderGraph.GetTextureDesc(source);
                _sizes.Clear();

                var current = source;
                int width = sourceDescriptor.width;
                int height = sourceDescriptor.height;
                for (int i = 0; i < _iterations; i++)
                {
                    _sizes.Add(new Vector2Int(width, height));
                    width = Mathf.Max(1, width >> 1);
                    height = Mathf.Max(1, height >> 1);

                    var target = CreateTexture(renderGraph, sourceDescriptor, width, height, _downNames[i]);
                    AddBlurBlit(renderGraph, current, target, DownPass, _sizes[i]);
                    current = target;
                }

                for (int i = _iterations - 1; i >= 0; i--)
                {
                    var size = _sizes[i];
                    var sourceSize = new Vector2Int(Mathf.Max(1, size.x >> 1), Mathf.Max(1, size.y >> 1));
                    var target = i == 0 ? source : CreateTexture(
                        renderGraph,
                        sourceDescriptor,
                        size.x,
                        size.y,
                        _upNames[i]);
                    AddBlurBlit(renderGraph, current, target, i == 0 ? UpBlendPass : UpPass, sourceSize);
                    current = target;
                }
            }

            // カメラの深度は使わない（ポストプロセスの後は大きさが色と合わないことがある）。色と同じ大きさで毎フレーム消して作る
            private TextureHandle CreateStencil(RenderGraph renderGraph, TextureHandle color)
            {
                var descriptor = renderGraph.GetTextureDesc(color);
                descriptor.name = _stencilName;
                descriptor.format = GraphicsFormatUtility.GetDepthStencilFormat(24, 8);
                descriptor.clearBuffer = true;
                descriptor.bindTextureMS = false;
                return renderGraph.CreateTexture(descriptor);
            }

            private TextureHandle CreateTexture(
                RenderGraph renderGraph,
                TextureDesc source,
                int width,
                int height,
                string name)
            {
                var descriptor = source;
                descriptor.name = name;
                descriptor.width = width;
                descriptor.height = height;
                descriptor.clearBuffer = false;
                descriptor.depthBufferBits = 0;
                descriptor.msaaSamples = MSAASamples.None;
                return renderGraph.CreateTexture(descriptor);
            }

            // RenderGraphUtils.AddBlitPassではなく自前のRasterPassにしているのは、
            // カリングを明示的に切るため（カメラのカラーターゲットへの書き込みが
            // 「誰も読まない」と判断されて丸ごと消えることがある）。
            // サンプル元の解像度はパスごとに変わるので、描く直前にマテリアルへ渡す
            private void AddBlurBlit(
                RenderGraph renderGraph,
                TextureHandle source,
                TextureHandle destination,
                int shaderPass,
                Vector2Int sourceSize)
            {
                using var builder = renderGraph.AddRasterRenderPass<BlurPassData>(_blurName, out var passData);

                passData.Source = source;
                passData.Material = _material;
                passData.ShaderPass = shaderPass;
                passData.Offset = _offset;
                passData.TexelSize = new Vector4(1f / sourceSize.x, 1f / sourceSize.y, sourceSize.x, sourceSize.y);

                builder.UseTexture(source);
                builder.SetRenderAttachment(destination, 0);
                builder.AllowPassCulling(false);
                builder.SetRenderFunc((BlurPassData data, RasterGraphContext context) =>
                {
                    data.Material.SetFloat(BlurOffsetId, data.Offset);
                    data.Material.SetVector(TexelSizeId, data.TexelSize);
                    Blitter.BlitTexture(
                        context.cmd,
                        data.Source,
                        new Vector4(1f, 1f, 0f, 0f),
                        data.Material,
                        data.ShaderPass);
                });
            }

            /// <summary>
            /// レイヤーの範囲1つを描くパスに渡すもの。
            /// </summary>
            private sealed class DrawPassData
            {
                public RendererListHandle RendererList;
            }

            /// <summary>
            /// ぼかしの1段に渡すもの。
            /// </summary>
            private sealed class BlurPassData
            {
                public TextureHandle Source;
                public Material Material;
                public int ShaderPass;
                public float Offset;
                public Vector4 TexelSize;
            }
        }
    }
}
