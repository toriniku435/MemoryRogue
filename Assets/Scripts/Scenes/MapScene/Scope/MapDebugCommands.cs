#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections.Generic;
using UnityEngine;
using ToriStudio.DebugMenu;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.Message;
using ToriStudio.MemoryRogue.Common.PackageImpl.LocalData;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.CardPacks;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Campaign;
using ToriStudio.MemoryRogue.MapScene.RunRule;
using ToriStudio.MemoryRogue.MapScene.Tutorial;

namespace ToriStudio.MemoryRogue.MapScene.Scope
{
    /// <summary>
    /// マップのデバッグ機能（0707で表示）。ファイルごと #if の中にあるので、リリースビルドには入らない。
    /// </summary>
    public sealed class MapDebugCommands : IDisposable
    {
        private const int DefaultScore = 1500;
        private const int DefaultOwnedCount = 20;
        private const int DefaultTokens = 9999;

        private readonly LocalDataFacade _localData;
        private readonly ISceneNavigator _sceneNavigator;
        private readonly MapRunRuleFacade _run;
        private readonly MapTutorialFacade _tutorial;
        private readonly RunBalance _balance;

        private readonly List<IDisposable> _commands = new List<IDisposable>();

        private RunState Run => _localData.Run();

        public MapDebugCommands(
            DebugMenuFacade debugMenu,
            LocalDataFacade localData,
            ISceneNavigator sceneNavigator,
            MapRunRuleFacade run,
            MapTutorialFacade tutorial,
            RunBalance balance)
        {
            _localData = localData;
            _sceneNavigator = sceneNavigator;
            _run = run;
            _tutorial = tutorial;
            _balance = balance;

            _commands.Add(debugMenu.AddCommand("Map: Clear Stage", ClearCurrentStage));
            if (_run.HasStory)
            {
                _commands.Add(debugMenu.AddIntCommand("Map: Clear All (score)", DefaultScore, ClearAllStages));
            }
            _commands.Add(debugMenu.AddIntCommand(
                "Map: Jump to Layer",
                Run.Progress.CurrentStageIndex + 1,
                JumpToLayer));
            _commands.Add(debugMenu.AddIntCommand("Map: Own All Commands", DefaultOwnedCount, SetAllOwnedCount));
            _commands.Add(debugMenu.AddIntCommand("Map: Set Tokens", DefaultTokens, SetTokens));
        }

        public void Dispose()
        {
            foreach (var command in _commands)
            {
                command.Dispose();
            }
            _commands.Clear();
        }

        // 戦闘から勝って戻ってきたときと同じ結果を渡すので、報酬・移動・保存・エンディングは普段の流れのまま進む
        private void ClearCurrentStage()
        {
            if (_run.IsCompleted(Run.Progress.CurrentStageIndex))
            {
                MessageUseCase.ShowMessage("すべてのステージを踏破しました");
                return;
            }
            if (_tutorial.IsInMapWalkthrough)
            {
                MessageUseCase.ShowMessage("チュートリアル中はステージをクリアできません");
                return;
            }

            Debug.Log($"--- [DEBUG] {Run.Progress.CurrentStageIndex + 1}マス目のステージをクリアしたことにする ---");
            _sceneNavigator.LoadScene(new MapSceneTransitionData(new BattleResult(true)));
        }

        // 「残りトークン = score、バックアップブースト 0回」として計算するので、ランクとルートは通常と同じ決まりで決まる
        private void ClearAllStages(int score)
        {
            while (!_run.IsCompleted(Run.Progress.CurrentStageIndex))
            {
                Run.Progress.AdvanceStage();
            }

            var result = CampaignResultCalculator.Calculate(score, 0, _balance.CreateScoreRule());
            Debug.Log($"--- [DEBUG] 全ステージ踏破: スコア{result.Score} ランク{result.Rank} ルート{result.Route} ---");
            _run.LoadEnding(result);
        }

        // 階層は1始まり
        private void JumpToLayer(int layer)
        {
            int index = Mathf.Max(0, layer - 1);
            if (_run.StageCount.HasValue)
            {
                index = Mathf.Min(index, _run.StageCount.Value - 1);
            }
            Run.Progress.Restore(index, Run.Progress.BackupBoostCount, Run.Progress.EpisodeIndex);
            Debug.Log($"--- [DEBUG] {index + 1}階層目へ飛ぶ ---");
            _sceneNavigator.LoadScene(new MapSceneTransitionData());
        }

        // デッキは触らないので、所持より多く入っていたデッキはデッキ編集を開いたときに直される
        private void SetAllOwnedCount(int count)
        {
            count = Mathf.Max(0, count);
            // プレイヤーが手に入れられるカードはパックの中身だけ（マスターデータのカードには敵専用のカードも入っている）
            var commands = CardPackHelper.CreateCardList(_balance.ShopPacks);

            var owned = new List<CardData>();
            foreach (var card in commands)
            {
                for (int i = 0; i < count; i++)
                {
                    owned.Add(card);
                }
            }
            Run.Deck.Initialize(Run.Deck.Decks, Run.Deck.ActiveDeckIndex, owned.ToArray(), Run.Deck.PurchasedSingles);
            Debug.Log($"--- [DEBUG] {commands.Count}種のコマンドを{count}個ずつ所持 ---");
            SaveAndReload();
        }

        private void SetTokens(int tokens)
        {
            Run.Token.Set(tokens);
            Debug.Log($"--- [DEBUG] トークンを{Run.Token.Tokens}にする ---");
            SaveAndReload();
        }

        // 表示を作り直すためにマップを開き直す。保存は普段どおり（チュートリアル中・踏破後はしない）
        private void SaveAndReload()
        {
            _run.SaveIfAllowed();
            _sceneNavigator.LoadScene(new MapSceneTransitionData());
        }
    }
}
#endif
