using System;
using System.Collections.Generic;
using R3;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Statuses;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Features.Battle
{
    /// <summary>
    /// 戦闘に出ている敵1体分: アセット（Data）と、その1体の状態（Status）、次の行動の予定、独りで終えたターン数。
    /// 同じ EnemyData を複数体が共有できる（Status だけが1体ごと）。行動を決めるのは EnemyPartyModel。
    /// </summary>
    public sealed class BattleEnemy
    {
        public EnemyData Data { get; }
        public UnitStatusModel Status { get; }

        public bool IsDefeated => Status.CurrentHp == 0;

        // ほかの敵が生成するまで戦場にいない枠。戦闘の始めから倒れた状態で用意し、生成で戻す
        public bool IsReserve { get; }

        public int TurnsAlone { get; private set; }

        // プレイヤーの番の頭で決め、画面に予告する。停止などで実際に行う数が減っても予定そのものは変わらない
        private readonly ReactiveProperty<IReadOnlyList<CardData>> _plannedCards = new ReactiveProperty<IReadOnlyList<CardData>>(Array.Empty<CardData>());
        public ReadOnlyReactiveProperty<IReadOnlyList<CardData>> PlannedCards => _plannedCards;

        // 停止などで減った分は、予定の後ろから行わない。番・予告・シミュレータが同じ答えを見る
        public int AllowedActionCount
        {
            get
            {
                int planned = _plannedCards.CurrentValue.Count;
                return Math.Clamp(Status.StatusEffects.CalculateLimit(StatLimitType.ActionCount, planned), 0, planned);
            }
        }

        public BattleEnemy(EnemyData data, UnitStatusModel status, bool isReserve = false)
        {
            Data = data;
            Status = status;
            IsReserve = isReserve;
        }

        public void SetPlan(IReadOnlyList<CardData> cards)
        {
            _plannedCards.Value = cards ?? Array.Empty<CardData>();
        }

        public void CountTurnEnd(bool hasLivingAlly)
        {
            TurnsAlone = hasLivingAlly ? 0 : TurnsAlone + 1;
        }
    }
}
