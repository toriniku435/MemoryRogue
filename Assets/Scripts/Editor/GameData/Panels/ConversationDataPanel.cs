using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Foundation.Conversation;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// 会話の行（_lines）を、折り畳まずにすべて開いた形で編集する（話し手と台詞、並べ替え・削除・追加）。
    /// 文字欄はプロパティに直接つなぐので、打った文字はその場でアセットに入る（Undo も効く）。
    /// </summary>
    internal sealed class ConversationDataPanel : GameDataPanelExtension<ConversationData>
    {
        private const string LinesProperty = "_lines";

        public override IReadOnlyList<string> ReplacedProperties { get; } = new[] { LinesProperty };

        public override bool FoldsReplacedFields => false;

        protected override VisualElement CreatePanel(ConversationData conversation, string locale)
        {
            return null;
        }

        protected override VisualElement CreateFieldEditor(
            ConversationData conversation,
            string propertyPath,
            string locale)
        {
            var serialized = new SerializedObject(conversation);
            SerializedProperty lines = serialized.FindProperty(propertyPath);
            var root = new VisualElement();
            for (int i = 0; i < lines.arraySize; i++)
            {
                root.Add(CreateLine(serialized, lines, i));
            }
            root.Add(new Button(() => AddLine(serialized, lines)) { text = "＋ 行を追加" });
            return root;
        }

        private VisualElement CreateLine(SerializedObject serialized, SerializedProperty lines, int index)
        {
            SerializedProperty line = lines.GetArrayElementAtIndex(index);
            var box = GameDataPanelElements.Section($"{index + 1:00}");

            var header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            var speaker = new TextField("話し手");
            speaker.style.flexGrow = 1f;
            speaker.BindProperty(line.FindPropertyRelative("_speaker"));
            header.Add(speaker);
            header.Add(LineButton("↑", index > 0, () => Move(serialized, lines, index, index - 1)));
            header.Add(LineButton("↓", index < lines.arraySize - 1, () => Move(serialized, lines, index, index + 1)));
            header.Add(LineButton("×", true, () => Delete(serialized, lines, index)));
            box.Add(header);

            var text = new TextField { multiline = true };
            text.style.whiteSpace = WhiteSpace.Normal;
            text.style.minHeight = 44f;
            text.BindProperty(line.FindPropertyRelative("_text"));
            box.Add(text);
            return box;
        }

        private Button LineButton(string label, bool enabled, System.Action onClick)
        {
            var button = new Button(onClick) { text = label };
            button.style.width = 24f;
            button.SetEnabled(enabled);
            return button;
        }

        private void Move(SerializedObject serialized, SerializedProperty lines, int from, int to)
        {
            serialized.Update();
            lines.MoveArrayElement(from, to);
            serialized.ApplyModifiedProperties();
        }

        private void Delete(SerializedObject serialized, SerializedProperty lines, int index)
        {
            serialized.Update();
            lines.DeleteArrayElementAtIndex(index);
            serialized.ApplyModifiedProperties();
        }

        // 追加した行は前の行の写しになるので、空にしてから使う
        private void AddLine(SerializedObject serialized, SerializedProperty lines)
        {
            serialized.Update();
            lines.arraySize++;
            SerializedProperty added = lines.GetArrayElementAtIndex(lines.arraySize - 1);
            added.FindPropertyRelative("_speaker").stringValue = string.Empty;
            added.FindPropertyRelative("_text").stringValue = string.Empty;
            serialized.ApplyModifiedProperties();
        }
    }
}
