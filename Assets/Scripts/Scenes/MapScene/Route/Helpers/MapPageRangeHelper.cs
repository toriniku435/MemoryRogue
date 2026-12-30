namespace ToriStudio.MemoryRogue.MapScene.Route
{
    /// <summary>
    /// マップで部屋を出しておく範囲（First から End の手前まで）を、今のページと前後のページから決める。
    /// </summary>
    public static class MapPageRangeHelper
    {
        public static (int First, int End) GetRange(int page, int pagesAround, int pageSize, int? stageCount)
        {
            // とても深い階層でもあふれないよう long で計算し、int に収める
            long first = ((long)page - pagesAround) * pageSize;
            if (first < 0)
            {
                first = 0;
            }
            long end = ((long)page + pagesAround + 1) * pageSize;
            if (stageCount.HasValue && end > stageCount.Value)
            {
                end = stageCount.Value;
            }
            if (end > int.MaxValue)
            {
                end = int.MaxValue;
            }
            if (first > end)
            {
                first = end;
            }
            return ((int)first, (int)end);
        }
    }
}
