using System.IO;
using ECC.GPM190.Starter.Editor;
using NUnit.Framework;
using UnityEditor;

namespace ECC.GPM190.Starter.Tests.Editor
{
    public class WorkspaceSetupTests
    {
        private const string MarkerPath = "Assets/StudentWork/Materials/GPM190AuditMarker.txt";

        [SetUp]
        public void SetUp()
        {
            GPM190WorkspaceSetupWindow.EnsureStudentFolders();
            File.WriteAllText(MarkerPath, "preserve-existing-content");
            AssetDatabase.Refresh();
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(MarkerPath))
            {
                File.Delete(MarkerPath);
            }

            if (File.Exists(MarkerPath + ".meta"))
            {
                File.Delete(MarkerPath + ".meta");
            }

            AssetDatabase.Refresh();
        }

        [Test]
        public void EnsureStudentFolders_IsIdempotentAndPreservesExistingFiles()
        {
            var manifestBefore = File.ReadAllText("Packages/manifest.json");
            var projectSettingsBefore = File.ReadAllText("ProjectSettings/ProjectSettings.asset");
            GPM190WorkspaceSetupWindow.EnsureStudentFolders();
            GPM190WorkspaceSetupWindow.EnsureStudentFolders();

            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/StudentWork/Art"));
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/StudentWork/Audio"));
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/StudentWork/Materials"));
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/StudentWork/Prefabs"));
            Assert.IsTrue(AssetDatabase.IsValidFolder("Assets/StudentWork/Scenes"));
            Assert.AreEqual("preserve-existing-content", File.ReadAllText(MarkerPath));
            Assert.AreEqual(manifestBefore, File.ReadAllText("Packages/manifest.json"));
            Assert.AreEqual(projectSettingsBefore, File.ReadAllText("ProjectSettings/ProjectSettings.asset"));
        }

        [Test]
        public void BuildAuditReport_IdentifiesMissingPipelineAndLegacyOnlyInput()
        {
            var report = GPM190WorkspaceSetupWindow.BuildAuditReport();
            var packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
            var starterPackage = System.Array.Find(packages, package => package.name == "com.ecc.gpm190.starter");

            StringAssert.Contains("Active render pipeline:", report);
            StringAssert.Contains("Legacy Input Manager only", GPM190WorkspaceSetupWindow.DescribeInputHandler("0"));
            StringAssert.Contains("Input System actions will not receive input", GPM190WorkspaceSetupWindow.DescribeInputHandler("0"));
            StringAssert.Contains("Installation mode: UPM package", report);
            StringAssert.Contains("Package Manager > In Project > GPM-190 Level Design Starter Kit > Samples", report);
            StringAssert.Contains("registered package metadata", report);
            Assert.IsNotNull(starterPackage);

            foreach (var dependency in starterPackage.dependencies)
            {
                var resolvedPackage = System.Array.Find(packages, package => package.name == dependency.name);
                var expectedLine = GPM190WorkspaceSetupWindow.FormatDependencyAuditLine(
                    dependency.name,
                    dependency.version,
                    resolvedPackage == null ? null : resolvedPackage.version,
                    resolvedPackage == null ? null : resolvedPackage.source.ToString());

                StringAssert.Contains(expectedLine, report);
            }
        }

        [Test]
        public void BuildAuditReport_ReportsDeclaredAndResolvedPackageVersions()
        {
            var report = GPM190WorkspaceSetupWindow.FormatDependencyAuditLine(
                "com.unity.inputsystem", "1.11.2", "6.7.0", "BuiltIn");

            StringAssert.Contains("Input System: declared 1.11.2; resolved 6.7.0 (BuiltIn)", report);
            StringAssert.Contains("version differs; verify against the compatibility matrix", report);
        }

        [Test]
        public void BuildAuditReport_FlagsDeclaredButUnresolvedPackages()
        {
            var report = GPM190WorkspaceSetupWindow.FormatDependencyAuditLine(
                "com.unity.cinemachine", "3.1.3", null, null);

            StringAssert.Contains("Cinemachine: declared 3.1.3; unresolved", report);
        }

        [Test]
        public void BuildAuditReport_FlagsUnsupportedEditorVersions()
        {
            var report = GPM190WorkspaceSetupWindow.DescribeEditorCompatibility("2022.3.62f1");

            StringAssert.Contains("unsupported (review compatibility", report);
            Assert.AreEqual("supported pinned editor patch",
                GPM190WorkspaceSetupWindow.DescribeEditorCompatibility("6000.7.0f1"));
        }

        [Test]
        public void DescribeInstallationMode_IdentifiesStandaloneAndDuplicateForms()
        {
            Assert.AreEqual("standalone .unitypackage",
                GPM190WorkspaceSetupWindow.DescribeInstallationMode(false, true));
            StringAssert.Contains("duplicate installation detected",
                GPM190WorkspaceSetupWindow.DescribeInstallationMode(true, true));
            StringAssert.Contains("Assets/GPM190Starter/Samples",
                GPM190WorkspaceSetupWindow.BuildSampleGuidance(false, true));
        }

        [Test]
        public void BuildStandaloneDependencyReport_ReportsEmbeddedRequirementsAndResolvedVersions()
        {
            const string requirements = "{\"packageName\":\"com.ecc.gpm190.starter\",\"packageVersion\":\"1.0.0\",\"dependencies\":[{\"name\":\"com.unity.inputsystem\",\"version\":\"1.11.2\"}]}";
            var report = GPM190WorkspaceSetupWindow.BuildStandaloneDependencyReport(
                requirements,
                packageName => new[] { "6.7.0", "BuiltIn" });

            StringAssert.Contains("Standalone dependency requirements for com.ecc.gpm190.starter 1.0.0", report);
            StringAssert.Contains("Input System: declared 1.11.2; resolved 6.7.0 (BuiltIn)", report);
            StringAssert.Contains("version differs; verify against the compatibility matrix", report);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("not-json")]
        public void BuildStandaloneDependencyReport_ReportsUnknownRequirementsWhenMetadataIsMissingOrInvalid(string metadata)
        {
            var report = GPM190WorkspaceSetupWindow.BuildStandaloneDependencyReport(metadata, null);

            StringAssert.Contains("Standalone dependency requirements are unknown", report);
            StringAssert.Contains("Manually preflight", report);
        }

        [Test]
        public void BuildAuditReport_DoesNotModifyProjectConfiguration()
        {
            var manifestBefore = File.ReadAllText("Packages/manifest.json");
            var lockBefore = File.ReadAllText("Packages/packages-lock.json");
            var projectSettingsBefore = File.ReadAllText("ProjectSettings/ProjectSettings.asset");

            GPM190WorkspaceSetupWindow.BuildAuditReport();

            Assert.AreEqual(manifestBefore, File.ReadAllText("Packages/manifest.json"));
            Assert.AreEqual(lockBefore, File.ReadAllText("Packages/packages-lock.json"));
            Assert.AreEqual(projectSettingsBefore, File.ReadAllText("ProjectSettings/ProjectSettings.asset"));
        }
    }
}