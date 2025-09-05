using UnityEngine;

namespace Client.Animation
{
    public class PlayerAnimationController : MonoBehaviour
    {
        [Header("Animation Parameters")] [SerializeField]
        private string speedParameterName = "Speed";

        [SerializeField] private string isMovingParameterName = "IsMoving";
        [SerializeField] private string shootTriggerName = "Shoot";
        [SerializeField] private string isAimingParameterName = "IsAiming";

        [Header("Animation Thresholds")] [SerializeField]
        private float movementThreshold = 0.1f;

        [SerializeField] private float speedMultiplier = 1f;

        [SerializeField]private Animator animator;

        private bool _isMoving;
        private bool _isAiming;
        private float _currentSpeed;

        private int _speedHash;
        private int _isMovingHash;
        private int _shootTriggerHash;
        private int _isAimingHash;

        void Awake()
        {
            _speedHash = Animator.StringToHash(speedParameterName);
            _isMovingHash = Animator.StringToHash(isMovingParameterName);
            _shootTriggerHash = Animator.StringToHash(shootTriggerName);
            _isAimingHash = Animator.StringToHash(isAimingParameterName);
        }

        void Start()
        {
            UpdateMovementAnimation(0f);
            UpdateAimingAnimation(false);
        }

        public void UpdateMovementAnimation(float speed)
        {
            if (animator == null) return;

            _currentSpeed = speed;
            bool wasMoving = _isMoving;
            _isMoving = speed > movementThreshold;

            // Update speed parameter
            animator.SetFloat(_speedHash, speed * speedMultiplier);

            // Update movement boolean if state changed
            if (wasMoving != _isMoving)
            {
                animator.SetBool(_isMovingHash, _isMoving);
            }

        }

        public void UpdateShootAnimation()
        {
            animator.SetTrigger(_shootTriggerHash);
        }

        public void UpdateAimingAnimation(bool aiming)
        {
            if (animator == null) return;

            if (_isAiming != aiming)
            {
                _isAiming = aiming;
                animator.SetBool(_isAimingHash, _isAiming);
            }
        }

        public bool IsMoving => _isMoving;

        public bool IsAiming => _isAiming;

        public float CurrentSpeed => _currentSpeed;

    }
}
