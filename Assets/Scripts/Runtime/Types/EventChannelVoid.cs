using Noys.Comms;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "NoysComms/Event Channels/void", fileName = "EC_void_")]
public class EventChannelVoid : ScriptableObject
{
    public bool EventIsDebuggable = false;

    private UnityAction OnEventRaised;
    private List<UnityAction> _dynamicListeners = new();

    [Button("Raise Event")]
    public void Invoke()
    {
#if UNITY_EDITOR
        if (DebugEventChannels.Debug.Value &&
                EventIsDebuggable)
        {
            Debug.Log($"- EventChannel: {name}; Raised by class: " +
                $"{DebugEventChannels.GetCallerClassName()}");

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
            OnEventRaised.Invoke();
    }

    public void AddListener(UnityAction action)
    {
        if (EventIsDebuggable)
        {
            _dynamicListeners.Add(action);
        }

        OnEventRaised += action;
    }

    public void RemoveListener(UnityAction action)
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
