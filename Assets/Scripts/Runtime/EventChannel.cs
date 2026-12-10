using System;
using UnityEngine.Events;

namespace Noys.Comms
{
    /// <summary>
    /// An event channel that sends one value of type T to every listener.
    /// Make a channel type for your value with Noys > NoysComms > EventChannel > Create New,
    /// then create the asset from the Create menu.
    ///
    /// Listeners should be added in OnEnable and removed in OnDisable.
    /// </summary>
    /// <typeparam name="T">The type of the value sent.</typeparam>
    public class EventChannel<T> : EventChannelBase
    {
        private UnityAction<T> _onEventRaised;

        public override Type ValueType => typeof(T);

        protected override Delegate Listeners => _onEventRaised;

        /// <summary>Fires the channel: calls every listener with this value.</summary>
        public void Invoke(T value)
        {
            Invoke(value, null);
        }

        /// <summary>
        /// Fires the channel: calls every listener with this value.
        /// The sender only shows in the debug log; without it, the log finds the calling class itself.
        /// </summary>
        public void Invoke(T value, object sender)
        {
            LogInvoke(sender, value != null ? value.ToString() : "null");
            _onEventRaised?.Invoke(value);
        }

        public void AddListener(UnityAction<T> action)
        {
            _onEventRaised += action;
        }

        public void RemoveListener(UnityAction<T> action)
        {
            _onEventRaised -= action;
        }

        public override void ClearListeners()
        {
            _onEventRaised = null;
        }

        public override void InvokeWithObject(object value)
        {
            Invoke(value == null ? default : (T)value, "Inspector");
        }
    }
}
