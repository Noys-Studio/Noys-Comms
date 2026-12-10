using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Noys.Comms
{
    /// <summary>
    /// Invokes a UnityEvent at the chosen moments (e.g. OnEnable), so you can wire up
    /// "when this object turns on, do X" in the Inspector without writing a script.
    /// </summary>
    public class InvokeUnityEventOnRaiseFlag : CallOnRaiseFlag
    {
        [FormerlySerializedAs("Event")]
        [Tooltip("Invoked at the chosen moments.")]
        [SerializeField] private UnityEvent _event = new UnityEvent();

        /// <summary>The event invoked at the chosen moments. Add or remove listeners from code here.</summary>
        public UnityEvent Event => _event;

        protected override void OnRaiseFlag()
        {
            _event?.Invoke();
        }
    }
}
