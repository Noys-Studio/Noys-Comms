using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Puts this GameObject's T component into a Variable at the chosen moments (e.g. Awake),
    /// so other objects can reach it through the Variable (e.g. "the current player").
    /// T must be a component or an interface, because it is found with GetComponent.
    /// Make a type for your component with Noys > NoysComms > Variable > Create New.
    /// </summary>
    /// <typeparam name="T">The component or interface type of the Variable.</typeparam>
    public abstract class AddToVariable<T> : CallOnRaiseFlag
    {
        [Tooltip("The Variable this GameObject's component is put into.")]
        [SerializeField] protected Variable<T> _variable;

        protected override void OnRaiseFlag()
        {
            if (_variable == null) return;

            _variable.Value = GetComponent<T>();
        }
    }
}
