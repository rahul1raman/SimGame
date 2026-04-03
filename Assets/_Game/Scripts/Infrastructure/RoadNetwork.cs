using System.Collections.Generic;
using UnityEngine;

namespace SimGame.Infrastructure
{
    /// <summary>
    /// Central registry of all WaypointPaths in the scene.
    /// Other systems (CarSpawner, A* pathfinder) ask this for paths instead of
    /// holding direct references — one level of indirection that prevents rewrites.
    ///
    /// Usage: place this on the root "ROAD NETWORK" GameObject in your scene hierarchy.
    /// All WaypointPath child objects register themselves automatically in their Awake().
    /// </summary>
    public class RoadNetwork : MonoBehaviour
    {
        // List<T> is like a JavaScript Array but typed. Only holds WaypointPath objects.
        private readonly List<WaypointPath> _paths = new List<WaypointPath>();

        // ---------------------------------------------------------------
        // Registration (called by WaypointPath.Awake)
        // ---------------------------------------------------------------

        /// <summary>
        /// Adds a path to the registry. Called automatically by WaypointPath.Awake().
        /// </summary>
        public void Register(WaypointPath path)
        {
            if (!_paths.Contains(path))
                _paths.Add(path);
        }

        public void Unregister(WaypointPath path) => _paths.Remove(path);

        // ---------------------------------------------------------------
        // Queries
        // ---------------------------------------------------------------

        public int PathCount => _paths.Count;

        /// <summary>
        /// Returns a random path from the registry. Used by CarSpawner in Phase 1.
        /// </summary>
        public WaypointPath GetRandomPath()
        {
            if (_paths.Count == 0)
            {
                Debug.LogWarning("[RoadNetwork] No paths registered.");
                return null;
            }
            return _paths[Random.Range(0, _paths.Count)];
        }

        /// <summary>
        /// Returns all paths whose first waypoint matches the given node.
        /// This is the hook Phase 2's A* will use to traverse the graph.
        /// </summary>
        public List<WaypointPath> GetPathsFromNode(WaypointNode node)
        {
            // TODO: Phase 2 — A* uses this to find outgoing edges from a node.
            // For now return empty so callers don't null-ref.
            var result = new List<WaypointPath>();
            foreach (var path in _paths)
            {
                if (path.Count > 0 && path.GetWaypoint(0) == node)
                    result.Add(path);
            }
            return result;
        }

        /// <summary>
        /// Returns a read-only view of all registered paths.
        /// Useful for debug tools and future systems.
        /// </summary>
        public IReadOnlyList<WaypointPath> AllPaths => _paths;

        // ---------------------------------------------------------------
        // Debug
        // ---------------------------------------------------------------

        private void Start()
        {
            Debug.Log($"[RoadNetwork] '{name}' registered {_paths.Count} path(s).");
        }
    }
}
