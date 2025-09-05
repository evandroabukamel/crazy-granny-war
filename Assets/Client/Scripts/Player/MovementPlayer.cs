using Client.UIGameplay;
using UnityEngine;
using Client.Animation;

namespace Client.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class MovementPlayer : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float rotationSpeed = 200f;
        [SerializeField] private PlayerAnimationController animationController;

        private CharacterController _controller;
        private JoystickInputMovement _joystickMovement;
        private Transform _transform;

        void Start()
        {
            _controller = GetComponent<CharacterController>();
            _joystickMovement = FindObjectOfType<JoystickInputMovement>();
            _transform = transform;
        }

        void Update()
        {
            Vector2 input = Vector2.zero;

            if (_joystickMovement != null)
            {
                input = _joystickMovement.movementInput;
            }

#if UNITY_EDITOR
            Vector2 keyboardInput = Vector2.zero;
            if (Input.GetKey(KeyCode.W)) keyboardInput.y += 1;
            if (Input.GetKey(KeyCode.S)) keyboardInput.y -= 1;
            if (Input.GetKey(KeyCode.D)) keyboardInput.x += 1;
            if (Input.GetKey(KeyCode.A)) keyboardInput.x -= 1;
            
            input += keyboardInput;
#endif
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 move = new Vector3(input.x, 0, input.y);


            if (move.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(move);
                _transform.rotation =
                    Quaternion.RotateTowards(_transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            _controller.SimpleMove(move * moveSpeed);

            if (animationController != null)
            {
                animationController.UpdateMovementAnimation(move.magnitude);
            }
        }
    }
}
