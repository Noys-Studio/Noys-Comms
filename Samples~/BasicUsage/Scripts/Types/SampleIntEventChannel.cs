using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// An event channel that carries an int. In your own project you would make one with
    /// Noys > NoysComms > EventChannel > Create New (type "int"), which writes a class just like this.
    /// </summary>
    [CreateAssetMenu(menuName = "NoysComms/Samples/Int Event Channel", fileName = "EC_int_Sample")]
    public class SampleIntEventChannel : EventChannel<int> {}
}
