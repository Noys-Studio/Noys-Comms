using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Comms
{
    public abstract class AddToRuntimeSet<T> : CallOnRaiseFlag where T : class
    {
        [SerializeField] private RuntimeSet<T> _set;

        protected override void OnRaiseFlag()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null)
            {
                _set.Add(component);
            }

        }

        public void AddManually()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null)
            {
                _set.Add(component);
            }
        }
    }
}
