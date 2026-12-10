using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// The Inspector for every event channel: the usual fields, a Raise Event button
    /// (with a value field for channels that send one), and the current listeners.
    /// </summary>
    [CustomEditor(typeof(EventChannelBase), true)]
    public class EventChannelEditor : Editor
    {
        // The value sent by the Raise Event button. Kept while the Inspector is open.
        private object _testValue;

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            EventChannelBase channel = (EventChannelBase)target;
            Type valueType = channel.ValueType;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Raise Event", EditorStyles.boldLabel);

            bool canRaise = true;
            if (valueType != null)
            {
                if (InspectorValueField.IsSupported(valueType))
                {
                    if (_testValue == null || !valueType.IsInstanceOfType(_testValue))
                    {
                        _testValue = InspectorValueField.DefaultValue(valueType);
                    }
                    _testValue = InspectorValueField.Draw("Value", valueType, _testValue);
                }
                else if (valueType.IsValueType)
                {
                    // Can't edit this type here, but its default value can still be sent.
                    EditorGUILayout.LabelField("Value", $"default({valueType.Name})");
                    _testValue = InspectorValueField.DefaultValue(valueType);
                }
                else
                {
                    EditorGUILayout.HelpBox(
                        $"{valueType.Name} values can't be entered here. Raise this channel from code.",
                        MessageType.None);
                    canRaise = false;
                }
            }

            using (new EditorGUI.DisabledScope(!canRaise))
            {
                if (GUILayout.Button("Raise Event"))
                {
                    channel.InvokeWithObject(_testValue);
                }
            }

            EditorGUILayout.Space();
            List<string> listeners = channel.GetListenerDescriptions();
            EditorGUILayout.LabelField($"Listeners ({listeners.Count})", EditorStyles.boldLabel);
            foreach (string listener in listeners)
            {
                EditorGUILayout.LabelField(listener, EditorStyles.miniLabel);
            }
        }

        // Keep the listener list up to date during Play.
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }
    }
}
