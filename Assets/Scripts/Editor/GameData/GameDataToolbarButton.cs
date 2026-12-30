using UnityEditor;
using UnityEditor.Toolbars;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// 再生ボタンのバーに置く、データ編集ウインドウ（Tools > Game Data）を開くボタン。
    /// 隠されていても ProjectToolbarElements が Editor の読み込みのたびに表示へ戻す。
    /// </summary>
    public static class GameDataToolbarButton
    {
        private const string ElementPath = "MemoryRogue/Game Data";

        [MainToolbarElement(ElementPath, defaultDockPosition = MainToolbarDockPosition.Middle)]
        public static MainToolbarElement CreateElement()
        {
            var icon = EditorGUIUtility.IconContent("ScriptableObject Icon").image as Texture2D;
            var content = new MainToolbarContent("Game Data", icon, "データ編集ウインドウを開く");
            return new MainToolbarButton(content, GameDataWindow.Open);
        }
    }
}
