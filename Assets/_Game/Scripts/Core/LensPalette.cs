using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: the two-ended colour pairs used by the opinion lens, per colour-blind mode (GDD §15). Never red against green.</summary>
    public static class LensPalette
    {
        /// <summary>(for, against) colours: Support for/against Lantern Radio, registered/unregistered.</summary>
        public static (Color positive, Color negative) Pair(ColourBlindMode mode)
        {
            switch (mode)
            {
                case ColourBlindMode.Tritanopia: return (new Color(0.86f, 0.24f, 0.32f), new Color(0.10f, 0.58f, 0.60f));
                case ColourBlindMode.Off: return (new Color(1f, 0.65f, 0.1f), new Color(0.35f, 0.45f, 0.6f));
                default: return (new Color(0.95f, 0.6f, 0.05f), new Color(0.2f, 0.42f, 0.9f)); // protan / deutan: orange against blue
            }
        }
    }
}
