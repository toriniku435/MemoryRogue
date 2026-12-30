using UnityEngine;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// すべてのコンポーネントの根。これを直接継ぐのは、参照や目印を持つだけで振る舞いの無い物に限る（参照を持つだけの起動の部品、ComponentInjectionRoot など）。
    /// 毎フレーム動く物や準備の要る物は ManagedComponentBase を継ぐ。どのコンポーネントも Awake / Start / Update を書かない（ComponentHierarchyTests）
    /// </summary>
    public abstract class ComponentBase : MonoBehaviour
    {
    }
}
