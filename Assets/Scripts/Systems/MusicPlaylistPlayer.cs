// tip: tab8-playlist — one playlist plays on the main menu and church pews; SoftPromote Persist untouched.
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// DontDestroyOnLoad Tab 8 playlist. Same list on the boot/escape menu and church pews.
    /// Pauses during AutoBattle so combat SFX stay clear.
    /// </summary>
    public class MusicPlaylistPlayer : MonoBehaviour
    {
        public static MusicPlaylistPlayer Instance;

        AudioSource source;
        MusicPlaylistProfile profile;
        int trackIndex;
        bool pausedForBattle;
        bool pausedForMute;
        bool playlistFinished;
        bool wasPlayingHere;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void AutoSpawn()
        {
            EnsureExists();
        }

        public static MusicPlaylistPlayer EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = Object.FindFirstObjectByType<MusicPlaylistPlayer>();
            if (existing != null)
            {
                Instance = existing;
                existing.EnsureBuilt();
                return existing;
            }

            var go = new GameObject("MusicPlaylistPlayer");
            DontDestroyOnLoad(go);
            var player = go.AddComponent<MusicPlaylistPlayer>();
            player.EnsureBuilt();
            return player;
        }

        public static void NotifyMusicToggle()
        {
            EnsureExists()?.ApplyMusicToggle();
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            DontDestroyOnLoad(gameObject);
            EnsureBuilt();
        }

        void OnEnable()
        {
            EnsureBuilt();
            ReloadProfile();
        }

        void Update()
        {
            EnsureBuilt();
            SomersetAudioSettings.EnsureLoaded();
            SomersetAudioSettings.ApplyListener();

            bool shouldPlay = ShouldPlayHere();
            if (!shouldPlay)
            {
                if (source != null && source.isPlaying)
                {
                    source.Pause();
                    pausedForBattle = true;
                }
                wasPlayingHere = false;
                return;
            }

            if (!wasPlayingHere)
            {
                ReloadProfile();
                wasPlayingHere = true;
            }

            ApplyMusicToggle();
            if (!SomersetAudioSettings.MusicEnabled) return;

            if (profile == null) ReloadProfile();
            if (profile == null || profile.PlayableCount() <= 0) return;
            if (playlistFinished && profile.loopPlaylist)
                playlistFinished = false;
            if (playlistFinished && !profile.loopPlaylist) return;

            if (pausedForBattle && source != null && source.clip != null)
            {
                source.UnPause();
                pausedForBattle = false;
                return;
            }

            if (source != null && !source.isPlaying)
                PlayCurrentOrAdvance();
        }

        void EnsureBuilt()
        {
            if (source == null)
            {
                source = gameObject.GetComponent<AudioSource>();
                if (source == null) source = gameObject.AddComponent<AudioSource>();
            }
            source.playOnAwake = false;
            source.loop = false;
            source.spatialBlend = 0f;
            source.ignoreListenerVolume = true;
            source.ignoreListenerPause = true;
            source.dopplerLevel = 0f;
        }

        void ReloadProfile()
        {
            profile = MusicPlaylistProfile.Load();
            profile?.EnsureLists();
            profile?.RematerializeFromPaths();
            if (profile != null && trackIndex >= profile.PlayableCount())
                trackIndex = 0;
        }

        bool ShouldPlayHere()
        {
            var menu = MainMenuUI.Instance ?? Object.FindFirstObjectByType<MainMenuUI>();
            if (menu != null && menu.IsMenuOrParchmentVisible)
                return true;

            var loop = DemonKnightCompatApi.ResolveLoop();
            if (loop == null) loop = Object.FindFirstObjectByType<GameLoopManager>();
            if (loop != null && loop.currentPhase == GamePhase.TownRecruit)
                return true;

            // Boot with no campaign yet: keep the menu playlist running.
            if (loop == null) return true;
            return false;
        }

        void ApplyMusicToggle()
        {
            EnsureBuilt();
            SomersetAudioSettings.EnsureLoaded();
            if (source == null) return;
            float vol = profile != null ? Mathf.Clamp01(profile.volume) : 0.55f;
            source.volume = SomersetAudioSettings.MusicEnabled ? vol : 0f;
            source.mute = !SomersetAudioSettings.MusicEnabled;
            if (!SomersetAudioSettings.MusicEnabled && source.isPlaying)
            {
                source.Pause();
                pausedForMute = true;
            }
            else if (SomersetAudioSettings.MusicEnabled && pausedForMute && pausedForBattle == false && !playlistFinished && source.clip != null && !source.isPlaying && ShouldPlayHere())
            {
                source.UnPause();
                pausedForMute = false;
            }
            else if (SomersetAudioSettings.MusicEnabled)
                pausedForMute = false;
        }

        void PlayCurrentOrAdvance()
        {
            if (profile == null) return;
            profile.EnsureLists();
            int n = profile.PlayableCount();
            if (n <= 0) return;
            if (trackIndex < 0 || trackIndex >= n) trackIndex = 0;

            AudioClip clip = profile.GetPlayableTrack(trackIndex);
            if (clip == null)
            {
                trackIndex = (trackIndex + 1) % n;
                return;
            }

            source.clip = clip;
            ApplyMusicToggle();
            source.Play();
            trackIndex++;
            if (trackIndex >= n)
            {
                trackIndex = 0;
                if (!profile.loopPlaylist)
                    playlistFinished = true;
            }
        }
    }
}
