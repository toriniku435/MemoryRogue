using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// カードの登場・退場が、終わった回にちょうど1度だけ知らせ、行き先と見た目を元どおりに残すこと。
    /// ここが狂うと、カードが押せないままになったり、使い回しに返らなくなったりする。
    /// </summary>
    public class CardFlightMotionTests
    {
        private const float Frame = 0.02f;

        private GameObject _object;
        private RectTransform _root;
        private CanvasGroup _group;
        private CardFlightMotion _motion;

        [SetUp]
        public void SetUp()
        {
            _object = new GameObject("Card", typeof(RectTransform), typeof(CanvasGroup));
            _root = (RectTransform)_object.transform;
            _root.localScale = new Vector3(0.85f, 0.85f, 1f);
            _group = _object.GetComponent<CanvasGroup>();
            _motion = new CardFlightMotion();
            SetField("_root", _root);
            SetField("_canvasGroup", _group);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_object);
        }

        [Test]
        public void Untouched_IsNotMoved()
        {
            _root.anchoredPosition = new Vector2(30f, 40f);

            Assert.AreEqual(CardFlightEvent.None, _motion.Tick(Frame, 0f));
            Assert.AreEqual(new Vector2(30f, 40f), _root.anchoredPosition);
        }

        [Test]
        public void Enter_IsToldOnce_AndEndsAtTheLatestDestination()
        {
            _motion.ResetForReuse();
            _motion.PlayEnter(Vector2.zero, new Vector2(100f, 0f), delay: 0.1f);
            Assert.AreEqual(0f, _group.alpha, "出番を待つ間は見えない");

            _motion.MoveTo(new Vector2(200f, 0f));

            Assert.AreEqual(1, CountEvents(CardFlightEvent.Entered, 1f));
            Assert.AreEqual(new Vector2(200f, 0f), _root.anchoredPosition);
            Assert.AreEqual(0.85f, _root.localScale.y, 1e-4f);
            Assert.AreEqual(1f, _group.alpha);
        }

        [Test]
        public void Exit_IsToldOnce_AndIgnoresMovesOnTheWay()
        {
            _motion.ResetForReuse();
            _motion.PlayExit(new Vector2(0f, 300f), withFlash: false, delay: 0f);
            _motion.MoveTo(new Vector2(-500f, 0f));

            Assert.IsTrue(_motion.IsExiting);
            Assert.AreEqual(1, CountEvents(CardFlightEvent.Exited, 1f));
            Assert.IsFalse(_motion.IsExiting);
            Assert.AreEqual(new Vector2(0f, 300f), _root.anchoredPosition);
        }

        [Test]
        public void ExitWithFlash_TakesLonger()
        {
            Assert.Greater(ExitTime(withFlash: true), ExitTime(withFlash: false));
        }

        [Test]
        public void ResetForReuse_RestoresTheLookLeftByAnExit()
        {
            _motion.ResetForReuse();
            _motion.PlayExit(new Vector2(0f, 300f), withFlash: true, delay: 0f);
            CountEvents(CardFlightEvent.Exited, 1f);

            _motion.ResetForReuse();

            Assert.AreEqual(1f, _group.alpha);
            Assert.AreEqual(new Vector3(0.85f, 0.85f, 1f), _root.localScale);
        }

        private int CountEvents(CardFlightEvent expected, float seconds)
        {
            int count = 0;
            for (float t = 0f; t < seconds; t += Frame)
            {
                if (_motion.Tick(Frame, t) == expected)
                {
                    count++;
                }
            }
            return count;
        }

        private float ExitTime(bool withFlash)
        {
            _motion.ResetForReuse();
            _motion.PlayExit(new Vector2(0f, 300f), withFlash, delay: 0f);
            float time = 0f;
            while (_motion.IsExiting && time < 5f)
            {
                _motion.Tick(Frame, time);
                time += Frame;
            }
            return time;
        }

        private void SetField(string name, object value)
        {
            typeof(CardFlightMotion)
                .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
                .SetValue(_motion, value);
        }
    }
}
