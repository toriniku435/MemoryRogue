using System;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// 1つの手順を流している間の、手順（TutorialRunner）と画面（ITutorialView）のつなぎ。出来事を手順へ渡し、
    /// 手が変わるたびに文言を出す。終わったら onEnded を呼び、Dispose で画面を空に戻す（常駐なので壊さない）。
    /// </summary>
    internal sealed class TutorialSession : IDisposable
    {
        private readonly TutorialRunner _runner;
        private readonly ITutorialView _view;
        private readonly ITutorialTextSource _texts;
        private readonly Func<string, RectTransform> _findAnchor;
        private readonly Action<bool> _onEnded;
        private readonly Action<Action, Action> _confirmSkip;
        private bool _confirmingSkip;

        public bool IsDisposed { get; private set; }

        public TutorialSession(
            TutorialRunner runner,
            ITutorialView view,
            ITutorialTextSource texts,
            Func<string, RectTransform> findAnchor,
            Action<bool> onEnded,
            Action<Action, Action> confirmSkip)
        {
            _runner = runner;
            _view = view;
            _texts = texts;
            _findAnchor = findAnchor;
            _onEnded = onEnded;
            _confirmSkip = confirmSkip;
        }

        public void Start()
        {
            _runner.OnStepChanged += ShowStep;
            _runner.OnFinished += HandleFinished;
            _view.NextRequested += _runner.Next;
            _view.SkipRequested += HandleSkipRequested;
            _texts.Changed += HandleTextsChanged;
            ApplyLabels();
            _runner.Start();
        }

        public void HandleEvent(string eventName)
        {
            if (IsDisposed) return;
            _runner.HandleEvent(eventName);
        }

        public void Dispose()
        {
            if (IsDisposed) return;
            IsDisposed = true;
            _runner.OnStepChanged -= ShowStep;
            _runner.OnFinished -= HandleFinished;
            _view.NextRequested -= _runner.Next;
            _view.SkipRequested -= HandleSkipRequested;
            _texts.Changed -= HandleTextsChanged;
            _view.Clear();
        }

        private void HandleTextsChanged()
        {
            ApplyLabels();
            if (_runner.Current != null && !_runner.IsFinished)
            {
                ShowStep(_runner.Current);
            }
        }

        private void ApplyLabels()
        {
            _view.SetLabels(_texts.SkipLabel, _texts.NextHint);
        }

        private void ShowStep(TutorialStep step)
        {
            if (!step.HasText)
            {
                _view.HideStep();
                return;
            }

            string anchorId = step.AnchorId;
            Func<RectTransform> target = step.HasAnchor ? () => _findAnchor.Invoke(anchorId) : (Func<RectTransform>)null;
            _view.ShowStep(
                target,
                _texts.GetStepText(step),
                step.BubbleSide,
                clickToAdvance: step.Advance == TutorialAdvance.Click,
                counter: $"{_runner.CountTextStepsUpTo(_runner.Index)} / {_runner.CountTextStepsUpTo(_runner.Count - 1)}");
        }

        // 確かめる先があれば、画面を引っ込めて尋ね、答えを待つ
        private void HandleSkipRequested()
        {
            if (_confirmSkip == null)
            {
                _runner.Skip();
                return;
            }
            if (_confirmingSkip) return;

            _confirmingSkip = true;
            _view.SetSuspended(true);
            _confirmSkip.Invoke(
                () =>
                {
                    if (IsDisposed) return;
                    _confirmingSkip = false;
                    _view.SetSuspended(false);
                    _runner.Skip();
                },
                () =>
                {
                    if (IsDisposed) return;
                    _confirmingSkip = false;
                    _view.SetSuspended(false);
                });
        }

        private void HandleFinished(bool completed)
        {
            _view.HideStep();
            _onEnded?.Invoke(completed);
        }
    }
}
