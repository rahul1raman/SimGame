using System.Collections.Generic;
using UnityEngine;
using SimGame.Shared;

namespace SimGame.Simulation
{
    /// <summary>
    /// Tracks all active agents in the simulation.
    /// In Phase 1 this is a thin registry used by DebugOverlay.
    /// In Phase 2 it gains traffic light logic, intersection management, and collision avoidance.
    ///
    /// Uses the Singleton pattern so any script can call TrafficManager.Instance without
    /// needing a serialized reference. Be aware: singletons are easy to misuse — this one
    /// is appropriate because there is exactly one traffic manager per scene.
    /// </summary>
    public class TrafficManager : MonoBehaviour
    {
        // Static property — belongs to the class, not any instance.
        // JS equivalent: TrafficManager._instance (a class-level variable).
        public static TrafficManager Instance { get; private set; }

        // Interface-typed list: can hold CarController, TruckController, PedestrianAgent, etc.
        private readonly List<IAgent> _activeAgents = new List<IAgent>();

        // ---------------------------------------------------------------
        // Singleton setup
        // ---------------------------------------------------------------

        private void Awake()
        {
            // If an instance already exists and it's not this one, destroy the duplicate.
            // This prevents bugs when reloading scenes.
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[TrafficManager] Duplicate instance destroyed.");
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        // ---------------------------------------------------------------
        // Agent registry
        // ---------------------------------------------------------------

        public void RegisterAgent(IAgent agent)
        {
            if (!_activeAgents.Contains(agent))
                _activeAgents.Add(agent);
        }

        public void UnregisterAgent(IAgent agent) => _activeAgents.Remove(agent);

        public int ActiveAgentCount => _activeAgents.Count;

        // IReadOnlyList prevents external code from adding/removing items directly.
        public IReadOnlyList<IAgent> ActiveAgents => _activeAgents;

        // ---------------------------------------------------------------
        // Phase 2 stubs — intersection and traffic light management
        // ---------------------------------------------------------------

        /// <summary>
        /// Registers an intersection position for future traffic light placement.
        /// Phase 1: no-op. Phase 2: spawns a TrafficLight component here.
        /// </summary>
        public void RegisterIntersection(Vector3 worldPosition)
        {
            // TODO: Phase 2 — spawn traffic light, add to intersection registry
        }

        // ---------------------------------------------------------------
        // Debug
        // ---------------------------------------------------------------

        private void Start()
        {
            Debug.Log("[TrafficManager] Ready.");
        }
    }
}
