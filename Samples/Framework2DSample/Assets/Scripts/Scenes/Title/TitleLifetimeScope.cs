using VContainer;
using ToriStudio.Framework2D.VContainer;

namespace Framework2DSample
{
    /// <summary>
    /// タイトルのスコープ。遷移データ・ViewHolder・Entry は基底が登録する
    /// </summary>
    public sealed class TitleLifetimeScope : SceneLifetimeScope<TitleSceneData, TitleEntry, TitleViewHolder>
    {
        protected override void ConfigureScene(IContainerBuilder builder)
        {
            builder.Register<TitlePresenter>(Lifetime.Scoped);
        }
    }
}
