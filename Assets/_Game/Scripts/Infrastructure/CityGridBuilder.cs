using System.Collections.Generic;
using UnityEngine;

namespace SimGame.Infrastructure
{
    /// <summary>
    /// Procedurally generates a grid of road segments and registers them with the RoadNetwork.
    ///
    /// The grid is made up of blocks. Each block edge becomes a one-way road segment
    /// (a WaypointPath). Cars drive clockwise around the outer edge of each block.
    ///
    /// Runs in Awake() so the network is fully built before CarSpawner.Start() requests paths.
    ///
    ///  Grid layout for gridWidth=2, gridHeight=2, blockSize=20:
    ///
    ///   (0,0) --- (20,0) --- (40,0)
    ///     |          |          |
    ///   (0,20) -- (20,20) -- (40,20)
    ///     |          |          |
    ///   (0,40) -- (20,40) -- (40,40)
    ///
    ///  Each horizontal and vertical edge becomes a WaypointPath with 3 waypoints
    ///  (start, midpoint, end) so cars have smooth arrival checks along the segment.
    /// </summary>
    public class CityGridBuilder : MonoBehaviour
    {
        [Header("Grid Dimensions")]
        [SerializeField] private int _gridWidth = 4;   // number of blocks wide
        [SerializeField] private int _gridHeight = 4;  // number of blocks tall
        [SerializeField] private float _blockSize = 20f;

        [Header("References")]
        // If not assigned, will search in parent hierarchy.
        [SerializeField] private RoadNetwork _roadNetwork;

        [Header("Prefabs")]
        // A minimal prefab: empty GameObject with WaypointNode component attached.
        [SerializeField] private GameObject _waypointNodePrefab;

        // Internal tracking — used to look up or reuse intersection nodes.
        // The key is a (col, row) grid coordinate.
        private readonly Dictionary<Vector2Int, WaypointNode> _intersectionNodes
            = new Dictionary<Vector2Int, WaypointNode>();

        private void Awake()
        {
            if (_roadNetwork == null)
                _roadNetwork = GetComponentInParent<RoadNetwork>();

            if (_roadNetwork == null)
            {
                Debug.LogError("[CityGridBuilder] No RoadNetwork found in parent hierarchy!", this);
                return;
            }

            if (_waypointNodePrefab == null)
            {
                Debug.LogError("[CityGridBuilder] WaypointNode prefab not assigned!", this);
                return;
            }

            GenerateGrid();
        }

        /// <summary>
        /// Generates all intersection nodes and road segments for the grid.
        /// </summary>
        private void GenerateGrid()
        {
            // Step 1: Create intersection nodes at every grid corner.
            // Grid corners range from (0,0) to (gridWidth, gridHeight) inclusive.
            for (int row = 0; row <= _gridHeight; row++)
            {
                for (int col = 0; col <= _gridWidth; col++)
                {
                    Vector3 worldPos = GridToWorld(col, row);
                    WaypointNode node = SpawnIntersectionNode(col, row, worldPos);
                    _intersectionNodes[new Vector2Int(col, row)] = node;
                }
            }

            // Step 2: Create road segments along horizontal edges (left → right).
            for (int row = 0; row <= _gridHeight; row++)
            {
                for (int col = 0; col < _gridWidth; col++)
                {
                    WaypointNode from = _intersectionNodes[new Vector2Int(col, row)];
                    WaypointNode to   = _intersectionNodes[new Vector2Int(col + 1, row)];
                    CreateRoadSegment(from, to, $"H_Road_{col}_{row}");
                }
            }

            // Step 3: Create road segments along vertical edges (top → bottom).
            for (int row = 0; row < _gridHeight; row++)
            {
                for (int col = 0; col <= _gridWidth; col++)
                {
                    WaypointNode from = _intersectionNodes[new Vector2Int(col, row)];
                    WaypointNode to   = _intersectionNodes[new Vector2Int(col, row + 1)];
                    CreateRoadSegment(from, to, $"V_Road_{col}_{row}");
                }
            }

            int totalNodes    = (_gridWidth + 1) * (_gridHeight + 1);
            int totalSegments = _gridWidth * (_gridHeight + 1) + _gridHeight * (_gridWidth + 1);
            Debug.Log($"[CityGridBuilder] Generated {totalNodes} nodes, {totalSegments} road segments.");
        }

        /// <summary>
        /// Spawns a WaypointNode at the given world position and parents it under this transform.
        /// </summary>
        private WaypointNode SpawnIntersectionNode(int col, int row, Vector3 worldPos)
        {
            GameObject go = Instantiate(_waypointNodePrefab, worldPos, Quaternion.identity, transform);
            go.name = $"Node_{col}_{row}";

            var node = go.GetComponent<WaypointNode>();
            if (node == null)
            {
                Debug.LogError("[CityGridBuilder] WaypointNode prefab is missing WaypointNode component!", this);
            }
            return node;
        }

        /// <summary>
        /// Creates a WaypointPath between two intersection nodes with a midpoint waypoint.
        /// The midpoint makes arrival detection more reliable on long segments.
        /// The path is non-looping (isLoop = false) so cars can chain segments in Phase 2.
        /// </summary>
        private WaypointPath CreateRoadSegment(WaypointNode from, WaypointNode to, string segmentName)
        {
            // Parent GameObject for this road segment.
            var segmentGO = new GameObject(segmentName);
            segmentGO.transform.SetParent(_roadNetwork.transform, worldPositionStays: true);

            var path = segmentGO.AddComponent<WaypointPath>();

            // Spawn a midpoint node for smoother driving on long segments.
            Vector3 midPos = Vector3.Lerp(from.Position, to.Position, 0.5f);
            var midNode = SpawnWaypointAt(midPos, $"{segmentName}_Mid", segmentGO.transform);

            // The WaypointPath.waypoints array is private with [SerializeField].
            // We set it via a runtime helper here. In Phase 2 you would have a
            // proper constructor or factory — for Phase 1 this is fine.
            SetPathWaypoints(path, new WaypointNode[] { from, midNode, to });

            return path;
        }

        /// <summary>
        /// Spawns a standalone WaypointNode at a given position (for midpoints, not intersections).
        /// </summary>
        private WaypointNode SpawnWaypointAt(Vector3 worldPos, string nodeName, Transform parent)
        {
            GameObject go = Instantiate(_waypointNodePrefab, worldPos, Quaternion.identity, parent);
            go.name = nodeName;
            return go.GetComponent<WaypointNode>();
        }

        /// <summary>
        /// Sets the internal waypoints array on a WaypointPath using its runtime init method.
        /// WaypointPath exposes this for procedural construction.
        /// </summary>
        private void SetPathWaypoints(WaypointPath path, WaypointNode[] nodes)
        {
            path.InitialiseAtRuntime(nodes, isLoop: false);
        }

        /// <summary>Converts grid coordinates (col, row) to a world-space position.</summary>
        private Vector3 GridToWorld(int col, int row)
        {
            return new Vector3(col * _blockSize, 0f, row * _blockSize);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!Application.isPlaying) return;

            Gizmos.color = new Color(0.4f, 0.8f, 0.4f, 0.3f);
            float totalWidth  = _gridWidth  * _blockSize;
            float totalHeight = _gridHeight * _blockSize;
            Vector3 center = new Vector3(totalWidth * 0.5f, 0f, totalHeight * 0.5f)
                             + transform.position;
            Gizmos.DrawWireCube(center, new Vector3(totalWidth, 0.1f, totalHeight));
        }
#endif
    }
}
