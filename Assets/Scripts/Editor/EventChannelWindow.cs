using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEditor;

namespace Noys.Comms
{
    public class EventChannelWindow : EditorWindow
    {
        private string _uppercase;
        private string _type;
        private string _path = "Assets/NoysComms/Scripts/Runtime/Types/";

        [MenuItem("Noys/NoysComms/EventChannel/Create New")]
        public static void ShowWindow()
        {
            GetWindow(typeof(EventChannelWindow));
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Enter a valid C# type with no spaces");
            string input = EditorGUILayout.TextField("Type", _type);
            if (input != null)
                _type = input.Trim();
            EditorGUILayout.LabelField("Enter path to EventChannel scripts or use default");
            string path = EditorGUILayout.TextField("Path", _path);
            if (path != null)
                _path = path.Trim();

            if (GUILayout.Button("Generate Type"))
            {
                _uppercase = StringFormatting.FirstLetterToUpper(_type);
                CreateEventChannel();
                AssetDatabase.Refresh();
            }
        }

        private void CreateEventChannel()
        {
            if (!Directory.Exists(_path))
            {
                Directory.CreateDirectory(_path);
            }

            string path = $"{_path}EventChannel{_uppercase}.cs";
            Debug.Log($"Creating EventChannel: {path}");

            using (StreamWriter outfile = new StreamWriter(path))
            {
                outfile.WriteLine("using UnityEngine;");
                outfile.WriteLine("using Noys.Comms;");
                outfile.WriteLine("");
                outfile.WriteLine(
                    $"[CreateAssetMenu(menuName = \"NoysComms/Event Channels/{_type}\", fileName = \"EC_{_type}_\")]"
                );
                outfile.WriteLine(
                    $"public class EventChannel{_uppercase} : EventChannel<{_type}> {{}}"
                );
            }
        }
    }
}
