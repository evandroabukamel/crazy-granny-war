using UnityEngine;

namespace Client.Effect
{
    public class ShootPreviewController : MonoBehaviour
    {
        [SerializeField] private int trajectoryPoints = 30;
        [SerializeField] private float fixedForce = 15f;

        public float finalDistance => _currentDistance;

        private LineRenderer _line;
        private Transform _transform;
        private Vector3 _castPosition;
        private Vector3 _castDirection;
        private float _currentDistance = 0f;
        private bool _isPreviewing = false;
        private Vector2 _joystickInput;
        private float _angle = 45f;

        void Awake()
        {
            _line = GetComponent<LineRenderer>();
            _line.enabled = false;
            _transform = transform;

        }

        public void ShowPreview()
        {
            _currentDistance = 0f;
            _isPreviewing = true;
            _line.enabled = true;
        }

        public void HidePreview()
        {
            _isPreviewing = false;
            _line.enabled = false;
        }

        public void SetJoystickInput(Vector2 input)
        {
            _joystickInput = input;
            _angle = Mathf.Lerp(20f, 70f, Mathf.InverseLerp(-1f, 1f, _joystickInput.y));
        }

        void Update()
        {
            if (!_isPreviewing) return;

            _castPosition = _transform.position;
            _castDirection = _transform.forward;

            Vector3 direction = Quaternion.Euler(0, _joystickInput.x * 60f, 0) * _castDirection;
            float angleRad = _angle * Mathf.Deg2Rad;
            float v0 = fixedForce;
            Vector3 velocity = direction * Mathf.Cos(angleRad) * v0 + Vector3.up * Mathf.Sin(angleRad) * v0;

            _line.positionCount = trajectoryPoints;
            for (int i = 0; i < trajectoryPoints; i++)
            {
                float t = i * 0.1f;
                Vector3 pos = _castPosition + velocity * t + 0.5f * Physics.gravity * t * t;
                _line.SetPosition(i, pos);
            }
        }

        public Vector3 GetInitialVelocity()
        {
            Vector3 direction = Quaternion.Euler(0, _joystickInput.x * 60f, 0) * _castDirection;
            float angleRad = _angle * Mathf.Deg2Rad;
            float v0 = fixedForce;
            return direction * Mathf.Cos(angleRad) * v0 + Vector3.up * Mathf.Sin(angleRad) * v0;
        }

    }
}
