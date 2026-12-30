using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.Conversation;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// ランの状態の書き換え: 始まりの持ち物、勝敗の反映（報酬・進行・バックアップブースト・戦闘で払ったトークン）。
    /// </summary>
    public sealed class RunStateUseCaseTests
    {
        /// <summary>
        /// どの部屋も、勝てば 100 トークンとカード、負ければ 200 トークン。
        /// </summary>
        private sealed class TwoRoomRule : RunRuleModel
        {
            private readonly CardData _card;

            public override int? StageCount => 2;
            public override bool HasStory { get; }
            public override ConversationData OpeningConversation => null;

            public TwoRoomRule(CardData card, bool hasStory)
            {
                _card = card;
                HasStory = hasStory;
            }

            public override StagePlan GetStage(int stageIndex)
            {
                return stageIndex > 1 ? null : new StagePlan(
                    new EnemyData[0],
                    EnemyStrength.None,
                    new StageReward(true, 100, _card),
                    new StageReward(false, 200, null));
            }
        }

        private CardData _card;
        private RunState _run;

        [SetUp]
        public void SetUp()
        {
            _card = ScriptableObject.CreateInstance<CardData>();
            _run = new RunState();
            _run.Token.Initialize(500);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_card);
        }

        [Test]
        public void Victory_GivesTheRewardWithTheBonus_AndAdvances()
        {
            var outcome = Create().ApplyBattleResult(new BattleResult(true, tokenBonusPercent: 50, tokensSpent: 80));

            Assert.AreEqual(500 - 80 + 150, _run.Token.Tokens);
            Assert.AreEqual(1, _run.Progress.CurrentStageIndex);
            Assert.AreEqual(0, outcome.ArrivedFromIndex);
            Assert.IsFalse(outcome.CompletedNow);
            CollectionAssert.AreEqual(new[] { _card }, _run.Deck.OwnedCards);
        }

        [Test]
        public void Defeat_StaysAndCountsABackupBoost_WithoutTheBonus()
        {
            var outcome = Create().ApplyBattleResult(new BattleResult(false, tokenBonusPercent: 50, tokensSpent: 80));

            Assert.AreEqual(500 - 80 + 200, _run.Token.Tokens);
            Assert.AreEqual(0, _run.Progress.CurrentStageIndex);
            Assert.AreEqual(1, _run.Progress.BackupBoostCount);
            Assert.IsNull(outcome.ArrivedFromIndex);
        }

        [Test]
        public void LastVictory_CompletesWithoutAReward()
        {
            var useCase = Create();
            useCase.ApplyBattleResult(new BattleResult(true));
            int tokens = _run.Token.Tokens;

            var outcome = useCase.ApplyBattleResult(new BattleResult(true));

            Assert.IsTrue(outcome.CompletedNow);
            Assert.IsNull(outcome.Reward);
            Assert.AreEqual(tokens, _run.Token.Tokens);
        }

        [Test]
        public void Defeat_InAModeThatEndsOnDefeat_CountsNoBackupBoost()
        {
            Create(hasStory: false).ApplyBattleResult(new BattleResult(false));

            Assert.AreEqual(0, _run.Progress.BackupBoostCount);
        }

        [Test]
        public void NoResult_ChangesNothing()
        {
            Assert.AreSame(StageOutcome.None, Create().ApplyBattleResult(null));
            Assert.AreEqual(500, _run.Token.Tokens);
        }

        // 引き直しは起きず、同じシードなら同じファーストビルドになる
        [Test]
        public void FirstBuild_OpensOnlyOnce_AndFollowsTheSeed()
        {
            var balance = AssetDatabase.LoadAssetAtPath<RunBalance>("Assets/ScriptableObjects/RunBalance.asset");
            var other = new RunState();
            var useCase = new RunStateUseCase(_run, balance, new TwoRoomRule(_card, true), new System.Random(3));

            var opened = useCase.InitializeDeckIfNeeded();
            var same = new RunStateUseCase(other, balance, new TwoRoomRule(_card, true), new System.Random(3))
                .InitializeDeckIfNeeded();

            CollectionAssert.AreEqual(opened, same);
            Assert.IsEmpty(useCase.InitializeDeckIfNeeded());
            Assert.AreEqual(balance.CreateAutoDeckRule().DeckSize, _run.Deck.Deck.Length);
            Assert.AreEqual(balance.StartOwnedCards.Count(card => card != null) + opened.Length, _run.Deck.OwnedCards.Length);
        }

        [Test]
        public void CalculateResult_UsesTheTokensAndTheBackupBoosts()
        {
            var balance = AssetDatabase.LoadAssetAtPath<RunBalance>("Assets/ScriptableObjects/RunBalance.asset");
            _run.Progress.RecordBackupBoost();

            var result = new RunStateUseCase(_run, balance, new TwoRoomRule(_card, true), new System.Random(0))
                .CalculateResult();

            Assert.AreEqual(500, result.RemainingTokens);
            Assert.AreEqual(1, result.BackupBoostCount);
        }

        // 負けたらその階層まで、踏破したら最後の階層まで
        [Test]
        public void ReachedLayer_IsTheLastLayerWhenCleared()
        {
            _run.RunMode.StartChallenge(ChallengeType.Normal, layerCount: 30, seed: 1);
            _run.Progress.Restore(11, 0);
            Assert.AreEqual(12, _run.ReachedLayer(isCleared: false));

            _run.Progress.Restore(30, 0);
            Assert.AreEqual(30, _run.ReachedLayer(isCleared: true));
        }

        private RunStateUseCase Create(bool hasStory = true)
        {
            return new RunStateUseCase(_run, null, new TwoRoomRule(_card, hasStory), new System.Random(0));
        }
    }
}
