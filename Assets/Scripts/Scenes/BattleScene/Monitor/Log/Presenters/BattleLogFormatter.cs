using System;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Monitor
{
    /// <summary>
    /// バトルログの記録を画面の1行にする。文章の型はローカライズテーブル（UIText の Log*）にあり、ここは穴を埋めるだけ。
    /// 名前とアイコンは記録に入った札（BattleLogUnit）から引くので、ユニットの並びは知らない（A・B… の見分けも札が持つ）
    /// </summary>
    public sealed class BattleLogFormatter
    {
        public BattleLogLine Format(BattleLogEntry entry)
        {
            var side = SideOf(entry.Actor);
            var icon = entry.Subject?.Icon;

            switch (entry.Kind)
            {
                case BattleLogKind.PlayerTurn:
                    return Header(string.Format(Ui(UiTextKey.LogPlayerTurn), entry.Amount));
                case BattleLogKind.EnemyTurn:
                    return Header(Ui(UiTextKey.LogEnemyTurn));
                case BattleLogKind.CardUsed:
                    string card = entry.Card != null ? CardTextHelper.GetName(entry.Card) : "?";
                    string text = entry.Target == null
                        ? string.Format(Ui(UiTextKey.LogCardUsed), NameOf(entry.Subject), card)
                        : string.Format(Ui(UiTextKey.LogCardUsedOn), NameOf(entry.Subject), card, NameOf(entry.Target));
                    return new BattleLogLine(text, side, 0, icon);
                case BattleLogKind.Stunned:
                    return new BattleLogLine(
                        string.Format(Ui(UiTextKey.LogStunned), NameOf(entry.Subject)),
                        side,
                        0,
                        icon);
                case BattleLogKind.Damage:
                    return Result(side, icon, UiTextKey.LogDamage, NameOf(entry.Subject), entry.Amount);
                case BattleLogKind.Heal:
                    return Result(side, icon, UiTextKey.LogHeal, NameOf(entry.Subject), entry.Amount);
                case BattleLogKind.DamageOverTime:
                    return entry.Effect != null
                        ? Result(
                            side,
                            icon,
                            UiTextKey.LogDamageFrom,
                            NameOf(entry.Subject),
                            entry.Amount,
                            EffectName(entry))
                        : Result(side, icon, UiTextKey.LogDamageOverTime, NameOf(entry.Subject), entry.Amount);
                case BattleLogKind.HealOverTime:
                    return entry.Effect != null
                        ? Result(
                            side,
                            icon,
                            UiTextKey.LogHealFrom,
                            NameOf(entry.Subject),
                            entry.Amount,
                            EffectName(entry))
                        : Result(side, icon, UiTextKey.LogHealOverTime, NameOf(entry.Subject), entry.Amount);
                case BattleLogKind.StatusGained:
                    return Result(
                        side,
                        icon,
                        UiTextKey.LogStatusGained,
                        NameOf(entry.Subject),
                        EffectName(entry),
                        entry.Amount);
                case BattleLogKind.StatusChanged:
                    string signed = entry.Amount > 0 ? $"+{entry.Amount}" : entry.Amount.ToString();
                    return Result(
                        side,
                        icon,
                        UiTextKey.LogStatusChanged,
                        NameOf(entry.Subject),
                        EffectName(entry),
                        signed);
                case BattleLogKind.StatusRemoved:
                    return Result(side, icon, UiTextKey.LogStatusRemoved, NameOf(entry.Subject), EffectName(entry));
                case BattleLogKind.Defeated:
                    return Result(side, icon, UiTextKey.LogDefeated, NameOf(entry.Subject));
                case BattleLogKind.CardPurged:
                    return Result(
                        side,
                        icon,
                        UiTextKey.LogCardPurged,
                        entry.Card != null ? CardTextHelper.GetName(entry.Card) : "?");
                case BattleLogKind.CardReturned:
                    return Result(
                        side,
                        icon,
                        UiTextKey.LogCardReturned,
                        entry.Card != null ? CardTextHelper.GetName(entry.Card) : "?");
                case BattleLogKind.DeckExhausted:
                    return Header(Ui(UiTextKey.LogDeckExhausted));
                case BattleLogKind.StatusDetail:
                    string detail = entry.Effect != null
                        ? string.Format(
                            StatusEffectTextHelper.GetLogDetail(entry.Effect),
                            entry.Amount,
                            entry.EffectAmount)
                        : "";
                    return new BattleLogLine(detail, side, 2, null);
                default:
                    throw new ArgumentOutOfRangeException(nameof(entry), entry.Kind, "表示の仕方が決まっていないログの種類です");
            }
        }

        private BattleLogLine Header(string text)
        {
            return new BattleLogLine(text, BattleLogSide.Neutral, 0, null);
        }

        private BattleLogLine Result(BattleLogSide side, Sprite icon, UiTextKey key, params object[] args)
        {
            return new BattleLogLine(string.Format(Ui(key), args), side, 1, icon);
        }

        private BattleLogSide SideOf(BattleLogUnit unit)
        {
            if (unit == null) return BattleLogSide.Neutral;
            return unit.IsPlayer ? BattleLogSide.Player : BattleLogSide.Enemy;
        }

        private string NameOf(BattleLogUnit unit)
        {
            if (unit == null) return "?";
            if (unit.IsPlayer) return Ui(UiTextKey.LogYou);
            if (unit.Enemy == null) return "?";
            return EnemyTextHelper.GetName(unit.Enemy) + unit.Suffix;
        }

        private string EffectName(BattleLogEntry entry)
        {
            return entry.Effect != null ? StatusEffectTextHelper.GetName(entry.Effect) : "?";
        }

        private string Ui(UiTextKey key)
        {
            return LocalizationHelper.GetUiText(key);
        }
    }
}
