using ToriStudio.SaveFiles;

namespace ToriStudio.LocalData.SaveFiles
{
    /// <summary>
    /// 人が読めるテキストファイルのまましまう保存先（SaveFilesFacade の平文の側）。改ざんされても困らない設定（settings.json）に使う。
    /// </summary>
    public sealed class PlainFileSaveStore : ISaveStore
    {
        private readonly SaveFilesFacade _saveFiles;

        public PlainFileSaveStore(SaveFilesFacade saveFiles)
        {
            _saveFiles = saveFiles;
        }

        public bool TryRead(string name, out string text)
        {
            return _saveFiles.TryReadPlain(name, out text);
        }

        public void Write(string name, string text)
        {
            _saveFiles.WritePlain(name, text);
        }

        public void Delete(string name)
        {
            _saveFiles.Delete(name);
        }
    }
}
