namespace ToriStudio.MemoryRogue.Foundation.Message
{
    /// <summary>
    /// トースト表示の入口。View を知らない呼び出し側（UseCase など）から文字列1本で呼べるようにするだけ。
    /// </summary>
    public static class MessageUseCase
    {
        public static void ShowMessage(string message)
        {
            MessageToast.Show(message);
        }
    }
}
