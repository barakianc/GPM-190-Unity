using UnityEngine;
using UnityEngine.Events;

namespace ECC.GPM190.Starter
{
    public class KillPlaneRespawn : MonoBehaviour
    {
        [SerializeField] private string acceptedTag = "Player";
        [SerializeField] private Transform fallbackSpawnPoint;
        [SerializeField] private UnityEvent onRespawn = new UnityEvent();

        private void OnTriggerEnter(Collider other)
        {
            if (Accepts(other))
            {
                TryRespawn(other.transform);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && Accepts(other.gameObject))
            {
                TryRespawn(other.transform);
            }
        }

        public bool TryRespawn(Transform player)
        {
            var destination = CheckpointVolume.Current == null
                ? fallbackSpawnPoint
                : CheckpointVolume.Current.RespawnPoint;
            if (player == null || destination == null)
            {
                return false;
            }

            var characterController = player.GetComponent<CharacterController>();
            var wasEnabled = characterController != null && characterController.enabled;
            if (characterController != null)
            {
                characterController.enabled = false;
            }

            player.SetPositionAndRotation(destination.position, destination.rotation);

            if (characterController != null)
            {
                characterController.enabled = wasEnabled;
            }

            var body = player.GetComponent<Rigidbody>();
            if (body != null)
            {
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
            }

            var body2D = player.GetComponent<Rigidbody2D>();
            if (body2D != null)
            {
                body2D.linearVelocity = Vector2.zero;
                body2D.angularVelocity = 0f;
            }

            onRespawn.Invoke();
            return true;
        }

        private bool Accepts(Collider other)
        {
            return other != null && Accepts(other.gameObject);
        }

        private bool Accepts(GameObject target)
        {
            return target != null && (string.IsNullOrEmpty(acceptedTag) || target.tag == acceptedTag);
        }
    }
}