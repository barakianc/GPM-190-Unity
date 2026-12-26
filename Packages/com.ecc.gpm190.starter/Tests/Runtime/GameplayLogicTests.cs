using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace ECC.GPM190.Starter.Tests
{
    public class GameplayLogicTests
    {
        private readonly List<GameObject> createdObjects = new List<GameObject>();

        [TearDown]
        public void TearDown()
        {
            foreach (var createdObject in createdObjects)
            {
                if (createdObject != null)
                {
                    Object.DestroyImmediate(createdObject);
                }
            }

            createdObjects.Clear();
            CheckpointVolume.ClearActiveCheckpoint();
        }

        [Test]
        public void JumpTimingWindow_RequiresBothCoyoteAndBufferWindows()
        {
            Assert.IsTrue(JumpTimingWindow.IsAvailable(1f, 0.9f, 0.95f, 0.12f, 0.1f));
            Assert.IsFalse(JumpTimingWindow.IsAvailable(1.03f, 0.9f, 0.95f, 0.12f, 0.1f));
            Assert.IsFalse(JumpTimingWindow.IsAvailable(1f, 0.9f, 0.89f, 0.12f, 0.1f));
        }

        [Test]
        public void GatedDoor_AndRequiresAllValidSwitches()
        {
            var first = CreateSwitch("First");
            var second = CreateSwitch("Second");
            var door = CreateObject("Door").AddComponent<GatedDoor>();
            door.SetSwitches(new[] { first, second });
            door.SetLogic(GatedDoor.GateLogic.And);

            first.SetState(true);
            Assert.IsFalse(door.EvaluateOpenState());

            second.SetState(true);
            Assert.IsTrue(door.EvaluateOpenState());
        }

        [Test]
        public void GatedDoor_OrIgnoresMissingSwitchReferencesAndOpensForAnyActiveSwitch()
        {
            var puzzleSwitch = CreateSwitch("Active");
            var door = CreateObject("Door").AddComponent<GatedDoor>();
            door.SetSwitches(new InteractableSwitch[] { null, puzzleSwitch });
            door.SetLogic(GatedDoor.GateLogic.Or);
            puzzleSwitch.SetState(true);

            Assert.IsTrue(door.EvaluateOpenState());

            puzzleSwitch.SetState(false);
            Assert.IsFalse(door.EvaluateOpenState());
        }

        [Test]
        public void GatedDoor_StateChangesWhenSubscribedSwitchChanges()
        {
            var puzzleSwitch = CreateSwitch("Switch");
            var door = CreateObject("Door").AddComponent<GatedDoor>();
            door.SetSwitches(new[] { puzzleSwitch });
            door.SetLogic(GatedDoor.GateLogic.Or);

            puzzleSwitch.SetState(true);

            Assert.IsTrue(door.IsOpen);
        }

        [Test]
        public void InteractableSwitch_RejectsInteractionWhenKeyIsRequired()
        {
            var puzzleSwitch = CreateSwitch("Locked");
            puzzleSwitch.SetKeyRequired(true);
            puzzleSwitch.SetKeyAvailable(false);
            puzzleSwitch.Interact();

            Assert.IsFalse(puzzleSwitch.IsOn);
        }

        [Test]
        public void TriggerZoneEvent_RejectsMissingColliderWithoutThrowing()
        {
            var triggerObject = CreateObject("Trigger");
            var trigger = triggerObject.AddComponent<TriggerZoneEvent>();

            Assert.IsFalse(trigger.Accepts((Collider)null));
        }

        [Test]
        public void TriggerZoneEvent_OneShotInvokesOnlyForAcceptedPlayer()
        {
            var triggerObject = CreateObject("Trigger");
            var trigger = triggerObject.AddComponent<TriggerZoneEvent>();
            trigger.OneShot = true;
            var calls = 0;
            trigger.OnEnter.AddListener(() => calls++);
            var other = CreateObject("Player");
            other.tag = "Player";
            var collider = other.AddComponent<BoxCollider>();

            trigger.SendMessage("OnTriggerEnter", collider);
            trigger.SendMessage("OnTriggerEnter", collider);

            Assert.AreEqual(1, calls);
        }

        [Test]
        public void PuzzleResetController_RestoresRegisteredSwitches()
        {
            var puzzleSwitch = CreateSwitch("Switch");
            puzzleSwitch.SetState(true);
            var resetController = CreateObject("Reset").AddComponent<PuzzleResetController>();
            resetController.Register(puzzleSwitch);

            resetController.ResetPuzzle();

            Assert.IsFalse(puzzleSwitch.IsOn);
        }

        [Test]
        public void KillPlaneRespawn_ReturnsFalseWithoutCheckpointOrFallback()
        {
            var respawner = CreateObject("Respawner").AddComponent<KillPlaneRespawn>();
            var player = CreateObject("Player").transform;

            Assert.IsFalse(respawner.TryRespawn(player));
        }

        [Test]
        public void KillPlaneRespawn_UsesActiveCheckpointAndResetsVelocity()
        {
            var checkpointObject = CreateObject("Checkpoint");
            checkpointObject.transform.position = new Vector3(8f, 3f, -2f);
            var checkpoint = checkpointObject.AddComponent<CheckpointVolume>();
            checkpoint.Activate();

            var playerObject = CreateObject("Player");
            var body = playerObject.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.linearVelocity = Vector3.one;
            var respawner = CreateObject("Respawner").AddComponent<KillPlaneRespawn>();

            Assert.IsTrue(respawner.TryRespawn(playerObject.transform));
            Assert.AreEqual(checkpointObject.transform.position, playerObject.transform.position);
            Assert.AreEqual(Vector3.zero, body.linearVelocity);
        }

        [Test]
        public void DebugOverlayHUD_WarpsPlayerToConfiguredPoint()
        {
            var player = CreateObject("Player");
            var warpPoint = CreateObject("WarpPoint");
            warpPoint.transform.position = new Vector3(2f, 4f, 6f);
            var hud = CreateObject("HUD").AddComponent<DebugOverlayHUD>();
            hud.SetPlayer(player.transform);
            hud.SetWarpPoints(new[] { warpPoint.transform });

            hud.WarpTo(0);

            Assert.AreEqual(warpPoint.transform.position, player.transform.position);
        }


        [Test]
        public void StarterController2D_MissingReferencesDoNotThrow()
        {
            var controller = CreateObject("2D Player without references").AddComponent<StarterController2D>();

            Assert.DoesNotThrow(() => controller.SendMessage("Update"));
            Assert.DoesNotThrow(() => controller.SendMessage("FixedUpdate"));
        }

        [Test]
        public void StarterCharacterController3D_MissingOptionalReferencesDoNotThrow()
        {
            var controller = CreateObject("3D Player without references").AddComponent<StarterCharacterController3D>();

            Assert.DoesNotThrow(() => controller.SendMessage("Update"));
            Assert.DoesNotThrow(() => controller.SendMessage("LateUpdate"));
        }

        private InteractableSwitch CreateSwitch(string objectName)
        {
            return CreateObject(objectName).AddComponent<InteractableSwitch>();
        }

        private GameObject CreateObject(string objectName)
        {
            var createdObject = new GameObject(objectName);
            createdObjects.Add(createdObject);
            return createdObject;
        }

    }
}