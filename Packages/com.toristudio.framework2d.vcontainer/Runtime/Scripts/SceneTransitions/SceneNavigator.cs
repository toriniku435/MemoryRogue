using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// ISceneNavigator を遷移のパッケージにつなぐ。根のスコープに登録する
    /// </summary>
    public sealed class SceneNavigator : ISceneNavigator
    {
        private readonly SceneTransitionFacade _facade;

        public SceneNavigator(SceneTransitionFacade facade)
        {
            _facade = facade;
        }

        public void LoadScene(SceneTransitionData data)
        {
            _facade.LoadScene(data);
        }
    }
}
