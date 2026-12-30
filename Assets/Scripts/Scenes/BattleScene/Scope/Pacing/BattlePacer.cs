using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘の間合いを待つ。標準の長さ（ミリ秒）を、戦闘速度の設定で割って待つ。間を置くのは、ログと画面で何が起きたかを追えるようにするため。
    /// どこで待つかは司令塔（Scope の BattleFlow）が決める。
    /// </summary>
    public sealed class BattlePacer
    {
        private readonly Func<float> _getBattleSpeed;

        public BattlePacer(Func<float> getBattleSpeed)
        {
            _getBattleSpeed = getBattleSpeed;
        }

        public UniTask WaitAsync(BattlePause pause, CancellationToken ct)
        {
            float speed = _getBattleSpeed?.Invoke() ?? 1f;
            if (speed <= 0f)
            {
                speed = 1f;
            }
            return UniTask.Delay(Mathf.RoundToInt(BaseMsOf(pause) / speed), cancellationToken: ct);
        }

        private int BaseMsOf(BattlePause pause)
        {
            switch (pause)
            {
                // 自分の操作の結果なので敵より少し短い
                case BattlePause.PlayerCard: return 900;
                // 最後の1個の結果が見えないまま手札が消えないように
                case BattlePause.PlayerTurnEnd: return 700;
                case BattlePause.TurnSwitch: return 500;
                case BattlePause.EnemySwitch: return 400;
                case BattlePause.EnemyAction: return 1100;
                // 行動の結果と継続効果（ウイルスなど）が同じ瞬間に起きて、どちらが何をしたのか分からなくならないように
                case BattlePause.EnemyTurnEnd: return 700;
                case BattlePause.BattleEnd: return 1500;
                default: throw new ArgumentOutOfRangeException(nameof(pause), pause, null);
            }
        }
    }
}
