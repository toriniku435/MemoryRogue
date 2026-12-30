using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;

namespace Framework2DSample
{
    /// <summary>
    /// 結果を見せ、ボタンが押されたら初期化データの関数へ返す
    /// </summary>
    public sealed class ResultWindowPresenter : PresenterBase, IWindowPresenter<ResultShowData>
    {
        private readonly ResultWindowView _view;
        private readonly ResultWindowInitData _data;
        private int _score;

        public bool IsOpen => _view.IsOpen;

        public ResultWindowPresenter(ResultWindowView view, ResultWindowInitData data)
        {
            _view = view;
            _data = data;
        }

        protected override void OnInitialize()
        {
            _view.BackButton.Clicked += HandleBackClicked;
        }

        protected override void OnDispose()
        {
            _view.BackButton.Clicked -= HandleBackClicked;
        }

        protected override void OnLocaleChanged()
        {
        }

        public void Open(ResultShowData data)
        {
            _score = data.Score;
            _view.Show(data.Score, data.IsBest);
        }

        public void Close()
        {
            _view.Hide();
        }

        public void HideImmediate()
        {
            _view.Hide();
        }

        private void HandleBackClicked()
        {
            _data.OnBackToTitle.Invoke(_score);
        }
    }
}
