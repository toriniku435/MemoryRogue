namespace ToriStudio.MemoryRogue.TitleScene
{
    /// <summary>
    /// タイトルから選べるモード。ボタン1つにつき1つ。
    /// 並び順は画面の並び順ではなく、どのボタンがどのモードかは Inspector で決める。
    /// </summary>
    public enum GameMode
    {
        Campaign,
        // 値は以前のエンドレスのまま
        Challenge,
        Collection,
        Options,
    }
}
