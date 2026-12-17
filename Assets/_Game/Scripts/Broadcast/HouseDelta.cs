namespace SignalState.Broadcast
{
    /// <summary>Purpose: how much one house's Support changed in a broadcast (for the floating numbers).</summary>
    public struct HouseDelta
    {
        public HouseView house;
        public float delta;

        public HouseDelta(HouseView house, float delta) { this.house = house; this.delta = delta; }
    }
}
