// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — opening and closing story as video or scripted unit events; SoftPromote Persist untouched.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

namespace ArthurianAutobattler
{
    public enum StoryPlaybackMode
    {
        Video = 0,
        ScriptedEvents = 1
    }

    [Serializable]
    public class StoryUnitEvent
    {
        public string speakerName = "Townsfolk";
        public string unitType = "Peasant";
        public int pewSeatIndex;
        public string action = "speak";
        public string line = "";
        public float durationSec = 3f;
    }

    [Serializable]
    public class StorySequenceData
    {
        public int mode;
        public string videoAssetPath = "";
        public List<StoryUnitEvent> events = new List<StoryUnitEvent>();
    }

    [Serializable]
    public class StoryModeData
    {
        public string format = "somerset-story-mode";
        public int schemaVersion = 1;
        public StorySequenceData opening = new StorySequenceData();
        public StorySequenceData closing = new StorySequenceData();
        public string creditsText = StoryModeRuntime.DefaultCredits;
    }

    /// <summary>
    /// Loads Architect-authored story JSON and plays opening / closing sequences.
    /// </summary>
    public class StoryModeRuntime : MonoBehaviour
    {
        public const string ResourcesName = "SomersetStoryMode";
        public const string FileName = "SomersetStoryMode.json";
        public const string DefaultCredits =
            "LAST KNIGHTS OF SOMERSET\n\n"
            + "A Somerset church vigil.\n"
            + "Warband, pews, and rain.\n\n"
            + "Thank you for holding the churchyard.";

        public static StoryModeRuntime Instance;
        public static string PreviewWhich
        {
            get => PlayerPrefs.GetString("SomersetStoryPreview", "");
            set
            {
                PlayerPrefs.SetString("SomersetStoryPreview", value ?? "");
                PlayerPrefs.Save();
            }
        }

        GameObject root;
        RawImage videoImage;
        TextMeshProUGUI bodyText;
        Button skipButton;
        VideoPlayer videoPlayer;
        RenderTexture videoRt;
        Action onFinished;
        bool playing;
        bool skipRequested;

        public static string PersistentPath =>
            Path.Combine(Application.persistentDataPath, FileName);

        public static string EditorResourcesPath =>
            Path.Combine(Application.dataPath, "Resources", FileName);

        public static StoryModeData Load()
        {
            try
            {
                if (File.Exists(PersistentPath))
                {
                    var fromDisk = JsonUtility.FromJson<StoryModeData>(File.ReadAllText(PersistentPath));
                    if (fromDisk != null) return Ensure(fromDisk);
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Story persistent load: " + ex.Message);
            }

            var ta = Resources.Load<TextAsset>(ResourcesName);
            if (ta != null && !string.IsNullOrEmpty(ta.text))
            {
                try
                {
                    var fromRes = JsonUtility.FromJson<StoryModeData>(ta.text);
                    if (fromRes != null) return Ensure(fromRes);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[DemonKnight] Story Resources load: " + ex.Message);
                }
            }
            return Ensure(DefaultStory());
        }

        public static void Save(StoryModeData data)
        {
            data = Ensure(data);
            string json = JsonUtility.ToJson(data, true);
            try { File.WriteAllText(PersistentPath, json); }
            catch (Exception ex) { Debug.LogWarning("[DemonKnight] Story persistent save: " + ex.Message); }
#if UNITY_EDITOR
            try
            {
                string dir = Path.Combine(Application.dataPath, "Resources");
                Directory.CreateDirectory(dir);
                File.WriteAllText(Path.Combine(dir, FileName), json);
            }
            catch (Exception ex) { Debug.LogWarning("[DemonKnight] Story Resources save: " + ex.Message); }
#endif
        }

        static StoryModeData Ensure(StoryModeData data)
        {
            data ??= DefaultStory();
            data.opening ??= new StorySequenceData();
            data.closing ??= new StorySequenceData();
            data.opening.events ??= new List<StoryUnitEvent>();
            data.closing.events ??= new List<StoryUnitEvent>();
            if (string.IsNullOrEmpty(data.creditsText)) data.creditsText = DefaultCredits;
            if (data.opening.events.Count == 0 && data.opening.mode == (int)StoryPlaybackMode.ScriptedEvents)
                data.opening = DefaultStory().opening;
            if (data.closing.events.Count == 0 && data.closing.mode == (int)StoryPlaybackMode.ScriptedEvents)
                data.closing = DefaultStory().closing;
            return data;
        }

        public static StoryModeData DefaultStory()
        {
            return new StoryModeData
            {
                opening = new StorySequenceData
                {
                    mode = (int)StoryPlaybackMode.ScriptedEvents,
                    events = new List<StoryUnitEvent>
                    {
                        new StoryUnitEvent { speakerName = "Arch-Priest", unitType = "Priest", pewSeatIndex = 0, action = "speak", line = "Rain drums the Somerset church. Count the pews. Hold the tax meeting.", durationSec = 3.5f },
                        new StoryUnitEvent { speakerName = "Cumberland Exile", unitType = "Warrior", pewSeatIndex = 4, action = "enter", line = "Demons broke Cumberland. Britain still burns beyond these walls.", durationSec = 3.5f },
                        new StoryUnitEvent { speakerName = "King Arthur", unitType = "Knight", pewSeatIndex = 8, action = "speak", line = "Merlin is missing. Rally the pews. Hold the churchyard.", durationSec = 3.5f }
                    }
                },
                closing = new StorySequenceData
                {
                    mode = (int)StoryPlaybackMode.ScriptedEvents,
                    events = new List<StoryUnitEvent>
                    {
                        new StoryUnitEvent { speakerName = "Merlin", unitType = "Merlin", pewSeatIndex = 0, action = "speak", line = "Somerset held. Camelot still bleeds. The reconquest war begins.", durationSec = 3.5f },
                        new StoryUnitEvent { speakerName = "Warband", unitType = "Knight", pewSeatIndex = 12, action = "rally", line = "The last knights keep their names, their scars, and the road ahead.", durationSec = 3.5f }
                    }
                },
                creditsText = DefaultCredits
            };
        }

        public static StoryModeRuntime EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<StoryModeRuntime>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }
            var go = new GameObject("StoryModeRuntime");
            DontDestroyOnLoad(go);
            return go.AddComponent<StoryModeRuntime>();
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) { Destroy(gameObject); return; }
        }

        void Start()
        {
            if (!string.IsNullOrEmpty(PreviewWhich))
            {
                string which = PreviewWhich;
                PreviewWhich = "";
                if (string.Equals(which, "closing", StringComparison.OrdinalIgnoreCase))
                    PlayClosing(null);
                else
                    PlayOpening(null);
            }
        }

        public bool IsPlaying => playing;

        public void PlayOpening(Action finished) => PlaySequence(Load().opening, "OPENING", finished);

        public void PlayClosing(Action finished) => PlaySequence(Load().closing, "CLOSING", finished);

        public void PlayCredits(Action finished)
        {
            EnsureUi();
            StopVideo();
            playing = true;
            skipRequested = false;
            onFinished = finished;
            if (videoImage != null) videoImage.gameObject.SetActive(false);
            if (bodyText != null)
            {
                bodyText.gameObject.SetActive(true);
                bodyText.text = Load().creditsText;
            }
            root.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(HoldThenFinish(6f));
        }

        void PlaySequence(StorySequenceData seq, string title, Action finished)
        {
            EnsureUi();
            seq ??= new StorySequenceData();
            playing = true;
            skipRequested = false;
            onFinished = finished;
            root.SetActive(true);
            StopAllCoroutines();
            if (seq.mode == (int)StoryPlaybackMode.Video && !string.IsNullOrEmpty(seq.videoAssetPath))
                StartCoroutine(PlayVideo(seq.videoAssetPath, title));
            else
                StartCoroutine(PlayEvents(seq, title));
        }

        IEnumerator PlayVideo(string assetPath, string title)
        {
            if (bodyText != null)
            {
                bodyText.gameObject.SetActive(true);
                bodyText.text = title;
            }
            VideoClip clip = ResolveClip(assetPath);
            if (clip == null)
            {
                if (bodyText != null)
                    bodyText.text = title + "\n\nVideo missing:\n" + assetPath + "\n\nEsc / Skip to continue.";
                yield return HoldThenFinish(3f);
                yield break;
            }
            if (videoImage != null) videoImage.gameObject.SetActive(true);
            EnsureVideoPlayer();
            videoPlayer.clip = clip;
            videoPlayer.Play();
            float guard = 0f;
            while (!skipRequested && videoPlayer != null && (videoPlayer.isPlaying || guard < 0.4f))
            {
                guard += Time.unscaledDeltaTime;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
                    skipRequested = true;
                yield return null;
            }
            StopVideo();
            Finish();
        }

        IEnumerator PlayEvents(StorySequenceData seq, string title)
        {
            if (videoImage != null) videoImage.gameObject.SetActive(false);
            var events = seq.events ?? new List<StoryUnitEvent>();
            if (events.Count == 0)
            {
                if (bodyText != null) bodyText.text = title + "\n\n(No story events authored.)";
                yield return HoldThenFinish(2f);
                yield break;
            }
            for (int i = 0; i < events.Count; i++)
            {
                if (skipRequested) break;
                var ev = events[i] ?? new StoryUnitEvent();
                if (bodyText != null)
                {
                    bodyText.gameObject.SetActive(true);
                    bodyText.text = title + "  ·  " + (i + 1) + "/" + events.Count
                                    + "\n\n<b>" + (ev.speakerName ?? "Unit") + "</b>  ("
                                    + (ev.unitType ?? "") + " · pew " + ev.pewSeatIndex
                                    + " · " + (ev.action ?? "speak") + ")\n\n"
                                    + (ev.line ?? "");
                }
                float wait = Mathf.Clamp(ev.durationSec, 0.6f, 12f);
                float t = 0f;
                while (t < wait && !skipRequested)
                {
                    t += Time.unscaledDeltaTime;
                    if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
                        skipRequested = true;
                    yield return null;
                }
            }
            Finish();
        }

        IEnumerator HoldThenFinish(float seconds)
        {
            float t = 0f;
            while (t < seconds && !skipRequested)
            {
                t += Time.unscaledDeltaTime;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Space))
                    skipRequested = true;
                yield return null;
            }
            Finish();
        }

        void Finish()
        {
            playing = false;
            StopVideo();
            if (root != null) root.SetActive(false);
            var cb = onFinished;
            onFinished = null;
            cb?.Invoke();
        }

        void EnsureUi()
        {
            if (root != null) return;
            root = new GameObject("StoryModeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 31000;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dim.transform.SetParent(root.transform, false);
            Stretch(dim.GetComponent<RectTransform>());
            dim.GetComponent<Image>().color = new Color(0.04f, 0.03f, 0.05f, 0.96f);

            var videoGo = new GameObject("StoryVideo", typeof(RectTransform), typeof(RawImage));
            videoGo.transform.SetParent(root.transform, false);
            Stretch(videoGo.GetComponent<RectTransform>());
            videoImage = videoGo.GetComponent<RawImage>();
            videoImage.raycastTarget = false;
            videoGo.SetActive(false);

            var textGo = new GameObject("StoryText", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(root.transform, false);
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.12f, 0.18f);
            trt.anchorMax = new Vector2(0.88f, 0.88f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            bodyText = textGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = 32f;
            bodyText.alignment = TextAlignmentOptions.TopJustified;
            bodyText.color = new Color(0.93f, 0.88f, 0.72f);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            bodyText.raycastTarget = false;

            var skipGo = new GameObject("SkipStory", typeof(RectTransform), typeof(Image), typeof(Button));
            skipGo.transform.SetParent(root.transform, false);
            var srt = skipGo.GetComponent<RectTransform>();
            srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0f);
            srt.pivot = new Vector2(0.5f, 0f);
            srt.sizeDelta = new Vector2(200f, 48f);
            srt.anchoredPosition = new Vector2(0f, 28f);
            skipGo.GetComponent<Image>().color = new Color(0.28f, 0.22f, 0.14f, 1f);
            skipButton = skipGo.GetComponent<Button>();
            var skipLabelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            skipLabelGo.transform.SetParent(skipGo.transform, false);
            Stretch(skipLabelGo.GetComponent<RectTransform>());
            var skipTmp = skipLabelGo.GetComponent<TextMeshProUGUI>();
            skipTmp.text = "Skip";
            skipTmp.alignment = TextAlignmentOptions.Center;
            skipTmp.fontSize = 22f;
            skipTmp.raycastTarget = false;
            skipButton.onClick.AddListener(() => skipRequested = true);
            root.SetActive(false);
        }

        void EnsureVideoPlayer()
        {
            if (videoPlayer == null)
            {
                videoPlayer = gameObject.GetComponent<VideoPlayer>() ?? gameObject.AddComponent<VideoPlayer>();
                videoPlayer.playOnAwake = false;
                videoPlayer.isLooping = false;
                videoPlayer.renderMode = VideoRenderMode.RenderTexture;
                videoPlayer.audioOutputMode = VideoAudioOutputMode.Direct;
            }
            if (videoRt == null)
                videoRt = new RenderTexture(1920, 1080, 0);
            videoPlayer.targetTexture = videoRt;
            if (videoImage != null) videoImage.texture = videoRt;
        }

        void StopVideo()
        {
            if (videoPlayer != null && videoPlayer.isPlaying) videoPlayer.Stop();
        }

        static VideoClip ResolveClip(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return null;
            var clip = Resources.Load<VideoClip>(Path.GetFileNameWithoutExtension(assetPath));
            if (clip != null) return clip;
#if UNITY_EDITOR
            clip = UnityEditor.AssetDatabase.LoadAssetAtPath<VideoClip>(assetPath);
            if (clip != null) return clip;
#endif
            return null;
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
