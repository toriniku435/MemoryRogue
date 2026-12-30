using System.Collections.Generic;
using UnityEngine.UIElements;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Editor.GameData
{
    /// <summary>
    /// ステージの敵の顔ぶれ（強さの補正を掛けた HP）、勝ち負けの報酬、BGM、クリア後の会話を見せる。
    /// マップと同じく CreatePlan の結果を読むので、空欄の敵は落ちる。
    /// </summary>
    internal sealed class StageDataPanel : GameDataPanelExtension<StageData>
    {
        public override IReadOnlyList<string> ReplacedProperties { get; } = new[] { "_victoryCard" };

        protected override VisualElement CreatePanel(StageData stage, string locale)
        {
            StagePlan plan = stage.CreatePlan();
            var root = new VisualElement();
            root.Add(CreateEnemies(plan, locale));
            root.Add(CreateOutline(plan, locale));
            return root;
        }

        protected override VisualElement CreateFieldEditor(StageData stage, string propertyPath, string locale)
        {
            return CardSlotEditor.Create(stage, propertyPath, "勝利報酬のコマンド", locale);
        }

        private VisualElement CreateEnemies(StagePlan plan, string locale)
        {
            var section = GameDataPanelElements.Section($"敵（{plan.Enemies.Length}）");
            if (plan.Strength != EnemyStrength.None)
            {
                section.Add(GameDataPanelElements.Text($"強さの補正: HP {plan.Strength.HpPercent}% / 攻撃 +{plan.Strength.AttackBonus}"));
            }
            foreach (EnemyData enemy in plan.Enemies)
            {
                var row = new VisualElement();
                row.style.flexDirection = FlexDirection.Row;
                row.style.alignItems = Align.Center;
                row.style.marginBottom = 4f;
                if (enemy.Portrait != null)
                {
                    row.Add(GameDataPanelElements.Picture(enemy.Portrait, 40f));
                }
                string name = GameDataLocalizedText.Read(locale, EnemyTextHelper.NameTable, enemy.Id).Text;
                row.Add(GameDataPanelElements.Text($"{name}  HP {plan.Strength.ApplyToMaxHp(enemy.MaxHp)}"));
                section.Add(row);
            }
            return section;
        }

        private VisualElement CreateOutline(StagePlan plan, string locale)
        {
            var section = GameDataPanelElements.Section("報酬と演出");
            StageReward victory = plan.CreateReward(true);
            string card = victory.Card != null
                ? GameDataLocalizedText.Read(locale, CardTextHelper.NameTable, victory.Card.Id).Text
                : "なし";
            section.Add(GameDataPanelElements.Text($"勝ち: {victory.Tokens} TKN / コマンド {card}"));
            section.Add(GameDataPanelElements.Text($"負け: {plan.CreateReward(false).Tokens} TKN（バックアップブースト）"));
            section.Add(GameDataPanelElements.Text($"BGM: {plan.Bgm}"));
            section.Add(GameDataPanelElements.Text($"クリア後の会話: {(plan.ClearConversation != null ? plan.ClearConversation.name : "なし")}"));
            return section;
        }
    }
}
