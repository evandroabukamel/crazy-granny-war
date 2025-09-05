using UnityEngine;

namespace Client.UIGameplay
{
    public class JoystickInputAim : MonoBehaviour
    {
        public Vector2 aimInput { get; private set; }

        public void OnAim(Vector2 input)
        {
            aimInput = input;
        }
    }
}
