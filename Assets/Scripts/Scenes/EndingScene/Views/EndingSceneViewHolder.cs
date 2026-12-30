using System;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.EndingScene.Views
{
    [Serializable]
    /// <summary>
    /// エンディングのシーンに置いた View。
    /// </summary>
    public sealed class EndingSceneViewHolder : ViewHolderBase
    {
        [Header("Input")]
        [SerializeField] private ClickArea _tapArea;

        public ClickArea TapArea => _tapArea;
    }
}
