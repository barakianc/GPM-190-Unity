using System.Linq;
using ECC.GPM190.Starter.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace ECC.GPM190.Starter.Tests.Editor
{
    public class CourseAssetContentTests
    {
        private const string SampleRoot = "Assets/Samples/GPM-190 Level Design Starter Kit/1.0.0/2D & 3D Spatial Metrics Gyms";

        [Test]
        public void HostUsesAScriptableRenderPipeline()
        {
            Assert.IsNotNull(GraphicsSettings.defaultRenderPipeline, "The grid shaders need URP to be the active pipeline.");
        }

        [Test]
        public void GridMaterialsUseCompilingShaderGraphs()
        {
            var guids = AssetDatabase.FindAssets("t:Material", new[] { "Packages/com.ecc.gpm190.starter/Runtime/Materials" });
            Assert.IsNotEmpty(guids);
            foreach (var guid in guids)
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
                StringAssert.EndsWith(".shadergraph", AssetDatabase.GetAssetPath(material.shader), material.name);
                Assert.IsFalse(ShaderUtil.ShaderHasError(material.shader), material.name);
            }
        }

        [TestCase("PlayerRig_2D")]
        [TestCase("PlayerRig_3D")]
        public void PlayerRigHasAVisibleBody(string rig)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Packages/com.ecc.gpm190.starter/Runtime/Prefabs/Player/{rig}.prefab");
            var renderers = prefab.GetComponentsInChildren<MeshRenderer>();
            Assert.IsNotEmpty(renderers);
            Assert.IsTrue(renderers.All(r => r.sharedMaterial != null));
        }

        [TestCase("00_MetricsGym_2D")]
        [TestCase("01_MetricsGym_3D")]
        [TestCase("02_Level_Sandbox")]
        public void SampleSceneHasAWiredHudWithFiveWarps(string sceneName)
        {
            WithScene(sceneName, scene =>
            {
                var hud = Find<DebugOverlayHUD>(scene);
                Assert.IsNotNull(hud, "No debug HUD in the scene.");
                var serialized = new SerializedObject(hud);
                Assert.IsNotNull(serialized.FindProperty("player").objectReferenceValue);
                var warps = serialized.FindProperty("warpPoints");
                Assert.AreEqual(5, warps.arraySize);
                for (var index = 0; index < warps.arraySize; index++)
                {
                    Assert.IsNotNull(warps.GetArrayElementAtIndex(index).objectReferenceValue);
                }
            });
        }

        [TestCase("Ramp_15deg")]
        [TestCase("Ramp_30deg")]
        [TestCase("Ramp_45deg")]
        [TestCase("Ramp_60deg")]
        public void RampSurfaceMeetsTheGround(string rampName)
        {
            WithScene("01_MetricsGym_3D", scene =>
            {
                var ramp = scene.GetRootGameObjects().Single(root => root.name == rampName).transform;
                var left = ramp.TransformPoint(new Vector3(-0.5f, 0.5f, 0f)).y;
                var right = ramp.TransformPoint(new Vector3(0.5f, 0.5f, 0f)).y;
                Assert.That(Mathf.Min(left, right), Is.EqualTo(0f).Within(0.02f));
            });
        }

        // Every object a student can walk up to needs a readable sign near it.
        [TestCase("00_MetricsGym_2D", "PlayerRig_2D,Ledge_1m,Ledge_2m,Ledge_3.5m,Bypass_4m_Gap,Bypass_6m_Gap,SightlineWall_Left,SightlineWall_Right,ColorblindAffordanceWall")]
        [TestCase("01_MetricsGym_3D", "PlayerRig_3D,Checkpoint,StepOffset_5,Ramp_15deg,Ramp_30deg,Ramp_45deg,Ramp_60deg,WaistCover,ChestCover,FullCover,DoorWidth_0.8m_Header,DoorWidth_1.0m_Header,DoorWidth_1.2m_Header,DoorWidth_1.5m_Header,PuzzleSwitch_Left,PuzzleSwitch_Right,PuzzleDoor_AND,LinkedTriggerZone,LandmarkVista")]
        [TestCase("02_Level_Sandbox", "PlayerRig_3D,SandboxGridPlatform,SandboxHazard,WarpPoint_F1,WarpPoint_F2,WarpPoint_F3,WarpPoint_F4,WarpPoint_F5")]
        public void EveryStationHasAReadableLabel(string sceneName, string stations)
        {
            WithScene(sceneName, scene =>
            {
                var roots = scene.GetRootGameObjects();
                var signs = roots.SelectMany(root => root.GetComponentsInChildren<Canvas>()).Where(c => c.renderMode == RenderMode.WorldSpace).ToArray();
                Assert.IsEmpty(roots.SelectMany(root => root.GetComponentsInChildren<TextMesh>()), "Old unbacked labels remain.");
                foreach (var station in stations.Split(','))
                {
                    var target = roots.Single(root => root.name == station).transform.position;
                    Assert.IsTrue(signs.Any(sign => Vector2.Distance(Flat(sign.transform.position, sceneName), Flat(target, sceneName)) < 3f), $"No label near {station}.");
                }
            });
        }

        [Test]
        public void PuzzleLinksAreDrawnBetweenSwitchesDoorAndResetZone()
        {
            WithScene("01_MetricsGym_3D", scene =>
            {
                var roots = scene.GetRootGameObjects();
                GameObject Named(string name) => roots.Single(root => root.name == name);
                var door = Named("PuzzleDoor_AND");
                CollectionAssert.AreEquivalent(new[] { Named("PuzzleSwitch_Left"), Named("PuzzleSwitch_Right") },
                    TriggerGizmoVisualizer.LinkedObjects(door.GetComponent<GatedDoor>()));
                CollectionAssert.Contains(TriggerGizmoVisualizer.LinkedObjects(Named("LinkedTriggerZone").GetComponent<TriggerZoneEvent>()), door);
            });
        }

        private static Vector2 Flat(Vector3 position, string sceneName)
        {
            return sceneName.StartsWith("00") ? new Vector2(position.x, position.y) : new Vector2(position.x, position.z);
        }

        private static void WithScene(string sceneName, System.Action<Scene> check)
        {
            var scene = EditorSceneManager.OpenScene($"{SampleRoot}/{sceneName}.unity", OpenSceneMode.Additive);
            try
            {
                check(scene);
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        private static T Find<T>(Scene scene) where T : Component
        {
            return scene.GetRootGameObjects().Select(root => root.GetComponentInChildren<T>(true)).FirstOrDefault(found => found != null);
        }
    }
}
