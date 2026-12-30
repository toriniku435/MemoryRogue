using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// TutorialFacade の中身: 流している手順（一度に1つ）、出来事の受け渡し、目印の ID から強調する場所を引くこと。
    /// 画面と文言は Initialize で受け取ったものを使い、自分では作らない。
    /// </summary>
    internal sealed class TutorialService
    {
        private readonly ITutorialView _view;
        private readonly ITutorialTextSource _texts;
        private readonly Dictionary<string, Func<string, RectTransform>> _resolvers =
            new Dictionary<string, Func<string, RectTransform>>();
        private TutorialSession _current;

        public TutorialService(ITutorialView view, ITutorialTextSource texts)
        {
            _view = view;
            _texts = texts;
        }

        public IDisposable Play(
            IReadOnlyList<TutorialStep> steps,
            Action<bool> onEnded,
            Action<Action, Action> confirmSkip)
        {
            // 画面は1つなので、同時に流せる手順も1つ
            if (_current != null && !_current.IsDisposed)
            {
                Debug.LogWarning("前のチュートリアルが片付けられていないので、片付けてから始めます");
                _current.Dispose();
            }

            _current = new TutorialSession(new TutorialRunner(steps), _view, _texts, Find, onEnded, confirmSkip);
            _current.Start();
            return _current;
        }

        public void Raise(string eventName)
        {
            _current?.HandleEvent(eventName);
        }

        public IDisposable RegisterResolver(string prefix, Func<string, RectTransform> resolver)
        {
            _resolvers[prefix] = resolver;
            return new Registration(() =>
            {
                if (_resolvers.TryGetValue(prefix, out var current) && current == resolver)
                {
                    _resolvers.Remove(prefix);
                }
            });
        }

        public RectTransform Find(string anchorId)
        {
            if (string.IsNullOrEmpty(anchorId)) return null;

            int separator = anchorId.IndexOf(TutorialFacade.AnchorPrefixSeparator);
            if (separator <= 0) return TutorialAnchorRegistry.Find(anchorId);

            string prefix = anchorId.Substring(0, separator);
            return _resolvers.TryGetValue(
                prefix,
                out var resolver) ? resolver.Invoke(anchorId.Substring(separator + 1)) : null;
        }

        public void Dispose()
        {
            _current?.Dispose();
            _current = null;
            _resolvers.Clear();
        }

        /// <summary>
        /// 解決する関数の登録1つ。Dispose で外す。
        /// </summary>
        private sealed class Registration : IDisposable
        {
            private Action _onDispose;

            public Registration(Action onDispose)
            {
                _onDispose = onDispose;
            }

            public void Dispose()
            {
                _onDispose?.Invoke();
                _onDispose = null;
            }
        }
    }
}
