using System;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: the tuning source for everything that runs in real time: the day clock, the Lantern's handling, patrol senses, gadgets, air times and the duel timer.</summary>
    /// <remarks>Usage: one asset (Assets/_Game/Data/Config/GameplayTuning.asset), linked on the GameSession asset; behaviours read it through <see cref="GameSession.Tuning"/>. Edit numbers in the asset, never in code.
    /// Notes: the field initialisers here are the defaults; the EditMode test TuningAsset_MatchesTheCodeDefaults fails when the asset and the code disagree, so a tuned asset means updating the defaults too (or the test tells you which is stale). Simulation rules are not here: they are in SimConfig.</remarks>
    [CreateAssetMenu(menuName = "Signal State/Gameplay Tuning", fileName = "GameplayTuning")]
    public class GameplayTuning : ScriptableObject
    {
        /// <summary>The day clock (GDD §3.2).</summary>
        [Serializable]
        public class DayTuning
        {
            [Tooltip("Real minutes for one in-game day.")]
            public float realMinutesPerDay = 12f;
            public float dayStartHour = 6f;
            public float curfewHour = 21f;
            [Tooltip("The last day this build can play.")]
            public int lastPlayableDay = 14;
        }

        /// <summary>The Lantern's engine, rudder and sail (GDD §7.1). Arrays are indexed by speed notch: Slow, Cruise, Full.</summary>
        [Serializable]
        public class BoatTuning
        {
            public float[] gearSpeed = { 3f, 6f, 9f };
            public float[] gearNoise = { 6f, 14f, 24f };
            public float[] gearFuelPerSecond = { 0.03f, 0.06f, 0.12f };
            public float reverseSpeed = 3f;
            public float reverseNoise = 8f;
            public float reverseFuelPerSecond = 0.05f;
            public float acceleration = 1.2f;
            public float brakeAcceleration = 4f;
            public float coastDrag = 0.25f;
            public float turnDegreesPerSecond = 55f;
            public float lateralGrip = 3f;
            public float sailMaxSpeed = 6.5f;
            public float noGoDegrees = 60f;
            [Tooltip("Fuel a reef costs, and seconds before the same reef can bite again.")]
            public float reefFuelCost = 5f;
            public float reefCooldown = 4f;
            [Tooltip("How close the boat must be to talk to the people in a house (stand-in for docking and walking).")]
            public float talkDistance = 14f;
        }

        /// <summary>Patrol senses, speeds and the Seize meter (GDD §7.3), and the DF boats' aim.</summary>
        [Serializable]
        public class PatrolTuning
        {
            public float coneDegrees = 60f;
            public float dayRange = 18f;
            public float nightRange = 24f;
            public float duskHour = 19f;
            public float patrolSpeed = 4f;
            public float chaseSpeed = 8.5f;
            public float suspicionSeconds = 1.2f;
            public float loseAfterSeconds = 4f;
            public float seizeDistance = 2.5f;
            public float seizeSeconds = 2f;
            [Tooltip("Sight range multiplier while Wren is wanted after an escape (proposed, GDD §10.6).")]
            public float wantedSightFactor = 1.25f;
            [Tooltip("Sight range multiplier in fog, for everyone (GDD §7.2).")]
            public float fogSightFactor = 0.5f;
            [Tooltip("Triangulation error of a DF boat, in metres.")]
            public float dfError = 12f;
        }

        /// <summary>Deck gadgets (GDD §7.7).</summary>
        [Serializable]
        public class GadgetTuning
        {
            public float decoyRadius = 15f;
            public float decoySeconds = 5f;
            public float decoyLifetime = 20f;
            public float jamRange = 40f;
            public float jamSeconds = 3f;
        }

        /// <summary>Going on air (GDD §6.1) and the Tea Duel (GDD §10.7).</summary>
        [Serializable]
        public class AirTuning
        {
            [Tooltip("Broadcast range in metres.")]
            public float range = 90f;
            [Tooltip("Real seconds on air: Short, Standard, Long.")]
            public float[] airSeconds = { 4f, 7f, 11f };
            [Tooltip("Seconds per tea-cooling step in a duel: each step adds 1 Pressure.")]
            public float teaStepSeconds = 7f;
        }

        public DayTuning day = new DayTuning();
        public BoatTuning boat = new BoatTuning();
        public PatrolTuning patrol = new PatrolTuning();
        public GadgetTuning gadgets = new GadgetTuning();
        public AirTuning air = new AirTuning();
    }
}
