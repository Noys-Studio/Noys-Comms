using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    public class InvokeUnityEventOnRaiseFlag : CallOnRaiseFlag
    {
        public UnityEvent Event;

        protected override void OnRaiseFlag()
        {
            Event.Invoke();
        }
    }
}
