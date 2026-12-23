using System;

namespace SignalState.Simulation
{
    /// <summary>Purpose: every tunable number of the simulation in one serializable object.</summary>
    /// <remarks>Usage: the game reads it from the SimConfigAsset ScriptableObject (the tuning source); tests and the balance bot use <see cref="CreateDefault"/>.
    /// Notes: defaults mirror the GDD (sections cited on each config class). Change the GDD first, then the asset.</remarks>
    [Serializable]
    public class SimConfig
    {
        public Difficulty difficulty = Difficulty.Campaign;
        public int campaignDays = 60;
        public int eveDay = 59;
        public int sundayEvery = 7;
        public OpinionConfig opinion = new OpinionConfig();
        public BroadcastConfig broadcast = new BroadcastConfig();
        public ElectionConfig election = new ElectionConfig();
        public RegimeConfig regime = new RegimeConfig();
        public WarRoomConfig warRoom = new WarRoomConfig();
        public BoatConfig boat = new BoatConfig();
        public VoterTypeProfile[] voterTypes = Array.Empty<VoterTypeProfile>();
        public DistrictSetup[] districts = Array.Empty<DistrictSetup>();

        /// <summary>Purpose: the GDD's default island (4 districts, 21 seats, 640 households) at the given difficulty.</summary>
        public static SimConfig CreateDefault(Difficulty difficulty = Difficulty.Campaign)
        {
            var c = new SimConfig { difficulty = difficulty };
            // GDD §5.2 voter types: values Peace, Jobs, Tradition, Reform.
            c.voterTypes = new[]
            {
                Profile(VoterType.Fishermen, 1.4f, 0.9f, 1.0f, 0.5f, 35, Tone.Hopeful, Tone.Humorous),
                Profile(VoterType.Dockworkers, 0.8f, 1.5f, 0.4f, 1.0f, 40, Tone.Angry, Tone.Hopeful),
                Profile(VoterType.Farmers, 0.9f, 1.0f, 1.2f, 0.6f, 45, Tone.Solemn, Tone.Hopeful),
                Profile(VoterType.Veterans, 0.6f, 0.8f, 1.4f, 0.4f, 30, Tone.Solemn, Tone.Angry),
                Profile(VoterType.StudentsAndYoungFamilies, 1.0f, 0.9f, 0.3f, 1.5f, 40, Tone.Hopeful, Tone.Humorous),
                Profile(VoterType.CivilServants, 0.8f, 1.1f, 1.0f, 0.7f, 60, Tone.Solemn),
            };
            // GDD §4.2 districts; voter mixes (proposed) follow §5.2 "main districts".
            c.districts = new[]
            {
                District("Fisher's Reach", 120, -15, 1,
                    new[] { "Lighthouse Point", "Gull Haven", "Netmakers' Row", "Kettle Isle" },
                    new float[] { 0.75f, 0, 0, 0.25f, 0, 0 },
                    new[] { "The confiscated nets", "The harbour tax", "The silenced lighthouse" }),
                District("Foundry Bay", 180, -10, 15,
                    new[] { "Shipyard Town", "The Tenements", "Company Village", "Quill's Harbour", "Ferry Landing", "Smokestack Hill" },
                    new float[] { 0, 0.7f, 0, 0.2f, 0.1f, 0 },
                    new[] { "The unpaid wages", "The company store", "The shipyard accidents" }),
                District("The Saltmarsh", 100, -20, 31,
                    new[] { "Monastery Reach", "Reedcutters' Stilts", "Barley Hamlets" },
                    new float[] { 0, 0, 0.75f, 0.25f, 0, 0 },
                    new[] { "The land seizures", "The drained marsh", "The closed monastery school" }),
                District("Capital Harbour", 240, -40, 46,
                    new[] { "Old Town", "Embassy Row", "Parliament Quay", "Naval Yard", "Prison Island", "University Hill", "Market Ward", "The Heights" },
                    new float[] { 0, 0.1f, 0, 0.2f, 0.35f, 0.35f },
                    new[] { "The closed university press", "The ration queues", "The political prisoners" }),
            };
            // Story influencers (Bible §5.2, script draft). Lighthouse Point's influencer is a proposal.
            c.districts[0].influencerNames = new[] { "Abel Finch", "Rosa Vell", "Father Ibbot", "Captain Doran" };
            ApplyDifficulty(c);
            return c;
        }

        /// <summary>Purpose: apply a difficulty preset's modifiers (GDD §14.1).</summary>
        /// <remarks>Notes: call once on a fresh config; calling twice stacks the multipliers.</remarks>
        public static void ApplyDifficulty(SimConfig c)
        {
            switch (c.difficulty)
            {
                case Difficulty.Story:
                    c.broadcast.factDeskChanceFactor *= 0.5f;
                    c.election.pollMargin = 0f; c.election.fraudRate = 0f;
                    c.regime.custodyMinDays = 1; c.regime.custodyMaxDays = 1;
                    for (int i = 0; i < c.broadcast.voiceCost.Length; i++) c.broadcast.voiceCost[i] *= 0.5f;
                    c.warRoom.startFuel *= 1.25f;
                    break;
                case Difficulty.Hardline:
                case Difficulty.Ironman:
                    c.broadcast.factDeskColdAfterNights = -1;
                    c.broadcast.factDeskReopenSurvivors = true;
                    c.election.pollMargin = 7f; c.election.fraudRate = 0.12f;
                    c.regime.custodyMinDays = 3; c.regime.custodyMaxDays = 7;
                    c.warRoom.startFuel *= 0.75f;
                    break;
            }
        }

        /// <summary>Purpose: multiplier on Awareness growth for the difficulty (GDD §14.1).</summary>
        public float AwarenessGrowth => difficulty == Difficulty.Story ? 0.7f : difficulty >= Difficulty.Hardline ? 1.5f : 1f;

        private static VoterTypeProfile Profile(VoterType t, float peace, float jobs, float tradition, float reform, float fear, params Tone[] liked)
            => new VoterTypeProfile { type = t, values = new[] { peace, jobs, tradition, reform }, likedTones = liked, startFear = fear };

        private static DistrictSetup District(string name, int households, float lean, int actStart, string[] seats, float[] mix, string[] issues)
            => new DistrictSetup { name = name, households = households, startLean = lean, actStartDay = actStart, constituencies = seats, voterTypeMix = mix, localIssues = issues };
    }
}
