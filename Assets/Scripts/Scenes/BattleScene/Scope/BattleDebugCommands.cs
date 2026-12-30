#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.DebugMenu;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.BattleScene.Match;
using ToriStudio.MemoryRogue.BattleScene.Units;

namespace ToriStudio.MemoryRogue.BattleScene.Scope
{
    /// <summary>
    /// 戦闘のデバッグカード（0707 で表示）をデバッグパネルに登録し、シーンを出るときに外す。
    /// ファイルごと #if の中にあるので、リリースビルドには入らない。
    /// </summary>
    public sealed class BattleDebugCommands : IDisposable
    {
        private readonly List<IDisposable> _commands = new List<IDisposable>();

        public BattleDebugCommands(
            DebugMenuFacade debugMenu,
            BattleMatchFacade match,
            BattleUnitsFacade units,
            LocalDataFacade localData)
        {
            _commands.Add(debugMenu.AddCommand("Battle: Win", () => ForceFinish(match, units, isVictory: true)));
            _commands.Add(debugMenu.AddCommand("Battle: Lose", () => ForceFinish(match, units, isVictory: false)));
            _commands.Add(debugMenu.AddIntCommand(
                "Battle: Speed %",
                Mathf.RoundToInt(localData.Settings().BattleSpeed * 100f),
                percent => localData.Settings().SetBattleSpeed(percent / 100f)));
        }

        public void Dispose()
        {
            foreach (var command in _commands)
            {
                command.Dispose();
            }
            _commands.Clear();
        }

        // 負ける側の HP を 0 にしてから打ち切るので、以降は通常の決着と同じ流れになる。決着済みなら何もしない
        private void ForceFinish(BattleMatchFacade match, BattleUnitsFacade units, bool isVictory)
        {
            if (match.IsDecided) return;
            units.DebugDefeatLosingSide(isVictory);
            match.DebugAbort();
        }
    }
}
#endif
