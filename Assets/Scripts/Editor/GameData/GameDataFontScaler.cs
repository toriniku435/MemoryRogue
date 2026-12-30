using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// データ編集ウインドウの文字の大きさに倍率を掛ける。倍率は EditorPrefs に人ごとに保存する。
    /// エディタの既定のスタイルは要素ごとに文字の大きさを決めていて継承では変わらないので、文字の要素を見回って1つずつ掛ける。
    /// 要素は一覧の再利用や Inspector の作り直しで後から増えるので、一定間隔で見回る。行の高さが決まった一覧は、行の高さにも掛ける。
    /// IMGUI で描かれる部分（SpecDrawer、SoundLibraryEditor など）には効かない。
    /// </summary>
    internal sealed class GameDataFontScaler
    {
        public const float Min = 0.8f;
        public const float Max = 2f;

        private const string PrefsKey = "ToriStudio.MemoryRogue.GameData.FontScale";
        private const long IntervalMs = 250;

        // 倍率を掛ける前の大きさ。要素が消えたら一緒に消えるよう、弱い参照で持つ
        private readonly ConditionalWeakTable<VisualElement, StrongBox<float>> _baseSizes = new();
        private readonly VisualElement _root;

        public float Scale { get; private set; }

        public GameDataFontScaler(VisualElement root)
        {
            _root = root;
            Scale = Mathf.Clamp(EditorPrefs.GetFloat(PrefsKey, 1f), Min, Max);
            root.schedule.Execute(Apply).Every(IntervalMs);
        }

        public void SetScale(float scale)
        {
            Scale = Mathf.Clamp(scale, Min, Max);
            EditorPrefs.SetFloat(PrefsKey, Scale);
            Apply();
        }

        private void Apply()
        {
            _root.Query<TextElement>().ForEach(ApplyFont);
            _root.Query<BaseVerticalCollectionView>().ForEach(ApplyRowHeight);
        }

        private void ApplyFont(TextElement element)
        {
            float baseSize = BaseOf(element, element.resolvedStyle.fontSize);
            if (baseSize <= 0f) return;
            float target = Mathf.Round(baseSize * Scale);
            if (Mathf.Approximately(element.resolvedStyle.fontSize, target)) return;
            element.style.fontSize = target;
        }

        private void ApplyRowHeight(BaseVerticalCollectionView list)
        {
            float baseHeight = BaseOf(list, list.fixedItemHeight);
            if (baseHeight <= 0f) return;
            float target = Mathf.Round(baseHeight * Scale);
            if (!Mathf.Approximately(list.fixedItemHeight, target))
            {
                list.fixedItemHeight = target;
            }
        }

        private float BaseOf(VisualElement element, float current)
        {
            if (_baseSizes.TryGetValue(element, out StrongBox<float> stored)) return stored.Value;
            if (float.IsNaN(current) || current <= 0f) return 0f;
            _baseSizes.Add(element, new StrongBox<float>(current));
            return current;
        }
    }
}
