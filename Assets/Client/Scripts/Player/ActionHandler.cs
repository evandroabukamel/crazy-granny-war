using Client.Animation;
using Client.Effect;
using Client.UIGameplay;
using UnityEngine;

namespace Client.Player
{
    public class ActionHandler : MonoBehaviour
    {
        [Header("Class References")] [SerializeField]
        private ProjectileShooter projectileShooter;

        [SerializeField] private ShootCooldownUI shootCooldownUI;
        [SerializeField] private ShootPreviewController shootPreview;
        [SerializeField] private Transform conffetiTransform;

        private int _selectedProjectileIndex = 0;
        private JoystickInputAim _activeJoystick;
        private PlayerAnimationController _animationController;


        void Start()
        {
            _activeJoystick = shootCooldownUI?.GetJoystick(0);
        }

        void Update()
        {
            shootCooldownUI?.UpdateCooldownUI();

            if (shootPreview != null && _activeJoystick != null && _activeJoystick.enabled)
            {
                shootPreview.SetJoystickInput(_activeJoystick.aimInput);
                if (_activeJoystick.aimInput.magnitude > 0.1f)
                {
                    float rotationY = _activeJoystick.aimInput.x * 60f;
                    projectileShooter.transform.rotation = Quaternion.Euler(0, rotationY, 0);
                }
            }
        }

        public void OnShootStartWithIndex(int projectileIndex)
        {
            // Obter o joystick através do ShootCooldownUI
            var joystick = shootCooldownUI?.GetJoystick(projectileIndex);

            // Só permitir se o joystick não estiver em cooldown
            if (projectileIndex >= 0 && projectileIndex < shootCooldownUI.GetJoysticksCount() &&
                joystick != null && joystick.enabled)
            {
                _selectedProjectileIndex = projectileIndex;
                _activeJoystick = joystick;
                shootPreview?.ShowPreview();
            }
        }

        public void OnShootEndWithIndex(int projectileIndex)
        {
            // Só tentar disparar se o joystick estiver habilitado
            if (_activeJoystick != null && _activeJoystick.enabled)
            {
                if (projectileShooter.TryShoot(projectileIndex))
                {
                    shootPreview?.HidePreview();
                }
            }
        }

        public ShootPreviewController GetShootPreview()
        {
            return shootPreview;
        }

        public ShootCooldownUI GetShootCooldownUI()
        {
            return shootCooldownUI;
        }
    }
}
