using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// ユニットの見た目の定義。表示の方式（コマ送り・Live2D など）ごとにサブクラスを作り、Create で IUnitVisual を組み立てる。
    /// 呼ぶ側はこの型と IUnitVisual しか知らない。Addressables に入れるので、ビルドに入るシーンや常駐のアセットから直接参照しない
    /// （両方に入って別物になる。AddressablesDuplicateTests）。
    /// </summary>
    [DataCategory("ユニットの見た目", 90)]
    public abstract class UnitVisualDefinition : GameDataAsset
    {
        // 対象の候補一覧・ログに使う
        public abstract Sprite Icon { get; }

        // parent の向き（左右反転）や揺れはそのまま引き継がれる
        public abstract IUnitVisual Create(RectTransform parent);
    }
}
