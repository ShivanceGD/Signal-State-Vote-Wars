using System;
using Unity.Cinemachine;
using UnityEngine;

namespace SignalState.Narrative
{
    /// <summary>Purpose: the camera spots of an interior scene (Int_Lighthouse, Int_InterrogationRoom, Int_Archive, Int_Landmarks), by the names the story uses in <c>#scene:</c> tags.</summary>
    /// <remarks>Usage: one per interior scene, placed by the scene builder. <see cref="InteriorDirector"/> raises a spot's camera priority to show it.</remarks>
    public class InteriorSet : MonoBehaviour
    {
        [Serializable]
        public struct Spot { public string id; public CinemachineCamera camera; }

        [SerializeField] private Spot[] spots = Array.Empty<Spot>();

        public void Configure(Spot[] s) => spots = s;

        /// <summary>Purpose: show one spot (or none with an empty id).</summary>
        /// <returns>True if this interior has that spot.</returns>
        public bool Show(string id)
        {
            bool found = false;
            foreach (var s in spots)
            {
                if (s.camera == null) continue;
                bool on = s.id == id;
                s.camera.Priority = on ? 50 : 0;
                found |= on;
            }
            return found;
        }
    }
}
