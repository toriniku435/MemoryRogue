using UnityEngine;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Cards;
using ToriStudio.MemoryRogue.Features.Units;

namespace ToriStudio.MemoryRogue.Common.PackageImpl.SceneTransition
{
    /// <summary>
    /// 戦闘を単体で再生したときのデータ。戻り先は無い（戦闘画面に留まる）。
    /// </summary>
    [CreateAssetMenu(menuName = "Standalone Scene Data/Battle", fileName = "BattleStandaloneData")]
    public sealed class BattleStandaloneData : StandaloneSceneDataBase<BattleSceneTransitionData>
    {
        [SerializeField] private CardData[] _deck;
        // 手前から順に EnemyStatusViews と対応する。同じ敵を並べれば複数体出る
        [SerializeField] private EnemyData[] _enemies;
        [SerializeField][Min(1)] private int _playerMaxHp = 100;
        [SerializeField][Min(0)] private int _playerMaxStamina = 10;
        // トークンを払うカード（クラウドバースト）を試せるように
        [SerializeField][Min(0)] private int _tokens = 500;
        // ボス戦の曲を試せるように
        [SerializeField] private BgmId _bgm = BgmId.Battle;

        public override string SceneName => SceneTransition.SceneName.Battle;

        protected override BattleSceneTransitionData CreateData()
        {
            return new BattleSceneTransitionData(
                new UnitStatusModel(_playerMaxHp, _playerMaxStamina),
                _deck,
                _enemies,
                tokens: _tokens,
                bgm: _bgm);
        }
    }
}
