using ToriStudio.SaveFiles;

namespace ToriStudio.LocalData.SaveFiles
{
    /// <summary>
    /// 暗号化したファイルとしてしまう保存先（SaveFilesFacade の暗号化の側）。進捗とクリア記録に使う。
    /// </summary>
    public sealed class CipherFileSaveStore : ISaveStore
    {
        private readonly SaveFilesFacade _saveFiles;

        public CipherFileSaveStore(SaveFilesFacade saveFiles)
        {
            _saveFiles = saveFiles;
        }

        public bool TryRead(string name, out string text)
        {
            return _saveFiles.TryReadEncrypted(name, out text);
        }

        public void Write(string name, string text)
        {
            _saveFiles.WriteEncrypted(name, text);
        }

        public void Delete(string name)
        {
            _saveFiles.Delete(name);
        }
    }
}
