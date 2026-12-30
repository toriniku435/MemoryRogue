using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Common/Foundation/VisualMotion の Settings が、持っている調整値どおりの範囲を返すこと。
    /// </summary>
    public class VisualMotionSettingsTests
    {
        [Test]
        public void Pulse_StaysBetweenMinAndOne()
        {
            var wave = new PulseSettings(PulseShape.Wave, 5f, 0.55f);
            var bounce = new PulseSettings(PulseShape.Bounce, 3f, 0.6f);
            for (float t = 0f; t < 3f; t += 0.05f)
            {
                Assert.That(wave.Evaluate(t), Is.InRange(0.55f, 1f));
                Assert.That(bounce.Evaluate(t), Is.InRange(0.6f, 1f));
            }
            Assert.AreEqual(0.6f, bounce.Evaluate(0f), 1e-5f);
        }

        [Test]
        public void Flicker_ReturnsDimOrFull()
        {
            var flicker = new FlickerSettings(0.5f, 0.25f);
            var random = new MotionRandom(3);
            bool sawDim = false;
            bool sawFull = false;
            for (int i = 0; i < 100; i++)
            {
                float alpha = flicker.Evaluate(random);
                Assert.That(alpha, Is.EqualTo(0.25f).Or.EqualTo(1f));
                sawDim |= alpha < 1f;
                sawFull |= alpha >= 1f;
            }
            Assert.IsTrue(sawDim && sawFull);
            Assert.AreEqual(1f, new FlickerSettings(0f, 0.25f).Evaluate(random));
        }

        [Test]
        public void Ghost_AlternatesSidesWithinRate()
        {
            var ghosts = new GhostSettings(new Vector2(10f, 0f), 0.5f, 1.5f);
            var random = new MotionRandom(5);
            for (int i = 0; i < 50; i++)
            {
                var offset = ghosts.Evaluate(i, random);
                Assert.That(Mathf.Abs(offset.x), Is.InRange(5f, 15f));
                Assert.AreEqual(i % 2 == 0, offset.x < 0f);
                Assert.AreEqual(0f, offset.y);
            }
        }

        [Test]
        public void NoiseBar_ScalesRangesAndPicksAColor()
        {
            var noise = new NoiseBarSettings(
                1f,
                new Vector2(-0.3f, 0.3f),
                new Vector2(-0.5f, 0.5f),
                new Vector2(0.2f, 0.7f),
                new Vector2(4f, 14f));
            var colors = new[] { Color.cyan, Color.magenta };
            var area = new Vector2(1000f, 600f);
            var random = new MotionRandom(9);
            for (int i = 0; i < 100; i++)
            {
                Assert.IsTrue(noise.TryScatter(area, new Vector2(area.x, 1f), colors, out var bar, random));
                Assert.That(bar.Position.x, Is.InRange(-300f, 300f));
                Assert.That(bar.Position.y, Is.InRange(-300f, 300f));
                Assert.That(bar.Size.x, Is.InRange(200f, 700f));
                Assert.That(bar.Size.y, Is.InRange(4f, 14f));
                Assert.That(bar.Color.a, Is.InRange(0.5f, 0.9f));
                Assert.IsTrue(Mathf.Approximately(bar.Color.r, 0f) || Mathf.Approximately(bar.Color.r, 1f));
            }

            var hidden = new NoiseBarSettings(0f, Vector2.zero, Vector2.zero, Vector2.one, Vector2.one);
            Assert.IsFalse(hidden.TryScatter(Vector2.one, Vector2.one, null, out _, random));
        }
    }
}
