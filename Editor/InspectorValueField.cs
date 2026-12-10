using System;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Noys.Comms
{
    /// <summary>
    /// Draws an editable Inspector field for a value whose type is only known at runtime.
    /// Used by the Variable and event channel Inspectors.
    /// </summary>
    public static class InspectorValueField
    {
        /// <summary>
        /// True if Draw can show an editable field for this type.
        /// </summary>
        public static bool IsSupported(Type type)
        {
            return type == typeof(int) || type == typeof(long) || type == typeof(float) ||
                   type == typeof(double) || type == typeof(bool) || type == typeof(string) ||
                   type == typeof(Vector2) || type == typeof(Vector3) || type == typeof(Color) ||
                   type.IsEnum || typeof(Object).IsAssignableFrom(type);
        }

        /// <summary>
        /// Returns a starting value for a field of this type: 0, false, "", the first enum value, or null.
        /// </summary>
        public static object DefaultValue(Type type)
        {
            if (type == typeof(string)) return "";
            if (type.IsValueType) return Activator.CreateInstance(type);
            return null;
        }

        /// <summary>
        /// Draws the field and returns the (possibly edited) value. For types it can't edit,
        /// shows the value as text and returns it unchanged.
        /// </summary>
        public static object Draw(string label, Type type, object value)
        {
            if (type == typeof(int)) return EditorGUILayout.IntField(label, (int)value);
            if (type == typeof(long)) return EditorGUILayout.LongField(label, (long)value);
            if (type == typeof(float)) return EditorGUILayout.FloatField(label, (float)value);
            if (type == typeof(double)) return EditorGUILayout.DoubleField(label, (double)value);
            if (type == typeof(bool)) return EditorGUILayout.Toggle(label, (bool)value);
            if (type == typeof(string)) return EditorGUILayout.TextField(label, (string)value ?? "");
            if (type == typeof(Vector2)) return EditorGUILayout.Vector2Field(label, (Vector2)value);
            if (type == typeof(Vector3)) return EditorGUILayout.Vector3Field(label, (Vector3)value);
            if (type == typeof(Color)) return EditorGUILayout.ColorField(label, (Color)value);
            if (type.IsEnum) return EditorGUILayout.EnumPopup(label, (Enum)value);
            if (typeof(Object).IsAssignableFrom(type))
                return EditorGUILayout.ObjectField(label, value as Object, type, true);

            EditorGUILayout.LabelField(label, value != null ? value.ToString() : "null");
            return value;
        }
    }
}
