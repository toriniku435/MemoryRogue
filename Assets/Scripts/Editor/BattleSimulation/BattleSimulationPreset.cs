using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// 名前を付けて残すシミュレーションの条件。カードとステージはアセットへの参照で持つので、中身の調整はそのまま効く。
    /// </summary>
    [Serializable]
    public sealed class BattleSimulationPreset
    {
        [SerializeField] private string _name;
        [SerializeField] private StageData _stage;
        [SerializeField] private int _maxHp;
        [SerializeField] private int _maxMemory;
        [SerializeField] private int _tokens;
        [SerializeField] private int _trialCount;
        [SerializeField] private int _baseSeed;
        [SerializeField] private List<CardData> _deck;

        public string Name => _name;
        // 保存した後にアセットが消されていれば null
        public StageData Stage => _stage;
        public int MaxHp => _maxHp;
        public int MaxMemory => _maxMemory;
        public int Tokens => _tokens;
        public int TrialCount => _trialCount;
        public int BaseSeed => _baseSeed;

        // 消されたカードは除く
        public IReadOnlyList<CardData> Deck => _deck.Where(card => card != null).ToList();
        public int MissingCardCount => _deck.Count(card => card == null);

        public BattleSimulationPreset(
            string name,
            StageData stage,
            int maxHp,
            int maxMemory,
            int tokens,
            int trialCount,
            int baseSeed,
            IEnumerable<CardData> deck)
        {
            _name = name;
            _stage = stage;
            _maxHp = maxHp;
            _maxMemory = maxMemory;
            _tokens = tokens;
            _trialCount = trialCount;
            _baseSeed = baseSeed;
            _deck = deck.ToList();
        }

        // 名前のほかがすべて同じか。デッキの並びはシャッフルの元になり結果に効くので、順番も比べる
        public bool HasSameCondition(BattleSimulationPreset other)
        {
            return _stage == other._stage
                && _maxHp == other._maxHp
                && _maxMemory == other._maxMemory
                && _tokens == other._tokens
                && _trialCount == other._trialCount
                && _baseSeed == other._baseSeed
                && _deck.SequenceEqual(other._deck);
        }
    }
}
