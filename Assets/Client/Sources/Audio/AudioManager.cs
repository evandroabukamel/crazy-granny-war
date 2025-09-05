using System.Collections.Generic;
using Client.Persistence;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Client.Audio
{
    /// <summary>
    /// Simple audio system to manage VFX and music.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        
        [Header("Audio Sources")]
        [SerializeField] AudioSource musicSource;
        [SerializeField] AudioSource sfxSource;

        [Header("Audio Settings")]
        [SerializeField] AudioBank bank;

        [Header("Volume Settings")]
        [Range(0f, 1f)]
        [SerializeField] float volume = 0.5f;
        
        private string _currentMusicType = "";
        private readonly Dictionary<string, List<AudioClip>> _soundPoolDict = new();
        
        protected void Awake()
        {
            // Singleton pattern
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
            
            InitializeAudio();
            
            ResetMusicEnabled();
            ResetSoundEnabled();
        }

        public bool IsSoundEnabled()
        {
            return !sfxSource.mute;
        }

        public bool IsMusicEnabled()
        {
            return !musicSource.mute;
        }

        public void SetSoundEnabled(bool enabled)
        {
            DevicePersistence.SoundEnabled = enabled;
            ResetSoundEnabled();
        }

        public void SetMusicEnabled(bool enabled)
        {
            DevicePersistence.MusicEnabled = enabled;
            ResetMusicEnabled();
        }

        private void ResetMusicEnabled()
        {
            musicSource.mute = !DevicePersistence.MusicEnabled;
        }

        private void ResetSoundEnabled()
        {
            sfxSource.mute = !DevicePersistence.SoundEnabled;
        }

        private void InitializeAudio()
        {
            if (bank.soundPools != null)
            {
                foreach (var pool in bank.soundPools)
                {
                    if (!_soundPoolDict.ContainsKey(pool.key))
                    {
                        _soundPoolDict[pool.key] = pool.clips;
                    }
                    else
                    {
                        Debug.LogWarning($"Duplicate sound type: {pool.key}");
                    }
                }
            }

            if (bank.sounds != null)
            {
                foreach (var (soundKey, soundClip) in bank.sounds)
                {
                    if (!_soundPoolDict.ContainsKey(soundKey))
                    {
                        _soundPoolDict[soundKey] = new List<AudioClip>();
                    }
                
                    _soundPoolDict[soundKey].Add(soundClip);
                }
            }
        }

        #region Music Controls

        /// <summary>
        /// Play music of the specified type
        /// </summary>
        public void PlayMusic(string key, float fadeTime = 0.5f)
        {
            if (_currentMusicType == key && musicSource.isPlaying)
            {
                return;
            }
            
            if (!bank.musics.TryGetValue(key, out var clipToPlay))
            {
                Debug.LogWarning($"Music {key} not found");
                return;
            }

            _currentMusicType = key;
            
            if (fadeTime > 0)
            {
                StartCoroutine(FadeMusicAndPlay(clipToPlay, fadeTime));
            }
            else
            {
                musicSource.clip = clipToPlay;
                musicSource.Play();
            }
        }

        /// <summary>
        /// Stop currently playing music
        /// </summary>
        public void StopMusic(float fadeTime = 0.5f)
        {
            StartCoroutine(FadeMusicOut(fadeTime));
            _currentMusicType = "";
        }

        /// <summary>
        /// Pause currently playing music
        /// </summary>
        public void Pause()
        {
            if (musicSource.isPlaying)
            {
                musicSource.Pause();
            }
        }

        /// <summary>
        /// Resume paused music
        /// </summary>
        public void Resume()
        {
            if (!musicSource.isPlaying)
            {
                musicSource.UnPause();
            }
        }

        /// <summary>
        /// Set the music volume
        /// </summary>
        public void SetVolume(float volume)
        {
            this.volume = Mathf.Clamp01(volume);
            musicSource.volume = volume;
        }

        /// <summary>
        /// Set the sound effects volume
        /// </summary>
        public void SetSfxVolume(float volume)
        {
            var clampedVolume = Mathf.Clamp01(volume);
            sfxSource.volume = clampedVolume;
        }

        System.Collections.IEnumerator FadeMusicAndPlay(AudioClip newClip, float fadeTime)
        {
            // Fade out current music if playing
            if (musicSource.isPlaying)
            {
                yield return FadeMusicOut(fadeTime);
            }

            // Set the new clip and play
            musicSource.clip = newClip;
            musicSource.volume = 0f;
            musicSource.Play();

            // Fade in new music
            float time = 0;
            while (time < fadeTime)
            {
                musicSource.volume = Mathf.Lerp(0, volume, time / fadeTime);
                time += Time.deltaTime;
                yield return null;
            }

            musicSource.volume = volume;
        }

        System.Collections.IEnumerator FadeMusicOut(float fadeTime)
        {
            float startVolume = musicSource.volume;
            float time = 0;

            while (time < fadeTime)
            {
                musicSource.volume = Mathf.Lerp(startVolume, 0, time / fadeTime);
                time += Time.deltaTime;
                yield return null;
            }

            musicSource.volume = 0;
            musicSource.Stop();
        }

        #endregion

        #region Sound Effect Controls

        /// <summary>
        /// Play a random sound effect from the specified type pool
        /// </summary>
        public void PlaySound(string key)
        {
            if (!_soundPoolDict.ContainsKey(key) || _soundPoolDict[key].Count == 0)
            {
                Debug.LogWarning($"No sounds assigned for type: {key}");
                return;
            }

            var randomIndex = Random.Range(0, _soundPoolDict[key].Count);
            var clipToPlay = _soundPoolDict[key][randomIndex];
            PlaySound(clipToPlay);
        }

        /// <summary>
        /// Play a specific sound effect
        /// </summary>
        public void PlaySound(AudioClip clip)
        {
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        #endregion
    }
}
