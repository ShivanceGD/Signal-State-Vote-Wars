using SignalState.Simulation;
using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: the tuning source for the simulation: a ScriptableObject wrapping <see cref="SimConfig"/>.</summary>
    /// <remarks>Usage: one asset per difficulty in Assets/_Game/Data/Config/; CampaignRunner reads it. Edit numbers here (after the GDD), never in code.
    /// Notes: <see cref="Reset"/> fills the GDD defaults when the asset is created.</remarks>
    [CreateAssetMenu(menuName = "Signal State/Sim Config", fileName = "SimConfig_Campaign")]
    public class SimConfigAsset : ScriptableObject
    {
        [SerializeField] private SimConfig config = SimConfig.CreateDefault();

        public SimConfig Config => config;

        /// <summary>Purpose: a deep copy, so a running campaign can't change the asset on disk.</summary>
        public SimConfig CreateRuntimeCopy() => JsonUtility.FromJson<SimConfig>(JsonUtility.ToJson(config));

        /// <summary>Purpose: fill the GDD defaults for a difficulty (used by the editor when creating assets).</summary>
        public void ResetTo(Difficulty difficulty) => config = SimConfig.CreateDefault(difficulty);

        private void Reset() => config = SimConfig.CreateDefault();
    }
}
