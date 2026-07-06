using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    /// <summary>
    /// A ScriptableObject-based generic set that stores a list of items at runtime. 
    /// Useful for data-driven architecture to share data across different components and scenes.
    /// </summary>
    /// <typeparam name="T">The type of class stored in the runtime set.</typeparam>
    public abstract class RuntimeSet<T> : ScriptableObject where T : class
    {
        [SerializeField]
        private RuntimeSet<T> _copyFrom;

        [SerializeField]
        private bool _canContainDuplicates = false;

        [Space]
        [SerializeField]
        protected List<T> _items = new List<T>();

        /// <summary>
        /// The underlying list of items currently in the set.
        /// </summary>
        public List<T> Items => _items;

        /// <summary>
        /// Event invoked whenever the set is modified (items added, removed, cleared, etc.).
        /// </summary>
        public UnityAction OnChanged = () => { };

        /// <summary>
        /// Returns true if the set is null or contains zero items.
        /// </summary>
        public bool IsEmpty => _items == null || _items.Count == 0;

        /// <summary>
        /// The current number of items in the set.
        /// </summary>
        public int Count => _items.Count;

        /// <summary>
        /// Clears the current set and populates it with items from the target '_copyFrom' set.
        /// </summary>
        [Button("Copy From")]
        public void CopyFrom()
        {
            Clear();
            if (_copyFrom != null)
            {
                foreach (T t in _copyFrom.Items)
                {
                    Add(t);
                }
            }

            OnChanged.Invoke();
        }

        /// <summary>
        /// Clears the current set and populates it entirely from a provided list.
        /// </summary>
        /// <param name="origin">The source list of items to copy into this set.</param>
        public void CreateFrom(List<T> origin)
        {
            _items.Clear();
            foreach (T t in origin)
            {
                _items.Add(t);
            }

            OnChanged.Invoke();
        }

        /// <summary>
        /// Attempts to add an item to the set.
        /// </summary>
        /// <param name="t">The item to add.</param>
        /// <returns>True if the item was added successfully; false if it was rejected (e.g., a duplicate when duplicates are disabled).</returns>
        public bool Add(T t)
        {
            if (_canContainDuplicates || !_items.Contains(t))
            {
                _items.Add(t);
                OnChanged.Invoke();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Attempts to remove a specific item from the set.
        /// </summary>
        /// <param name="t">The item to remove.</param>
        /// <returns>True if the item was found and removed; otherwise, false.</returns>
        public bool Remove(T t)
        {
            if (_items.Contains(t))
            {
                _items.Remove(t);
                OnChanged.Invoke();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Attempts to remove an item at a specific index.
        /// </summary>
        /// <param name="i">The index of the item to remove.</param>
        /// <returns>True if the index is valid and the item was removed; otherwise, false.</returns>
        public bool RemoveAt(int i)
        {
            if (i >= 0 && i < Count)
            {
                _items.RemoveAt(i);
                OnChanged.Invoke();
                return true;
            }

            return false;
        }

        /// <summary>
        /// Checks if the set contains a specific item.
        /// </summary>
        /// <param name="t">The item to search for.</param>
        /// <returns>True if the item exists in the set; otherwise, false.</returns>
        public bool Contains(T t)
        {
            return _items.Contains(t);
        }

        /// <summary>
        /// Retrieves a random item from the set without removing it.
        /// </summary>
        /// <returns>A random item of type T, or null if the set is empty.</returns>
        public T GetRandomItem()
        {
            if (Count > 0) return _items[UnityEngine.Random.Range(0, Count)];

            return null;
        }

        /// <summary>
        /// Retrieves and removes a random item from the set.
        /// </summary>
        /// <returns>The randomly selected item, or null if the set is empty.</returns>
        public T GetRandomItemWithoutReplacement()
        {
            if (Count > 0)
            {
                int i = UnityEngine.Random.Range(0, Count);
                T t = _items[i];
                RemoveAt(i);
                return t;
            }

            return null;
        }

        /// <summary>
        /// Retrieves an item at a specific index without removing it.
        /// </summary>
        /// <param name="i">The index of the item to retrieve.</param>
        /// <returns>The item at the specified index, or null if the index is out of range.</returns>
        public T GetByIndex(int i)
        {
            if (i >= 0 && i < Count) return _items[i];
            return null;
        }

        /// <summary>
        /// Empties the set of all items.
        /// </summary>
        [Button("Clear")]
        public void Clear()
        {
            _items.Clear();
            OnChanged.Invoke();
        }

        /// <summary>
        /// Randomizes the order of the items in the set.
        /// </summary>
        /// <remarks>
        /// Note: This relies on an extension method `Shuffle()` for List&lt;T&gt; that must be defined elsewhere in your project.
        /// </remarks>
        public void Shuffle()
        {
            _items.Shuffle();
        }

        /// <summary>
        /// Counts how many times a specific item appears in the set.
        /// </summary>
        /// <param name="t">The item to count.</param>
        /// <returns>The total number of occurrences of the item.</returns>
        public int CountOccurrences(T t)
        {
            int counter = 0;
            foreach (T item in _items)
            {
                if (item == t) counter++;
            }

            return counter;
        }

        /// <summary>
        /// Searches the set and returns the first item that matches the provided filter conditions.
        /// </summary>
        /// <param name="filter">A method that takes an item of type T and returns true if it matches.</param>
        /// <returns>The first matching item, or null if no match is found.</returns>
        public T Find(Func<T, bool> filter)
        {
            foreach (T item in _items)
            {
                if (filter(item)) return item;
            }

            return null;
        }

        /// <summary>
        /// Searches the set and returns the index of the first item that matches the provided filter conditions.
        /// </summary>
        /// <param name="filter">A method that takes an item of type T and returns true if it matches.</param>
        /// <returns>The index of the first matching item, or -1 if no match is found.</returns>
        public int FindIndex(Func<T, bool> filter)
        {
            for (int i = 0; i < Count; i++)
            {
                T item = _items[i];
                if (filter(item)) return i;
            }

            return -1;
        }
    }
}