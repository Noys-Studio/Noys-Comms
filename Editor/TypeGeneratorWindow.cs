using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// The shared window behind EventChannel, Variable and RuntimeSet > Create New.
    /// You type a type; it checks the type, shows which scripts it will write, asks before
    /// overwriting, and writes them.
    /// </summary>
    public abstract class TypeGeneratorWindow : EditorWindow
    {
        /// <summary>What the window generates, e.g. "EventChannel", for messages.</summary>
        protected abstract string WhatItMakes { get; }

        private const string FolderPrefKey = "Noys.Comms.TypeGenerator.Folder";
        private const string DefaultFolder = "Assets/NoysComms/Scripts/Runtime/Types/";

        private string _typeText = "";
        private string _folder;

        protected virtual void OnEnable()
        {
            // The folder is remembered between uses, shared by the three windows.
            _folder = EditorPrefs.GetString(FolderPrefKey, DefaultFolder);
            minSize = new Vector2(420, 220);
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField($"Create a new {WhatItMakes} type", EditorStyles.boldLabel);
            EditorGUILayout.Space();

            _typeText = EditorGUILayout.TextField(new GUIContent("Type",
                "A C# type, e.g. float, BugSO, UnityEngine.Vector3, List<int> or int[]."), _typeText);

            EditorGUI.BeginChangeCheck();
            _folder = EditorGUILayout.TextField(new GUIContent("Folder",
                "Where the scripts are written. Must be inside Assets."), _folder);
            if (EditorGUI.EndChangeCheck())
            {
                EditorPrefs.SetString(FolderPrefKey, _folder);
            }

            EditorGUILayout.Space();

            // Check everything, and show the first problem found.
            string folder = TypeScriptGenerator.NormalizeFolder(_folder, out string error);
            TypeScriptGenerator.ParsedType type = null;
            List<TypeScriptGenerator.ScriptTemplate> templates = null;
            string note = null;

            if (error == null)
            {
                type = TypeScriptGenerator.Parse(_typeText, out error);
            }
            if (error == null)
            {
                templates = GetTemplates(type, out error, out note);
            }

            if (error != null)
            {
                if (!string.IsNullOrWhiteSpace(_typeText))
                {
                    EditorGUILayout.HelpBox(error, MessageType.Warning);
                }
            }
            else
            {
                EditorGUILayout.LabelField("Will create:", EditorStyles.boldLabel);
                foreach (TypeScriptGenerator.ScriptTemplate template in templates)
                {
                    string path = TypeScriptGenerator.ScriptPath(folder, template, type);
                    string exists = File.Exists(path) ? "   (already exists)" : "";
                    EditorGUILayout.LabelField(path + exists, EditorStyles.miniLabel);
                }
                if (note != null)
                {
                    EditorGUILayout.HelpBox(note, MessageType.Info);
                }
            }

            EditorGUILayout.Space();
            using (new EditorGUI.DisabledScope(error != null))
            {
                if (GUILayout.Button("Generate"))
                {
                    Generate(folder, templates, type);
                }
            }
        }

        /// <summary>
        /// The scripts to write for this type. Return an error message instead if the type
        /// can't be used (e.g. a value type for a RuntimeSet).
        /// </summary>
        protected abstract List<TypeScriptGenerator.ScriptTemplate> GetTemplates(
            TypeScriptGenerator.ParsedType type, out string error, out string note);

        private void Generate(string folder, List<TypeScriptGenerator.ScriptTemplate> templates,
            TypeScriptGenerator.ParsedType type)
        {
            List<string> existing = templates
                .Select(t => TypeScriptGenerator.ScriptPath(folder, t, type))
                .Where(File.Exists)
                .ToList();

            if (existing.Count > 0 &&
                !EditorUtility.DisplayDialog("Overwrite scripts?",
                    "These scripts already exist and will be replaced:\n\n" + string.Join("\n", existing),
                    "Overwrite", "Cancel"))
            {
                return;
            }

            List<string> written = TypeScriptGenerator.Write(folder, templates, type);
            foreach (string path in written)
            {
                Debug.Log($"Created {path}");
            }

            AssetDatabase.Refresh();
            Object first = AssetDatabase.LoadAssetAtPath<Object>(written[0]);
            if (first != null)
            {
                EditorGUIUtility.PingObject(first);
            }
        }
    }
}
