using SimGame.Infrastructure;

namespace SimGame.Shared
{
    /// <summary>
    /// Contract that every simulation agent (car, truck, person, unit) must fulfill.
    ///
    /// Interfaces in C# are like TypeScript interfaces — they define a shape with no
    /// implementation. Any class that says ": IAgent" must provide all these members.
    ///
    /// Why this matters: TrafficManager holds a List&lt;IAgent&gt; instead of
    /// List&lt;CarController&gt;. This means trucks, pedestrians, and future unit types
    /// can all be managed by the same system without changing TrafficManager.
    /// </summary>
    public interface IAgent
    {
        /// <summary>Assigns a new path and starts driving it from waypoint 0.</summary>
        void AssignPath(WaypointPath path);

        /// <summary>Sets the agent's movement speed in world units per second.</summary>
        void SetSpeed(float speed);

        /// <summary>
        /// Called when the agent finishes its current path.
        /// Phase 1: loop paths never trigger this. Non-loop paths stop.
        /// Phase 2: will request a new A* route to a destination.
        /// </summary>
        void OnPathComplete();

        /// <summary>The agent's current state, readable by any system.</summary>
        AgentState CurrentState { get; }
    }

    /// <summary>
    /// All possible states an agent can be in.
    /// Phase 1 uses Idle and Moving. Waiting and Arrived come in Phase 2 (traffic lights, parking).
    /// </summary>
    public enum AgentState
    {
        Idle,       // Spawned but not yet assigned a path
        Moving,     // Driving along its current path
        Waiting,    // Stopped at a traffic light or behind another vehicle (Phase 2)
        Arrived     // Reached its final destination (Phase 2)
    }
}
