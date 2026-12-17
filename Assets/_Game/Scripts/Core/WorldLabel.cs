using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: marks a point in the world that the UI labels on screen: a seat (constituency) name with its current lean, or an influencer's flag house.</summary>
    /// <remarks>Usage: placed in district scenes by the scene builder (on each constituency anchor and influencer house). Registers itself with the <see cref="GameSession"/> so the UI scene can find it without Find calls.</remarks>
    public class WorldLabel : MonoBehaviour
    {
        public enum Kind { Seat, Influencer }

        [SerializeField] private GameSession session;
        [SerializeField] private Kind kind = Kind.Seat;
        [SerializeField] private string text = "";
        [Tooltip("Constituency index for seat labels (shows its average Support); −1 for none.")]
        [SerializeField] private int constituency = -1;
        [SerializeField] private float height = 14f;
        [Tooltip("Hide the label beyond this camera distance (metres).")]
        [SerializeField] private float maxDistance = 260f;

        public Kind LabelKind => kind;
        public string Text => text;
        public int Constituency => constituency;
        public float MaxDistance => maxDistance;
        public Vector3 Anchor => transform.position + Vector3.up * height;

        public void Configure(GameSession s, Kind k, string labelText, int constituencyIndex, float labelHeight)
        {
            session = s; kind = k; text = labelText; constituency = constituencyIndex; height = labelHeight;
        }

        private void OnEnable() { if (session != null) session.RegisterLabel(this); }
        private void OnDisable() { if (session != null) session.UnregisterLabel(this); }
    }
}
