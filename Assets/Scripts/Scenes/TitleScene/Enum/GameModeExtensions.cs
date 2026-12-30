using System;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.TitleScene
{
    /// <summary>
    /// モードからボタンのラベル（UiTextKey）を引く。対応を書き忘れたモードは例外にして、空のラベルで黙って出ないようにする。
    /// </summary>
    public static class GameModeExtensions
    {
        public static UiTextKey ToUiTextKey(this GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Campaign: return UiTextKey.Campaign;
                case GameMode.Challenge: return UiTextKey.Challenge;
                case GameMode.Collection: return UiTextKey.Collection;
                case GameMode.Options: return UiTextKey.Options;
                default: throw new ArgumentOutOfRangeException(nameof(mode), mode, "対応するUIテキストのキーがありません");
            }
        }
    }
}
