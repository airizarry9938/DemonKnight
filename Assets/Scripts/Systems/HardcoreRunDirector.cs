// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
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
        Button replaceButton;
        Button refuseButton;
        Action pendingChoice;
        bool busy;
        int pendingWaves;
        int pendingWaveGold;
        WarbandGradeResult pendingGrade;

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
            pendingWaves = wavesCleared;
            pendingWaveGold = goldEarned;
            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            pendingGrade = WarbandGrade.GradeRun(loop);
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
                + WarbandGrade.FormatBreakdown(pendingGrade) + "\n\n"
                + "Save this warband for the conquest game?\n"
                + "If you finish without saving, this warband is lost forever.";
            SetButtons(saveAsk: true, continueLabel: null, replaceAsk: false);
            yesButton.onClick.RemoveAllListeners();
            noButton.onClick.RemoveAllListeners();
            yesButton.onClick.AddListener(() => OnSaveChoice(true, wavesCleared, goldEarned));
            noButton.onClick.AddListener(() => OnSaveChoice(false, wavesCleared, goldEarned));
        }

        void OnSaveChoice(bool save, int wavesCleared, int goldEarned)
        {
            string extra = "";
            if (save && PlayerProfileStore.CollectionIsFull)
            {
                ShowReplaceQuestion();
                return;
            }
            if (save)
            {
                var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
                if (ConquestWarbandExport.TrySaveWarband(loop, pendingGrade, false, out string path, out int n))
                    extra = "Warband saved (" + n + " units, grade " + pendingGrade.letter + ").\n" + path;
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

        void ShowReplaceQuestion()
        {
            EnsureUi();
            root.SetActive(true);
            var oldest = PlayerProfileStore.OldestSavedWarband();
            string oldestLine = oldest != null
                ? (oldest.gradeLetter ?? "—") + " · " + oldest.unitCount + " units · " + (oldest.rosterSummary ?? "")
                : "(unknown)";
            bodyText.text =
                "<b>GALLERY FULL</b>\n\n"
                + "The warband collection holds " + PlayerProfileStore.WarbandCollectionCap + " saved warbands.\n"
                + "Replace the oldest saved warband?\n\n"
                + "Oldest: " + oldestLine + "\n\n"
                + "If you refuse, this new warband is lost forever.\n"
                + "Gallery viewing and delete cannot continue a run.";
            SetButtons(saveAsk: false, continueLabel: null, replaceAsk: true);
            replaceButton.onClick.RemoveAllListeners();
            refuseButton.onClick.RemoveAllListeners();
            replaceButton.onClick.AddListener(() => FinishSaveAfterReplace(true));
            refuseButton.onClick.AddListener(() => FinishSaveAfterReplace(false));
        }

        void FinishSaveAfterReplace(bool replace)
        {
            string extra;
            if (replace)
            {
                var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
                if (ConquestWarbandExport.TrySaveWarband(loop, pendingGrade, true, out string path, out int n))
                    extra = "Oldest warband replaced. Saved " + n + " units, grade " + pendingGrade.letter + ".\n" + path;
                else
                    extra = "Replace failed. The warband is lost.";
            }
            else
            {
                extra = "Collection full. This warband was not saved and is lost forever.";
            }
            var loopEnd = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            int purse = loopEnd?.townUI != null ? loopEnd.townUI.playerGold : 0;
            int banked = PlayerProfileStore.IsRunActive
                ? PlayerProfileStore.SettleRunGold(purse, won: true)
                : 0;
            WarbandAutosave.ClearAllRunFiles();
            ShowWinScreen(pendingWaves, pendingWaveGold, banked, extra);
        }

        void ShowWinScreen(int wavesCleared, int goldEarned, int banked, string extra)
        {
            EnsureUi();
            root.SetActive(true);
            var p = PlayerProfileStore.Current;
            bodyText.text =
                "<b>VICTORY — THE 10th WAVE</b>\n\n"
                + WarbandGrade.FormatBreakdown(pendingGrade) + "\n\n"
                + extra + "\n\n"
                + "Wave gold this fight: +" + goldEarned + "g\n"
                + "Earned gold banked to profile: +" + banked + "g\n"
                + "Profile bank: " + p.goldBank + "g\n"
                + "Runs won: " + p.runsWon + "\n\n"
                + "The winning vigil ends. Closing story follows.";
            SetButtons(saveAsk: false, continueLabel: "Continue", replaceAsk: false);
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
            replaceButton = MakeButton(root.transform, "ReplaceOldest", "Replace Oldest", new Vector2(-160f, 80f));
            refuseButton = MakeButton(root.transform, "RefuseSave", "Refuse Save", new Vector2(160f, 80f));
            root.SetActive(false);
        }

        void SetButtons(bool saveAsk, string continueLabel, bool replaceAsk)
        {
            if (yesButton != null) yesButton.gameObject.SetActive(saveAsk);
            if (noButton != null) noButton.gameObject.SetActive(saveAsk);
            if (replaceButton != null) replaceButton.gameObject.SetActive(replaceAsk);
            if (refuseButton != null) refuseButton.gameObject.SetActive(replaceAsk);
            if (continueButton != null)
            {
                continueButton.gameObject.SetActive(!saveAsk && !replaceAsk);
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
