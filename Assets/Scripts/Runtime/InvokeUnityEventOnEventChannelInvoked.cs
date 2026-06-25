using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms {
    public class InvokeUnityEventOnEventChannelInvoked : MonoBehaviour
    {
        [Header("Listening on")]
        [SerializeField]
        private EventChannelVoid _eventChannel;

        public UnityEvent OnEventChannelInvoked;

        private void OnEnable()
        {
            _eventChannel.AddListener(CallUnityEvent);
        }

        private void OnDisable()
        {
            _eventChannel.RemoveListener(CallUnityEvent);
        }

        private void CallUnityEvent()
        {
            OnEventChannelInvoked?.Invoke();
        }
    }
}
