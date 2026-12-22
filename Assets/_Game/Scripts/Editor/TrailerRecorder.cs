using System;
using System.Collections.Generic;
using SignalState.Core;
using TMPro;
using Unity.Collections;
using UnityEditor;
using UnityEditor.Media;
using UnityEngine;
using UnityEngine.UI;

namespace SignalState.Editor
{
    /// <summary>Purpose: records a trailer from the running game, shot by shot, to an MP4 at Epic's carousel spec (1920×1080, 30 fps, H.264 + AAC stereo 48 kHz).</summary>
    /// <remarks>Usage: in Play Mode with a campaign running, call <see cref="Start"/> with a shot list and a music clip; poll <see cref="Status"/>. Game time runs at a fixed 1/30 s per frame (<c>Time.captureFramerate</c>), so the result never drops frames however slow the capture is.
    /// Notes: the music clip must be imported "Decompress On Load" to read its samples (<see cref="PrepareMusic"/>, Edit Mode). The clock is held and the camera taken over until the recording ends.</remarks>
    public static class TrailerRecorder
    {
        /// <summary>One shot: a camera move over <see cref="seconds"/>, with the world's hour and support, an optional boat move and an optional caption or title card.</summary>
        [Serializable]
        public class Shot
        {
            public float seconds = 4f;
            public Vector3 camFrom, camTo, lookFrom, lookTo;
            public float fov = 45f;
            public float hour = 12f;
            public float supportFrom = -1f, supportTo = -1f; // -1 = leave as is
            public bool moveBoat;
            public Vector3 boatFrom, boatTo;
            public string caption;          // lower-third line
            public string title, subtitle;  // full title card (black background)
            public bool black;              // black card (fades in/out over the first/last half second)
        }

        private const int Width = 1920, Height = 1080, Fps = 30, Rate = 48000;
        private static List<Shot> _shots;
        private static MediaEncoder _encoder;
        private static float[] _music;
        private static int _musicChannels, _musicRate;
        private static int _frame, _total, _lastGameFrame;
        private static Texture2D _frameTex;
        private static RenderTexture _rt;
        private static StoreMedia.CameraOverride _camera;
        private static GameObject _overlay;
        private static Image _blackImg;
        private static TextMeshProUGUI _caption, _title, _subtitle;
        private static Rigidbody _boatBody;
        private static Transform _boat;
        private static string _path;

        public static string Status { get; private set; } = "idle";

        /// <summary>Purpose: let the trailer read the music clip's samples (Edit Mode; reimports the clip).</summary>
        public static string PrepareMusic(string assetPath)
        {
            var imp = AssetImporter.GetAtPath(assetPath) as AudioImporter;
            if (imp == null) return "not an audio file: " + assetPath;
            var s = imp.defaultSampleSettings;
            if (s.loadType == AudioClipLoadType.DecompressOnLoad) return "ready";
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            imp.defaultSampleSettings = s;
            imp.SaveAndReimport();
            return "reimported for capture (Link Audio restores streaming)";
        }

        public static string Start(Shot[] shots, string musicAssetPath, string file = "trailer_v1.mp4")
        {
            if (!Application.isPlaying) return "Enter Play Mode first.";
            if (_encoder != null) return "Already recording: " + Status;
            _shots = new List<Shot>(shots);
            _total = 0;
            foreach (var s in _shots) _total += Mathf.RoundToInt(s.seconds * Fps);
            _frame = 0;

            _music = null;
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(musicAssetPath);
            if (clip != null && clip.LoadAudioData() && clip.loadType == AudioClipLoadType.DecompressOnLoad)
            {
                _music = new float[clip.samples * clip.channels];
                if (!clip.GetData(_music, 0)) _music = null;
                _musicChannels = clip.channels; _musicRate = clip.frequency;
            }

            _path = StoreMedia.FullPath(file);
            var video = new VideoTrackAttributes { frameRate = new MediaRational(Fps), width = Width, height = Height, includeAlpha = false, bitRateMode = VideoBitrateMode.High };
            var audio = new AudioTrackAttributes { sampleRate = new MediaRational(Rate), channelCount = 2, language = "en" };
            _encoder = new MediaEncoder(_path, video, audio);
            _frameTex = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
            _rt = new RenderTexture(new RenderTextureDescriptor(Width, Height, RenderTextureFormat.ARGB32, 24) { msaaSamples = 4, sRGB = true });

            var cam = Camera.main;
            _camera = new StoreMedia.CameraOverride(cam, _shots[0].camFrom, _shots[0].lookFrom, _shots[0].fov);
            BuildOverlay(cam);
            var boat = UnityEngine.Object.FindFirstObjectByType<SignalState.Boat.LanternBoatController>();
            if (boat != null) { _boat = boat.transform; _boatBody = boat.GetComponent<Rigidbody>(); }
            if (_boatBody != null) _boatBody.isKinematic = true;

            Time.captureFramerate = Fps;
            _lastGameFrame = -1;
            EditorApplication.update += Tick;
            EditorApplication.playModeStateChanged += OnPlayMode;
            Status = $"recording 0/{_total}" + (_music == null ? " (no music: clip not readable)" : "");
            return Status;
        }

        private static void BuildOverlay(Camera cam)
        {
            _overlay = new GameObject("TrailerOverlay");
            var canvas = _overlay.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = cam.nearClipPlane + 0.1f;
            var scaler = _overlay.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(Width, Height);
            scaler.matchWidthOrHeight = 1f;

            _blackImg = NewChild<Image>("Black");
            _blackImg.color = Color.black;
            var br = _blackImg.rectTransform; br.anchorMin = Vector2.zero; br.anchorMax = Vector2.one; br.sizeDelta = Vector2.zero;
            _title = NewChild<TextMeshProUGUI>("Title");
            StoreMedia.Style(_title, "", 150f, StoreMedia.Amber, FontStyles.Bold, 12f);
            StoreMedia.Stretch(_title.rectTransform, 0.55f, 220f, Width);
            _subtitle = NewChild<TextMeshProUGUI>("Subtitle");
            StoreMedia.Style(_subtitle, "", 46f, StoreMedia.Paper, FontStyles.Normal, 10f);
            StoreMedia.Stretch(_subtitle.rectTransform, 0.4f, 90f, Width);
            _caption = NewChild<TextMeshProUGUI>("Caption");
            StoreMedia.Style(_caption, "", 52f, StoreMedia.Paper, FontStyles.Normal, 4f);
            StoreMedia.Stretch(_caption.rectTransform, 0.12f, 90f, Width);
            foreach (var t in _overlay.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = StoreMedia.OverlayLayer;
        }

        private static T NewChild<T>(string name) where T : Component
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(_overlay.transform, false);
            return go.AddComponent<T>();
        }

        private static void Tick()
        {
            if (_encoder == null) return;
            if (Time.frameCount == _lastGameFrame) return; // one capture per game frame
            _lastGameFrame = Time.frameCount;

            // Which shot, and how far through it.
            int f = _frame, i = 0, start = 0;
            for (; i < _shots.Count; i++)
            {
                int n = Mathf.RoundToInt(_shots[i].seconds * Fps);
                if (f < start + n) break;
                start += n;
            }
            if (i >= _shots.Count) { Finish("done"); return; }
            var s = _shots[i];
            int len = Mathf.Max(1, Mathf.RoundToInt(s.seconds * Fps));
            float t = (f - start) / (float)len;
            float e = t * t * (3f - 2f * t);
            float sec = (f - start) / (float)Fps;

            StoreMedia.SetHour(s.hour);
            if (s.supportFrom >= 0f) StoreMedia.SetSupport(Mathf.Lerp(s.supportFrom, s.supportTo, e));
            if (s.moveBoat && _boat != null)
            {
                var p = Vector3.Lerp(s.boatFrom, s.boatTo, t);
                var dir = s.boatTo - s.boatFrom; dir.y = 0f;
                _boat.SetPositionAndRotation(new Vector3(p.x, _boat.position.y, p.z), dir.sqrMagnitude > 0.01f ? Quaternion.LookRotation(dir) : _boat.rotation);
            }
            _camera.Place(Vector3.Lerp(s.camFrom, s.camTo, e), Vector3.Lerp(s.lookFrom, s.lookTo, e), s.fov);

            // Fades: half a second in and out on every shot, from black.
            float fade = Mathf.Clamp01(Mathf.Min(sec / 0.5f, (s.seconds - sec) / 0.5f));
            bool card = s.black || s.title != null;
            _blackImg.color = new Color(0f, 0f, 0f, card ? 1f : (i == 0 || i == _shots.Count - 1 ? 1f - fade : 0f));
            float textA = Mathf.Clamp01(Mathf.Min((sec - 0.3f) / 0.6f, (s.seconds - sec) / 0.5f));
            _title.text = s.title ?? ""; _title.alpha = textA;
            _subtitle.text = s.subtitle ?? ""; _subtitle.alpha = textA;
            _caption.text = s.caption ?? ""; _caption.alpha = textA;
            Canvas.ForceUpdateCanvases();

            var cam = Camera.main;
            var old = cam.targetTexture;
            int mask = cam.cullingMask;
            cam.cullingMask = mask | (1 << StoreMedia.OverlayLayer);
            cam.targetTexture = _rt;
            cam.Render();
            cam.targetTexture = old;
            cam.cullingMask = mask;
            var prev = RenderTexture.active;
            RenderTexture.active = _rt;
            _frameTex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
            _frameTex.Apply();
            RenderTexture.active = prev;
            _encoder.AddFrame(_frameTex);
            AddAudio(f);

            _frame++;
            Status = $"recording {_frame}/{_total}";
            if (_frame >= _total) Finish("done");
        }

        /// <summary>Purpose: the music for one video frame, resampled to 48 kHz stereo, faded in over 1 s and out over 2 s.</summary>
        private static void AddAudio(int frame)
        {
            const int per = Rate / Fps;
            using (var samples = new NativeArray<float>(per * 2, Allocator.Temp))
            {
                var buf = samples;
                if (_music != null)
                {
                    int frames = _music.Length / _musicChannels;
                    for (int k = 0; k < per; k++)
                    {
                        double time = (frame * per + k) / (double)Rate;
                        double src = time * _musicRate;
                        int a = (int)src; float w = (float)(src - a);
                        float gain = Mathf.Clamp01((float)time / 1f) * Mathf.Clamp01((float)(_total / (double)Fps - time) / 2f);
                        for (int c = 0; c < 2; c++)
                        {
                            int ch = Mathf.Min(c, _musicChannels - 1);
                            float s0 = a < frames ? _music[a * _musicChannels + ch] : 0f;
                            float s1 = a + 1 < frames ? _music[(a + 1) * _musicChannels + ch] : 0f;
                            buf[k * 2 + c] = (s0 + (s1 - s0) * w) * gain * 0.9f;
                        }
                    }
                }
                _encoder.AddSamples(buf);
            }
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (change == PlayModeStateChange.ExitingPlayMode && _encoder != null) Finish("stopped early (Play Mode ended)");
        }

        private static void Finish(string how)
        {
            EditorApplication.update -= Tick;
            EditorApplication.playModeStateChanged -= OnPlayMode;
            _encoder?.Dispose(); _encoder = null;
            Time.captureFramerate = 0;
            _camera?.Dispose(); _camera = null;
            if (_overlay != null) UnityEngine.Object.DestroyImmediate(_overlay);
            if (_boatBody != null) _boatBody.isKinematic = false;
            if (_rt != null) { _rt.Release(); UnityEngine.Object.DestroyImmediate(_rt); }
            if (_frameTex != null) UnityEngine.Object.DestroyImmediate(_frameTex);
            StoreMedia.ReleaseClock();
            Status = $"{how}: {_frame} frames → {_path}";
            Debug.Log("[Trailer] " + Status);
        }
    }
}
