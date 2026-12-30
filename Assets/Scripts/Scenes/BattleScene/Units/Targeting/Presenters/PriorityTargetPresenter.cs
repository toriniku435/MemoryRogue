using System.Collections.Generic;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 優先ターゲットの印を、その敵の頭上にだけ出し、選び直したら音を鳴らす。
    /// 生きている敵が1体以下なら選ぶ意味が無いので出さない。どの敵かは PriorityTargetModel が決める。
    /// </summary>
    public sealed class PriorityTargetPresenter : PresenterBase
    {
        private readonly ISePlayer _sePlayer;
        private readonly PriorityTargetModel _model;
        private readonly EnemyPartyModel _enemies;
        private readonly IReadOnlyList<BattleUnitStatusView> _views;

        // 敵と views は同じ並び（手前から）
        public PriorityTargetPresenter(
            PriorityTargetModel model,
            EnemyPartyModel enemies,
            IReadOnlyList<BattleUnitStatusView> views,
            ISePlayer sePlayer)
        {
            _sePlayer = sePlayer;
            _model = model;
            _enemies = enemies;
            _views = views;
        }

        protected override void OnInitialize()
        {
            _model.Chosen.Skip(1).Subscribe(_ => HandleChanged()).AddTo(Disposables);
            foreach (var enemy in _enemies.Enemies)
            {
                enemy.Status.HpChanged.Subscribe(_ => Refresh()).AddTo(Disposables);
            }
            Refresh();
        }

        protected override void OnLocaleChanged()
        {
        }

        private void HandleChanged()
        {
            _sePlayer.PlaySe(SeId.CardSelect);
            Refresh();
        }

        private void Refresh()
        {
            var current = _model.LivingCount >= 2 ? _model.Current : null;
            var enemies = _enemies.Enemies;
            int count = System.Math.Min(enemies.Count, _views.Count);
            for (int i = 0; i < count; i++)
            {
                _views[i].SetPriorityTarget(enemies[i].Status == current);
            }
        }
    }
}
