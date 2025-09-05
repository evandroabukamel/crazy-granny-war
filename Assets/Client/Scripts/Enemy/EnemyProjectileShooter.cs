using Client.Cats;
using Client.Effect;
using UnityEngine;

namespace Client.Enemy
{
    public class EnemyProjectileShooter : MonoBehaviour
    {
        [Header("References")] //
        [SerializeField] private Transform shootTransform;

        [SerializeField] private GameObject[] projectilePrefabs = new GameObject[3];
        [SerializeField] private float fixedForce = 18f;
        
        private Transform _transform;
        private float _angle = 45f;
        
        private void Awake()
        {
            _transform = transform;
        }

        public bool TryShoot(int projectileIndex)
        {
            if (projectileIndex < 0 || projectileIndex >= projectilePrefabs.Length)
                return false;
            
            PerformShoot();
            LaunchProjectile(projectileIndex);
            return true;
        }

        public int GetProjectilesLength() => projectilePrefabs.Length;

        private void PerformShoot()
        {
            EffectSpawner.Instance.PlayEffect(shootTransform, EffectType.Shoot);
        }

        private void LaunchProjectile(int projectileIndex)
        {
            if (projectilePrefabs[projectileIndex] && shootTransform)
            {
                Vector3 shootPosition = shootTransform.position;
                Quaternion shootRotation = shootTransform.rotation;
                GameObject gameObject = Instantiate(projectilePrefabs[projectileIndex], shootPosition, shootRotation);
                Vector3 initialVelocity = GetInitialVelocity();
                CatProjectile projectile = gameObject.GetComponent<CatProjectile>();
                if (projectile != null)
                {
                    projectile.Launch(initialVelocity);
                }
            }
        }
        
        private Vector3 GetInitialVelocity()
        {
            var randAngleX = Random.Range(-.5f, .5f);
            var randAngleY = Random.Range(0f, .65f);
            _angle = Mathf.Lerp(20f, 70f, Mathf.InverseLerp(-1f, 1f, randAngleY));
            Vector3 direction = Quaternion.Euler(0, randAngleX * 60f, 0) * _transform.forward;
            float angleRad = _angle * Mathf.Deg2Rad;
            float v0 = fixedForce;
            return direction * Mathf.Cos(angleRad) * v0 + Vector3.up * Mathf.Sin(angleRad) * v0;
        }
    }
}