namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// ブラウン管のように横一本の線から開く・線へ閉じるときの縦の倍率。
    /// 0 にすると幅が残らず線が見えなくなるので、lineScale で線の太さを残す。
    /// </summary>
    public static class CrtLineHelper
    {
        public static float OpenScale(float progress, float lineScale)
        {
            return lineScale + (1f - lineScale) * EasingHelper.OutQuad(progress);
        }
    }
}
