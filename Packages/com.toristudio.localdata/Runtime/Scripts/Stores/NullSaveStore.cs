namespace ToriStudio.LocalData
{
    /// <summary>
    /// 何も読めず、何も書かない保存先。保存先を渡さなかったとき（EditMode のテスト）に使い、
    /// 起動前のコードが本物のセーブファイルを書き換えないようにする。
    /// </summary>
    public sealed class NullSaveStore : ISaveStore
    {
        public static readonly NullSaveStore Instance = new NullSaveStore();

        public bool TryRead(string name, out string text)
        {
            text = null;
            return false;
        }

        public void Write(string name, string text)
        {
        }

        public void Delete(string name)
        {
        }
    }
}
