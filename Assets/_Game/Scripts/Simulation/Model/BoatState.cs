using System;
using System.Collections.Generic;

namespace SignalState.Simulation
{
    /// <summary>Purpose: the Lantern's refit stage, module levels, gadgets and crew (GDD §7.1a, §7.5–7.7).</summary>
    /// <remarks>Notes: part of <see cref="CampaignState"/> (saved). Arrays are indexed by <see cref="BoatModule"/> and <see cref="Gadget"/>. Change it through <see cref="Campaign"/>.</remarks>
    [Serializable]
    public class BoatState
    {
        /// <summary>0 = the Marigold (Prologue), 1 = Refit I (the Lantern), 2 = Dockyard Refit, 3 = Last Transmitter.</summary>
        public int refit;
        public int[] moduleLevels = new int[9];
        public bool[] gadgetUnlocked = new bool[6];
        public int[] gadgetUsesLeft = new int[6];
        /// <summary>Companions who have joined (whether or not they are aboard).</summary>
        public List<CrewMember> joined = new List<CrewMember>();
        /// <summary>Companions at a station on the boat (at most two, GDD §7.1a).</summary>
        public List<CrewMember> aboard = new List<CrewMember>();
    }
}
