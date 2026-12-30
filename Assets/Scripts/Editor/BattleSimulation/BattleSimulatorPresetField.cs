using System;
using System.Linq;
using UnityEditor;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 条件に名前を付けて残し、選んで呼び出す欄。今の条件が残したもののどれかと同じ間だけ、その名前を選んだ状態で見せる。
    /// 今の条件を作る・呼び出した条件を画面に入れるのはウインドウ側。
    /// </summary>
    internal sealed class BattleSimulatorPresetField : VisualElement
    {
        private const string DialogTitle = "Battle Simulator";
        private const string CancelText = "キャンセル";

        // 引数は付ける名前
        private readonly Func<string, BattleSimulationPreset> _createCurrent;
        private readonly Action<BattleSimulationPreset> _onLoad;
        private readonly DropdownField _dropdown;
        private readonly TextField _name;
        private readonly Button _saveButton;
        private readonly Button _removeButton;

        private string NameToSave => _name.value.Trim();
        private BattleSimulationPresetList Presets => BattleSimulationPresetStore.instance.Presets;

        public BattleSimulatorPresetField(
            Func<string, BattleSimulationPreset> createCurrent,
            Action<BattleSimulationPreset> onLoad)
        {
            _createCurrent = createCurrent;
            _onLoad = onLoad;

            _dropdown = new DropdownField("呼び出す");
            _dropdown.RegisterValueChangedCallback(change => Load(change.newValue));
            Add(_dropdown);

            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            _name = new TextField("名前");
            _name.style.flexGrow = 1f;
            _name.style.flexShrink = 1f;
            _name.RegisterValueChangedCallback(_ => RefreshButtons());
            row.Add(_name);
            _saveButton = new Button(Save) { text = "保存" };
            row.Add(_saveButton);
            _removeButton = new Button(Remove) { text = "削除" };
            row.Add(_removeButton);
            Add(row);

            _name.SetValueWithoutNotify(FindCurrent()?.Name ?? string.Empty);
            Refresh();
        }

        // 条件が変わるたびに呼ぶ
        public void Refresh()
        {
            _dropdown.choices = Presets.Items.Select(preset => preset.Name).ToList();
            _dropdown.SetEnabled(_dropdown.choices.Count > 0);
            string empty = _dropdown.choices.Count > 0 ? "（保存した条件から選ぶ）" : "（保存した条件はまだ無い）";
            _dropdown.SetValueWithoutNotify(FindCurrent()?.Name ?? empty);
            RefreshButtons();
        }

        private void RefreshButtons()
        {
            _saveButton.SetEnabled(NameToSave.Length > 0);
            _removeButton.SetEnabled(Presets.Find(NameToSave) != null);
        }

        private BattleSimulationPreset FindCurrent() => Presets.FindSameCondition(_createCurrent.Invoke(string.Empty));

        private void Load(string name)
        {
            var preset = Presets.Find(name);
            if (preset == null) return;

            // 組んだデッキを、残さないまま失わせない
            var current = _createCurrent.Invoke(string.Empty);
            bool isUnsaved = current.Deck.Count > 0 && Presets.FindSameCondition(current) == null;
            if (isUnsaved && !Confirm($"今の条件は保存されていません。捨てて「{name}」を呼び出しますか？", "呼び出す"))
            {
                Refresh();
                return;
            }
            _name.SetValueWithoutNotify(name);
            _onLoad.Invoke(preset);
        }

        private void Save()
        {
            string name = NameToSave;
            if (Presets.Find(name) != null && !Confirm($"「{name}」を今の条件で上書きしますか？", "上書きする")) return;

            BattleSimulationPresetStore.instance.Put(_createCurrent.Invoke(name));
            Refresh();
        }

        private void Remove()
        {
            string name = NameToSave;
            if (!Confirm($"保存した条件「{name}」を削除しますか？", "削除する")) return;

            BattleSimulationPresetStore.instance.Remove(name);
            Refresh();
        }

        private bool Confirm(string message, string ok) => EditorUtility.DisplayDialog(DialogTitle, message, ok, CancelText);
    }
}
