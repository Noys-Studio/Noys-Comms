using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Lists every event channel in the project with its current listeners. Most useful during Play.
    /// Menu: Noys > NoysComms > Event Channel Monitor.
    /// </summary>
    public class EventChannelMonitorWindow : EditorWindow
    {
        private readonly List<EventChannelBase> _channels = new List<EventChannelBase>();
        private Vector2 _scroll;
        private bool _onlyWithListeners;

        private void OnEnable()
        {
            FindAllEventChannels();
            EditorApplication.projectChanged += FindAllEventChannels;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= FindAllEventChannels;
        }

        // Called about 10 times per second: keeps the listener counts live during Play.
        private void OnInspectorUpdate()
        {
            if (Application.isPlaying)
            {
                Repaint();
            }
        }

        private void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                _onlyWithListeners = GUILayout.Toggle(_onlyWithListeners, "Only with listeners",
                    EditorStyles.toolbarButton);
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Refresh", EditorStyles.toolbarButton))
                {
                    FindAllEventChannels();
                }
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            foreach (EventChannelBase channel in _channels)
            {
                // A channel asset deleted since the last refresh.
                if (channel == null)
                {
                    continue;
                }

                List<string> listeners = channel.GetListenerDescriptions();
                if (_onlyWithListeners && listeners.Count == 0)
                {
                    continue;
                }

                using (new EditorGUILayout.VerticalScope("box"))
                {
                    using (new EditorGUILayout.HorizontalScope())
                    {
                        EditorGUILayout.LabelField(channel.ChannelName, EditorStyles.boldLabel);
                        if (GUILayout.Button("Select", GUILayout.Width(60)))
                        {
                            Selection.activeObject = channel;
                        }
                    }

                    EditorGUILayout.LabelField($"Listeners: {listeners.Count}");
                    foreach (string listener in listeners)
                    {
                        EditorGUILayout.LabelField("    " + listener, EditorStyles.miniLabel);
                    }
                }
            }

            EditorGUILayout.EndScrollView();
        }

        [MenuItem("Noys/NoysComms/Event Channel Monitor")]
        public static void Open()
        {
            GetWindow<EventChannelMonitorWindow>("Event Monitor");
        }

        // Searching the project is slow, so it's done when the window opens, when assets change,
        // and on Refresh; not on every repaint.
        private void FindAllEventChannels()
        {
            _channels.Clear();

            foreach (string guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.GetMainAssetTypeAtPath(path) is System.Type type &&
                    typeof(EventChannelBase).IsAssignableFrom(type))
                {
                    _channels.Add(AssetDatabase.LoadAssetAtPath<EventChannelBase>(path));
                }
            }

            _channels.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            Repaint();
        }
    }
}
