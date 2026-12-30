using System;
using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 自動の遊び手から見た効果1つの中身。数値は説明文に差し込む値（AddDescriptionValues）から読むので、アセットの調整がそのまま入る。
    /// ここに無い種類の効果は何もしないものとして扱われ、使われない。新しい効果を足したら、ここと AutoPlayState に足す。
    /// </summary>
    internal sealed class EffectProfile
    {
        private const float MemoryValue = 3f;

        // 確率の攻撃は期待値
        public int Damage { get; }
        public int DamagePerPurge { get; }
        public int DamagePerHandCard { get; }
        public int FlushDamage { get; }
        public int FlushBonus { get; }
        // 相手のHPが最大の半分以下なら FinishBonus が乗る
        public int FinishDamage { get; }
        public int FinishBonus { get; }
        public int DefeatDamage { get; }
        public int DamagePerDefeat { get; }
        public int DamagePercent { get; }
        public bool HitsAll { get; }
        public bool IsPiercing { get; }
        public bool IsBlockStrike { get; }
        public bool IsBlockBreak { get; }
        public bool IsFormat { get; }
        public bool IsLoopback { get; }
        public int Block { get; }
        public int BlockPerPurge { get; }
        public int BlockPercent { get; }
        public int Heal { get; }
        public int HealPerPurge { get; }
        public int HpCost { get; }
        public int Poison { get; }
        public int Worm { get; }
        public int AllPoison { get; }
        public int Regeneration { get; }
        public int Strength { get; }
        public int StunTurns { get; }
        public int ReversalTurns { get; }
        public int PanicTurns { get; }
        public int EnemyHeal { get; }
        public int ChainStep { get; }
        // マルチスレッド以外は 0
        public int Repeat { get; }
        // 次のターン以降のメモリーや手札が増減する分の、おおよその値打ち
        public float FutureValue { get; }

        public bool OnlyDefends { get; }
        public bool IsOrderSensitive { get; }

        public EffectProfile(ICardEffect effect)
        {
            var values = new Dictionary<string, object>();
            effect.AddDescriptionValues(values);
            int Value(string name) => values.TryGetValue(name, out object value) ? Convert.ToInt32(value) : 0;

            Damage = Value("damage") + Value("chanceDamage") * Value("chancePercent") / 100;
            DamagePerPurge = Value("damagePerPurge");
            DamagePerHandCard = Value("damagePerHandCard");
            FlushDamage = Value("flushDamage");
            FlushBonus = Value("flushBonus");
            FinishDamage = Value("finishDamage");
            FinishBonus = Value("finishBonus");
            DefeatDamage = Value("forensicsDamage");
            DamagePerDefeat = Value("forensicsPerDefeat");
            DamagePercent = Value("damagePercent");
            HitsAll = effect.TargetsAllOpponents;
            IsPiercing = effect is PiercingAttackCardEffect;
            IsBlockStrike = effect is BlockStrikeCardEffect;
            IsBlockBreak = effect is BlockBreakCardEffect;
            IsFormat = effect is FormatCardEffect;
            IsLoopback = effect is LoopbackCardEffect;
            Block = Value("block");
            BlockPerPurge = Value("blockPerPurge");
            BlockPercent = Value("blockPercent");
            Heal = Value("heal");
            HealPerPurge = Value("healPerPurge");
            HpCost = Value("hpCost");
            Poison = Value("poison");
            Worm = Value("worm");
            AllPoison = Value("allPoison");
            Regeneration = Value("regeneration");
            Strength = Value("strength");
            StunTurns = Value("stunTurns");
            ReversalTurns = Value("reversalTurns");
            PanicTurns = Value("panicTurns");
            EnemyHeal = Value("enemyHeal");
            ChainStep = Value("chainStep");
            Repeat = Value("repeat");
            FutureValue = Value("memoryTurns") * Value("memoryAmount") * MemoryValue
                + Value("handUpTurns") * Value("handUpAmount") * MemoryValue
                - Value("handDownTurns") * Value("handDownAmount") * MemoryValue
                // 次のターンは丸ごと動けない
                - Value("lockTurns") * MemoryValue * 10
                + Value("glitchTurns") * Value("glitchPercent") / 10f;
            OnlyDefends = effect is BasicBlockCardEffect || effect is BasicHealCardEffect || effect is BasicRegenerationCardEffect;
            IsOrderSensitive = Repeat > 0 || IsLoopback || IsFormat || IsBlockStrike || HpCost > 0 || PanicTurns > 0
                || DamagePercent > 0 || BlockPercent > 0;
        }
    }

    /// <summary>
    /// 自動の遊び手から見たカード1種類の中身。
    /// </summary>
    internal sealed class CardProfile
    {
        public CardData Card { get; }
        public EffectProfile[] Effects { get; }
        public int Cost { get; }
        public int TokenCost { get; }
        public int PurgeCapacity { get; }
        public bool PurgeOnUse { get; }
        public bool RepeatsPrevious { get; }

        // 自分を守る・治すだけのカード。隣り合う順番を入れ替えても結果が変わらないので、片方の順だけ試せばよい
        public bool OnlyDefends { get; }

        // 直前・直後のカードとの順番で結果が変わる
        public bool IsOrderSensitive { get; }

        public CardProfile(CardData card)
        {
            Card = card;
            Effects = card.Effects.Where(effect => effect != null).Select(effect => new EffectProfile(effect)).ToArray();
            Cost = card.Cost;
            TokenCost = card.TokenCost;
            PurgeCapacity = card.HandPurgeCount;
            PurgeOnUse = card.PurgeOnUse;
            RepeatsPrevious = card.RepeatsPrevious;
            OnlyDefends = PurgeCapacity == 0 && !RepeatsPrevious && Effects.All(effect => effect.OnlyDefends);
            IsOrderSensitive = PurgeCapacity > 0 || RepeatsPrevious || Effects.Any(effect => effect.IsOrderSensitive);
        }
    }
}
