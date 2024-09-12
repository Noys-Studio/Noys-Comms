using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Noys.Comms
{
	public class EventChannel<T> : ScriptableObject
	{
		public bool EventIsDebuggable = false;
		public UnityAction<T> OnEventRaised;

		[Button("Raise Event")]
		public void RaiseEvent(T value)
		{
			if (DebugEventChannels.Debug.Value &&
				EventIsDebuggable) Debug.Log($"- EventChannelRaised : {name} -");
			if (OnEventRaised != null)
				OnEventRaised.Invoke(value);
		}

		// Remove all listeners from OnEventRaised
		public void ClearListeners()
		{
			OnEventRaised = null;
		}
	}
}
