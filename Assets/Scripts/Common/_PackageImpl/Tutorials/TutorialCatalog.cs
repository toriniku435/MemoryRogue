using UnityEngine;
using ToriStudio.MemoryRogue.Common.MasterData;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials
{
    /// <summary>
    /// ゲームに存在するすべてのチュートリアルの手順。手順を足したらここにも足す（MasterDataCatalogTests が漏れを見つける）。
    /// 練習の戦闘はシーンをまたいで手順を ID で受け取り、ここから引き直す。
    /// </summary>
    [CreateAssetMenu(fileName = "TutorialCatalog", menuName = "MasterData/TutorialCatalog")]
    public sealed class TutorialCatalog : MasterDataCatalog<TutorialSequence>
    {
    }
}
