using System.Collections.Generic;
using Client.BuildingMaterials;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Gameplay
{
    /// <summary>
    /// This script must be attached to a match game object.
    /// It is responsible for spawning the materials on the ground.
    /// </summary>
    public class MaterialSpawner : MonoBehaviour
    {
        public static MaterialSpawner Singleton;

        [SerializeField] private List<Transform> spawnPositions;
        [SerializeField] private CollectablePiece glassPiece;
        [SerializeField] private CollectablePiece metalPiece;
        [SerializeField] private CollectablePiece stonePiece;
        [SerializeField] private CollectablePiece woodPiece;
        [SerializeField] private int chanceForGlass = 10;
        [SerializeField] private int chanceForMetal = 20;
        [SerializeField] private int chanceForStone = 40;
        [SerializeField] private int chanceForWood = 100;
        
        private void Awake()
        {
            if (Singleton == null)
            {
                Singleton = this;
            }
            
            GameplayEvents.TransitionToSecondPhaseEvent.AddListener(OnChangeToSecondPhase);
        }

        private void OnDestroy()
        {
            Singleton = null;
            GameplayEvents.TransitionToSecondPhaseEvent.RemoveListener(OnChangeToSecondPhase);
        }

        private void OnChangeToSecondPhase()
        {
            gameObject.SetActive(false);    
        }
        
        private void Start()
        {
            for (var i = 0; i < spawnPositions.Count; i++)
            {
                var randPiece = Random.Range(0, chanceForWood);
                var pieceToSpawn = glassPiece;
                if (randPiece >= chanceForGlass && randPiece < chanceForMetal)
                {
                    pieceToSpawn = metalPiece;
                }
                else if (randPiece >= chanceForMetal && randPiece < chanceForStone)
                {
                    pieceToSpawn = stonePiece;
                }
                else if (randPiece >= chanceForStone)
                {
                    pieceToSpawn = woodPiece;
                }
                
                Instantiate(pieceToSpawn, spawnPositions[i].position, Random.rotation, transform);
            }
        }
    }
}