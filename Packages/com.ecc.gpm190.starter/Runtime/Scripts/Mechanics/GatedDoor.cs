using System.Collections.Generic;
using UnityEngine;

namespace ECC.GPM190.Starter
{
    public class GatedDoor : PuzzleResettable
    {
        public enum GateLogic
        {
            And,
            Or
        }

        [SerializeField] private List<InteractableSwitch> switches = new List<InteractableSwitch>();
        [SerializeField] private GateLogic logic = GateLogic.And;
        [SerializeField] private Vector3 localOpenOffset = new Vector3(0f, 3f, 0f);
        [SerializeField, Min(0f)] private float moveSpeed = 3f;

        private Vector3 closedPosition;
        private bool initialized;
        private bool isOpen;

        public bool IsOpen => isOpen;
        public IReadOnlyList<InteractableSwitch> Switches => switches;

        private void Awake()
        {
            closedPosition = transform.localPosition;
            initialized = true;
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private void Update()
        {
            SetOpen(EvaluateOpenState());
            var destination = isOpen ? closedPosition + localOpenOffset : closedPosition;
            transform.localPosition = Vector3.MoveTowards(transform.localPosition, destination, moveSpeed * Time.deltaTime);
        }

        public bool EvaluateOpenState()
        {
            if (switches == null || switches.Count == 0)
            {
                return false;
            }

            if (logic == GateLogic.And)
            {
                foreach (var puzzleSwitch in switches)
                {
                    if (puzzleSwitch == null || !puzzleSwitch.IsOn)
                    {
                        return false;
                    }
                }

                return true;
            }

            foreach (var puzzleSwitch in switches)
            {
                if (puzzleSwitch != null && puzzleSwitch.IsOn)
                {
                    return true;
                }
            }

            return false;
        }

        public void SetSwitches(IEnumerable<InteractableSwitch> newSwitches)
        {
            Unsubscribe();
            switches = newSwitches == null ? new List<InteractableSwitch>() : new List<InteractableSwitch>(newSwitches);
            Subscribe();
        }

        public void SetLogic(GateLogic gateLogic)
        {
            logic = gateLogic;
        }

        public override void ResetState()
        {
            if (!initialized)
            {
                closedPosition = transform.localPosition;
                initialized = true;
            }

            isOpen = false;
            transform.localPosition = closedPosition;
        }

        private void SetOpen(bool open)
        {
            isOpen = open;
        }

        private void Subscribe()
        {
            if (switches == null)
            {
                return;
            }

            foreach (var puzzleSwitch in switches)
            {
                if (puzzleSwitch != null)
                {
                    puzzleSwitch.StateChanged += OnSwitchStateChanged;
                }
            }
        }

        private void Unsubscribe()
        {
            if (switches == null)
            {
                return;
            }

            foreach (var puzzleSwitch in switches)
            {
                if (puzzleSwitch != null)
                {
                    puzzleSwitch.StateChanged -= OnSwitchStateChanged;
                }
            }
        }

        private void OnSwitchStateChanged(bool state)
        {
            SetOpen(EvaluateOpenState());
        }
    }
}