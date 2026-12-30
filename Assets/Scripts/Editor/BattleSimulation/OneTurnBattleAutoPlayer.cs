using System.Collections.Generic;
using System.Linq;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 1ターンの中を読み切る遊び手。手札から積める並び（最大3枚、順番も区別）と狙う敵をすべて AutoPlayState で試し、敵の番を越えた後が一番良いものを積む。
    /// 次のターン以降は読まない（続く効果をおおよその点で見るだけ）。乱数を使わないので、同じ戦況では必ず同じ手を選ぶ。
    /// </summary>
    public sealed class OneTurnBattleAutoPlayer : IBattleAutoPlayer
    {
        // 僅差で余計なカードを足さない
        private const float MinimumGain = 0.01f;
        // ループバックで戻したカードが、次に引くはずだったカードよりどれだけ良いか
        private const float AverageCardValue = 8f;
        private const float ReturnRate = 0.5f;

        private readonly Dictionary<CardData, CardProfile> _profiles = new Dictionary<CardData, CardProfile>();
        private readonly List<CardProfile> _sequence = new List<CardProfile>();
        private readonly List<CardProfile> _bestSequence = new List<CardProfile>();
        private readonly Dictionary<CardProfile, float> _soloValues = new Dictionary<CardProfile, float>();

        private AutoPlayState _state;
        private List<CardProfile> _hand;
        // 手札にあるカードの種類。同じカードは区別せずに試す
        private List<CardProfile> _kinds;
        private int _memory;
        private int _tokens;
        private int _bestFocus;
        private float _bestScore;

        public void QueueCards(BattleRules rules)
        {
            if (rules.Enemies.AreAllDefeated || rules.Piles.HandCount == 0) return;

            Prepare(rules);
            MeasureSoloValues();
            Search();
            rules.PriorityTarget.Select(_state.LivingEnemies[_bestFocus]);
            QueueBest(rules);
        }

        private void Prepare(BattleRules rules)
        {
            _state = new AutoPlayState(rules, ProfileOf);
            _hand = rules.Piles.HandCards.Select(ProfileOf).ToList();
            _kinds = _hand.Distinct().ToList();
            _memory = rules.Player.Stamina.CurrentValue;
            _tokens = rules.Tokens.Tokens;
            _sequence.Clear();
            _bestSequence.Clear();
            _soloValues.Clear();
            _bestFocus = 0;
            _bestScore = Score(0);
        }

        // 1枚だけ使ったときの得。パージする札を選ぶときと、ループバックで戻す札の良さに使う
        private void MeasureSoloValues()
        {
            float nothing = _bestScore;
            foreach (var card in _kinds)
            {
                _hand.Remove(card);
                _sequence.Add(card);
                _soloValues[card] = Score(0) - nothing;
                _sequence.Clear();
                _hand.Add(card);
            }
        }

        // 今の並びを延ばせるだけ延ばして試す
        private void Search()
        {
            if (_sequence.Count >= BattleCardPilesModel.MaxQueuedCards) return;

            foreach (var card in _kinds)
            {
                if (card.Cost > _memory || card.TokenCost > _tokens || !_hand.Contains(card) || IsSameAsSwapped(card)) continue;

                _hand.Remove(card);
                _memory -= card.Cost;
                _tokens -= card.TokenCost;
                _sequence.Add(card);
                if (CanPurgeForAll())
                {
                    Compare();
                }
                Search();
                _sequence.RemoveAt(_sequence.Count - 1);
                _tokens += card.TokenCost;
                _memory += card.Cost;
                _hand.Add(card);
            }
        }

        // 直前と入れ替えても結果が同じ並びは、片方だけ試す
        private bool IsSameAsSwapped(CardProfile card)
        {
            if (_sequence.Count == 0) return false;
            var last = _sequence[_sequence.Count - 1];
            if (last.IsOrderSensitive || card.IsOrderSensitive || !(last.OnlyDefends || card.OnlyDefends)) return false;
            // その前にマルチスレッドなどがあると、直後に来るカードが変わる
            if (_sequence.Count > 1 && _sequence[_sequence.Count - 2].IsOrderSensitive) return false;
            return _kinds.IndexOf(card) < _kinds.IndexOf(last);
        }

        private void Compare()
        {
            for (int focus = 0; focus < _state.LivingEnemies.Count; focus++)
            {
                float score = Score(focus);
                if (score <= _bestScore + MinimumGain) continue;
                _bestScore = score;
                _bestFocus = focus;
                _bestSequence.Clear();
                _bestSequence.AddRange(_sequence);
            }
        }

        // 手札をパージするカードには、それぞれ1枚以上の余りが要る
        private bool CanPurgeForAll() => CountPurging(_sequence) <= _hand.Count;

        private int CountPurging(List<CardProfile> cards)
        {
            int count = 0;
            foreach (var card in cards)
            {
                if (card.PurgeCapacity > 0) count++;
            }
            return count;
        }

        private float Score(int focus)
        {
            int spare = _hand.Count;
            int waiting = CountPurging(_sequence);
            int tokenCost = 0;
            foreach (var card in _sequence)
            {
                tokenCost += card.TokenCost;
            }
            int handCount = spare;
            foreach (var card in _sequence)
            {
                handCount -= PurgeCountOf(card, ref spare, ref waiting);
            }

            spare = _hand.Count;
            waiting = CountPurging(_sequence);
            _state.Reset(focus, tokenCost);
            foreach (var card in _sequence)
            {
                _state.Apply(card, PurgeCountOf(card, ref spare, ref waiting), handCount);
            }

            float score = _state.Evaluate();
            if (_state.Returned != null && _soloValues.TryGetValue(_state.Returned, out float value) && value > AverageCardValue)
            {
                score += (value - AverageCardValue) * ReturnRate;
            }
            return score;
        }

        // 後に続くパージのカードに1枚ずつ残して、使えるだけ使う
        private int PurgeCountOf(CardProfile card, ref int spare, ref int waiting)
        {
            if (card.PurgeCapacity <= 0) return 0;
            waiting--;
            int count = System.Math.Max(0, System.Math.Min(card.PurgeCapacity, spare - waiting));
            spare -= count;
            return count;
        }

        private void QueueBest(BattleRules rules)
        {
            var spares = rules.Piles.HandCards.Select(ProfileOf).ToList();
            foreach (var card in _bestSequence)
            {
                spares.Remove(card);
            }
            spares = spares.OrderBy(card => _soloValues[card]).ToList();

            int spare = spares.Count;
            int waiting = CountPurging(_bestSequence);
            foreach (var card in _bestSequence)
            {
                int purgeCount = PurgeCountOf(card, ref spare, ref waiting);
                var purged = spares.Take(purgeCount).Select(profile => profile.Card).ToList();
                spares.RemoveRange(0, purged.Count);
                Queue(rules, card.Card, purged);
            }
        }

        private void Queue(BattleRules rules, CardData card, List<CardData> purged)
        {
            if (!rules.QueueUseCase.CanSelectCard(card)) return;
            var target = rules.Targets.ChooseTarget(card, usePriority: true);
            rules.QueueUseCase.Queue(card, IndexInHand(rules, card), target);
            if (rules.Piles.Selection.IsChoosingPurge && !rules.QueueUseCase.ConfirmPurgeChoice(purged))
            {
                rules.QueueUseCase.CancelPurgeChoice();
            }
        }

        private int IndexInHand(BattleRules rules, CardData card)
        {
            for (int i = 0; i < rules.Piles.HandCount; i++)
            {
                if (rules.Piles.HandCards[i] == card) return i;
            }
            return -1;
        }

        private CardProfile ProfileOf(CardData card)
        {
            if (!_profiles.TryGetValue(card, out var profile))
            {
                profile = new CardProfile(card);
                _profiles[card] = profile;
            }
            return profile;
        }
    }
}
