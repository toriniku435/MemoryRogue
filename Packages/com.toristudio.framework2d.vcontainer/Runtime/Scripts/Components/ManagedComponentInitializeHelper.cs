using UnityEngine;
using VContainer;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// root の下にある Managed のコンポーネントを、無効なものも含めてまとめて準備する（子が先、親が後）。
    /// 画面1枚（ScreenSheet の根）は InjectAndInitializeUnder で注入と準備を続けて行う（シーンの Entry の基底と、ウインドウを生成した直後）。部品を順に準備する起動は分けて呼ぶ。
    /// 注入（ComponentInjectionRoot）は準備より先に済ませる: OnInitialize から注入されたもの（効果音など）を使えるように
    /// 準備の順は決めていない。OnInitialize は自分の中で閉じ、他の View が準備済みであることに頼らない
    /// </summary>
    public static class ManagedComponentInitializeHelper
    {
        public static void InjectAndInitializeUnder(GameObject root, IObjectResolver resolver)
        {
            ComponentInjectionRoot.Attach(root, resolver);
            InitializeUnder(root.transform);
        }

        public static void InitializeUnder(Transform root)
        {
            var components = root.GetComponentsInChildren<ManagedComponentBase>(true);
            for (int i = components.Length - 1; i >= 0; i--)
            {
                components[i].Initialize();
            }
        }

        public static T Instantiate<T>(T prefab, Transform parent) where T : Component
        {
            var created = Object.Instantiate(prefab, parent);
            ComponentInjectionRoot.InjectCreated(created.gameObject);
            InitializeUnder(created.transform);
            return created;
        }
    }
}
