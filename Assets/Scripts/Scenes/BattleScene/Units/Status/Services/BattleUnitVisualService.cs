using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using ToriStudio.MemoryRogue.Features.Battle;
using ToriStudio.MemoryRogue.Features.Units;
using ToriStudio.MemoryRogue.Foundation.AssetLoading;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// ユニットの動く見た目を、生成される敵の分も含めて戦闘を始める前にまとめて読み、ユニットごとに渡す。
    /// 戦闘の途中では何も読まない。読めなかったユニットは null（1枚絵のまま）。
    /// </summary>
    public sealed class BattleUnitVisualService
    {
        private readonly AssetLoader _assetLoader;
        private readonly PlayerData _playerData;
        private readonly EnemyPartyModel _enemies;

        public UnitVisualDefinition PlayerVisual => _playerData != null ? _assetLoader.Get(_playerData.Visual) : null;

        public BattleUnitVisualService(AssetLoader assetLoader, PlayerData playerData, EnemyPartyModel enemies)
        {
            _assetLoader = assetLoader;
            _playerData = playerData;
            _enemies = enemies;
        }

        public UniTask LoadAsync(CancellationToken token)
        {
            var player = _playerData != null ? _assetLoader.LoadAsync(_playerData, token) : UniTask.CompletedTask;
            return UniTask.WhenAll(player, _assetLoader.LoadAsync(_enemies.Enemies.Select(enemy => enemy.Data), token));
        }

        public UnitVisualDefinition EnemyVisual(BattleEnemy enemy) => _assetLoader.Get(enemy.Data.Visual);
    }
}
