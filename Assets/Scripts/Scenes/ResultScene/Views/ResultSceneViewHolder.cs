using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.ResultScene.Views
{
    [Serializable]
    /// <summary>
    /// リザルトのシーンに置いた View。
    /// </summary>
    public sealed class ResultSceneViewHolder : ViewHolderBase
    {
        [Header("Result")]
        [SerializeField] private ResultView _resultView;

        [Header("Labels")]
        [SerializeField] private CommonText _titleLabel;
        [SerializeField] private CommonText _tokenRowLabel;
        [SerializeField] private CommonText _backupRowLabel;
        [SerializeField] private CommonText _scoreLabel;
        [SerializeField] private CommonText _rankLabel;

        [Header("Buttons")]
        [SerializeField] private CommonButton _backToTitleButton;
        [SerializeField] private CommonText _backToTitleLabel;

        public ResultView ResultView => _resultView;
        public CommonText TitleLabel => _titleLabel;
        public CommonText TokenRowLabel => _tokenRowLabel;
        public CommonText BackupRowLabel => _backupRowLabel;
        public CommonText ScoreLabel => _scoreLabel;
        public CommonText RankLabel => _rankLabel;
        public CommonButton BackToTitleButton => _backToTitleButton;
        public CommonText BackToTitleLabel => _backToTitleLabel;
    }
}
