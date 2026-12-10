using System.Collections.Generic;
using UnityEditor;

namespace Noys.Comms
{
    /// <summary>
    /// Generates an event channel type for a value type, e.g. "float" → EventChannelFloat.
    /// Menu: Noys > NoysComms > EventChannel > Create New.
    /// </summary>
    public class EventChannelWindow : TypeGeneratorWindow
    {
        protected override string WhatItMakes => "EventChannel";

        [MenuItem("Noys/NoysComms/EventChannel/Create New")]
        public static void ShowWindow()
        {
            GetWindow<EventChannelWindow>("EventChannel");
        }

        protected override List<TypeScriptGenerator.ScriptTemplate> GetTemplates(
            TypeScriptGenerator.ParsedType type, out string error, out string note)
        {
            error = null;
            note = null;
            return new List<TypeScriptGenerator.ScriptTemplate>
            {
                new TypeScriptGenerator.ScriptTemplate
                {
                    ClassPrefix = "EventChannel",
                    BaseClass = "EventChannel",
                    CreateMenuFolder = "NoysComms/Event Channels",
                    AssetPrefix = "EC",
                },
            };
        }
    }
}
