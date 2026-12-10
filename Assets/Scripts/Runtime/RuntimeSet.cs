using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    /// <summary>
    /// A list stored in a ScriptableObject asset, so many systems can share it without
    /// referencing each other. Two common uses:
    /// - A catalog: a fixed list filled in the editor (e.g. every bug in the game). Leave Clear On Play off.
    /// - A registry: filled while playing (e.g. every enemy in the scene, added with AddToRuntimeSet).
    ///   Turn Clear On Play on, so it starts empty every session.
    ///
    /// OnChanged listeners are dropped when Play stops in the editor, like event channels.
    /// </summary>
    /// <typeparam name="T">The type of class stored in the set.</typeparam>
    public abstract class RuntimeSet<T> : RuntimeSetBase where T : class
    {
        [Tooltip("The set that Copy From copies its items from.")]
        [SerializeField]
        private RuntimeSet<T> _copyFrom;

        [Tooltip("If off, Add ignores items that are already in the set.")]
        [SerializeField]
        private bool _canContainDuplicates = false;

        [Space]
        [SerializeField]
        protected List<T> _items = new List<T>();

        /// <summary>
        /// The underlying list of items currently in the set.
        /// Changing it directly does not fire OnChanged; prefer Add, Remove and Clear.
        /// </summary>
        public List<T> Items => _items;

        /// <summary>Returns true if the set is null or contains zero items.</summary>
        public bool IsEmpty => _items == null || _items.Count == 0;

        /// <summary>The current number of items in the set.</summary>
        public override int Count => _items == null ? 0 : _items.Count;

        private UnityAction _onChanged;

        /// <summary>Called whenever the set is changed (items added, removed, cleared, shuffled, etc.).</summary>
        public void AddListener(UnityAction action)
        {
            _onChanged += action;
        }

        public void RemoveListener(UnityAction action)
        {
            _onChanged -= action;
        }

        /// <summary>
        /// Clears the current set and populates it with the items of the Copy From set.
        /// Fires OnChanged once.
        /// </summary>
        public override void CopyFrom()
        {
            _items.Clear();
            if (_copyFrom != null)
            {
                foreach (T t in _copyFrom.Items)
                {
                    if (_canContainDuplicates || !_items.Contains(t))
                    {
                        _items.Add(t);
                    }
                }
            }

            NotifyChanged();
        }

        /// <summary>
        /// Clears the current set and populates it entirely from a provided list. Fires OnChanged once.
        /// </summary>
        /// <param name="origin">The source list of items to copy into this set.</param>
        public void CreateFrom(List<T> origin)
        {
            _items.Clear();
            foreach (T t in origin)
            {
                _items.Add(t);
            }

            NotifyChanged();
        }

        /// <summary>Attempts to add an item to the set.</summary>
        /// <param name="t">The item to add.</param>
        /// <returns>True if the item was added; false if it was rejected (a duplicate when duplicates are off).</returns>
        public bool Add(T t)
        {
            if (_canContainDuplicates || !_items.Contains(t))
            {
                _items.Add(t);
                NotifyChanged();
                return true;
            }

            return false;
        }

        /// <summary>Attempts to remove a specific item from the set.</summary>
        /// <param name="t">The item to remove.</param>
        /// <returns>True if the item was found and removed; otherwise, false.</returns>
        public bool Remove(T t)
        {
            if (_items.Remove(t))
            {
                NotifyChanged();
                return true;
            }

            return false;
        }

        /// <summary>Attempts to remove the item at a specific index.</summary>
        /// <param name="i">The index of the item to remove.</param>
        /// <returns>True if the index is valid and the item was removed; otherwise, false.</returns>
        public bool RemoveAt(int i)
        {
            if (i >= 0 && i < Count)
            {
                _items.RemoveAt(i);
                NotifyChanged();
                return true;
            }

            return false;
        }

        /// <summary>Checks if the set contains a specific item.</summary>
        public bool Contains(T t)
        {
            return _items.Contains(t);
        }

        /// <summary>Retrieves a random item from the set without removing it.</summary>
        /// <returns>A random item, or null if the set is empty.</returns>
        public T GetRandomItem()
        {
            if (Count > 0) return _items[UnityEngine.Random.Range(0, Count)];

            return null;
        }

        /// <summary>Retrieves and removes a random item from the set.</summary>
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

        /// <summary>Retrieves the item at a specific index without removing it.</summary>
        /// <returns>The item at the index, or null if the index is out of range.</returns>
        public T GetByIndex(int i)
        {
            if (i >= 0 && i < Count) return _items[i];
            return null;
        }

        /// <summary>Empties the set. Fires OnChanged.</summary>
        public override void Clear()
        {
            _items.Clear();
            NotifyChanged();
        }

        /// <summary>Randomizes the order of the items in the set. Fires OnChanged.</summary>
        public void Shuffle()
        {
            _items.Shuffle();
            NotifyChanged();
        }

        /// <summary>Counts how many times a specific item appears in the set.</summary>
        public int CountOccurrences(T t)
        {
            int counter = 0;
            foreach (T item in _items)
            {
                if (item == t) counter++;
            }

            return counter;
        }

        /// <summary>Returns the first item that matches the filter, or null if none does.</summary>
        /// <param name="filter">A method that takes an item and returns true if it matches.</param>
        public T Find(Func<T, bool> filter)
        {
            foreach (T item in _items)
            {
                if (filter(item)) return item;
            }

            return null;
        }

        /// <summary>Returns the index of the first item that matches the filter, or -1 if none does.</summary>
        /// <param name="filter">A method that takes an item and returns true if it matches.</param>
        public int FindIndex(Func<T, bool> filter)
        {
            for (int i = 0; i < Count; i++)
            {
                if (filter(_items[i])) return i;
            }

            return -1;
        }

        protected override void ClearItemsSilently()
        {
            _items?.Clear();
        }

        protected override void ClearListeners()
        {
            _onChanged = null;
        }

        private void NotifyChanged()
        {
            _onChanged?.Invoke();
        }
    }
}
