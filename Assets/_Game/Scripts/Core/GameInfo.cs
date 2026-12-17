using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: one place for the game's version and build label (title screen, crash reports, save files).</summary>
    /// <remarks>Usage: read <see cref="VersionLabel"/>; the version itself is set in Player Settings (roadmap: 0.0.x during Phase F).</remarks>
    public static class GameInfo
    {
        /// <summary>Purpose: the version string from Player Settings, e.g. "0.0.1".</summary>
        public static string Version => Application.version;

        /// <summary>Purpose: the version plus "dev" in development builds and the Editor, e.g. "0.0.1-dev".</summary>
        public static string VersionLabel => Debug.isDebugBuild ? Version + "-dev" : Version;
    }
}
