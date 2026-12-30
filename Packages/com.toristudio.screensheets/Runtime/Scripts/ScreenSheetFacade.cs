using UnityEngine;
using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// ゲーム全体で1つのカメラに付く入口。シートの登録簿・描画計画・ポストプロセス・背面の入力の遮断をまとめて持つ。
    /// 起動時に一度 Initialize を呼ぶ（システムのシートもここで有効にする）。
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [RequireComponent(typeof(ScreenSheetInputBlocker))]
    public sealed class ScreenSheetFacade : MonoBehaviour
    {
        [SerializeField] private Volume _volume;

        [Tooltip("常駐してどの画面より上に出るシート（トースト、シーン遷移など）。下から描く順に並べる。" +
                 "ぼかし・背面を描かない・ポストプロセス・背面の入力を止める はオフにしておく（オンだと下のシートすべてに効く）")]
        [SerializeField] private ScreenSheet[] _systemSheets;

        private Camera _camera;
        private SortingLayerTable _layerTable;
        private ScreenSheetRegistry _registry;
        private ScreenSheetWarmupService _warmup;
        private ScreenSheetPlanningService _planning;

        internal static ScreenSheetFacade Instance { get; private set; }

        internal ScreenSheetDrawPlanModel Plan { get; } = new ScreenSheetDrawPlanModel();

        public void Initialize()
        {
            Instance = this;
            _camera = GetComponent<Camera>();
            var settings = ScreenSheetSettings.Current;
            _layerTable = new SortingLayerTable(settings);
            _registry = new ScreenSheetRegistry(_layerTable);
            // Canvas をカメラに繋ぐのは、書き換えのときにシート自身が行う
            foreach (var sheet in _systemSheets)
            {
                sheet.ActivateAsSystem();
            }
            GetComponent<ScreenSheetInputBlocker>().Initialize(_camera, () => _registry.InputFloorLayer);

            var postProcess = new ScreenSheetPostProcessService(_volume, settings, _layerTable);
            _planning = new ScreenSheetPlanningService(_camera, _registry, Plan, _layerTable, postProcess);
            _warmup = new ScreenSheetWarmupService(_camera, Plan, _layerTable, postProcess);
            _warmup.Run(onFinished: StartPlanning);
        }

        internal void BindCanvas(Canvas canvas) => CanvasCameraBindHelper.Bind(canvas, _camera);
        internal bool IsActive(IScreenSheetEntry sheet) => _registry.IsActive(sheet);
        internal int IndexOf(IScreenSheetEntry sheet) => _registry.IndexOf(sheet);
        internal void Register(IScreenSheetEntry entry) => _registry.Register(entry);
        internal void RegisterSystem(IScreenSheetEntry entry) => _registry.RegisterSystem(entry);
        internal void Unregister(IScreenSheetEntry entry) => _registry.Unregister(entry);
        internal int MapLayerId(int layerId, int sheetIndex) => _layerTable.MapLayerId(layerId, sheetIndex);

        private void StartPlanning()
        {
            _warmup = null;
            _planning.Start();
        }

        private void OnDestroy()
        {
            _planning?.Dispose();
            _warmup?.Dispose();
        }
    }
}
