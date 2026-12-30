using System.Collections.Generic;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.MemoryRogue.BattleScene.Shared;

namespace ToriStudio.MemoryRogue.BattleScene.Units
{
    /// <summary>
    /// タッチ用: ユニット1体の状態効果の説明を、タップで開くようにする。
    /// 開いておくのは CardPreviewModel の持ち主になっている行だけなので、説明は一度に1つしか出ない。
    /// </summary>
    public sealed class StatusEffectTapPresenter : PresenterBase
    {
        private readonly BattleUnitStatusView _view;
        private readonly CardPreviewModel _previewModel;

        // どのユニットのどの行かを区別できるよう、行ごとの持ち主の目印
        private readonly List<object> _rowOwners = new List<object>();

        public StatusEffectTapPresenter(BattleUnitStatusView view, CardPreviewModel previewModel)
        {
            _view = view;
            _previewModel = previewModel;
        }

        protected override void OnInitialize()
        {
            _view.SetStatusEffectsExpandOnHover(false);
            _view.StatusEffectClicked.Subscribe(HandleClicked).AddTo(Disposables);
            _previewModel.Owner.Subscribe(_ => Sync()).AddTo(Disposables);
        }

        protected override void OnLocaleChanged() { }

        private void HandleClicked(int index)
        {
            while (_rowOwners.Count <= index)
            {
                _rowOwners.Add(new object());
            }
            _previewModel.Show(_rowOwners[index], null);
        }

        private void Sync()
        {
            _view.SetExpandedStatusEffect(_rowOwners.IndexOf(_previewModel.Owner.CurrentValue));
        }
    }
}
