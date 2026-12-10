using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// A Variable that holds an int. In your own project you would make one with
    /// Noys > NoysComms > Variable > Create New (type "int").
    /// </summary>
    [CreateAssetMenu(menuName = "NoysComms/Samples/Int Variable", fileName = "V_int_Sample")]
    public class SampleIntVariable : Variable<int> {}
}
