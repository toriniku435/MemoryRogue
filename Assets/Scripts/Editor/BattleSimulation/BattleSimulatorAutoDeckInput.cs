using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ToriStudio.MemoryRogue.Features.Cards;

namespace ToriStudio.MemoryRogue.Editor.BattleSimulation
{
    /// <summary>
    /// シミュレータで「おまかせ」を試すときの入力: 元にするコマンド（所持の代わり）と、癖、役割ごとの枠。組むのは本編と同じ AutoDeckBuilder。
    /// 癖や枠だけを変えて比べられるよう、元にするコマンドは次に引くまで残す。
    /// </summary>
    [Serializable]
    internal sealed class BattleSimulatorAutoDeckInput
    {
        [SerializeField] private List<CardData> _owned = new();
        [SerializeField] private string _ownedName = string.Empty;
        [SerializeField] private int _attackCount;
        [SerializeField] private int _defenseCount;
        [SerializeField] private int _supportCount;
        [SerializeField] private AutoDeckStyleData _style;

        public string OwnedName => _ownedName;
        public int OwnedCount => _owned.Count(card => card != null);
        // 本編のおまかせなら null
        public AutoDeckStyleData Style => _style;
        public AutoDeckRule Rule => _style != null
            ? _style.CreateRule(_attackCount, _defenseCount, _supportCount)
            : new AutoDeckRule(_attackCount, _defenseCount, _supportCount);

        public void SetOwned(string name, IEnumerable<CardData> owned)
        {
            _ownedName = name;
            _owned = owned.ToList();
        }

        public void SetStyle(AutoDeckStyleData style)
        {
            _style = style;
        }

        public void SetCounts(int attackCount, int defenseCount, int supportCount)
        {
            _attackCount = attackCount;
            _defenseCount = defenseCount;
            _supportCount = supportCount;
        }

        public CardData[] Build() => AutoDeckBuilder.Build(_owned, Rule);
    }
}
