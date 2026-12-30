using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Run.Challenge
{
    /// <summary>
    /// タイトルの「チャレンジ」で選べるものと、その階層数（0 なら終わり無し）。並べた順が選択ウインドウのボタンの順。
    /// 敵の候補・強さの上乗せ・報酬はどのチャレンジも EndlessBalance を共用する。
    /// </summary>
    [CreateAssetMenu(fileName = "ChallengeCatalog", menuName = "Campaign/ChallengeCatalog")]
    [DataCategory("バランス", 80)]
    public sealed class ChallengeCatalog : GameDataAsset
    {
        [Serializable]
        /// <summary>チャレンジ1つと、その階層数。</summary>
        public sealed class Entry
        {
            [SerializeField] private ChallengeType _type;
            // 0 なら終わりが無い
            [SerializeField][Min(0)] private int _layerCount;

            public ChallengeType Type => _type;
            public int LayerCount => _layerCount;

            public Entry(ChallengeType type, int layerCount)
            {
                _type = type;
                _layerCount = layerCount;
            }
        }

        [SerializeField] private Entry[] _challenges =
        {
            new Entry(ChallengeType.Normal, 30),
            new Entry(ChallengeType.Hard, 60),
            new Entry(ChallengeType.Master, 100),
            new Entry(ChallengeType.Endless, 0),
        };

        // 空欄と同じ種類の2つ目は除く
        public IReadOnlyList<Entry> Challenges
        {
            get
            {
                var list = new List<Entry>();
                foreach (var entry in _challenges ?? new Entry[0])
                {
                    if (entry == null || list.Exists(e => e.Type == entry.Type)) continue;
                    list.Add(entry);
                }
                return list;
            }
        }

        // 無ければ 0
        public int LayerCountOf(ChallengeType type)
        {
            foreach (var entry in Challenges)
            {
                if (entry.Type == type) return entry.LayerCount;
            }
            return 0;
        }
    }
}
