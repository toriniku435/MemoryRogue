using System;
using System.Collections.Generic;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Editor.BattleSimulation;

namespace ToriStudio.MemoryRogue.Editor.RunSimulation
{
    /// <summary>
    /// ストーリー1回分。ファーストビルドから始め、買い物とデッキの組み直しをはさみながら、踏破するか諦めるまで1戦ずつ進める。
    /// ランの決まりは本編の RunStateUseCase、戦闘は BattleSimulationRunner に任せ、ここが決めるのはその間に何をするかだけ。
    /// </summary>
    internal sealed class RunSimulationTrial
    {
        private readonly RunSimulationCondition _condition;
        private readonly BattleSimulationRunner _battleRunner;
        private readonly int _seed;
        private readonly Random _random;
        private readonly RunState _run = new RunState();
        private readonly RunRuleModel _rule;
        private readonly RunStateUseCase _stateUseCase;
        private readonly RunSpender _spender;
        private readonly List<int> _defeatCounts = new List<int> { 0 };

        private int _builtCardCount;

        // 終わるまで null
        public RunSimulationResult Result { get; private set; }

        public RunSimulationTrial(RunSimulationCondition condition, BattleSimulationRunner battleRunner, int seed)
        {
            _condition = condition;
            _battleRunner = battleRunner;
            _seed = seed;
            _random = new Random(seed);
            _run.RunMode.StartCampaign();
            _run.Progress.Reset(condition.EpisodeIndex);
            _rule = RunRuleFactory.Create(_run, condition.Balance, null);
            _stateUseCase = new RunStateUseCase(_run, condition.Balance, _rule, _random);
            _stateUseCase.InitializeDeckIfNeeded();
            _stateUseCase.InitializeTokensAndUnitIfNeeded();
            _spender = new RunSpender(condition, _run, _stateUseCase, _random);
        }

        public void PlayNextBattle()
        {
            if (Result != null) return;

            bool hasLostHere = _defeatCounts[_defeatCounts.Count - 1] > 0;
            if (!_condition.SpendsOnlyAfterDefeat || hasLostHere)
            {
                _spender.Spend();
            }
            RebuildDeckIfNeeded();

            var outcome = _stateUseCase.ApplyBattleResult(Fight(_rule.GetStage(_run.Progress.CurrentStageIndex)));
            if (outcome.CompletedNow)
            {
                Finish(isCleared: true);
                return;
            }
            // 進んだときだけ、前にいたステージが入っている
            if (outcome.ArrivedFromIndex.HasValue)
            {
                _defeatCounts.Add(0);
                return;
            }

            int defeatCount = ++_defeatCounts[_defeatCounts.Count - 1];
            if (defeatCount >= _condition.MaxDefeatsPerStage)
            {
                Finish(isCleared: false);
            }
        }

        private void RebuildDeckIfNeeded()
        {
            var owned = _run.Deck.OwnedCards;
            if (owned.Length == _builtCardCount) return;

            _builtCardCount = owned.Length;
            _stateUseCase.ApplyDeckSaved(new[] { AutoDeckBuilder.Build(owned, _condition.CreateDeckRule()) }, 0);
        }

        // 決着がつかなかった戦闘は負けにする
        private BattleResult Fight(StagePlan stage)
        {
            var result = _battleRunner.RunOne(
                new BattleSimulationCondition(
                    _run.Deck.Deck,
                    stage.Enemies,
                    stage.Strength,
                    _run.Unit.MaxHp,
                    _run.Unit.MaxMemory,
                    _run.Token.Tokens,
                    trialCount: 1,
                    baseSeed: 0),
                _random.Next());
            return new BattleResult(
                result.Outcome == BattleSimulationOutcome.Victory,
                result.TokenBonusPercent,
                result.TokensSpent);
        }

        private void Finish(bool isCleared)
        {
            Result = new RunSimulationResult(
                _seed,
                isCleared,
                _defeatCounts,
                _run.Unit.MaxHp,
                _run.Unit.MaxMemory,
                _stateUseCase.CalculateResult());
        }
    }
}
