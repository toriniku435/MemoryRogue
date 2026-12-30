using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 起動の最初の1フレームだけ画面外の小さなテクスチャへ描き、ポストプロセスとぼかしのシェーダーを読み込ませる。
    /// Android と WebGL は初めて使うときにコンパイルするので、最初の画面やウインドウで止まらないように。終わったら onFinished を呼ぶ。
    /// </summary>
    internal sealed class ScreenSheetWarmupService : IDisposable
    {
        private readonly Camera _camera;
        private readonly ScreenSheetDrawPlanModel _plan;
        private readonly SortingLayerTable _layerTable;
        private readonly ScreenSheetPostProcessService _postProcess;
        private RenderTexture _target;
        private Action _onFinished;

        internal ScreenSheetWarmupService(
            Camera camera,
            ScreenSheetDrawPlanModel plan,
            SortingLayerTable layerTable,
            ScreenSheetPostProcessService postProcess)
        {
            _camera = camera;
            _plan = plan;
            _layerTable = layerTable;
            _postProcess = postProcess;
        }

        internal void Run(Action onFinished)
        {
            if (_target != null) return;
            _onFinished = onFinished;
            // 大きさはシェーダーの読み込みに関係ないので小さくてよい。形式はカメラの色に合わせる（違うと別のバリアントになる）
            // RenderGraph はカメラの出力先に深度を求める
            _target = new RenderTexture(
                256,
                144,
                24,
                _camera.allowHDR ? RenderTextureFormat.DefaultHDR : RenderTextureFormat.Default) { name = "ScreenSheetWarmup" };
            _camera.targetTexture = _target;
            RenderPipelineManager.beginContextRendering += HandleBeginRendering;
            RenderPipelineManager.endContextRendering += HandleEndRendering;
        }

        public void Dispose()
        {
            RenderPipelineManager.beginContextRendering -= HandleBeginRendering;
            RenderPipelineManager.endContextRendering -= HandleEndRendering;
            if (_target == null) return;
            if (_camera != null)
            {
                _camera.targetTexture = null;
            }
            // 描画の直後はまだ RenderTexture.active のことがあるので、Release せず Destroy（フレームの終わりに解放される）に任せる
            Object.Destroy(_target);
            _target = null;
        }

        private void HandleBeginRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!cameras.Contains(_camera)) return;
            _plan.RebuildForWarmup(_layerTable.Layout, _layerTable.RuntimeValues);
            _postProcess.ApplyWarmupProfile();
        }

        private void HandleEndRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!cameras.Contains(_camera)) return;
            Dispose();
            _postProcess.Clear();
            _onFinished?.Invoke();
        }
    }
}
