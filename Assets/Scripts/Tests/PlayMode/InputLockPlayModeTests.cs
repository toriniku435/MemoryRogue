using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.TestTools;
using ToriStudio.MemoryRogue.Foundation.Interaction;

namespace ToriStudio.MemoryRogue.Tests.PlayMode
{
    /// <summary>
    /// 操作を止めるものが複数あっても、全部が放すまで止まったままで、放し過ぎても数が狂わないこと。
    /// EventSystem は Play 中しか current にならないので PlayMode に置く。
    /// </summary>
    public class InputLockPlayModeTests
    {
        private GameObject _object;
        private EventSystem _eventSystem;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _object = new GameObject("EventSystem", typeof(EventSystem));
            _eventSystem = _object.GetComponent<EventSystem>();
            EventSystem.current = _eventSystem;
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_object);
            yield return null;
        }

        [UnityTest]
        public IEnumerator StaysStopped_UntilEveryHolderReleases()
        {
            var inputLock = new InputLock();
            var first = inputLock.Lock();
            var second = inputLock.Lock();
            Assert.IsFalse(_eventSystem.enabled);

            first.Dispose();
            first.Dispose();
            yield return null;
            Assert.IsTrue(inputLock.IsLocked);
            Assert.IsFalse(_eventSystem.enabled);

            second.Dispose();
            Assert.IsFalse(inputLock.IsLocked);
            Assert.IsTrue(_eventSystem.enabled);
        }

        [UnityTest]
        public IEnumerator Release_AfterTheEventSystemIsGone_DoesNotThrow()
        {
            var holder = new InputLock().Lock();
            Object.Destroy(_object);
            yield return null;
            Assert.DoesNotThrow(holder.Dispose);
        }
    }
}
