using Client.Player;
using UnityEngine;
using Client.Audio;
using Client.Effect;

namespace Client.BuildingMaterials
{
    /// <summary>
    /// This script must be attached to the pieces of materials that are spread in the area for the player to collect.
    /// </summary>
    public class CollectablePiece : MonoBehaviour
    {
        [SerializeField] protected MaterialTypes materialType;
        [SerializeField] protected Transform topAttachPoint;
        
        private void OnPickUp()
        {
            switch (materialType)
            {
                case MaterialTypes.Wood:
                    MaterialCollector.Singleton.AddWood(this);
                    break;
                case MaterialTypes.Stone:
                    MaterialCollector.Singleton.AddStone(this);
                    break;
                case MaterialTypes.Metal:
                    MaterialCollector.Singleton.AddMetal(this);
                    break;
                case MaterialTypes.Glass:
                    MaterialCollector.Singleton.AddGlass(this);
                    break;
            }
        }

        public Transform GetTopAttachPoint() => topAttachPoint;

        protected void OnTriggerEnter(Collider other)
        {
            if (MaterialCollector.Singleton == null) return;

            if (!other.gameObject.CompareTag("Player")) return;
            
            if (MaterialCollector.Singleton.IsStackFull()) return;
            
            Debug.Log($"Collected 1 {GetType()}");
            
            OnPickUp();

            AudioConstants.SetSfxVolume(1f);
            AudioConstants.PlaySound("sfx_collect");
            EffectSpawner.Instance.PlayEffect(transform, EffectType.Collect);
            
            // TODO: play collect animation

            //StartCoroutine(nameof(CleanUp), 2000);
            
            // TODO: move to wagon effect
            // StartCoroutine(nameof(ModeToWagon), 200);
        }

        private void CleanUp()
        {
            Destroy(gameObject);
        }

        private void ModeToWagon()
        {
            
        }
    }
}