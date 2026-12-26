using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace ECC.GPM190.Starter
{
    public class PuzzleResetController : MonoBehaviour
    {
        [SerializeField] private List<PuzzleResettable> resettables = new List<PuzzleResettable>();
        [SerializeField] private UnityEvent onReset = new UnityEvent();

        public void Register(PuzzleResettable resettable)
        {
            if (resettable != null && !resettables.Contains(resettable))
            {
                resettables.Add(resettable);
            }
        }

        public void Unregister(PuzzleResettable resettable)
        {
            if (resettable != null)
            {
                resettables.Remove(resettable);
            }
        }

        public void ResetPuzzle()
        {
            foreach (var resettable in resettables)
            {
                if (resettable != null)
                {
                    resettable.ResetState();
                }
            }

            onReset.Invoke();
        }
    }
}