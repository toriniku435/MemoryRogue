using VContainer;
using ToriStudio.ScreenSheets;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// どのシーンの Entry も基底（SceneEntryBase）へ渡すもの。スコープの基底が登録するので、シーンを足しても Entry のコンストラクタは1引数増えるだけで済む
    /// </summary>
    public sealed class SceneEntryContext
    {
        public ScreenSheet ScreenSheet { get; }

        public IObjectResolver Resolver { get; }

        public SceneEntryContext(ScreenSheet screenSheet, IObjectResolver resolver)
        {
            ScreenSheet = screenSheet;
            Resolver = resolver;
        }
    }
}
