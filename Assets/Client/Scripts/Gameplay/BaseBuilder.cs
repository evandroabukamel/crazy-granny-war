using System.Collections.Generic;
using Client.BuildingMaterials;
using Client.BuildingParts;
using Client.Player;
using UnityEngine;

namespace Client.Gameplay
{
    [RequireComponent(typeof(SpriteRenderer), typeof(Collider))]
    public class BaseBuilder : MonoBehaviour
    {
        [Tooltip("Building parts must be added in order from bottom to top, otherwise, it will fall apart.")]
        [SerializeField] private List<BuildingPart> buildingParts;
        // [SerializeField] private List<CollectablePiece> piecesStash;
        
        private bool _canBuild = true;

        private void Awake()
        {
            GameplayEvents.TransitionToSecondPhaseEvent.AddListener(OnChangeToSecondPhase);
        }

        private void OnDestroy()
        {
            GameplayEvents.TransitionToSecondPhaseEvent.RemoveListener(OnChangeToSecondPhase);
        }

        private void OnChangeToSecondPhase()
        {
            gameObject.SetActive(false);    
        }
        
        protected void OnTriggerEnter(Collider other)
        {
            if (MaterialCollector.Singleton == null) return;
            
            if (!other.gameObject.CompareTag("Player")) return;
            
            if (buildingParts.Count == 0) return;

            if (!_canBuild) return;

            _canBuild = true;

            do
            {
                if (buildingParts.Count == 0) return;
                
                var buildingPart = buildingParts[0];

                Debug.Log($"Building {buildingPart.GetType()}");

                var materialType = buildingPart.GetMaterialType();
                var cost = buildingPart.GetCostToBuild();
                var amountMaterialInStack = 0;
                
                switch (materialType)
                {
                    case MaterialTypes.Glass:
                        amountMaterialInStack = MaterialCollector.Singleton.GetGlass();
                        break;
                    case MaterialTypes.Metal:
                        amountMaterialInStack = MaterialCollector.Singleton.GetMetal();
                        break;
                    case MaterialTypes.Stone:
                        amountMaterialInStack = MaterialCollector.Singleton.GetStone();
                        break;
                    case MaterialTypes.Wood:
                        amountMaterialInStack = MaterialCollector.Singleton.GetWood();
                        break;
                }
                
                if (cost > amountMaterialInStack)
                {
                    _canBuild = false;
                    return;
                }

                MaterialCollector.Singleton.ConsumeMaterial(materialType, cost, buildingPart.transform.position);
                buildingPart.Construct();
                buildingParts.RemoveAt(0);
                
                // TODO: play consume animation

                //StartCoroutine(nameof(ConsumeMaterialEffect), 200);
            } while (!MaterialCollector.Singleton.IsStackEmpty());
        }

        private void OnTriggerExit(Collider other)
        {
            _canBuild = true;
        }
    }
}