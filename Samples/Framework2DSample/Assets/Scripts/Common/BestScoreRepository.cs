using System;
using ToriStudio.LocalData;

namespace Framework2DSample
{
    /// <summary>
    /// 保存する形。JsonUtility で読み書きするのでフィールドで持つ
    /// </summary>
    [Serializable]
    public sealed class BestScoreData
    {
        public int score;
    }

    /// <summary>
    /// 最高記録。起動のときに LocalDataFacade がまとめて読み込む
    /// </summary>
    public sealed class BestScoreRepository : SingleLocalDataRepository<BestScoreData>
    {
        public BestScoreRepository(ISaveStore store)
            : base("best_score.json", store)
        {
        }

        protected override BestScoreData CreateDefault()
        {
            return new BestScoreData();
        }

        // 記録を更新したら保存して true
        public bool TryUpdate(int score)
        {
            if (score <= Data.score) return false;
            Data.score = score;
            Save();
            return true;
        }
    }
}
