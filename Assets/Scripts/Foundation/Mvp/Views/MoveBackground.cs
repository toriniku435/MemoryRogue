using UnityEngine;
using UnityEngine.Serialization;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Foundation.Views
{
    /// <summary>
    /// 背景の1枚を横に流し続け、x が _wrapX 以下になったら _resetX に戻す（2枚を並べて途切れなく流す）。
    /// 親に MoveBackgroundGroup があれば、その倍率を速度に掛ける。
    /// </summary>
    public sealed class MoveBackground : ManagedComponentBase
    {
        // ワールド座標。負なら左へ流れる
        [FormerlySerializedAs("speed")]
        [SerializeField] private float _speed;
        [FormerlySerializedAs("PontoDeDestino")]
        [SerializeField] private float _wrapX;
        [FormerlySerializedAs("PontoOriginal")]
        [SerializeField] private float _resetX;

        private MoveBackgroundGroup _group;

        protected override void OnInitialize()
        {
            _group = GetComponentInParent<MoveBackgroundGroup>(true);
        }

        protected override void OnUpdate()
        {
            float multiplier = _group != null ? _group.SpeedMultiplier : 1f;
            var position = transform.position;
            position.x += _speed * multiplier * Time.deltaTime;
            if (position.x <= _wrapX)
            {
                position.x = _resetX;
            }
            transform.position = position;
        }
    }
}
