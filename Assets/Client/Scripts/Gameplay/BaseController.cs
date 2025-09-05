using System.Collections;
using Client.BuildingParts;
using Client.Menu;
using UnityEngine;
using Client.UIGameplay;

namespace Client.Gameplay
{
    public class BaseController : MonoBehaviour
    {
        [SerializeField] private BaseSide baseSide;
        
        private int _basePartsAlive = 0;
        private BuildingPart[] _buildingParts;

        private void Awake()
        {
            _buildingParts = GetComponentsInChildren<BuildingPart>();

            for (var i = 0; i < _buildingParts.Length; i++)
            {
                if (_buildingParts[i] is CompostPart) continue;

                _basePartsAlive++;
            }
            
            GameplayEvents.TransitionToSecondPhaseEvent.AddListener(OnChangeToSecondPhase);
            GameplayEvents.MatchFinishEvent.AddListener(OnMatchFinished);
        }
        
        private void OnDestroy()
        {
            GameplayEvents.TransitionToSecondPhaseEvent.RemoveListener(OnChangeToSecondPhase);
            GameplayEvents.MatchFinishEvent.AddListener(OnMatchFinished);
        }

        private void OnChangeToSecondPhase()
        {
            StartCoroutine(nameof(CheckBaseIntegrity));
        }

        private void OnMatchFinished()
        {
            if (SceneController.Instance == null) return;
            
            if (baseSide == BaseSide.Player)
            {
                SceneController.Instance.playerBaseSize = _basePartsAlive;
            }
            else
            {
                SceneController.Instance.enemyBaseSize = _basePartsAlive;
            }
        }

        private IEnumerator CheckBaseIntegrity()
        {
            while (_basePartsAlive > 0)
            {
                _basePartsAlive = 0;
                for (var i = 0; i < _buildingParts.Length; i++)
                {
                    if (_buildingParts[i] == null) continue;
                    if (_buildingParts[i] is CompostPart) continue;

                    if (!_buildingParts[i].IsPartAlive()) continue;

                    _basePartsAlive++;
                }

                yield return new WaitForSeconds(1f);
            }
            
            // TODO: this base is destroyed;
            if (SceneController.Instance != null)
            {
                SceneController.Instance.winMatch = baseSide == BaseSide.Enemy;
                GameUI.Singleton.ShowGameResults();
            }
        }

        public BaseSide GetSide() => baseSide;

        public bool IsBaseDestroyed() => _basePartsAlive <= 0;
    }
}