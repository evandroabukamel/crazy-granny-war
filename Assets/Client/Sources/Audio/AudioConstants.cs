namespace Client.Audio
{
    public static class AudioConstants
    {
        public const string SfxButtonPress = "sfx_button_press";
        public const string SfxButtonRollover = "sfx_button_rollover";
        public const string SfxCatExplosion = "sfx_cat_explosion";
        public const string SfxCatImpact = "sfx_cat_impact";
        public const string SfxCollect = "sfx_collect";
        public const string SfxThrow = "sfx_throw";
        public const string MusicMenu = "music_menu";
        public const string MusicGameplay = "music_gameplay";


        // Helper methods for easy audio playback
        public static void PlaySound(string soundKey)
        {
            AudioManager.Instance?.PlaySound(soundKey);
        }

        public static void PlayMusic(string musicKey, float fadeTime = 0.5f)
        {
            AudioManager.Instance?.PlayMusic(musicKey, fadeTime);
        }

        public static void StopMusic(float fadeTime = 0.5f)
        {
            AudioManager.Instance?.StopMusic(fadeTime);
        }
        
         // Volume control methods
        public static void SetMusicVolume(float volume)
        {
            AudioManager.Instance?.SetVolume(volume);
        }
        
        public static void SetSfxVolume(float volume)
        {
            AudioManager.Instance?.SetSfxVolume(volume);
        }
        
        public static void SetMasterVolume(float volume)
        {
           // AudioManager.Instance?.SetMasterVolume(volume);
        }
    }
}