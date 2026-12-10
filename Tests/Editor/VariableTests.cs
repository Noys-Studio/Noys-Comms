using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// Variables: the Initial Value, the runtime Value, and when OnChanged fires.
    /// The tests run in Edit Mode, on Variables created in memory (no assets).
    /// </summary>
    public class VariableTests
    {
        private TestIntVariable _number;
        private TestStringVariable _text;
        private List<int> _heardNumbers;
        private List<string> _heardTexts;

        [SetUp]
        public void SetUp()
        {
            _number = ScriptableObject.CreateInstance<TestIntVariable>();
            _text = ScriptableObject.CreateInstance<TestStringVariable>();
            _heardNumbers = new List<int>();
            _heardTexts = new List<string>();
            _number.AddListener(_heardNumbers.Add);
            _text.AddListener(_heardTexts.Add);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_number);
            Object.DestroyImmediate(_text);
        }

        [Test]
        public void NewVariable_StartsWithDefaultValue()
        {
            Assert.AreEqual(0, _number.Value);
            Assert.IsNull(_text.Value);
            Assert.IsTrue(_text.IsEmpty);
        }

        [Test]
        public void SettingInitialValue_OutsidePlay_AlsoSetsValue()
        {
            _number.InitialValue = 5;

            Assert.AreEqual(5, _number.InitialValue);
            Assert.AreEqual(5, _number.Value);
        }

        [Test]
        public void SettingValue_DoesNotChangeInitialValue()
        {
            _number.InitialValue = 5;
            _number.Value = 8;

            Assert.AreEqual(5, _number.InitialValue);
            Assert.AreEqual(8, _number.Value);
        }

        [Test]
        public void ResetToInitialValue_RestoresValue_WithoutNotifying()
        {
            _number.InitialValue = 5;
            _number.Value = 8;
            _heardNumbers.Clear();

            _number.ResetToInitialValue();

            Assert.AreEqual(5, _number.Value);
            CollectionAssert.IsEmpty(_heardNumbers);
        }

        [Test]
        public void ChangingValue_NotifiesListeners_WithNewValue()
        {
            _number.Value = 3;
            _number.Value = 7;

            CollectionAssert.AreEqual(new[] { 3, 7 }, _heardNumbers);
        }

        [Test]
        public void SettingSameValue_DoesNotNotify()
        {
            _number.Value = 3;
            _number.Value = 3;

            CollectionAssert.AreEqual(new[] { 3 }, _heardNumbers);
        }

        [Test]
        public void ReferenceType_FromNull_Notifies()
        {
            _text.Value = "hello";

            CollectionAssert.AreEqual(new[] { "hello" }, _heardTexts);
        }

        [Test]
        public void ReferenceType_ToNull_Notifies()
        {
            _text.Value = "hello";
            _text.Value = null;

            CollectionAssert.AreEqual(new[] { "hello", null }, _heardTexts);
        }

        [Test]
        public void ReferenceType_NullToNull_DoesNotNotify()
        {
            _text.Value = null;

            CollectionAssert.IsEmpty(_heardTexts);
        }

        [Test]
        public void ReferenceType_EqualStrings_DoNotNotify()
        {
            _text.Value = "hello";
            // A different string object with the same text counts as the same value.
            _text.Value = new string("hello".ToCharArray());

            Assert.AreEqual(1, _heardTexts.Count);
        }

        [Test]
        public void InvokeEventOnChangedOff_DoesNotNotify()
        {
            TestUtility.SetSerializedBool(_number, "_invokeEventOnChanged", false);

            _number.Value = 3;

            Assert.AreEqual(3, _number.Value);
            CollectionAssert.IsEmpty(_heardNumbers);
        }

        [Test]
        public void RemovedListener_IsNotNotified()
        {
            _number.RemoveListener(_heardNumbers.Add);

            _number.Value = 3;

            CollectionAssert.IsEmpty(_heardNumbers);
        }

        [Test]
        public void InvokeOnChanged_NotifiesWithCurrentValue_EvenWithoutChange()
        {
            _number.Value = 4;
            _heardNumbers.Clear();

            _number.InvokeOnChanged();

            CollectionAssert.AreEqual(new[] { 4 }, _heardNumbers);
        }

        [Test]
        public void BaseClassAccess_ReadsAndWritesValue()
        {
            // The custom Inspector uses VariableBase, without knowing T.
            VariableBase variable = _number;

            variable.CurrentValueAsObject = 9;

            Assert.AreEqual(typeof(int), variable.ValueType);
            Assert.AreEqual(9, variable.CurrentValueAsObject);
            CollectionAssert.AreEqual(new[] { 9 }, _heardNumbers);
        }
    }
}
