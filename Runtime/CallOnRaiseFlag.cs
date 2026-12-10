using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Base for components that do something at chosen moments of their lifecycle:
    /// Awake, OnEnable, Start, OnDisable and/or OnDestroy. Pick the moments in the Inspector
    /// (Raise Event), and put the work in OnRaiseFlag.
    /// </summary>
    public abstract class CallOnRaiseFlag : MonoBehaviour
    {
        [Tooltip("When OnRaiseFlag runs. You can pick more than one.")]
        [SerializeField] private RaiseFlag _raiseEvent = RaiseFlag.Awake;

        // If you override these in a subclass, call the base method.
        protected virtual void Awake()
        {
            if (HasEventFlag(RaiseFlag.Awake)) OnRaiseFlag();
        }

        protected virtual void OnEnable()
        {
            if (HasEventFlag(RaiseFlag.OnEnable)) OnRaiseFlag();
        }

        protected virtual void Start()
        {
            if (HasEventFlag(RaiseFlag.Start)) OnRaiseFlag();
        }

        protected virtual void OnDisable()
        {
            if (HasEventFlag(RaiseFlag.OnDisable)) OnRaiseFlag();
        }

        protected virtual void OnDestroy()
        {
            if (HasEventFlag(RaiseFlag.OnDestroy)) OnRaiseFlag();
        }

        /// <summary>The work to do at the chosen moments.</summary>
        protected abstract void OnRaiseFlag();

        private bool HasEventFlag(RaiseFlag flag)
        {
            return (_raiseEvent & flag) == flag;
        }
    }
}
