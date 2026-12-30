using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 毎フレーム描く前に、登録簿から描画計画を作り直し、ポストプロセスのプロファイルを当てる。
    /// </summary>
    internal sealed class ScreenSheetPlanningService : IDisposable
    {
        private readonly Camera _camera;
        private readonly ScreenSheetRegistry _registry;
        private readonly ScreenSheetDrawPlanModel _plan;
        private readonly SortingLayerTable _layerTable;
        private readonly ScreenSheetPostProcessService _postProcess;
        private readonly Func<ScreenSheetOptions, int> _untilLayerOf;
        private bool _isRunning;

        internal ScreenSheetPlanningService(
            Camera camera,
            ScreenSheetRegistry registry,
            ScreenSheetDrawPlanModel plan,
            SortingLayerTable layerTable,
            ScreenSheetPostProcessService postProcess)
        {
            _camera = camera;
            _registry = registry;
            _plan = plan;
            _layerTable = layerTable;
            _postProcess = postProcess;
            _untilLayerOf = postProcess.UntilLayerOf;
        }

        internal void Start()
        {
            if (_isRunning) return;
            _isRunning = true;
            RenderPipelineManager.beginContextRendering += HandleBeginRendering;
        }

        public void Dispose()
        {
            _isRunning = false;
            RenderPipelineManager.beginContextRendering -= HandleBeginRendering;
        }

        private void HandleBeginRendering(ScriptableRenderContext context, List<Camera> cameras)
        {
            if (!cameras.Contains(_camera)) return;

            _plan.Rebuild(_registry.GetEntries(), _layerTable.Layout, _layerTable.RuntimeValues, _untilLayerOf);

            _postProcess.ApplySheetProfile(_registry.At(_plan.PostProcessSheet));
        }
    }
}
