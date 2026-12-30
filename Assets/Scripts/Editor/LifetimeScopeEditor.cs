using UnityEditor;
using VContainer.Unity;

namespace ToriStudio.MemoryRogue.Editor
{
    /// <summary>
    /// このゲームのスコープは、VContainer の LifetimeScope が持つ欄を使わないので Inspector から隠す。
    /// 親はコードで決め（FindParent / 根のスコープ）、組み立ては常に Awake（autoRun は既定の true のまま）、注入は ComponentInjectionRoot が行う
    /// </summary>
    [CustomEditor(typeof(LifetimeScope), true)]
    [CanEditMultipleObjects]
    public sealed class LifetimeScopeEditor : UnityEditor.Editor
    {
        private static readonly string[] HiddenFields = { "parentReference", "autoRun", "autoInjectGameObjects" };

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            DrawPropertiesExcluding(serializedObject, HiddenFields);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
