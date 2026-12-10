using UnityEditor;
using UnityEngine;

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
            EditorGUI.BeginChangeCheck();
            // Types the field can't edit are shown as text.
            object newValue = InspectorValueField.Draw("Current Value", variable.ValueType, variable.CurrentValueAsObject);

            if (EditorGUI.EndChangeCheck())
            {
                variable.CurrentValueAsObject = newValue;
            }
        }
    }
}
