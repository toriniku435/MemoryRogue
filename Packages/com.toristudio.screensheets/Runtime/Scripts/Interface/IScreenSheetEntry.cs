namespace ToriStudio.ScreenSheets
{
    /// <summary>
    /// ScreenSheetRegistry に積まれるもの。レジストリはこの形だけを知り、ScreenSheet の型には依存しない。
    /// </summary>
    internal interface IScreenSheetEntry
    {
        ScreenSheetOptions Options { get; }

        // 破棄された（シーンを抜けたなど）。積みから取り除かれる
        bool IsDestroyed { get; }

        // 番号が決まった・変わった・外れた（NoIndex）。配下をその番号のランタイムレイヤー（NoIndex ならテンプレート）へ書き換える
        void OnIndexChanged(int index);
    }
}
