using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// The on/off switch for event channel logging in the editor. Create one named
    /// "V_bool_DebugEventChannels" in a Resources folder and tick its Initial Value: every channel with
    /// Event Is Debuggable on then logs who raised it, the value, and who is listening.
    /// Without the asset, logging stays off.
    /// </summary>
    [CreateAssetMenu(menuName = "NoysComms/Variables/DebugEventChannels",
        fileName = "V_bool_DebugEventChannels")]
    public class VariableDebugEventChannels : Variable<bool>
    {
    }
}
