using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: what patrols need to know about the thing they hunt (the Lantern), without depending on the boat code.</summary>
    public interface IStealthTarget
    {
        Vector3 Position { get; }
        /// <summary>How far away the target can be heard (engine noise ring).</summary>
        float NoiseRadius { get; }
        /// <summary>Multiplier on how far away it can be seen (1 normal; lower in fog or running dark).</summary>
        float Visibility { get; }
    }
}
