// Scripts in a folder named "Editor" are automatically excluded from game builds.
// They can use the UnityEditor namespace, which is not available at runtime.
using UnityEditor;
using UnityEngine;
using SimGame.Infrastructure;

namespace SimGame.Editor
{
    /// <summary>
    /// Custom Scene view visualisation for WaypointPath components.
    /// Draws coloured arrows along the path so you can see direction without pressing Play.
    ///
    /// [CustomEditor(typeof(X))] tells Unity: "use this class to draw X in the Inspector/Scene."
    /// Inheriting from Editor gives us OnSceneGUI, which runs whenever the Scene view redraws.
    /// </summary>
    [CustomEditor(typeof(WaypointPath))]
    public class WaypointPathEditor : UnityEditor.Editor
    {
        private const float ArrowSize = 0.6f;
        private const float LineWidth = 3f;

        private void OnSceneGUI()
        {
            // "target" is inherited from Editor — it's the WaypointPath being inspected.
            var path = (WaypointPath)target;
            int count = path.Count;
            if (count < 2) return;

            // Draw a line and directional arrow between each pair of consecutive waypoints.
            for (int i = 0; i < count; i++)
            {
                var current = path.GetWaypoint(i);
                int nextIndex = path.GetNextIndex(i);

                if (current == null) continue;

                // Don't draw the loop-back segment in a non-loop path.
                if (nextIndex == -1) continue;
                // Don't draw the return segment for loops on the last node if desired.
                // (We do draw it here so you can see the loop clearly.)

                var next = path.GetWaypoint(nextIndex);
                if (next == null) continue;

                Vector3 from = current.Position;
                Vector3 to = next.Position;

                // Colour shifts from green (start) to cyan as you progress along the path.
                float t = (float)i / (count - 1);
                Handles.color = Color.Lerp(Color.green, Color.cyan, t);

                // Draw the segment line.
                Handles.DrawAAPolyLine(LineWidth, from, to);

                // Draw an arrowhead at the midpoint of each segment.
                Vector3 mid = Vector3.Lerp(from, to, 0.6f);
                Vector3 dir = (to - from).normalized;

                if (dir != Vector3.zero)
                {
                    // Handles.ArrowHandleCap draws an arrow in the Scene view.
                    Handles.ArrowHandleCap(
                        controlID: 0,
                        position: mid,
                        rotation: Quaternion.LookRotation(dir),
                        size: ArrowSize,
                        eventType: EventType.Repaint
                    );
                }
            }

            // Draw node index labels so you can read waypoint order at a glance.
            Handles.color = Color.white;
            GUIStyle labelStyle = new GUIStyle
            {
                normal = { textColor = Color.yellow },
                fontSize = 12,
                fontStyle = FontStyle.Bold
            };

            for (int i = 0; i < count; i++)
            {
                var node = path.GetWaypoint(i);
                if (node == null) continue;
                Handles.Label(node.Position + Vector3.up * 1.2f, i.ToString(), labelStyle);
            }
        }
    }
}
