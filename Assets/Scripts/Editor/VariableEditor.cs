using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Noys.Comms
{
    /// <summary>
    /// The Inspector for every Variable. Shows the Initial Value as usual and, during Play,
    /// the Current Value (editable for common types) and a button to fire OnChanged.
    /// </summary>
    [CustomEditor(typeof(VariableBase), true)]
    public class VariableEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            VariableBase variable = (VariableBase)target;

            EditorGUILayout.Space();

            if (Application.isPlaying)
            {
                EditorGUILayout.LabelField("Play Mode", EditorStyles.boldLabel);
                DrawCurrentValue(variable);
                EditorGUILayout.HelpBox(
                    "Changing the Current Value fires OnChanged. It is not saved: the next time Play starts, " +
                    "the Variable starts from the Initial Value again.", MessageType.None);
            }

            using (new EditorGUI.DisabledScope(!Application.isPlaying))
            {
                if (GUILayout.Button(new GUIContent("Invoke OnChanged",
                    "Fires OnChanged with the current value. Only works during Play.")))
                {
                    variable.InvokeOnChanged();
                }
            }
        }

        // Keep the Current Value up to date while the game changes it.
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }

        private static void DrawCurrentValue(VariableBase variable)
        {
            Type type = variable.ValueType;
            object current = variable.CurrentValueAsObject;
            const string label = "Current Value";

            EditorGUI.BeginChangeCheck();
            object newValue;

            if (type == typeof(int)) newValue = EditorGUILayout.IntField(label, (int)current);
            else if (type == typeof(long)) newValue = EditorGUILayout.LongField(label, (long)current);
            else if (type == typeof(float)) newValue = EditorGUILayout.FloatField(label, (float)current);
            else if (type == typeof(double)) newValue = EditorGUILayout.DoubleField(label, (double)current);
            else if (type == typeof(bool)) newValue = EditorGUILayout.Toggle(label, (bool)current);
            else if (type == typeof(string)) newValue = EditorGUILayout.TextField(label, (string)current);
            else if (type == typeof(Vector2)) newValue = EditorGUILayout.Vector2Field(label, (Vector2)current);
            else if (type == typeof(Vector3)) newValue = EditorGUILayout.Vector3Field(label, (Vector3)current);
            else if (type == typeof(Color)) newValue = EditorGUILayout.ColorField(label, (Color)current);
            else if (type.IsEnum) newValue = EditorGUILayout.EnumPopup(label, (Enum)current);
            else if (typeof(Object).IsAssignableFrom(type))
                newValue = EditorGUILayout.ObjectField(label, current as Object, type, true);
            else
            {
                // Other types can't be edited here; show them as text.
                EditorGUILayout.LabelField(label, current != null ? current.ToString() : "null");
                EditorGUI.EndChangeCheck();
                return;
            }

            if (EditorGUI.EndChangeCheck())
            {
                variable.CurrentValueAsObject = newValue;
            }
        }
    }
}
