using UnityEngine;

namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// int のフィールドを、インスペクタで SortingLayer の一覧から選べるようにする。ID で持つので、改名しても参照は切れない。
    /// </summary>
    public sealed class SortingLayerIdAttribute : PropertyAttribute
    {
    }
}
