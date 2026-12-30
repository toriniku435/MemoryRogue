namespace ToriStudio.MemoryRogue.Foundation.MasterData
{
    /// <summary>
    /// ID で引けるマスターデータ（カード・敵）。ID はアセットの名前と同じで、セーブやシーン間の受け渡しはこれで持つ。
    /// </summary>
    public interface IMasterData
    {
        string Id { get; }
    }
}
