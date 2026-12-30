using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// チュートリアルを見直すボタン。ViewHolder の中で Inspector から設定する。
    /// </summary>
    [Serializable]
    public sealed class MapTutorialViews
    {
        [SerializeField] private CommonButton _tutorialButton;
        [SerializeField] private CommonText _tutorialLabel;

        public CommonButton TutorialButton => _tutorialButton;
        public CommonText TutorialLabel => _tutorialLabel;
    }
}
