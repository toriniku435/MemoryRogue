using System;
using R3;
using UnityEngine;
using ToriStudio.Framework2D.VContainer;
using ToriStudio.WindowHosting;
using ToriStudio.MemoryRogue.Common.Localization;
using ToriStudio.MemoryRogue.Common.PackageImpl.WindowHosting;
using ToriStudio.MemoryRogue.Features.Run.Challenge;
using ToriStudio.MemoryRogue.Window.ChallengeSelect.Views;

namespace ToriStudio.MemoryRogue.Window.ChallengeSelect.Presenters
{
    /// <summary>
    /// チャレンジの選択ウインドウを受け持つ Presenter。ChallengeCatalog の並びで名前と階層数、踏破の印か最高到達階層を出し、
    /// 押されたら確認ウインドウで確かめてから onChallengeChosen で伝える。記録は開くたびに聞き直し、選ばれた後のことは知らない。
    /// </summary>
    public sealed class ChallengeSelectPresenter : PresenterBase, IWindowPresenter<EmptyShowData>
    {
        private readonly ChallengeSelectWindowView _view;
        private readonly ChallengeCatalog _catalog;
        private readonly WindowHandler<ConfirmShowData> _confirm;
        private readonly Action<ChallengeCatalog.Entry> _onChallengeChosen;
        private readonly Func<ChallengeType, bool> _isCleared;
        private readonly Func<ChallengeType, int> _getBestLayer;

        public bool IsOpen => _view.IsOpen;

        public ChallengeSelectPresenter(
            ChallengeSelectWindowView view,
            ChallengeCatalog catalog,
            WindowHandler<ConfirmShowData> confirm,
            Action<ChallengeCatalog.Entry> onChallengeChosen,
            Func<ChallengeType, bool> isCleared,
            Func<ChallengeType, int> getBestLayer)
        {
            _getBestLayer = getBestLayer;
            _isCleared = isCleared;
            _view = view;
            _catalog = catalog;
            _confirm = confirm;
            _onChallengeChosen = onChallengeChosen;
        }

        protected override void OnInitialize()
        {
            _view.ChallengeClicked.Subscribe(HandleChallengeClicked).AddTo(Disposables);
            _view.CloseRequested.Subscribe(_ => Close()).AddTo(Disposables);
            ApplyTexts();
        }

        protected override void OnLocaleChanged()
        {
            ApplyTexts();
        }

        public void HideImmediate()
        {
            _view.HideImmediate();
        }

        public void Open(EmptyShowData _)
        {
            ApplyTexts();
            _view.Open();
        }

        public void Close()
        {
            _view.Close();
        }

        private void ApplyTexts()
        {
            _view.SetTexts(
                LocalizationHelper.GetUiText(UiTextKey.ChallengeSelect),
                LocalizationHelper.GetUiText(UiTextKey.Close));
            var challenges = _catalog != null ? _catalog.Challenges : null;
            if (challenges != null && challenges.Count > _view.ButtonCount)
            {
                Debug.LogError($"チャレンジ（{challenges.Count}）に対してボタン（{_view.ButtonCount}）が足りません");
            }
            for (int i = 0; i < _view.ButtonCount; i++)
            {
                bool exists = challenges != null && i < challenges.Count;
                // 終わりの無いチャレンジには踏破が無い
                bool cleared = exists && challenges[i].LayerCount > 0 && _isCleared.Invoke(challenges[i].Type);
                int bestLayer = exists && challenges[i].LayerCount == 0 ? _getBestLayer.Invoke(challenges[i].Type) : 0;
                _view.SetChallenge(i, exists ? Label(challenges[i]) : null, cleared, bestLayer);
            }
        }

        private string Label(ChallengeCatalog.Entry entry)
        {
            string name = ChallengeTextHelper.GetName(entry.Type);
            return entry.LayerCount > 0
                ? string.Format(LocalizationHelper.GetUiText(UiTextKey.ChallengeButtonLabel), name, entry.LayerCount)
                : name;
        }

        private void HandleChallengeClicked(int index)
        {
            if (_catalog == null || index < 0 || index >= _catalog.Challenges.Count) return;
            var entry = _catalog.Challenges[index];
            _confirm.Show(new ConfirmShowData(
                string.Format(
                    LocalizationHelper.GetUiText(UiTextKey.ChallengeStartConfirm),
                    ChallengeTextHelper.GetName(entry.Type)), Label(entry),
                LocalizationHelper.GetUiText(UiTextKey.EpisodeStartOk), LocalizationHelper.GetUiText(UiTextKey.Back),
                () =>
                {
                    Close();
                    _onChallengeChosen.Invoke(entry);
                }));
        }
    }
}
