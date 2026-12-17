namespace SignalState.Simulation
{
    /// <summary>Purpose: one crew assignment on the War Room board (GDD §9.2).</summary>
    public class WarRoomOrder
    {
        public WarRoomActionKind kind;
        public int constituency = -1;
        public int district = -1;
        public int influencer = -1;
        /// <summary>For Investigate: an aired claim id, or −1 to turn a Rumour card in hand into a Fact.</summary>
        public int claim = -1;
    }
}
