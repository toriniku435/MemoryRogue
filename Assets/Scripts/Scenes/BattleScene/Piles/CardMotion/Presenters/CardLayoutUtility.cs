using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// カードの並びの計算で共有する、座標の変換だけを持つ小道具
    /// </summary>
    internal static class CardLayoutUtility
    {
        // space の子はアンカー・ピボットとも中央である前提
        public static Vector2 ToChildAnchoredPosition(RectTransform space, Transform target)
        {
            Vector2 local = space.InverseTransformPoint(target.position);
            return local - space.rect.center;
        }
    }
}
