using UnityEngine;

namespace Client.Effect
{
    [System.Serializable]
    public class EffectData
    {
        public EffectType effectType;
        public GameObject prefab;
        public float defaultLifetime = 1f;
    }
}