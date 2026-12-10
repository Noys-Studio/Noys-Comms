using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// Event channels: listeners, values, counting and clearing listeners.
    /// The channels' debug logging is turned off, so the tests don't fill the Console.
    /// </summary>
    public class EventChannelTests
    {
        private TestIntEventChannel _channel;
        private EventChannelVoid _voidChannel;
        private List<int> _heard;
        private int _voidHeardCount;

        [SetUp]
        public void SetUp()
        {
            _channel = ScriptableObject.CreateInstance<TestIntEventChannel>();
            _voidChannel = ScriptableObject.CreateInstance<EventChannelVoid>();
            _channel.EventIsDebuggable = false;
            _voidChannel.EventIsDebuggable = false;
            _heard = new List<int>();
            _voidHeardCount = 0;
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_channel);
            Object.DestroyImmediate(_voidChannel);
        }

        [Test]
        public void Invoke_PassesValue_ToEveryListener()
        {
            List<int> otherHeard = new List<int>();
            _channel.AddListener(_heard.Add);
            _channel.AddListener(otherHeard.Add);

            _channel.Invoke(7);

            CollectionAssert.AreEqual(new[] { 7 }, _heard);
            CollectionAssert.AreEqual(new[] { 7 }, otherHeard);
        }

        [Test]
        public void Invoke_WithoutListeners_DoesNothing()
        {
            Assert.DoesNotThrow(() => _channel.Invoke(7));
            Assert.DoesNotThrow(() => _voidChannel.Invoke());
        }

        [Test]
        public void RemovedListener_IsNotCalled()
        {
            _channel.AddListener(_heard.Add);
            _channel.RemoveListener(_heard.Add);

            _channel.Invoke(7);

            CollectionAssert.IsEmpty(_heard);
        }

        [Test]
        public void ListenerCount_FollowsAddAndRemove()
        {
            Assert.AreEqual(0, _channel.ListenerCount);

            _channel.AddListener(_heard.Add);
            _channel.AddListener(OnNumber);
            Assert.AreEqual(2, _channel.ListenerCount);

            _channel.RemoveListener(OnNumber);
            Assert.AreEqual(1, _channel.ListenerCount);
        }

        [Test]
        public void ClearListeners_RemovesAll()
        {
            _channel.AddListener(_heard.Add);
            _channel.AddListener(OnNumber);

            _channel.ClearListeners();
            _channel.Invoke(7);

            Assert.AreEqual(0, _channel.ListenerCount);
            CollectionAssert.IsEmpty(_heard);
        }

        [Test]
        public void GetListenerDescriptions_NamesEachListenerMethod()
        {
            _channel.AddListener(OnNumber);

            List<string> descriptions = _channel.GetListenerDescriptions();

            Assert.AreEqual(1, descriptions.Count);
            StringAssert.EndsWith(nameof(OnNumber), descriptions[0]);
        }

        [Test]
        public void InvokeWithObject_PassesValue_AndNullAsDefault()
        {
            // The custom Inspector raises channels this way, without knowing T.
            _channel.AddListener(_heard.Add);

            _channel.InvokeWithObject(5);
            _channel.InvokeWithObject(null);

            CollectionAssert.AreEqual(new[] { 5, 0 }, _heard);
        }

        [Test]
        public void ValueType_IsTheChannelsType()
        {
            Assert.AreEqual(typeof(int), _channel.ValueType);
            Assert.IsNull(_voidChannel.ValueType);
        }

        [Test]
        public void VoidChannel_CallsListeners_AndCountsThem()
        {
            _voidChannel.AddListener(OnVoid);

            _voidChannel.Invoke();
            _voidChannel.InvokeWithObject(null);

            Assert.AreEqual(2, _voidHeardCount);
            Assert.AreEqual(1, _voidChannel.ListenerCount);

            _voidChannel.ClearListeners();
            Assert.AreEqual(0, _voidChannel.ListenerCount);
        }

        private void OnNumber(int value)
        {
        }

        private void OnVoid()
        {
            _voidHeardCount++;
        }
    }
}
