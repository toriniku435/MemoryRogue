using System;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Foundation.VisualMotion
{
    /// <summary>
    /// 文章を1文字ずつ出すときの、今何文字まで見せるか。文字を出すのは View。
    /// </summary>
    [Serializable]
    public sealed class TypewriterMotion
    {
        [SerializeField][Min(1f)] private float _charactersPerSecond = 40f;

        [NonSerialized] private float _visible;
        [NonSerialized] private int _total;

        public bool IsTyping => _visible < _total;

        public int VisibleCount => Mathf.FloorToInt(_visible);

        public void Start(int total)
        {
            _total = total;
            _visible = 0f;
        }

        public void Complete()
        {
            _visible = _total;
        }

        public void Tick(float deltaTime)
        {
            _visible = Mathf.Min(_total, _visible + _charactersPerSecond * deltaTime);
        }
    }
}
