using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: marks a district scene: which simulation district it is, and where the safehouse is.</summary>
    /// <remarks>Usage: one on the root of each District_* scene. Read by the boat (respawn), patrols and the broadcast station.</remarks>
    public class DistrictInfo : MonoBehaviour
    {
        [SerializeField] private int districtIndex;
        [SerializeField] private Transform safehouse;

        public int DistrictIndex => districtIndex;
        public Transform Safehouse => safehouse;
    }
}
