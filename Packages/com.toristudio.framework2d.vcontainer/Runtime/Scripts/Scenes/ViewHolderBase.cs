using System;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// シーンの ViewHolder。Presenter が使う View の参照を Inspector で持つだけの、シリアライズできる純クラス。
    /// シーンのスコープ（SceneLifetimeScope）がフィールドとして持ち、コンテナに登録するので、スコープを置けば必ずある
    /// </summary>
    [Serializable]
    public abstract class ViewHolderBase
    {
    }
}
