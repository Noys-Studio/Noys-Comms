using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    public class Variable<T> : ScriptableObject
    {
        [SerializeField] protected T _value;
        [SerializeField] private bool _invokeEventOnChanged = true;
        public bool IsEmpty => _value == null;

        public T Value
        {
            get { return _value; }
            set
            {
                T lastValue = _value;
                _value = value;
                if (_invokeEventOnChanged &&
                    OnChanged != null &&
                    lastValue?.Equals(_value) == false)
                {
                    OnChanged.Invoke(_value);
                }
            }
        }

        private UnityAction<T> OnChanged;

        [Button("Invoke OnChanged")]
        private void InvokeOnChanged()
        {
            OnChanged?.Invoke(_value);
        }

        public void AddListener(UnityAction<T> action)
        {
            OnChanged += action;
        }

        public void RemoveListener(UnityAction<T> action)
        {
            OnChanged -= action;
        }
    }
}
