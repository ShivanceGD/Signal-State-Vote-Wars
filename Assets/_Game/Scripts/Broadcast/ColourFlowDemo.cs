using UnityEngine;

namespace SignalState.Broadcast
{
    /// <summary>Purpose: style-test helper: loops one house's colour from grey to full and back so the colour-flow animation can be judged (Art Bible §15).</summary>
    public class ColourFlowDemo : MonoBehaviour
    {
        [SerializeField] private HouseView house;
        [SerializeField] private float period = 6f;

        private void Update()
        {
            if (house == null) return;
            house.SetTargetSaturation(Mathf.PingPong(Time.time / period * 2f, 1f) > 0.5f ? 1f : 0.15f);
        }
    }
}
