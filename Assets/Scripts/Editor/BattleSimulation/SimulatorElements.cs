using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Editor.GameData;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 戦闘とストーリーのシミュレータが共用する画面の部品: 数の欄、おまかせの癖の欄、前回と比べる行、ステージの呼び名。
    /// </summary>
    internal static class SimulatorElements
    {
        private const string GameStyleName = "本編のおまかせ";

        public static Color PrimaryColor => EditorGUIUtility.isProSkin
            ? new Color32(0x33, 0x8c, 0xed, 0xff)
            : new Color32(0x25, 0x7d, 0xe0, 0xff);

        public static IntegerField NumberField(string label, int value, int min, Action<int> onChanged)
        {
            // 打っている途中の値で動かないよう、確定してから受け取る
            var field = new IntegerField(label) { value = value, isDelayed = true };
            field.RegisterValueChangedCallback(change =>
            {
                int fixedValue = Mathf.Max(min, change.newValue);
                field.SetValueWithoutNotify(fixedValue);
                onChanged.Invoke(fixedValue);
            });
            return field;
        }

        public static VisualElement DeckStyleField(AutoDeckStyleData selected, Action<AutoDeckStyleData> onChanged)
        {
            // 先頭の null が本編のおまかせ。残りは Game Data ウインドウで足せる
            var styles = new List<AutoDeckStyleData> { null };
            styles.AddRange(LoadAll<AutoDeckStyleData>().OrderBy(style => style.name, StringComparer.Ordinal));
            var field = new PopupField<AutoDeckStyleData>(
                "おまかせの癖",
                styles,
                Mathf.Max(0, styles.IndexOf(selected)),
                NameOf,
                NameOf);
            field.RegisterValueChangedCallback(change => onChanged.Invoke(change.newValue));
            return field;
        }

        public static string NameOf(AutoDeckStyleData style) => style != null ? style.DisplayName : GameStyleName;

        // 値・前回・差の見出し。previous が無ければ空けておく
        public static VisualElement HeaderRow(bool hasPrevious)
        {
            return Row("", "今回", hasPrevious ? "前回" : "", hasPrevious ? "差" : "");
        }

        public static VisualElement PercentRow(string label, float value, float? before)
        {
            return Row(label, value.ToString("P1"), before?.ToString("P1") ?? "", PointDifference(value, before));
        }

        public static VisualElement NumberRow(string label, float value, float? before)
        {
            return Row(
                label,
                value.ToString("0.0"),
                before?.ToString("0.0") ?? "",
                before.HasValue ? $"{value - before.Value:+0.0;-0.0;0.0}" : "");
        }

        public static string PointDifference(float value, float? before)
        {
            return before.HasValue ? $"{(value - before.Value) * 100f:+0.0;-0.0;0.0}pt" : "";
        }

        public static Label BigNumber(string text)
        {
            var label = new Label(text);
            label.style.fontSize = 26f;
            label.style.unityFontStyleAndWeight = FontStyle.Bold;
            label.style.marginTop = 8f;
            return label;
        }

        public static string DescribeStage(StageData stage, string locale)
        {
            if (stage == null) return "（なし）";
            var names = stage.CreateEnemyLineup()
                .Select(enemy => GameDataLocalizedText.Read(locale, EnemyTextHelper.NameTable, enemy.Id).Text);
            return $"{stage.name}  {string.Join("＋", names)}";
        }

        public static List<T> LoadAll<T>() where T : ScriptableObject
        {
            return AssetDatabase.FindAssets("t:" + typeof(T).Name)
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(asset => asset != null)
                .ToList();
        }

        private static VisualElement Row(string label, params string[] values)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.marginTop = 4f;
            var name = new Label(label);
            name.style.width = 140f;
            row.Add(name);
            foreach (string text in values)
            {
                var cell = new Label(text);
                cell.style.width = 80f;
                cell.style.unityTextAlign = TextAnchor.MiddleRight;
                row.Add(cell);
            }
            return row;
        }
    }
}
