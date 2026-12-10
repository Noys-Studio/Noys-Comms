using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// A coin in the scene. When collected, it tells the game through an event channel and turns itself off.
    /// It doesn't know who listens: the score keeper, a sound or an achievement could all react.
    ///
    /// The coin doesn't add itself to the coin list either: the AddToSampleCoinSet and
    /// RemoveFromSampleCoinSet components on the same GameObject do that, on OnEnable and OnDisable.
    /// </summary>
    public class SampleCoin : MonoBehaviour
    {
        [Tooltip("How many points this coin is worth.")]
        [SerializeField] private int _value = 1;

        [Tooltip("Fired with the coin's value when it's collected.")]
        [SerializeField] private SampleIntEventChannel _coinCollected;

        public int Value => _value;

        public void Collect()
        {
            if (_coinCollected != null)
            {
                // Passing "this" as the sender shows the coin's name in the channel's debug log.
                _coinCollected.Invoke(_value, this);
            }
            gameObject.SetActive(false);
        }
    }
}
