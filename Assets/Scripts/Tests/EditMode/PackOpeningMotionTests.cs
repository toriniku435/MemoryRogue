using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 開封演出の Motion の計算（部品に触らない部分）が、段と段階に沿って強くなること。
    /// </summary>
    public class PackOpeningMotionTests
    {
        [Test]
        public void Glow_IsWeakWhileInsertingAndStrongestOnRelease()
        {
            var glow = new PackGlowMotion();
            for (float t = 0f; t < 2f; t += 0.1f)
            {
                var insert = glow.Evaluate(0, PackGlowStage.Insert, t);
                var charge = glow.Evaluate(0, PackGlowStage.Charge, t);
                var release = glow.Evaluate(0, PackGlowStage.Release, t);
                Assert.LessOrEqual(insert.GlowAlpha, charge.GlowAlpha);
                Assert.LessOrEqual(charge.GlowAlpha, release.GlowAlpha);
                Assert.That(release.GlowAlpha, Is.InRange(0f, 1f));
                Assert.That(charge.CoreAlpha, Is.InRange(0.6f, 1f));
                Assert.That(charge.SocketAlpha, Is.InRange(0.35f, 0.65f));
            }
            Assert.Greater(
                glow.Evaluate(2, PackGlowStage.Charge, 0f).GlowScale,
                glow.Evaluate(0, PackGlowStage.Charge, 0f).GlowScale);
        }

        [Test]
        public void Rings_GrowWithTier()
        {
            Assert.AreEqual(0.4f, PackRingMotion.Scale(0f, 0), 1e-5f);
            Assert.Greater(PackRingMotion.Scale(1f, 2), PackRingMotion.Scale(1f, 0));
        }

        [Test]
        public void LoadProgress_RunsFromZeroToOneAndNeverGoesBack()
        {
            Assert.AreEqual(0f, PackOpeningPacingHelper.LoadProgress(0f), 1e-6f);
            Assert.AreEqual(1f, PackOpeningPacingHelper.LoadProgress(1f), 1e-6f);
            float previous = 0f;
            for (float p = 0f; p <= 1f; p += 0.05f)
            {
                float progress = PackOpeningPacingHelper.LoadProgress(p);
                Assert.GreaterOrEqual(progress, previous);
                previous = progress;
            }
        }

        [Test]
        public void TierColors_RainbowOnlyForEpic()
        {
            var colors = new PackTierColors();
            Assert.AreEqual(Color.cyan, colors.Evaluate(Color.cyan, 0, 0f));
            Assert.AreEqual(Color.cyan, colors.Evaluate(Color.cyan, 1, 1.3f));
            Assert.AreNotEqual(colors.Evaluate(Color.yellow, 2, 0f), colors.Evaluate(Color.yellow, 2, 0.5f));
        }
    }
}
