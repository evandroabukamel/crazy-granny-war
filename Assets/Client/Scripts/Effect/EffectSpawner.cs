using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Client.Effect
{
    public class EffectSpawner : MonoBehaviour
    {
        private static EffectSpawner _instance;

        [Header("Effect Settings")] [SerializeField]
        private EffectData[] effects;

        // Dictionary para lookup O(1) 
        private Dictionary<EffectType, EffectData> effectsDict;

        public static EffectSpawner Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindAnyObjectByType<EffectSpawner>();

                    if (_instance == null)
                    {
                        GameObject go = new GameObject("EffectSpawner");
                        _instance = go.AddComponent<EffectSpawner>();
                        DontDestroyOnLoad(go);
                    }
                }

                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeEffectsDictionary();
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }

        private void InitializeEffectsDictionary()
        {
            effectsDict = new Dictionary<EffectType, EffectData>();

            if (effects != null)
            {
                for (int i = 0; i < effects.Length; i++)
                {
                    if (effects[i] != null && effects[i].prefab != null)
                    {
                        effectsDict[effects[i].effectType] = effects[i];
                    }
                }
            }
        }

        public void PlayEffect(Transform origin, EffectType effectType, float lifeTime = -1f, bool autoDisable = true)
        {
            EffectData effectData = GetEffectData(effectType);
            if (effectData == null) return;

            GameObject vfx = SimpleVFXPool.Instance.GetFromPool(effectData.prefab);

            Transform vfxTransform = vfx.transform;
            vfxTransform.position = origin.position;
            vfxTransform.rotation = origin.rotation;
            vfx.SetActive(true);

            if (autoDisable)
            {
                float finalLifetime = lifeTime > 0 ? lifeTime : effectData.defaultLifetime;
                StartCoroutine(ReturnAfterSeconds(vfx, effectData.prefab, finalLifetime));
            }
        }

        private EffectData GetEffectData(EffectType effectType)
        {
            if (effectsDict == null) InitializeEffectsDictionary();

            effectsDict.TryGetValue(effectType, out EffectData effectData);
            return effectData;
        }

        private IEnumerator ReturnAfterSeconds(GameObject instance, GameObject prefab, float delay)
        {
            yield return new WaitForSeconds(delay);
            SimpleVFXPool.Instance.ReturnToPool(instance, prefab);
        }
    }
}
