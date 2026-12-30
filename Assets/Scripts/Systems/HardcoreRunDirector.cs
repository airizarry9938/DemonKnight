// tip: hardcore-profile-story — wave 10 asks to save the warband, then win screen, closing story, credits; SoftPromote Persist untouched.
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Hardcore run end. A successful 10th wave asks whether to save the warband.
    /// Unsaved warbands are lost. Then win screen → closing story → credits.
    /// </summary>
    public class HardcoreRunDirector : MonoBehaviour
    {
        public static HardcoreRunDirector Instance;

        GameObject root;
        TextMeshProUGUI bodyText;
        Button yesButton;
        Button noButton;
        Button continueButton;
        Action pendingChoice;
        bool busy;

        public static HardcoreRunDirector EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<HardcoreRunDirector>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }
            var go = new GameObject("HardcoreRunDirector");
            DontDestroyOnLoad(go);
            return go.AddComponent<HardcoreRunDirector>();
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) { Destroy(gameObject); return; }
        }

        void OnApplicationQuit()
        {
            if (PlayerProfileStore.IsRunActive)
                SettleLossOrAbandon(showMenu: false);
        }

        public void BeginWaveTenVictory(int wavesCleared, int goldEarned)
        {
            if (busy) return;
            busy = true;
            EnsureUi();
            ShowSaveQuestion(wavesCleared, goldEarned);
        }

        public void SettleLossOrAbandon(bool showMenu)
        {
            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            int purse = loop?.townUI != null ? loop.townUI.playerGold : PlayerPrefs.GetInt("SomersetHardcorePurse", 0);
            if (PlayerProfileStore.IsRunActive)
                PlayerProfileStore.SettleRunGold(purse, won: false);
            WarbandAutosave.ClearAllRunFiles();
            loop?.recruitedParty?.Clear();
            if (showMenu)
            {
                var menu = MainMenuUI.EnsureExists();
                menu?.ShowMenu(boot: true);
            }
        }

        void ShowSaveQuestion(int wavesCleared, int goldEarned)
        {
            EnsureUi();
            root.SetActive(true);
            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            int living = ConquestWarbandExport.CollectLivingWarband(loop).Count;
            bodyText.text =
                "<b>SOMERSET HELD</b>\n\n"
                + "Wave " + wavesCleared + " is won. This hardcore run is over.\n"
                + "Living warband: " + living + ".\n\n"
                + "Save this warband for the conquest game?\n"
                + "If you finish without saving, this warband is lost forever.";
            SetButtons(saveAsk: true, continueLabel: null);
            yesButton.onClick.RemoveAllListeners();
            noButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(() => OnSaveChoice(true, wavesCleared, goldEarned));
            noButton.onClick.AddListener(() => OnSaveChoice(false, wavesCleared, goldEarned));
        }

        void OnSaveChoice(bool save, int wavesCleared, int goldEarned)
        {
            string extra = "";
            if (save)
            {
                var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
                if (ConquestWarbandExport.TrySaveWarband(loop, out string path, out int n))
                    extra = "Warband saved (" + n + " units).\n" + path;
                else
                    extra = "Warband save failed. The warband is lost.";
            }
            else
            {
                extra = "Warband not saved. Those knights are lost forever.";
            }

            var loopEnd = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            int purse = loopEnd?.townUI != null ? loopEnd.townUI.playerGold : 0;
            int banked = PlayerProfileStore.IsRunActive
                ? PlayerProfileStore.SettleRunGold(purse, won: true)
                : 0;
            WarbandAutosave.ClearAllRunFiles();
            ShowWinScreen(wavesCleared, goldEarned, banked, extra);
        }

        void ShowWinScreen(int wavesCleared, int goldEarned, int banked, string extra)
        {
            EnsureUi();
            root.SetActive(true);
            var p = PlayerProfileStore.Current;
            bodyText.text =
                "<b>VICTORY — THE 10th WAVE</b>\n\n"
                + extra + "\n\n"
                + "Wave gold this fight: +" + goldEarned + "g\n"
                + "Earned gold banked to profile: +" + banked + "g\n"
                + "Profile bank: " + p.goldBank + "g\n"
                + "Runs won: " + p.runsWon + "\n\n"
                + "The winning vigil ends. Closing story follows.";
            SetButtons(saveAsk: false, continueLabel: "Continue");
            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(PlayClosingThenCredits);
        }

        void PlayClosingThenCredits()
        {
            if (root != null) root.SetActive(false);
            StoryModeRuntime.EnsureExists().PlayClosing(() =>
            {
                StoryModeRuntime.EnsureExists().PlayCredits(FinishToMenu);
            });
        }

        void FinishToMenu()
        {
            busy = false;
            if (root != null) root.SetActive(false);
            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (loop != null)
            {
                loop.pendingMidRunWaveVictory = false;
                loop.recruitedParty?.Clear();
                if (loop.battlefieldArenaObj != null) loop.battlefieldArenaObj.SetActive(false);
                if (loop.townCanvasObj != null) loop.townCanvasObj.SetActive(true);
            }
            MerlinResurrectionManager.Instance?.HideVictoryOverlayForHardcoreEnd();
            var menu = MainMenuUI.EnsureExists();
            menu?.ShowMenu(boot: true);
            Debug.Log("[DemonKnight] Hardcore wave-10 end → credits → menu.");
        }

        void EnsureUi()
        {
            if (root != null) return;
            root = new GameObject("HardcoreRunEndCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30500;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dim.transform.SetParent(root.transform, false);
            Stretch(dim.GetComponent<RectTransform>());
            dim.GetComponent<Image>().color = new Color(0.05f, 0.04f, 0.06f, 0.96f);

            var textGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(root.transform, false);
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.16f, 0.28f);
            trt.anchorMax = new Vector2(0.84f, 0.86f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            bodyText = textGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = 30f;
            bodyText.alignment = TextAlignmentOptions.Top;
            bodyText.color = new Color(0.94f, 0.88f, 0.7f);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            bodyText.raycastTarget = false;

            yesButton = MakeButton(root.transform, "SaveWarbandYes", "Save Warband", new Vector2(-160f, 80f));
            noButton = MakeButton(root.transform, "SaveWarbandNo", "Do Not Save", new Vector2(160f, 80f));
            continueButton = MakeButton(root.transform, "WinContinue", "Continue", new Vector2(0f, 80f));
            root.SetActive(false);
        }

        void SetButtons(bool saveAsk, string continueLabel)
        {
            if (yesButton != null) yesButton.gameObject.SetActive(saveAsk);
            if (noButton != null) noButton.gameObject.SetActive(saveAsk);
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(!saveAsk);
                var tmp = continueButton.GetComponentInChildren<TextMeshProUGUI>();
                if (tmp != null && !string.IsNullOrEmpty(continueLabel)) tmp.text = continueLabel;
            }
        }

        static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(260f, 52f);
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.24f, 0.3f, 0.22f, 1f);
            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            Stretch(labelGo.GetComponent<RectTransform>());
            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 22f;
            tmp.raycastTarget = false;
            return go.GetComponent<Button>();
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
