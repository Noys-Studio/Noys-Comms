using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// A RuntimeSet of the coins that are active in the scene. In your own project you would make one with
    /// Noys > NoysComms > RuntimeSet > Create New (type "SampleCoin"), which also writes
    /// AddToSampleCoinSet and RemoveFromSampleCoinSet.
    /// </summary>
    [CreateAssetMenu(menuName = "NoysComms/Samples/Coin Set", fileName = "RS_SampleCoins")]
    public class SampleCoinSet : RuntimeSet<SampleCoin> {}
}
