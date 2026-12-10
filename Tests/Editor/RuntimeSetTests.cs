using NUnit.Framework;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// RuntimeSets: adding, removing, duplicates, copying, and when OnChanged fires.
    /// </summary>
    public class RuntimeSetTests
    {
        private TestStringSet _set;
        private int _changes;

        [SetUp]
        public void SetUp()
        {
            _set = ScriptableObject.CreateInstance<TestStringSet>();
            _changes = 0;
            _set.AddListener(OnChanged);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_set);
        }

        [Test]
        public void NewSet_IsEmpty()
        {
            Assert.IsTrue(_set.IsEmpty);
            Assert.AreEqual(0, _set.Count);
            Assert.IsNull(_set.GetByIndex(0));
            Assert.IsNull(_set.GetRandomItem());
        }

        [Test]
        public void Add_AddsItem_AndNotifies()
        {
            Assert.IsTrue(_set.Add("a"));

            Assert.IsTrue(_set.Contains("a"));
            Assert.AreEqual(1, _set.Count);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void Add_Duplicate_IsIgnored_WhenDuplicatesAreOff()
        {
            _set.Add("a");

            Assert.IsFalse(_set.Add("a"));
            Assert.AreEqual(1, _set.Count);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void Add_Duplicate_IsAdded_WhenDuplicatesAreOn()
        {
            TestUtility.SetSerializedBool(_set, "_canContainDuplicates", true);
            _set.Add("a");

            Assert.IsTrue(_set.Add("a"));
            Assert.AreEqual(2, _set.CountOccurrences("a"));
        }

        [Test]
        public void Remove_RemovesItem_AndNotifies()
        {
            _set.Add("a");
            _changes = 0;

            Assert.IsTrue(_set.Remove("a"));
            Assert.IsTrue(_set.IsEmpty);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void Remove_MissingItem_ReturnsFalse_WithoutNotifying()
        {
            Assert.IsFalse(_set.Remove("missing"));
            Assert.IsFalse(_set.RemoveAt(3));
            Assert.AreEqual(0, _changes);
        }

        [Test]
        public void Clear_EmptiesSet_AndNotifies()
        {
            _set.Add("a");
            _set.Add("b");
            _changes = 0;

            _set.Clear();

            Assert.IsTrue(_set.IsEmpty);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void CopyFrom_ReplacesItems_WithoutDuplicates_AndNotifiesOnce()
        {
            TestStringSet source = ScriptableObject.CreateInstance<TestStringSet>();
            try
            {
                TestUtility.SetSerializedBool(source, "_canContainDuplicates", true);
                source.Add("a");
                source.Add("b");
                source.Add("a");
                TestUtility.SetSerializedReference(_set, "_copyFrom", source);
                _set.Add("old");
                _changes = 0;

                _set.CopyFrom();

                CollectionAssert.AreEqual(new[] { "a", "b" }, _set.Items);
                Assert.AreEqual(1, _changes);
            }
            finally
            {
                Object.DestroyImmediate(source);
            }
        }

        [Test]
        public void CreateFrom_CopiesTheList()
        {
            _set.CreateFrom(new System.Collections.Generic.List<string> { "x", "y" });

            CollectionAssert.AreEqual(new[] { "x", "y" }, _set.Items);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void Shuffle_KeepsTheSameItems_AndNotifies()
        {
            string[] items = { "a", "b", "c", "d", "e", "f" };
            foreach (string item in items) _set.Add(item);
            _changes = 0;

            Random.InitState(1234);
            _set.Shuffle();

            CollectionAssert.AreEquivalent(items, _set.Items);
            Assert.AreEqual(1, _changes);
        }

        [Test]
        public void GetRandomItemWithoutReplacement_RemovesTheItem()
        {
            _set.Add("a");
            _set.Add("b");

            string taken = _set.GetRandomItemWithoutReplacement();

            Assert.IsFalse(_set.Contains(taken));
            Assert.AreEqual(1, _set.Count);
        }

        [Test]
        public void Find_ReturnsFirstMatch_OrNull()
        {
            _set.Add("apple");
            _set.Add("banana");

            Assert.AreEqual("banana", _set.Find(item => item.StartsWith("b")));
            Assert.AreEqual(1, _set.FindIndex(item => item.StartsWith("b")));
            Assert.IsNull(_set.Find(item => item.StartsWith("z")));
            Assert.AreEqual(-1, _set.FindIndex(item => item.StartsWith("z")));
        }

        private void OnChanged()
        {
            _changes++;
        }
    }
}
