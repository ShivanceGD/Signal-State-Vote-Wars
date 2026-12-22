using System.IO;
using SignalState.Broadcast;
using SignalState.Core;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

namespace SignalState.Editor
{
    /// <summary>Purpose: store-page media from the running game (in-game shots only: user decision 2026-12-19): stills at Epic's sizes, the title logo, and the district's look (hour, lanterns).</summary>
    /// <remarks>Usage: in Play Mode with a campaign running (Boot → Begin), call from an MCP execute_code block or a menu. Files go to <see cref="OutDir"/> (outside Assets/, never imported). Sizes: Docs/store/EPIC_STORE_KIT.md §3.
    /// Notes: holds the campaign clock while capturing so nothing saves; changes household Support in memory only (the run is thrown away). Lettering uses the project's TMP default font (LiberationSans, OFL).</remarks>
    public static class StoreMedia
    {
        public const string OutDir = "Marketing/EpicStore";
        public const int OverlayLayer = 31;
        private static readonly object HoldKey = new object();
        public static readonly Color Amber = new Color(0.94f, 0.71f, 0.27f);
        public static readonly Color Paper = new Color(0.93f, 0.89f, 0.82f);

        public static string FullPath(string file)
        {
            Directory.CreateDirectory(OutDir);
            return Path.GetFullPath(Path.Combine(OutDir, file));
        }

        private static CampaignRunner Runner => Object.FindFirstObjectByType<CampaignRunner>();

        /// <summary>Purpose: stop the clock (no dawn, no autosave) and light the world for an hour (22+ = night).</summary>
        public static void SetHour(float hour)
        {
            var r = Runner;
            if (r != null) { r.Hold(HoldKey); r.HourOverride = hour; }
            var light = Object.FindFirstObjectByType<TimeOfDayLighting>();
            if (light != null) light.Apply(hour);
        }

        public static void ReleaseClock()
        {
            var r = Runner;
            if (r != null) { r.Release(HoldKey); r.HourOverride = -1f; }
        }

        /// <summary>Purpose: make a share of the district support Wren (colour returns, porch lanterns light), chosen evenly by house id.</summary>
        /// <param name="share">0 = the grey start, 1 = every house won over.</param>
        /// <returns>How many houses now support Wren.</returns>
        public static int SetSupport(float share)
        {
            var r = Runner;
            if (r == null) return 0;
            var list = r.Campaign.State.households;
            int won = 0;
            foreach (var view in Object.FindObjectsByType<HouseView>(FindObjectsSortMode.None))
            {
                int id = view.HouseholdId;
                if (id < 0 || id >= list.Count) continue;
                var h = list[id];
                float rank = Frac(id * 0.6180339f + 0.13f); // golden-ratio spread: neighbours light at different times
                bool yes = rank < share;
                h.support = yes ? Mathf.Lerp(45f, 90f, Frac(id * 0.37f)) : Mathf.Lerp(-15f, 10f, Frac(id * 0.71f));
                h.fear = yes ? 10f : 40f;
                view.SetSaturationNow(HouseView.SaturationFor(h.support, h.fear));
                if (yes) won++;
            }
            return won;
        }

        private static float Frac(float x) => x - Mathf.Floor(x);

        /// <summary>Purpose: render the game camera from a viewpoint to a file at an exact size (2× supersampled), optionally with the title lettering.</summary>
        /// <param name="file">File name in <see cref="OutDir"/>; .jpg or .png.</param>
        /// <param name="title">Large title text, or null.</param>
        /// <param name="subtitle">Small line under the title, or null.</param>
        /// <returns>The full path written.</returns>
        public static string Still(string file, int width, int height, Vector3 position, Vector3 lookAt, float fov, string title = null, string subtitle = null, float titleScale = 1f)
        {
            var cam = Camera.main;
            using (new CameraOverride(cam, position, lookAt, fov))
            {
                GameObject overlay = title != null || subtitle != null ? Lettering(cam, width, height, title, subtitle, titleScale, true) : null;
                var tex = Render(cam, width, height, 2, false);
                if (overlay != null) Object.DestroyImmediate(overlay);
                return Save(tex, file);
            }
        }

        /// <summary>Purpose: the product logo: title lettering on a transparent background (Epic: 960×540 PNG).</summary>
        public static string Logo(string file = "logo_960x540.png", int width = 960, int height = 540)
        {
            var go = new GameObject("LogoCamera");
            var cam = go.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0f, 0f, 0f, 0f);
            cam.cullingMask = 1 << OverlayLayer;
            cam.orthographic = true;
            var data = go.AddComponent<UniversalAdditionalCameraData>();
            data.renderPostProcessing = false;
            var overlay = Lettering(cam, width, height, "SIGNAL STATE", "YOUR ONLY WEAPON IS YOUR VOICE", 1.25f, false);
            var tex = Render(cam, width, height, 2, true);
            Object.DestroyImmediate(overlay);
            Object.DestroyImmediate(go);
            return Save(tex, file);
        }

        /// <summary>Purpose: a canvas drawn by the given camera: title, subtitle and (for photos) a soft dark band behind them.</summary>
        public static GameObject Lettering(Camera cam, int width, int height, string title, string subtitle, float scale, bool band)
        {
            var root = new GameObject("StoreLettering");
            root.layer = OverlayLayer;
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = cam.orthographic ? 1f : cam.nearClipPlane + 0.1f;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(width, height);
            scaler.matchWidthOrHeight = width >= height ? 1f : 0f;
            float unit = Mathf.Min(width, height);
            if (band)
            {
                var img = Child<Image>(root, "Band");
                img.color = new Color(0.03f, 0.04f, 0.07f, 0.55f);
                Stretch(img.rectTransform, 0.5f, unit * 0.42f * scale, width);
            }
            if (title != null)
            {
                var t = Child<TextMeshProUGUI>(root, "Title");
                Style(t, title, unit * 0.15f * scale, Amber, FontStyles.Bold, unit * 0.012f);
                Stretch(t.rectTransform, 0.5f + 0.05f * (subtitle != null ? 1 : 0), unit * 0.2f * scale, width);
            }
            if (subtitle != null)
            {
                var s = Child<TextMeshProUGUI>(root, "Subtitle");
                Style(s, subtitle, unit * 0.045f * scale, Paper, FontStyles.Normal, unit * 0.01f);
                Stretch(s.rectTransform, title != null ? 0.5f - 0.11f * scale : 0.5f, unit * 0.08f * scale, width);
            }
            SetLayer(root, OverlayLayer);
            Canvas.ForceUpdateCanvases();
            foreach (var t in root.GetComponentsInChildren<TextMeshProUGUI>()) t.ForceMeshUpdate();
            return root;
        }

        private static T Child<T>(GameObject parent, string name) where T : Component
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent.transform, false);
            return go.AddComponent<T>();
        }

        public static void Style(TextMeshProUGUI t, string text, float size, Color colour, FontStyles style, float spacing)
        {
            t.font = TMP_Settings.defaultFontAsset;
            t.text = text;
            t.fontSize = size;
            t.color = colour;
            t.fontStyle = style;
            t.characterSpacing = spacing;
            t.alignment = TextAlignmentOptions.Center;
            t.textWrappingMode = TextWrappingModes.NoWrap;
            t.outlineWidth = 0.18f;
            t.outlineColor = new Color32(10, 12, 20, 255);
        }

        /// <summary>Purpose: a full-width strip centred at a height (0 = bottom, 1 = top).</summary>
        public static void Stretch(RectTransform rt, float centreY, float height, float width)
        {
            rt.anchorMin = new Vector2(0f, centreY); rt.anchorMax = new Vector2(1f, centreY);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(0f, height);
            rt.anchoredPosition = Vector2.zero;
        }

        private static void SetLayer(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform c in go.transform) SetLayer(c.gameObject, layer);
        }

        /// <summary>Purpose: render a camera to a texture of the exact size; <paramref name="supersample"/> renders larger and filters down.</summary>
        public static Texture2D Render(Camera cam, int width, int height, int supersample, bool alpha)
        {
            int w = width * supersample, h = height * supersample;
            var big = RenderTexture.GetTemporary(new RenderTextureDescriptor(w, h, RenderTextureFormat.ARGB32, 24) { msaaSamples = 4, sRGB = true });
            var old = cam.targetTexture;
            cam.targetTexture = big;
            int mask = cam.cullingMask;
            cam.cullingMask = mask | (1 << OverlayLayer);
            cam.Render();
            cam.cullingMask = mask;
            cam.targetTexture = old;
            var small = big;
            while (small.width > width)
            {
                var next = RenderTexture.GetTemporary(new RenderTextureDescriptor(Mathf.Max(width, small.width / 2), Mathf.Max(height, small.height / 2), RenderTextureFormat.ARGB32, 0) { sRGB = true });
                small.filterMode = FilterMode.Bilinear;
                Graphics.Blit(small, next);
                if (small != big) RenderTexture.ReleaseTemporary(small);
                small = next;
            }
            var tex = new Texture2D(width, height, alpha ? TextureFormat.RGBA32 : TextureFormat.RGB24, false);
            var prev = RenderTexture.active;
            RenderTexture.active = small;
            tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            if (small != big) RenderTexture.ReleaseTemporary(small);
            RenderTexture.ReleaseTemporary(big);
            return tex;
        }

        private static string Save(Texture2D tex, string file)
        {
            string path = FullPath(file);
            byte[] bytes = file.EndsWith(".png") ? tex.EncodeToPNG() : tex.EncodeToJPG(92);
            File.WriteAllBytes(path, bytes);
            Object.DestroyImmediate(tex);
            return path + " (" + (bytes.Length / 1024) + " KB)";
        }

        /// <summary>Purpose: take the main camera for a shot and give it back afterwards (Cinemachine brain off meanwhile).</summary>
        public sealed class CameraOverride : System.IDisposable
        {
            private readonly Camera _cam;
            private readonly CinemachineBrain _brain;
            private readonly bool _brainOn;
            private readonly Vector3 _pos;
            private readonly Quaternion _rot;
            private readonly float _fov, _far;

            public CameraOverride(Camera cam, Vector3 position, Vector3 lookAt, float fov)
            {
                _cam = cam;
                _brain = cam.GetComponent<CinemachineBrain>();
                _brainOn = _brain != null && _brain.enabled;
                if (_brain != null) _brain.enabled = false;
                _pos = cam.transform.position; _rot = cam.transform.rotation; _fov = cam.fieldOfView; _far = cam.farClipPlane;
                cam.farClipPlane = Mathf.Max(_far, 700f); // wide store shots see the whole district
                Place(position, lookAt, fov);
            }

            public void Place(Vector3 position, Vector3 lookAt, float fov)
            {
                _cam.transform.SetPositionAndRotation(position, Quaternion.LookRotation(lookAt - position, Vector3.up));
                _cam.fieldOfView = fov;
            }

            public void Dispose()
            {
                _cam.transform.SetPositionAndRotation(_pos, _rot);
                _cam.fieldOfView = _fov;
                _cam.farClipPlane = _far;
                if (_brain != null) _brain.enabled = _brainOn;
            }
        }
    }
}
