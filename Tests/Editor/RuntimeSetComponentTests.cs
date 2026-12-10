using NUnit.Framework;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// The AddToRuntimeSet and RemoveFromRuntimeSet components. In Edit Mode, Unity doesn't call
    /// OnEnable and OnDisable on them, so the tests use AddManually and RemoveManually, which run the same code.
    /// </summary>
    public class RuntimeSetComponentTests
    {
        private TestTransformSet _set;
        private GameObject _gameObject;
        private AddToTestTransformSet _adder;
        private RemoveFromTestTransformSet _remover;

        [SetUp]
        public void SetUp()
        {
            _set = ScriptableObject.CreateInstance<TestTransformSet>();
            _gameObject = new GameObject("Test Object");
            _adder = _gameObject.AddComponent<AddToTestTransformSet>();
            _remover = _gameObject.AddComponent<RemoveFromTestTransformSet>();
            TestUtility.SetSerializedReference(_adder, "_set", _set);
            TestUtility.SetSerializedReference(_remover, "_set", _set);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_gameObject);
            Object.DestroyImmediate(_set);
        }

        [Test]
        public void AddManually_AddsTheComponent()
        {
            _adder.AddManually();

            Assert.IsTrue(_set.Contains(_gameObject.transform));
        }

        [Test]
        public void AddManually_Twice_AddsItOnce()
        {
            _adder.AddManually();
            _adder.AddManually();

            Assert.AreEqual(1, _set.Count);
        }

        [Test]
        public void RemoveManually_RemovesTheComponent()
        {
            _adder.AddManually();

            _remover.RemoveManually();

            Assert.IsTrue(_set.IsEmpty);
        }

        [Test]
        public void WithoutASet_NothingHappens()
        {
            TestUtility.SetSerializedReference(_adder, "_set", null);
            TestUtility.SetSerializedReference(_remover, "_set", null);

            Assert.DoesNotThrow(() => _adder.AddManually());
            Assert.DoesNotThrow(() => _remover.RemoveManually());
        }
    }
}
