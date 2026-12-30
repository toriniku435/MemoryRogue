namespace ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback
{
    /// <summary>
    /// BGM の種類。SoundLibrary がこの値ごとに曲を持つ（値の名前で保存している）。
    /// StageData._bgm や BattleStandaloneData._bgm は数値で保存しているので、値は末尾に足すこと。
    /// </summary>
    public enum BgmId
    {
        // BGM を止める
        None,
        [SoundUsage("タイトル画面")] Title,
        [SoundUsage("キャンペーンマップ")] Map,
        [SoundUsage("バトル")] Battle,
        [SoundUsage("ボスバトル")] BossBattle,
    }
}
