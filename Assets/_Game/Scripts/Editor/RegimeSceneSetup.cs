using System.Collections.Generic;
using SignalState.Boat;
using SignalState.Core;
using SignalState.Regime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SignalState.Editor
{
    /// <summary>Purpose: adds the regime's fixed pieces to a district scene (GDD §6.5, §7.3): searchlight towers on the harbour shores, the Lockdown posts on the sea exits, and the <see cref="RegimeDispatcher"/> that links them to the boats.</summary>
    /// <remarks>Usage: the district builder calls <see cref="District"/> after it has placed the boats; Tools > Signal State > Set Up Regime Posts and Towers runs it on the saved Fisher's Reach scene without rebuilding it.
    /// Notes: safe to repeat: objects are found by name and only missing ones are made, so towers and posts moved by hand stay where they were put. Towers are prefab instances.</remarks>
    public static class RegimeSceneSetup
    {
        private const string TowerPrefab = "Assets/_Game/Prefabs/Art/SearchlightTower.prefab";

        /// <summary>Town centres whose inner shore gets a tower, looking at the crossing in the middle of the district.</summary>
        private static readonly Vector3[] TowerTowns = { new Vector3(-85f, 0f, -85f), new Vector3(85f, 0f, 85f) };
        /// <summary>The four channel mouths of Fisher's Reach.</summary>
        private static readonly Vector3[] Exits = { new Vector3(0f, 0f, 190f), new Vector3(190f, 0f, 0f), new Vector3(0f, 0f, -150f), new Vector3(-190f, 0f, 0f) };

        [MenuItem("Tools/Signal State/Set Up Regime Posts and Towers")]
        public static void RunOnSavedScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            var scene = EditorSceneManager.OpenScene("Assets/_Game/Scenes/District_FishersReach.unity", OpenSceneMode.Single);
            District(0);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        public static void District(int districtIndex)
        {
            var regime = GameObject.Find("Regime");
            var boat = Object.FindFirstObjectByType<LanternBoatController>();
            var session = AssetDatabase.LoadAssetAtPath<GameSession>(HouseholdAuthoring.SessionPath);
            if (regime == null || boat == null) { Debug.LogError("[Regime] The open scene has no Regime root or no Lantern"); return; }

            var towers = new List<SearchlightTower>();
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(TowerPrefab);
            for (int i = 0; i < TowerTowns.Length; i++)
            {
                string name = "SearchlightTower_" + (i + 1);
                var existing = regime.transform.Find(name);
                GameObject go = existing != null ? existing.gameObject : null;
                if (go == null)
                {
                    go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, regime.scene);
                    go.name = name;
                    go.transform.SetParent(regime.transform, true);
                    Vector3 spot = InnerShore(TowerTowns[i]);
                    go.transform.SetPositionAndRotation(spot, Quaternion.LookRotation(new Vector3(-spot.x, 0f, -spot.z)));
                }
                var tower = go.GetComponent<SearchlightTower>();
                tower.Configure(session, districtIndex, boat);
                EditorUtility.SetDirty(tower);
                PrefabUtility.RecordPrefabInstancePropertyModifications(tower);
                towers.Add(tower);
            }

            var posts = new List<Transform>();
            string[] sides = { "North", "East", "South", "West" };
            for (int i = 0; i < Exits.Length; i++)
            {
                string name = "LockdownPost_" + sides[i];
                var post = regime.transform.Find(name);
                if (post == null)
                {
                    post = new GameObject(name).transform;
                    post.SetParent(regime.transform, true);
                    post.position = NavMesh.SamplePosition(Exits[i], out var hit, 40f, NavMesh.AllAreas) ? hit.position : Exits[i];
                }
                posts.Add(post);
            }

            var cutters = new List<PatrolAI>();
            var boats = new List<PatrolAI>();
            foreach (var patrol in regime.GetComponentsInChildren<PatrolAI>(true))
            {
                boats.Add(patrol);
                if (patrol.GetComponent<DFBoat>() == null) cutters.Add(patrol);
            }

            var dispatcher = regime.GetComponent<RegimeDispatcher>();
            if (dispatcher == null) dispatcher = regime.AddComponent<RegimeDispatcher>();
            var so = new SerializedObject(dispatcher);
            so.FindProperty("session").objectReferenceValue = session;
            so.FindProperty("district").intValue = districtIndex;
            Fill(so.FindProperty("cutters"), cutters);
            Fill(so.FindProperty("boats"), boats);
            Fill(so.FindProperty("towers"), towers);
            Fill(so.FindProperty("lockdownPosts"), posts);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Fill<T>(SerializedProperty array, List<T> items) where T : Object
        {
            array.arraySize = items.Count;
            for (int i = 0; i < items.Count; i++) array.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }

        /// <returns>A point on the town's shore facing the middle of the district: the last ground above the waterline on a line from the town towards the origin (turned a little aside, so the tower stands clear of the house on the point), a few metres back from the edge.</returns>
        private static Vector3 InnerShore(Vector3 town)
        {
            Vector3 inward = Quaternion.Euler(0f, 28f, 0f) * -town.normalized;
            Vector3 last = town;
            for (float step = 0f; step < town.magnitude; step += 1.5f)
            {
                if (!Ground(town + inward * step, out var point) || point.y < 0.6f) break;
                last = point;
            }
            Vector3 back = last - inward * 5f;
            if (Ground(back, out var ground)) back.y = ground.y;
            return back;
        }

        /// <summary>Purpose: the height of the island itself at a point: only colliders under the scene's World root count, so houses, trees and props are looked through.</summary>
        private static bool Ground(Vector3 at, out Vector3 point)
        {
            point = at;
            bool found = false;
            foreach (var hit in Physics.RaycastAll(at + Vector3.up * 80f, Vector3.down, 160f, ~0, QueryTriggerInteraction.Ignore))
            {
                Transform top = hit.transform;
                while (top.parent != null && top.name != "World") top = top.parent;
                if (top.name != "World") continue;
                if (!found || hit.point.y > point.y) point = hit.point;
                found = true;
            }
            return found;
        }
    }
}
