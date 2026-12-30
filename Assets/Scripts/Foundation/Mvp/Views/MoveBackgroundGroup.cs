using UnityEngine;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// 子にある MoveBackground の速度へまとめて掛ける倍率。レイヤーごとの速度の比はそのままに、全体の速さだけを変える。
    /// 毎フレーム読まれるので、Play 中に Inspector で動かしてもすぐ効く。
    /// </summary>
    public sealed class MoveBackgroundGroup : ComponentBase
    {
        [SerializeField][Min(0f)] private float _speedMultiplier = 1f;

        public float SpeedMultiplier => _speedMultiplier;
    }
}
