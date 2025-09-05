using System;
using System.Collections;
using Client.Gameplay;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        [SerializeField] private Transform playerBase;
        
        private CharacterController _controller;
        private EnemyProjectileShooter _shooter;
        private int _projectilesLength;
        public bool canAttack = true;
        
        private void Awake()
        {
            GameplayEvents.TransitionToSecondPhaseEvent.AddListener(OnChangeToSecondPhase);
        }

        void Start()
        {
            _controller = GetComponent<CharacterController>();
            _shooter = GetComponent<EnemyProjectileShooter>();
            _projectilesLength = _shooter.GetProjectilesLength();
        }

        private void Update()
        {
            _controller.SimpleMove(Vector3.zero);
        }

        private void OnDestroy()
        {
            GameplayEvents.TransitionToSecondPhaseEvent.RemoveListener(OnChangeToSecondPhase);
        }

        private void OnChangeToSecondPhase()
        {
            StartCoroutine(nameof(StartAttacking));
        }

        private IEnumerator StartAttacking()
        {
            while (canAttack)
            {
                transform.LookAt(playerBase.position, Vector3.up);

                _shooter.TryShoot(Random.Range(0, _projectilesLength));
                
                yield return new WaitForSeconds(Random.Range(2f, 4f));
            }

            yield break;
        }
    }
}