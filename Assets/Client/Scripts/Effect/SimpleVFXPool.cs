using UnityEngine;
using System.Collections.Generic;

namespace Client.Effect
{
    public class SimpleVFXPool : MonoBehaviour
    {
        public static SimpleVFXPool Instance;

        private Dictionary<GameObject, Queue<GameObject>> pool = new();

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public GameObject GetFromPool(GameObject prefab)
        {
            if (!pool.ContainsKey(prefab))
                pool[prefab] = new Queue<GameObject>();

            if (pool[prefab].Count > 0)
            {
                var obj = pool[prefab].Dequeue();
                return obj;
            }
            else
            {
                return Instantiate(prefab);
            }
        }

        public void ReturnToPool(GameObject obj, GameObject prefab)
        {
            if (obj == null) return;
            
            obj.SetActive(false);
            if (!pool.ContainsKey(prefab))
                pool[prefab] = new Queue<GameObject>();
            pool[prefab].Enqueue(obj);
        }
    }
}