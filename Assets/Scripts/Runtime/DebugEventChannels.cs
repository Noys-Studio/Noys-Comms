#if UNITY_EDITOR
using System;
using System.Diagnostics;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Editor only. The global switch for event channel debug logs, and a helper that finds
    /// which class fired a channel.
    ///
    /// The switch is the V_bool_DebugEventChannels asset in a Resources folder. Turn its value on
    /// to log every channel that has Event Is Debuggable on. Without the asset, logging is off.
    /// </summary>
    public static class DebugEventChannels
    {
        private static VariableDebugEventChannels _debug;

        public static VariableDebugEventChannels Debug
        {
            get
            {
                if (_debug == null)
                {
                    _debug = Resources.Load<VariableDebugEventChannels>("V_bool_DebugEventChannels");
                    if (_debug == null)
                    {
                        _debug = ScriptableObject.CreateInstance<VariableDebugEventChannels>();
                        _debug.Value = false;
                    }
                }

                return _debug;
            }
        }

        /// <summary>
        /// Returns the name of the class that fired the channel: the first class in the call stack
        /// that isn't part of the event channel code. Slow (it reads the call stack), so it's only used
        /// for debug logs, and only when no sender was passed to Invoke.
        /// </summary>
        public static string GetCallerClassName()
        {
            StackFrame[] frames = new StackTrace().GetFrames();
            if (frames == null)
            {
                return "Unknown";
            }

            foreach (StackFrame frame in frames)
            {
                Type type = frame.GetMethod()?.DeclaringType;
                if (type == null ||
                    type == typeof(DebugEventChannels) ||
                    typeof(EventChannelBase).IsAssignableFrom(type))
                {
                    continue;
                }

                // Lambdas and async methods live in hidden classes named like "<>c";
                // report the class that contains them.
                while (type.Name.StartsWith("<") && type.DeclaringType != null)
                {
                    type = type.DeclaringType;
                }

                return type.Name;
            }

            return "Unknown";
        }
    }
}
#endif
