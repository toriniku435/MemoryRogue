using System;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Foundation.Conversation;
using ToriStudio.MemoryRogue.Foundation.Localization;
using ToriStudio.MemoryRogue.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Window.Conversation.Models;
using ToriStudio.MemoryRogue.Window.Conversation.Views;

namespace ToriStudio.MemoryRogue.Window.Conversation.Presenters
{
    /// <summary>
    /// 会話を流す Presenter。1行ずつ出し、読み終えたら onFinished を呼ぶ。後ろのぼかしが一度抜けないよう、
    /// 先に onFinished（次のウインドウを開く）を呼んでから自分を閉じる。
    /// </summary>
    public sealed class ConversationPresenter : PresenterBase, IWindowPresenter<ConversationShowData>
    {
        private readonly ConversationWindowView _view;
        private ConversationData _data;
        private ConversationRunner _runner;
        private Action _onFinished;

        public bool IsOpen => _view.IsOpen;

        public ConversationPresenter(ConversationWindowView view)
        {
            _view = view;
        }

        protected override void OnInitialize()
        {
            _view.AdvanceRequested.Subscribe(_ => HandleAdvance()).AddTo(Disposables);
            ApplyTexts();
        }

        protected override void OnLocaleChanged()
        {
            ApplyTexts();
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        // 読み終えたときのコールバックは呼ばない
        public void Close()
        {
            _runner = null;
            _onFinished = null;
            _view.Close();
        }

        // 流す行が無ければ、すぐに onFinished を呼ぶ
        public void Open(ConversationShowData request)
        {
            var data = request.Data;
            var onFinished = request.OnFinished;
            if (data == null || !data.HasLines)
            {
                onFinished?.Invoke();
                return;
            }

            _data = data;
            _runner = new ConversationRunner(data.Lines.Count);
            _onFinished = onFinished;
            // 閉じている間は台詞の文字数を数えられないので、開いてから出す
            _view.Open();
            ShowCurrentLine();
        }

        private void ApplyTexts()
        {
            _view.SetHint(LocalizationHelper.GetUiText(UiTextKey.TutorialNext));
        }

        private void HandleAdvance()
        {
            if (_runner == null) return;
            if (_runner.Next())
            {
                ShowCurrentLine();
                return;
            }

            var callback = _onFinished;
            _onFinished = null;
            _runner = null;
            callback?.Invoke();
            _view.Close();
        }

        private void ShowCurrentLine()
        {
            var line = _data.Lines[_runner.Index];
            _view.ShowLine(line?.Speaker, line?.Text);
        }
    }
}
