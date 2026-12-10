using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// Keeps the score. It listens to two channels and writes the result into a Variable:
    /// it never references the coins or the panel, and they never reference it.
    ///
    /// Listeners are added in OnEnable and removed in OnDisable, the usual pattern for channels.
    /// </summary>
    public class SampleScoreKeeper : MonoBehaviour
    {
        [Header("Listening on")]
        [Tooltip("Fired with a coin's value when a coin is collected.")]
        [SerializeField] private SampleIntEventChannel _coinCollected;

        [Tooltip("Fired when the player presses Reset.")]
        [SerializeField] private EventChannelVoid _resetRequested;

        [Header("Writing to")]
        [Tooltip("The score. Anything can read it, or listen to it to know when it changes.")]
        [SerializeField] private SampleIntVariable _score;

        private void OnEnable()
        {
            if (_coinCollected != null) _coinCollected.AddListener(OnCoinCollected);
            if (_resetRequested != null) _resetRequested.AddListener(OnResetRequested);
        }

        private void OnDisable()
        {
            if (_coinCollected != null) _coinCollected.RemoveListener(OnCoinCollected);
            if (_resetRequested != null) _resetRequested.RemoveListener(OnResetRequested);
        }

        private void OnCoinCollected(int value)
        {
            _score.Value += value;
        }

        private void OnResetRequested()
        {
            _score.ResetToInitialValue();
            // ResetToInitialValue doesn't fire OnChanged, so tell the listeners ourselves.
            _score.InvokeOnChanged();
        }
    }
}
