using UnityEngine;

namespace SignalState.Boat
{
    /// <summary>Purpose: a smooth chase camera for the grey-box: sits behind the boat and turns with it, so "left" on the stick is always left on screen (Cinemachine replaces it in P1).</summary>
    /// <remarks>Notes: follows in LateUpdate (fixes the jam CameraFollow's FixedUpdate jitter). The yaw lags a little behind the boat so turns don't feel twitchy.</remarks>
    public class BoatCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [Tooltip("Offset behind and above the boat, in the boat's frame when rotateWithBoat is on.")]
        [SerializeField] private Vector3 offset = new Vector3(0f, 22f, -30f);
        [SerializeField] private float smoothTime = 0.2f;
        [SerializeField] private float yawSmoothTime = 0.6f;
        [SerializeField] private bool rotateWithBoat = true;
        [SerializeField] private float lookAhead = 8f;

        private Vector3 _velocity;
        private float _yaw, _yawVelocity;
        private bool _snapped;

        public void SetTarget(Transform t) { target = t; _snapped = false; }

        private void LateUpdate()
        {
            if (target == null) return;
            float targetYaw = rotateWithBoat ? target.eulerAngles.y : 0f;
            if (!_snapped) { _yaw = targetYaw; }
            _yaw = Mathf.SmoothDampAngle(_yaw, targetYaw, ref _yawVelocity, yawSmoothTime);
            var rot = Quaternion.Euler(0f, _yaw, 0f);
            Vector3 wanted = target.position + rot * offset;
            transform.position = _snapped ? Vector3.SmoothDamp(transform.position, wanted, ref _velocity, smoothTime) : wanted;
            _snapped = true;
            Vector3 focus = target.position + rot * Vector3.forward * lookAhead + Vector3.up * 2f;
            transform.rotation = Quaternion.LookRotation(focus - transform.position);
        }
    }
}
