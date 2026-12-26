using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace ECC.GPM190.Starter
{
    public class DebugOverlayHUD : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private Rigidbody playerBody;
        [SerializeField] private Rigidbody2D playerBody2D;
        [SerializeField] private InputActionReference toggleHudAction;
        [SerializeField] private List<Transform> warpPoints = new List<Transform>();
        [SerializeField] private bool visible = true;

        private float framesPerSecond;
        private CharacterController playerController;

        public Vector3 CurrentVelocity
        {
            get
            {
                if (playerBody != null)
                {
                    return playerBody.linearVelocity;
                }

                if (playerBody2D != null)
                {
                    return playerBody2D.linearVelocity;
                }

                if (playerController == null && player != null)
                {
                    playerController = player.GetComponent<CharacterController>();
                }

                return playerController != null ? playerController.velocity : Vector3.zero;
            }
        }

        private void OnEnable()
        {
            toggleHudAction?.action.Enable();
        }

        private void OnDisable()
        {
            toggleHudAction?.action.Disable();
        }

        private void Update()
        {
            var keyboard = Keyboard.current;
            var togglePressed = toggleHudAction != null
                ? toggleHudAction.action.WasPressedThisFrame()
                : keyboard != null && keyboard.backquoteKey.wasPressedThisFrame;
            if (togglePressed)
            {
                visible = !visible;
            }

            if (keyboard != null)
            {
                if (keyboard.f1Key.wasPressedThisFrame) WarpTo(0);
                if (keyboard.f2Key.wasPressedThisFrame) WarpTo(1);
                if (keyboard.f3Key.wasPressedThisFrame) WarpTo(2);
                if (keyboard.f4Key.wasPressedThisFrame) WarpTo(3);
                if (keyboard.f5Key.wasPressedThisFrame) WarpTo(4);
            }

            var frameRate = 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
            framesPerSecond = Mathf.Lerp(framesPerSecond, frameRate, Time.unscaledDeltaTime * 5f);
        }

        private void OnGUI()
        {
            if (!visible)
            {
                return;
            }

            var target = player != null ? player : transform;
            var velocity = CurrentVelocity;
            var checkpoint = CheckpointVolume.Current == null ? "None" : CheckpointVolume.Current.name;
            var milliseconds = framesPerSecond <= 0f ? 0f : 1000f / framesPerSecond;
            var controls = playerController != null
                ? "WASD move | Mouse look | Space jump | Shift sprint\nC or Ctrl crouch | E interact | V camera view"
                : "A/D move | Space jump";
            var content = new GUIContent(
                $"World: {target.position:F2}\nVelocity: {velocity:F2}\nCheckpoint: {checkpoint}\nFPS / ms: {framesPerSecond:F0} / {milliseconds:F1}\n~ Toggle HUD | F1-F5 Warp\n{controls}");
            var size = GUI.skin.label.CalcSize(content);
            GUI.Box(new Rect(6f, 6f, size.x + 12f, size.y + 12f), GUIContent.none);
            GUI.Label(new Rect(12f, 12f, size.x, size.y), content);
        }

        public void WarpTo(int index)
        {
            if (player == null || index < 0 || index >= warpPoints.Count || warpPoints[index] == null)
            {
                return;
            }

            player.SetPositionAndRotation(warpPoints[index].position, warpPoints[index].rotation);
            if (playerBody != null)
            {
                playerBody.linearVelocity = Vector3.zero;
                playerBody.angularVelocity = Vector3.zero;
            }

            if (playerBody2D != null)
            {
                playerBody2D.linearVelocity = Vector2.zero;
                playerBody2D.angularVelocity = 0f;
            }
        }

        public void SetPlayer(Transform target)
        {
            player = target;
            playerController = null;
        }

        public void SetWarpPoints(IEnumerable<Transform> points)
        {
            warpPoints = points == null ? new List<Transform>() : new List<Transform>(points);
        }
    }
}