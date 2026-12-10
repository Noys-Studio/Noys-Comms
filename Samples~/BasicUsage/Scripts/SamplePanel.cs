using UnityEngine;

namespace Noys.Comms.Samples
{
    /// <summary>
    /// The on-screen panel of the Basic Usage sample. It only talks to ScriptableObjects:
    /// it reads the score Variable, lists the coins in the RuntimeSet, and raises the reset channel.
    /// It has no reference to the score keeper or to any coin in the scene.
    ///
    /// The panel is drawn with IMGUI (OnGUI), so it works in any project: no TextMeshPro,
    /// UI package or Input System needed.
    /// </summary>
    public class SamplePanel : MonoBehaviour
    {
        [Tooltip("The score, read every frame and listened to for changes.")]
        [SerializeField] private SampleIntVariable _score;

        [Tooltip("The coins that are active in the scene.")]
        [SerializeField] private SampleCoinSet _coins;

        [Tooltip("Raised by the Reset button.")]
        [SerializeField] private EventChannelVoid _resetRequested;

        private int _scoreChanges;
        private string _lastChange = "";
        private Vector2 _scroll;

        private void OnEnable()
        {
            if (_score != null) _score.AddListener(OnScoreChanged);
        }

        private void OnDisable()
        {
            if (_score != null) _score.RemoveListener(OnScoreChanged);
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(20, 20, 480, Screen.height - 40), GUI.skin.box);
            _scroll = GUILayout.BeginScrollView(_scroll);

            GUILayout.Label("Noys Comms: Basic Usage");
            GUILayout.Space(8);

            if (_score == null || _coins == null || _resetRequested == null)
            {
                GUILayout.Label("The panel is missing a reference. Select the Panel GameObject " +
                    "and assign the sample's assets in the Data folder.");
            }
            else
            {
                DrawScore();
                GUILayout.Space(12);
                DrawCoins();
                GUILayout.Space(12);
                DrawReset();
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        private void OnScoreChanged(int newScore)
        {
            _scoreChanges++;
            _lastChange = "Score changed to " + newScore;
        }

        // ---- The panel's sections ----

        private void DrawScore()
        {
            GUILayout.Label("VARIABLE: " + _score.name);
            GUILayout.Label("Score: " + _score.Value);
            GUILayout.Label($"The panel heard {_scoreChanges} change(s). {_lastChange}");

            // Any script can write a Variable. Everything listening to it hears the change.
            if (GUILayout.Button("Add 1 point (writes the Variable directly)"))
            {
                _score.Value++;
            }
        }

        private void DrawCoins()
        {
            GUILayout.Label("RUNTIMESET: " + _coins.name);
            GUILayout.Label($"Coins in the scene: {_coins.Count}");

            // Collecting turns the coin off, which removes it from the set. So pick the coin
            // while drawing, and collect it after the loop, not while going through the list.
            SampleCoin coinToCollect = null;
            foreach (SampleCoin coin in _coins.Items)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label($"{coin.name}: {coin.Value} point(s)", GUILayout.Width(260));
                if (GUILayout.Button("Collect"))
                {
                    coinToCollect = coin;
                }
                GUILayout.EndHorizontal();
            }

            if (_coins.IsEmpty)
            {
                GUILayout.Label("All coins collected. Press Reset to bring them back.");
            }

            if (coinToCollect != null)
            {
                // The coin raises the "coin collected" channel. The score keeper hears it and adds the points.
                coinToCollect.Collect();
            }
        }

        private void DrawReset()
        {
            GUILayout.Label("EVENT CHANNEL: " + _resetRequested.name);

            // Two listeners react, without knowing about this panel: the score keeper (in code)
            // and the Coin Restorer (an InvokeUnityEventOnEventChannelInvoked wired in the Inspector).
            if (GUILayout.Button("Reset (score to its Initial Value, coins back on)"))
            {
                _resetRequested.Invoke(this);
            }

            GUILayout.Space(8);
            GUILayout.Label("Try this: select the assets in the Data folder while playing. The Inspectors show " +
                "the live values and the listeners, and let you raise the channels or change the score. " +
                "Noys > NoysComms > Event Channel Monitor lists every channel and who listens.");
        }
    }
}
