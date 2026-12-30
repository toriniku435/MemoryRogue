using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// 有効なシートを開いた順に積み、並びの位置を番号にする。新しいものは常に一番上（システムのシートの直下）に積み、抜けたら詰める。
    /// 番号が変わったら OnIndexChanged で知らせ、書き換えはシート自身が行う。背面の入力を止める位置もここで決める。
    /// </summary>
    internal sealed class ScreenSheetRegistry
    {
        private readonly List<IScreenSheetEntry> _sheets = new List<IScreenSheetEntry>();
        private readonly Dictionary<IScreenSheetEntry, int> _indices = new Dictionary<IScreenSheetEntry, int>();
        private readonly HashSet<IScreenSheetEntry> _systemEntries = new HashSet<IScreenSheetEntry>();
        private readonly SortingLayerTable _layerTable;

        // 背面の入力を止める当たり（ScreenSheetInputBlocker）を置く SortingLayer の ID。これより下のシートは入力を受け取らない。止めていなければ 0
        internal int InputFloorLayer { get; private set; }

        // layerTable: 同時に持てるシートの数と、入力を止める当たりを置くランタイムレイヤーを引く
        internal ScreenSheetRegistry(SortingLayerTable layerTable)
        {
            _layerTable = layerTable;
        }

        internal bool IsActive(IScreenSheetEntry entry) => entry != null && _sheets.Contains(entry);

        // そのシートに知らせてある番号。登録されていないか、上限を超えていれば NoIndex
        internal int IndexOf(IScreenSheetEntry entry) => entry != null && _indices.TryGetValue(
            entry,
            out int index) ? index : ScreenSheetConstant.NoIndex;

        // ふつうのシートを、システムのシートの直下（ふつうのシートの一番上）に積む。もう積まれていればそこへ移す
        internal void Register(IScreenSheetEntry entry)
        {
            if (entry == null || _systemEntries.Contains(entry)) return;
            _sheets.Remove(entry);
            _sheets.Insert(FirstSystemPosition(), entry);
            Refresh();
        }

        // システムのシートを一番上に積む。登録した順に下から並ぶ
        internal void RegisterSystem(IScreenSheetEntry entry)
        {
            if (entry == null) return;
            _sheets.Remove(entry);
            _sheets.Add(entry);
            _systemEntries.Add(entry);
            Refresh();
        }

        internal void Unregister(IScreenSheetEntry entry)
        {
            if (entry == null || !_sheets.Remove(entry)) return;
            _systemEntries.Remove(entry);
            int index = IndexOf(entry);
            _indices.Remove(entry);
            // 外れたらテンプレートへ戻させる（有効化し忘れたシートは、前回の番号が残って描けてしまわず、描かれないことで気づける）
            if (index != ScreenSheetConstant.NoIndex)
            {
                entry.OnIndexChanged(ScreenSheetConstant.NoIndex);
            }
            Refresh();
        }

        // 有効なシート、下から開いた順。破棄されたシート（シーンを抜けたなど）は、ここで取り除いてから返す
        internal IReadOnlyList<IScreenSheetEntry> GetEntries()
        {
            if (_sheets.RemoveAll(entry => entry.IsDestroyed) > 0)
            {
                Refresh();
            }
            return _sheets;
        }

        // 番号からシートを引く。無ければ null
        internal IScreenSheetEntry At(int index) => index >= 0 && index < _sheets.Count ? _sheets[index] : null;

        private int FirstSystemPosition()
        {
            for (int i = 0; i < _sheets.Count; i++)
            {
                if (_systemEntries.Contains(_sheets[i])) return i;
            }
            return _sheets.Count;
        }

        private void Refresh()
        {
            _sheets.RemoveAll(entry => entry.IsDestroyed);
            _systemEntries.RemoveWhere(entry => entry.IsDestroyed);

            var items = _sheets;
            int max = _layerTable.Layout.MaxSheetCount;
            if (items.Count > max)
            {
                Debug.LogError($"同時に有効な ScreenSheet が上限（{max}）を超えました。超えたものは描かれません: {items[max]}", items[max] as Object);
            }

            for (int i = 0; i < items.Count; i++)
            {
                // 上限を超えたもの（NoIndex）はテンプレートへ戻す。テンプレートは描かれないので、出ないことですぐ気づける
                int index = i < max ? i : ScreenSheetConstant.NoIndex;
                if (_indices.TryGetValue(items[i], out int current) && current == index) continue;
                _indices[items[i]] = index;
                items[i].OnIndexChanged(index);
            }

            InputFloorLayer = FindInputFloorLayer(items, max);
        }

        private int FindInputFloorLayer(IReadOnlyList<IScreenSheetEntry> items, int max)
        {
            for (int i = Mathf.Min(items.Count, max) - 1; i > 0; i--)
            {
                if (items[i].Options.BlockBehindInput) return _layerTable.RuntimeId(i, 0);
            }
            return 0;
        }
    }
}
