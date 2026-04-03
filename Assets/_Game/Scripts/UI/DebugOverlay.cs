using UnityEngine;
using SimGame.Simulation;

namespace SimGame.UI
{
    /// <summary>
    /// Draws a minimal debug HUD using Unity's immediate-mode GUI (OnGUI).
    /// No Canvas, no UGUI setup required — just add this component to any GameObject.
    ///
    /// Shows: FPS, active car count, simulation state.
    /// OnGUI is called after Update, once per frame, in the immediate-mode style:
    /// you describe what to draw and Unity draws it. No retained object graph.
    /// </summary>
    public class DebugOverlay : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TrafficManager _trafficManager;

        [Header("Display")]
        [SerializeField] private bool _showOverlay = true;
        [SerializeField] private int _fontSize = 16;

        // FPS smoothing — average over a rolling window to avoid jitter.
        private float _fpsSmoothed;
        private const float FpsSmoothingFactor = 0.1f; // lower = smoother but slower to respond

        private GUIStyle _boxStyle;
        private GUIStyle _labelStyle;
        private bool _stylesInitialised;

        private void Update()
        {
            if (!_showOverlay) return;

            // Time.deltaTime is time since last frame (seconds).
            // 1 / deltaTime = frames per second this frame.
            // Lerp smooths the value so it doesn't flicker wildly.
            float instantFps = Time.deltaTime > 0f ? 1f / Time.deltaTime : 0f;
            _fpsSmoothed = Mathf.Lerp(_fpsSmoothed, instantFps, FpsSmoothingFactor);
        }

        // OnGUI is called by Unity after rendering, once (or more) per frame.
        // GUIStyles can only be created here, not in Start/Awake.
        private void OnGUI()
        {
            if (!_showOverlay) return;

            InitStyles();

            float padding = 10f;
            float width = 220f;
            float height = 80f;

            // Draw a semi-transparent background box.
            GUI.Box(new Rect(padding, padding, width, height), GUIContent.none, _boxStyle);

            float x = padding + 8f;
            float y = padding + 6f;
            float lineHeight = _fontSize + 4f;

            int carCount = _trafficManager != null ? _trafficManager.ActiveAgentCount : 0;
            string fpsText  = $"FPS:  {_fpsSmoothed:F0}";
            string carsText = $"Cars: {carCount}";
            string timeText = $"Time: {Time.time:F1}s";

            GUI.Label(new Rect(x, y, width, lineHeight), fpsText, _labelStyle);
            GUI.Label(new Rect(x, y + lineHeight, width, lineHeight), carsText, _labelStyle);
            GUI.Label(new Rect(x, y + lineHeight * 2f, width, lineHeight), timeText, _labelStyle);
        }

        private void InitStyles()
        {
            if (_stylesInitialised) return;

            _boxStyle = new GUIStyle(GUI.skin.box);
            _boxStyle.normal.background = MakeTexture(2, 2, new Color(0f, 0f, 0f, 0.55f));

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = _fontSize,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };

            _stylesInitialised = true;
        }

        // Creates a solid-colour 2x2 Texture2D for use as a GUI background.
        private static Texture2D MakeTexture(int width, int height, Color colour)
        {
            var pixels = new Color[width * height];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = colour;

            var tex = new Texture2D(width, height);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        // Toggle with keyboard shortcut for convenience.
        private void LateUpdate()
        {
            if (Input.GetKeyDown(KeyCode.F1))
                _showOverlay = !_showOverlay;
        }
    }
}
