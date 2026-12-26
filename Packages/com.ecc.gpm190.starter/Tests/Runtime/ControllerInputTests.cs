using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ECC.GPM190.Starter.Tests
{
    public class ControllerInputTests : InputTestFixture
    {
        private readonly List<GameObject> createdObjects = new List<GameObject>();
        private readonly List<InputActionAsset> createdActionAssets = new List<InputActionAsset>();
        private readonly List<InputActionReference> createdActionReferences = new List<InputActionReference>();

        [TearDown]
        public override void TearDown()
        {
            foreach (var createdObject in createdObjects)
            {
                if (createdObject != null)
                {
                    Object.DestroyImmediate(createdObject);
                }
            }

            createdObjects.Clear();
            foreach (var actionReference in createdActionReferences)
            {
                if (actionReference != null)
                {
                    Object.DestroyImmediate(actionReference);
                }
            }

            createdActionReferences.Clear();
            foreach (var actionAsset in createdActionAssets)
            {
                if (actionAsset != null)
                {
                    Object.DestroyImmediate(actionAsset);
                }
            }

            createdActionAssets.Clear();
            base.TearDown();
        }

        [Test]
        public void StarterController2D_UsesKeyboardMoveActionForTopDownMovement()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var player = CreateObject("2D Player");
            var body = player.AddComponent<Rigidbody2D>();
            body.gravityScale = 0f;
            player.AddComponent<BoxCollider2D>();
            var controller = player.AddComponent<StarterController2D>();
            controller.enabled = false;
            SetPrivateField(controller, "moveAction", CreateMoveAction(keyboard));
            SetPrivateField(controller, "movementStyle", StarterController2D.MovementStyle.TopDown);
            controller.enabled = true;

            Press(keyboard.wKey);
            controller.SendMessage("Update");
            Assert.AreEqual(Vector2.up, GetPrivateField<Vector2>(controller, "movementInput"));
            controller.SendMessage("FixedUpdate");

            Assert.That(body.linearVelocity.y, Is.EqualTo(5f).Within(0.01f));
            Assert.That(body.linearVelocity.x, Is.EqualTo(0f).Within(0.01f));
        }

        [Test]
        public void StarterCharacterController3D_UsesKeyboardMoveActionToChangeFacingDirection()
        {
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var player = CreateObject("3D Player");
            player.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
            var controller = player.AddComponent<StarterCharacterController3D>();
            controller.enabled = false;
            SetPrivateField(controller, "moveAction", CreateMoveAction(keyboard));
            controller.enabled = true;

            Press(keyboard.wKey);
            controller.SendMessage("Update");

            Assert.That(Vector3.Dot(player.transform.forward, Vector3.forward), Is.GreaterThan(0.99f));
        }

        private InputActionReference CreateMoveAction(Keyboard keyboard)
        {
            var actionAsset = ScriptableObject.CreateInstance<InputActionAsset>();
            actionAsset.devices = new InputDevice[] { keyboard };
            var action = actionAsset.AddActionMap("Gameplay")
                .AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            action.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            createdActionAssets.Add(actionAsset);
            var reference = InputActionReference.Create(action);
            createdActionReferences.Add(reference);
            return reference;
        }

        private GameObject CreateObject(string objectName)
        {
            var createdObject = new GameObject(objectName);
            createdObjects.Add(createdObject);
            return createdObject;
        }

        private static void SetPrivateField<T>(object target, string fieldName, T value)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Could not find private field {fieldName} on {target.GetType().Name}");
            field.SetValue(target, value);
        }

        private static T GetPrivateField<T>(object target, string fieldName)
        {
            var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, $"Could not find private field {fieldName} on {target.GetType().Name}");
            return (T)field.GetValue(target);
        }
    }
}