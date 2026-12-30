using System;
using System.Linq;
using ToriStudio.SceneTransitions;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.Tutorials;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// BattleScene の開始条件。遷移元（マップなど）が組み立てる。PlayerStatus が値の組ではなく UnitStatusModel そのものなのは、
    /// 戦闘をまたいで HP や状態効果を持ち越せるようにするため。
    /// </summary>
    public sealed class BattleSceneTransitionData : GameSceneTransitionData
    {
        public UnitStatusModel PlayerStatus { get; }

        // デッキと敵は ID で運び、戦闘シーンが MasterDataManager から引き直す（ScriptableObject をそのまま渡すと、
        // 前のシーンと一緒に解放されることがある。マスターデータの一覧に載っているものは解放されない）
        public string[] DeckIds { get; }
        public string[] EnemyIds { get; }

        // 戦闘が終わったら、結果から戻り先のシーンのデータを作る。null なら戦闘画面に留まる（単体で再生したとき）。
        // シーンをまたいで呼ばれるので、遷移元のシーンのオブジェクトを掴まないこと（値だけを取り込む）
        public Func<BattleResult, SceneTransitionData> CreateReturnData { get; }

        // 上乗せが無ければ EnemyStrength.None
        public EnemyStrength EnemyStrength { get; }

        // 払った分は BattleResult.TokensSpent で返す
        public int Tokens { get; }

        // TutorialCatalog から引く。流さなければ null
        public string TutorialId { get; }

        // チュートリアルは手順に合わせた並びのまま引かせる
        public bool ShuffleDeck { get; }

        public BattleSceneTransitionData(
            UnitStatusModel playerStatus,
            CardData[] deck,
            EnemyData[] enemies,
            Func<BattleResult, SceneTransitionData> createReturnData = null,
            TutorialSequence tutorial = null,
            bool shuffleDeck = true,
            EnemyStrength enemyStrength = null,
            int tokens = 0,
            BgmId bgm = BgmId.Battle)
            : base(SceneName.Battle, bgm)
        {
            Tokens = tokens < 0 ? 0 : tokens;
            PlayerStatus = playerStatus;
            DeckIds = (deck ?? new CardData[0]).Where(card => card != null).Select(card => card.Id).ToArray();
            EnemyIds = (enemies ?? new EnemyData[0]).Where(enemy => enemy != null).Select(enemy => enemy.Id).ToArray();
            CreateReturnData = createReturnData;
            TutorialId = tutorial != null ? tutorial.Id : null;
            ShuffleDeck = shuffleDeck;
            EnemyStrength = enemyStrength ?? EnemyStrength.None;
        }
    }
}
