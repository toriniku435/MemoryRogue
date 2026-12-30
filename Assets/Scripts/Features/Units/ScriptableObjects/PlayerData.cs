using UnityEngine;
using UnityEngine.AddressableAssets;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// プレイヤーユニットの見た目（アイコンと動く見た目）。EnemyData のプレイヤー版。
    /// 最大HPやメモリーはランの値なので、ここには持たない（RunBalance と遷移データ）。
    /// </summary>
    [CreateAssetMenu(fileName = "PlayerData", menuName = "Units/PlayerData")]
    [DataCategory("プレイヤー", 15)]
    public class PlayerData : GameDataAsset
    {
        [SerializeField] private string _id;

        // 未設定ならシーンに置いてある絵がそのまま使われる
        [SerializeField] private Sprite _portrait;

        // 使う画面が AssetLoader で読む。未設定なら _portrait の1枚絵のまま
        [SerializeField] private AssetReferenceT<UnitVisualDefinition> _visual;

        public string Id => _id;
        public Sprite Portrait => _portrait;
        public AssetReferenceT<UnitVisualDefinition> Visual => _visual;

        public override void AddAssetReferences(AssetReferenceList list)
        {
            list.Add(_visual);
        }
    }
}
