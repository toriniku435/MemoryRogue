namespace ToriStudio.MemoryRogue.Features.Statuses
{
    /// <summary>
    /// HP変動の種別（UnitStatusModel.ChangeHp / IStatusEffect.OnHpChange）。どの割り込みを通すかだけを表し、
    /// 増減方向は変動量の符号が持つ。HP変動の入口を増やすときは、ここに値を1つ足すだけでよい。
    /// </summary>
    public enum HpChangeType
    {
        TakeAttackDamage,

        // 毒にだけ効く効果を作れるよう、攻撃とは別
        TakePoisonDamage,

        Heal,

        // ブロックは TakeAttackDamage だけを相殺するので、別の種別にするだけで貫通になる
        TakePiercingDamage,

        // 攻撃ではないので、ブロックでも耐性でも減らない
        PayHp,

        // 今のHPぶんを減らす。即死無効の効果だけがこれを打ち消す
        InstantKill,
    }
}
