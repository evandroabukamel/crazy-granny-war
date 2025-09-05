using UnityEngine;
using UnityEngine.UI;

namespace Client.UIGameplay
{
    public class ShootCooldownUI : MonoBehaviour
    {
        [SerializeField] private Image[] cooldownImages = new Image[3];
        [SerializeField] private float[] shootCooldowns = new float[3] { 1f, 1f, 1f };
        [SerializeField] private JoystickInputAim[] joysticks = new JoystickInputAim[3];

        private float[] lastShootTimes = new float[3];
        private bool[] previousCooldownStates = new bool[3];

        public void UpdateCooldownUI()
        {
            for (int i = 0; i < cooldownImages.Length; i++)
            {
                if (cooldownImages[i] != null)
                {
                    float fill = GetCooldownProgress(i);
                    cooldownImages[i].fillAmount = fill;

                    ManageJoystickState(i, fill > 0f);
                }
            }
        }

        private void ManageJoystickState(int joystickIndex, bool isOnCooldown)
        {
            if (joystickIndex >= 0 && joystickIndex < joysticks.Length && joysticks[joystickIndex] != null)
            {
                if (previousCooldownStates[joystickIndex] != isOnCooldown)
                {
                    joysticks[joystickIndex].enabled = !isOnCooldown;

                    JoystickUIHandler joystickHandler = joysticks[joystickIndex].GetComponent<JoystickUIHandler>();
                    if (joystickHandler == null)
                    {
                        joystickHandler = joysticks[joystickIndex].GetComponentInParent<JoystickUIHandler>();
                    }

                    if (joystickHandler != null)
                    {
                        joystickHandler.enabled = !isOnCooldown;
                    }

                    previousCooldownStates[joystickIndex] = isOnCooldown;
                }
            }
        }

        public float GetCooldownProgress(int projectileIndex)
        {
            if (projectileIndex < 0 || projectileIndex >= shootCooldowns.Length)
                return 0f;
            float elapsed = Time.time - lastShootTimes[projectileIndex];
            return Mathf.Clamp01(1f - (elapsed / shootCooldowns[projectileIndex]));
        }


        public bool CanShoot(int projectileIndex)
        {
            if (projectileIndex < 0 || projectileIndex >= shootCooldowns.Length)
                return false;
            return Time.time - lastShootTimes[projectileIndex] >= shootCooldowns[projectileIndex];
        }

        public void RegisterShoot(int projectileIndex)
        {
            if (projectileIndex >= 0 && projectileIndex < lastShootTimes.Length)
            {
                lastShootTimes[projectileIndex] = Time.time;
            }
        }

        public JoystickInputAim GetJoystick(int index)
        {
            if (index >= 0 && index < joysticks.Length)
                return joysticks[index];
            return null;
        }

        public int GetJoysticksCount()
        {
            return joysticks.Length;
        }
    }
}
