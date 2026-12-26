using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UPMInfo = UnityEditor.PackageManager.PackageInfo;

namespace ECC.GPM190.Starter.Editor
{
    public class GPM190WorkspaceSetupWindow : EditorWindow
    {
        private const string StandaloneEditorScriptPath = "Assets/GPM190Starter/Editor/GPM190WorkspaceSetupWindow.cs";
        private const string StandaloneRequirementsPath = "Assets/GPM190Starter/Editor/GPM190StandaloneDependencyRequirements.json";

        [Serializable]
        private class StandaloneDependencyMetadata
        {
            public string packageName;
            public string packageVersion;
            public DependencyRequirement[] dependencies;
        }

        [Serializable]
        private class DependencyRequirement
        {
            public string name;
            public string version;
        }

        private Vector2 scrollPosition;
        private string auditReport;

        [MenuItem("GPM-190/Project Setup & Audit")]
        public static void Open()
        {
            GetWindow<GPM190WorkspaceSetupWindow>("GPM-190 Setup");
        }

        public static void EnsureStudentFolders()
        {
            EnsureFolder("Assets/StudentWork");
            EnsureFolder("Assets/StudentWork/Art");
            EnsureFolder("Assets/StudentWork/Audio");
            EnsureFolder("Assets/StudentWork/Materials");
            EnsureFolder("Assets/StudentWork/Prefabs");
            EnsureFolder("Assets/StudentWork/Scenes");
            AssetDatabase.Refresh();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("GPM-190 Project Setup & Audit", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "This tool creates only missing StudentWork folders. It does not change render-pipeline, input, package, or project settings.",
                MessageType.Info);

            var packages = UPMInfo.GetAllRegisteredPackages() ?? Array.Empty<UPMInfo>();
            var upmInstalled = Array.Exists(packages, package => package.name == "com.ecc.gpm190.starter");
            var standaloneInstalled = HasStandaloneInstallation();
            var duplicateInstallation = upmInstalled && standaloneInstalled;

            if (GUILayout.Button("Create missing StudentWork folders"))
            {
                EnsureStudentFolders();
                auditReport = "Created missing folders. Existing project settings were not changed.";
            }

            if (GUILayout.Button("Run compatibility audit"))
            {
                auditReport = BuildAuditReport();
            }

            EditorGUILayout.HelpBox(
                BuildSampleGuidance(upmInstalled, standaloneInstalled),
                duplicateInstallation ? MessageType.Warning : MessageType.Info);

            if (string.IsNullOrEmpty(auditReport))
            {
                return;
            }

            scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
            EditorGUILayout.TextArea(auditReport, GUILayout.MinHeight(180f));
            EditorGUILayout.EndScrollView();
        }

        public static string BuildAuditReport()
        {
            var projectSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "ProjectSettings/ProjectSettings.asset");
            var projectSettings = File.Exists(projectSettingsPath) ? File.ReadAllText(projectSettingsPath) : string.Empty;
            var pipeline = GraphicsSettings.defaultRenderPipeline;
            var pipelineName = pipeline == null ? "Built-in render pipeline" : pipeline.GetType().Name;
            var packages = UPMInfo.GetAllRegisteredPackages() ?? Array.Empty<UPMInfo>();
            var starterPackage = Array.Find(packages, package => package.name == "com.ecc.gpm190.starter");
            var dependencyReport = new StringBuilder();
            var standaloneInstalled = HasStandaloneInstallation();
            var upmInstalled = starterPackage != null;
            var installationMode = DescribeInstallationMode(upmInstalled, standaloneInstalled);

            if (starterPackage != null)
            {
                dependencyReport.AppendLine("Starter direct dependencies (registered package metadata):");
                if (starterPackage.dependencies == null || starterPackage.dependencies.Length == 0)
                {
                    dependencyReport.AppendLine("No direct dependencies were reported by Unity's package registry.");
                }
                else
                {
                    foreach (var dependency in starterPackage.dependencies)
                    {
                        var resolvedPackage = Array.Find(packages, package => package.name == dependency.name);
                        dependencyReport.AppendLine(FormatDependencyAuditLine(
                            dependency.name,
                            dependency.version,
                            resolvedPackage == null ? null : resolvedPackage.version,
                            resolvedPackage == null ? null : resolvedPackage.source.ToString()));
                    }
                }
            }
            else if (standaloneInstalled)
            {
                var requirements = AssetDatabase.LoadAssetAtPath<TextAsset>(StandaloneRequirementsPath);
                dependencyReport.AppendLine(BuildStandaloneDependencyReport(
                    requirements == null ? null : requirements.text,
                    packageName =>
                    {
                        var resolvedPackage = Array.Find(packages, package => package.name == packageName);
                        return resolvedPackage == null
                            ? null
                            : new[] { resolvedPackage.version, resolvedPackage.source.ToString() };
                    }));
            }
            else
            {
                dependencyReport.AppendLine(
                    "Starter dependency requirements are unknown; neither registered UPM metadata nor standalone starter assets were found.");
            }

            return BuildAuditReport(
                projectSettings,
                Application.unityVersion,
                pipelineName,
                installationMode,
                BuildSampleGuidance(upmInstalled, standaloneInstalled),
                dependencyReport.ToString());
        }

        private static string BuildAuditReport(
            string projectSettings,
            string editorVersion,
            string pipelineName,
            string installationMode,
            string sampleGuidance,
            string dependencyReport)
        {
            var activeInputHandler = GetSetting(projectSettings, "activeInputHandler");
            return $"Editor: {editorVersion}\n" +
                   $"Target editor version: {DescribeEditorCompatibility(editorVersion)}\n" +
                   $"Installation mode: {installationMode}\n" +
                   $"Active render pipeline: {pipelineName}\n" +
                   $"Active Input Handling: {DescribeInputHandler(activeInputHandler)}\n" +
                   $"Sample guidance: {sampleGuidance}\n" +
                   dependencyReport +
                   "UPM can resolve dependencies before this editor audit runs; back up the project and inspect its manifest and lockfile before installation.\n" +
                   "Existing assets and settings were not modified. Resolve any conflicts manually after backing up the project.";
        }

        public static string DescribeInstallationMode(bool upmInstalled, bool standaloneInstalled)
        {
            if (upmInstalled && standaloneInstalled)
            {
                return "UPM package and standalone .unitypackage (duplicate installation detected; use exactly one)";
            }

            if (upmInstalled)
            {
                return "UPM package";
            }

            if (standaloneInstalled)
            {
                return "standalone .unitypackage";
            }

            return "unknown; starter installation was not detected";
        }

        public static string BuildSampleGuidance(bool upmInstalled, bool standaloneInstalled)
        {
            if (upmInstalled && standaloneInstalled)
            {
                return "Duplicate installation detected. UPM samples are imported through Package Manager; standalone samples are under Assets/GPM190Starter/Samples. Back up the project and safely migrate to one form.";
            }

            if (upmInstalled)
            {
                return "UPM samples: Package Manager > In Project > GPM-190 Level Design Starter Kit > Samples.";
            }

            if (standaloneInstalled)
            {
                return "Standalone samples are editable under Assets/GPM190Starter/Samples; no UPM package is required.";
            }

            return "Installation form could not be identified. Use exactly one distribution form and consult the setup guide for sample locations.";
        }

        public static string BuildStandaloneDependencyReport(string requirementsJson, Func<string, string[]> resolvePackage)
        {
            if (string.IsNullOrWhiteSpace(requirementsJson))
            {
                return "Standalone dependency requirements are unknown; embedded requirements metadata is missing. Manually preflight the package README and project manifest/lockfile before proceeding.\n";
            }

            StandaloneDependencyMetadata metadata;
            try
            {
                metadata = JsonUtility.FromJson<StandaloneDependencyMetadata>(requirementsJson);
            }
            catch (Exception)
            {
                metadata = null;
            }

            if (metadata == null || metadata.dependencies == null || metadata.dependencies.Length == 0)
            {
                return "Standalone dependency requirements are unknown; embedded requirements metadata is invalid or empty. Manually preflight the package README and project manifest/lockfile before proceeding.\n";
            }

            var report = new StringBuilder();
            report.AppendLine(
                $"Standalone dependency requirements for {metadata.packageName} {metadata.packageVersion} (metadata is descriptive; this export does not install or resolve packages):");
            foreach (var dependency in metadata.dependencies)
            {
                if (dependency == null || string.IsNullOrWhiteSpace(dependency.name) || string.IsNullOrWhiteSpace(dependency.version))
                {
                    report.AppendLine(
                        "A standalone dependency requirement is incomplete; remaining package requirements may be unknown.");
                    continue;
                }

                var resolved = resolvePackage == null ? null : resolvePackage(dependency.name);
                report.AppendLine(FormatDependencyAuditLine(
                    dependency.name,
                    dependency.version,
                    resolved == null || resolved.Length == 0 ? null : resolved[0],
                    resolved == null || resolved.Length < 2 ? null : resolved[1]));
            }

            return report.ToString();
        }

        public static string DescribeEditorCompatibility(string editorVersion)
        {
            return editorVersion == "6000.3.30f1" || editorVersion == "6000.7.0f1"
                ? "supported pinned editor patch"
                : "unsupported (review compatibility; tested patches are 6000.3.30f1 and 6000.7.0f1)";
        }

        public static string FormatDependencyAuditLine(
            string packageName,
            string requiredVersion,
            string resolvedVersion,
            string source)
        {
            var displayName = GetPackageDisplayName(packageName);
            var declared = string.IsNullOrEmpty(requiredVersion) ? "not declared by the starter" : requiredVersion;
            if (string.IsNullOrEmpty(resolvedVersion))
            {
                return $"{displayName}: declared {declared}; unresolved (check Package Manager diagnostics and preflight)";
            }

            var sourceDescription = string.IsNullOrEmpty(source) ? string.Empty : $" ({source})";
            var status = requiredVersion == resolvedVersion
                ? "matches the declared requirement"
                : "version differs; verify against the compatibility matrix before installing";
            return $"{displayName}: declared {declared}; resolved {resolvedVersion}{sourceDescription}; {status}";
        }

        private static bool HasStandaloneInstallation()
        {
            return File.Exists(Path.Combine(Directory.GetCurrentDirectory(), StandaloneEditorScriptPath));
        }

        private static string GetSetting(string settings, string settingName)
        {
            foreach (var line in settings.Split('\n'))
            {
                var trimmedLine = line.Trim();
                if (trimmedLine.StartsWith(settingName + ":"))
                {
                    return trimmedLine.Substring(settingName.Length + 1).Trim();
                }
            }

            return "unknown";
        }

        public static string DescribeInputHandler(string setting)
        {
            if (setting == "1")
            {
                return "Input System only";
            }

            if (setting == "2")
            {
                return "Both legacy and Input System";
            }

            if (setting == "0")
            {
                return "Legacy Input Manager only; Input System actions will not receive input";
            }

            return "Unknown; inspect Player settings before installing";
        }

        private static string GetPackageDisplayName(string packageName)
        {
            switch (packageName)
            {
                case "com.unity.render-pipelines.universal":
                    return "URP";
                case "com.unity.inputsystem":
                    return "Input System";
                case "com.unity.cinemachine":
                    return "Cinemachine";
                case "com.unity.probuilder":
                    return "ProBuilder";
                case "com.unity.ai.navigation":
                    return "AI Navigation";
                case "com.unity.ugui":
                    return "Unity UI";
                default:
                    return packageName;
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var separator = path.LastIndexOf('/');
            var parent = path.Substring(0, separator);
            var folderName = path.Substring(separator + 1);
            if (!AssetDatabase.IsValidFolder(parent))
            {
                EnsureFolder(parent);
            }

            AssetDatabase.CreateFolder(parent, folderName);
        }
    }
}