using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.EndingScene.Views;

namespace ToriStudio.MemoryRogue.EndingScene.Presenters
{
    /// <summary>
    /// 仮のエンディング。画面のどこかが押されたら、受け取った成績を持ってリザルトへ進むだけ。
    /// ルートごとの中身ができたら、ここ（か、ルート別の View）で Route を見て出し分ける。
    /// </summary>
    public sealed class EndingPresenter : PresenterBase
    {
        private readonly EndingSceneViewHolder _viewHolder;
        private readonly EndingSceneTransitionData _data;
        private readonly ISceneNavigator _sceneNavigator;

        public EndingPresenter(
            EndingSceneViewHolder viewHolder,
            EndingSceneTransitionData data,
            ISceneNavigator sceneNavigator)
        {
            _viewHolder = viewHolder;
            _data = data;
            _sceneNavigator = sceneNavigator;
        }

        protected override void OnInitialize()
        {
            _viewHolder.TapArea.Clicked.Subscribe(_ => HandleTapped()).AddTo(Disposables);
        }

        // 仮の画面の文字（"Ending"）は飾りの英語で、ローカライズしていない
        protected override void OnLocaleChanged()
        {
        }

        private void HandleTapped()
        {
            _sceneNavigator.LoadScene(new ResultSceneTransitionData(_data.Result));
        }
    }
}
