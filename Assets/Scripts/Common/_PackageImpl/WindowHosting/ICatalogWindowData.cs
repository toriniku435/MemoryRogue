namespace ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting
{
    /// <summary>
    /// このゲームのウインドウの初期化データが持つ、WindowCatalog でプレハブを引くキー（CatalogWindowPrefabLoader が読む）。
    /// Id は定数を返すだけにすること（WindowCatalogTests がインスタンスを作らずに型から読み、プレハブの Initializer と突き合わせる）。
    /// </summary>
    public interface ICatalogWindowData
    {
        WindowId Id { get; }
    }
}
