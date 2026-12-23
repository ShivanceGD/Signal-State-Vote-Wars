using System;
using SignalState.Core;
using UnityEngine;

namespace SignalState.Regime
{
    /// <summary>Purpose: a fixed searchlight tower in a harbour (GDD §7.3): its cone sweeps back and forth; if the Lantern is caught in it the tower reports the spot, and at Heat 70 it turns toward the last broadcast (GDD §6.5).</summary>
    /// <remarks>Usage: on the SearchlightTower prefab, with <c>lens</c> the child that turns. The district's <see cref="RegimeDispatcher"/> listens to <see cref="Spotted"/> and sends a cutter; it calls <see cref="TurnToward"/>.
    /// Notes: a tower cannot seize; it only calls. It is dark while the district is sabotaged (War Room, GDD §9.2). Numbers are in <see cref="GameplayTuning.TowerTuning"/>.</remarks>
    public class SearchlightTower : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private int district;
        [SerializeField] private Transform lens;
        [SerializeField] private Light beam;
        [SerializeField] private MonoBehaviour targetBehaviour;
        [Tooltip("The visible cone of light; hidden while the tower is dark.")]
        [SerializeField] private GameObject beamCone;
        [SerializeField] private LayerMask sightBlockers = ~0;

        private IStealthTarget _target;
        private float _baseYaw, _phase, _turnTimer, _quiet;
        private Vector3 _turnTo;

        /// <summary>Raised with the Lantern's position when the cone catches it.</summary>
        public event Action<SearchlightTower, Vector3> Spotted;

        public void Configure(GameSession s, int districtIndex, MonoBehaviour target)
        {
            session = s; district = districtIndex; targetBehaviour = target;
        }

        private void Awake()
        {
            _target = targetBehaviour as IStealthTarget;
            _baseYaw = transform.eulerAngles.y;
        }

        /// <summary>Purpose: stop sweeping and hold the beam on a point for a while (Heat 70, GDD §6.5).</summary>
        public void TurnToward(Vector3 point, float seconds)
        {
            _turnTo = point;
            _turnTimer = seconds;
        }

        private void Update()
        {
            var runner = session != null ? session.Runner : null;
            bool frozen = runner == null || runner.Paused || runner.IsNight || runner.SliceFinished || runner.CustodyDay;
            if (frozen) return;
            var t = session.Tuning.tower;
            bool dark = runner.Campaign.State.day <= runner.Campaign.State.districts[district].sabotagedUntilDay;
            if (beam != null && beam.enabled == dark)
            {
                beam.enabled = !dark;
                if (beamCone != null) beamCone.SetActive(!dark);
            }
            if (dark) return;

            float dt = Time.deltaTime;
            float yaw;
            if (_turnTimer > 0f)
            {
                _turnTimer -= dt;
                Vector3 to = _turnTo - lens.position;
                yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg;
            }
            else
            {
                _phase += dt * t.sweepsPerMinute / 60f * Mathf.PI * 2f;
                yaw = _baseYaw + Mathf.Sin(_phase) * t.sweepDegrees * 0.5f;
            }
            lens.rotation = Quaternion.Slerp(lens.rotation, Quaternion.Euler(t.tiltDegrees, yaw, 0f), dt * 3f);

            _quiet -= dt;
            if (_target == null || _quiet > 0f) return;
            Vector3 flat = _target.Position - lens.position;
            flat.y = 0f;
            Vector3 aim = lens.forward;
            aim.y = 0f;
            if (flat.magnitude > t.range * _target.Visibility || Vector3.Angle(aim, flat) > t.coneDegrees * 0.5f) return;
            if (Physics.Linecast(lens.position, _target.Position + Vector3.up, out var hit, sightBlockers, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(((Component)_target).transform) && !hit.transform.IsChildOf(transform)) return;
            _quiet = t.reportEverySeconds;
            Spotted?.Invoke(this, _target.Position);
        }
    }
}
