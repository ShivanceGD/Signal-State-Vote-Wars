using System.Collections.Generic;
using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Broadcast
{
    /// <summary>Purpose: the district's list of houses; answers "which households hear a broadcast from here, and how clearly".</summary>
    /// <remarks>Usage: filled by HouseholdAuthoring in the Editor (serialized list); one per district scene.</remarks>
    public class HouseRegistry : MonoBehaviour
    {
        [SerializeField] private List<HouseView> houses = new List<HouseView>();

        public IReadOnlyList<HouseView> Houses => houses;

        public void SetHouses(List<HouseView> list) => houses = list;

        /// <summary>Purpose: households within range, with Clarity falling off with distance (1 at the boat, 0 at the edge).</summary>
        public List<ReachEntry> Reach(Vector3 from, float range)
        {
            var list = new List<ReachEntry>();
            float r2 = range * range;
            foreach (var house in houses)
            {
                if (house == null) continue;
                float d2 = (house.transform.position - from).sqrMagnitude;
                if (d2 > r2) continue;
                list.Add(new ReachEntry(house.HouseholdId, 1f - d2 / r2));
            }
            return list;
        }
    }
}
