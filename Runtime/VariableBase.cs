using System;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// The non-generic base of every Variable&lt;T&gt;. It exists so one custom Inspector can draw
    /// every Variable type. In game code, use Variable&lt;T&gt; and its typed Value instead.
    /// </summary>
    public abstract class VariableBase : ScriptableObject
    {
        /// <summary>The type of the value this Variable holds.</summary>
        public abstract Type ValueType { get; }

        /// <summary>
        /// The current value as an object, for the Inspector. Setting it works like setting Value,
        /// so OnChanged fires if the value changed.
        /// </summary>
        public abstract object CurrentValueAsObject { get; set; }

        /// <summary>Sets the current value back to the Initial Value, without firing OnChanged.</summary>
        public abstract void ResetToInitialValue();

        /// <summary>Fires OnChanged with the current value, whether or not it changed.</summary>
        public abstract void InvokeOnChanged();
    }
}
