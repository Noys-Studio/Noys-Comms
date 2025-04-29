using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

#if UNITY_EDITOR
namespace Noys.Comms
{
    public static class DebugEventChannels
    {
        private static VariableDebugEventChannels _debug;

        public static VariableDebugEventChannels Debug
        {
            get
            {
                if (_debug == null)
                {
                    _debug = Resources.Load("V_bool_DebugEventChannels") as VariableDebugEventChannels;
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
        /// Gets the name of the class that called RaiseEvent.
        /// </summary>
        /// <returns>The name of the calling class.</returns>
        public static string GetCallerClassName()
        {
            // Create a stack trace
            StackTrace stackTrace = new StackTrace();

            // Get the calling frame (2 levels back to exclude RaiseEvent and the StackTrace getter)
            StackFrame callerFrame = stackTrace.GetFrame(2);

            // Get the calling method
            var method = callerFrame.GetMethod();

            // Get the name of the class where the calling method is located
            return method.DeclaringType?.Name ?? "Unknown";
        }
    }
}
#endif