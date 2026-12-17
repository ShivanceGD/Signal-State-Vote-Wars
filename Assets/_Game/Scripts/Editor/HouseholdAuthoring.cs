using System.Collections.Generic;
using System.Text;
using SignalState.Broadcast;
using SignalState.Core;
using SignalState.Simulation;
using UnityEditor;
using UnityEngine;

namespace SignalState.Editor
{
    /// <summary>Purpose: Edit Mode tool that places a district's households as house prefabs, links each to its simulation household, and validates the result (Production Roadmap P0 "HouseholdAuthoring").</summary>
    /// <remarks>Usage: the district root needs DistrictInfo, HouseRegistry and a child "ConstituencyAnchors" with one child per constituency (in simulation order). Menu: Tools > Signal State > Households.
    /// Notes: houses stay prefab instances and can be moved by hand afterwards; re-running replaces the "Households" group. Day 1 colours come from the same seed the runner uses.</remarks>
    public static class HouseholdAuthoring
    {
        public const string HousePrefabPath = "Assets/_Game/Prefabs/House_Greybox.prefab";
        public const string SessionPath = "Assets/_Game/Data/GameSession.asset";
        public const ulong DefaultSeed = 1948;

        private static readonly Color[] TypeColours =
        {
            new Color(0.25f, 0.55f, 0.75f), // Fishermen: harbour blue
            new Color(0.75f, 0.35f, 0.25f), // Dockworkers: brick
            new Color(0.85f, 0.7f, 0.3f),   // Farmers: straw
            new Color(0.4f, 0.55f, 0.35f),  // Veterans: moss
            new Color(0.85f, 0.45f, 0.55f), // Students: rose
            new Color(0.6f, 0.55f, 0.75f),  // Civil servants: lilac
        };

        [MenuItem("Tools/Signal State/Households/Place Houses In Open District")]
        public static void PlaceInOpenScene()
        {
            var district = Object.FindFirstObjectByType<DistrictInfo>();
            if (district == null) { Debug.LogError("[Households] No DistrictInfo in the open scene."); return; }
            var houses = Place(district, DefaultSeed, 10f, 40f);
            Debug.Log($"[Households] Placed {houses.Count} houses in {district.name}.");
            Validate(district);
        }

        [MenuItem("Tools/Signal State/Households/Validate Open District")]
        public static void ValidateOpenScene()
        {
            var district = Object.FindFirstObjectByType<DistrictInfo>();
            if (district != null) Validate(district);
        }

        /// <summary>Purpose: place one house per household around the constituency anchors (golden-angle spiral between two radii).</summary>
        public static List<HouseView> Place(DistrictInfo district, ulong seed, float innerRadius, float outerRadius)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HousePrefabPath);
            var session = AssetDatabase.LoadAssetAtPath<GameSession>(SessionPath);
            var registry = district.GetComponent<HouseRegistry>();
            var anchors = district.transform.Find("ConstituencyAnchors");
            var state = IslandGenerator.Create(SimConfig.CreateDefault(), seed);
            var dist = state.districts[district.DistrictIndex];

            var old = district.transform.Find("Households");
            if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
            var group = new GameObject("Households");
            Undo.RegisterCreatedObjectUndo(group, "Place households");
            group.transform.SetParent(district.transform, false);

            var rng = new SimRandom(seed ^ 0xA5A5UL);
            var list = new List<HouseView>();
            for (int i = 0; i < dist.constituencyCount; i++)
            {
                var con = state.constituencies[dist.firstConstituency + i];
                var anchor = anchors.GetChild(i);
                var conGroup = new GameObject(con.name);
                conGroup.transform.SetParent(group.transform, false);
                for (int k = 0; k < con.householdCount; k++)
                {
                    var h = state.households[con.firstHousehold + k];
                    float r = Mathf.Lerp(innerRadius, outerRadius, Mathf.Sqrt((k + 0.5f) / con.householdCount));
                    float a = k * 137.508f * Mathf.Deg2Rad;
                    Vector3 pos = anchor.position + new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, district.gameObject.scene);
                    go.name = $"House_{h.id:000}";
                    go.transform.SetParent(conGroup.transform, true);
                    go.transform.position = pos;
                    go.transform.rotation = Quaternion.LookRotation(new Vector3(pos.x - anchor.position.x, 0f, pos.z - anchor.position.z)) * Quaternion.Euler(0f, (float)rng.NextDouble() * 30f - 15f, 0f);
                    var view = go.GetComponent<HouseView>();
                    view.Configure(session, h.id, go.transform.Find("Body").GetComponent<Renderer>(), go.transform.Find("Lantern").GetComponent<Renderer>(),
                                   go.transform.Find("Shutters").gameObject, TypeColours[(int)h.voterType]);
                    view.SetPreview(HouseView.SaturationFor(h.support, h.fear), h.support > 30f, h.fear > 60f);
                    EditorUtility.SetDirty(view);
                    list.Add(view);
                }
            }
            registry.SetHouses(list);
            EditorUtility.SetDirty(registry);
            return list;
        }

        private static bool OnLand(HouseView house)
        {
            var probe = house.transform.position + Vector3.up * 20f;
            foreach (var hit in Physics.RaycastAll(probe, Vector3.down, 40f, ~0, QueryTriggerInteraction.Ignore))
                if (!hit.transform.IsChildOf(house.transform) && hit.point.y >= 0.5f) return true;
            return false;
        }

        /// <summary>Purpose: check every household of the district has exactly one house, ids are in range, and houses stand on land.</summary>
        /// <returns>True if no problems were found.</returns>
        public static bool Validate(DistrictInfo district)
        {
            var registry = district.GetComponent<HouseRegistry>();
            var state = IslandGenerator.Create(SimConfig.CreateDefault(), DefaultSeed);
            var dist = state.districts[district.DistrictIndex];
            var first = state.constituencies[dist.firstConstituency].firstHousehold;
            var lastCon = state.constituencies[dist.firstConstituency + dist.constituencyCount - 1];
            int last = lastCon.firstHousehold + lastCon.householdCount - 1;
            var seen = new HashSet<int>();
            var problems = new StringBuilder();
            foreach (var house in registry.Houses)
            {
                if (house == null) { problems.AppendLine("A missing house reference."); continue; }
                if (house.HouseholdId < first || house.HouseholdId > last) problems.AppendLine($"{house.name}: household {house.HouseholdId} is not in this district ({first}–{last}).");
                if (!seen.Add(house.HouseholdId)) problems.AppendLine($"{house.name}: household {house.HouseholdId} has two houses.");
                if (!OnLand(house)) problems.AppendLine($"{house.name}: not standing on land.");
            }
            for (int id = first; id <= last; id++) if (!seen.Contains(id)) problems.AppendLine($"Household {id} has no house.");
            if (problems.Length == 0) { Debug.Log($"[Households] {district.name}: {seen.Count} houses, all valid."); return true; }
            Debug.LogWarning($"[Households] {district.name} problems:\n{problems}");
            return false;
        }
    }
}
