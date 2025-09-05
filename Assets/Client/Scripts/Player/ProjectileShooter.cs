using Client.Cats;
using Client.Effect;
using Client.UIGameplay;
using UnityEngine;
using Client.Audio;
using Client.Animation;

namespace Client.Player
{
    public class ProjectileShooter : MonoBehaviour
    {
        private ActionHandler actionHandler;
        private ShootPreviewController shootPreview;
        private ShootCooldownUI shootCooldownUI;

        [Header("References")] [SerializeField]
        private Transform shootTransform;
        
        [SerializeField] private PlayerAnimationController animationController;

        [SerializeField] private GameObject[] projectilePrefabs = new GameObject[3];


        void Start()
        {
            actionHandler = FindAnyObjectByType<ActionHandler>();
            if (actionHandler != null)
            {
                shootPreview = actionHandler.GetShootPreview();
                shootCooldownUI = actionHandler.GetShootCooldownUI();
            }
        }

        public bool TryShoot(int projectileIndex)
        {
            if (projectileIndex < 0 || projectileIndex >= projectilePrefabs.Length)
                return false;
            if (shootCooldownUI != null && !shootCooldownUI.CanShoot(projectileIndex))
                return false;

            if (shootCooldownUI != null)
                shootCooldownUI.RegisterShoot(projectileIndex);

            AudioConstants.SetSfxVolume(1f);
            AudioConstants.PlaySound("sfx_throw");
            PerformShoot();
            LaunchProjectile(projectileIndex);
            return true;
        }

        private void PerformShoot()
        {
            EffectSpawner.Instance.PlayEffect(shootTransform, EffectType.Shoot);
            
            if (animationController != null)
            {
                animationController.UpdateShootAnimation();
            }
        }

        private void LaunchProjectile(int projectileIndex)
        {
            if (projectilePrefabs[projectileIndex] && shootTransform)
            {
                Vector3 shootPosition = shootTransform.position;
                Quaternion shootRotation = shootTransform.rotation;
                GameObject gameObject = Instantiate(projectilePrefabs[projectileIndex], shootPosition, shootRotation);
                Vector3 initialVelocity = shootPreview.GetInitialVelocity();
                CatProjectile projectile = gameObject.GetComponent<CatProjectile>();
                if (projectile != null)
                {
                    projectile.Launch(initialVelocity);
                }
            }
        }
    }
}
