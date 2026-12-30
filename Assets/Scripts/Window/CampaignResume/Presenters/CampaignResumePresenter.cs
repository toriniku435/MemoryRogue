using System;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Window.CampaignResume.Views;

namespace ToriStudio.MemoryRogue.Window.CampaignResume.Presenters
{
    /// <summary>
    /// 中断したラン（ストーリー・チャレンジ）の「再開 / 破棄 / キャンセル」を受け持つ Presenter。中断したところを見せ、選ばれたものを報告する。
    /// 破棄は取り消せないので、共通の確認ウインドウで一度確かめ、そこでやめたら3択に戻る。
    /// </summary>
    public sealed class CampaignResumePresenter : PresenterBase, IWindowPresenter<CampaignResumeShowData>
    {
        private readonly CampaignResumeDialogView _view;
        private readonly WindowHandler<ConfirmShowData> _confirm;
        private readonly Action<RunState> _onResume;
        private readonly Action<RunState> _onDiscard;
        private RunState _data;

        public bool IsOpen => _view.IsOpen;

        public CampaignResumePresenter(
            CampaignResumeDialogView view,
            WindowHandler<ConfirmShowData> confirm,
            Action<RunState> onResume,
            Action<RunState> onDiscard)
        {
            _view = view;
            _confirm = confirm;
            _onResume = onResume;
            _onDiscard = onDiscard;
        }

        protected override void OnInitialize()
        {
            _view.ResumeClicked.Subscribe(_ => HandleResume()).AddTo(Disposables);
            _view.DiscardClicked.Subscribe(_ => HandleDiscard()).AddTo(Disposables);
            _view.CancelRequested.Subscribe(_ => Close()).AddTo(Disposables);
            ApplyLabels();
        }

        protected override void OnLocaleChanged()
        {
            ApplyLabels();
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(CampaignResumeShowData showData)
        {
            var data = showData.SaveData;
            _data = data;
            ApplyLabels();
            _view.Open(Summary(data));
        }

        public void Close()
        {
            _view.Close();
        }

        private string Summary(RunState data)
        {
            // セーブの値が int の上限でもあふれないよう、+1 は long で
            long next = (long)data.Progress.CurrentStageIndex + 1;
            bool isChallenge = data.RunMode.IsChallenge;
            string layer = !isChallenge || data.StageCount > 0
                ? $"LAYER {next:00} / {data.StageCount:00}"
                : $"LAYER {next:00}";
            string challenge = isChallenge ? ChallengeTextHelper.GetName(data.RunMode.Challenge) + "   " : "";
            return $"{challenge}{layer}   TKN {data.Token.Tokens}   HP {data.Unit.MaxHp}   MEM {data.Unit.MaxMemory}";
        }

        private void ApplyLabels()
        {
            bool endless = _data != null && _data.RunMode.IsChallenge;
            _view.SetTexts(
                LocalizationHelper.GetUiText(endless ? UiTextKey.ChallengeResumeMessage : UiTextKey.CampaignResumeMessage),
                LocalizationHelper.GetUiText(UiTextKey.Resume),
                LocalizationHelper.GetUiText(UiTextKey.Discard),
                LocalizationHelper.GetUiText(UiTextKey.Cancel));
        }

        private void HandleResume()
        {
            _view.Close();
            _onResume.Invoke(_data);
        }

        private void HandleDiscard()
        {
            _view.Close();
            _confirm.Show(new ConfirmShowData(
                LocalizationHelper.GetUiText(_data.RunMode.IsChallenge ? UiTextKey.ChallengeDiscardConfirmMessage : UiTextKey.DiscardConfirmMessage),
                LocalizationHelper.GetUiText(_data.RunMode.IsChallenge ? UiTextKey.ChallengeDiscardConfirmDetail : UiTextKey.DiscardConfirmDetail),
                LocalizationHelper.GetUiText(UiTextKey.DiscardConfirmOk),
                LocalizationHelper.GetUiText(UiTextKey.Cancel),
                () => _onDiscard.Invoke(_data),
                () => _view.Open(Summary(_data))));
        }
    }
}
