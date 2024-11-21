using Noys.Comms;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Comms
{
    public abstract class RemoveFromRuntimeSet<T> : CallOnRaiseFlag where T : class
    {
        [SerializeField] private RuntimeSet<T> _set;

        protected override void OnRaiseFlag()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null)
            {
                _set.Remove(component);
            }

        }

        public void RemoveManually()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null) 
            {
                _set.Remove(component);
            }
        }
    }
}
