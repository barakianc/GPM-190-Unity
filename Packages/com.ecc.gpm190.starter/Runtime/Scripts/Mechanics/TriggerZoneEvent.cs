using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ECC.GPM190.Starter
{
    public class TriggerZoneEvent : MonoBehaviour
    {
        [SerializeField] private string acceptedTag = "Player";
        [SerializeField] private bool oneShot;
        [SerializeField] private UnityEvent onEnter = new UnityEvent();
        [SerializeField] private UnityEvent onExit = new UnityEvent();
        [SerializeField] private UnityEvent onStay = new UnityEvent();
        [SerializeField] private List<GameObject> gizmoTargets = new List<GameObject>();

        private bool triggered;

        public IReadOnlyList<GameObject> GizmoTargets => gizmoTargets;
        public UnityEvent OnEnter => onEnter;
        public bool OneShot
        {
            get => oneShot;
            set => oneShot = value;
        }

        public bool Accepts(Collider other)
        {
            return other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag);
        }

        public bool Accepts(Collider2D other)
        {
            return other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (triggered || !Accepts(other))
            {
                return;
            }

            onEnter.Invoke();
            triggered = oneShot;
        }

        private void OnTriggerExit(Collider other)
        {
            if (!triggered && Accepts(other))
            {
                onExit.Invoke();
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (!triggered && Accepts(other))
            {
                onStay.Invoke();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (triggered || !Accepts(other))
            {
                return;
            }

            onEnter.Invoke();
            triggered = oneShot;
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!triggered && Accepts(other))
            {
                onExit.Invoke();
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!triggered && Accepts(other))
            {
                onStay.Invoke();
            }
        }
    }
}