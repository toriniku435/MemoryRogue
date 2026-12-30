using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 横一線から開く・ちらつきながら入る・揺れる・弾む・浮かぶ数字の計算が、調整値どおりの値を返すこと。
    /// </summary>
    public class BattleEffectMotionTests
    {
        [Test]
        public void LineOpen_ScaleGoesFromLineToFull()
        {
            var motion = new LineOpenMotion(0.12f, 0.05f);
            Assert.AreEqual(0.05f, motion.EvaluateScaleY(0f), 1e-5f);
            Assert.AreEqual(1f, motion.EvaluateScaleY(1f), 1e-5f);
        }

        [Test]
        public void LineOpen_FlickersOnlyWhileOpening()
        {
            var motion = new LineOpenMotion(0.12f, 0.05f, flickerAlpha: 0.35f);
            bool sawDim = false;
            for (float t = 0f; t < 0.12f; t += 0.005f)
            {
                float alpha = motion.EvaluateAlpha(0.5f, true, t);
                Assert.That(alpha, Is.EqualTo(0.35f).Or.EqualTo(1f));
                sawDim |= alpha < 1f;
            }
            Assert.IsTrue(sawDim);
            Assert.AreEqual(1f, motion.EvaluateAlpha(1f, true, 0f));
            Assert.AreEqual(1f, motion.EvaluateAlpha(0.5f, false, 0f));
            Assert.AreEqual(0f, motion.EvaluateAlpha(0f, false, 0f));
        }

        [Test]
        public void LineOpen_TickReportsClosedOnce()
        {
            var motion = new LineOpenMotion(0.1f, 0.05f, closeDuration: 0.1f);
            motion.Open();
            Assert.IsFalse(motion.Tick(0.2f));
            Assert.IsTrue(motion.IsFullyOpen);
            motion.Close();
            Assert.IsFalse(motion.Tick(0.05f));
            Assert.IsTrue(motion.Tick(0.1f));
            Assert.IsFalse(motion.Tick(0.1f));
        }

        [Test]
        public void FlickerIn_EndsFullyVisible()
        {
            var flicker = new FlickerInSettings(0.15f, 20f, 0.3f);
            for (float t = 0f; t < 0.15f; t += 0.01f)
            {
                Assert.That(flicker.Evaluate(t), Is.InRange(0f, 1f));
            }
            Assert.AreEqual(0.3f, flicker.Evaluate(0f), 1e-5f);
            Assert.AreEqual(1f, flicker.Evaluate(0.2f));
            Assert.IsTrue(flicker.IsDone(0.15f));
        }

        [Test]
        public void Swing_StaysInRangeOnStepGrid()
        {
            var swing = new SwingSettings(3f, 3f, 7f, 2f);
            for (float t = 0f; t < 2f; t += 0.03f)
            {
                float value = swing.Evaluate(t);
                Assert.That(value, Is.InRange(0f, 6f));
                Assert.AreEqual(0f, Mathf.Repeat(value, 2f), 1e-4f);
            }
        }

        [Test]
        public void ScalePulse_StartsBigAndSettles()
        {
            var pulse = new ScalePulseMotion();
            Assert.AreEqual(1.3f, pulse.Evaluate(0f), 1e-5f);
            Assert.AreEqual(1f, pulse.Evaluate(1f), 1e-5f);
        }

        [Test]
        public void FloatingNumber_FadesInLastFortyPercent()
        {
            Assert.AreEqual(1f, FloatingNumberMotion.EvaluateAlpha(0.6f), 1e-5f);
            Assert.AreEqual(0.5f, FloatingNumberMotion.EvaluateAlpha(0.8f), 1e-5f);
            Assert.AreEqual(0f, FloatingNumberMotion.EvaluateAlpha(1f), 1e-5f);
        }

        [Test]
        public void FloatingText_FormatsSignAndStacksStatuses()
        {
            Assert.AreEqual("-5", UnitFloatingTextMotion.FormatHpDelta(-5));
            Assert.AreEqual("+8", UnitFloatingTextMotion.FormatHpDelta(8));

            var text = new UnitFloatingTextMotion();
            var random = new MotionRandom(1);
            float first = text.NextStatusPosition(10f, random).y;
            float second = text.NextStatusPosition(10.1f, random).y;
            float later = text.NextStatusPosition(20f, random).y;
            // 続けて出たものは 1 段（38）下、間が空けば元の段へ。揺らしは上下 10 まで
            Assert.That(first - second, Is.InRange(38f - 20f, 38f + 20f));
            Assert.That(Mathf.Abs(later - first), Is.LessThanOrEqualTo(20f));
        }
    }
}
