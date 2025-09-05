using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Client.Audio
{
    [Serializable]
    public class SoundPool
    {
        public string key;
        public List<AudioClip> clips = new();
    }
    
    public class AudioBank : ScriptableObject
    {
        [Header("Audio Clips")]
        [SerializeField] public List<SoundPool> soundPools = new();
        [SerializeField] public SerializedDictionary<string, AudioClip> musics = new();
        [SerializeField] public SerializedDictionary<string, AudioClip> sounds = new();
    }
}