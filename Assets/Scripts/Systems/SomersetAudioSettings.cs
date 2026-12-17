// tip: tab8-playlist — persist Sound / Music toggles across launches; SoftPromote Persist untouched.
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Session + PlayerPrefs audio toggles. Sound is game SFX (AudioListener).
    /// Music is the Tab 8 playlist and ignores listener volume so the two stay independent.
    /// </summary>
    public static class SomersetAudioSettings
    {
        public const string SoundPrefsKey = "SomersetSoundOn";
        public const string MusicPrefsKey = "SomersetMusicOn";

        public static bool SoundEnabled { get; private set; } = true;
        public static bool MusicEnabled { get; private set; } = true;

        static bool loaded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Boot()
        {
            Load();
            ApplyListener();
        }

        public static void Load()
        {
            SoundEnabled = PlayerPrefs.GetInt(SoundPrefsKey, 1) != 0;
            MusicEnabled = PlayerPrefs.GetInt(MusicPrefsKey, 1) != 0;
            loaded = true;
        }

        public static void EnsureLoaded()
        {
            if (!loaded) Load();
        }

        public static void SetSoundEnabled(bool on)
        {
            EnsureLoaded();
            SoundEnabled = on;
            PlayerPrefs.SetInt(SoundPrefsKey, on ? 1 : 0);
            PlayerPrefs.Save();
            ApplyListener();
        }

        public static void SetMusicEnabled(bool on)
        {
            EnsureLoaded();
            MusicEnabled = on;
            PlayerPrefs.SetInt(MusicPrefsKey, on ? 1 : 0);
            PlayerPrefs.Save();
            MusicPlaylistPlayer.NotifyMusicToggle();
        }

        public static void ToggleSound() => SetSoundEnabled(!SoundEnabled);
        public static void ToggleMusic() => SetMusicEnabled(!MusicEnabled);

        public static void ApplyListener()
        {
            EnsureLoaded();
            AudioListener.volume = SoundEnabled ? 1f : 0f;
        }

        public static string SoundLabel() => SoundEnabled ? "Sound: On" : "Sound: Off";
        public static string MusicLabel() => MusicEnabled ? "Music: On" : "Music: Off";
    }
}
