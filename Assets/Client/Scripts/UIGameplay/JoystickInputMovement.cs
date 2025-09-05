using UnityEngine;

namespace Client.UIGameplay
{
    public class JoystickInputMovement : MonoBehaviour
    {
        public Vector2 movementInput { get; private set; }

        public void OnMovement(Vector2 input)
        {
            movementInput = input;
        }
    }
}
