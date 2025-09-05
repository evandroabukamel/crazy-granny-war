using System.Collections;
using Client.BuildingMaterials;
using Client.Menu;
using UnityEngine;

namespace Client.BuildingParts
{
    public class BuildingPart : MonoBehaviour
    {
        [Header("Constructed part")] //
        [SerializeField] protected MaterialTypes materialType;
        [SerializeField] protected int maxHealth;
        [SerializeField] protected Material constructionMaterial;

        [Header("Blueprint")] //
        [SerializeField] protected bool isBlueprint;
        [SerializeField] protected int costToBuild;
        [SerializeField] protected Material blueprintMaterial;
        
        protected MeshRenderer meshRenderer;
        protected new Collider collider;
        protected Rigidbody rigidBody;
        protected bool IsAlive = true;
        
        protected virtual void Awake()
        {
            if (this is CompostPart) return;
            
            meshRenderer = GetComponent<MeshRenderer>();
            collider = GetComponent<Collider>();
            rigidBody = GetComponent<Rigidbody>();

            if (isBlueprint)
            {
                ChangeToBlueprint();
            }
            else
            {
                ChangeToConstruction();
            }
        }

        public bool IsPartAlive() => IsAlive;

        public void ChangeToBlueprint()
        {
            if (this is CompostPart) return;
            
            meshRenderer.material = blueprintMaterial;
            collider.enabled = false;
            rigidBody.isKinematic = true;
        }

        public void ChangeToConstruction()
        {
            if (this is CompostPart) return;
            
            meshRenderer.material = constructionMaterial;
            collider.enabled = true;
            rigidBody.isKinematic = false;
        }

        private void OnCollisionEnter(Collision other)
        {
            if (SceneController.Instance.firstPhase) return;
            
            if (other.relativeVelocity.magnitude > 1f)
            {
                StartCoroutine(nameof(DestroyPart));
            }
        }

        private IEnumerator DestroyPart()
        {
            IsAlive = false;
            
            yield return new WaitForSeconds(3f);

            Destroy(gameObject);
        }

        #region Blueprint

        public MaterialTypes GetMaterialType() => materialType;

        public int GetCostToBuild() => costToBuild;
        
        public virtual void Construct()
        {
            ChangeToConstruction();
        }

        #endregion
    }
}
