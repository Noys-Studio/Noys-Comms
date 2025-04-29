using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
	public class EventChannel<T> : ScriptableObject
	{
		public bool EventIsDebuggable = true;

		private UnityAction<T> OnEventRaised;
		private List<UnityAction<T>> _dynamicListeners = new();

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

			if (OnEventRaised != null)
				OnEventRaised.Invoke(value);
		}

		public void AddListener(UnityAction<T> action)
		{
			if (EventIsDebuggable)
			{
				_dynamicListeners.Add(action);
			}

			OnEventRaised += action;
		}

		public void RemoveListener(UnityAction<T> action)
		{
			if (EventIsDebuggable)
			{
				_dynamicListeners.Remove(action);
			}

			OnEventRaised -= action;
		}

		// Remove all listeners from OnEventRaised
		public void ClearListeners()
		{
			OnEventRaised = null;
			_dynamicListeners.Clear();
		}
	}
}
