using ToriStudio.MemoryRogue.Foundation.Conversation;

namespace ToriStudio.MemoryRogue.Features.Run
{
    /// <summary>
    /// モードのルール: 部屋（ステージ）の数、各部屋の中身、物語があるか。ストーリーとチャレンジで違うのはこれだけなので、
    /// ここに閉じ込めて、ランの進め方（RunStateUseCase）もマップの画面も保存の流れも共用する。
    /// </summary>
    public abstract class RunRuleModel
    {
        // 終わりが無ければ null
        public abstract int? StageCount { get; }

        // 会話・チュートリアル・エンディング・バックアップブースト。無いモードは負けても踏破してもリザルトへ進む
        public abstract bool HasStory { get; }

        public abstract ConversationData OpeningConversation { get; }

        public bool EndsOnDefeat => !HasStory;

        // タイトルの再開の確認に出す部屋の数（終わりが無ければ 0）
        public int SavedStageCount => StageCount ?? 0;

        // 範囲外なら null
        public abstract StagePlan GetStage(int stageIndex);

        public bool IsCompleted(int stageIndex)
        {
            return StageCount.HasValue && stageIndex >= StageCount.Value;
        }

        // LAYER 03 / 10、終わりが無ければ LAYER 37
        public string LayerText(int stageIndex)
        {
            // 1始まりにする +1 は long で（int の上限付近でもあふれないように）
            long next = (long)stageIndex + 1;
            if (!StageCount.HasValue) return $"LAYER {next:00}";
            int count = StageCount.Value;
            long layer = next < count ? next : count;
            return $"LAYER {layer:00} / {count:00}";
        }
    }
}
