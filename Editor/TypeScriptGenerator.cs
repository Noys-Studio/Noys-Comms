using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace Noys.Comms
{
    /// <summary>
    /// Shared logic of the generator windows (EventChannel, Variable, RuntimeSet > Create New):
    /// reads the type the user typed, checks that it exists, makes a valid class name from it,
    /// checks the folder, and writes the scripts.
    /// </summary>
    public static class TypeScriptGenerator
    {
        /// <summary>A type typed by the user, checked and ready to generate scripts for.</summary>
        public class ParsedType
        {
            /// <summary>The real type.</summary>
            public Type Type;
            /// <summary>How to write it in generated code, e.g. "float", "BugSO", "UnityEngine.Vector3".</summary>
            public string CodeName;
            /// <summary>How to show it in the Create menu, e.g. "float", "Vector3", "List&lt;int&gt;".</summary>
            public string DisplayName;
            /// <summary>The part used in class names, e.g. "Float", "BugSO", "Vector3", "ListInt", "IntArray".</summary>
            public string ClassPart;
            /// <summary>The part used in default asset names, e.g. "float", "BugSO", "ListInt".</summary>
            public string AssetPart;
        }

        /// <summary>One script to generate.</summary>
        public class ScriptTemplate
        {
            /// <summary>The class name before the type part, e.g. "EventChannel".</summary>
            public string ClassPrefix;
            /// <summary>The generic base class, e.g. "EventChannel" for EventChannel&lt;T&gt;.</summary>
            public string BaseClass;
            /// <summary>The Create menu folder, e.g. "NoysComms/Event Channels". Null for no menu entry.</summary>
            public string CreateMenuFolder;
            /// <summary>The default asset name prefix, e.g. "EC". Only used with a menu entry.</summary>
            public string AssetPrefix;
        }

        private static readonly Dictionary<string, Type> Keywords = new Dictionary<string, Type>
        {
            { "bool", typeof(bool) }, { "byte", typeof(byte) }, { "sbyte", typeof(sbyte) },
            { "char", typeof(char) }, { "decimal", typeof(decimal) }, { "double", typeof(double) },
            { "float", typeof(float) }, { "int", typeof(int) }, { "uint", typeof(uint) },
            { "long", typeof(long) }, { "ulong", typeof(ulong) }, { "short", typeof(short) },
            { "ushort", typeof(ushort) }, { "string", typeof(string) }, { "object", typeof(object) },
        };

        // Every type the generated scripts could use, by full name and by short name.
        // Built once per compile (a recompile resets static fields).
        private static Dictionary<string, List<Type>> _typesByName;

        // ---- Reading the type ----

        /// <summary>
        /// Reads a type name such as "float", "BugSO", "UnityEngine.Vector3", "List&lt;int&gt;" or "int[]".
        /// Returns null and an error message if it isn't valid or doesn't exist.
        /// </summary>
        public static ParsedType Parse(string text, out string error)
        {
            error = null;
            string input = (text ?? "").Replace(" ", "");
            if (input.Length == 0)
            {
                error = "Enter a type, e.g. float, BugSO or UnityEngine.Vector3.";
                return null;
            }

            int position = 0;
            ParsedType parsed = ParseAt(input, ref position, out error);
            if (parsed != null && position != input.Length)
            {
                error = $"Unexpected '{input[position]}' in the type name.";
                return null;
            }
            return parsed;
        }

        /// <summary>Uppercases the first letter: "float" → "Float".</summary>
        public static string Capitalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        // ---- Checks for what the type is used for ----

        /// <summary>True for components and interfaces: the types GetComponent can find.</summary>
        public static bool CanBeFoundWithGetComponent(Type type)
        {
            return typeof(Component).IsAssignableFrom(type) || type.IsInterface;
        }

        // ---- The folder ----

        /// <summary>
        /// Cleans up a folder path and checks it's inside Assets. Returns it ending in "/",
        /// or null and an error message.
        /// </summary>
        public static string NormalizeFolder(string folder, out string error)
        {
            error = null;
            string path = (folder ?? "").Trim().Replace('\\', '/');
            if (!path.EndsWith("/"))
            {
                path += "/";
            }

            if (!path.StartsWith("Assets/"))
            {
                error = "The folder must be inside Assets, e.g. Assets/Scripts/Types/.";
                return null;
            }
            if (path.Contains("../") || path.Contains("//") ||
                path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
            {
                error = "The folder path isn't valid.";
                return null;
            }
            return path;
        }

        // ---- Writing ----

        /// <summary>The file path of a script, e.g. "Assets/Types/EventChannelFloat.cs".</summary>
        public static string ScriptPath(string folder, ScriptTemplate template, ParsedType type)
        {
            return $"{folder}{template.ClassPrefix}{type.ClassPart}.cs";
        }

        /// <summary>The content of a script.</summary>
        public static string ScriptContent(ScriptTemplate template, ParsedType type)
        {
            string newLine = Environment.NewLine;
            StringBuilder code = new StringBuilder();
            code.Append("using UnityEngine;").Append(newLine);
            code.Append("using Noys.Comms;").Append(newLine);
            code.Append(newLine);
            if (template.CreateMenuFolder != null)
            {
                code.Append($"[CreateAssetMenu(menuName = \"{template.CreateMenuFolder}/{type.DisplayName}\", " +
                            $"fileName = \"{template.AssetPrefix}_{type.AssetPart}_\")]").Append(newLine);
            }
            code.Append($"public class {template.ClassPrefix}{type.ClassPart} : " +
                        $"{template.BaseClass}<{type.CodeName}> {{}}").Append(newLine);
            return code.ToString();
        }

        /// <summary>Writes the scripts, creating the folder if needed. Returns the paths written.</summary>
        public static List<string> Write(string folder, IEnumerable<ScriptTemplate> templates, ParsedType type)
        {
            Directory.CreateDirectory(folder);
            List<string> written = new List<string>();
            foreach (ScriptTemplate template in templates)
            {
                string path = ScriptPath(folder, template, type);
                File.WriteAllText(path, ScriptContent(template, type));
                written.Add(path);
            }
            return written;
        }

        // ---- Reading the type: helpers ----

        private static ParsedType ParseAt(string s, ref int i, out string error)
        {
            error = null;

            // A name, possibly with namespaces: Some.Namespace.Name
            int start = i;
            while (i < s.Length && (char.IsLetterOrDigit(s[i]) || s[i] == '_' || s[i] == '.'))
            {
                i++;
            }
            string name = s.Substring(start, i - start);
            if (name.Length == 0 || !IsValidDottedName(name))
            {
                error = $"'{s}' isn't a valid C# type name.";
                return null;
            }

            // Generic arguments: Name<A, B>
            List<ParsedType> arguments = new List<ParsedType>();
            if (i < s.Length && s[i] == '<')
            {
                i++;
                while (true)
                {
                    ParsedType argument = ParseAt(s, ref i, out error);
                    if (argument == null) return null;
                    arguments.Add(argument);

                    if (i < s.Length && s[i] == ',') { i++; continue; }
                    if (i < s.Length && s[i] == '>') { i++; break; }
                    error = "A '<' is missing its '>'.";
                    return null;
                }
            }

            ParsedType result = Resolve(name, arguments, out error);
            if (result == null) return null;

            // Arrays: Name[]
            while (i + 1 < s.Length && s[i] == '[' && s[i + 1] == ']')
            {
                i += 2;
                result = new ParsedType
                {
                    Type = result.Type.MakeArrayType(),
                    CodeName = result.CodeName + "[]",
                    DisplayName = result.DisplayName + "[]",
                    ClassPart = result.ClassPart + "Array",
                    AssetPart = result.ClassPart + "Array",
                };
            }

            return result;
        }

        private static ParsedType Resolve(string name, List<ParsedType> arguments, out string error)
        {
            error = null;

            if (arguments.Count == 0 && Keywords.TryGetValue(name, out Type keywordType))
            {
                return new ParsedType
                {
                    Type = keywordType,
                    CodeName = name,
                    DisplayName = name,
                    ClassPart = Capitalize(name),
                    AssetPart = name,
                };
            }

            string lookupName = arguments.Count > 0 ? $"{name}`{arguments.Count}" : name;
            List<Type> matches = FindTypes(lookupName);
            if (matches.Count == 0)
            {
                error = arguments.Count > 0
                    ? $"No generic type '{name}' with {arguments.Count} type argument(s) was found."
                    : $"No type named '{name}' was found. Check the spelling, or add its namespace " +
                      "(e.g. UnityEngine.Vector3).";
                return null;
            }
            if (matches.Count > 1)
            {
                // A short name like "Vector3" exists in several places (UnityEngine and System.Numerics).
                // Prefer the project's own types, then Unity's.
                matches = PreferredMatches(matches);
            }
            if (matches.Count > 1)
            {
                error = $"More than one type is named '{name}'. Write it with its namespace: " +
                        string.Join(", ", matches.Select(t => CodeNameOf(t)).Take(5)) + ".";
                return null;
            }

            Type type = matches[0];
            string shortName = StripArity(type.Name);

            if (arguments.Count == 0)
            {
                return new ParsedType
                {
                    Type = type,
                    CodeName = CodeNameOf(type),
                    DisplayName = shortName,
                    ClassPart = Capitalize(shortName),
                    AssetPart = shortName,
                };
            }

            Type constructed;
            try
            {
                constructed = type.MakeGenericType(arguments.Select(a => a.Type).ToArray());
            }
            catch (ArgumentException)
            {
                error = $"These type arguments can't be used with {shortName}.";
                return null;
            }

            string classPart = Capitalize(shortName) + string.Concat(arguments.Select(a => a.ClassPart));
            return new ParsedType
            {
                Type = constructed,
                CodeName = $"{CodeNameOf(type)}<{string.Join(", ", arguments.Select(a => a.CodeName))}>",
                DisplayName = $"{shortName}<{string.Join(", ", arguments.Select(a => a.DisplayName))}>",
                ClassPart = classPart,
                AssetPart = classPart,
            };
        }

        private static List<Type> FindTypes(string name)
        {
            if (_typesByName == null)
            {
                BuildTypeTable();
            }
            return _typesByName.TryGetValue(name, out List<Type> types) ? types : new List<Type>();
        }

        private static List<Type> PreferredMatches(List<Type> matches)
        {
            List<Type> projectTypes = matches
                .Where(t => t.Assembly.GetName().Name.StartsWith("Assembly-CSharp")).ToList();
            if (projectTypes.Count > 0) return projectTypes;

            List<Type> unityTypes = matches
                .Where(t => t.Namespace != null && t.Namespace.StartsWith("UnityEngine")).ToList();
            if (unityTypes.Count > 0) return unityTypes;

            return matches;
        }

        private static void BuildTypeTable()
        {
            _typesByName = new Dictionary<string, List<Type>>();
            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                // The generated scripts are runtime code, so they can't use editor-only types.
                string assemblyName = assembly.GetName().Name;
                if (assemblyName.StartsWith("UnityEditor") || assemblyName.EndsWith("Editor") ||
                    assemblyName.Contains("-Editor") || assemblyName.Contains(".Editor"))
                {
                    continue;
                }

                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException e)
                {
                    types = e.Types.Where(t => t != null).ToArray();
                }

                foreach (Type type in types)
                {
                    // Skip compiler-generated types and nested types that other code can't see.
                    if (type.Name.Contains("<") || (type.IsNested && !type.IsNestedPublic))
                    {
                        continue;
                    }

                    Add(type.FullName.Replace('+', '.'), type);
                    Add(type.Name, type);
                }
            }
        }

        private static void Add(string key, Type type)
        {
            if (!_typesByName.TryGetValue(key, out List<Type> list))
            {
                list = new List<Type>();
                _typesByName[key] = list;
            }
            if (!list.Contains(type))
            {
                list.Add(type);
            }
        }

        // How to write a type in generated code: with its namespace, so no extra using is needed.
        private static string CodeNameOf(Type type)
        {
            string name = StripArity(type.FullName ?? type.Name).Replace('+', '.');
            return name;
        }

        private static string StripArity(string name)
        {
            int tick = name.IndexOf('`');
            return tick < 0 ? name : name.Substring(0, tick);
        }

        private static bool IsValidDottedName(string name)
        {
            foreach (string part in name.Split('.'))
            {
                if (part.Length == 0 || !(char.IsLetter(part[0]) || part[0] == '_'))
                {
                    return false;
                }
            }
            return true;
        }
    }
}
