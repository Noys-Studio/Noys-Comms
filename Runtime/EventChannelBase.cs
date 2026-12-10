using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Noys.Comms
{
    /// <summary>
    /// The shared base of every event channel: EventChannelVoid (no value) and EventChannel&lt;T&gt; (one value).
    /// An event channel is a ScriptableObject asset that objects can fire and listen to without knowing
    /// about each other: the sender references the asset, the listeners reference the same asset.
    ///
    /// In the editor, every channel drops all its listeners when Play stops, so listeners never carry
    /// over to the next Play session (even with domain reload off). Builds are not affected.
    /// </summary>
    public abstract class EventChannelBase : ScriptableObject
    {
        [FormerlySerializedAs("EventIsDebuggable")]
        [Tooltip("Log every time this channel fires, with who fired it and who is listening. " +
            "Only in the editor, and only while DebugEventChannels is on.")]
        [SerializeField] private bool _eventIsDebuggable = true;

        /// <summary>
        /// True to log every time this channel fires (in the editor, while DebugEventChannels is on).
        /// </summary>
        public bool EventIsDebuggable
        {
            get { return _eventIsDebuggable; }
            set { _eventIsDebuggable = value; }
        }

        /// <summary>The asset's name.</summary>
        public string ChannelName => name;

        /// <summary>How many listeners the channel has right now.</summary>
        public int ListenerCount
        {
            get
            {
                Delegate listeners = Listeners;
                return listeners == null ? 0 : listeners.GetInvocationList().Length;
            }
        }

        /// <summary>The type of the value the channel sends, or null for a channel without a value.</summary>
        public abstract Type ValueType { get; }

        /// <summary>The listeners, as one combined delegate. Null when there are none.</summary>
        protected abstract Delegate Listeners { get; }

        // If you override these in a subclass, call base.OnEnable() / base.OnDisable().
        protected virtual void OnEnable()
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
#endif
        }

        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
#endif
        }

        /// <summary>Removes every listener.</summary>
        public abstract void ClearListeners();

        /// <summary>
        /// Fires the channel with a value given as an object. Used by the Inspector's Raise Event button.
        /// In game code, use the typed Invoke instead.
        /// </summary>
        public abstract void InvokeWithObject(object value);

        /// <summary>
        /// Describes each listener as "object → method", for the Inspector and the Event Channel Monitor.
        /// </summary>
        public List<string> GetListenerDescriptions()
        {
            List<string> descriptions = new List<string>();
            Delegate listeners = Listeners;
            if (listeners == null)
            {
                return descriptions;
            }

            foreach (Delegate listener in listeners.GetInvocationList())
            {
                string target = listener.Target != null ? listener.Target.ToString() : "(static)";
                descriptions.Add($"{target} → {listener.Method.Name}");
            }
            return descriptions;
        }

        /// <summary>
        /// Logs that the channel fired, if debugging is on for it. Does nothing outside the editor.
        /// </summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        protected void LogInvoke(object sender, string valueDescription)
        {
#if UNITY_EDITOR
            if (!EventIsDebuggable || !DebugEventChannels.Debug.Value)
            {
                return;
            }

            string senderName = sender != null ? sender.ToString() : DebugEventChannels.GetCallerClassName();
            string value = valueDescription != null ? $"; Value: {valueDescription}" : "";
            Debug.Log($"- EventChannel: {name}; Raised by: {senderName}{value}", this);

            List<string> listeners = GetListenerDescriptions();
            Debug.Log(listeners.Count == 0
                ? "- Listeners: none"
                : "- Listeners:\n-      " + string.Join("\n-      ", listeners), this);
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // Play is stopping. Objects normally remove their listeners in OnDisable; this also drops
            // any they forgot, and lambdas, which can't be removed. Done before the edit-mode scene
            // comes back, so listeners added by [ExecuteAlways] scripts in edit mode are kept.
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                ClearListeners();
            }
        }
#endif
    }
}
