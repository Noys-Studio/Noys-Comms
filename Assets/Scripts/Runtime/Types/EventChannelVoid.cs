using System;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
    /// <summary>
    /// An event channel without a value: "something happened" (e.g. DayStarted).
    /// Create one from Create > NoysComms > Event Channels > void.
    ///
    /// Listeners should be added in OnEnable and removed in OnDisable.
    /// </summary>
    [CreateAssetMenu(menuName = "NoysComms/Event Channels/void", fileName = "EC_void_")]
    public class EventChannelVoid : EventChannelBase
    {
        public override Type ValueType => null;

        protected override Delegate Listeners => _onEventRaised;

        private UnityAction _onEventRaised;

        /// <summary>Fires the channel: calls every listener.</summary>
        public void Invoke()
        {
            Invoke(null);
        }

        /// <summary>
        /// Fires the channel: calls every listener.
        /// The sender only shows in the debug log; without it, the log finds the calling class itself.
        /// </summary>
        public void Invoke(object sender)
        {
            LogInvoke(sender, null);
            _onEventRaised?.Invoke();
        }

        public void AddListener(UnityAction action)
        {
            _onEventRaised += action;
        }

        public void RemoveListener(UnityAction action)
        {
            _onEventRaised -= action;
        }

        public override void ClearListeners()
        {
            _onEventRaised = null;
        }

        public override void InvokeWithObject(object value)
        {
            Invoke("Inspector");
        }
    }
}
