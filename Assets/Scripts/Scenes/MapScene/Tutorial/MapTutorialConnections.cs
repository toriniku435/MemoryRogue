using System;
using UnityEngine;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップのチュートリアル（Tutorial）とほかのモジュールのやりとり。
    /// 中身を埋めるのは Scope の MapModuleWiring。MapTutorialFacade.Connect に渡す。
    /// </summary>
    public sealed class MapTutorialConnections
    {
        // チャレンジには物語もチュートリアルも無いので、見直すボタンも出さない
        public bool HasStory { get; }
        // 戦闘のシーンで呼ばれる
        public Func<BattleResult, SceneTransitionData> ReturnFromPracticeBattle { get; }
        public Action<ConfirmShowData> ShowConfirm { get; }
        public Func<bool> IsConfirmOpen { get; }
        // 「MapRoom:Current」の目印
        public Func<RectTransform> CurrentRoom { get; }
        // 見ないことにしたとき
        public Action OnSkipped { get; }

        public MapTutorialConnections(
            bool hasStory,
            Func<BattleResult, SceneTransitionData> returnFromPracticeBattle,
            Action<ConfirmShowData> showConfirm,
            Func<bool> isConfirmOpen,
            Func<RectTransform> currentRoom,
            Action onSkipped)
        {
            HasStory = hasStory;
            ReturnFromPracticeBattle = returnFromPracticeBattle;
            ShowConfirm = showConfirm;
            IsConfirmOpen = isConfirmOpen;
            CurrentRoom = currentRoom;
            OnSkipped = onSkipped;
        }
    }
}
