using System;
using NUnit.Framework;
using UnityEngine;

namespace Noys.Comms.Tests
{
    /// <summary>
    /// The logic behind the Create New windows: reading the typed type, naming the classes,
    /// checking the folder and writing the script text. Nothing is written to disk.
    /// </summary>
    public class TypeScriptGeneratorTests
    {
        [Test]
        public void Parse_Keyword()
        {
            TypeScriptGenerator.ParsedType type = Parse("float");

            Assert.AreEqual(typeof(float), type.Type);
            Assert.AreEqual("float", type.CodeName);
            Assert.AreEqual("Float", type.ClassPart);
            Assert.AreEqual("float", type.AssetPart);
        }

        [Test]
        public void Parse_TypeWithNamespace_WritesFullNameInCode()
        {
            TypeScriptGenerator.ParsedType type = Parse("UnityEngine.Vector3");

            Assert.AreEqual(typeof(Vector3), type.Type);
            Assert.AreEqual("UnityEngine.Vector3", type.CodeName);
            Assert.AreEqual("Vector3", type.DisplayName);
            Assert.AreEqual("Vector3", type.ClassPart);
        }

        [Test]
        public void Parse_ShortNameInSeveralNamespaces_PrefersUnity()
        {
            // Vector3 also exists in System.Numerics.
            Assert.AreEqual(typeof(Vector3), Parse("Vector3").Type);
        }

        [Test]
        public void Parse_GenericType()
        {
            TypeScriptGenerator.ParsedType type = Parse("List<int>");

            Assert.AreEqual(typeof(System.Collections.Generic.List<int>), type.Type);
            Assert.AreEqual("System.Collections.Generic.List<int>", type.CodeName);
            Assert.AreEqual("List<int>", type.DisplayName);
            Assert.AreEqual("ListInt", type.ClassPart);
        }

        [Test]
        public void Parse_Array()
        {
            TypeScriptGenerator.ParsedType type = Parse("int[]");

            Assert.AreEqual(typeof(int[]), type.Type);
            Assert.AreEqual("int[]", type.CodeName);
            Assert.AreEqual("IntArray", type.ClassPart);
        }

        [Test]
        public void Parse_IgnoresSpaces()
        {
            Assert.AreEqual(typeof(System.Collections.Generic.Dictionary<string, int>),
                Parse(" Dictionary < string , int > ").Type);
        }

        [TestCase("")]
        [TestCase("NoTypeHasThisName")]
        [TestCase("List<int")]
        [TestCase("int>")]
        [TestCase("1Number")]
        [TestCase("float.")]
        public void Parse_InvalidInput_ReturnsError(string text)
        {
            TypeScriptGenerator.ParsedType type = TypeScriptGenerator.Parse(text, out string error);

            Assert.IsNull(type);
            Assert.IsNotEmpty(error);
        }

        [Test]
        public void CanBeFoundWithGetComponent_OnlyComponentsAndInterfaces()
        {
            Assert.IsTrue(TypeScriptGenerator.CanBeFoundWithGetComponent(typeof(Transform)));
            Assert.IsTrue(TypeScriptGenerator.CanBeFoundWithGetComponent(typeof(IDisposable)));
            Assert.IsFalse(TypeScriptGenerator.CanBeFoundWithGetComponent(typeof(int)));
            Assert.IsFalse(TypeScriptGenerator.CanBeFoundWithGetComponent(typeof(ScriptableObject)));
        }

        [TestCase("Assets/Types", "Assets/Types/")]
        [TestCase("Assets\\Types\\", "Assets/Types/")]
        [TestCase("  Assets/Types/  ", "Assets/Types/")]
        public void NormalizeFolder_CleansPath(string folder, string expected)
        {
            Assert.AreEqual(expected, TypeScriptGenerator.NormalizeFolder(folder, out string error));
            Assert.IsNull(error);
        }

        [TestCase("Packages/Types")]
        [TestCase("Assets/../Types")]
        [TestCase("Assets//Types")]
        [TestCase("")]
        public void NormalizeFolder_RejectsPathsOutsideAssets(string folder)
        {
            Assert.IsNull(TypeScriptGenerator.NormalizeFolder(folder, out string error));
            Assert.IsNotEmpty(error);
        }

        [Test]
        public void ScriptPathAndContent_ForAMenuType()
        {
            TypeScriptGenerator.ScriptTemplate template = new TypeScriptGenerator.ScriptTemplate
            {
                ClassPrefix = "EventChannel",
                BaseClass = "EventChannel",
                CreateMenuFolder = "NoysComms/Event Channels",
                AssetPrefix = "EC",
            };
            TypeScriptGenerator.ParsedType type = Parse("float");

            string path = TypeScriptGenerator.ScriptPath("Assets/Types/", template, type);
            string content = TypeScriptGenerator.ScriptContent(template, type);

            Assert.AreEqual("Assets/Types/EventChannelFloat.cs", path);
            StringAssert.Contains(
                "[CreateAssetMenu(menuName = \"NoysComms/Event Channels/float\", fileName = \"EC_float_\")]", content);
            StringAssert.Contains("public class EventChannelFloat : EventChannel<float> {}", content);
        }

        [Test]
        public void ScriptContent_WithoutMenu_HasNoCreateAssetMenu()
        {
            TypeScriptGenerator.ScriptTemplate template = new TypeScriptGenerator.ScriptTemplate
            {
                ClassPrefix = "AddToRuntimeSet",
                BaseClass = "AddToRuntimeSet",
            };

            string content = TypeScriptGenerator.ScriptContent(template, Parse("UnityEngine.Transform"));

            StringAssert.DoesNotContain("CreateAssetMenu", content);
            StringAssert.Contains(
                "public class AddToRuntimeSetTransform : AddToRuntimeSet<UnityEngine.Transform> {}", content);
        }

        private static TypeScriptGenerator.ParsedType Parse(string text)
        {
            TypeScriptGenerator.ParsedType type = TypeScriptGenerator.Parse(text, out string error);
            Assert.IsNotNull(type, error);
            return type;
        }
    }
}
