using System.Collections.Generic;
using UnityEditor;

namespace Noys.Comms
{
    /// <summary>
    /// Generates a RuntimeSet type for a class, e.g. "BugSO" → RuntimeSetBugSO.
    /// For components and interfaces it also generates AddToRuntimeSet and RemoveFromRuntimeSet,
    /// which add and remove a component of the GameObject.
    /// Menu: Noys > NoysComms > RuntimeSet > Create New.
    /// </summary>
    public class RuntimeSetWindow : TypeGeneratorWindow
    {
        protected override string WhatItMakes => "RuntimeSet";

        [MenuItem("Noys/NoysComms/RuntimeSet/Create New")]
        public static void ShowWindow()
        {
            GetWindow<RuntimeSetWindow>("RuntimeSet");
        }

        protected override List<TypeScriptGenerator.ScriptTemplate> GetTemplates(
            TypeScriptGenerator.ParsedType type, out string error, out string note)
        {
            error = null;
            note = null;

            // RuntimeSet<T> requires T to be a class.
            if (type.Type.IsValueType)
            {
                error = $"{type.DisplayName} is a value type (a number, bool or struct). " +
                        "RuntimeSets can only hold classes, e.g. a component or a ScriptableObject.";
                return null;
            }

            List<TypeScriptGenerator.ScriptTemplate> templates = new List<TypeScriptGenerator.ScriptTemplate>
            {
                new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "RuntimeSet",
                    BaseClass = "RuntimeSet",
                    CreateMenuFolder = "NoysComms/RuntimeSets",
                    AssetPrefix = "RS",
                },
            };

            // AddToRuntimeSet / RemoveFromRuntimeSet use GetComponent<T>(), which only works for components and interfaces.
            if (TypeScriptGenerator.CanBeFoundWithGetComponent(type.Type))
            {
                templates.Add(new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "AddToRuntimeSet",
                    BaseClass = "AddToRuntimeSet",
                });
                templates.Add(new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "RemoveFromRuntimeSet",
                    BaseClass = "RemoveFromRuntimeSet",
                });
            }
            else
            {
                note = $"{type.DisplayName} isn't a component, so AddToRuntimeSet and RemoveFromRuntimeSet " +
                       "aren't generated (they can only add components). Fill the set in the editor or from code.";
            }

            return templates;
        }
    }
}
