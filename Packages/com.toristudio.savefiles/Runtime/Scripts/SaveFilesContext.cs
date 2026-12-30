namespace ToriStudio.SaveFiles
{
    /// <summary>
    /// SaveFilesFacade を作るのに要るもの（置き場所のフォルダと、暗号化に使う鍵）。ゲーム側が作って渡す。
    /// </summary>
    public sealed class SaveFilesContext
    {
        public string Directory { get; }
        public SaveCipher Cipher { get; }

        public SaveFilesContext(string directory, SaveCipher cipher)
        {
            Directory = directory;
            Cipher = cipher;
        }
    }
}
