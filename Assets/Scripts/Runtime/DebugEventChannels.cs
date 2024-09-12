using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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
    }
}
