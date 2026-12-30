using System.Collections;
using NUnit.Framework;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.TestTools;
using ToriStudio.Framework2D.VContainer;

namespace ToriStudio.MemoryRogue.Tests.PlayMode
{
    /// <summary>
    /// PresenterBaseのロケール購読/解除を検証する。LocalizationSettingsの初期化(Addressables経由)が要るためPlayMode。
    /// </summary>
    public sealed class PresenterBasePlayModeTests
    {
        /// <summary>
        /// 言語の変更と後片付けの呼ばれ方を記録する Presenter（テスト用）。
        /// </summary>
        private sealed class SpyPresenter : PresenterBase
        {
            public int InitializeCount;
            public int DisposeCount;
            public int LocaleChangedCount;

            protected override void OnInitialize()
            {
                InitializeCount++;
            }

            protected override void OnDispose()
            {
                DisposeCount++;
            }

            protected override void OnLocaleChanged()
            {
                LocaleChangedCount++;
            }
        }

        private Locale _originalLocale;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return LocalizationSettings.InitializationOperation;
            _originalLocale = LocalizationSettings.SelectedLocale;

            // 切り替え前の言語を固定しておく(同じロケールを代入しても変更イベントは飛ばないため)
            yield return ChangeLocale("ja");
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            LocalizationSettings.SelectedLocale = _originalLocale;
            yield return null;
        }

        [UnityTest]
        public IEnumerator OnLocaleChanged_RunsWhileInitialized_AndStopsAfterDispose()
        {
            var presenter = new SpyPresenter();
            presenter.Initialize();
            Assert.AreEqual(1, presenter.InitializeCount);
            Assert.AreEqual(0, presenter.LocaleChangedCount);

            yield return ChangeLocale("en");
            Assert.AreEqual(1, presenter.LocaleChangedCount);

            presenter.Dispose();
            Assert.AreEqual(1, presenter.DisposeCount);

            // Disposeで購読解除できていないと、ここでカウントが増えてしまう
            yield return ChangeLocale("ja");
            Assert.AreEqual(1, presenter.LocaleChangedCount);
        }

        [UnityTest]
        public IEnumerator InitializeAndDispose_AreIdempotent()
        {
            var presenter = new SpyPresenter();
            presenter.Initialize();
            presenter.Initialize();
            Assert.AreEqual(1, presenter.InitializeCount);

            presenter.Dispose();
            presenter.Dispose();
            Assert.AreEqual(1, presenter.DisposeCount);

            yield return ChangeLocale("en");
            Assert.AreEqual(0, presenter.LocaleChangedCount);
        }

        // 変更イベントは新しい言語のテーブルを読み終えてから、コルーチンで飛ぶ。読み込みを待ち、さらに1フレーム待つ
        private IEnumerator ChangeLocale(string code)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale(code);
            yield return LocalizationSettings.InitializationOperation;
            yield return null;
        }
    }
}
