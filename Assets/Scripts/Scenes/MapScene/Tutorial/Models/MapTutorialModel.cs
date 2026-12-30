using System;
using R3;
using ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition;

namespace ToriStudio.MemoryRogue.MapScene.Tutorial
{
    /// <summary>
    /// マップにいる間の、ストーリーの最初のチュートリアルの状態。始まりは遷移データで決まり、変えるのは場面の名前の付いたメソッドだけ。
    /// マップを出たら消える（説明の続きと練習の戦闘は、次の遷移データで運ぶ）。
    /// </summary>
    public sealed class MapTutorialModel : IDisposable
    {
        private readonly ReactiveProperty<MapTutorialState> _state;
        public ReadOnlyReactiveProperty<MapTutorialState> State => _state;

        public bool IsAsking => _state.CurrentValue == MapTutorialState.Asking;

        public bool IsInMapWalkthrough => _state.CurrentValue == MapTutorialState.MapWalkthrough;

        public MapTutorialModel(MapSceneTransitionData data)
        {
            _state = new ReactiveProperty<MapTutorialState>(StateOf(data.Tutorial));
        }

        public void Decline()
        {
            _state.Value = MapTutorialState.None;
        }

        public void StartMapWalkthrough()
        {
            _state.Value = MapTutorialState.MapWalkthrough;
        }

        public void Dispose()
        {
            _state.Dispose();
        }

        private MapTutorialState StateOf(MapTutorialEntry entry)
        {
            switch (entry)
            {
                case MapTutorialEntry.AskTutorial:
                    return MapTutorialState.Asking;
                case MapTutorialEntry.MapWalkthrough:
                    return MapTutorialState.MapWalkthrough;
                default:
                    return MapTutorialState.None;
            }
        }
    }
}
