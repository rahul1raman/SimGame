using UnityEngine;

namespace SimGame.Infrastructure
{
    /// <summary>
    /// An ordered sequence of WaypointNodes forming one directed road segment or loop.
    /// Assign child WaypointNode GameObjects to the waypoints array in the Inspector.
    ///
    /// This is also the "edge list" that Phase 2's A* pathfinder will traverse.
    /// Adding a Cost property later is the only change needed to make it A*-compatible.
    /// </summary>
    public class WaypointPath : MonoBehaviour
    {
        [Header("Path Settings")]
        [SerializeField] private WaypointNode[] waypoints;

        // When true, reaching the last waypoint loops back to index 0.
        // When false, the agent stops at the final waypoint (used for A* route segments).
        [SerializeField] private bool isLoop = true;

        // Phase 2: A* will read this to calculate path cost.
        // Leaving it here as a stub so the data model is already correct.
        [Header("Phase 2 — A* Data")]
        [SerializeField] private float cost = 1f;

        public int Count => waypoints != null ? waypoints.Length : 0;
        public bool IsLoop => isLoop;

        /// <summary>
        /// Returns the waypoint at the given index, or null if out of range.
        /// </summary>
        public WaypointNode GetWaypoint(int index)
        {
            if (waypoints == null || waypoints.Length == 0) return null;
            if (index < 0 || index >= waypoints.Length) return null;
            return waypoints[index];
        }

        /// <summary>
        /// Given the current waypoint index, returns the next valid index.
        /// Wraps around to 0 if isLoop is true; returns -1 if the path is finished.
        /// </summary>
        public int GetNextIndex(int currentIndex)
        {
            int next = currentIndex + 1;

            if (next < waypoints.Length)
                return next;

            // Reached the end
            return isLoop ? 0 : -1;
        }

        /// <summary>
        /// Initialises this path at runtime with a programmatically supplied array of nodes.
        /// Used by CityGridBuilder to build paths procedurally without needing the Inspector.
        /// Must be called before Awake() registration runs — use AddComponent then call this
        /// on the same frame before yielding.
        /// </summary>
        public void InitialiseAtRuntime(WaypointNode[] nodes, bool isLoop)
        {
            waypoints = nodes;
            this.isLoop = isLoop;
        }

        // Called by RoadNetwork to self-register. Awake runs before Start,
        // so by the time CarSpawner.Start() asks for paths, they're all registered.
        private void Awake()
        {
            // Walk up the hierarchy to find the RoadNetwork and register with it.
            var network = GetComponentInParent<RoadNetwork>();
            if (network != null)
                network.Register(this);
        }

        // Validate in editor so you catch mistakes before pressing Play.
        private void OnValidate()
        {
            if (waypoints != null)
            {
                for (int i = 0; i < waypoints.Length; i++)
                {
                    if (waypoints[i] == null)
                        Debug.LogWarning($"[WaypointPath] '{name}': waypoints[{i}] is null.", this);
                }
            }
        }
    }
}
