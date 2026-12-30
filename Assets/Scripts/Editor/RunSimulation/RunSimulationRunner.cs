using System.Collections.Generic;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// 条件どおりにストーリーを何度も通して遊ぶ。ウインドウからも、コマンドライン（run_script）からも、ここを呼ぶ。
    /// 1回のランは長いので、エディタを固めないよう Advance で1戦ずつ進められるようにしてある。
    /// </summary>
    public sealed class RunSimulationRunner
    {
        private readonly RunSimulationCondition _condition;
        private readonly BattleSimulationRunner _battleRunner = new BattleSimulationRunner(new OneTurnBattleAutoPlayer());
        private readonly List<RunSimulationResult> _results = new List<RunSimulationResult>();

        private RunSimulationTrial _trial;

        public IReadOnlyList<RunSimulationResult> Results => _results;
        public bool IsFinished => _results.Count >= _condition.TrialCount;

        public RunSimulationRunner(RunSimulationCondition condition)
        {
            _condition = condition;
        }

        public void Advance()
        {
            if (IsFinished) return;

            _trial ??= new RunSimulationTrial(
                _condition,
                _battleRunner,
                unchecked(_condition.BaseSeed + _results.Count));
            _trial.PlayNextBattle();
            if (_trial.Result == null) return;

            _results.Add(_trial.Result);
            _trial = null;
        }

        public IReadOnlyList<RunSimulationResult> RunAll()
        {
            while (!IsFinished)
            {
                Advance();
            }
            return _results;
        }
    }
}
