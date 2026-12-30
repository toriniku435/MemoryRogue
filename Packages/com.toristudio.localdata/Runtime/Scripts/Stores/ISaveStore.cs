namespace ToriStudio.LocalData
{
    /// <summary>
    /// LocalDataFacade にセーブの方法を差し込む口。名前を付けた文字列をしまう・読む・消すだけで、中身は知らない。
    /// 失敗は例外にせず、ログに出して読めなかった・書けなかった扱いにする（次の節目でまた書く）。
    /// </summary>
    public interface ISaveStore
    {
        bool TryRead(string name, out string text);
        void Write(string name, string text);
        void Delete(string name);
    }
}
