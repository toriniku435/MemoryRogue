using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// データ編集ウインドウの詳細パネルに、型ごとの表示を足す口。CreatePanel は Inspector の上に出る（実際の説明文など）。
    /// ReplacedProperties に挙げたフィールドは、Inspector のその場所で通常の表示を隠し、CreateField の編集に差し替えて折り畳みにする。
    /// 継ぐと TypeCache で見つかる。値やロケールが変わるたびに作り直されるので、今の値から毎回組み立てる。
    /// </summary>
    internal abstract class GameDataPanelExtension
    {
        public abstract Type TargetType { get; }

        public virtual IReadOnlyList<string> ReplacedProperties => Array.Empty<string>();

        // false なら差し替えた編集を折り畳まず、いつも開いて見せる
        public virtual bool FoldsReplacedFields => true;

        public abstract VisualElement Create(ScriptableObject asset, string locale);

        public abstract VisualElement CreateField(ScriptableObject asset, string propertyPath, string locale);
    }

    /// <summary>
    /// T とその派生のアセットに出る拡張。locale はウインドウで選んだ言語（ja、en…）。表示が無ければ null を返す。
    /// </summary>
    internal abstract class GameDataPanelExtension<T> : GameDataPanelExtension where T : ScriptableObject
    {
        public sealed override Type TargetType => typeof(T);

        protected abstract VisualElement CreatePanel(T asset, string locale);

        protected virtual VisualElement CreateFieldEditor(T asset, string propertyPath, string locale)
        {
            return null;
        }

        public sealed override VisualElement Create(ScriptableObject asset, string locale)
        {
            return CreatePanel((T)asset, locale);
        }

        public sealed override VisualElement CreateField(ScriptableObject asset, string propertyPath, string locale)
        {
            return CreateFieldEditor((T)asset, propertyPath, locale);
        }
    }
}
