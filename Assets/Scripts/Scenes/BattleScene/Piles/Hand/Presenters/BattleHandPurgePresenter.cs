using System;
using System.Collections.Generic;
using R3;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.SoundPlayback;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.SoundPlayback;
using ToriStudio.MemoryRogue.Features.Battle;

namespace ToriStudio.MemoryRogue.BattleScene.Piles
{
    /// <summary>
    /// パージする手札の選択: どの1枚のために選んでいるか、印を付けた手札、選択パネル（BattlePurgePickerView）、決定。
    /// 手札の Presenter が持ち、始まりと終わりを伝える。カードを浮かせる・並べる・飛ばすのは手札の側。
    /// </summary>
    public sealed class BattleHandPurgePresenter : PresenterBase
    {
        private readonly CardSelectionModel _selectionModel;
        private readonly BattleCardQueueUseCase _queueUseCase;
        private readonly BattlePurgePickerView _picker;
        private readonly Func<BattleCardView, int> _indexOf;
        private readonly ISePlayer _sePlayer;

        // CardData では同じカードを区別できないので View で覚える
        private readonly List<BattleCardView> _markedViews = new List<BattleCardView>();
        private readonly HashSet<BattleCardView> _leavingViews = new HashSet<BattleCardView>();

        public bool IsChoosing => _selectionModel.IsChoosingPurge;

        public BattleCardView SourceView { get; private set; }

        // 決定して、手札から抜けてパージの山へ向かう View
        public IReadOnlyCollection<BattleCardView> LeavingViews => _leavingViews;

        public BattleHandPurgePresenter(
            CardSelectionModel selectionModel,
            BattleCardQueueUseCase queueUseCase,
            BattlePurgePickerView picker,
            Func<BattleCardView, int> indexOf,
            ISePlayer sePlayer)
        {
            _selectionModel = selectionModel;
            _queueUseCase = queueUseCase;
            _picker = picker;
            _indexOf = indexOf;
            _sePlayer = sePlayer;
        }

        protected override void OnInitialize()
        {
            if (_picker == null) return;
            _picker.ConfirmClicked.Subscribe(_ => HandleConfirmClicked()).AddTo(Disposables);
            _picker.Hide();
            SyncTexts();
        }

        protected override void OnLocaleChanged()
        {
            SyncTexts();
        }

        public bool IsMarked(BattleCardView view) => _markedViews.Contains(view);

        public void Begin(BattleCardView sourceView)
        {
            SourceView = sourceView;
            _markedViews.Clear();
            SyncCount();
            if (_picker == null) return;
            _picker.Show(() => SourceView != null ? SourceView.RectTransform : null);
        }

        public void End()
        {
            foreach (var view in _markedViews)
            {
                view.SetPurgeMarked(false);
            }
            _markedViews.Clear();
            SourceView = null;
            if (_picker == null) return;
            _picker.Hide();
        }

        // 印が変わったら true
        public bool ToggleMark(BattleCardView view)
        {
            var choice = _selectionModel.PurgeChoice.CurrentValue;
            if (choice == null || view == SourceView) return false;

            if (_markedViews.Remove(view))
            {
                _sePlayer.PlaySe(SeId.Cancel);
            }
            else if (_markedViews.Count < choice.Capacity)
            {
                _markedViews.Add(view);
                _sePlayer.PlaySe(SeId.CardSelect);
            }
            else
            {
                _sePlayer.PlaySe(SeId.Error);
                return false;
            }

            view.SetPurgeMarked(IsMarked(view));
            SyncCount();
            return true;
        }

        // 積めると、この呼び出しの中で選択が終わり（End）、手札から抜ける通知が来る
        public bool Confirm()
        {
            var marked = new List<BattleCardView>(_markedViews);
            _leavingViews.Clear();
            _leavingViews.UnionWith(marked);
            var cards = marked.ConvertAll(view => view.CardData);
            if (_queueUseCase.ConfirmPurgeChoice(cards, marked.ConvertAll(view => _indexOf.Invoke(view)))) return true;

            _leavingViews.Clear();
            _sePlayer.PlaySe(SeId.Error);
            return false;
        }

        public void ClearLeaving()
        {
            _leavingViews.Clear();
        }

        // 実行ボタンも決定ボタンになるので、どちらもモデルを通して同じ流れにする
        private void HandleConfirmClicked()
        {
            _selectionModel.RequestPurgeConfirm();
        }

        private void SyncTexts()
        {
            if (_picker == null) return;
            _picker.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.PurgeChoiceHint),
                LocalizationHelper.GetUiText(UiTextKey.PurgeConfirm));
        }

        // 選んだ数はモデルにも伝える（実行ボタンが決定ボタンとして押せるかに使う）
        private void SyncCount()
        {
            _selectionModel.SetPurgeChosenCount(_markedViews.Count);
            if (_picker == null) return;
            _picker.SetCount(_markedViews.Count, _selectionModel.PurgeChoice.CurrentValue?.Capacity ?? 0);
        }
    }
}
