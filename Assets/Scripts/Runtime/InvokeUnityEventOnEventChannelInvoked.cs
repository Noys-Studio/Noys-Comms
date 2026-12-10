using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace Noys.Comms
{
    /// <summary>
    /// Invokes a UnityEvent every time an EventChannelVoid fires, while this component is enabled.
    /// Lets you react to a channel (e.g. DayStarted) in the Inspector without writing a script.
    /// </summary>
    public class InvokeUnityEventOnEventChannelInvoked : MonoBehaviour
    {
        [Header("Listening on")]
        [Tooltip("The channel to listen to.")]
        [SerializeField] private EventChannelVoid _eventChannel;

        [FormerlySerializedAs("OnEventChannelInvoked")]
        [Tooltip("Invoked every time the channel fires.")]
        [SerializeField] private UnityEvent _onEventChannelInvoked = new UnityEvent();

        /// <summary>The event invoked every time the channel fires. Add or remove listeners from code here.</summary>
        public UnityEvent OnEventChannelInvoked => _onEventChannelInvoked;

        private void OnEnable()
        {
            if (_eventChannel != null)
            {
                _eventChannel.AddListener(CallUnityEvent);
            }
        }

        private void OnDisable()
        {
            if (_eventChannel != null)
            {
                _eventChannel.RemoveListener(CallUnityEvent);
            }
        }

        private void CallUnityEvent()
        {
            _onEventChannelInvoked?.Invoke();
        }
    }
}
