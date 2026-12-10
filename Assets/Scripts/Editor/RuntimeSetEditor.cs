using UnityEditor;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// The Inspector for every RuntimeSet: the usual fields, plus Copy From and Clear buttons.
    /// Both can be undone with Ctrl+Z.
    /// </summary>
    [CustomEditor(typeof(RuntimeSetBase), true)]
    public class RuntimeSetEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            RuntimeSetBase set = (RuntimeSetBase)target;

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button(new GUIContent("Copy From",
                    "Replace the items with the ones in the Copy From set.")))
                {
                    Undo.RecordObject(set, "Copy From RuntimeSet");
                    set.CopyFrom();
                    EditorUtility.SetDirty(set);
                }

                if (GUILayout.Button(new GUIContent("Clear", "Remove every item.")))
                {
                    Undo.RecordObject(set, "Clear RuntimeSet");
                    set.Clear();
                    EditorUtility.SetDirty(set);
                }
            }
        }

        // Keep the item list up to date while the game changes it.
        public override bool RequiresConstantRepaint()
        {
            return Application.isPlaying;
        }
    }
}
