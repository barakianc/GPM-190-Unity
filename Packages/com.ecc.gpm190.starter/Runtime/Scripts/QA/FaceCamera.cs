using UnityEngine;

namespace ECC.GPM190.Starter
{
    /// <summary>Turns a world-space sign toward the active camera so it can be read from any side.</summary>
    public class FaceCamera : MonoBehaviour
    {
        private Camera target;

        private void LateUpdate()
        {
            if (target == null || !target.isActiveAndEnabled)
            {
                target = Camera.main;
            }

            if (target != null)
            {
                transform.rotation = Quaternion.Euler(0f, target.transform.eulerAngles.y, 0f);
            }
        }
    }
}
