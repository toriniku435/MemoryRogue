using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Foundation.Sound;

namespace ToriStudio.MemoryRogue.PackageImpl.SceneTransition
{
    /// <summary>
    /// マップを開く。進み具合はリポジトリから読むので、持つのは戦闘から戻ってきたときの結果（それ以外は null）と、
    /// チュートリアルのどの場面で入るか（Tutorial）だけ。
    /// </summary>
    public sealed class MapSceneTransitionData : GameSceneTransitionData
    {
        public BattleResult BattleResult { get; }

        public MapTutorialEntry Tutorial { get; }

        public MapSceneTransitionData(
            BattleResult battleResult = null,
            MapTutorialEntry tutorial = MapTutorialEntry.None)
            : base(SceneName.Map, BgmId.Map)
        {
            BattleResult = battleResult;
            Tutorial = tutorial;
        }
    }
}
