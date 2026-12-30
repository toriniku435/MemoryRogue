using System;
using System.Collections.Generic;
using UnityEngine;

namespace ToriStudio.Tutorials
{
    /// <summary>
    /// チュートリアルの入口。手順を流し（Play）、出来事で先へ進め（Raise）、実行時にできる目印の引き方を受け付ける。
    /// 画面と文言はゲームが Initialize で渡す。ゲームの出来事を知らず、名前を受け取るだけ。
    /// </summary>
    public sealed class TutorialFacade : IDisposable
    {
        // 「HandCard:Attack」のように、実行時にできる目印は「接頭辞:名前」で指す
        public const char AnchorPrefixSeparator = ':';

        private TutorialService _service;

        public void Initialize(ITutorialView view, ITutorialTextSource texts)
        {
            Dispose();
            _service = new TutorialService(view, texts);
        }

        // 流し終えたら onEnded（true: 最後まで進んだ、false: スキップした）。返した IDisposable を Dispose すると途中でも片付く。
        // confirmSkip: スキップを確かめる（スキップなら第1引数、やめたら第2引数を呼ぶ）。null ならすぐスキップする
        public IDisposable Play(
            IReadOnlyList<TutorialStep> steps,
            Action<bool> onEnded,
            Action<Action, Action> confirmSkip = null)
        {
            if (steps == null)
            {
                onEnded?.Invoke(true);
                return null;
            }
            if (_service == null)
            {
                Debug.LogError("チュートリアルの画面がありません（起動前）。チュートリアルを飛ばします");
                onEnded?.Invoke(false);
                return null;
            }
            return _service.Play(steps, onEnded, confirmSkip);
        }

        // ゲームの側はチュートリアルが流れているかを知らず、名前を投げるだけでよい
        public void Raise(string eventName)
        {
            _service?.Raise(eventName);
        }

        // 「接頭辞:名前」の目印を引く関数を登録する。戻り値を Dispose すると外れる
        public IDisposable RegisterAnchorResolver(string prefix, Func<string, RectTransform> resolver)
        {
            if (_service == null) return EmptyRegistration.Instance;
            return _service.RegisterResolver(prefix, resolver);
        }

        public void Dispose()
        {
            _service?.Dispose();
            _service = null;
        }

        /// <summary>
        /// Initialize の前に登録されたときに返す、何もしない登録。
        /// </summary>
        private sealed class EmptyRegistration : IDisposable
        {
            public static readonly EmptyRegistration Instance = new EmptyRegistration();

            public void Dispose()
            {
            }
        }
    }
}
