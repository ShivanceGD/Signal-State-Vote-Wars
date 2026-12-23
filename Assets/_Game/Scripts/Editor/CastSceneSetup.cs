using SignalState.Core;
using SignalState.Narrative;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: puts the named people of Act I into the saved scenes: each influencer of Fisher's Reach outside their flag house, Amos by the map table in the lighthouse, and the live seat flags on that table (GDD §9.1).</summary>
    /// <remarks>Usage: the scene builders call <see cref="District"/> and <see cref="Lighthouse"/>; Tools > Signal State > Set Up Cast and War Room Table runs both on the saved scenes.
    /// Notes: safe to repeat: figures and flags are found by name and replaced. Figures are instances of the Cast_ prefabs (<see cref="FishersReachArt.BuildCastPrefabs"/>), so they stay linked.</remarks>
    public static class CastSceneSetup
    {
        private const string Scenes = "Assets/_Game/Scenes";

        [MenuItem("Tools/Signal State/Set Up Cast and War Room Table")]
        public static void RunOnSavedScenes()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            FishersReachArt.BuildCastPrefabs();
            var scene = EditorSceneManager.OpenScene($"{Scenes}/Int_Lighthouse.unity", OpenSceneMode.Single);
            Lighthouse();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            scene = EditorSceneManager.OpenScene($"{Scenes}/District_FishersReach.unity", OpenSceneMode.Single);
            District();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        /// <summary>Purpose: stand each influencer beside their own door, on the side away from the flag, facing the channel the boat comes from.</summary>
        public static void District()
        {
            Physics.SyncTransforms();
            int placed = 0;
            foreach (var label in Object.FindObjectsByType<WorldLabel>(FindObjectsSortMode.None))
            {
                int at = label.name.IndexOf("_Influencer_", System.StringComparison.Ordinal);
                if (at < 0) continue;
                string who = label.name.Substring(at + "_Influencer_".Length);
                if (System.Array.IndexOf(ArtKit.CastNames, who) < 0) continue;
                var house = label.transform;
                var old = house.parent != null ? house.parent.Find("Cast_" + who) : null;
                if (old != null) Object.DestroyImmediate(old.gameObject);
                Vector3 p = house.TransformPoint(new Vector3(2.4f, 0f, 4.4f));
                // Stand on the ground under that point: the first hit below that is not the house itself.
                foreach (var hit in Physics.RaycastAll(p + Vector3.up * 30f, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore))
                    if (!hit.transform.IsChildOf(house)) { p.y = hit.point.y; break; }
                FishersReachArt.Place("Cast_" + who, house.parent, p, house.rotation);
                placed++;
            }
            Debug.Log($"[Cast] {placed} influencers placed");
        }

        /// <summary>Purpose: Amos by the map table, and the seat flags on the chart with the <see cref="WarRoomTable"/> that colours them.</summary>
        public static void Lighthouse()
        {
            var room = GameObject.Find("Int_Lighthouse");
            var table = room != null ? room.transform.Find("MapTable") : null;
            if (table == null) { Debug.LogError("[Cast] The open scene is not the lighthouse interior"); return; }
            var session = AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath);
            var chart = room.transform.Find("Chart");
            if (chart != null) chart.GetComponent<MeshFilter>().sharedMesh = InteriorArt.Chart();

            var old = room.transform.Find("Cast_Amos");
            if (old != null) Object.DestroyImmediate(old.gameObject);
            var amos = FishersReachArt.Place("Cast_Amos", room.transform, Vector3.zero, Quaternion.identity);
            amos.transform.localPosition = new Vector3(1.1f, 0f, 1.45f);
            amos.transform.localRotation = Quaternion.Euler(0f, 215f, 0f);

            var flagMesh = InteriorArt.SeatFlag();
            var kit = FishersReachArt.M("Kit");
            var flags = new Renderer[4];
            var seats = new int[4];
            for (int i = 0; i < 4; i++)
            {
                var was = room.transform.Find("SeatFlag_" + i);
                if (was != null) Object.DestroyImmediate(was.gameObject);
                var flag = InteriorArt.Place("SeatFlag_" + i, room.transform, flagMesh, kit, table.localPosition + InteriorArt.ChartSeat(i) + Vector3.up * 0.865f, 20f + i * 35f, false);
                flags[i] = flag.GetComponent<Renderer>();
                seats[i] = i;                                  // Fisher's Reach is district 0: its seats are ids 0..3
            }
            var behaviour = table.GetComponent<WarRoomTable>();
            if (behaviour == null) behaviour = table.gameObject.AddComponent<WarRoomTable>();
            behaviour.Configure(session, flags, seats);
            EditorUtility.SetDirty(behaviour);
        }
    }
}
