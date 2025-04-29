using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
	public class EventChannel<T> : ScriptableObject, IEventChannelDebug
	{
		public bool EventIsDebuggable = true;

		private UnityAction<T> OnEventRaised;
		private List<UnityAction<T>> _dynamicListeners = new();

        public string ChannelName => name;

        public int ListenerCount => _dynamicListeners.Count;

        [Button("Raise Event")]
		public void Invoke(T value, object sender = null)
		{
#if UNITY_EDITOR
			if (DebugEventChannels.Debug.Value &&
				EventIsDebuggable)
			{
                var senderName = sender != null ? sender.ToString() : DebugEventChannels.GetCallerClassName();
                Debug.Log($"- EventChannel: {name}; Raised by: {senderName}");

				// Debug all listeners
				Debug.Log("- Dynamic Listeners:");
                foreach (var listener in _dynamicListeners)
                {
                    Debug.Log($"-      Method: {listener.Method.Name};" +
						$" GO and class: {listener.Target}");
                }
            }
#endif

            OnEventRaised?.Invoke(value);
        }

		public void AddListener(UnityAction<T> action)
		{
#if UNITY_EDITOR
			if (EventIsDebuggable)
			{
				_dynamicListeners.Add(action);
			}
#endif

			OnEventRaised += action;
		}

		public void RemoveListener(UnityAction<T> action)
		{
#if UNITY_EDITOR
			if (EventIsDebuggable)
			{
				_dynamicListeners.Remove(action);
			}
#endif

			OnEventRaised -= action;
		}

		// Remove all listeners from OnEventRaised
		public void ClearListeners()
		{
			OnEventRaised = null;
#if UNITY_EDITOR
			_dynamicListeners.Clear();
#endif
		}

        public List<string> GetListenerDescriptions()
        {
            return _dynamicListeners.Select(listener =>
				$"{listener.Target} → {listener.Method.Name}"
			).ToList();
        }
    }
}
