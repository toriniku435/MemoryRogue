using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.MemoryRogue.Features.Units
{
    /// <summary>
    /// 敵詳細ウインドウで見せる敵1種類ぶん。文字は EnemyDetailInfoBuilder が言語に合わせて組み立て済み。
    /// </summary>
    public sealed class EnemyDetailInfo
    {
        public Sprite Icon { get; }
        // null なら Icon の1枚絵
        public UnitVisualDefinition Visual { get; }
        public string Name { get; }
        public int Count { get; }
        public string Stats { get; }
        public string Trait { get; }
        // 無ければ空
        public string Immunities { get; }
        public IReadOnlyList<EnemyDetailCardInfo> Cards { get; }
        // 出会っていなければ、見た目は黒い影、文字は伏せたもの
        public bool IsDiscovered { get; }

        public EnemyDetailInfo(
            Sprite icon,
            UnitVisualDefinition visual,
            string name,
            int count,
            string stats,
            string trait,
            string immunities,
            IReadOnlyList<EnemyDetailCardInfo> cards,
            bool isDiscovered = true)
        {
            IsDiscovered = isDiscovered;
            Icon = icon;
            Visual = visual;
            Name = name;
            Count = count;
            Stats = stats;
            Trait = trait;
            Immunities = immunities;
            Cards = cards;
        }
    }

    /// <summary>
    /// 敵が使うカード1つぶん（絵・名前・効果の説明）。
    /// </summary>
    public sealed class EnemyDetailCardInfo
    {
        public Sprite Illustration { get; }
        public string Name { get; }
        public string Description { get; }

        public EnemyDetailCardInfo(Sprite illustration, string name, string description)
        {
            Illustration = illustration;
            Name = name;
            Description = description;
        }
    }
}
