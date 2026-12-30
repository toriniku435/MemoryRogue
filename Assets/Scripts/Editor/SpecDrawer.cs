using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Specs;
using Object = UnityEngine.Object;

namespace ToriStudio.MemoryRogue.Editor
{
    /// <summary>
    /// [SpecOf] の付いた Spec を、選んだ型の引数ごとのラベル付きの欄で表示する（int の並びやアセットの並びは見せない）。
    /// 型を変えると、値とアセットの数を新しい型の宣言に合わせて作り直す
    /// </summary>
    [CustomPropertyDrawer(typeof(SpecOfAttribute))]
    public sealed class SpecDrawer : PropertyDrawer
    {
        private const string NoneLabel = "(未設定)";
        private static readonly GUIContent AddRowLabel = new GUIContent("+ 行を追加");
        private static readonly GUIContent RemoveRowLabel = new GUIContent("−");

        private static float Line => EditorGUIUtility.singleLineHeight;
        private static float Space => EditorGUIUtility.standardVerticalSpacing;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var baseType = ((SpecOfAttribute)attribute).BaseType;
            var idProperty = property.FindPropertyRelative("_id");
            var valuesProperty = property.FindPropertyRelative("_values");
            var assetsProperty = property.FindPropertyRelative("_assets");
            var type = SpecRegistry.Find(baseType, idProperty.stringValue);

            EditorGUI.BeginProperty(position, label, property);
            var rect = new Rect(position.x, position.y, position.width, Line);
            var buttonRect = EditorGUI.PrefixLabel(rect, label);
            if (EditorGUI.DropdownButton(
                buttonRect,
                new GUIContent(DisplayName(idProperty.stringValue, type)),
                FocusType.Keyboard))
            {
                ShowTypeMenu(baseType, idProperty.stringValue, property);
            }

            if (type != null)
            {
                EditorGUI.indentLevel++;
                DrawParameters(ref rect, type, valuesProperty, assetsProperty);
                EditorGUI.indentLevel--;
            }

            var error = Validate(baseType, property);
            if (error != null)
            {
                rect.y += Line + Space;
                EditorGUI.HelpBox(new Rect(rect.x, rect.y, rect.width, Line * 2), error, MessageType.Error);
            }
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var baseType = ((SpecOfAttribute)attribute).BaseType;
            var type = SpecRegistry.Find(baseType, property.FindPropertyRelative("_id").stringValue);
            int lines = 1;
            if (type != null)
            {
                int rowCount = Mathf.Max(0, property.FindPropertyRelative("_assets").arraySize - type.ScalarAssetCount);
                lines += type.ScalarIntCount + type.ScalarAssetCount;
                if (type.Rows != null)
                {
                    lines += 2 + rowCount;
                }
            }
            float height = lines * (Line + Space);
            if (Validate(baseType, property) != null)
            {
                height += Line * 2 + Space;
            }
            return height;
        }

        private void DrawParameters(ref Rect rect, SpecType type, SerializedProperty values, SerializedProperty assets)
        {
            int valueIndex = 0;
            int assetIndex = 0;
            foreach (var parameter in type.Parameters)
            {
                switch (parameter.Kind)
                {
                    case SpecParameterKind.Int:
                        rect.y += Line + Space;
                        DrawInt(rect, parameter.Label, values, valueIndex++, parameter.Min, parameter.Max);
                        break;
                    case SpecParameterKind.Asset:
                        rect.y += Line + Space;
                        DrawAsset(rect, parameter.Label, assets, assetIndex++, parameter.AssetType);
                        break;
                    default:
                        DrawRows(ref rect, type, parameter, values, assets);
                        break;
                }
            }
        }

        private void DrawRows(
            ref Rect rect,
            SpecType type,
            SpecParameter rows,
            SerializedProperty values,
            SerializedProperty assets)
        {
            rect.y += Line + Space;
            EditorGUI.LabelField(rect, rows.Label, EditorStyles.boldLabel);

            int columns = rows.Columns.Count;
            int rowCount = Mathf.Max(0, assets.arraySize - type.ScalarAssetCount);
            var indented = EditorGUI.IndentedRect(rect);
            for (int r = 0; r < rowCount; r++)
            {
                rect.y += Line + Space;
                indented.y = rect.y;
                float removeWidth = 22f;
                float assetWidth = (indented.width - removeWidth) * 0.4f;
                float columnWidth = (indented.width - removeWidth - assetWidth) / Mathf.Max(1, columns);
                int oldIndent = EditorGUI.indentLevel;
                EditorGUI.indentLevel = 0;

                var assetProperty = assets.GetArrayElementAtIndex(type.ScalarAssetCount + r);
                assetProperty.objectReferenceValue = EditorGUI.ObjectField(
                    new Rect(indented.x, indented.y, assetWidth - 4f, Line),
                    assetProperty.objectReferenceValue,
                    rows.AssetType,
                    false);

                float labelWidth = EditorGUIUtility.labelWidth;
                for (int c = 0; c < columns; c++)
                {
                    var columnRect = new Rect(
                        indented.x + assetWidth + c * columnWidth,
                        indented.y,
                        columnWidth - 4f,
                        Line);
                    EditorGUIUtility.labelWidth = Mathf.Min(70f, columnRect.width * 0.55f);
                    int index = type.ScalarIntCount + r * columns + c;
                    if (index < values.arraySize)
                    {
                        var valueProperty = values.GetArrayElementAtIndex(index);
                        valueProperty.intValue = Mathf.Max(
                            0,
                            EditorGUI.IntField(columnRect, rows.Columns[c], valueProperty.intValue));
                    }
                }
                EditorGUIUtility.labelWidth = labelWidth;

                if (GUI.Button(new Rect(indented.xMax - removeWidth, indented.y, removeWidth, Line), RemoveRowLabel))
                {
                    RemoveRow(type, values, assets, r);
                    EditorGUI.indentLevel = oldIndent;
                    GUIUtility.ExitGUI();
                }
                EditorGUI.indentLevel = oldIndent;
            }

            rect.y += Line + Space;
            indented = EditorGUI.IndentedRect(rect);
            if (!GUI.Button(new Rect(indented.x, rect.y, 120f, Line), AddRowLabel)) return;
            assets.arraySize++;
            assets.GetArrayElementAtIndex(assets.arraySize - 1).objectReferenceValue = null;
            int start = values.arraySize;
            values.arraySize += columns;
            for (int i = start; i < values.arraySize; i++)
            {
                values.GetArrayElementAtIndex(i).intValue = 0;
            }
        }

        private void RemoveRow(SpecType type, SerializedProperty values, SerializedProperty assets, int row)
        {
            int columns = type.Rows.Columns.Count;
            int start = type.ScalarIntCount + row * columns;
            for (int c = 0; c < columns; c++)
            {
                values.DeleteArrayElementAtIndex(start);
            }
            int assetIndex = type.ScalarAssetCount + row;
            assets.GetArrayElementAtIndex(assetIndex).objectReferenceValue = null;
            assets.DeleteArrayElementAtIndex(assetIndex);
            values.serializedObject.ApplyModifiedProperties();
        }

        private void DrawInt(Rect rect, string label, SerializedProperty values, int index, int min, int max)
        {
            if (index >= values.arraySize) return;
            var property = values.GetArrayElementAtIndex(index);
            property.intValue = Mathf.Clamp(EditorGUI.IntField(rect, label, property.intValue), min, max);
        }

        private void DrawAsset(Rect rect, string label, SerializedProperty assets, int index, Type assetType)
        {
            if (index >= assets.arraySize) return;
            var property = assets.GetArrayElementAtIndex(index);
            property.objectReferenceValue = EditorGUI.ObjectField(
                rect,
                label,
                property.objectReferenceValue,
                assetType,
                false);
        }

        private string DisplayName(string id, SpecType type)
        {
            if (string.IsNullOrEmpty(id)) return NoneLabel;
            return type != null ? type.Label : $"(不明な ID: {id})";
        }

        private void ShowTypeMenu(Type baseType, string currentId, SerializedProperty property)
        {
            var menu = new GenericMenu();
            var target = property.Copy();
            menu.AddItem(new GUIContent(NoneLabel), string.IsNullOrEmpty(currentId), () => Assign(target, null));
            foreach (var type in SpecRegistry.TypesOf(baseType))
            {
                var selected = type;
                menu.AddItem(new GUIContent(selected.Label), selected.Id == currentId, () => Assign(target, selected));
            }
            menu.ShowAsContext();
        }

        // 型を選び直したら、値とアセットを新しい型の宣言どおりに作り直す（前の型の値は意味が違うので持ち越さない）
        private void Assign(SerializedProperty property, SpecType type)
        {
            property.serializedObject.Update();
            var values = property.FindPropertyRelative("_values");
            var assets = property.FindPropertyRelative("_assets");
            property.FindPropertyRelative("_id").stringValue = type != null ? type.Id : string.Empty;

            var defaults = new List<int>();
            if (type != null)
            {
                foreach (var parameter in type.Parameters)
                {
                    if (parameter.Kind == SpecParameterKind.Int)
                    {
                        defaults.Add(parameter.Default);
                    }
                }
            }
            values.arraySize = defaults.Count;
            for (int i = 0; i < defaults.Count; i++)
            {
                values.GetArrayElementAtIndex(i).intValue = defaults[i];
            }

            assets.arraySize = type != null ? type.ScalarAssetCount : 0;
            for (int i = 0; i < assets.arraySize; i++)
            {
                assets.GetArrayElementAtIndex(i).objectReferenceValue = null;
            }
            property.serializedObject.ApplyModifiedProperties();
        }

        private string Validate(Type baseType, SerializedProperty property)
        {
            var id = property.FindPropertyRelative("_id").stringValue;
            if (string.IsNullOrEmpty(id)) return null;

            var values = property.FindPropertyRelative("_values");
            var assets = property.FindPropertyRelative("_assets");
            var intValues = new int[values.arraySize];
            for (int i = 0; i < intValues.Length; i++)
            {
                intValues[i] = values.GetArrayElementAtIndex(i).intValue;
            }
            var objects = new Object[assets.arraySize];
            for (int i = 0; i < objects.Length; i++)
            {
                objects[i] = assets.GetArrayElementAtIndex(i).objectReferenceValue;
            }
            return SpecRegistry.Validate(baseType, new Spec(id, intValues, objects));
        }
    }
}
