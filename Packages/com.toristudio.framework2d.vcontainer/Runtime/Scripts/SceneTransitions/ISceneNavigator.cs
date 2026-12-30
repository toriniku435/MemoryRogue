using ToriStudio.SceneTransitions;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンを移る。シーンの UseCase / Presenter はこれだけを知り、遷移のパッケージ（SceneTransitionFacade）を直接は呼ばない。
    /// 行き先はデータが持つ（SceneTransitionData.Destination）
    /// </summary>
    public interface ISceneNavigator
    {
        void LoadScene(SceneTransitionData data);
    }
}
