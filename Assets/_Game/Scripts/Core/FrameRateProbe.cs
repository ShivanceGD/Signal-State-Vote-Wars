using UnityEngine;

namespace SignalState.Core
{
    /// <summary>Purpose: technical risk test helper: measures average frame time after a warm-up and logs it (Production Roadmap P0: 600 lanterns at target frame rate).</summary>
    /// <remarks>Usage: in Test_LanternStress; enter Play Mode and read the "[Perf]" line in the Console. Editor numbers are pessimistic compared to a player build.</remarks>
    public class FrameRateProbe : MonoBehaviour
    {
        [SerializeField] private float warmupSeconds = 3f;
        [SerializeField] private float sampleSeconds = 8f;
        [SerializeField] private string label = "Lantern stress";

        private float _elapsed, _sampleTime;
        private int _frames;
        private float _worst;
        private bool _done;

        public bool Done => _done;
        public float AverageMs { get; private set; }
        public float WorstMs => _worst * 1000f;

        private void Update()
        {
            if (_done) return;
            _elapsed += Time.unscaledDeltaTime;
            if (_elapsed < warmupSeconds) return;
            _frames++;
            _sampleTime += Time.unscaledDeltaTime;
            _worst = Mathf.Max(_worst, Time.unscaledDeltaTime);
            if (_sampleTime < sampleSeconds) return;
            AverageMs = _sampleTime / _frames * 1000f;
            _done = true;
            Debug.Log($"[Perf] {label}: {1000f / AverageMs:0} fps average ({AverageMs:0.00} ms), worst frame {WorstMs:0.0} ms, {Screen.width}x{Screen.height}, in the Editor.");
        }
    }
}
