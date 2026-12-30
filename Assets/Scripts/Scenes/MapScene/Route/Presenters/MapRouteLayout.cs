using UnityEngine;

namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップの経路の座標の計算（部屋の位置・ページ・ページ送りのずらし量・プレイヤーの立ち位置）。部屋は10個で1ページ。
    /// 部屋の位置は「原点の部屋」からの差で出すので、何十万階層進んでも float の精度が落ちて位置がずれることがない。
    /// </summary>
    public sealed class MapRouteLayout
    {
        public const int PageSize = 10;

        private const float CellSpacing = 40f;
        private const float ZigzagOffsetY = 55f;
        private const float PlayerOffsetY = 105f;

        private readonly int? _stageCount;
        // 原点のページが画面の真ん中に来るように
        private readonly float _cellStep;
        private readonly float _startX;
        private int _originIndex;

        public bool HasRooms => !_stageCount.HasValue || _stageCount.Value > 0;

        public MapRouteLayout(float cellWidth, int? stageCount)
        {
            _stageCount = stageCount;
            _cellStep = cellWidth + CellSpacing;
            // 部屋が1ページに満たないストーリーは、その数で真ん中に寄せる
            int firstPageCount = stageCount.HasValue ? Mathf.Min(PageSize, stageCount.Value) : PageSize;
            _startX = -(firstPageCount * cellWidth + (firstPageCount - 1) * CellSpacing) / 2f + cellWidth / 2f;
        }

        // 原点は、その部屋のページの最初の部屋
        public void SetOrigin(int cellIndex)
        {
            _originIndex = PageOf(cellIndex) * PageSize;
        }

        public Vector2 CellPosition(int index)
        {
            long offset = (long)index - _originIndex;
            return new Vector2(_startX + offset * _cellStep, index % 2 == 0 ? ZigzagOffsetY : -ZigzagOffsetY);
        }

        // プレイヤーの親は部屋の親と同じ座標系に置いてある
        public Vector2 PlayerPosition(int cellIndex)
        {
            return CellPosition(cellIndex) + Vector2.up * PlayerOffsetY;
        }

        public static int PageOf(int index)
        {
            return Mathf.Max(0, index) / PageSize;
        }

        public float PageOffset(int page)
        {
            return ((long)page * PageSize - _originIndex) * _cellStep;
        }

        // 全部踏破した後は最後の部屋に立たせておく
        public int PlayerCellIndex(int stageIndex)
        {
            int index = Mathf.Max(0, stageIndex);
            return _stageCount.HasValue ? Mathf.Min(index, _stageCount.Value - 1) : index;
        }
    }
}
