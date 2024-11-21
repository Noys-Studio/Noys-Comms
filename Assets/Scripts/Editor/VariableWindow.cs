using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Noys.Comms
{
    public class VariableWindow : EditorWindow
    {
        private string _uppercase;
        private string _type;
        private string _path = "Assets/NoysComms/Scripts/Runtime/Types/";

        [MenuItem("Noys/NoysComms/Variable/Create New")]
        public static void ShowWindow()
        {
            GetWindow(typeof(VariableWindow));
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Enter a valid C# type with no spaces");
            string input = EditorGUILayout.TextField("Type", _type);
            if (input != null)
                _type = input.Trim();
            EditorGUILayout.LabelField("Enter path to Variable scripts or use default");
            string path = EditorGUILayout.TextField("Path", _path);
            if (path != null)
                _path = path.Trim();

            if (GUILayout.Button("Generate"))
            {
                _uppercase = StringFormatting.FirstLetterToUpper(_type);
                CreateVariable();
                CreateAddToVariable();
                AssetDatabase.Refresh();
            }
        }

        private void CreateVariable()
        {
            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }

            string path = $"{_path}Variable{_uppercase}.cs";
            Debug.Log($"Creating Variable: {path}");
            using (StreamWriter outfile = new StreamWriter(path))
            {
                outfile.WriteLine("using UnityEngine;");
                outfile.WriteLine("using Noys.Comms;");
                outfile.WriteLine("");
                outfile.WriteLine(
                    $"[CreateAssetMenu(menuName = \"NoysComms/Variables/{_type}\", fileName = \"V_{_type}_\")]"
                );
                outfile.WriteLine($"public class Variable{_uppercase} : Variable<{_type}> {{}}");
            }
        }

        private void CreateAddToVariable()
        {
            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }

            string path = $"{_path}AddToVariable{_uppercase}.cs";
            Debug.Log($"Creating AddToVariable: {path}");
            using (StreamWriter outfile = new StreamWriter(path))
            {
                outfile.WriteLine("using UnityEngine;");
                outfile.WriteLine("using Noys.Comms;");
                outfile.WriteLine("");
                outfile.WriteLine(
                    $"public class AddToVariable{_uppercase} : AddToVariable<{_type}> {{}}"
                );
            }
        }
    }
}