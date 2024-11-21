using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    public abstract class RuntimeSet<T> : ScriptableObject where T : class
    {
        [SerializeField] private RuntimeSet<T> _copyFrom;
        [SerializeField] private bool _canContainDuplicates = false;
        [Space] [SerializeField] protected List<T> _items = new List<T>();
        public List<T> Items => _items;

        public UnityAction OnChanged = () => { };

        public bool IsEmpty => _items.Count == 0 || _items == null;
        public int Count => _items.Count;

        [Button("Copy From")]
        public void CopyFrom()
        {
            Clear();
            if (_copyFrom != null)
            {
                foreach(T t in _copyFrom.Items)
                {
                    Add(t);
                }
            }

            OnChanged.Invoke();
        }

        public void CreateFrom(List<T> origin)
        {
            _items.Clear();
            foreach (T t in origin)
            {
                _items.Add(t);
            }

            OnChanged.Invoke();
        }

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

        public bool RemoveAt(int i)
        {
            if (i > 0 && i < Count)
            {
                _items.RemoveAt(i);
                OnChanged.Invoke();
                return true;
            }

            return false;
        }

        public bool Contains(T t)
        {
            return _items.Contains(t);
        }

        public T GetRandomItem()
        {
            if (Count > 0) return _items[Random.Range(0, Count)];

            return null;
        }

        public T GetRandomItemWithoutReplacement()
        {
            if (Count > 0)
            {
                int i = Random.Range(0, Count);
                T t = _items[i];
                RemoveAt(i);
                return t;
            }

            return null;
        }

        public T GetByIndex(int i)
        {
            if (i > 0 && i < Count) return _items[i];
            return null;
        }

        [Button("Clear")]
        public void Clear()
        {
            _items.Clear();
            OnChanged.Invoke();
        }

        public void Shuffle()
        {
            _items.Shuffle();
        }

        /// <summary>
        /// Counts the number of occurrences of a specific element in the collection.
        /// </summary>
        /// <typeparam name="T">The type of elements in the collection.</typeparam>
        /// <param name="t">The element to count within the collection.</param>
        /// <returns>The number of times the specified element <paramref name="t"/> appears in the collection.</returns>
        /// <remarks>
        /// This method iterates through the collection <c>_items</c> and compares each element to <paramref name="t"/> 
        /// using the equality operator <c>==</c>. Ensure that the type <typeparamref name="T"/> supports 
        /// equality comparisons appropriately.
        /// </remarks>
        public int CountOccurrences(T t)
        {
            int counter = 0;
            foreach (T item in _items)
            {
                if (item == t) counter++;
            }

            return counter;
        }
    }
}
