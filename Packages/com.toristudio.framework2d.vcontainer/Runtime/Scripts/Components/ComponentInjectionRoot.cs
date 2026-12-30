using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 画面1枚の根（シーンのシート・ウインドウ・常駐の部品の根）に付け、その下のコンポーネントへ注入したコンテナを覚えておく。
    /// 実行中に生成したもの（ManagedComponentInitializeHelper.Instantiate）は、親をたどってここから注入を受ける
    /// </summary>
    public sealed class ComponentInjectionRoot : ComponentBase
    {
        private IObjectResolver _resolver;

        // Managed の準備（InitializeUnder）より前に呼ぶ
        public static void Attach(GameObject root, IObjectResolver resolver)
        {
            if (!root.TryGetComponent<ComponentInjectionRoot>(out var injectionRoot))
            {
                injectionRoot = root.AddComponent<ComponentInjectionRoot>();
            }
            injectionRoot._resolver = resolver;
            resolver.InjectGameObject(root);
        }

        // 根が無ければ（テストなど）何もしない
        public static void InjectCreated(GameObject created)
        {
            var injectionRoot = created.GetComponentInParent<ComponentInjectionRoot>(true);
            if (injectionRoot == null || injectionRoot._resolver == null) return;
            injectionRoot._resolver.InjectGameObject(created);
        }
    }
}
