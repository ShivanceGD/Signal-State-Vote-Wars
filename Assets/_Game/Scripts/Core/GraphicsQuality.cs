namespace SignalState.Core
{
    /// <summary>Purpose: the player's graphics tier (GDD §19.4): Low is the Minimum-spec target, High the Recommended one.</summary>
    /// <remarks>Usage: stored in <see cref="GameSettings.graphics"/>. Each value maps to a Unity quality level of the name in <see cref="GraphicsQualityLevels"/>.</remarks>
    public enum GraphicsQuality { Low = 0, Medium = 1, High = 2 }

    /// <summary>Purpose: the Unity quality level (Project Settings > Quality) behind each <see cref="GraphicsQuality"/>.</summary>
    /// <remarks>Notes: the levels and their render pipeline assets are made by Tools > Signal State > Art > Set Up Quality Tiers. High is the level named "PC".</remarks>
    public static class GraphicsQualityLevels
    {
        public static readonly string[] Names = { "Low", "Medium", "PC" };

        private static readonly float[] RenderScales = { 0.8f, 1f, 1f };
        private static readonly AntiAliasingMode[] AntiAliasing = { AntiAliasingMode.FXAA, AntiAliasingMode.SMAA, AntiAliasingMode.SMAA };
        private static readonly float[] ShadowShares = { 0f, 0.5f, 0.75f, 1f };

        /// <summary>Purpose: write the preset's own values into the detail rows (render scale, anti-aliasing, shadows) of <paramref name="settings"/> (GDD §18.3).</summary>
        public static void ApplyPreset(GameSettings settings)
        {
            int tier = (int)settings.graphics;
            settings.renderScale = RenderScales[tier];
            settings.antiAliasing = AntiAliasing[tier];
            settings.shadows = ShadowLevel.Full;
        }

        /// <returns>The share (0..1) of the preset's shadow distance that <paramref name="level"/> draws.</returns>
        public static float ShadowShare(ShadowLevel level) => ShadowShares[(int)level];

        /// <returns>The index of the tier's quality level, or -1 if the project has no level of that name.</returns>
        public static int IndexOf(GraphicsQuality tier)
        {
            string wanted = Names[(int)tier];
            var names = UnityEngine.QualitySettings.names;
            for (int i = 0; i < names.Length; i++) if (names[i] == wanted) return i;
            return -1;
        }
    }
}
