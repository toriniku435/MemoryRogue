
namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// 1回のラン（ストーリー / チャレンジ）の状態。セーブの1ファイル（campaign.sav / endless.sav）に対応し、RunStateRepository が持つ。
    /// ストーリーとチャレンジで共用し、どちらのモードかは RunMode が持つ。
    /// </summary>
    public sealed class RunState
    {
        public RunProgress Progress { get; } = new RunProgress();
        public RunDeck Deck { get; } = new RunDeck();
        public RunTokens Token { get; } = new RunTokens();
        public RunUnit Unit { get; } = new RunUnit();
        public RunModeState RunMode { get; } = new RunModeState();

        // タイトルで「LAYER 04 / 10」と出すために、保存したときのステージ数を持つ（終わりが無ければ 0）
        public int StageCount { get; set; }

        // チャレンジが終わったときに到達していた階層（1始まり）。踏破したときは進行がもう階層数まで進んでいるので、最後の階層を使う
        public int ReachedLayer(bool isCleared)
        {
            return isCleared ? RunMode.ChallengeLayerCount : Progress.CurrentStageIndex + 1;
        }
    }
}
