using System;
using NUnit.Framework;
using UnityEngine;

namespace ToriStudio.Tutorials.Tests.EditMode
{
    /// <summary>
    /// TutorialFacade が手順を画面と文言につなぐこと: 出す・出来事で進む・スキップを確かめる・途中で片付ける。
    /// </summary>
    public sealed class TutorialFacadeTests
    {
        private FakeView _view;
        private FakeTexts _texts;
        private TutorialFacade _facade;

        [SetUp]
        public void SetUp()
        {
            _view = new FakeView();
            _texts = new FakeTexts();
            _facade = new TutorialFacade();
            _facade.Initialize(_view, _texts);
        }

        [TearDown]
        public void TearDown()
        {
            _facade.Dispose();
        }

        [Test]
        public void Play_ShowsTheFirstStep_WithItsTextAndCounter()
        {
            _facade.Play(new[] { Click("A"), Click("B") }, null);

            Assert.AreEqual("text:A", _view.Text);
            Assert.AreEqual("1 / 2", _view.Counter);
            Assert.AreEqual("skip", _view.Skip);
        }

        [Test]
        public void Raise_AdvancesAnEventStep_AndEndsCompleted()
        {
            bool? completed = null;
            _facade.Play(new[] { WaitFor("Queued"), Click("B") }, c => completed = c);

            _facade.Raise("Other");
            Assert.AreEqual("text:Wait", _view.Text);
            _facade.Raise("Queued");
            Assert.AreEqual("text:B", _view.Text);
            _view.RequestNext();

            Assert.AreEqual(true, completed);
        }

        // 確かめている間は画面を引っ込め、やめたら同じ手に戻る
        [Test]
        public void Skip_AsksFirst_AndOnlyTheOkSkips()
        {
            bool? completed = null;
            Action ok = null;
            Action cancel = null;
            _facade.Play(new[] { Click("A") }, c => completed = c, (o, c) =>
            {
                ok = o;
                cancel = c;
            });

            _view.RequestSkip();
            Assert.IsTrue(_view.Suspended);
            cancel.Invoke();
            Assert.IsFalse(_view.Suspended);
            Assert.IsNull(completed);

            _view.RequestSkip();
            ok.Invoke();
            Assert.AreEqual(false, completed);
        }

        [Test]
        public void Dispose_ClearsTheView_AndIgnoresLaterEvents()
        {
            bool? completed = null;
            var session = _facade.Play(new[] { WaitFor("Queued") }, c => completed = c);

            session.Dispose();
            _facade.Raise("Queued");

            Assert.IsTrue(_view.Cleared);
            Assert.IsNull(completed);
        }

        [Test]
        public void TextsChanged_ShowsTheCurrentStepAgain()
        {
            _facade.Play(new[] { Click("A") }, null);

            _texts.Prefix = "new:";
            _texts.RaiseChanged();

            Assert.AreEqual("new:A", _view.Text);
        }

        [Test]
        public void Anchor_WithAPrefix_IsFoundThroughItsResolver()
        {
            var target = new GameObject("Target", typeof(RectTransform)).GetComponent<RectTransform>();
            try
            {
                using (_facade.RegisterAnchorResolver("Hand", name => name == "Attack" ? target : null))
                {
                    _facade.Play(new[] { new TutorialStep("Hand:Attack", "A") }, null);
                    Assert.AreSame(target, _view.Target.Invoke());
                }
                Assert.IsNull(_view.Target.Invoke());
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(target.gameObject);
            }
        }

        [Test]
        public void Play_WithoutSteps_EndsCompletedAtOnce()
        {
            bool? completed = null;

            Assert.IsNull(_facade.Play(null, c => completed = c));
            Assert.AreEqual(true, completed);
        }

        private TutorialStep Click(string key) => new TutorialStep(null, key);

        private TutorialStep WaitFor(string eventName) => new TutorialStep(
            null,
            "Wait",
            TutorialAdvance.Event,
            eventName);

        /// <summary>
        /// 出されたものを覚えておく画面。
        /// </summary>
        private sealed class FakeView : ITutorialView
        {
            public event Action NextRequested;

            public event Action SkipRequested;

            public string Text { get; private set; }
            public string Counter { get; private set; }
            public string Skip { get; private set; }
            public Func<RectTransform> Target { get; private set; }
            public bool Suspended { get; private set; }
            public bool Cleared { get; private set; }

            public void SetLabels(string skip, string next)
            {
                Skip = skip;
            }

            public void ShowStep(
                Func<RectTransform> target,
                string text,
                TutorialBubbleSide side,
                bool clickToAdvance,
                string counter)
            {
                Target = target;
                Text = text;
                Counter = counter;
            }

            public void HideStep()
            {
            }

            public void Clear()
            {
                Cleared = true;
            }

            public void SetSuspended(bool suspended)
            {
                Suspended = suspended;
            }

            public void RequestNext() => NextRequested?.Invoke();

            public void RequestSkip() => SkipRequested?.Invoke();
        }

        /// <summary>
        /// キーに接頭辞を付けて返す文言。
        /// </summary>
        private sealed class FakeTexts : ITutorialTextSource
        {
            public event Action Changed;

            public string Prefix { get; set; } = "text:";
            public string SkipLabel => "skip";
            public string NextHint => "next";

            public string GetStepText(TutorialStep step) => Prefix + step.TextKey;

            public void RaiseChanged() => Changed?.Invoke();
        }
    }
}
