using System;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// GameDataAsset を継げない型（パッケージの ScriptableObject）をデータ編集ウインドウに並べる口。
    /// 実装すると TypeCache で見つかる。引数なしのコンストラクタが要る。
    /// </summary>
    public interface IGameDataCategoryProvider
    {
        string Label { get; }

        int Order { get; }

        Type AssetType { get; }
    }
}
