using System;
using System.Collections.Generic;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace ToriStudio.Framework2D.VContainer
{
    /// <summary>
    /// 全 Presenter 共通の基底。ライフサイクル（Initialize / Dispose）と言語切り替え時の再反映を受け持つ。
    /// OnInitialize で Disposables に入れた購読（R3 なら AddTo(Disposables)）は、Dispose で OnDispose のあとにまとめて解除される。
    /// </summary>
    public abstract class PresenterBase : IDisposable
    {
        private readonly List<IDisposable> _disposables = new List<IDisposable>();
        private bool _isInitialized;

        // R3 の AddTo が ICollection<IDisposable> を受けるので、土台は R3 に依存せずに済む
        protected ICollection<IDisposable> Disposables => _disposables;

        protected abstract void OnInitialize();

        protected virtual void OnDispose()
        {
        }

        // 実装漏れ防止のため abstract にしている。表示するローカライズ文字列が無い Presenter は空実装でよい
        protected abstract void OnLocaleChanged();

        public void Initialize()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            LocalizationSettings.SelectedLocaleChanged += HandleSelectedLocaleChanged;
            OnInitialize();
        }

        public void Dispose()
        {
            if (!_isInitialized) return;
            _isInitialized = false;

            LocalizationSettings.SelectedLocaleChanged -= HandleSelectedLocaleChanged;
            OnDispose();
            DisposeSubscriptions();
        }

        private void DisposeSubscriptions()
        {
            foreach (var disposable in _disposables)
            {
                disposable.Dispose();
            }
            _disposables.Clear();
        }

        // WebGL では切り替え直後は新しい言語のテーブルがまだ無いので、読み込みを待ってから反映する。
        // 待つあいだに Dispose されたら何もしない
        private void HandleSelectedLocaleChanged(Locale locale)
        {
            LocaleTableHelper.WhenTablesReady(() =>
            {
                if (_isInitialized)
                {
                    OnLocaleChanged();
                }
            });
        }
    }
}
