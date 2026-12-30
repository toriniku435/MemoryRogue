using System.Collections.Generic;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.TitleScene.ScriptableObjects
{
    /// <summary>
    /// エネミーコレクションに並べる敵（並べた順に上から）。遊ぶ中で出会わない敵（チュートリアルの練習用など）は入れない。
    /// </summary>
    [CreateAssetMenu(fileName = "EnemyCollection", menuName = "Collection/EnemyCollectionData")]
    [DataCategory("コレクション", 100)]
    public sealed class EnemyCollectionData : GameDataAsset
    {
        [SerializeField] private EnemyData[] _enemies = new EnemyData[0];

        public IReadOnlyList<EnemyData> Enemies
        {
            get
            {
                var enemies = new List<EnemyData>();
                foreach (var enemy in _enemies ?? new EnemyData[0])
                {
                    if (enemy != null && !enemies.Contains(enemy))
                    {
                        enemies.Add(enemy);
                    }
                }
                return enemies;
            }
        }
    }
}
