using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ECC.GPM190.Starter.Tests.Editor
{
    public class SampleSceneValidationTests
    {
        private const string SampleRoot = "Assets/Samples/GPM-190 Level Design Starter Kit/1.0.0/2D & 3D Spatial Metrics Gyms";

        [TestCase("00_MetricsGym_2D.unity", "PlayerRig_2D", "StarterController2D", "CinemachineConfiner2D")]
        [TestCase("01_MetricsGym_3D.unity", "PlayerRig_3D", "StarterCharacterController3D", "CinemachineCamera")]
        [TestCase("02_Level_Sandbox.unity", "PlayerRig_3D", "StarterCharacterController3D", "GPM190_SandboxVolumeProfile")]
        public void ImportedSampleSceneLoadsWithRequiredAssetsAndNoMissingScripts(
            string sceneFileName,
            string playerName,
            string requiredComponent,
            string additionalAsset)
        {
            var scenePath = $"{SampleRoot}/{sceneFileName}";
            Assert.IsTrue(File.Exists(scenePath), $"Sample scene not found: {scenePath}");

            var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            try
            {
                var player = FindGameObject(scene, playerName);
                Assert.IsNotNull(player, $"Player rig {playerName} was not found in {sceneFileName}.");
                Assert.IsTrue(HasComponentNamed(player, requiredComponent), $"Required component {requiredComponent} was not found.");
                Assert.IsFalse(HasMissingScript(scene), $"Missing script reference found in {sceneFileName}.");

                if (sceneFileName == "00_MetricsGym_2D.unity")
                {
                    Assert.IsTrue(HasComponentNamed(player, additionalAsset), "The 2D camera confiner component is missing.");
                    Assert.IsNotNull(FindGameObject(scene, "CameraConfinerBounds"));
                }
                else if (sceneFileName == "02_Level_Sandbox.unity")
                {
                    Assert.IsNotNull(AssetDatabase.LoadMainAssetAtPath(
                        "Packages/com.ecc.gpm190.starter/Runtime/Settings/GPM190_SandboxVolumeProfile.asset"));
                    Assert.IsNotNull(FindGameObject(scene, "Global Volume"));
                    Assert.IsNotNull(FindGameObject(scene, "GPM190_DebugManager"));
                }
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static GameObject FindGameObject(Scene scene, string targetName)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var target in root.GetComponentsInChildren<Transform>(true))
                {
                    if (target.name == targetName)
                    {
                        return target.gameObject;
                    }
                }
            }

            return null;
        }

        private static bool HasComponentNamed(GameObject target, string componentName)
        {
            foreach (var component in target.GetComponentsInChildren<Component>(true))
            {
                if (component != null && component.GetType().Name == componentName)
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasMissingScript(Scene scene)
        {
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var component in root.GetComponentsInChildren<Component>(true))
                {
                    if (component == null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }
    }
}