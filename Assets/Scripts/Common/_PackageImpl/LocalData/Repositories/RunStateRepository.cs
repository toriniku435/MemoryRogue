using UnityEngine;
using ToriStudio.LocalData;
using ToriStudio.MemoryRogue.Common.MasterData;
using ToriStudio.MemoryRogue.Features.Run;
using ToriStudio.MemoryRogue.Features.Run.Challenge;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.LocalData
{
    /// <summary>
    /// 中断したラン（ストーリーは campaign.sav、チャレンジは endless.sav）と、今遊んでいるラン（Current）。
    /// 再開した Current は読み込んだ項目と同じインスタンスなので、書き出していない変更もタイトルから見える（タイトルへ戻る道は、どれも保存か削除を通る）。
    /// </summary>
    public sealed class RunStateRepository : DictionaryLocalDataRepository<RunMode, RunState>
    {
        public const string ProgressFileName = "campaign.sav";
        // エンドレスしか無かったころの名前のまま
        public const string EndlessProgressFileName = "endless.sav";

        private readonly MasterDataManager _masterData;

        public RunState Current { get; private set; } = new RunState();

        // 読むときにカードを ID から引き直すので、マスターデータを先に初期化しておくこと
        public RunStateRepository(
            ISaveStore store,
            MasterDataManager masterData) : base("campaign", store, new[] { RunMode.Campaign, RunMode.Challenge })
        {
            _masterData = masterData;
        }

        protected override string NameOf(RunMode key)
        {
            return key == RunMode.Challenge ? EndlessProgressFileName : ProgressFileName;
        }

        protected override string Serialize(RunMode key, RunState data)
        {
            return JsonUtility.ToJson(RunStateMapper.ToSaveData(data));
        }

        protected override bool TryDeserialize(RunMode key, string text, out RunState data)
        {
            data = null;
            if (!LocalDataJson.TryFromJson(text, NameOf(key), out RunSaveData saved)) return false;
            if (saved.version < 1 || saved.version > RunSaveData.CurrentVersion) return false;
            // 別のモードのファイルに紛れ込んだ中身は読まない
            if (saved.isEndless != (key == RunMode.Challenge)) return false;
            data = RunStateMapper.ToRun(saved, _masterData);
            return true;
        }

        // デッキ・トークン・ユニットは空で、マップが初期値を配る
        public void StartCampaign(int episodeIndex)
        {
            Current = new RunState();
            Current.Progress.Reset(episodeIndex);
            Current.RunMode.StartCampaign();
        }

        public void StartChallenge(ChallengeType challenge, int layerCount, int seed)
        {
            Current = new RunState();
            Current.Progress.Reset();
            Current.RunMode.StartChallenge(challenge, layerCount, seed);
        }

        // 無ければ false
        public bool Resume(RunMode mode)
        {
            if (!TryGet(mode, out var run)) return false;
            Current = run;
            return true;
        }

        public void SaveCurrent(int stageCount)
        {
            Current.StageCount = stageCount;
            var mode = Current.RunMode.Mode;
            Set(mode, Current);
            Save(mode);
        }
    }
}
