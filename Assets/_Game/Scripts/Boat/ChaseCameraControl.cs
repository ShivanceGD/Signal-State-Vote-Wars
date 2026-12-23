using SignalState.Core;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SignalState.Boat
{
    /// <summary>Purpose: applies the player's camera settings (field of view, distance, GDD §18.3) to the sea chase camera and adds free look round the Lantern.</summary>
    /// <remarks>Usage: on the CM_Chase object beside its CinemachineCamera and CinemachineFollow. Free look: hold LookHold (right mouse) and move the mouse, or move the right stick; the camera swings back behind the boat when the input stops.
    /// Notes: it only changes the follow offset and the lens; the camera's aim still comes from the rotation composer. Feel numbers are in <see cref="GameplayTuning.CameraTuning"/>. Does nothing while the clock is held (menus, dialogue).</remarks>
    public class ChaseCameraControl : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private InputActionAsset actions;
        [SerializeField] private CinemachineCamera chaseCamera;
        [SerializeField] private CinemachineFollow follow;

        private InputAction _look, _hold;
        private Vector3 _baseOffset;
        private float _baseElevation, _baseLength;
        private float _yaw, _pitch, _idle;

        private void Awake()
        {
            _baseOffset = follow.FollowOffset;
            _baseLength = _baseOffset.magnitude;
            _baseElevation = Mathf.Asin(Mathf.Clamp(_baseOffset.y / Mathf.Max(_baseLength, 0.01f), -1f, 1f)) * Mathf.Rad2Deg;
            if (actions == null) return;
            var map = actions.FindActionMap("Lantern", true);
            _look = map.FindAction("Look", true);
            _hold = map.FindAction("LookHold", true);
        }

        private void OnEnable()
        {
            session.SettingsChanged += ApplyLens;
            ApplyLens(session.Settings);
        }

        private void OnDisable()
        {
            session.SettingsChanged -= ApplyLens;
            follow.FollowOffset = _baseOffset;
        }

        private void ApplyLens(GameSettings s)
        {
            var lens = chaseCamera.Lens;
            lens.FieldOfView = s.fieldOfView;
            chaseCamera.Lens = lens;
        }

        private void LateUpdate()
        {
            var s = session.Settings;
            var t = session.Tuning.camera;
            var runner = session.Runner;
            Vector2 turn = Vector2.zero;
            if (_look != null && (runner == null || !runner.Paused))
            {
                Vector2 raw = _look.ReadValue<Vector2>();
                bool mouse = _look.activeControl != null && _look.activeControl.device is Mouse;
                if (mouse) { if (_hold.IsPressed()) turn = raw * (t.mouseDegreesPerPixel * s.mouseSensitivity); }
                else if (raw.magnitude > s.stickDeadZone) turn = raw * (t.stickDegreesPerSecond * s.stickSensitivity * Time.unscaledDeltaTime);
            }

            if (turn.sqrMagnitude > 0f)
            {
                _idle = 0f;
                _yaw = Mathf.Repeat(_yaw + turn.x * (s.invertLookX ? -1f : 1f) + 180f, 360f) - 180f;
                // Mouse up looks up, so the camera drops towards the water; invert flips it.
                _pitch = Mathf.Clamp(_pitch - turn.y * (s.invertLookY ? -1f : 1f), -t.pitchDown, t.pitchUp);
            }
            else if (_hold == null || !_hold.IsPressed())
            {
                _idle += Time.unscaledDeltaTime;
                if (_idle > t.returnDelay)
                {
                    float step = (s.reducedMotion ? 0.5f : 1f) * t.returnDegreesPerSecond * Time.unscaledDeltaTime;
                    _yaw = Mathf.MoveTowards(_yaw, 0f, step);
                    _pitch = Mathf.MoveTowards(_pitch, 0f, step);
                }
            }

            float elevation = (_baseElevation + _pitch) * Mathf.Deg2Rad;
            float flat = Mathf.Atan2(_baseOffset.x, _baseOffset.z) * Mathf.Rad2Deg + _yaw;
            float length = _baseLength * s.cameraDistance;
            Vector3 direction = Quaternion.Euler(0f, flat, 0f) * new Vector3(0f, Mathf.Sin(elevation), Mathf.Cos(elevation));
            follow.FollowOffset = direction * length;
        }
    }
}
