using System.Collections.Generic;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// 敵の枠の出し入れ。余った枠と、生成される敵の枠（生成されるまで）は隠す。
    /// 生成されたときの HP・状態効果の描き直しは、その敵の UnitPresenter が行う。
    /// </summary>
    public sealed class EnemySlotPresenter : PresenterBase
    {
        private readonly ISePlayer _sePlayer;
        private readonly EnemyPartyModel _party;
        // 敵の並びと同じ順（敵より多いことがある）
        private readonly IReadOnlyList<BattleUnitStatusView> _views;

        public EnemySlotPresenter(EnemyPartyModel party, IReadOnlyList<BattleUnitStatusView> views, ISePlayer sePlayer)
        {
            _sePlayer = sePlayer;
            _party = party;
            _views = views;
        }

        protected override void OnInitialize()
        {
            var enemies = _party.Enemies;
            for (int i = 0; i < _views.Count; i++)
            {
                _views[i].gameObject.SetActive(i < enemies.Count && !enemies[i].IsReserve);
            }
            _party.Summoned.Subscribe(HandleSummoned).AddTo(Disposables);
        }

        protected override void OnLocaleChanged()
        {
        }

        private void HandleSummoned(BattleEnemy enemy)
        {
            for (int i = 0; i < _party.Enemies.Count && i < _views.Count; i++)
            {
                if (_party.Enemies[i] != enemy) continue;
                _views[i].gameObject.SetActive(true);
                _sePlayer.PlaySe(SeId.MemoryWrite);
                return;
            }
        }
    }
}
