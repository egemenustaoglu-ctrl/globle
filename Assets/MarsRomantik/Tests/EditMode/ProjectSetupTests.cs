using System;
using System.IO;
using System.Linq;
using MarsRomantik.Core;
using NUnit.Framework;
using UnityEditor.Compilation;
using UnityEngine;

namespace MarsRomantik.Tests.EditMode
{
    /// <summary>M0-0 proje kurulumu testleri.</summary>
    public class ProjectSetupTests
    {
        [Serializable]
        private class AsmdefData
        {
            public string name;
            public string[] references;
            public bool noEngineReferences;
        }

        [Test]
        public void TestRunner_RunsEditModeTests()
        {
            Assert.Pass("EditMode test assembly'si derlendi ve koştu.");
        }

        [Test]
        public void CoreAssembly_HasExpectedName()
        {
            Assert.AreEqual(CoreAssembly.Name, typeof(CoreAssembly).Assembly.GetName().Name);
        }

        [Test]
        public void CoreAsmdef_DisablesEngineReferences_AndHasNoReferences()
        {
            var path = CompilationPipeline.GetAssemblyDefinitionFilePathFromAssemblyName(CoreAssembly.Name);
            Assert.IsNotNull(path, "MarsRomantik.Core.asmdef bulunamadı.");

            var data = JsonUtility.FromJson<AsmdefData>(File.ReadAllText(path));

            Assert.AreEqual(CoreAssembly.Name, data.name);
            Assert.IsTrue(data.noEngineReferences, "Core asmdef'inde noEngineReferences açık olmalı.");
            Assert.That(data.references ?? Array.Empty<string>(), Is.Empty,
                "Core başka hiçbir assembly'ye referans vermemeli.");
        }

        [Test]
        public void CoreCompilation_HasNoUnityReferences()
        {
            // Player derlemesine bakılır: editör derlemesi her assembly'ye platform
            // uzantı DLL'lerini (UnityEditor.iOS.Extensions... gibi) kendiliğinden ekler.
            var core = CompilationPipeline.GetAssemblies(AssembliesType.PlayerWithoutTestAssemblies)
                .SingleOrDefault(a => a.name == CoreAssembly.Name);
            Assert.IsNotNull(core, "Derleme hattında MarsRomantik.Core yok.");

            Assert.That(core.assemblyReferences.Select(a => a.name), Is.Empty,
                "Core başka bir asmdef'e referans vermemeli.");

            var unityDlls = core.compiledAssemblyReferences
                .Select(Path.GetFileName)
                .Where(f => f.StartsWith("UnityEngine", StringComparison.Ordinal)
                         || f.StartsWith("UnityEditor", StringComparison.Ordinal))
                .ToArray();

            Assert.IsEmpty(unityDlls,
                "Core Unity DLL'lerine referans vermemeli: " + string.Join(", ", unityDlls));
        }
    }
}
