using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.Foundation.GameData;

namespace ToriStudio.MemoryRogue.Features.Palette
{
    /// <summary>
    /// どの画面でも同じ意味で使う色（レアリティ、ランク、足りない条件、選んでいるタブ）。色は必ずここから取り、画面ごとに持たない。
    /// 1つの画面だけの色と、光らせ方（虹色への揺らぎや濃さ）は、その View や Motion が持つ。
    /// </summary>
    [CreateAssetMenu(fileName = "NewGamePalette", menuName = "Palette/GamePalette")]
    [DataCategory("共通の色", 96)]
    public sealed class GamePalette : GameDataAsset
    {
        [Header("レアリティ")]
        [SerializeField] private Color _normal = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _rare = new Color(1f, 0.18f, 0.77f, 1f);
        [SerializeField] private Color _epic = new Color(1f, 0.9f, 0f, 1f);

        [Header("ランク")]
        [SerializeField] private Color _rankE = new Color(0.54f, 0.58f, 0.66f, 1f);
        [SerializeField] private Color _rankD = new Color(0.61f, 0.71f, 0.79f, 1f);
        [SerializeField] private Color _rankC = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _rankB = new Color(0f, 0.94f, 1f, 1f);
        [SerializeField] private Color _rankA = new Color(1f, 0.18f, 0.77f, 1f);
        [SerializeField] private Color _rankS = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _rankSS = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _rankSSS = new Color(1f, 1f, 1f, 1f);

        [Header("状態")]
        // 払えない値段・コスト、上限と合わないデッキの枚数
        [SerializeField] private Color _unmet = new Color(1f, 0.18f, 0.77f, 1f);
        [SerializeField] private Color _selectedTab = new Color(1f, 0.9f, 0f, 1f);
        [SerializeField] private Color _unselectedTab = new Color(0.55f, 0.62f, 0.72f, 1f);

        public Color Unmet => _unmet;

        public Color GetTabColor(bool isSelected)
        {
            return isSelected ? _selectedTab : _unselectedTab;
        }

        public Color GetColor(CardRarity rarity)
        {
            return rarity switch
            {
                CardRarity.Rare => _rare,
                CardRarity.Epic => _epic,
                _ => _normal,
            };
        }

        public Color GetColor(CampaignRank rank)
        {
            return rank switch
            {
                CampaignRank.D => _rankD,
                CampaignRank.C => _rankC,
                CampaignRank.B => _rankB,
                CampaignRank.A => _rankA,
                CampaignRank.S => _rankS,
                CampaignRank.SS => _rankSS,
                CampaignRank.SSS => _rankSSS,
                _ => _rankE,
            };
        }
    }
}
