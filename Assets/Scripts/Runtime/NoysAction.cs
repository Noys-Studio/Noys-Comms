using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    public class NoysAction
    {
        private Action _action;

        public void AddListener(Action unityAction)
        {
            _action += unityAction;
        }

        public void RemoveListener(Action unityAction)
        {
            _action -= unityAction;
        }

        public void RemoveAllListeners()
        {
            _action = null; 
        }

        public void Invoke()
        {
            _action.Invoke();
        }
    }
}
