using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;

namespace Framework2DSample
{
    /// <summary>
    /// 記録を表示し、はじめるボタンで次の画面へ送る。1回の長さは遷移データで渡す
    /// </summary>
    public sealed class TitlePresenter : PresenterBase
    {
        private const float RoundSeconds = 5f;

        private readonly TitleViewHolder _views;
        private readonly TitleSceneData _data;
        private readonly LocalDataFacade _localData;
        private readonly ISceneNavigator _navigator;

        public TitlePresenter(
            TitleViewHolder views,
            TitleSceneData data,
            LocalDataFacade localData,
            ISceneNavigator navigator)
        {
            _views = views;
            _data = data;
            _localData = localData;
            _navigator = navigator;
        }

        protected override void OnInitialize()
        {
            _views.BestText.text = $"BEST  {_localData.Get<BestScoreRepository>().Data.score}";
            _views.LastText.text = _data.LastScore.HasValue ? $"LAST  {_data.LastScore.Value}" : string.Empty;
            _views.StartButton.Clicked += HandleStartClicked;
        }

        protected override void OnDispose()
        {
            _views.StartButton.Clicked -= HandleStartClicked;
        }

        protected override void OnLocaleChanged()
        {
        }

        private void HandleStartClicked()
        {
            _navigator.LoadScene(new PlaySceneData(RoundSeconds));
        }
    }
}
