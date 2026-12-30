using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 格子の並べ方が、どの個数でも枠に収まり、上から順に中央へ寄ること。
    /// </summary>
    public class GridFitHelperTests
    {
        private static readonly Vector2 Area = new Vector2(1200f, 600f);
        private static readonly Vector2 ItemSize = new Vector2(200f, 300f);
        private const float Spacing = 18f;
        private const float MaxScale = 0.8f;

        [Test]
        public void EveryItem_StaysInsideTheArea([Values(1, 2, 3, 5, 7, 12, 30, 41)] int count)
        {
            float scale = GridFitHelper.FitScale(count, Area, ItemSize, Spacing, MaxScale, out int columns);
            Assert.That(scale, Is.InRange(0.01f, MaxScale));

            Vector2 size = ItemSize * scale;
            for (int i = 0; i < count; i++)
            {
                Vector2 position = GridFitHelper.PositionOf(i, count, columns, size, Spacing);
                Assert.LessOrEqual(Mathf.Abs(position.x) + size.x / 2f, Area.x / 2f + 0.01f, $"{i} 番目の横");
                Assert.LessOrEqual(Mathf.Abs(position.y) + size.y / 2f, Area.y / 2f + 0.01f, $"{i} 番目の縦");
            }
        }

        [Test]
        public void FewItems_StopAtTheMaxScale()
        {
            Assert.AreEqual(
                MaxScale,
                GridFitHelper.FitScale(1, Area, ItemSize, Spacing, MaxScale, out int columns),
                1e-4f);
            Assert.AreEqual(1, columns);
        }

        [Test]
        public void ShortLastRow_IsCentered()
        {
            var size = new Vector2(100f, 100f);
            Assert.AreEqual(new Vector2(-110f, 55f), GridFitHelper.PositionOf(0, 4, 3, size, 10f));
            Assert.AreEqual(new Vector2(0f, -55f), GridFitHelper.PositionOf(3, 4, 3, size, 10f));
        }

        [Test]
        public void NoItems_DoNotBreak()
        {
            Assert.DoesNotThrow(() => GridFitHelper.FitScale(0, Area, ItemSize, Spacing, MaxScale, out _));
        }
    }
}
