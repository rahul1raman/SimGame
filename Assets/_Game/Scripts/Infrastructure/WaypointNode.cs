using UnityEngine;

namespace SimGame.Infrastructure
{
    /// <summary>
    /// A single point in the road network. Attach this to an empty GameObject
    /// to mark a position a vehicle should travel toward.
    ///
    /// JS analogy: think of this like a data object with a position and a radius,
    /// except it lives in the scene so you can drag it around visually.
    /// </summary>
    public class WaypointNode : MonoBehaviour
    {
        [Header("Arrival")]
        [SerializeField] private float arrivalRadius = 1.5f;

        // C# property syntax: "=>" means "return this expression, no setter".
        // Equivalent to JS: get position() { return this.transform.position; }
        public Vector3 Position => transform.position;
        public float ArrivalRadius => arrivalRadius;

        // OnDrawGizmos runs in the editor whenever the Scene view redraws.
        // It lets you visualise things without pressing Play.
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, arrivalRadius);

            Gizmos.color = new Color(1f, 1f, 0f, 0.2f);
            Gizmos.DrawSphere(transform.position, 0.3f);
        }

        // OnDrawGizmosSelected only draws when this object is selected in the Hierarchy.
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(transform.position, arrivalRadius);
        }
    }
}
