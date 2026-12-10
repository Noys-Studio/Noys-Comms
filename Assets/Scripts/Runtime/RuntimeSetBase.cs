using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Noys.Comms
{
    /// <summary>
    /// The non-generic base of every RuntimeSet&lt;T&gt;. It holds the Clear On Play option and the
    /// Play-mode handling, and lets one custom Inspector draw every RuntimeSet type.
    /// In game code, use RuntimeSet&lt;T&gt;.
    /// </summary>
    public abstract class RuntimeSetBase : ScriptableObject
    {
        [Tooltip("Off: a fixed list, filled in the editor (a catalog). It is never emptied automatically.\n" +
            "On: a list filled while playing. It is emptied when Play starts and stops, and when the game loads, " +
            "so it never keeps items from another session.")]
        [SerializeField] private bool _clearOnPlay = false;

        /// <summary>True if the set is emptied when Play starts and stops (and when the game loads).</summary>
        public bool ClearOnPlay => _clearOnPlay;

        /// <summary>The number of items in the set.</summary>
        public abstract int Count { get; }

        /// <summary>Empties the set and fills it with the items of the Copy From set. Fires OnChanged once.</summary>
        public abstract void CopyFrom();

        /// <summary>Empties the set. Fires OnChanged.</summary>
        public abstract void Clear();

        /// <summary>Empties the set without firing OnChanged.</summary>
        protected abstract void ClearItemsSilently();

        /// <summary>Removes every OnChanged listener.</summary>
        protected abstract void ClearListeners();

        // If you override these in a subclass, call base.OnEnable() / base.OnDisable().
        protected virtual void OnEnable()
        {
            // In a build (or entering Play with domain reload on), a runtime list starts empty.
            if (_clearOnPlay && Application.isPlaying)
            {
                ClearItemsSilently();
            }
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
#endif
        }

        protected virtual void OnDisable()
        {
#if UNITY_EDITOR
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
#endif
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                // Listeners never carry over to the next Play session.
                ClearListeners();
            }

            // ExitingEditMode: Play was pressed; start empty.
            // ExitingPlayMode: Play is stopping; empty the list before the scene objects in it are
            // destroyed, so the asset isn't left with "Missing" items.
            if (_clearOnPlay &&
                (state == PlayModeStateChange.ExitingEditMode || state == PlayModeStateChange.ExitingPlayMode))
            {
                if (Count > 0)
                {
                    ClearItemsSilently();
                    // Make sure the emptied list is what's saved in the asset.
                    EditorUtility.SetDirty(this);
                }
            }
        }
#endif
    }
}
