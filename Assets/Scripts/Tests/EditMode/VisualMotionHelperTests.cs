using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Common.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// Common/Foundation/VisualMotion の Helper の値と、演出の乱数が MotionRandom を通っていること。
    /// UnityEngine.Random を直接使ってもコンパイルは通るので、ソースを見張る
    /// </summary>
    public class VisualMotionHelperTests
    {
        [Test]
        public void Easing_StartsAtZeroAndEndsAtOne()
        {
            foreach (var ease in new System.Func<float, float>[] { EasingHelper.OutQuad, EasingHelper.OutCubic, EasingHelper.InQuad, EasingHelper.SmoothStep })
            {
                Assert.AreEqual(0f, ease.Invoke(0f), 1e-6f);
                Assert.AreEqual(1f, ease.Invoke(1f), 1e-6f);
            }
            Assert.Greater(EasingHelper.OutQuad(0.5f), 0.5f);
            Assert.Less(EasingHelper.InQuad(0.5f), 0.5f);
            Assert.AreEqual(0.5f, EasingHelper.SmoothStep(0.5f), 1e-6f);
        }

        [Test]
        public void LineSegment_ConnectsBothEnds()
        {
            LineSegmentHelper.Between(
                new Vector2(10f, 0f),
                new Vector2(10f, 40f),
                out var center,
                out float length,
                out float angle);
            Assert.AreEqual(new Vector2(10f, 20f), center);
            Assert.AreEqual(40f, length, 1e-4f);
            Assert.AreEqual(90f, angle, 1e-4f);
        }

        [Test]
        public void MotionTime_CapsLongFrames()
        {
            Assert.AreEqual(0.01f, MotionTimeHelper.Cap(0.01f), 1e-6f);
            Assert.AreEqual(MotionTimeHelper.MaxFrameTime, MotionTimeHelper.Cap(1f), 1e-6f);
            Assert.AreEqual(0.05f, MotionTimeHelper.Cap(1f, 0.05f), 1e-6f);
        }

        [Test]
        public void PixelSnap_SnapsToGridAndLandsExactly()
        {
            Assert.AreEqual(8f, PixelSnapHelper.Snap(9f, 4f), 1e-6f);
            Assert.AreEqual(9.3f, PixelSnapHelper.Snap(9.3f, 0f), 1e-6f);
            Assert.AreEqual(13f, PixelSnapHelper.SnapToward(12.2f, 1f, 4f), 1e-6f);

            var from = new Vector2(0f, 0f);
            var to = new Vector2(10.5f, -3.3f);
            Assert.AreEqual(to, PixelSnapHelper.SteppedLerp(from, to, 1f, 4f));
            var mid = PixelSnapHelper.SteppedLerp(from, to, 0.5f, 4f) - to;
            Assert.AreEqual(0f, Mathf.Repeat(mid.x, 4f), 1e-4f);
        }

        [Test]
        public void Pulse_StaysInRange()
        {
            for (float t = 0f; t < 3f; t += 0.07f)
            {
                Assert.That(PulseHelper.Wave01(t, 5f), Is.InRange(0f, 1f));
                Assert.That(PulseHelper.Bounce01(t, 5f), Is.InRange(0f, 1f));
                Assert.That(PulseHelper.Cycle01(t, 5f), Is.InRange(0f, 1f));
            }
            Assert.AreEqual(1f, PulseHelper.Swell(0.5f), 1e-6f);
            Assert.IsTrue(PulseHelper.Blink(0.01f, 10f));
            Assert.IsFalse(PulseHelper.Blink(0.06f, 10f));
        }

        [Test]
        public void CrtLine_OpensFromTheLine()
        {
            Assert.AreEqual(0.05f, CrtLineHelper.OpenScale(0f, 0.05f), 1e-6f);
            Assert.AreEqual(1f, CrtLineHelper.OpenScale(1f, 0.05f), 1e-6f);
        }

        [Test]
        public void Glitch_StaysWithinAmountAndRepeatsWithSeed()
        {
            var random = new MotionRandom(1);
            for (int i = 0; i < 200; i++)
            {
                Assert.That(GlitchHelper.Jitter(3f, random), Is.InRange(-3f, 3f));
                Assert.LessOrEqual(GlitchHelper.Shake(2f, random).magnitude, 2f + 1e-4f);
                var tremble = GlitchHelper.Tremble(2f, random);
                Assert.That(tremble.x, Is.InRange(-2f, 2f));
                Assert.That(tremble.y, Is.InRange(-2f, 2f));
                Assert.That(GlitchHelper.Flicker(0.5f, 0.3f, random), Is.EqualTo(0.3f).Or.EqualTo(1f));
                Assert.That(GlitchHelper.StepNoise(i), Is.InRange(-1f, 1f));
            }
            Assert.Less(GlitchHelper.GhostOffset(0, 10f, 0.5f, 1.5f, random), 0f);
            Assert.Greater(GlitchHelper.GhostOffset(1, 10f, 0.5f, 1.5f, random), 0f);
            Assert.AreEqual(GlitchHelper.StepNoise(7), GlitchHelper.StepNoise(7));

            var a = new MotionRandom(42);
            var b = new MotionRandom(42);
            Assert.AreEqual(a.Value, b.Value);
            Assert.AreEqual(a.Range(0, 10), b.Range(0, 10));
        }

        [Test]
        public void NoScriptUsesUnityRandom()
        {
            var pattern = new Regex(@"(?<![\w.])(UnityEngine\.)?Random\.(value|Range|insideUnitCircle|insideUnitSphere|onUnitSphere|rotation|ColorHSV)\b");
            var offenders = new List<string>();
            foreach (var path in Directory.GetFiles(
                Path.Combine(Application.dataPath, "Scripts"),
                "*.cs",
                SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(path);
                for (int i = 0; i < lines.Length; i++)
                {
                    if (pattern.IsMatch(lines[i]))
                    {
                        offenders.Add($"{Path.GetFileName(path)}:{i + 1}");
                    }
                }
            }
            Assert.IsEmpty(offenders, "演出の乱数は MotionRandom / GlitchHelper から引く: " + string.Join(", ", offenders));
        }

        [Test]
        public void TextScramble_KeepsLengthAndWhitespaceAndFinishesOnTheMessage()
        {
            var builder = new System.Text.StringBuilder();
            var random = new MotionRandom(1);
            string message = "AB CD";
            string half = TextScrambleHelper.Decode(message, 0.4f, builder, random: random);
            Assert.AreEqual(message.Length, half.Length);
            Assert.AreEqual("AB", half.Substring(0, 2));
            Assert.AreEqual(' ', half[2]);
            Assert.AreEqual(message, TextScrambleHelper.Decode(message, 1f, builder, random: random));
        }

        [Test]
        public void TextScrambleLocked_KeepsTheLockedPrefix()
        {
            var builder = new System.Text.StringBuilder();
            string text = TextScrambleHelper.DecodeLocked("SSS", 2, 5, "#%&", builder, new MotionRandom(1));
            Assert.AreEqual(3, text.Length);
            Assert.AreEqual("SS", text.Substring(0, 2));
            StringAssert.Contains(text[2].ToString(), "#%&");
            Assert.AreEqual("SSS", TextScrambleHelper.DecodeLocked("SSS", 3, 5, "#%&", builder));
        }
    }
}
