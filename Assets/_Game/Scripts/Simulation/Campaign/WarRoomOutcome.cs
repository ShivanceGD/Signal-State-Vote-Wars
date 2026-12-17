namespace SignalState.Simulation
{
    /// <summary>Purpose: the result of a War Room order.</summary>
    public class WarRoomOutcome
    {
        public bool success;
        public string message = "";
        /// <summary>Canvass result, otherwise null.</summary>
        public PollRow poll;
    }
}
