using UnityEngine;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// パネル拡張が使う、見た目を揃えるための部品（枠・見出し・訳の文・画像）。
    /// </summary>
    internal static class GameDataPanelElements
    {
        private static readonly Color MissingColor = new(1f, 0.45f, 0.45f);

        public static VisualElement Section(string title)
        {
            var box = new VisualElement();
            box.style.marginTop = 6f;
            box.style.marginBottom = 4f;
            box.style.paddingLeft = 8f;
            box.style.paddingRight = 8f;
            box.style.paddingTop = 6f;
            box.style.paddingBottom = 6f;
            box.style.backgroundColor = new Color(0f, 0f, 0f, 0.18f);
            box.style.borderTopLeftRadius = 4f;
            box.style.borderTopRightRadius = 4f;
            box.style.borderBottomLeftRadius = 4f;
            box.style.borderBottomRightRadius = 4f;
            var header = new Label(title);
            header.style.unityFontStyleAndWeight = FontStyle.Bold;
            header.style.opacity = 0.7f;
            header.style.marginBottom = 4f;
            box.Add(header);
            return box;
        }

        public static Label Text(GameDataLocalizedText.Entry entry, bool bold = false)
        {
            var label = Text(entry.Text);
            label.style.marginBottom = 2f;
            if (bold)
            {
                label.style.unityFontStyleAndWeight = FontStyle.Bold;
            }
            if (entry.Missing)
            {
                label.style.color = MissingColor;
            }
            return label;
        }

        public static Label Text(string text)
        {
            var label = new Label(text);
            label.style.whiteSpace = WhiteSpace.Normal;
            return label;
        }

        public static VisualElement Picture(Sprite sprite, float size)
        {
            var image = new Image { sprite = sprite, scaleMode = ScaleMode.ScaleToFit };
            image.style.width = size;
            image.style.height = size;
            image.style.flexShrink = 0f;
            image.style.marginRight = 8f;
            return image;
        }
    }
}
