using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// 待機・行動・被弾のアニメーションを、設定された fps でその場で繰り返し再生する（ゲームでは行動・被弾は1回きり）。
    /// フレームと fps はアセットが公開していないので、SerializedObject で読む（名前は SpriteSheetUnitVisualDefinition のフィールド）。
    /// </summary>
    internal sealed class SpriteSheetUnitVisualPanel : GameDataPanelExtension<SpriteSheetUnitVisualDefinition>
    {
        private const float PreviewSize = 128f;

        protected override VisualElement CreatePanel(SpriteSheetUnitVisualDefinition visual, string locale)
        {
            var serialized = new SerializedObject(visual);
            var section = GameDataPanelElements.Section("アニメーション");
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.flexWrap = Wrap.Wrap;
            row.Add(CreatePlayer("待機", serialized.FindProperty("_idleFrames"), serialized.FindProperty("_idleFps")));
            row.Add(CreatePlayer(
                "行動",
                serialized.FindProperty("_actionFrames"),
                serialized.FindProperty("_actionFps")));
            row.Add(CreatePlayer("被弾", serialized.FindProperty("_hitFrames"), serialized.FindProperty("_hitFps")));
            section.Add(row);
            return section;
        }

        private VisualElement CreatePlayer(
            string title,
            SerializedProperty framesProperty,
            SerializedProperty fpsProperty)
        {
            var frames = new Sprite[framesProperty.arraySize];
            for (int i = 0; i < frames.Length; i++)
            {
                frames[i] = framesProperty.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
            }
            float fps = Mathf.Max(0.1f, fpsProperty.floatValue);

            var column = new VisualElement();
            column.style.alignItems = Align.Center;
            column.style.marginRight = 12f;
            var image = new Image { scaleMode = ScaleMode.ScaleToFit, sprite = frames.Length > 0 ? frames[0] : null };
            image.style.width = PreviewSize;
            image.style.height = PreviewSize;
            image.style.backgroundColor = new Color(0f, 0f, 0f, 0.25f);
            column.Add(image);
            column.Add(GameDataPanelElements.Text($"{title}  {frames.Length}枚 / {fps:0.#} fps"));

            if (frames.Length > 1)
            {
                int index = 0;
                image.schedule.Execute(() =>
                {
                    index = (index + 1) % frames.Length;
                    image.sprite = frames[index];
                }).Every((long)(1000f / fps));
            }
            return column;
        }
    }
}
