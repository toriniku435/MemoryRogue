using System;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.Tutorials;
using ToriStudio.MemoryRogue.Common.Localization;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials
{
    /// <summary>
    /// チュートリアルの文言を TutorialText テーブルと UIText から引く。言語の切り替えは PresenterBase が受け、Changed で知らせる。
    /// 起動で一度作られ、ゲームの間ずっと生きる。
    /// </summary>
    public sealed class GameTutorialTextSource : PresenterBase, ITutorialTextSource
    {
        public const string TextTable = "TutorialText";

        public event Action Changed;

        public string SkipLabel => LocalizationHelper.GetUiText(UiTextKey.TutorialSkip);

        public string NextHint => LocalizationHelper.GetUiText(UiTextKey.TutorialNext);

        protected override void OnInitialize()
        {
        }

        protected override void OnLocaleChanged()
        {
            Changed?.Invoke();
        }

        public string GetStepText(TutorialStep step) =>
            LocalizationHelper.GetLocalizedString(TextTable, step.TextKey);
    }
}
