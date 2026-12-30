using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 設定と Tags and Layers から引いた、テンプレートとランタイムレイヤーの ID と値の対応表。
    /// </summary>
    internal sealed class SortingLayerTable
    {
        private readonly Dictionary<int, int> _layerById = new Dictionary<int, int>();
        private readonly int[] _templateIds;
        private readonly int[] _runtimeIds;
        private readonly short[] _runtimeValues;
        private readonly bool _hasAllRuntime;

        internal SheetLayout Layout { get; }

        // 描く位置（SheetLayout.Position）ごとの、ランタイムレイヤーの SortingLayer の値。レイヤーが揃っていなければ空
        internal IReadOnlyList<short> RuntimeValues => _hasAllRuntime ? _runtimeValues : System.Array.Empty<short>();

        internal SortingLayerTable(ScreenSheetSettings settings)
        {
            if (settings == null)
            {
                Debug.LogError("ScreenSheetSettings が登録されていません（Project Settings > Screen Sheet）。画面が描かれません");
                Layout = new SheetLayout(0, 0);
                _templateIds = new int[0];
                _runtimeIds = new int[0];
                _runtimeValues = new short[0];
                return;
            }

            Layout = settings.Layout;
            _templateIds = new int[Layout.LayerCount];
            _runtimeIds = new int[Layout.RuntimeCount];
            _runtimeValues = new short[Layout.RuntimeCount];
            _hasAllRuntime = Layout.LayerCount > 0;

            for (int layer = 0; layer < Layout.LayerCount; layer++)
            {
                int templateId = settings.SheetLayers[layer];
                if (!SortingLayer.IsValid(templateId))
                {
                    _hasAllRuntime = false;
                    continue;
                }
                _templateIds[layer] = templateId;
                _layerById[templateId] = layer;

                string name = SortingLayer.IDToName(templateId);
                for (int sheet = 0; sheet < Layout.MaxSheetCount; sheet++)
                {
                    int runtimeId = SortingLayer.NameToID(SortingLayerNameHelper.RuntimeName(name, sheet));
                    if (!SortingLayer.IsValid(runtimeId))
                    {
                        _hasAllRuntime = false;
                        continue;
                    }
                    int position = Layout.Position(sheet, layer);
                    _runtimeIds[position] = runtimeId;
                    _runtimeValues[position] = (short)SortingLayer.GetLayerValueFromID(runtimeId);
                    _layerById[runtimeId] = layer;
                }
            }
            if (!_hasAllRuntime)
            {
                Debug.LogError("ScreenSheet のレイヤーが足りません。Project Settings > Screen Sheet で層と過不足を確かめてください");
            }
        }

        // テンプレートかランタイムレイヤーの ID を、sheetIndex のランタイムレイヤーの ID にする（負ならテンプレートへ戻す）。
        // ランタイムレイヤーからもテンプレートを取り出すので、何度通しても同じ結果になる。それ以外の ID はそのまま
        internal int MapLayerId(int layerId, int sheetIndex)
        {
            if (!_layerById.TryGetValue(layerId, out int layer)) return layerId;
            if (sheetIndex < 0) return _templateIds[layer];
            int runtimeId = _runtimeIds[Layout.Position(sheetIndex, layer)];
            return runtimeId != 0 ? runtimeId : layerId;
        }

        // sheetIndex のシートの layer 番目の層のランタイムレイヤーの ID。無ければ 0
        internal int RuntimeId(int sheetIndex, int layer)
        {
            int position = Layout.Position(sheetIndex, layer);
            return position >= 0 && position < _runtimeIds.Length ? _runtimeIds[position] : 0;
        }

        // テンプレートレイヤーの ID の、層の番号。テンプレートでなければ -1
        internal int SheetLayerOf(int templateId)
        {
            return templateId != 0 && _layerById.TryGetValue(
                templateId,
                out int layer) && _templateIds[layer] == templateId ? layer : -1;
        }
    }
}
