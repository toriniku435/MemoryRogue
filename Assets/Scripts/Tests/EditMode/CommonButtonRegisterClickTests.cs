using NUnit.Framework;
using UnityEngine;
using ToriStudio.MemoryRogue.Foundation.Views;

namespace ToriStudio.MemoryRogue.Tests.EditMode
{
    /// <summary>
    /// CommonButtonRegisterClick のテスト。
    /// </summary>
    public sealed class CommonButtonRegisterClickTests
    {
        private GameObject _gameObject;
        private CommonButton _button;

        [SetUp]
        public void SetUp()
        {
            _gameObject = new GameObject("Button");
            _button = _gameObject.AddComponent<CommonButton>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [Test]
        public void EveryRegisteredActionIsCalledOnClick()
        {
            int first = 0, second = 0;
            _button.RegisterClick(() => first++);
            _button.RegisterClick(() => second++);

            _button.onClick.Invoke();

            Assert.AreEqual(1, first);
            Assert.AreEqual(1, second);
        }
    }
}
