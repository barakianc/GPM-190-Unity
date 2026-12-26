using UnityEngine;
using UnityEngine.InputSystem;

namespace ECC.GPM190.Starter
{
    public class StarterController2D : MonoBehaviour
    {
        public enum MovementStyle
        {
            Platformer,
            TopDown
        }

        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private InputActionReference jumpAction;
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private Transform groundCheck;
        [SerializeField] private LayerMask groundLayers = -1;
        [SerializeField] private MovementStyle movementStyle;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float jumpForce = 8f;
        [SerializeField, Min(0f)] private float coyoteTime = 0.12f;
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.12f;
        [SerializeField, Min(0.01f)] private float groundRadius = 0.12f;

        private readonly Collider2D[] groundHits = new Collider2D[8];
        private float lastGroundedAt = float.NegativeInfinity;
        private float jumpPressedAt = float.NegativeInfinity;
        private Vector2 movementInput;

        private void Awake()
        {
            if (body == null)
            {
                body = GetComponent<Rigidbody2D>();
            }
        }

        private void OnEnable()
        {
            moveAction?.action.Enable();
            jumpAction?.action.Enable();
        }

        private void OnDisable()
        {
            moveAction?.action.Disable();
            jumpAction?.action.Disable();
        }

        private void Update()
        {
            movementInput = moveAction == null ? Vector2.zero : moveAction.action.ReadValue<Vector2>();
            if (jumpAction != null && jumpAction.action.WasPressedThisFrame())
            {
                jumpPressedAt = Time.time;
            }
        }

        private void FixedUpdate()
        {
            if (body == null)
            {
                return;
            }

            var grounded = IsGrounded();
            if (grounded)
            {
                lastGroundedAt = Time.time;
            }

            if (movementStyle == MovementStyle.TopDown)
            {
                body.linearVelocity = movementInput.normalized * moveSpeed;
                return;
            }

            body.linearVelocity = new Vector2(movementInput.x * moveSpeed, body.linearVelocity.y);
            if (JumpTimingWindow.IsAvailable(Time.time, lastGroundedAt, jumpPressedAt, coyoteTime, jumpBufferTime))
            {
                body.linearVelocity = new Vector2(body.linearVelocity.x, jumpForce);
                jumpPressedAt = float.NegativeInfinity;
                lastGroundedAt = float.NegativeInfinity;
            }
        }

        private bool IsGrounded()
        {
            if (groundCheck == null)
            {
                return false;
            }

            var filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(groundLayers);
            var hitCount = Physics2D.OverlapCircle(groundCheck.position, groundRadius, filter, groundHits);
            for (var index = 0; index < hitCount; index++)
            {
                if (groundHits[index].attachedRigidbody != body)
                {
                    return true;
                }
            }

            return false;
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null)
            {
                return;
            }

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(groundCheck.position, groundRadius);
        }
    }
}