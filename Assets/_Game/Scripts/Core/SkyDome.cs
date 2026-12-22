using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: keeps the banded sky dome (SignalState/Sky shader) centred on the camera, so the sky never gets closer.</summary>
    /// <remarks>Usage: on the authored SkyDome object in a district scene; the camera is assigned by the scene builder. Runs in Edit Mode too, so the Scene view and store captures show the sky. The dome draws at the far plane, so its size does not matter.</remarks>
    [ExecuteAlways]
    public class SkyDome : MonoBehaviour
    {
        [SerializeField] private Camera target;

        private void LateUpdate()
        {
            if (target == null) target = Camera.main; // the main camera can change between scenes; this is a cheap tag lookup only when lost
            if (target != null) transform.position = target.transform.position;
        }
    }
}
