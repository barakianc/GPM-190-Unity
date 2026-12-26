using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

namespace ECC.GPM190.Starter
{
    [RequireComponent(typeof(CharacterController))]
    public class StarterCharacterController3D : MonoBehaviour
    {
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference lookAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private InputActionReference sprintAction;
        [SerializeField] private InputActionReference crouchAction;
        [SerializeField] private InputActionReference toggleCameraViewAction;
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Camera controlledCamera;
        [SerializeField] private CinemachineCamera firstPersonCinemachineCamera;
        [SerializeField] private CinemachineCamera thirdPersonCinemachineCamera;
        [SerializeField] private Transform firstPersonAnchor;
        [SerializeField] private Transform thirdPersonAnchor;
        [SerializeField, Min(0f)] private float walkSpeed = 4f;
        [SerializeField, Min(0f)] private float sprintSpeed = 6f;
        [SerializeField, Min(0f)] private float crouchSpeed = 2f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField, Range(0f, 1f)] private float lookSensitivity = 0.1f;
        [SerializeField, Range(1f, 89f)] private float pitchLimit = 85f;
        [SerializeField, Range(0f, 89f)] private float thirdPersonLookUpLimit = 30f;
        [SerializeField, Min(0.5f)] private float crouchHeight = 1.2f;
        [SerializeField, Min(0.1f)] private float crouchTransitionSpeed = 4f;
        [SerializeField, Tooltip("Optional: squashed to match the crouch height.")] private Transform bodyVisual;

        private CharacterController characterController;
        private float verticalVelocity;
        private float pitch;
        private float yaw;
        private float standingHeight;
        private Vector3 standingCenter;
        private float standingPivotHeight;
        private float visualHeight;
        private bool isCrouching;
        private bool firstPersonView;
        private readonly Collider[] overheadHits = new Collider[8];

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            standingHeight = characterController.height;
            standingCenter = characterController.center;
            visualHeight = standingHeight;
            standingPivotHeight = cameraPivot == null ? 0f : cameraPivot.localPosition.y;
            yaw = cameraPivot == null ? 0f : cameraPivot.eulerAngles.y;
            ApplyCameraView();
        }

        private void OnEnable()
        {
            Enable(moveAction);
            Enable(lookAction);
            Enable(jumpAction);
            Enable(sprintAction);
            Enable(crouchAction);
            Enable(toggleCameraViewAction);
        }

        private void OnDisable()
        {
            Disable(moveAction);
            Disable(lookAction);
            Disable(jumpAction);
            Disable(sprintAction);
            Disable(crouchAction);
            Disable(toggleCameraViewAction);
        }

        private void Update()
        {
            if (characterController == null)
            {
                return;
            }

            UpdateCameraInput();
            UpdateCrouch();

            var input = moveAction == null ? Vector2.zero : moveAction.action.ReadValue<Vector2>();
            var direction = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y);

            if (direction.sqrMagnitude > 1f)
            {
                direction.Normalize();
            }

            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (characterController.isGrounded && WasPressed(jumpAction))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;
            var speed = isCrouching ? crouchSpeed : IsPressed(sprintAction) ? sprintSpeed : walkSpeed;
            characterController.Move((direction * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (firstPersonView)
            {
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            else if (direction.sqrMagnitude > 0.001f)
            {
                transform.forward = direction;
            }

            // The pivot is a child of the player, so aim it in world space after the body turns.
            if (cameraPivot != null)
            {
                cameraPivot.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }
        }

        private void LateUpdate()
        {
            if (controlledCamera == null)
            {
                return;
            }

            var anchor = firstPersonView ? firstPersonAnchor : thirdPersonAnchor;
            if (firstPersonCinemachineCamera == null && thirdPersonCinemachineCamera == null && anchor != null)
            {
                controlledCamera.transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            }
        }

        private void UpdateCameraInput()
        {
            if (WasPressed(toggleCameraViewAction))
            {
                firstPersonView = !firstPersonView;
                ApplyCameraView();
            }

            if (cameraPivot == null || lookAction == null)
            {
                return;
            }

            var look = lookAction.action.ReadValue<Vector2>() * lookSensitivity;
            yaw += look.x;
            // Looking up in third person lowers the camera; stop before it reaches the floor.
            var lookUpLimit = firstPersonView ? pitchLimit : Mathf.Min(thirdPersonLookUpLimit, pitchLimit);
            pitch = Mathf.Clamp(pitch - look.y, -lookUpLimit, pitchLimit);
        }

        private void UpdateCrouch()
        {
            if (crouchAction == null)
            {
                return;
            }

            isCrouching = IsPressed(crouchAction) || (isCrouching && !HasRoomToStand());
            characterController.height = isCrouching ? Mathf.Min(crouchHeight, standingHeight) : standingHeight;
            characterController.center = isCrouching
                ? new Vector3(standingCenter.x, characterController.height * 0.5f, standingCenter.z)
                : standingCenter;

            visualHeight = Mathf.MoveTowards(visualHeight, characterController.height, crouchTransitionSpeed * Time.deltaTime);
            var ratio = visualHeight / standingHeight;
            if (bodyVisual != null)
            {
                bodyVisual.localScale = new Vector3(1f, ratio, 1f);
            }

            if (cameraPivot != null)
            {
                var pivotPosition = cameraPivot.localPosition;
                pivotPosition.y = standingPivotHeight * ratio;
                cameraPivot.localPosition = pivotPosition;
            }
        }

        private bool HasRoomToStand()
        {
            var radius = characterController.radius * 0.95f;
            var bottom = transform.position + Vector3.up * characterController.height * 0.5f;
            var top = transform.position + Vector3.up * (standingHeight - radius);
            var hitCount = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, overheadHits, ~0, QueryTriggerInteraction.Ignore);
            for (var index = 0; index < hitCount; index++)
            {
                if (!overheadHits[index].transform.IsChildOf(transform))
                {
                    return false;
                }
            }

            return true;
        }

        private void ApplyCameraView()
        {
            if (firstPersonCinemachineCamera != null)
            {
                firstPersonCinemachineCamera.enabled = firstPersonView;
            }

            if (thirdPersonCinemachineCamera != null)
            {
                thirdPersonCinemachineCamera.enabled = !firstPersonView;
            }
        }

        private static bool IsPressed(InputActionReference action)
        {
            return action != null && action.action.ReadValue<float>() > 0.5f;
        }

        private static bool WasPressed(InputActionReference action)
        {
            return action != null && action.action.WasPressedThisFrame();
        }

        private static void Enable(InputActionReference action)
        {
            action?.action.Enable();
        }

        private static void Disable(InputActionReference action)
        {
            action?.action.Disable();
        }
    }
}