using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Noys.Comms
{
    public abstract class AddToVariable<T> : CallOnRaiseFlag
    {
        [SerializeField] protected Variable<T> _variable;
        [InfoBox("If _t is empty, AddToVariable will try GetComponent<T>.", 
            InfoMessageType.Info)]

        protected override void OnRaiseFlag()
        {
            if (!_variable) return;

            _variable.Value = GetComponent<T>();
        }
    }
}
