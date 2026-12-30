using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// シーンに置いた目印（TutorialAnchor）の ID と、その目印。目印は OnEnable / OnDisable で自分で出入りする。
    /// 部品はコンテナから何も受け取れないので、ここだけは static にしている（実行時の動的な目印は TutorialService が持つ）。
    /// </summary>
    internal static class TutorialAnchorRegistry
    {
        private static readonly Dictionary<string, TutorialAnchor> Anchors = new Dictionary<string, TutorialAnchor>();

        public static void Register(TutorialAnchor anchor)
        {
            if (!string.IsNullOrEmpty(anchor.AnchorId))
            {
                Anchors[anchor.AnchorId] = anchor;
            }
        }

        public static void Unregister(TutorialAnchor anchor)
        {
            if (string.IsNullOrEmpty(anchor.AnchorId)) return;
            if (Anchors.TryGetValue(anchor.AnchorId, out var current) && current == anchor)
            {
                Anchors.Remove(anchor.AnchorId);
            }
        }

        public static RectTransform Find(string anchorId)
        {
            return Anchors.TryGetValue(anchorId, out var anchor) && anchor != null && anchor.isActiveAndEnabled
                ? (RectTransform)anchor.transform
                : null;
        }

        // ドメインリロードを切った状態で Play し直しても、前回の目印が残らないように
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            Anchors.Clear();
        }
    }
}
