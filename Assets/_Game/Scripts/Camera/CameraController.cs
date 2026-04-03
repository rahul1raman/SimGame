using UnityEngine;
using UnityEngine.InputSystem;

namespace SimGame.Camera
{
    /// <summary>
    /// Cities Skylines-style pivot camera.
    /// Pan   = WASD / Arrow keys
    /// Orbit = Q/E
    /// Tilt  = Right mouse drag
    /// Zoom  = Scroll wheel (hold scroll = builds speed)
    /// Reset = T resets tilt
    /// </summary>
    public class CameraController : MonoBehaviour
    {
        [Header("Pan")]
        [SerializeField] private float _panSpeed = 10f;
        [SerializeField] private float _fastMultiplier = 3f;
        [SerializeField] private bool  _edgeScroll = true;
        [SerializeField] private float _edgeThickness = 12f;

        [Header("Rotate")]
        [SerializeField] private float _orbitSpeed = 90f;
        [SerializeField] private float _mouseSensitivity = 0.25f;
        [SerializeField] private float _minTilt = 10f;
        [SerializeField] private float _maxTilt = 85f;
        [SerializeField] private float _defaultTilt = 55f;

        [Header("Zoom")]
        [SerializeField] private float _zoomSpeed     = 0.1f;  // fraction of distance per notch
        [SerializeField] private float _minDistance   = 0.5f;
        [SerializeField] private float _maxDistance   = 500f;

        [Header("Smoothing")]
        [SerializeField] private float _smoothing = 12f;

        // pivot state
        private Vector3 _pivot;
        private float   _orbitAngle;
        private float   _tiltAngle;
        private float   _distance;

        // smoothed
        private Vector3 _sPivot;
        private float   _sOrbit;
        private float   _sTilt;
        private float   _sDistance;

        private void Start()
        {
            Ray ray = new Ray(transform.position, transform.forward);
            float enter = (ray.direction.y < -0.001f) ? -ray.origin.y / ray.direction.y : 10f;
            _pivot = ray.GetPoint(Mathf.Max(enter, 0.1f));
            _pivot.y = 0f;

            _orbitAngle = transform.eulerAngles.y;
            _tiltAngle  = Mathf.Clamp(transform.eulerAngles.x, _minTilt, _maxTilt);
            _distance   = Vector3.Distance(transform.position, _pivot);

            _sPivot    = _pivot;
            _sOrbit    = _orbitAngle;
            _sTilt     = _tiltAngle;
            _sDistance = _distance;
        }

        private void Update()
        {
            HandlePan();
            HandleRotate();
            HandleZoom();
            ApplyMovement();
        }

        private void HandlePan()
        {
            var kb    = Keyboard.current;
            var mouse = Mouse.current;
            if (kb == null) return;

            float speed = _panSpeed * Time.deltaTime;
            if (kb.leftShiftKey.isPressed) speed *= _fastMultiplier;

            float rad   = _orbitAngle * Mathf.Deg2Rad;
            Vector3 fwd   = new Vector3( Mathf.Sin(rad), 0f,  Mathf.Cos(rad));
            Vector3 right = new Vector3( Mathf.Cos(rad), 0f, -Mathf.Sin(rad));

            Vector3 move = Vector3.zero;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)    move += fwd;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed)  move -= fwd;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) move += right;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed)  move -= right;

            if (mouse != null && mouse.middleButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue();
                move -= right * d.x * 0.05f;
                move -= fwd   * d.y * 0.05f;
            }

            if (_edgeScroll && mouse != null)
            {
                Vector2 mp = mouse.position.ReadValue();
                if (mp.x < _edgeThickness)                    move -= right;
                if (mp.x > Screen.width  - _edgeThickness)    move += right;
                if (mp.y < _edgeThickness)                    move -= fwd;
                if (mp.y > Screen.height - _edgeThickness)    move += fwd;
            }

            _pivot += move * speed;
        }

        private void HandleRotate()
        {
            var kb    = Keyboard.current;
            var mouse = Mouse.current;

            if (kb != null)
            {
                if (kb.qKey.isPressed) { _orbitAngle -= _orbitSpeed * Time.deltaTime; _sOrbit = _orbitAngle; }
                if (kb.eKey.isPressed) { _orbitAngle += _orbitSpeed * Time.deltaTime; _sOrbit = _orbitAngle; }
                if (kb.tKey.wasPressedThisFrame) _tiltAngle = _defaultTilt;
            }

            if (mouse != null && mouse.rightButton.isPressed)
            {
                Vector2 d = mouse.delta.ReadValue();
                _orbitAngle += d.x * _mouseSensitivity;
                _tiltAngle  -= d.y * _mouseSensitivity;
                _tiltAngle   = Mathf.Clamp(_tiltAngle, _minTilt, _maxTilt);
            }
        }

        private void HandleZoom()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            float scroll = mouse.scroll.ReadValue().y / 120f;
            if (Mathf.Abs(scroll) < 0.001f) return;

            // Exponential: each notch is a fixed % of current distance.
            // Feels natural at all zoom levels.
            _distance *= 1f - scroll * _zoomSpeed;
            _distance  = Mathf.Clamp(_distance, _minDistance, _maxDistance);

            // TODO: zoom feel needs improvement
            // - Repeated scrolls in same direction should accelerate (momentum)
            // - Single notch should be gentle, fast scrolling should be fast
            // - Zoom should feel consistent at all distance levels
            // - Consider zooming toward mouse cursor world position (CS2 behaviour)
        }

        private void ApplyMovement()
        {
            float dt = Time.deltaTime * _smoothing;

            _sPivot    = Vector3.Lerp(_sPivot,    _pivot,      dt);
            _sOrbit    = Mathf.LerpAngle(_sOrbit, _orbitAngle, dt);
            _sTilt     = Mathf.Lerp(_sTilt,       _tiltAngle,  dt);
            _sDistance = Mathf.Lerp(_sDistance,   _distance,   dt);

            Quaternion rot     = Quaternion.Euler(_sTilt, _sOrbit, 0f);
            transform.position = _sPivot + rot * new Vector3(0f, 0f, -_sDistance);
            transform.rotation = rot;
        }
    }
}
