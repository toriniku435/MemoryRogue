namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// 戦闘の結果をランに反映して起きたこと（RunStateUseCase が返す）。マップの画面と、報酬や会話の流れがこれを見て決まる。
    /// </summary>
    public sealed class StageOutcome
    {
        public static readonly StageOutcome None = new StageOutcome(null, null, null, false);

        // 移動の演出の元の部屋。勝って進んできたのでなければ null
        public int? ArrivedFromIndex { get; }

        // 負けたときは支援。戦闘から戻ってきたのでなければ null
        public StageReward Reward { get; }

        // 報酬の前に流す会話を引く。勝っていなければ null
        public StagePlan ClearedStage { get; }

        // 最後のステージに勝った（報酬は無い）
        public bool CompletedNow { get; }

        public StageOutcome(int? arrivedFromIndex, StageReward reward, StagePlan clearedStage, bool completedNow)
        {
            ArrivedFromIndex = arrivedFromIndex;
            Reward = reward;
            ClearedStage = clearedStage;
            CompletedNow = completedNow;
        }
    }
}
