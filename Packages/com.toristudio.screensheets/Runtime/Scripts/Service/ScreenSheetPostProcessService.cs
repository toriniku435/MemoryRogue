using UnityEngine.Rendering;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 1つの Volume にどのプロファイルを当てるかを決める（シートの上書き、無ければ共通設定の既定）。
    /// 使うシートが無い間は Volume を止めるだけで、カメラのポストプロセスは切らない（HDR や AA の経路が変わって見た目が揺れる）。
    /// </summary>
    internal sealed class ScreenSheetPostProcessService
    {
        private readonly Volume _volume;
        private readonly ScreenSheetSettings _settings;
        private readonly SortingLayerTable _layerTable;
        private readonly int _defaultUntilLayer;

        internal ScreenSheetPostProcessService(
            Volume volume,
            ScreenSheetSettings settings,
            SortingLayerTable layerTable)
        {
            _volume = volume;
            _settings = settings;
            _layerTable = layerTable;
            _defaultUntilLayer = layerTable.SheetLayerOf(settings.DefaultPostProcessUntilLayer);
        }

        // そのシートのポストプロセスをかける最後の層の番号（上書きしていれば上書きの層、無ければ既定）。層でなければ負
        internal int UntilLayerOf(ScreenSheetOptions options)
        {
            return options.OverridesPostProcessUntil ? _layerTable.SheetLayerOf(options.PostProcessUntilLayer) : _defaultUntilLayer;
        }

        // ポストプロセスを使うシートの設定を当てる。null なら Volume を止める
        internal void ApplySheetProfile(IScreenSheetEntry postProcessSheet)
        {
            SetProfile(postProcessSheet != null ? postProcessSheet.Options.VolumeProfileOr(_settings.DefaultVolumeProfile) : null);
        }

        internal void ApplyWarmupProfile() => SetProfile(_settings.WarmupProfile);

        internal void Clear() => SetProfile(null);

        private void SetProfile(VolumeProfile profile)
        {
            if (_volume == null) return;
            if (_volume.sharedProfile != profile)
            {
                _volume.sharedProfile = profile;
            }
            bool enable = profile != null;
            if (_volume.enabled != enable)
            {
                _volume.enabled = enable;
            }
        }
    }
}
