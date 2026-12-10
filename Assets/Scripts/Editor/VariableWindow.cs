using System.Collections.Generic;
using UnityEditor;

namespace Noys.Comms
{
    /// <summary>
    /// Generates a Variable type for a value type, e.g. "int" → VariableInt.
    /// For components and interfaces it also generates AddToVariable, which puts a component
    /// of the GameObject into the Variable.
    /// Menu: Noys > NoysComms > Variable > Create New.
    /// </summary>
    public class VariableWindow : TypeGeneratorWindow
    {
        protected override string WhatItMakes => "Variable";

        [MenuItem("Noys/NoysComms/Variable/Create New")]
        public static void ShowWindow()
        {
            GetWindow<VariableWindow>("Variable");
        }

        protected override List<TypeScriptGenerator.ScriptTemplate> GetTemplates(
            TypeScriptGenerator.ParsedType type, out string error, out string note)
        {
            error = null;
            note = null;

            List<TypeScriptGenerator.ScriptTemplate> templates = new List<TypeScriptGenerator.ScriptTemplate>
            {
                new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "Variable",
                    BaseClass = "Variable",
                    CreateMenuFolder = "NoysComms/Variables",
                    AssetPrefix = "V",
                },
            };

            // AddToVariable fills the Variable with GetComponent<T>(), which only works for components and interfaces.
            if (TypeScriptGenerator.CanBeFoundWithGetComponent(type.Type))
            {
                templates.Add(new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "AddToVariable",
                    BaseClass = "AddToVariable",
                });
            }
            else
            {
                note = $"{type.DisplayName} isn't a component, so AddToVariable isn't generated " +
                       "(it can only put components into a Variable).";
            }

            return templates;
        }
    }
}
