using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

public class EventChannelMonitorWindow : EditorWindow
{
    private Vector2 _scroll;

    [MenuItem("Noys/NoysComms/Event Channel Monitor")]
    public static void Open()
    {
        GetWindow<EventChannelMonitorWindow>("Event Monitor");
    }

    private void OnGUI()
    {
        GUILayout.Label("📡 Live Event Channel Monitor", EditorStyles.boldLabel);

        var eventChannels = FindAllEventChannels();

        _scroll = GUILayout.BeginScrollView(_scroll);

        foreach (var channel in eventChannels)
        {
            EditorGUILayout.BeginVertical("box");

            EditorGUILayout.LabelField($"🔸 {channel.ChannelName}", EditorStyles.boldLabel);
            EditorGUILayout.LabelField($"Listeners: {channel.ListenerCount}");

            var listeners = channel.GetListenerDescriptions();
            foreach (var l in listeners)
            {
                EditorGUILayout.LabelField($"  ↳ {l}", EditorStyles.miniLabel);
            }

            EditorGUILayout.EndVertical();
        }

        GUILayout.EndScrollView();
    }

    private List<IEventChannelDebug> FindAllEventChannels()
    {
        var paths = AssetDatabase.FindAssets("t:ScriptableObject");
        var result = new List<IEventChannelDebug>();

        foreach (var guid in paths)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var obj = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);

            if (obj is IEventChannelDebug debugChannel)
            {
                result.Add(debugChannel);
            }
        }

        return result;
    }
}
