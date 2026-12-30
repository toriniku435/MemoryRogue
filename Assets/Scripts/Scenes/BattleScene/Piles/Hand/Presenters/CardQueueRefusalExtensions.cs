using System;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードを積めない理由を、画面に出す文言のキーに引き当てる。理由を足して対応を忘れると例外になる。
    /// </summary>
    public static class CardQueueRefusalExtensions
    {
        public static UiTextKey ToUiTextKey(this CardQueueRefusal refusal)
        {
            switch (refusal)
            {
                case CardQueueRefusal.QueueFull: return UiTextKey.CardQueueFull;
                case CardQueueRefusal.NotEnoughMemory: return UiTextKey.NotEnoughMemory;
                case CardQueueRefusal.NotEnoughTokens: return UiTextKey.NotEnoughTokens;
                case CardQueueRefusal.NoHandCardToPurge: return UiTextKey.NoHandCardToPurge;
                default: throw new ArgumentOutOfRangeException(nameof(refusal), refusal, null);
            }
        }
    }
}
