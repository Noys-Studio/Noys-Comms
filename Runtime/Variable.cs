using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Noys.Comms
{
    /// <summary>
    /// A value stored in a ScriptableObject asset, so any object can read it, change it and
    /// listen for changes without a direct reference to whoever owns it.
    ///
    /// It has two values:
    /// - Initial Value: set in the Inspector and saved in the asset. Nothing changes it during Play.
    /// - Value: what the game reads and writes. It is never saved, and starts as the Initial Value
    ///   when the asset loads and every time Play starts in the editor (also when domain reload is off).
    ///   So a change made during Play never ends up in the asset file.
    ///
    /// For class types (a List, a reference to another object), Value starts as the same object
    /// as the Initial Value, not a copy. Changing that object (e.g. adding to the list) during Play
    /// also changes the Initial Value. Assigning a new object to Value does not.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    public class Variable<T> : VariableBase
    {
        [FormerlySerializedAs("_value")]
        [Tooltip("The value this Variable starts with: when the game starts, and each time Play starts in the editor.")]
        [SerializeField] protected T _initialValue;

        [Tooltip("Fire OnChanged when Value changes.")]
        [SerializeField] private bool _invokeEventOnChanged = true;

        /// <summary>
        /// The current value. Setting it fires OnChanged if the value is different
        /// (and Invoke Event On Changed is on).
        /// </summary>
        public T Value
        {
            get { return _currentValue; }
            set
            {
                T lastValue = _currentValue;
                _currentValue = value;
                if (_invokeEventOnChanged &&
                    !EqualityComparer<T>.Default.Equals(lastValue, value))
                {
                    _onChanged?.Invoke(value);
                }
            }
        }

        /// <summary>
        /// The value saved in the asset, which Value is reset to. Changing it does not change Value
        /// during Play: it applies the next time Play starts. In the editor, outside Play, it also
        /// sets Value and marks the asset as changed so Unity saves it.
        /// </summary>
        public T InitialValue
        {
            get { return _initialValue; }
            set
            {
                _initialValue = value;
#if UNITY_EDITOR
                if (!Application.isPlaying)
                {
                    _currentValue = value;
                }
                EditorUtility.SetDirty(this);
#endif
            }
        }

        /// <summary>True if the current value is null.</summary>
        public bool IsEmpty => _currentValue == null;

        public override Type ValueType => typeof(T);

        public override object CurrentValueAsObject
        {
            get { return _currentValue; }
            set { Value = (T)value; }
        }

        // The value during Play. Never saved, so the asset file doesn't change while playing.
        [NonSerialized] protected T _currentValue;

        private UnityAction<T> _onChanged;

        // If you override these in a subclass, call base.OnEnable() / base.OnDisable().
        protected virtual void OnEnable()
        {
            // Runs when the asset loads: when the game starts, and in the editor
            // when entering Play with domain reload on.
            ResetToInitialValue();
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
        private void OnValidate()
        {
            // The Initial Value was edited in the Inspector. Outside Play, Value follows it.
            if (!Application.isPlaying)
            {
                ResetToInitialValue();
            }
        }
#endif

        /// <summary>
        /// Called with the new value whenever Value changes.
        /// Remember to remove the listener when the listening object is disabled or destroyed.
        /// </summary>
        public void AddListener(UnityAction<T> action)
        {
            _onChanged += action;
        }

        public void RemoveListener(UnityAction<T> action)
        {
            _onChanged -= action;
        }

        public override void ResetToInitialValue()
        {
            _currentValue = _initialValue;
        }

        public override void InvokeOnChanged()
        {
            _onChanged?.Invoke(_currentValue);
        }

#if UNITY_EDITOR
        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // ExitingEditMode: Play was pressed, and no Awake has run yet. With domain reload off
            // the asset stays loaded, so OnEnable doesn't run again; this is what resets it.
            // EnteredEditMode: Play stopped. Go back to the Initial Value, so editor tools
            // don't see the value from the last session.
            if (state == PlayModeStateChange.ExitingEditMode ||
                state == PlayModeStateChange.EnteredEditMode)
            {
                ResetToInitialValue();
            }
        }
#endif
    }
}
