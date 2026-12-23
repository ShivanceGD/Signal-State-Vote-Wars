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
        /// <summary>True on the day of an interrogation, until a recovery scene or the night (GDD §6.2).</summary>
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

        /// <summary>Hour of the day when the game was saved part-way through a day, or −1 for a dawn save (the day starts at its normal hour).</summary>
        public float clockHour = -1f;
        /// <summary>True when <see cref="boatX"/>, <see cref="boatZ"/> and <see cref="boatHeading"/> hold where the Lantern was at a mid-day save.</summary>
        public bool hasBoatPose;
        public float boatX;
        public float boatZ;
        /// <summary>Compass heading in degrees (rotation about the vertical axis).</summary>
        public float boatHeading;

        public CampaignResources resources = new CampaignResources();
        public BoatState boat = new BoatState();
        /// <summary>Ink story state (JSON), saved with the campaign.</summary>
        public string storyState = "";
        /// <summary>The story scene (Ink knot) that was open when the game was saved, or "" when none was.</summary>
        public string storyKnot = "";
        /// <summary>The event that scene was waiting for (a sailing objective), or "" if it was showing dialogue.</summary>
        public string storyWaitFor = "";
        /// <summary>Scenes queued behind the open one at the save.</summary>
        public List<string> storyQueue = new List<string>();
        /// <summary>Presentation tags still in force in the open scene ("key:value": fog, sail, scene, duel), replayed on load.</summary>
        public List<string> storyTags = new List<string>();
        /// <summary>The line that was on screen when the game was saved (raw Ink text) and its tags, so a continued tape shows it again instead of skipping to the next.</summary>
        public string storyLine = "";
        public List<string> storyLineTags = new List<string>();
        /// <summary>HUD objective line set by the story.</summary>
        public string objective = "";
        /// <summary>Extra War Room actions tonight (e.g. a note smuggled out of custody, GDD §10.6).</summary>
        public int extraApTonight;
        /// <summary>Days left "wanted" after escaping custody (GDD §10.6).</summary>
        public int wantedDays;
        public List<District> districts = new List<District>();
        public List<Constituency> constituencies = new List<Constituency>();
        public List<Household> households = new List<Household>();
        public List<Influencer> influencers = new List<Influencer>();
        public List<LocalIssue> localIssues = new List<LocalIssue>();
        public List<AiredClaim> claims = new List<AiredClaim>();
        public List<RumourWave> rumours = new List<RumourWave>();
        public List<Quote> quotes = new List<Quote>();
        /// <summary>Ids of salvage already picked up (authored pickups stay gone after a load).</summary>
        public List<string> salvageTaken = new List<string>();
        /// <summary>The last Sunday newspaper poll Wren has read (GDD §9.3), or null before the first; the War Room table shows it.</summary>
        public List<PollRow> lastNewspaper;

        /// <summary>Messages for today's telegrams and newspaper; cleared at dawn.</summary>
        public List<string> log = new List<string>();
        public int nextClaimId;
        public int nextQuoteId;
    }
}
