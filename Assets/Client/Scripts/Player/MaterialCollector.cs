using System.Collections.Generic;
using Client.BuildingMaterials;
using Client.Gameplay;
using Client.UIGameplay;
using UnityEngine;

namespace Client.Player
{
    /// <summary>
    /// This script must me attached to the Player game object.
    /// It controls the materials they collect on the map.
    /// </summary>
    public class MaterialCollector : MonoBehaviour
    {
        public static MaterialCollector Singleton;

        [SerializeField] protected GameObject wagonGameObject;
        [SerializeField] protected Transform stackAttachPoint; // Put this empty game object in the player to start the stack.

        private int _woodAmount;
        private int _stoneAmount;
        private int _metalAmount;
        private int _glassAmount;
        private List<MaterialTypes> _materialStack;
        private List<CollectablePiece> _piecesStack;
        
        public const int StackLimit = 10;

        private void Awake()
        {
            if (Singleton == null)
            {
                Singleton = this;
            }

            _materialStack = new List<MaterialTypes>(StackLimit);
            _piecesStack = new List<CollectablePiece>(StackLimit);
            
            GameplayEvents.TransitionToSecondPhaseEvent.AddListener(OnChangeToSecondPhase);
        }
        
        private void OnDestroy()
        {
            Singleton = null;
            GameplayEvents.TransitionToSecondPhaseEvent.RemoveListener(OnChangeToSecondPhase);
        }

        private void OnChangeToSecondPhase()
        {
            enabled = false;
            stackAttachPoint.gameObject.SetActive(false);
            wagonGameObject.SetActive(false);
        }

        public bool IsStackFull() => _materialStack.Count == StackLimit;

        public bool IsStackEmpty() => _materialStack.Count == 0;

        public void AddWood(CollectablePiece pieceObj)
        {
            if (IsStackFull()) return;
            
            _woodAmount++;
            _materialStack.Add(MaterialTypes.Wood);
            GameUI.Singleton.SetMaterialStackCount(_materialStack.Count);

            PlacePieceObjOnStack(pieceObj);
        }

        public void AddStone(CollectablePiece pieceObj)
        {
            if (IsStackFull()) return;

            _stoneAmount++;
            _materialStack.Add(MaterialTypes.Stone);
            GameUI.Singleton.SetMaterialStackCount(_materialStack.Count);

            PlacePieceObjOnStack(pieceObj);
        }

        public void AddMetal(CollectablePiece pieceObj)
        {
            if (IsStackFull()) return;

            _metalAmount++;
            _materialStack.Add(MaterialTypes.Metal);
            GameUI.Singleton.SetMaterialStackCount(_materialStack.Count);

            PlacePieceObjOnStack(pieceObj);
        }

        public void AddGlass(CollectablePiece pieceObj)
        {
            if (IsStackFull()) return;

            _glassAmount++;
            _materialStack.Add(MaterialTypes.Glass);
            GameUI.Singleton.SetMaterialStackCount(_materialStack.Count);

            PlacePieceObjOnStack(pieceObj);
        }

        private void PlacePieceObjOnStack(CollectablePiece pieceObj)
        {
            pieceObj.transform.SetParent(stackAttachPoint);
            
            pieceObj.transform.position = _piecesStack.Count == 0
                ? stackAttachPoint.position
                : _piecesStack[^1].GetTopAttachPoint().position;
            
            pieceObj.transform.localRotation = _piecesStack.Count == 0
                ? stackAttachPoint.localRotation
                : _piecesStack[^1].GetTopAttachPoint().localRotation;
            
            _piecesStack.Add(pieceObj);
        }

        public int GetWood() => _woodAmount;

        public int GetStone() => _stoneAmount;

        public int GetMetal() => _metalAmount;

        public int GetGlass() => _glassAmount;

        /// <summary>
        /// Consume material from player stack and show animation.
        /// </summary>
        public void ConsumeMaterial(MaterialTypes materialType, int amount, Vector3 target)
        {
            int amountConsumed = 0;

            for (var i = _materialStack.Count-1; i >= 0; i--)
            {
                if (amountConsumed == amount) break;
                if (_materialStack[i] != materialType) continue;

                switch (materialType)
                {
                    case MaterialTypes.Wood:
                        _woodAmount -= amount;
                        break;
                    case MaterialTypes.Stone:
                        _stoneAmount -= amount;
                        break;
                    case MaterialTypes.Metal:
                        _metalAmount -= amount;
                        break;
                    case MaterialTypes.Glass:
                        _glassAmount -= amount;
                        break;
                }
                
                _materialStack.RemoveAt(i);
                Destroy(_piecesStack[i].gameObject);
                _piecesStack.RemoveAt(i);
                amountConsumed++;
                GameUI.Singleton.SetMaterialStackCount(_materialStack.Count);

                // TODO: animate material usage with a bit delay between each other.
            }

            RebuildPiecesObjStack();
        }

        private void RebuildPiecesObjStack()
        {
            if (_piecesStack.Count > 0)
            {
                _piecesStack[0].gameObject.SetActive(false);
                _piecesStack[0].transform.position = stackAttachPoint.position;
                _piecesStack[0].transform.localRotation = stackAttachPoint.localRotation;
                _piecesStack[0].gameObject.SetActive(true);
            }
            
            for (var i = 1; i < _piecesStack.Count; i++)
            {
                _piecesStack[i].gameObject.SetActive(false);
                _piecesStack[i].transform.position = _piecesStack[i-1].GetTopAttachPoint().position;
                _piecesStack[i].transform.localRotation = _piecesStack[i-1].GetTopAttachPoint().localRotation;
                _piecesStack[i].gameObject.SetActive(true);
            }
        }

        public Transform GetStackAttachPoint() => stackAttachPoint;

    }
}