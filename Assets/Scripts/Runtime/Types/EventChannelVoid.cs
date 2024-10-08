using Noys.Comms;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "NoysComms/EventChannels/EventChannelVoid", fileName = "EC_void_")]
public class EventChannelVoid : ScriptableObject
{
    public bool EventIsDebuggable = false;
    public UnityAction OnEventRaised;

    [Button("Raise Event")]
    public void RaiseEvent()
    {
        if (DebugEventChannels.Debug.Value &&
            EventIsDebuggable) Debug.Log($"- EventChannelRaised : {name} -");
        if (OnEventRaised != null)
            OnEventRaised.Invoke();
    }

    // Remove all listeners from OnEventRaised
    public void ClearListeners()
    {
        OnEventRaised = null;
    }
}
