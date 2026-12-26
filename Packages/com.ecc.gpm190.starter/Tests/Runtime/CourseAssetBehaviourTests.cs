#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ECC.GPM190.Starter.Tests
{
    /// <summary>Plays the shipped prefabs and sample scenes instead of hand-built stand-ins.</summary>
    public class CourseAssetBehaviourTests : InputTestFixture
    {
        private const string PrefabRoot = "Packages/com.ecc.gpm190.starter/Runtime/Prefabs/";
        private Keyboard keyboard;
        private Mouse mouse;

        public override void Setup()
        {
            base.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();
            // Uncapped batch frame rates push each step below CharacterController.minMoveDistance.
            Time.captureDeltaTime = 1f / 60f;
        }

        public override void TearDown()
        {
            Time.captureDeltaTime = 0f;
            base.TearDown();
        }

        [UnityTearDown]
        public IEnumerator UnloadTestContent()
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.GetComponentInChildren<Camera>() != null || root.GetComponentInChildren<Collider>() != null
                    || root.GetComponentInChildren<Collider2D>() != null || root.GetComponent<DebugOverlayHUD>() != null)
                {
                    Object.Destroy(root);
                }
            }

            yield return null;
        }

        [UnityTest]
        public IEnumerator Rig3D_HoldingStrafeMovesInAStraightLine()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);
            var start = player.transform.position;

            Press(keyboard.dKey);
            yield return new WaitForSeconds(0.75f);

            var moved = player.transform.position - start;
            Assert.That(moved.x, Is.GreaterThan(2f), $"Moved {moved}");
            Assert.That(Mathf.Abs(moved.z), Is.LessThan(0.2f), $"Moved {moved}");
        }

        [UnityTest]
        public IEnumerator Rig3D_LookingRightSwingsTheCameraBehindTheNewHeading()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);

            yield return LookRight90();

            var offset = Camera.main.transform.position - player.transform.position;
            Assert.That(offset.x, Is.LessThan(-3f), $"Camera offset {offset}");
            Assert.That(Mathf.Abs(offset.z), Is.LessThan(0.5f), $"Camera offset {offset}");
        }

        [UnityTest]
        public IEnumerator Rig3D_ForwardFollowsTheLookDirection()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);
            yield return LookRight90();
            var start = player.transform.position;

            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.75f);

            var moved = player.transform.position - start;
            Assert.That(moved.x, Is.GreaterThan(2f), $"Moved {moved}");
            Assert.That(Mathf.Abs(moved.z), Is.LessThan(0.3f), $"Moved {moved}");
        }

        [UnityTest]
        public IEnumerator Rig3D_FirstPersonCameraStaysAtEyeHeightWhileMoving()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);
            Press(keyboard.vKey);
            yield return null;
            Release(keyboard.vKey);
            yield return new WaitForSeconds(2.5f);

            var start = player.transform.position;
            Press(keyboard.wKey);
            var largestGap = 0f;
            for (var elapsed = 0f; elapsed < 0.75f; elapsed += Time.deltaTime)
            {
                yield return null;
                var eye = player.transform.Find("CameraPivot").position;
                largestGap = Mathf.Max(largestGap, Vector3.Distance(Camera.main.transform.position, eye));
            }

            Assert.That(player.transform.position.z - start.z, Is.GreaterThan(2f), "The player did not move.");
            Assert.That(largestGap, Is.LessThan(0.15f));
        }

        [UnityTest]
        public IEnumerator Rig3D_CameraKeepsUpWithSteadyMouseLook()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.5f);
            var pivot = player.transform.Find("CameraPivot");
            var worstLag = 0f;
            var previousYaw = pivot.eulerAngles.y;
            for (var frame = 0; frame < 45; frame++)
            {
                Set(mouse.delta, new Vector2(30f, 0f));
                yield return null;
                // The camera moves in LateUpdate, so here it still shows the previous frame.
                worstLag = Mathf.Max(worstLag, Mathf.Abs(Mathf.DeltaAngle(Camera.main.transform.eulerAngles.y, previousYaw)));
                previousYaw = pivot.eulerAngles.y;
            }

            Assert.That(worstLag, Is.LessThan(0.5f), "Degrees the view trails the look input.");
        }

        [UnityTest]
        public IEnumerator Gym3D_WalkableRampsCanBeClimbed([Values(15, 30, 45, 60)] int angle)
        {
            yield return SceneManager.LoadSceneAsync("01_MetricsGym_3D");
            var player = GameObject.FindWithTag("Player");
            var ramp = GameObject.Find($"Ramp_{angle}deg").transform;
            var lowEnd = ramp.TransformPoint(new Vector3(0.5f, 0.5f, 0f));
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = new Vector3(lowEnd.x + 1f, 0.1f, lowEnd.z);
            player.GetComponent<CharacterController>().enabled = true;
            yield return new WaitForSeconds(0.2f);

            Press(keyboard.aKey);
            var highest = 0f;
            for (var elapsed = 0f; elapsed < 2f; elapsed += Time.deltaTime)
            {
                yield return null;
                highest = Mathf.Max(highest, player.transform.position.y);
            }

            Assert.That(highest, angle <= 45 ? Is.GreaterThan(4f * Mathf.Sin(angle * Mathf.Deg2Rad) - 0.3f) : Is.LessThan(1f));
        }

        [UnityTest]
        public IEnumerator Rig3D_CrouchIsVisibleAndLowersTheView([Values("leftCtrl", "c")] string key)
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);
            var eyes = player.transform.Find("CameraPivot");
            var standingEyes = eyes.position.y;
            var standingTop = VisibleTop(player);

            Press((UnityEngine.InputSystem.Controls.ButtonControl)keyboard[key]);
            yield return new WaitForSeconds(0.5f);

            Assert.That(VisibleTop(player), Is.LessThan(standingTop - 0.4f));
            Assert.That(eyes.position.y, Is.LessThan(standingEyes - 0.3f));
        }

        [UnityTest]
        public IEnumerator Rig3D_StaysCrouchedUnderALowCeiling()
        {
            CreateFloor();
            var ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.transform.localScale = new Vector3(4f, 0.2f, 4f);
            ceiling.transform.position = new Vector3(0f, 1.5f, 3f);
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            yield return new WaitForSeconds(0.2f);
            Press(keyboard.leftCtrlKey);
            Press(keyboard.wKey);
            yield return new WaitForSeconds(1.5f);
            Release(keyboard.wKey);
            Release(keyboard.leftCtrlKey);
            yield return new WaitForSeconds(0.3f);

            Assert.That(player.GetComponent<CharacterController>().height, Is.EqualTo(1.2f).Within(0.01f));
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = new Vector3(0f, 0.1f, -5f);
            player.GetComponent<CharacterController>().enabled = true;
            yield return new WaitForSeconds(0.3f);
            Assert.That(player.GetComponent<CharacterController>().height, Is.EqualTo(1.8f).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator Gym3D_EveryDoorwayCanBeWalkedThrough([Values(0.8f, 1f, 1.2f, 1.5f)] float width)
        {
            yield return SceneManager.LoadSceneAsync("01_MetricsGym_3D");
            var player = GameObject.FindWithTag("Player");
            var left = GameObject.Find($"DoorWidth_{width:0.0}m_Left").transform.position;
            var right = GameObject.Find($"DoorWidth_{width:0.0}m_Right").transform.position;
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = new Vector3((left.x + right.x) * 0.5f, 0.1f, -11f);
            player.GetComponent<CharacterController>().enabled = true;
            yield return new WaitForSeconds(0.2f);

            Press(keyboard.wKey);
            yield return new WaitForSeconds(1.2f);

            Assert.That(player.transform.position.z, Is.GreaterThan(-8f), $"Stopped at {player.transform.position}");
        }

        [UnityTest]
        public IEnumerator Rig2D_CannotJumpInMidAir()
        {
            var player = Spawn("Player/PlayerRig_2D.prefab", new Vector3(0f, 50f, 0f));
            yield return new WaitForSeconds(0.3f);

            Press(keyboard.spaceKey);
            yield return new WaitForSeconds(0.1f);

            Assert.That(player.GetComponent<Rigidbody2D>().linearVelocity.y, Is.LessThan(0f));
        }

        [UnityTest]
        public IEnumerator Rig2D_JumpsFromTheGround()
        {
            CreateFloor2D();
            var player = Spawn("Player/PlayerRig_2D.prefab", new Vector3(0f, 0.95f, 0f));
            yield return new WaitForSeconds(0.4f);
            var restingHeight = player.transform.position.y;

            Press(keyboard.spaceKey);
            yield return new WaitForSeconds(0.2f);

            Assert.That(player.transform.position.y, Is.GreaterThan(restingHeight + 0.5f));
        }

        [UnityTest]
        public IEnumerator Hud_WarpMovesACharacterControllerAndItStaysThere()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            var hud = CreateHud(player);
            var target = new GameObject("Warp");
            target.transform.position = new Vector3(10f, 0.1f, 10f);
            hud.SetWarpPoints(new[] { target.transform });
            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.2f);
            Release(keyboard.wKey);

            hud.WarpTo(0);
            yield return null;
            yield return null;

            var position = player.transform.position;
            Object.Destroy(target);
            Assert.That(Vector2.Distance(new Vector2(position.x, position.z), new Vector2(10f, 10f)), Is.LessThan(0.5f));
        }

        [UnityTest]
        public IEnumerator Hud_ReportsCharacterControllerVelocity()
        {
            CreateFloor();
            var player = Spawn("Player/PlayerRig_3D.prefab", Vector3.zero);
            var hud = CreateHud(player);
            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.5f);

            Assert.That(hud.CurrentVelocity.magnitude, Is.GreaterThan(3f));
        }

        [UnityTest]
        public IEnumerator PressurePlatePrefab_TurnsOnWhileSteppedOnAndOffAfterwards()
        {
            CreateFloor();
            var plate = Spawn("Mechanics/PressurePlate.prefab", Vector3.zero).GetComponent<InteractableSwitch>();
            Spawn("Player/PlayerRig_3D.prefab", new Vector3(0f, 0f, -3f));
            yield return new WaitForSeconds(0.2f);
            Assert.IsFalse(plate.IsOn);

            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.75f);
            Assert.IsTrue(plate.IsOn, "Plate did not react to the player standing on it.");

            yield return new WaitForSeconds(1f);
            Assert.IsFalse(plate.IsOn, "Plate stayed on after the player left.");
        }

        [UnityTest]
        public IEnumerator InteractSwitchPrefab_TogglesWithTheInteractKey()
        {
            CreateFloor();
            var toggle = Spawn("Mechanics/InteractSwitch.prefab", Vector3.zero).GetComponent<InteractableSwitch>();
            Spawn("Player/PlayerRig_3D.prefab", new Vector3(0f, 0f, -2f));
            yield return new WaitForSeconds(0.2f);
            Press(keyboard.wKey);
            yield return new WaitForSeconds(0.75f);

            Press(keyboard.eKey);
            yield return null;
            yield return null;

            Assert.IsTrue(toggle.IsOn);
        }

        [UnityTest]
        public IEnumerator Gym2D_CanBeCompletedFromStartToEnd()
        {
            yield return SceneManager.LoadSceneAsync("00_MetricsGym_2D");
            var player = GameObject.FindWithTag("Player");
            var body = player.GetComponent<Rigidbody2D>();
            yield return new WaitForSeconds(0.5f);

            Press(keyboard.dKey);
            var deadline = Time.time + 40f;
            while (player.transform.position.x < 33f && Time.time < deadline)
            {
                var feet = (Vector2)player.transform.position + Vector2.down * 0.85f;
                var edgeAhead = !HitsGround(feet + Vector2.right * 0.35f, Vector2.down, 0.5f);
                var blocked = Mathf.Abs(body.linearVelocity.x) < 0.5f;
                if (Mathf.Abs(body.linearVelocity.y) < 0.05f && (edgeAhead || blocked))
                {
                    Press(keyboard.spaceKey);
                    yield return new WaitForFixedUpdate();
                    yield return null;
                    Release(keyboard.spaceKey);
                }

                yield return null;
            }

            Assert.That(player.transform.position.x, Is.GreaterThanOrEqualTo(33f), $"Stuck at {player.transform.position}");
        }

        [UnityTest]
        public IEnumerator Gym2D_CameraKeepsThePlayerInViewAtTheEnd()
        {
            yield return SceneManager.LoadSceneAsync("00_MetricsGym_2D");
            var player = GameObject.FindWithTag("Player");
            player.GetComponent<Rigidbody2D>().position = new Vector2(33f, 1.5f);
            yield return new WaitForSeconds(3f);

            var view = Camera.main.WorldToViewportPoint(player.transform.position);
            Assert.That(view.x, Is.InRange(0.05f, 0.95f), $"Viewport {view}");
            Assert.That(view.y, Is.InRange(0.05f, 0.95f), $"Viewport {view}");
            Assert.That(view.z, Is.GreaterThan(0f));
        }

        [UnityTest]
        public IEnumerator SampleScene_FallingOutRespawnsThePlayer(
            [Values("00_MetricsGym_2D", "01_MetricsGym_3D", "02_Level_Sandbox")] string sceneName)
        {
            yield return SceneManager.LoadSceneAsync(sceneName);
            var player = GameObject.FindWithTag("Player");
            yield return new WaitForSeconds(0.2f);
            var controller = player.GetComponent<CharacterController>();
            if (controller != null)
            {
                controller.enabled = false;
            }

            player.transform.position = sceneName.StartsWith("00") ? new Vector3(-25f, 0f, 0f) : new Vector3(30f, 0f, 0f);
            if (controller != null)
            {
                controller.enabled = true;
            }

            yield return new WaitForSeconds(4f);

            Assert.That(player.transform.position.y, Is.GreaterThan(-1f));
        }

        private static float VisibleTop(GameObject player)
        {
            var top = float.NegativeInfinity;
            foreach (var body in player.GetComponentsInChildren<MeshRenderer>())
            {
                top = Mathf.Max(top, body.bounds.max.y);
            }

            return top;
        }

        private IEnumerator LookRight90()
        {
            Set(mouse.delta, new Vector2(900f, 0f));
            yield return null;
            Set(mouse.delta, Vector2.zero);
            yield return new WaitForSeconds(1.5f);
        }

        private static bool HitsGround(Vector2 origin, Vector2 direction, float distance)
        {
            foreach (var hit in Physics2D.RaycastAll(origin, direction, distance))
            {
                if (!hit.collider.isTrigger && !hit.collider.CompareTag("Player"))
                {
                    return true;
                }
            }

            return false;
        }

        private static GameObject Spawn(string prefab, Vector3 position)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabRoot + prefab);
            Assert.IsNotNull(asset, prefab);
            return Object.Instantiate(asset, position, Quaternion.identity);
        }

        private static DebugOverlayHUD CreateHud(GameObject player)
        {
            var hud = Spawn("QA/GPM190_DebugManager.prefab", Vector3.zero).GetComponent<DebugOverlayHUD>();
            hud.SetPlayer(player.transform);
            return hud;
        }

        private static void CreateFloor()
        {
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(60f, 1f, 60f);
        }

        private static void CreateFloor2D()
        {
            var floor = new GameObject("Floor2D").AddComponent<BoxCollider2D>();
            floor.size = new Vector2(40f, 1f);
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
        }
    }
}
#endif
