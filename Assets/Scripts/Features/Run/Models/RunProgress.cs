namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// ランの進行状況（エピソード、今いるマス、バックアップブーストの回数）。マップ → 戦闘 → マップと往復しても渡し直さなくてよいよう、
    /// シーンをまたいで残る。RunState の一部で、保存と再開は RunStateRepository がまとめて行う。
    /// </summary>
    public sealed class RunProgress
    {
        // 表示の「マス + 1」（1始まりの階層）が int に収まるよう、上限の1つ手前で止める
        public const int MaxStageIndex = int.MaxValue - 1;

        // クリアの記録に、どのエピソードかを残すため
        public int EpisodeIndex { get; private set; }

        // 全ステージを踏破するとステージ数と同じ値になる
        public int CurrentStageIndex { get; private set; }

        // リザルトのスコアで減点になる
        public int BackupBoostCount { get; private set; }

        public void Reset(int episodeIndex = 0)
        {
            EpisodeIndex = episodeIndex < 0 ? 0 : episodeIndex;
            CurrentStageIndex = 0;
            BackupBoostCount = 0;
        }

        public void Restore(int stageIndex, int backupBoostCount, int episodeIndex = 0)
        {
            EpisodeIndex = episodeIndex < 0 ? 0 : episodeIndex;
            CurrentStageIndex = stageIndex < 0 ? 0 : (stageIndex > MaxStageIndex ? MaxStageIndex : stageIndex);
            BackupBoostCount = backupBoostCount < 0 ? 0 : backupBoostCount;
        }

        public void RecordBackupBoost()
        {
            BackupBoostCount++;
        }

        // 勝利したときだけ呼ぶ
        public void AdvanceStage()
        {
            if (CurrentStageIndex < MaxStageIndex)
            {
                CurrentStageIndex++;
            }
        }

        public bool IsCompleted(int stageCount)
        {
            return CurrentStageIndex >= stageCount;
        }
    }
}
