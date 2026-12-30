using System;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// カードの効果をユニットに当てる。プレイヤーのカードは倒れた対象を狙い直して効果の種類ごとに呼び分け、敵のカードは生成を敵の並びに頼む。
    /// 札を取り出す・行き先へ送る・繰り返す回数は BattleCardExecuteUseCase の、いつ使うかは BattleProgress の仕事で、ここは1回分を当てるだけ。
    /// </summary>
    public sealed class CardEffectApplyUseCase
    {
        private readonly UnitStatusModel _player;
        private readonly BattleTargetResolver _targets;
        private readonly EnemyPartyModel _party;
        private readonly System.Random _random;

        // 敵のカードだけ。効果を当てる前に飛ぶ（プレイヤーのカードは QueuedCardRunner が知らせる）
        public event Action<UnitStatusModel, CardData, UnitStatusModel> OnEnemyCardExecuting;

        public CardEffectApplyUseCase(
            UnitStatusModel player,
            BattleTargetResolver targets,
            EnemyPartyModel party,
            System.Random random)
        {
            _player = player;
            _targets = targets;
            _party = party;
            _random = random;
        }

        // 実際に当てた相手を返す。リドゥはチェーンの段を繰り返さない（成立の数え方が崩れる）ので skipChainSteps を立てる
        public UnitStatusModel ApplyPlayerCard(
            CardData card,
            UnitStatusModel target,
            int handCount,
            int purgedCount,
            bool skipChainSteps)
        {
            var resolved = _targets.Resolve(target);
            var context = new CardExecutionContext(handCount, _targets.AllLivingUnits(resolved), _party.DefeatedCount);

            foreach (var effect in card.Effects)
            {
                if (effect == null) continue;
                if (skipChainSteps && effect is IChainCardEffect) continue;

                // 筋力などが1体ごとに効くよう1回ずつ当てる。先の効果で倒れた相手に当てないよう、効果ごとに聞き直す
                var opponents = effect.TargetsAllOpponents ? _targets.LivingOpponents : null;
                if (opponents != null)
                {
                    foreach (var opponent in opponents)
                    {
                        effect.Execute(_player, opponent);
                    }
                    continue;
                }

                if (effect is IHandPurgeCardEffect handPurge)
                {
                    handPurge.ExecuteWithPurged(_player, resolved, purgedCount);
                    continue;
                }

                if (effect is IExecutionContextCardEffect contextual)
                {
                    contextual.ExecuteWithContext(_player, resolved, context);
                    continue;
                }

                ExecuteOnTarget(effect, _player, resolved);
            }
            return resolved;
        }

        // 敵は手札・山札もスタミナも持たないので、カードもコストも消費しない
        public void ExecuteEnemyCard(CardData card, UnitStatusModel user, UnitStatusModel target)
        {
            OnEnemyCardExecuting?.Invoke(user, card, target);

            foreach (var effect in card.Effects)
            {
                // カードの効果は2体のユニットしか知らないので、生成は並びに頼む。戻せる枠が無ければ不発
                if (effect is SummonEnemyCardEffect summon)
                {
                    if (summon.Enemy != null)
                    {
                        _party.Summon(summon.Enemy);
                    }
                    continue;
                }
                ExecuteOnTarget(effect, user, target);
            }
        }

        // 確率の効果には、この戦闘の乱数を渡す
        private void ExecuteOnTarget(ICardEffect effect, UnitStatusModel user, UnitStatusModel target)
        {
            if (effect is IRandomCardEffect randomEffect)
            {
                randomEffect.ExecuteWithRandom(user, target, _random);
                return;
            }
            effect?.Execute(user, target);
        }
    }
}
