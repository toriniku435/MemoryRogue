using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToriStudio.ScreenSheets.Editor
{
    /// <summary>SortingLayerIdAttribute の付いた int を、SortingLayer の一覧から選ばせる</summary>
    [CustomPropertyDrawer(typeof(SortingLayerIdAttribute))]
    public sealed class SortingLayerIdDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            if (property.propertyType != SerializedPropertyType.Integer)
            {
                EditorGUI.LabelField(position, label.text, "SortingLayerId は int に付けてください");
                return;
            }

            var layers = SortingLayer.layers;
            int index = System.Array.FindIndex(layers, layer => layer.id == property.intValue);
            var names = layers.Select(layer => new GUIContent(layer.name)).ToList();
            if (index < 0)
            {
                names.Insert(0, new GUIContent($"(なし: {property.intValue})"));
                index = 0;
            }

            using (new EditorGUI.PropertyScope(position, label, property))
            {
                int selected = EditorGUI.Popup(position, label, index, names.ToArray());
                if (selected == index) return;
                int layerIndex = names.Count > layers.Length ? selected - 1 : selected;
                if (layerIndex >= 0)
                {
                    property.intValue = layers[layerIndex].id;
                }
            }
        }
    }
}
