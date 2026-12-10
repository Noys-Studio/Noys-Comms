using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Adds this GameObject's T component to a RuntimeSet at the chosen moments (e.g. OnEnable).
    /// Pair it with RemoveFromRuntimeSet (e.g. on OnDisable) to keep a live list of objects in the scene.
    /// T must be a component or an interface, because it is found with GetComponent.
    /// Make a type for your component with Noys > NoysComms > RuntimeSet > Create New.
    /// </summary>
    /// <typeparam name="T">The component or interface type stored in the set.</typeparam>
    public abstract class AddToRuntimeSet<T> : CallOnRaiseFlag where T : class
    {
        [Tooltip("The set this GameObject's component is added to.")]
        [SerializeField] private RuntimeSet<T> _set;

        /// <summary>Adds the component to the set now, whatever the chosen moments.</summary>
        public void AddManually()
        {
            AddComponentToSet();
        }

        protected override void OnRaiseFlag()
        {
            AddComponentToSet();
        }

        private void AddComponentToSet()
        {
            if (_set == null) return;

            T component = GetComponent<T>();
            if (component != null)
            {
                _set.Add(component);
            }
        }
    }
}
