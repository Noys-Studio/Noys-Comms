using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Removes this GameObject's T component from a RuntimeSet at the chosen moments (e.g. OnDisable).
    /// The counterpart of AddToRuntimeSet. T must be a component or an interface.
    /// </summary>
    /// <typeparam name="T">The component or interface type stored in the set.</typeparam>
    public abstract class RemoveFromRuntimeSet<T> : CallOnRaiseFlag where T : class
    {
        [Tooltip("The set this GameObject's component is removed from.")]
        [SerializeField] private RuntimeSet<T> _set;

        /// <summary>Removes the component from the set now, whatever the chosen moments.</summary>
        public void RemoveManually()
        {
            RemoveComponentFromSet();
        }

        protected override void OnRaiseFlag()
        {
            RemoveComponentFromSet();
        }

        private void RemoveComponentFromSet()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null)
            {
                _set.Remove(component);
            }
        }
    }
}
