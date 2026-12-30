using System;
using ToriStudio.MemoryRogue.Foundation.Localization;

namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// チャレンジの名前の文。データを持たない enum なので、専用のテーブルではなく UIText から引く。
    /// </summary>
    public static class ChallengeTextHelper
    {
        public static string GetName(ChallengeType challenge)
        {
            return LocalizationHelper.GetUiText(ToUiTextKey(challenge));
        }

        // 分岐を1箇所に閉じ込めてあるので、足し忘れれば例外で気付ける
        public static UiTextKey ToUiTextKey(ChallengeType challenge)
        {
            switch (challenge)
            {
                case ChallengeType.Normal: return UiTextKey.ChallengeNormal;
                case ChallengeType.Hard: return UiTextKey.ChallengeHard;
                case ChallengeType.Master: return UiTextKey.ChallengeMaster;
                case ChallengeType.Endless: return UiTextKey.Endless;
                default: throw new ArgumentOutOfRangeException(
                    nameof(challenge),
                    challenge,
                    "対応するUIテキストのキーがありません");
            }
        }
    }
}
