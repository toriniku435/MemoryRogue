using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// このゲームの遷移データの基底。行き先と一緒に、そのシーンで流す曲も運ぶ（Entry の基底が入った後に鳴らす）。
    /// 曲は各データ型のコンストラクタが決める。呼ぶ側が渡すのは曲が場合で変わるもの（戦闘）だけ。
    /// </summary>
    public abstract class GameSceneTransitionData : SceneTransitionData
    {
        public BgmId Bgm { get; }

        protected GameSceneTransitionData(string destination, BgmId bgm)
            : base(destination)
        {
            Bgm = bgm;
        }
    }
}
