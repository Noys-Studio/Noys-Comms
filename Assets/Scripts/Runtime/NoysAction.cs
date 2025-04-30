using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    public class NoysAction
    {
        private static Action _action;

        public void AddListener(Action unityAction)
        {
            _action += unityAction;
        }

        public void RemoveListener(Action unityAction)
        {
            _action -= unityAction;
        }

        public void Invoke()
        {
            _action.Invoke();
        }
    }
}
