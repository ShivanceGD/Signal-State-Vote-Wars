using System;
using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: everything that changes during a campaign, in one serializable object (the save file content).</summary>
    /// <remarks>Usage: created by <see cref="IslandGenerator"/>; changed only through <see cref="Campaign"/> and its systems.
    /// Notes: public fields so JsonUtility can save it; bump <see cref="CurrentVersion"/> when the layout changes.</remarks>
    [Serializable]
    public class CampaignState
    {
        public const int CurrentVersion = 1;
        public int version = CurrentVersion;
        public long seed;
        /// <summary>SimRandom state (stored as long because JsonUtility is safest with signed types).</summary>
        public long rngState;
        public int day;
        public int electionDay = 60;
        public bool electionHeld;

        public float voice = 100f;
        public float integrity = 70f;
        public float awareness;
        public bool shaken;
        public int custodyDaysLeft;
        public int captures;
        public bool lenaInCrew;
        public int lastBroadcastDay = -100;
        public int broadcastsToday;
        public int daysLostToGambits;
        public int apUsedTonight;
        /// <summary>A rally or leaflets were ordered tonight (the day is not "quiet" for Awareness).</summary>
        public bool loudNight;
        public bool sleepingAboard;

        public CampaignResources resources = new CampaignResources();
        public List<District> districts = new List<District>();
        public List<Constituency> constituencies = new List<Constituency>();
        public List<Household> households = new List<Household>();
        public List<Influencer> influencers = new List<Influencer>();
        public List<LocalIssue> localIssues = new List<LocalIssue>();
        public List<AiredClaim> claims = new List<AiredClaim>();
        public List<RumourWave> rumours = new List<RumourWave>();
        public List<Quote> quotes = new List<Quote>();
        /// <summary>Messages for today's telegrams and newspaper; cleared at dawn.</summary>
        public List<string> log = new List<string>();
        public int nextClaimId;
        public int nextQuoteId;
    }
}
