using UnityEngine;

namespace ECC.GPM190.Starter
{
    public class PuzzleTransformResettable : PuzzleResettable
    {
        private Vector3 initialPosition;
        private Quaternion initialRotation;
        private Vector3 initialScale;

        private void Awake()
        {
            CaptureInitialTransform();
        }

        public void CaptureInitialTransform()
        {
            initialPosition = transform.position;
            initialRotation = transform.rotation;
            initialScale = transform.localScale;
        }

        public override void ResetState()
        {
            transform.SetPositionAndRotation(initialPosition, initialRotation);
            transform.localScale = initialScale;

            var body = GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            var body2D = GetComponent<Rigidbody2D>();
            if (body2D != null)
            {
                body2D.linearVelocity = Vector2.zero;
                body2D.angularVelocity = 0f;
            }
        }
    }
}