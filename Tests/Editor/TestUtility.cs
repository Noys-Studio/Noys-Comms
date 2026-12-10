using UnityEditor;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>Helpers shared by the tests.</summary>
    public static class TestUtility
    {
        /// <summary>Sets a private serialized field, the way the Inspector would.</summary>
        public static void SetSerializedBool(Object target, string field, bool value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(field).boolValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Sets a private serialized object reference, the way the Inspector would.</summary>
        public static void SetSerializedReference(Object target, string field, Object value)
        {
            SerializedObject serializedObject = new SerializedObject(target);
            serializedObject.FindProperty(field).objectReferenceValue = value;
            serializedObject.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
