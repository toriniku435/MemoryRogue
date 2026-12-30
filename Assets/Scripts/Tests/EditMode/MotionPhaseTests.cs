using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.VisualMotion;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// 段階を持つ Motion が、終わりや節目をちょうど1度ずつ、決まった順に知らせること。
    /// View はこの知らせだけで続き（閉じた・着いた・めくれた・開封の結果）へ進むので、抜けると画面が止まる。
    /// </summary>
    public class MotionPhaseTests
    {
        private const float Frame = 0.02f;

        private readonly List<GameObject> _objects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var created in _objects)
            {
                Object.DestroyImmediate(created);
            }
            _objects.Clear();
        }

        [Test]
        public void Window_ClosesAfterVanishing_AndReturnsToTheOpenLook()
        {
            var window = CreateRect();
            var motion = new WindowFrameMotion();
            Set(motion, "_window", window);
            motion.PlayOpen();
            Collect(1f, dt => motion.Tick(dt));

            motion.PlayClose();
            Assert.IsTrue(motion.IsClosing);
            var events = Collect(1f, dt => motion.Tick(dt)).Where(e => e != WindowFrameEvent.None);

            CollectionAssert.AreEqual(new[] { WindowFrameEvent.Vanishing, WindowFrameEvent.Closed }, events);
            Assert.IsFalse(motion.IsClosing);
            Assert.AreEqual(Vector3.one, window.localScale);
        }

        [Test]
        public void Toast_FinishesOnce_AndDecodesOnlyWhileAppearing()
        {
            var motion = new ToastMotion();
            motion.Play(isVisible: false);
            Assert.AreEqual(0f, motion.DecodeProgress);

            Collect(0.5f, dt => motion.Tick(dt));
            Assert.AreEqual(1f, motion.DecodeProgress);

            int frames = 0;
            while (!motion.Tick(Frame) && frames < 1000)
            {
                frames++;
            }
            Assert.That(frames * Frame, Is.InRange(1f, 3f));
        }

        [Test]
        public void PlayerTravel_DepartsThenArrives()
        {
            var mover = CreateRect();
            var bodyWarp = new BodyWarpMotion();
            Set(bodyWarp, "_body", CreateRect());
            var packet = new PacketTravelMotion();
            Set(packet, "_mover", mover);
            Set(packet, "_packet", CreateRect());
            var motion = new PlayerTravelMotion();
            Set(motion, "_bodyWarp", bodyWarp);
            Set(motion, "_packet", packet);

            motion.Play(Vector2.zero, new Vector2(120f, 60f));
            var events = Collect(3f, dt => motion.Tick(dt)).Where(e => e != PlayerTravelEvent.None);

            CollectionAssert.AreEqual(new[] { PlayerTravelEvent.Departed, PlayerTravelEvent.Arrived }, events);
            Assert.AreEqual(new Vector2(120f, 60f), mover.anchoredPosition);
        }

        [Test]
        public void RouteScroll_FinishesOnce_AtTheDestination()
        {
            var layer = CreateRect();
            layer.anchoredPosition = new Vector2(10f, 0f);
            var motion = new RouteScrollMotion();
            Set(motion, "_layers", new[] { layer });

            motion.Play(0f, 1000f, 0.5f);

            Assert.AreEqual(1, Collect(1f, dt => motion.Tick(dt)).Count(finished => finished));
            Assert.IsFalse(motion.IsPlaying);
            Assert.AreEqual(-990f, layer.anchoredPosition.x, 1e-3f);
        }

        [Test]
        public void ResultCard_IsFlippedOnce_AndSettlesOnlyWhenFaceUp()
        {
            var motion = new ResultCardMotion();
            motion.PlayAppear(0f, faceDown: true);
            Collect(1f, dt => motion.Tick(dt));
            Assert.IsFalse(motion.IsSettled, "裏のまま");

            motion.PlayReveal(0.1f, 0.2f, Color.cyan, keepGlow: true);
            Assert.AreEqual(1, Collect(1f, dt => motion.Tick(dt)).Count(flipped => flipped));
            Assert.IsTrue(motion.IsSettled);

            motion.PlayDisappear(0f);
            Collect(1f, dt => motion.Tick(dt));
            Assert.IsFalse(motion.IsSettled, "消えた後");
        }

        [Test]
        public void PackInstall_TellsEachStepOnce_UpToTheHighestTier()
        {
            AssertInstallEvents(0, PackInstallEvent.Inserted, PackInstallEvent.Released, PackInstallEvent.Finished);
            AssertInstallEvents(
                1,
                PackInstallEvent.Inserted,
                PackInstallEvent.PromotedToRare,
                PackInstallEvent.Released,
                PackInstallEvent.Finished);
            AssertInstallEvents(
                2,
                PackInstallEvent.Inserted,
                PackInstallEvent.PromotedToRare,
                PackInstallEvent.PromotedToEpic,
                PackInstallEvent.Released,
                PackInstallEvent.Finished);
        }

        [Test]
        public void Typewriter_ShowsEverythingInTime_OrAtOnceWhenCompleted()
        {
            var motion = new TypewriterMotion();
            motion.Start(10);
            Assert.IsTrue(motion.IsTyping);
            Collect(1f, dt => { motion.Tick(dt); return true; });
            Assert.AreEqual(10, motion.VisibleCount);

            motion.Start(500);
            motion.Complete();
            Assert.IsFalse(motion.IsTyping);
            Assert.AreEqual(500, motion.VisibleCount);
        }

        private void AssertInstallEvents(int maxTier, params PackInstallEvent[] expected)
        {
            var body = new PackBodyMotion();
            Set(body, "_pack", CreateRect());
            var motion = new PackInstallMotion();
            Set(motion, "_body", body);
            Set(motion, "_glow", new PackGlowMotion());
            Set(motion, "_rings", new PackRingMotion());
            Set(motion, "_impact", new PackImpactMotion());
            Set(motion, "_tierColors", new PackTierColors());

            motion.Play(maxTier, new[] { Color.cyan, Color.magenta, Color.yellow }, 0f);
            var events = Collect(5f, dt => motion.Tick(dt, 0f)).Where(e => e != PackInstallEvent.None);

            CollectionAssert.AreEqual(expected, events);
            Assert.AreEqual(PackInstallPhase.Idle, motion.Phase);
            Assert.AreEqual(1f, motion.Progress);
        }

        [Test]
        public void CardReveal_EndsOnceAfterTheLastCard()
        {
            var motion = new CardRevealMotion();
            Assert.IsFalse(motion.Tick(Frame), "始める前は進まない");

            motion.Play(cardCount: 3);
            motion.NextReveal(0, out float first, out float normalCharge);
            motion.NextReveal(1, out float second, out float rareCharge);
            motion.NextReveal(2, out float third, out float epicCharge);

            Assert.Greater(first, motion.AppearDelay(2), "並び終えてからめくる");
            Assert.AreEqual(0f, normalCharge);
            Assert.Greater(epicCharge, rareCharge, "良いカードほど溜める");
            Assert.Greater(third - second, second - first, "溜めのぶんだけ次が遅れる");

            var ends = Collect(third + epicCharge + 2f, motion.Tick);
            Assert.AreEqual(1, ends.Count(ended => ended));
            Assert.Greater(ends.IndexOf(true) * Frame, third + epicCharge, "最後のカードをめくってから終わる");
        }

        [Test]
        public void CardReveal_Stopped_NeverEnds()
        {
            var motion = new CardRevealMotion();
            motion.Play(cardCount: 1);
            motion.NextReveal(0, out _, out _);
            motion.Stop();
            Assert.IsFalse(Collect(3f, motion.Tick).Any(ended => ended));
        }

        private List<T> Collect<T>(float seconds, System.Func<float, T> tick)
        {
            var results = new List<T>();
            for (float t = 0f; t < seconds; t += Frame)
            {
                results.Add(tick.Invoke(Frame));
            }
            return results;
        }

        private RectTransform CreateRect()
        {
            var created = new GameObject("Part", typeof(RectTransform));
            _objects.Add(created);
            return (RectTransform)created.transform;
        }

        private void Set(object target, string name, object value)
        {
            target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
        }
    }
}
