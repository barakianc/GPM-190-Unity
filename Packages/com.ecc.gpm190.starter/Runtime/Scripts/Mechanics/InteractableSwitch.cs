using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace ECC.GPM190.Starter
{
    public class InteractableSwitch : PuzzleResettable
    {
        public enum SwitchMode
        {
            Toggle,
            Momentary,
            StepOn
        }

        [Serializable]
        public class SwitchStateEvent : UnityEvent<bool>
        {
        }

        [SerializeField] private SwitchMode mode;
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private string acceptedTag = "Player";
        [SerializeField] private bool startsOn;
        [SerializeField] private bool requiresKey;
        [SerializeField] private bool keyAvailable;
        [SerializeField] private SwitchStateEvent onStateChanged = new SwitchStateEvent();
        [SerializeField] private List<GameObject> gizmoTargets = new List<GameObject>();

        private readonly HashSet<Collider> nearbyColliders = new HashSet<Collider>();
        private readonly HashSet<Collider2D> nearbyColliders2D = new HashSet<Collider2D>();
        private bool isOn;

        public event Action<bool> StateChanged;

        public bool IsOn => isOn;
        public IReadOnlyList<GameObject> GizmoTargets => gizmoTargets;

        private void Awake()
        {
            SetState(startsOn, true);
        }

        private void OnEnable()
        {
            interactAction?.action.Enable();
        }

        private void OnDisable()
        {
            interactAction?.action.Disable();
            nearbyColliders.Clear();
            nearbyColliders2D.Clear();
        }

        private void Update()
        {
            if (mode == SwitchMode.StepOn)
            {
                var occupied = nearbyColliders.Count + nearbyColliders2D.Count > 0;
                SetState(occupied, !occupied);
                return;
            }

            if (nearbyColliders.Count + nearbyColliders2D.Count == 0 || interactAction == null || !CanActivate())
            {
                return;
            }

            if (mode == SwitchMode.Toggle && interactAction.action.WasPressedThisFrame())
            {
                SetState(!isOn);
            }
            else if (mode == SwitchMode.Momentary)
            {
                SetState(interactAction.action.IsPressed());
            }
        }

        public bool CanActivate()
        {
            return !requiresKey || keyAvailable;
        }

        public void SetKeyAvailable(bool available)
        {
            keyAvailable = available;
        }

        public void SetKeyRequired(bool required)
        {
            requiresKey = required;
        }

        public void SetState(bool state)
        {
            SetState(state, false);
        }

        public void Interact()
        {
            if (!CanActivate())
            {
                return;
            }

            SetState(mode == SwitchMode.Toggle ? !isOn : true);
        }

        public override void ResetState()
        {
            nearbyColliders.Clear();
            nearbyColliders2D.Clear();
            SetState(startsOn, true);
        }

        private void SetState(bool state, bool ignoreKeyRequirement)
        {
            if (!ignoreKeyRequirement && !CanActivate())
            {
                return;
            }

            if (isOn == state)
            {
                return;
            }

            isOn = state;
            onStateChanged.Invoke(isOn);
            StateChanged?.Invoke(isOn);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag))
            {
                nearbyColliders.Add(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other == null)
            {
                return;
            }

            nearbyColliders.Remove(other);
            if (mode == SwitchMode.Momentary && nearbyColliders.Count + nearbyColliders2D.Count == 0)
            {
                SetState(false, true);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && (string.IsNullOrEmpty(acceptedTag) || other.gameObject.tag == acceptedTag))
            {
                nearbyColliders2D.Add(other);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other == null)
            {
                return;
            }

            nearbyColliders2D.Remove(other);
            if (mode == SwitchMode.Momentary && nearbyColliders.Count + nearbyColliders2D.Count == 0)
            {
                SetState(false, true);
            }
        }
    }
}