using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Noys.Comms
{
    /// <summary>
    /// The shared base of NoysAction and NoysAction&lt;T&gt;.
    ///
    /// In the editor, every NoysAction drops all its listeners when Play stops. This matters for
    /// static NoysActions when domain reload is off: static fields then survive between Play sessions,
    /// and listeners added in one session (lambdas included) would still be there in the next.
    /// Builds are not affected: each launch starts with fresh static fields.
    /// </summary>
    public abstract class NoysActionBase
    {
        protected NoysActionBase()
        {
#if UNITY_EDITOR
            Registry.Register(this);
#endif
        }

        /// <summary>Removes every listener.</summary>
        public abstract void RemoveAllListeners();

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
        private static void InitializeRegistry()
        {
            Registry.Initialize();
        }

        // Editor only. Remembers every NoysAction created, to clear them when Play stops.
        // References are weak, so a NoysAction that nothing else uses can still be garbage collected.
        private static class Registry
        {
            private static readonly List<WeakReference<NoysActionBase>> _actions =
                new List<WeakReference<NoysActionBase>>();
            private static readonly object _lock = new object();
            private static int _pruneAt = 256;

            public static void Initialize()
            {
                EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
                EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            }

            public static void Register(NoysActionBase action)
            {
                lock (_lock)
                {
                    _actions.Add(new WeakReference<NoysActionBase>(action));

                    // Now and then, forget the ones that were garbage collected, so the list doesn't grow forever.
                    if (_actions.Count >= _pruneAt)
                    {
                        _actions.RemoveAll(reference => !reference.TryGetTarget(out _));
                        _pruneAt = Math.Max(256, _actions.Count * 2);
                    }
                }
            }

            private static void OnPlayModeStateChanged(PlayModeStateChange state)
            {
                if (state != PlayModeStateChange.ExitingPlayMode)
                {
                    return;
                }

                lock (_lock)
                {
                    _actions.RemoveAll(reference => !reference.TryGetTarget(out _));
                    foreach (WeakReference<NoysActionBase> reference in _actions)
                    {
                        if (reference.TryGetTarget(out NoysActionBase action))
                        {
                            action.RemoveAllListeners();
                        }
                    }
                }
            }
        }
#endif
    }

    /// <summary>
    /// A plain C# event without a value, with the same AddListener / RemoveListener / Invoke API
    /// as event channels. Use it for events that live in code (e.g. a static event on a UI class)
    /// instead of in an asset.
    /// </summary>
    public class NoysAction : NoysActionBase
    {
        private Action _action;

        public void AddListener(Action action)
        {
            _action += action;
        }

        public void RemoveListener(Action action)
        {
            _action -= action;
        }

        public override void RemoveAllListeners()
        {
            _action = null;
        }

        /// <summary>Calls every listener.</summary>
        public void Invoke()
        {
            _action?.Invoke();
        }
    }

    /// <summary>
    /// A plain C# event that sends one value of type T, with the same API as event channels.
    /// </summary>
    /// <typeparam name="T">The type of the value sent.</typeparam>
    public class NoysAction<T> : NoysActionBase
    {
        private Action<T> _action;

        public void AddListener(Action<T> action)
        {
            _action += action;
        }

        public void RemoveListener(Action<T> action)
        {
            _action -= action;
        }

        public override void RemoveAllListeners()
        {
            _action = null;
        }

        /// <summary>Calls every listener with this value.</summary>
        public void Invoke(T value)
        {
            _action?.Invoke(value);
        }
    }
}
