using UnityEngine;
using VContainer.Unity;
using ToriStudio.ScreenSheets;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンのスコープの、データの型を知らない部分。受け持つのは寿命と登録だけで、親は根のスコープ（RootLifetimeScopeBase）。
    /// シーンへ入る手順は、コンテナが組み上がったあと SceneEnterSequence が自分で始める
    /// </summary>
    public abstract class SceneLifetimeScopeBase : LifetimeScope
    {
        [Tooltip("このシーンのシート。シーンが描くもの（BackCanvas / Canvas / PopupCanvas）はすべてこの子に置く")]
        [SerializeField] private ScreenSheet _screenSheet;

        protected ScreenSheet ScreenSheet => _screenSheet;

        protected override LifetimeScope FindParent()
        {
            return Find<RootLifetimeScopeBase>();
        }
    }
}
