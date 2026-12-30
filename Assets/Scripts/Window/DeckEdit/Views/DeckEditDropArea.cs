using UnityEngine;
using UnityEngine.UI;

namespace ToriStudio.MemoryRogue.Window.DeckEdit.Views
{
    /// <summary>
    /// カードを引き始められ、もう片方からは落とせる場所1つ（所持リストかデッキリスト）の部品。
    /// </summary>
    public sealed class DeckEditDropArea
    {
        public Transform List { get; }
        public RectTransform Panel { get; }
        // 未設定でもよい
        public Graphic Highlight { get; }

        public DeckEditDropArea(Transform list, RectTransform panel, Graphic highlight)
        {
            List = list;
            Panel = panel;
            Highlight = highlight;
        }
    }
}
