using UnityEngine;
using SimGame.Infrastructure;
using SimGame.Shared;

namespace SimGame.Simulation
{
    /// <summary>
    /// Moves a vehicle along a WaypointPath using direct Transform manipulation.
    /// No physics — this is kinematic movement, like moving a chess piece.
    ///
    /// Implements IAgent so TrafficManager can track all vehicle types uniformly.
    ///
    /// The Update() loop: move toward target → check if arrived → advance to next waypoint.
    /// </summary>
    public class CarController : MonoBehaviour, IAgent
    {
        [Header("Path")]
        [SerializeField] private WaypointPath _path;

        [Header("Movement")]
        [SerializeField] private float _moveSpeed = 8f;
        [SerializeField] private float _rotateSpeed = 180f; // degrees per second

        // Private state — persists between frames, not shown in Inspector.
        private int _currentWaypointIndex;
        private WaypointNode _targetWaypoint;
        private AgentState _state = AgentState.Idle;

        // ---------------------------------------------------------------
        // IAgent — required by the interface contract
        // ---------------------------------------------------------------

        public AgentState CurrentState => _state;

        /// <summary>Assigns a new path and immediately starts driving it.</summary>
        public void AssignPath(WaypointPath path)
        {
            _path = path;
            if (_path == null || _path.Count == 0) return;

            _currentWaypointIndex = 0;
            SetTargetWaypoint(0);
            transform.position = _targetWaypoint.Position;
            _state = AgentState.Moving;
        }

        public void SetSpeed(float speed) => _moveSpeed = speed;

        /// <summary>
        /// Called when the car finishes a non-looping path.
        /// Phase 1: just logs. Phase 2: requests a new A* route.
        /// </summary>
        public void OnPathComplete()
        {
            _state = AgentState.Arrived;
            // TODO: Phase 2 — ask TrafficManager for a new route to a destination
            Debug.Log($"[CarController] '{name}' completed its path.");
        }

        // ---------------------------------------------------------------
        // MonoBehaviour Lifecycle
        // ---------------------------------------------------------------

        private void Start()
        {
            if (_path == null || _path.Count == 0)
            {
                // Only log an error if a path was expected (not spawner-assigned cars).
                // Spawner calls AssignPath() right after Instantiate, so _path will be set.
                return;
            }

            AssignPath(_path);

            // Register with TrafficManager if one exists.
            if (TrafficManager.Instance != null)
                TrafficManager.Instance.RegisterAgent(this);
        }

        private void OnDestroy()
        {
            if (TrafficManager.Instance != null)
                TrafficManager.Instance.UnregisterAgent(this);
        }

        private void Update()
        {
            if (_state != AgentState.Moving || _targetWaypoint == null) return;

            MoveTowardTarget();
            CheckArrivalAndAdvance();
        }

        // ---------------------------------------------------------------
        // Private helpers
        // ---------------------------------------------------------------

        /// <summary>
        /// Translates the car toward the target waypoint this frame.
        /// MoveTowards is speed-based (units/second), not interpolation-based.
        /// Multiplying by Time.deltaTime makes it frame-rate independent.
        /// </summary>
        private void MoveTowardTarget()
        {
            float step = _moveSpeed * Time.deltaTime;

            // Flatten the target to Y=0 so the car ignores waypoint height.
            // In a city sim, roads are flat — vertical movement would look wrong.
            Vector3 flatTarget = new Vector3(
                _targetWaypoint.Position.x,
                transform.position.y,
                _targetWaypoint.Position.z
            );

            transform.position = Vector3.MoveTowards(
                transform.position,
                flatTarget,
                step
            );

            // Rotate to face direction of travel.
            Vector3 direction = flatTarget - transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                direction.y = 0f; // keeps car flat — no up/down tilting on slopes yet
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation,
                    targetRotation,
                    _rotateSpeed * Time.deltaTime
                );
            }
        }

        /// <summary>
        /// If we're inside the arrival radius, advance to the next waypoint.
        /// </summary>
        private void CheckArrivalAndAdvance()
        {
            Vector3 flatPos = new Vector3(transform.position.x, 0f, transform.position.z);
            Vector3 flatWaypoint = new Vector3(_targetWaypoint.Position.x, 0f, _targetWaypoint.Position.z);
            float dist = Vector3.Distance(flatPos, flatWaypoint);

            if (dist <= _targetWaypoint.ArrivalRadius)
            {
                int nextIndex = _path.GetNextIndex(_currentWaypointIndex);

                if (nextIndex == -1)
                {
                    _state = AgentState.Idle;
                    OnPathComplete();
                    return;
                }

                SetTargetWaypoint(nextIndex);
            }
        }

        private void SetTargetWaypoint(int index)
        {
            _currentWaypointIndex = index;
            _targetWaypoint = _path.GetWaypoint(index);
        }

        // ---------------------------------------------------------------
        // Debug
        // ---------------------------------------------------------------

        private void OnDrawGizmosSelected()
        {
            if (_targetWaypoint == null) return;
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, _targetWaypoint.Position);
        }
    }
}
