using System;
using UnityEngine;
using UnityEngine.Events;

namespace ECC.GPM190.Starter
{
#if UNITY_6000_7_OR_NEWER
    [Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
    public class CheckpointVolume : MonoBehaviour
    {
        [SerializeField] private string acceptedTag = "Player";
        [SerializeField] private Transform respawnPoint;
        [SerializeField] private UnityEvent onCheckpointReached = new UnityEvent();

        public static event Action<CheckpointVolume> ActiveCheckpointChanged;

        public static CheckpointVolume Current { get; private set; }
        public Transform RespawnPoint => respawnPoint == null ? transform : respawnPoint;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStaticState()
        {
            Current = null;
            ActiveCheckpointChanged = null;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag))
            {
                Activate();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag))
            {
                Activate();
            }
        }

        public void Activate()
        {
            Current = this;
            ActiveCheckpointChanged?.Invoke(this);
            onCheckpointReached.Invoke();
        }

        public static void ClearActiveCheckpoint()
        {
            Current = null;
            ActiveCheckpointChanged?.Invoke(null);
        }

        private void OnDestroy()
        {
            if (Current == this)
            {
                ClearActiveCheckpoint();
            }
        }
    }
}