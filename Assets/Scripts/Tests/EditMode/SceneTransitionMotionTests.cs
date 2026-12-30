using NUnit.Framework;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// シーン遷移の帯の位置: 覆うときは入ってくる側の画面外から定位置へ、明けるときは定位置から反対側の画面外へ動くこと。
    /// </summary>
    public class SceneTransitionMotionTests
    {
        private const float Width = 1920f;

        [Test]
        public void Covering_StartsOutsideOnItsSideAndEndsInPlace()
        {
            Assert.AreEqual(-Width, SceneTransitionMotion.SliceOffset(0f, -1f, Width, covering: true), 1e-3f);
            Assert.AreEqual(Width, SceneTransitionMotion.SliceOffset(0f, 1f, Width, covering: true), 1e-3f);
            Assert.AreEqual(0f, SceneTransitionMotion.SliceOffset(1f, -1f, Width, covering: true), 1e-3f);
        }

        [Test]
        public void Revealing_StartsInPlaceAndLeavesOnTheOppositeSide()
        {
            Assert.AreEqual(0f, SceneTransitionMotion.SliceOffset(0f, -1f, Width, covering: false), 1e-3f);
            Assert.AreEqual(Width, SceneTransitionMotion.SliceOffset(1f, -1f, Width, covering: false), 1e-3f);
            Assert.AreEqual(-Width, SceneTransitionMotion.SliceOffset(1f, 1f, Width, covering: false), 1e-3f);
        }

        [Test]
        public void Progress_IsClampedBeforeTheStartAndAfterTheEnd()
        {
            Assert.AreEqual(
                SceneTransitionMotion.SliceOffset(0f, 1f, Width, true),
                SceneTransitionMotion.SliceOffset(-0.5f, 1f, Width, true),
                1e-3f);
            Assert.AreEqual(
                SceneTransitionMotion.SliceOffset(1f, 1f, Width, false),
                SceneTransitionMotion.SliceOffset(float.MaxValue, 1f, Width, false),
                1e-3f);
        }
    }
}
