using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;

namespace Framework2DSample
{
    /// <summary>
    /// この画面が使うウインドウをまとめて作り、開く。片付けは基底がする
    /// </summary>
    public sealed class PlayWindowService : WindowServiceBase
    {
        private readonly ISceneNavigator _navigator;
        private WindowHandler<ResultShowData> _result;

        public PlayWindowService(IWindowHost windowHost, PlayViewHolder views, ISceneNavigator navigator)
            : base(windowHost, views.PopupParent)
        {
            _navigator = navigator;
        }

        protected override void CreateWindows()
        {
            _result = Create(new ResultWindowInitData(score => _navigator.LoadScene(new TitleSceneData(score))));
        }

        public void ShowResult(int score, bool isBest)
        {
            _result.Show(new ResultShowData(score, isBest));
        }
    }
}
