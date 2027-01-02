// tip: menu-esc-parish-help — keyboard Esc closes ParishLedgerHelp before the main menu; SoftPromote Persist untouched.
// tip: menu-esc-church-panel — keyboard Esc uses AnyFloatingModalOpen; the always-on church unit panel does not block the main menu; SoftPromote Persist untouched.
// tip: church-panel-heart-clear — Options Left/Right keeps the unit panel and heart below the secondary bar; SoftPromote Persist untouched.
// tip: church-pew-mainview-layout — Options chooses church unit panel Left or Right and persists with the other options; SoftPromote Persist untouched.
// tip: battle-flip-removal — battle Flip Good / Flip Evil HUD buttons are gone; automatic good/evil facing stays; SoftPromote Persist untouched.
// tip: battle-action-hud — unit battle actions sit far top-right at 17pt; combat legend sits top-left; SoftPromote Persist untouched.
// tip: victory-screen-layout — wave victory matches the five-panel sketch; larger titles and End Run / Next Night; SoftPromote Persist untouched.
// tip: church-caption-bar — parish captions sit on a compact bottom-left HUD bar; SoftPromote Persist untouched.
// tip: mainmenu-object-cs0104 — MainMenuUI qualifies UnityEngine.Object beside using System (CS0104); profile, banner, Options, and hotkeys stay; SoftPromote Persist untouched.
// tip: main-menu-options — Load/Create profile and Options live on the main menu; church actions use saved hotkeys; SoftPromote Persist untouched.
// tip: panel-pew-info-toggle — panel open/close/switch keeps church pew size; Warband Info toggles selected unit info; SoftPromote Persist untouched.
// tip: pew-exit-size — leaving the pew area keeps ChurchBackground and pew size; SoftPromote Persist untouched.
// tip: hub-menu-pew-size — hub menu hover and hub menu selection leave the church pew scene the same size; SoftPromote Persist untouched.
// tip: church-pew-hover-only — unit info hover works only on main church pews; open panels stay until X, Esc, or close; SoftPromote Persist untouched.
// tip: church-warband-info-split — church hover keeps its own pew info dock; warband info stays on the warband panel; SoftPromote Persist untouched.
// tip: warband-panel-freeze — warband Info sits beside the pew box; church pews and formation units stay readable; SoftPromote Persist untouched.
// tip: new-game-profile — New Game creates or loads a named profile before the church run; SoftPromote Persist untouched.
// tip: warband-details-info — warband list stays; selecting a unit opens details / FRONT / BACK / Info; SoftPromote Persist untouched.
// tip: battle-moves-after-wave1 — wave 2+ battle legend and unit moves keep playing after the first fight; SoftPromote Persist untouched.
// tip: drawstorymodetab-compile — Story Mode tab 11 DrawStoryModeTab compiles on ArthurianArtArchitectWindow; SoftPromote Persist untouched.
// tip: missing-profile-types — profile types compile from GameDataTypes so the thief-intel-stop Force Sync host can restore CS0103; SoftPromote Persist untouched.
// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — hardcore profile, conquest warband export, Story Mode tab; SoftPromote Persist untouched.
// tip: warband-hp-persist — recruited warband units keep remaining HP across waves; priest and victory-card heals carry forward; SoftPromote Persist untouched.
// tip: units-panel-close — units popup stays closed unless the middle HUD Units button opens it; X and Esc close it; SoftPromote Persist untouched.
// tip: thief-intel-stop — scouted units and wave-victory returnees cannot become thieves; infection-stopped notice once; Free Intel only on waves 1–3; SoftPromote Persist untouched.
// tip: architect-ui-playmode-apply — Force Sync HardRestores GameDataTypes hire members and WarbandAutosave fear-price fields with GameLoop and Church callers; SoftPromote Persist untouched.
// tip: survivors-promotions-scroll — later-wave Survivors lists stay inside the panel; WARBAND PROMOTIONS scrolls in its own panel; SoftPromote Persist untouched.
// tip: church-panels-fear-price — docked unit info stays off pews/HUD/marks; Awards X and Esc close; pew hire prices move with wait, rivalries, and friends; SoftPromote Persist untouched.
// tip: battle-churchyard-scale — fight units keep a readable churchyard fraction of the video; HP bars stay small above sprites; names on hover; SoftPromote Persist untouched.
// tip: battle-world-bounds — fight camera skips NaN/Inf/extreme renderer bounds; Tab 6 sprites keep a finite churchyard size; SoftPromote Persist untouched.
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: battle-unit-scale — fight sprites scale with the churchyard video plane so units stay readable like the Tab 2 layout; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; flash only signals; scout or kill clears; steal recruits new thieves; victory card clears one active thief; SoftPromote Persist untouched.
// tip: fight-layout-on-video — formation slots land on the churchyard video; player ranks stay west and the front row stays east of the back rows; SoftPromote Persist untouched.
// tip: fight-video-screen-fit — battle video and still cover-scale and center on the battle camera so the churchyard fills the screen; SoftPromote Persist untouched.
// tip: fight-video-after-march — March binds or creates BattlefieldArena before the fight video; a missing arena no longer skips Play with no log; SoftPromote Persist untouched.
// tip: enemy-stun — enemy d6 face 6 is Stun; a landed stun skips the targeted player unit's next dice roll turn; SoftPromote Persist untouched.
// tip: pew-change-exclamation — ! above a changed pew sprite until LMB select; SoftPromote Persist untouched.
// tip: fight-video-start-order — March waits for the first copied battle video frame before combat; SoftPromote Persist untouched.
// tip: battle-visualizer-cs0136 — BattlefieldVisualizer FitStillBackgroundToVideoPlane uses distinct videoNativeW/H locals so CS0136 does not block compile; fight video still copies onto a SpriteRenderer; SoftPromote Persist untouched.
// tip: fight-background-video — battle video draws on a SpriteRenderer above the still and behind units; Play starts immediately; SoftPromote Persist untouched.
// tip: pew-bookmark — unit panel Negotiate becomes Bookmark; green pew circle marks important recruits; SoftPromote Persist untouched.
// tip: battle-video-display — battle RenderTexture draws on a world RawImage above the still and behind units; Prepare then Play; SoftPromote Persist untouched.
// tip: fast-force-delete — Force Delete and Diagnose download each script once from the current main SHA, with a short timeout; Diagnose reports first and downloads only when disk is stale; SoftPromote Persist untouched.
// tip: victory-card-text — victory reward cards use readable wrapped copy; long text scrolls inside the card; End Run and Next Night stay clear; SoftPromote Persist untouched.
// tip: safe-mode-ignore — Unity 6.5 GetInstanceID CS0619 uses GetEntityId; pew outline cache and Architect SoftPromote keep the same identity; SoftPromote Persist untouched.
// tip: unity-slow-open — SafeMode OnLoad no longer re-downloads Editor hosts on a healthy later package; SoftPromote Persist untouched.
// tip: panel-cutoff-slowdown — unit panels and news scroll fully; church extras list is not rebuilt every frame; SoftPromote Persist untouched.
// tip: victory-battle-layout — smaller victory buttons and cards, scrolling info panels, extra warband pew list, smaller battle scene and units, HP bars above heads, names on hover; SoftPromote Persist untouched.
// tip: victory-two-cards — each wave victory shows two distinct cards, RNG-shuffled from the full 12-type reward pool; SoftPromote Persist untouched.
// tip: peasant-hit-victory — enemy hits on peasants play Tab 7 Get Hit; won waves show the victory screen; experienced survivors clear settled rivalries; SoftPromote Persist untouched.
// tip: get-hit-slot — incoming hits play Tab 7 Get Hit; dice Block plays Defend; empty Get Hit falls back to Defend; SoftPromote Persist untouched.
// tip: knights-valor — player-facing Full Report hire bonus is Knight's Valor; effect unchanged; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g-clean-orange — no gold on wipe, Pay Bribe +2g, and a cleaner dear-friend orange rim; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: bribe-plus-2g — Pay Bribe charges discounted BribeFee plus 2g extra; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — church town phase stays on Left/Right dock; SoftPromote Persist untouched.
// tip: clean-orange-highlight — cleaner dear-friend orange sprite rim; SoftPromote Persist untouched.
// tip: church-alliances-dice — church town phase stays on Left/Right dock; SoftPromote Persist untouched.
// tip: legends-panel — church HUD Legends opens the panel; SoftPromote Persist untouched.
// tip: hud-purse-legends — church HUD keeps Royal Gold and Legends; SoftPromote Persist untouched.
// tip: hud-horizontal — church HUD bar stays readable; SoftPromote Persist untouched.
// tip: sprite-hug-highlight — rivalry/friend marks hug the body sprite; SoftPromote Persist untouched.
// tip: march-sprite-highlight — dock labels use ASCII; LiberationSans has no U+2713; SoftPromote Persist untouched.
// tip: church-select-dock — Esc menu docks unit info Left / Right only; pews stay put; SoftPromote Persist untouched.
// tip: church-hud-dock — Esc menu docks unit info Left / Right / Bottom; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — Sound and Music toggles on boot menu and Esc menu; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard picker + hidden Thieves tax at March; SoftPromote Persist untouched.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Boot / pause menu: New Game, Continue, Load/Save slots, Restart, Quit,
    /// plus skippable Story / Prologue parchment crawl.
    /// Auto-spawns after scene load even if scene/builder never added it.
    /// Esc always toggles this menu (except during AutoBattle).
    /// tip: fix-church-recruit-inspect — SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — TipLadder companion (GameLoop CS0246); SoftPromote Persist untouched.
    /// tip: fix-church-backdrop-seats — TipLadder MainMenuUI ForceOverwrite companion; SoftPromote Persist untouched.
    /// tip: mainmenuui-full-host — FULL host ~47213 B EnsureEventSystem/ToggleMenu/HandleEscapeKey; SoftPromote Persist untouched.
    /// tip: full-script-tree-sync — FULL MainMenuUI EnsureEventSystem/ToggleMenu/HandleEscapeKey; SoftPromote Persist untouched.
    /// tip: arthurian-menu-recovery — public EnsureEventSystem / HandleEscapeKey / ToggleMenu + BeginFreshCampaign EnsureExists; SoftPromote Persist untouched.
    /// tip: fix-enter-church-full-hosts — BeginFreshCampaign GameLoopManager.EnsureExists when scene missing loop; SoftPromote Persist untouched.
    /// tip: fix-enter-church-silent-boot — suppress before InitializeFreshCampaign; step logs; GameLoop ForceOverwrite FIRST; SoftPromote Persist untouched.
    /// tip: fix-enter-church-trace-force — ShowMenu suppress + stack traces; TipEscape MainMenuUI FIRST; SoftPromote Persist untouched.
    /// tip: fix-enter-church-menu-loop — Enter Church must not re-open Main Menu (FinishParchment re-entry + fresh New Game priced-out abandon).
    /// tip: fix-parchment-enter-church — runtime parchment Enter Church: click belt + Space/Enter + StageLayout soft-fail; SoftPromote Persist untouched.
    /// tip: force-pair-method-def-live / force-tipescape-ensure-pair / force-sync-cs1003-fix / force-ensure-quiet-remap-api / force-church-enter-hardwrite — ForceOverwrite parchment→church path; EnsureEventSystem on Enter Church; SoftPromote Persist untouched.
    /// tip: force-sync-tip-latch / fix-church-enter-remap-reload — parchment Enter Church EventSystem + LoadAll flood / Quiet Remap domain-reload.
    /// tip: fix-menu-eventsystem-raycast — ALL menu buttons dead: Ensure EventSystem + InputModule,
    /// raise canvas above VictoryStar(520)/Resurrection(5000), hide idle victory overlay blockers,
    /// keep GraphicRaycaster / CanvasGroup clickable. SoftPromote Persist untouched (tip hosts).
    /// tip: fix-error-pause-lognoise — demote Play Mode milestone logs (Console Error Pause was freezing Editor).
    /// </summary>
    public class MainMenuUI : MonoBehaviour
    {
        public static MainMenuUI Instance;

        /// <summary>
        /// Must beat VictoryStarBadge nested override (520) and idle ResurrectionCanvas (5000).
        /// PromoteVictoryCanvas uses 32000 so live victory still stacks above the pause menu.
        /// </summary>
        public const int MenuCanvasSortOrder = 29000;

        public GameObject menuRoot;
        public Button newGameButton;
        public Button storyButton;
        public Button continueButton;
        public Button loadGameButton;
        public Button saveGameButton;
        public Button restartButton;
        public Button optionsButton;
        public Button createProfileButton;
        public Button loadProfileButton;
        public Button quitButton;
        public Button closeMenuButton;
        public Button soundToggleButton;
        public Button musicToggleButton;
        public Button dockLeftButton;
        public Button dockRightButton;
        public Button dockBottomButton;
        Button optionsUnitPanelLeftButton;
        Button optionsUnitPanelRightButton;
        public GameObject slotsPanel;
        // tip: difficulty-thieves — Easy / Normal / Hard picker before prologue.
        GameObject difficultyPanel;
        Button easyDiffButton;
        Button normalDiffButton;
        Button hardDiffButton;
        Button difficultyBackButton;
        GameDifficulty pendingDifficulty = GameDifficulty.Normal;
        public Button[] slotLoadButtons = new Button[3];
        public Button[] slotSaveButtons = new Button[3];
        public TextMeshProUGUI[] slotLabels = new TextMeshProUGUI[3];
        public TextMeshProUGUI statusText;
        TextMeshProUGUI activeUserBanner;
        GameObject createProfilePanel;
        GameObject loadProfilePanel;
        GameObject optionsPanel;
        TMP_InputField menuProfileNameField;
        Transform menuLoadListHost;
        TextMeshProUGUI optionsStatusText;
        Button[] hotkeyButtons = new Button[SomersetControlSettings.ActionCount];
        int listeningHotkey = -1;
        Button screenModeButton;
        Button resolutionButton;

        GameObject parchmentRoot;
        TextMeshProUGUI parchmentText;
        Button parchmentEnterButton;
        Button parchmentSkipButton;
        Coroutine parchmentRoutine;
        bool parchmentStartsNewGame;
        // tip: fix-enter-church-menu-loop — guard double FinishParchment (Space/Enter + Button submit).
        bool parchmentClosing;
        bool enteredCampaignFromParchment;
        // tip: fix-enter-church-trace-force — block ShowMenu for a few frames after Enter Church (Merlin/re-entry).
        int showMenuSuppressUntilFrame = -1;
        const string TipEnterChurchFullHosts = "arthurian-menu-recovery";

        private bool slotsAreLoadMode = true;

        /// <summary>True while the boot/Esc menu is showing. Profile create/load and Options stay on this menu.</summary>
        public bool IsMenuOrParchmentVisible =>
            (menuRoot != null && menuRoot.activeSelf)
            || (PlayerProfileSelectUI.Instance != null && PlayerProfileSelectUI.Instance.IsOpen);

        public const string PrologueCrawl =
            "LAST KNIGHTS OF SOMERSET\n\n"
            + "Rain drums the Somerset church. The Arch-Priest counts taxes across fifty-two pews "
            + "while the townsfolk sit wet and weary under guttering candles.\n\n"
            + "A survivor from fallen Cumberland bursts the doors — mud, blood, and news of demons. "
            + "The tax meeting breaks. Aging King Arthur murmurs at the altar, searching for counsel "
            + "that will not come. Merlin is missing.\n\n"
            + "You are that Cumberland exile. Rally the pews. Hold the churchyard. "
            + "Britain still burns beyond these walls.";

        /// <summary>Spawns MainMenuCanvas if missing — called from GameLoop Awake / Church Start / scene load.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoSpawnAfterSceneLoad()
        {
            EnsureExists();
            Debug.Log("[DemonKnight] MainMenuUI AutoSpawnAfterSceneLoad — Esc opens Quit/Restart/New/Load.");
        }

        public static MainMenuUI EnsureExists()
        {
            if (Instance != null)
            {
                Instance.EnsureBuilt();
                return Instance;
            }

            var existing = UnityEngine.Object.FindFirstObjectByType<MainMenuUI>();
            if (existing != null)
            {
                Instance = existing;
                existing.EnsureBuilt();
                return existing;
            }

            var go = new GameObject("MainMenuCanvas");
            var menu = go.AddComponent<MainMenuUI>();
            menu.EnsureBuilt();
            Debug.Log("[DemonKnight] MainMenuUI.EnsureExists — created MainMenuCanvas.");
            return menu;
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) { Destroy(gameObject); return; }
            EnsureBuilt();
        }

        private void Start()
        {
            EnsureBuilt();
            WireButtons();
            ShowMenu(boot: true);
            Debug.Log("[DemonKnight] MainMenuUI Start — menu shown. Esc toggles. Diagnose package must include MainMenuUI.cs.");
        }

        private void Update()
        {
            if (listeningHotkey >= 0)
            {
                CaptureHotkeyListen();
                return;
            }
            if (PlayerProfileSelectUI.Instance != null && PlayerProfileSelectUI.Instance.IsOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                    CancelProfileSelect();
                return;
            }
            if (!Input.GetKeyDown(KeyCode.Escape)) return;
            if (createProfilePanel != null && createProfilePanel.activeSelf)
            {
                HideProfilePanels();
                return;
            }
            if (loadProfilePanel != null && loadProfilePanel.activeSelf)
            {
                HideProfilePanels();
                return;
            }
            if (optionsPanel != null && optionsPanel.activeSelf)
            {
                HideOptionsPanel();
                return;
            }
            HandleEscapeKey();
        }

        /// <summary>Shared by keyboard Esc and HUD Menu Esc button.</summary>
        public void HandleEscapeKey()
        {
            var loop = DemonKnightCompatApi.ResolveLoop();
            if (loop != null && loop.currentPhase == GamePhase.AutoBattle)
            {
                Debug.Log("[DemonKnight] Esc ignored during AutoBattle.");
                return;
            }

            if (listeningHotkey >= 0)
            {
                listeningHotkey = -1;
                RefreshHotkeyLabels();
                return;
            }
            if (createProfilePanel != null && createProfilePanel.activeSelf)
            {
                HideProfilePanels();
                return;
            }
            if (loadProfilePanel != null && loadProfilePanel.activeSelf)
            {
                HideProfilePanels();
                return;
            }
            if (optionsPanel != null && optionsPanel.activeSelf)
            {
                HideOptionsPanel();
                return;
            }
            if (PlayerProfileSelectUI.Instance != null && PlayerProfileSelectUI.Instance.IsOpen)
            {
                CancelProfileSelect();
                return;
            }

            // Close Dice/Legends/Warband first — same priority as HUD menu button.
            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            if (church != null && church.AnyFloatingModalOpen())
            {
                church.CloseFloatingModals();
                Debug.Log("[DemonKnight] Esc → closed floating modal.");
                return;
            }

            ToggleMenu();
        }

        public void ToggleMenu()
        {
            EnsureBuilt();
            var loop = DemonKnightCompatApi.ResolveLoop();
            if (menuRoot != null && menuRoot.activeSelf)
            {
                // At boot with no campaign yet, Esc should not hide without starting.
                if (loop == null || loop.currentPhase == default && !WarbandAutosave.HasAutosave())
                {
                    SetStatus("Pick New Game or Load a slot.");
                    return;
                }
                HideMenu();
                Debug.Log("[DemonKnight] Esc/Menu → Main Menu closed.");
            }
            else
            {
                ShowMenu(boot: false);
                Debug.Log("[DemonKnight] Esc/Menu → Main Menu open (Quit / Restart / New / Load).");
            }
        }

        public void EnsureBuilt()
        {
            // tip: fix-menu-eventsystem-raycast — clicks are globally dead without EventSystem.
            EnsureEventSystem();

            var canvas = gameObject.GetComponent<Canvas>();
            if (canvas == null)
            {
                canvas = gameObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = MenuCanvasSortOrder;
                var scaler = gameObject.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                gameObject.AddComponent<GraphicRaycaster>();
            }
            else
            {
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, MenuCanvasSortOrder);
                if (gameObject.GetComponent<GraphicRaycaster>() == null)
                    gameObject.AddComponent<GraphicRaycaster>();
            }

            var rootCg = gameObject.GetComponent<CanvasGroup>();
            if (rootCg == null) rootCg = gameObject.AddComponent<CanvasGroup>();
            rootCg.alpha = 1f;
            rootCg.interactable = true;
            rootCg.blocksRaycasts = true;
            rootCg.ignoreParentGroups = true;

            if (menuRoot == null)
            {
                menuRoot = new GameObject("MenuRoot", typeof(RectTransform), typeof(Image));
                menuRoot.transform.SetParent(transform, false);
                Stretch(menuRoot.GetComponent<RectTransform>());
                menuRoot.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 0.96f);

                var title = MakeTmp(menuRoot.transform, "Title", "LAST KNIGHTS OF SOMERSET", 42f,
                    new Vector2(0.5f, 0.84f), new Vector2(0.5f, 0.84f), new Vector2(980f, 60f));
                title.alignment = TextAlignmentOptions.Center;
                title.color = new Color(0.92f, 0.86f, 0.7f);

                statusText = MakeTmp(menuRoot.transform, "Status", "", 20f,
                    new Vector2(0.5f, 0.76f), new Vector2(0.5f, 0.76f), new Vector2(900f, 48f));
                statusText.alignment = TextAlignmentOptions.Center;
                statusText.color = new Color(0.75f, 0.8f, 0.85f);

                createProfileButton = MakeButton(menuRoot.transform, "CreateProfile", "Create Profile", new Vector2(0f, 168f));
                loadProfileButton = MakeButton(menuRoot.transform, "LoadProfile", "Load Profile", new Vector2(0f, 108f));
                newGameButton = MakeButton(menuRoot.transform, "NewGame", "New Game", new Vector2(0f, 48f));
                storyButton = MakeButton(menuRoot.transform, "Story", "Story / Prologue", new Vector2(0f, 75f));
                continueButton = MakeButton(menuRoot.transform, "Continue", "Continue", new Vector2(0f, 10f));
                loadGameButton = MakeButton(menuRoot.transform, "LoadGame", "Load Game (slots)", new Vector2(0f, -55f));
                saveGameButton = MakeButton(menuRoot.transform, "SaveGame", "Save Game (slots)", new Vector2(0f, -120f));
                restartButton = MakeButton(menuRoot.transform, "Restart", "Restart Scene", new Vector2(0f, -55f));
                optionsButton = MakeButton(menuRoot.transform, "Options", "Options", new Vector2(0f, -168f));
                quitButton = MakeButton(menuRoot.transform, "Quit", "Quit", new Vector2(0f, -228f));
                closeMenuButton = MakeButton(menuRoot.transform, "Close", "Return to Church", new Vector2(0f, -288f));
                HideHardcoreRemovedButtons();
                HideRemovedMenuButtons();

                slotsPanel = new GameObject("SlotsPanel", typeof(RectTransform), typeof(Image));
                slotsPanel.transform.SetParent(menuRoot.transform, false);
                var srt = slotsPanel.GetComponent<RectTransform>();
                srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.sizeDelta = new Vector2(560f, 300f);
                srt.anchoredPosition = new Vector2(0f, -10f);
                slotsPanel.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.14f, 0.98f);
                slotsPanel.SetActive(false);

                slotLoadButtons = new Button[3];
                slotSaveButtons = new Button[3];
                slotLabels = new TextMeshProUGUI[3];
                for (int i = 0; i < 3; i++)
                {
                    float y = 90f - i * 70f;
                    slotLabels[i] = MakeTmp(slotsPanel.transform, $"SlotLabel{i}", $"Slot {i + 1}", 18f,
                        new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(220f, 28f));
                    slotLabels[i].rectTransform.anchoredPosition = new Vector2(-130f, y);
                    slotLoadButtons[i] = MakeButton(slotsPanel.transform, $"Load{i}", "Load", new Vector2(90f, y), new Vector2(100f, 40f));
                    slotSaveButtons[i] = MakeButton(slotsPanel.transform, $"Save{i}", "Save", new Vector2(200f, y), new Vector2(100f, 40f));
                }

                var back = MakeButton(slotsPanel.transform, "SlotsBack", "Back", new Vector2(0f, -120f), new Vector2(160f, 40f));
                back.onClick.AddListener(() => { slotsPanel.SetActive(false); RefreshMainButtons(); });
            }

            HideDifficultyPanel();
            HideHardcoreRemovedButtons();
            HideRemovedMenuButtons();
            EnsureActiveUserBanner();
            EnsureProfileBankButton();
            EnsureWarbandGalleryButton();
            EnsureMenuProfileButtons();
            EnsureOptionsButton();
            EnsureParchmentBuilt();
            if (parchmentRoot != null) parchmentRoot.SetActive(false);
            EnsureAudioTogglesBuilt();
            EnsureUnitInfoDockBuilt();
            EnsureCreateProfilePanel();
            EnsureLoadProfilePanel();
            EnsureOptionsPanel();
            SomersetAudioSettings.EnsureLoaded();
            SomersetControlSettings.EnsureLoaded();
            UnitInfoDock.Load();
            SomersetAudioSettings.ApplyListener();
            MusicPlaylistPlayer.EnsureExists();
            HideRemovedMenuButtons();

            WireButtons();
        }

        void EnsureParchmentBuilt()
        {
            if (parchmentRoot != null) return;

            parchmentRoot = new GameObject("PrologueParchment", typeof(RectTransform), typeof(Image));
            parchmentRoot.transform.SetParent(transform, false);
            Stretch(parchmentRoot.GetComponent<RectTransform>());
            parchmentRoot.GetComponent<Image>().color = new Color(0.12f, 0.09f, 0.05f, 0.97f);
            parchmentRoot.SetActive(false);

            var sheet = new GameObject("Sheet", typeof(RectTransform), typeof(Image));
            sheet.transform.SetParent(parchmentRoot.transform, false);
            var srt = sheet.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.12f, 0.12f);
            srt.anchorMax = new Vector2(0.88f, 0.88f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            sheet.GetComponent<Image>().color = new Color(0.86f, 0.78f, 0.58f, 1f);

            parchmentText = MakeTmp(sheet.transform, "CrawlText", PrologueCrawl, 28f,
                new Vector2(0.08f, 0.18f), new Vector2(0.92f, 0.92f), Vector2.zero);
            parchmentText.alignment = TextAlignmentOptions.TopJustified;
            parchmentText.color = new Color(0.18f, 0.12f, 0.08f, 1f);
            parchmentText.textWrappingMode = TextWrappingModes.Normal;
            Stretch(parchmentText.rectTransform);
            parchmentText.rectTransform.offsetMin = new Vector2(36f, 90f);
            parchmentText.rectTransform.offsetMax = new Vector2(-36f, -36f);

            parchmentEnterButton = MakeButton(sheet.transform, "EnterChurch", "Enter Church",
                new Vector2(-120f, -260f), new Vector2(220f, 48f));
            parchmentEnterButton.GetComponent<Image>().color = new Color(0.35f, 0.28f, 0.16f, 1f);
            parchmentSkipButton = MakeButton(sheet.transform, "SkipPrologue", "Skip",
                new Vector2(120f, -260f), new Vector2(160f, 48f));
            parchmentSkipButton.GetComponent<Image>().color = new Color(0.45f, 0.32f, 0.18f, 1f);

            // Re-anchor bottom buttons to sheet bottom.
            void PinBottom(Button b, float x)
            {
                if (b == null) return;
                var rt = b.GetComponent<RectTransform>();
                rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
                rt.pivot = new Vector2(0.5f, 0f);
                rt.anchoredPosition = new Vector2(x, 28f);
            }
            PinBottom(parchmentEnterButton, -120f);
            PinBottom(parchmentSkipButton, 120f);
        }

        private void WireButtons()
        {
            HideDifficultyPanel();
            HideRemovedMenuButtons();
            EnsureMenuProfileButtons();
            EnsureOptionsButton();
            createProfileButton?.onClick.RemoveAllListeners();
            createProfileButton?.onClick.AddListener(ShowCreateProfilePanel);
            loadProfileButton?.onClick.RemoveAllListeners();
            loadProfileButton?.onClick.AddListener(ShowLoadProfilePanel);
            optionsButton?.onClick.RemoveAllListeners();
            optionsButton?.onClick.AddListener(ShowOptionsPanel);
            newGameButton?.onClick.RemoveAllListeners();
            newGameButton?.onClick.AddListener(OnNewGame);
            storyButton?.onClick.RemoveAllListeners();
            storyButton?.onClick.AddListener(OnStoryPrologue);
            continueButton?.onClick.RemoveAllListeners();
            continueButton?.onClick.AddListener(OnContinue);
            loadGameButton?.onClick.RemoveAllListeners();
            loadGameButton?.onClick.AddListener(() => OpenSlots(loadMode: true));
            saveGameButton?.onClick.RemoveAllListeners();
            saveGameButton?.onClick.AddListener(() => OpenSlots(loadMode: false));
            HideHardcoreRemovedButtons();
            EnsureProfileBankButton();
            EnsureWarbandGalleryButton();
            restartButton?.onClick.RemoveAllListeners();
            quitButton?.onClick.RemoveAllListeners();
            quitButton?.onClick.AddListener(OnQuit);
            closeMenuButton?.onClick.RemoveAllListeners();
            closeMenuButton?.onClick.AddListener(HideMenu);
            soundToggleButton?.onClick.RemoveAllListeners();
            soundToggleButton?.onClick.AddListener(OnToggleSound);
            musicToggleButton?.onClick.RemoveAllListeners();
            musicToggleButton?.onClick.AddListener(OnToggleMusic);
            RefreshAudioToggleLabels();
            WireUnitInfoDockButtons();

            parchmentEnterButton?.onClick.RemoveAllListeners();
            parchmentEnterButton?.onClick.AddListener(() => FinishParchment(enterChurch: true));
            parchmentSkipButton?.onClick.RemoveAllListeners();
            parchmentSkipButton?.onClick.AddListener(() => FinishParchment(enterChurch: true));

            for (int i = 0; i < 3; i++)
            {
                int slot = i + 1;
                if (slotLoadButtons != null && i < slotLoadButtons.Length && slotLoadButtons[i] != null)
                {
                    slotLoadButtons[i].onClick.RemoveAllListeners();
                    slotLoadButtons[i].onClick.AddListener(() => OnLoadSlot(slot));
                }
                if (slotSaveButtons != null && i < slotSaveButtons.Length && slotSaveButtons[i] != null)
                {
                    slotSaveButtons[i].onClick.RemoveAllListeners();
                    slotSaveButtons[i].onClick.AddListener(() => OnSaveSlot(slot));
                }
            }
        }

        static string ShortStack(int maxLines = 8)
        {
            try
            {
                string s = System.Environment.StackTrace ?? "";
                var lines = s.Split('\n');
                int n = System.Math.Min(maxLines, lines.Length);
                return string.Join(" | ", lines, 0, n).Trim();
            }
            catch { return "(no stack)"; }
        }

        public void ShowMenu(bool boot)
        {
            // tip: fix-enter-church-trace-force — catch whoever reopens Main Menu after Enter Church.
            if (showMenuSuppressUntilFrame >= 0 && Time.frameCount <= showMenuSuppressUntilFrame)
            {
                Debug.LogWarning(
                    "[DemonKnight] ShowMenu BLOCKED after Enter Church (frame "
                    + Time.frameCount + "/" + showMenuSuppressUntilFrame
                    + " tip " + TipEnterChurchFullHosts + ") stack=" + ShortStack());
                return;
            }
            EnsureBuilt();
            WireButtons();
            // tip: fix-menu-eventsystem-raycast — demote invisible / leftover overlays that steal clicks.
            ClearClickBlockersForMenu();
            ApplyArchitectMenuBackground();
            if (parchmentRoot != null) parchmentRoot.SetActive(false);
            PlayerProfileSelectUI.Instance?.Hide();
            HideProfilePanels();
            HideOptionsPanel();
            HideRemovedMenuButtons();
            RefreshActiveUserBanner();
            if (menuRoot != null)
            {
                menuRoot.SetActive(true);
                var menuCg = menuRoot.GetComponent<CanvasGroup>();
                if (menuCg == null) menuCg = menuRoot.AddComponent<CanvasGroup>();
                menuCg.alpha = 1f;
                menuCg.interactable = true;
                menuCg.blocksRaycasts = true;
            }
            if (slotsPanel != null) slotsPanel.SetActive(false);
            transform.SetAsLastSibling();
            RefreshMainButtons();
            RefreshAudioToggleLabels();
            MusicPlaylistPlayer.EnsureExists();
            SetStatus(boot
                ? "Create or load a profile on this menu. New Game starts the church with the active user."
                : "Paused — hardcore run. No Save. Return to Church, or leave and lose this warband.");
            Debug.Log(
                "[DemonKnight] MainMenuUI.ShowMenu visible=true boot=" + boot
                + " sort=" + MenuCanvasSortOrder
                + " tip=" + TipEnterChurchFullHosts
                + " stack=" + ShortStack());
        }

        /// <summary>
        /// Exactly one active EventSystem with an InputModule. Downloads scenes / Force Sync
        /// Missing Scripts / disabled leftovers make every Button look fine but receive zero clicks.
        /// </summary>
        public static void EnsureEventSystem()
        {
            var all = UnityEngine.Object.FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            EventSystem keep = null;
            if (all != null)
            {
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i] != null && all[i].isActiveAndEnabled)
                    {
                        keep = all[i];
                        break;
                    }
                }
                if (keep == null)
                {
                    for (int i = 0; i < all.Length; i++)
                    {
                        if (all[i] != null)
                        {
                            keep = all[i];
                            break;
                        }
                    }
                }
            }

            if (keep == null)
            {
                var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
                go.name = "EventSystem";
                keep = go.GetComponent<EventSystem>();
                Debug.Log("[DemonKnight] MainMenuUI created EventSystem — UI clicks were dead without it.");
            }
            else
            {
                if (!keep.gameObject.activeSelf)
                    keep.gameObject.SetActive(true);
                if (!keep.enabled)
                    keep.enabled = true;

                if (all != null)
                {
                    int culled = 0;
                    for (int i = 0; i < all.Length; i++)
                    {
                        if (all[i] == null || all[i] == keep) continue;
                        culled++;
                        if (Application.isPlaying) UnityEngine.Object.Destroy(all[i].gameObject);
                        else UnityEngine.Object.DestroyImmediate(all[i].gameObject);
                    }
                    if (culled > 0)
                        Debug.LogWarning($"[DemonKnight] MainMenuUI culled {culled} duplicate EventSystem(s).");
                }
            }

            if (keep.GetComponent<BaseInputModule>() == null)
            {
                keep.gameObject.AddComponent<StandaloneInputModule>();
                Debug.LogWarning("[DemonKnight] EventSystem missing InputModule — restored StandaloneInputModule.");
            }
        }

        /// <summary>
        /// Hide leftover Merlin / victory overlays that sit at sort 5000–32000 with full-screen
        /// Images (sometimes alpha 0 / CanvasGroup) and swallow every menu raycast.
        /// Live victory uses PromoteVictoryCanvas after battle — ShowMenu is boot / Esc / End Run.
        /// </summary>
        void ClearClickBlockersForMenu()
        {
            EnsureEventSystem();

            var canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (canvases == null) return;
            for (int i = 0; i < canvases.Length; i++)
            {
                var c = canvases[i];
                if (c == null || c.gameObject == gameObject) continue;
                string n = c.gameObject.name ?? "";
                bool merlinOverlay =
                    n.Equals("ResurrectionCanvas", System.StringComparison.OrdinalIgnoreCase)
                    || n.Equals("MerlinResurrection", System.StringComparison.OrdinalIgnoreCase);
                if (!merlinOverlay) continue;
                if (c.gameObject.activeSelf)
                {
                    c.gameObject.SetActive(false);
                    Debug.Log("[DemonKnight] MainMenuUI hid idle " + n + " (was blocking menu clicks).");
                }
            }

            // Architect video RawImage on menuRoot must never steal button hits.
            if (menuRoot != null)
            {
                var video = menuRoot.transform.Find("ArchitectVideoBg");
                if (video != null)
                {
                    var raw = video.GetComponent<RawImage>();
                    if (raw != null) raw.raycastTarget = false;
                }
            }
        }

        /// <summary>
        /// tip: fix-parchment-enter-church — demote victory / high-sort canvases that steal Enter Church.
        /// SoftPromote Persist untouched.
        /// </summary>
        void ClearClickBlockersForParchment()
        {
            EnsureEventSystem();
            var canvases = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if (canvases == null) return;
            for (int i = 0; i < canvases.Length; i++)
            {
                var c = canvases[i];
                if (c == null || c.gameObject == gameObject) continue;
                string n = c.gameObject.name ?? "";
                // Name-only: do not blanket-hide high-sort town/church canvases.
                bool steal =
                    n.IndexOf("Victory", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Resurrection", System.StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Merlin", System.StringComparison.OrdinalIgnoreCase) >= 0;
                if (!steal) continue;
                if (c.gameObject.activeSelf)
                {
                    c.gameObject.SetActive(false);
                    Debug.Log("[DemonKnight] Parchment hid overlay " + n + " sort=" + c.sortingOrder);
                }
            }
        }

        void ApplyArchitectMenuBackground()
        {
            if (menuRoot == null) return;
            try
            {
                var img = menuRoot.GetComponent<Image>();
                var rt = menuRoot.GetComponent<RectTransform>();
                // tip: fix-architect-apply-persist-facing — rematerialize + apply on menu enter.
                SceneBackgroundApplier.ApplyOnSceneEnter(SceneBackgroundSlot.MainMenu, img, rt);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] ApplyArchitectMenuBackground: " + ex.Message);
            }
        }

        public void HideMenu()
        {
            if (menuRoot != null) menuRoot.SetActive(false);
            if (slotsPanel != null) slotsPanel.SetActive(false);
            Debug.Log("[DemonKnight] MainMenuUI.HideMenu");
        }

        public bool IsMenuOpen => menuRoot != null && menuRoot.activeSelf;

        private void RefreshMainButtons()
        {
            HideHardcoreRemovedButtons();
            HideRemovedMenuButtons();
            RefreshActiveUserBanner();
            if (continueButton != null) continueButton.interactable = false;
            if (saveGameButton != null) saveGameButton.interactable = false;
            if (loadGameButton != null) loadGameButton.interactable = false;
            RefreshSlotLabels();
        }

        void HideHardcoreRemovedButtons()
        {
            if (saveGameButton != null) saveGameButton.gameObject.SetActive(false);
            if (loadGameButton != null) loadGameButton.gameObject.SetActive(false);
            if (continueButton != null) continueButton.gameObject.SetActive(false);
            if (slotsPanel != null) slotsPanel.SetActive(false);
            if (menuRoot == null) return;
            string[] hide = { "SaveGame", "LoadGame", "Continue" };
            for (int i = 0; i < hide.Length; i++)
            {
                var t = menuRoot.transform.Find(hide[i]);
                if (t != null) t.gameObject.SetActive(false);
            }
        }

        void HideRemovedMenuButtons()
        {
            if (storyButton != null) storyButton.gameObject.SetActive(false);
            if (restartButton != null) restartButton.gameObject.SetActive(false);
            if (menuRoot == null) return;
            string[] hide = { "Story", "Restart", "SoundToggle", "MusicToggle" };
            for (int i = 0; i < hide.Length; i++)
            {
                var t = menuRoot.transform.Find(hide[i]);
                if (t != null) t.gameObject.SetActive(false);
            }
        }

        Button profileBankButton;
        Button warbandGalleryButton;

        void EnsureProfileBankButton()
        {
            if (menuRoot == null) return;
            if (profileBankButton == null)
            {
                var existing = menuRoot.transform.Find("ProfileBank");
                if (existing != null) profileBankButton = existing.GetComponent<Button>();
            }
            if (profileBankButton == null)
                profileBankButton = MakeButton(menuRoot.transform, "ProfileBank", "Profile Bank", new Vector2(0f, -12f));
            if (profileBankButton != null)
            {
                var bankRt = profileBankButton.GetComponent<RectTransform>();
                if (bankRt != null) bankRt.anchoredPosition = new Vector2(0f, -12f);
            }
            profileBankButton.gameObject.SetActive(true);
            profileBankButton.onClick.RemoveAllListeners();
            profileBankButton.onClick.AddListener(() =>
            {
                PlayerProfileBankUI.EnsureExists().Show();
                SetStatus("Profile Bank — buy runes and items with banked gold.");
            });
        }

        void EnsureWarbandGalleryButton()
        {
            if (menuRoot == null) return;
            if (warbandGalleryButton == null)
            {
                var existing = menuRoot.transform.Find("WarbandGallery");
                if (existing != null) warbandGalleryButton = existing.GetComponent<Button>();
            }
            if (warbandGalleryButton == null)
                warbandGalleryButton = MakeButton(menuRoot.transform, "WarbandGallery", "Warband Gallery", new Vector2(0f, -72f));
            if (warbandGalleryButton != null)
            {
                var galRt = warbandGalleryButton.GetComponent<RectTransform>();
                if (galRt != null) galRt.anchoredPosition = new Vector2(0f, -72f);
            }
            warbandGalleryButton.gameObject.SetActive(true);
            warbandGalleryButton.onClick.RemoveAllListeners();
            warbandGalleryButton.onClick.AddListener(() =>
            {
                WarbandGalleryUI.EnsureExists().Show();
                SetStatus("Warband Gallery — view, sort, or delete saved warbands. No run continue.");
            });
        }

        private void OpenSlots(bool loadMode)
        {
            slotsAreLoadMode = loadMode;
            if (slotsPanel != null) slotsPanel.SetActive(true);
            RefreshSlotLabels();
            for (int i = 0; i < 3; i++)
            {
                bool has = WarbandAutosave.HasSlot(i + 1);
                if (slotLoadButtons != null && i < slotLoadButtons.Length && slotLoadButtons[i] != null)
                {
                    slotLoadButtons[i].gameObject.SetActive(loadMode);
                    slotLoadButtons[i].interactable = has;
                }
                if (slotSaveButtons != null && i < slotSaveButtons.Length && slotSaveButtons[i] != null)
                    slotSaveButtons[i].gameObject.SetActive(!loadMode);
            }
            SetStatus(loadMode ? "Choose a slot to load." : "Choose a slot to save.");
        }

        private void RefreshSlotLabels()
        {
            for (int i = 0; i < 3; i++)
            {
                if (slotLabels == null || i >= slotLabels.Length || slotLabels[i] == null) continue;
                slotLabels[i].text = WarbandAutosave.DescribeSlot(i + 1);
            }
        }

        private void OnNewGame()
        {
            showMenuSuppressUntilFrame = -1;
            // tip: thief-infection — New Game does not ask Easy/Normal/Nightmare.
            HideDifficultyPanel();
            // tip: new-game-profile — a named profile must be active. Create / Load stay on this menu.
            if (PlayerProfileStore.IsRunActive)
                HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: false);
            if (!PlayerProfileStore.HasActiveNamedProfile)
            {
                ShowMenu(boot: true);
                SetStatus("Create or load a profile on the main menu before New Game.");
                return;
            }
            StartChurchRunWithoutPrologue();
        }

        void StartChurchRunWithoutPrologue()
        {
            enteredCampaignFromParchment = true;
            parchmentClosing = true;
            if (parchmentRoot != null) parchmentRoot.SetActive(false);
            showMenuSuppressUntilFrame = Time.frameCount + 120;
            Debug.Log("[DemonKnight] New Game → church, no prologue. profile="
                      + PlayerProfileStore.ActiveProfileName + " tip main-menu-options");
            BeginFreshCampaign();
        }

        void ShowProfileSelect()
        {
            // Kept so Force Sync / Diagnose still find the named-profile menu path.
            EnsureBuilt();
            ShowMenu(boot: true);
            SetStatus("Create or load a profile on the main menu. tip new-game-profile");
        }

        void OnProfileReadyForNewGame()
        {
            if (!PlayerProfileStore.HasActiveNamedProfile)
            {
                ShowMenu(boot: true);
                SetStatus("Create or load a profile before starting a run.");
                return;
            }
            Debug.Log("[DemonKnight] Profile ready name=" + PlayerProfileStore.ActiveProfileName
                      + " — church without prologue. tip new-game-profile");
            StartChurchRunWithoutPrologue();
        }

        void CancelProfileSelect()
        {
            PlayerProfileSelectUI.Instance?.Hide();
            ShowMenu(boot: true);
            SetStatus("Create or load a profile on the main menu to start a run.");
        }

        void HideDifficultyPanel()
        {
            if (difficultyPanel != null) difficultyPanel.SetActive(false);
            if (menuRoot == null) return;
            Transform leftover = menuRoot.transform.Find("DifficultyPanel");
            if (leftover != null) leftover.gameObject.SetActive(false);
        }

        void EnsureDifficultyPanelBuilt()
        {
            if (difficultyPanel != null || menuRoot == null) return;

            difficultyPanel = new GameObject("DifficultyPanel", typeof(RectTransform), typeof(Image));
            difficultyPanel.transform.SetParent(menuRoot.transform, false);
            var rt = difficultyPanel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(620f, 360f);
            rt.anchoredPosition = new Vector2(0f, -10f);
            difficultyPanel.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.14f, 0.98f);

            var title = MakeTmp(difficultyPanel.transform, "DiffTitle", "CHOOSE DIFFICULTY", 26f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560f, 40f));
            title.alignment = TextAlignmentOptions.Center;
            title.color = new Color(0.92f, 0.86f, 0.7f);
            title.rectTransform.anchoredPosition = new Vector2(0f, 130f);

            var blurb = MakeTmp(difficultyPanel.transform, "DiffBlurb",
                "Thieves hide among the pews and steal gold every 20s.\nScout arrests a pickpocket for a +15g bounty.",
                16f, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560f, 56f));
            blurb.alignment = TextAlignmentOptions.Center;
            blurb.color = new Color(0.75f, 0.8f, 0.85f);
            blurb.rectTransform.anchoredPosition = new Vector2(0f, 80f);

            easyDiffButton = MakeButton(difficultyPanel.transform, "Easy",
                "Normal — 1 Thief · 2g/20s", new Vector2(0f, 20f), new Vector2(420f, 48f));
            normalDiffButton = MakeButton(difficultyPanel.transform, "Normal",
                "Hard — 2 Thieves · 4g/20s", new Vector2(0f, -40f), new Vector2(420f, 48f));
            hardDiffButton = MakeButton(difficultyPanel.transform, "Hard",
                "Nightmare — 3 Thieves · 6g/20s", new Vector2(0f, -100f), new Vector2(420f, 48f));
            difficultyBackButton = MakeButton(difficultyPanel.transform, "DiffBack",
                "Back", new Vector2(0f, -160f), new Vector2(160f, 40f));

            difficultyPanel.SetActive(false);
        }

        void ShowDifficultyPicker()
        {
            // tip: thief-infection — leftover callers skip the difficulty menu.
            HideDifficultyPanel();
            ShowProfileSelect();
        }

        void OnPickDifficulty(GameDifficulty d)
        {
            _ = d;
            HideDifficultyPanel();
            ShowProfileSelect();
        }

        private void OnStoryPrologue()
        {
            // tip: main-menu-options — story prologue is removed from the main menu.
            ShowMenu(boot: true);
            SetStatus("Story prologue is no longer on the main menu.");
        }

        void ShowParchment(bool startNewGameAfter)
        {
            EnsureBuilt();
            EnsureParchmentBuilt();
            WireButtons();
            // tip: fix-parchment-enter-church — EventSystem + demote overlays + raise canvas above stealers.
            EnsureEventSystem();
            ClearClickBlockersForMenu();
            ClearClickBlockersForParchment();
            parchmentClosing = false;
            enteredCampaignFromParchment = false;
            parchmentStartsNewGame = startNewGameAfter;
            if (menuRoot != null) menuRoot.SetActive(false);
            // Keep MainMenuUI canvas on top of church/victory overlays for Enter Church hits.
            transform.SetAsLastSibling();
            var canvas = gameObject.GetComponent<Canvas>();
            if (canvas != null)
                canvas.sortingOrder = Mathf.Max(canvas.sortingOrder, MenuCanvasSortOrder);
            if (parchmentRoot != null)
            {
                parchmentRoot.SetActive(true);
                parchmentRoot.transform.SetAsLastSibling();
                var dim = parchmentRoot.GetComponent<Image>();
                if (dim != null) dim.raycastTarget = false; // only Enter/Skip buttons receive clicks
                var sheet = parchmentRoot.transform.Find("Sheet");
                if (sheet != null)
                {
                    var sheetImg = sheet.GetComponent<Image>();
                    if (sheetImg != null) sheetImg.raycastTarget = false;
                }
                var cg = parchmentRoot.GetComponent<CanvasGroup>();
                if (cg == null) cg = parchmentRoot.AddComponent<CanvasGroup>();
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }
            if (parchmentText != null)
            {
                parchmentText.text = PrologueCrawl;
                parchmentText.alpha = 0f;
                parchmentText.raycastTarget = false;
            }
            if (parchmentEnterButton != null)
            {
                parchmentEnterButton.gameObject.SetActive(true);
                parchmentEnterButton.interactable = true;
                parchmentEnterButton.transform.SetAsLastSibling();
            }
            if (parchmentSkipButton != null)
            {
                parchmentSkipButton.gameObject.SetActive(true);
                parchmentSkipButton.interactable = true;
                parchmentSkipButton.transform.SetAsLastSibling();
            }
            if (parchmentRoutine != null) StopCoroutine(parchmentRoutine);
            parchmentRoutine = StartCoroutine(FadeParchmentIn());
            Debug.Log(
                "[DemonKnight] Prologue parchment shown (skippable). startNewGame=" + startNewGameAfter
                + " — click Enter Church or press Space/Enter. tip " + "fix-enter-church-full-hosts");
        }

        IEnumerator FadeParchmentIn()
        {
            float t = 0f;
            while (t < 1.2f)
            {
                t += Time.unscaledDeltaTime;
                if (parchmentText != null)
                    parchmentText.alpha = Mathf.Clamp01(t / 1.2f);
                yield return null;
            }
            if (parchmentText != null) parchmentText.alpha = 1f;
            parchmentRoutine = null;
        }

        void FinishParchment(bool enterChurch)
        {
            // tip: fix-enter-church-trace-force — log every Finish; re-entry guard keeps second call from ShowMenu.
            Debug.Log(
                "[DemonKnight] FinishParchment enterChurch=" + enterChurch
                + " parchmentStartsNewGame=" + parchmentStartsNewGame
                + " parchmentClosing=" + parchmentClosing
                + " enteredCampaign=" + enteredCampaignFromParchment
                + " tip=" + TipEnterChurchFullHosts
                + " stack=" + ShortStack());
            if (parchmentClosing)
            {
                Debug.LogWarning("[DemonKnight] FinishParchment SKIP (already closing). tip " + TipEnterChurchFullHosts);
                return;
            }
            parchmentClosing = true;

            if (parchmentRoutine != null)
            {
                StopCoroutine(parchmentRoutine);
                parchmentRoutine = null;
            }
            if (parchmentEnterButton != null) parchmentEnterButton.interactable = false;
            if (parchmentSkipButton != null) parchmentSkipButton.interactable = false;
            if (parchmentRoot != null) parchmentRoot.SetActive(false);

            bool startRun = parchmentStartsNewGame && enterChurch;
            parchmentStartsNewGame = false;

            if (startRun)
            {
                // tip: fix-enter-church-silent-boot — arm ShowMenu suppress BEFORE town boot (Merlin/ShowMenu mid-Initialize).
                enteredCampaignFromParchment = true;
                showMenuSuppressUntilFrame = Time.frameCount + 120;
                Debug.Log(
                    "[DemonKnight] FinishParchment startRun — suppressShowMenuUntilFrame="
                    + showMenuSuppressUntilFrame + " tip=" + TipEnterChurchFullHosts);
                try
                {
                    EnsureEventSystem();
                    Debug.Log("[DemonKnight] FinishParchment EnsureEventSystem OK tip=" + TipEnterChurchFullHosts);
                    ClearClickBlockersForMenu();
                    ClearClickBlockersForParchment();
                    BeginFreshCampaign();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError(
                        "[DemonKnight] FinishParchment startRun EXCEPTION: " + ex
                        + " tip=" + TipEnterChurchFullHosts);
                    // keep suppress; try bare StartTownPhase
                    try
                    {
                        var loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
                        loop?.StartTownPhase();
                        HideMenu();
                        if (menuRoot != null) menuRoot.SetActive(false);
                    }
                    catch (System.Exception ex2)
                    {
                        Debug.LogError("[DemonKnight] FinishParchment StartTownPhase rescue failed: " + ex2.Message);
                    }
                }
                return;
            }

            // Already entered church this parchment — ignore duplicate Finish (do not reopen menu).
            if (enteredCampaignFromParchment)
            {
                Debug.Log("[DemonKnight] FinishParchment ignored re-entry (campaign already started). tip " + TipEnterChurchFullHosts);
                return;
            }

            // Story-only viewing: return to main menu.
            Debug.LogWarning(
                "[DemonKnight] FinishParchment → menuRoot ON (story-only / no startRun). tip "
                + TipEnterChurchFullHosts + " stack=" + ShortStack());
            if (menuRoot != null) menuRoot.SetActive(true);
            RefreshMainButtons();
            SetStatus("Prologue closed. New Game starts the Cumberland vigil.");
        }

        void BeginFreshCampaign()
        {
            // tip: fix-enter-church-silent-boot — log every step; suppress already armed in FinishParchment.
            Debug.Log("[DemonKnight] BeginFreshCampaign ENTER tip=" + TipEnterChurchFullHosts
                      + " suppressUntil=" + showMenuSuppressUntilFrame
                      + " stack=" + ShortStack());
            bool ok = false;
            GameLoopManager loop = null;
            try
            {
                Debug.Log("[DemonKnight] BeginFreshCampaign step EnsureEventSystem");
                EnsureEventSystem();
                Debug.Log("[DemonKnight] BeginFreshCampaign step ResolveLoop / EnsureExists");
                loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
                if (loop == null)
                {
                    // tip: fix-enter-church-full-hosts — Downloads often spawn MainMenu without GameLoop in scene.
                    Debug.LogWarning(
                        "[DemonKnight] BeginFreshCampaign NO GameLoopManager — EnsureExists (DontDestroyOnLoad) tip="
                        + TipEnterChurchFullHosts);
                    GameLoopManager.SuppressBootMenuOnce = true;
                    loop = GameLoopManager.EnsureExists();
                }
                if (loop == null)
                {
                    Debug.LogError(
                        "[DemonKnight] BeginFreshCampaign EnsureExists FAILED tip=" + TipEnterChurchFullHosts);
                    if (menuRoot != null) menuRoot.SetActive(true);
                    SetStatus("No GameLoopManager in scene.");
                    return;
                }
                Debug.Log(
                    "[DemonKnight] BeginFreshCampaign step loop OK name=" + loop.name
                    + " tip=" + TipEnterChurchFullHosts);
                Debug.Log("[DemonKnight] BeginFreshCampaign step SetMustDisband+Clear party loop=" + loop.name);
                DemonKnightCompatApi.SetMustDisband(loop, false);
                loop.recruitedParty?.Clear();
                if (!PlayerProfileStore.HasActiveNamedProfile)
                {
                    Debug.LogError("[DemonKnight] BeginFreshCampaign blocked — no named profile. tip new-game-profile");
                    enteredCampaignFromParchment = false;
                    parchmentClosing = false;
                    showMenuSuppressUntilFrame = -1;
                    ShowMenu(boot: true);
                    SetStatus("Create or load a profile on the main menu before New Game.");
                    return;
                }
                // tip: thief-infection — every run starts the same way, with 3 hidden thieves.
                loop.runDifficulty = GameDifficulty.Nightmare;
                Debug.Log(
                    "[DemonKnight] BeginFreshCampaign thieves=" + ThiefTaxSystem.StartingHiddenThieves
                    + " tip thief-infection");
                Debug.Log("[DemonKnight] BeginFreshCampaign step InitializeFreshCampaign CALL");
                try
                {
                    loop.InitializeFreshCampaign();
                    Debug.Log(
                        "[DemonKnight] BeginFreshCampaign step InitializeFreshCampaign RETURN phase="
                        + loop.currentPhase);
                    ok = true;
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning(
                        "[DemonKnight] InitializeFreshCampaign EXCEPTION tip=" + TipEnterChurchFullHosts
                        + ": " + ex);
                    Debug.Log("[DemonKnight] BeginFreshCampaign step StartTownPhase FALLBACK");
                    try
                    {
                        loop.StartTownPhase();
                        Debug.Log(
                            "[DemonKnight] BeginFreshCampaign StartTownPhase FALLBACK OK phase="
                            + loop.currentPhase);
                        ok = true;
                    }
                    catch (System.Exception ex2)
                    {
                        Debug.LogError("[DemonKnight] StartTownPhase fallback EXCEPTION: " + ex2);
                    }
                }
            }
            catch (System.Exception exOuter)
            {
                Debug.LogError(
                    "[DemonKnight] BeginFreshCampaign OUTER EXCEPTION tip=" + TipEnterChurchFullHosts
                    + ": " + exOuter);
            }

            if (!ok)
            {
                Debug.LogError("[DemonKnight] BeginFreshCampaign FAILED — reopening menu tip=" + TipEnterChurchFullHosts);
                enteredCampaignFromParchment = false;
                parchmentClosing = false;
                showMenuSuppressUntilFrame = -1;
                if (menuRoot != null) menuRoot.SetActive(true);
                SetStatus("New Game failed — see Console.");
                return;
            }
            if (parchmentRoot != null) parchmentRoot.SetActive(false);
            // tip: fix-enter-church-silent-boot — keep suppress armed; force menu closed.
            if (showMenuSuppressUntilFrame < Time.frameCount)
                showMenuSuppressUntilFrame = Time.frameCount + 120;
            HideMenu();
            if (menuRoot != null) menuRoot.SetActive(false);
            SetStatus(
                $"New Game — profile {PlayerProfileStore.ActiveProfileName}; {GameLoopManager.StartingGold}g; "
                + ThiefTaxSystem.Describe(GameDifficulty.Nightmare));
            var loopPhase = loop != null ? loop.currentPhase.ToString() : "null";
            Debug.Log(
                "[DemonKnight] === Enter Church → town OK phase=" + loopPhase
                + " thieves=" + ThiefTaxSystem.StartingHiddenThieves
                + " suppressShowMenuUntilFrame=" + showMenuSuppressUntilFrame
                + " tip thief-infection ===");
        }

        private void OnContinue()
        {
            SetStatus("Hardcore runs cannot continue from a save.");
        }

        private void OnLoadSlot(int slot)
        {
            _ = slot;
            SetStatus("Hardcore runs cannot load a slot or reclaim rewards.");
        }

        private void OnSaveSlot(int slot)
        {
            _ = slot;
            SetStatus("Hardcore runs have no Save button.");
        }

        private void OnRestart()
        {
            // tip: main-menu-options — restart scene removed from the main menu.
            SetStatus("Restart Scene is no longer on the main menu.");
        }

        private void OnQuit()
        {
            if (PlayerProfileStore.IsRunActive)
                HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: false);
            Debug.Log("[DemonKnight] === MAIN MENU QUIT ===");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void EnsureAudioTogglesBuilt()
        {
            if (menuRoot == null) return;
            if (soundToggleButton == null)
            {
                var existing = menuRoot.transform.Find("SoundToggle");
                if (existing != null) soundToggleButton = existing.GetComponent<Button>();
            }
            if (musicToggleButton == null)
            {
                var existing = menuRoot.transform.Find("MusicToggle");
                if (existing != null) musicToggleButton = existing.GetComponent<Button>();
            }
            if (soundToggleButton == null)
                soundToggleButton = MakeButton(menuRoot.transform, "SoundToggle", "Sound: On",
                    new Vector2(-170f, -380f), new Vector2(300f, 48f));
            if (musicToggleButton == null)
                musicToggleButton = MakeButton(menuRoot.transform, "MusicToggle", "Music: On",
                    new Vector2(170f, -380f), new Vector2(300f, 48f));
            RefreshAudioToggleLabels();
        }

        void OnToggleSound()
        {
            SomersetAudioSettings.ToggleSound();
            RefreshAudioToggleLabels();
            SetStatus(SomersetAudioSettings.SoundEnabled ? "Sound on." : "Sound off.");
        }

        void OnToggleMusic()
        {
            SomersetAudioSettings.ToggleMusic();
            RefreshAudioToggleLabels();
            SetStatus(SomersetAudioSettings.MusicEnabled ? "Music on." : "Music off.");
        }

        void EnsureUnitInfoDockBuilt()
        {
            if (menuRoot == null) return;
            if (dockLeftButton == null)
            {
                var existing = menuRoot.transform.Find("DockLeft");
                if (existing != null) dockLeftButton = existing.GetComponent<Button>();
            }
            if (dockRightButton == null)
            {
                var existing = menuRoot.transform.Find("DockRight");
                if (existing != null) dockRightButton = existing.GetComponent<Button>();
            }
            var leftoverBottom = menuRoot.transform.Find("DockBottom");
            if (leftoverBottom != null) leftoverBottom.gameObject.SetActive(false);
            dockBottomButton = null;
            if (dockLeftButton == null)
                dockLeftButton = MakeButton(menuRoot.transform, "DockLeft", "Unit Info: Left",
                    new Vector2(-120f, -445f), new Vector2(220f, 44f));
            if (dockRightButton == null)
                dockRightButton = MakeButton(menuRoot.transform, "DockRight", "Unit Info: Right",
                    new Vector2(120f, -445f), new Vector2(220f, 44f));
            RefreshUnitInfoDockLabels();
        }

        void WireUnitInfoDockButtons()
        {
            EnsureUnitInfoDockBuilt();
            dockLeftButton?.onClick.RemoveAllListeners();
            dockLeftButton?.onClick.AddListener(() => ApplyUnitInfoDock(UnitInfoDock.Left));
            dockRightButton?.onClick.RemoveAllListeners();
            dockRightButton?.onClick.AddListener(() => ApplyUnitInfoDock(UnitInfoDock.Right));
        }

        void ApplyUnitInfoDock(string dock)
        {
            UnitInfoDock.Set(dock);
            RefreshUnitInfoDockLabels();
            RefreshOptionsLabels();
            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            church?.ApplyUnitInfoDockLayout();
            SetStatus("Unit info docked " + UnitInfoDock.Current + ".");
        }

        void RefreshUnitInfoDockLabels()
        {
            UnitInfoDock.Load();
            SetButtonLabel(dockLeftButton, UnitInfoDock.Current == UnitInfoDock.Left
                ? "Unit Info: Left  [on]" : "Unit Info: Left");
            SetButtonLabel(dockRightButton, UnitInfoDock.Current == UnitInfoDock.Right
                ? "Unit Info: Right  [on]" : "Unit Info: Right");
        }

        void RefreshAudioToggleLabels()
        {
            SomersetAudioSettings.EnsureLoaded();
            SetButtonLabel(soundToggleButton, SomersetAudioSettings.SoundLabel());
            SetButtonLabel(musicToggleButton, SomersetAudioSettings.MusicLabel());
        }

        static void SetButtonLabel(Button button, string label)
        {
            if (button == null) return;
            var tmp = button.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = label ?? "";
        }

        void EnsureActiveUserBanner()
        {
            if (menuRoot == null) return;
            if (activeUserBanner == null)
            {
                var existing = menuRoot.transform.Find("ActiveUserBanner");
                if (existing != null) activeUserBanner = existing.GetComponentInChildren<TextMeshProUGUI>();
            }
            if (activeUserBanner == null)
            {
                var bar = new GameObject("ActiveUserBanner", typeof(RectTransform), typeof(Image));
                bar.transform.SetParent(menuRoot.transform, false);
                var rt = bar.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(0f, 56f);
                rt.anchoredPosition = Vector2.zero;
                bar.GetComponent<Image>().color = new Color(0.18f, 0.14f, 0.08f, 0.96f);
                activeUserBanner = MakeTmp(bar.transform, "ActiveUserText", "", 26f,
                    Vector2.zero, Vector2.one, Vector2.zero);
                Stretch(activeUserBanner.rectTransform);
                activeUserBanner.alignment = TextAlignmentOptions.Center;
                activeUserBanner.color = new Color(0.98f, 0.9f, 0.55f);
            }
            RefreshActiveUserBanner();
        }

        void RefreshActiveUserBanner()
        {
            EnsureActiveUserBannerExistsOnly();
            if (activeUserBanner == null) return;
            string name = PlayerProfileStore.HasActiveNamedProfile
                ? PlayerProfileStore.ActiveProfileName
                : "";
            activeUserBanner.text = string.IsNullOrEmpty(name)
                ? "Active user: none  —  create or load a profile"
                : "Active user: " + name;
        }

        void EnsureActiveUserBannerExistsOnly()
        {
            if (activeUserBanner != null || menuRoot == null) return;
            var existing = menuRoot.transform.Find("ActiveUserBanner");
            if (existing != null) activeUserBanner = existing.GetComponentInChildren<TextMeshProUGUI>();
        }

        void EnsureMenuProfileButtons()
        {
            if (menuRoot == null) return;
            if (createProfileButton == null)
            {
                var existing = menuRoot.transform.Find("CreateProfile");
                if (existing != null) createProfileButton = existing.GetComponent<Button>();
            }
            if (loadProfileButton == null)
            {
                var existing = menuRoot.transform.Find("LoadProfile");
                if (existing != null) loadProfileButton = existing.GetComponent<Button>();
            }
            if (createProfileButton == null)
                createProfileButton = MakeButton(menuRoot.transform, "CreateProfile", "Create Profile", new Vector2(0f, 168f));
            if (loadProfileButton == null)
                loadProfileButton = MakeButton(menuRoot.transform, "LoadProfile", "Load Profile", new Vector2(0f, 108f));
            createProfileButton.gameObject.SetActive(true);
            loadProfileButton.gameObject.SetActive(true);
            if (newGameButton != null)
            {
                var ng = newGameButton.GetComponent<RectTransform>();
                if (ng != null) ng.anchoredPosition = new Vector2(0f, 48f);
            }
        }

        void EnsureOptionsButton()
        {
            if (menuRoot == null) return;
            if (optionsButton == null)
            {
                var existing = menuRoot.transform.Find("Options");
                if (existing != null) optionsButton = existing.GetComponent<Button>();
            }
            if (optionsButton == null)
                optionsButton = MakeButton(menuRoot.transform, "Options", "Options", new Vector2(0f, -168f));
            optionsButton.gameObject.SetActive(true);
            if (quitButton != null)
            {
                var q = quitButton.GetComponent<RectTransform>();
                if (q != null) q.anchoredPosition = new Vector2(0f, -228f);
            }
            if (closeMenuButton != null)
            {
                var c = closeMenuButton.GetComponent<RectTransform>();
                if (c != null) c.anchoredPosition = new Vector2(0f, -288f);
            }
        }

        void ShowCreateProfilePanel()
        {
            EnsureBuilt();
            HideOptionsPanel();
            if (loadProfilePanel != null) loadProfilePanel.SetActive(false);
            EnsureCreateProfilePanel();
            if (createProfilePanel != null) createProfilePanel.SetActive(true);
            if (menuProfileNameField != null) menuProfileNameField.text = "";
            SetStatus("Enter a unique profile name.");
        }

        void ShowLoadProfilePanel()
        {
            EnsureBuilt();
            HideOptionsPanel();
            if (createProfilePanel != null) createProfilePanel.SetActive(false);
            EnsureLoadProfilePanel();
            RebuildMenuLoadList();
            if (loadProfilePanel != null) loadProfilePanel.SetActive(true);
        }

        void HideProfilePanels()
        {
            if (createProfilePanel != null) createProfilePanel.SetActive(false);
            if (loadProfilePanel != null) loadProfilePanel.SetActive(false);
        }

        void ConfirmMenuCreateProfile()
        {
            string raw = menuProfileNameField != null ? menuProfileNameField.text : "";
            if (!PlayerProfileStore.TryCreateNamedProfile(raw, out string error))
            {
                SetStatus(error);
                return;
            }
            HideProfilePanels();
            RefreshActiveUserBanner();
            SetStatus("Created profile " + PlayerProfileStore.ActiveProfileName + ". New Game starts the church.");
        }

        void ConfirmMenuLoadProfile(string profileId)
        {
            if (!PlayerProfileStore.TryLoadNamedProfile(profileId, out string error))
            {
                SetStatus(error);
                return;
            }
            HideProfilePanels();
            RefreshActiveUserBanner();
            SetStatus("Loaded profile " + PlayerProfileStore.ActiveProfileName + ". New Game starts the church.");
        }

        void EnsureCreateProfilePanel()
        {
            if (menuRoot == null || createProfilePanel != null) return;
            createProfilePanel = new GameObject("CreateProfilePanel", typeof(RectTransform), typeof(Image));
            createProfilePanel.transform.SetParent(menuRoot.transform, false);
            var rt = createProfilePanel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(620f, 280f);
            rt.anchoredPosition = new Vector2(0f, -20f);
            createProfilePanel.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.14f, 0.98f);

            var title = MakeTmp(createProfilePanel.transform, "CreateTitle", "CREATE OR LOAD PROFILE", 26f,
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(560f, 36f));
            title.alignment = TextAlignmentOptions.Center;
            title.rectTransform.anchoredPosition = new Vector2(0f, 100f);
            title.color = new Color(0.92f, 0.86f, 0.7f);

            menuProfileNameField = MakeMenuNameField(createProfilePanel.transform);
            var confirm = MakeButton(createProfilePanel.transform, "ConfirmCreate", "Create Profile", new Vector2(0f, -30f), new Vector2(280f, 44f));
            confirm.onClick.AddListener(ConfirmMenuCreateProfile);
            var back = MakeButton(createProfilePanel.transform, "CreateBack", "Back", new Vector2(0f, -90f), new Vector2(180f, 40f));
            back.onClick.AddListener(HideProfilePanels);
            createProfilePanel.SetActive(false);
        }

        void EnsureLoadProfilePanel()
        {
            if (menuRoot == null || loadProfilePanel != null) return;
            loadProfilePanel = new GameObject("LoadProfilePanel", typeof(RectTransform), typeof(Image));
            loadProfilePanel.transform.SetParent(menuRoot.transform, false);
            var rt = loadProfilePanel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(640f, 420f);
            rt.anchoredPosition = new Vector2(0f, -30f);
            loadProfilePanel.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.14f, 0.98f);

            var title = MakeTmp(loadProfilePanel.transform, "LoadTitle", "CREATE OR LOAD PROFILE", 26f,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(580f, 36f));
            title.alignment = TextAlignmentOptions.Center;
            title.rectTransform.anchoredPosition = new Vector2(0f, -28f);
            title.color = new Color(0.92f, 0.86f, 0.7f);

            var scrollGo = new GameObject("Scroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollGo.transform.SetParent(loadProfilePanel.transform, false);
            var srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.06f, 0.18f);
            srt.anchorMax = new Vector2(0.94f, 0.86f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            scrollGo.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.11f, 1f);
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.02f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.sizeDelta = new Vector2(0f, 280f);
            menuLoadListHost = content.transform;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = crt;
            scroll.horizontal = false;
            scroll.vertical = true;
            var back = MakeButton(loadProfilePanel.transform, "LoadBack", "Back", new Vector2(0f, -180f), new Vector2(180f, 40f));
            back.onClick.AddListener(HideProfilePanels);
            loadProfilePanel.SetActive(false);
        }

        void RebuildMenuLoadList()
        {
            if (menuLoadListHost == null) return;
            for (int i = menuLoadListHost.childCount - 1; i >= 0; i--)
                Destroy(menuLoadListHost.GetChild(i).gameObject);
            var list = PlayerProfileStore.ListNamedProfiles();
            float y = 0f;
            if (list.Count == 0)
            {
                AddMenuLoadRow("No saved profiles yet. Create a profile.", null, ref y);
                SetStatus("No profiles to load.");
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var e = list[i];
                    string label = e.profileName ?? e.profileId;
                    if (string.Equals(e.profileId, PlayerProfileStore.ActiveProfileId, StringComparison.Ordinal))
                        label += "  [active user]";
                    AddMenuLoadRow(label, e.profileId, ref y);
                }
                SetStatus("Pick a profile to load as the active user.");
            }
            var hostRt = menuLoadListHost.GetComponent<RectTransform>();
            if (hostRt != null)
                hostRt.sizeDelta = new Vector2(hostRt.sizeDelta.x, Mathf.Max(280f, -y + 16f));
        }

        void AddMenuLoadRow(string label, string profileId, ref float y)
        {
            bool canPick = !string.IsNullOrEmpty(profileId);
            var go = new GameObject(canPick ? profileId : "Empty", typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(menuLoadListHost, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-12f, 48f);
            rt.anchoredPosition = new Vector2(0f, y);
            go.GetComponent<Image>().color = new Color(0.16f, 0.18f, 0.22f, 1f);
            var tmp = MakeTmp(go.transform, "Label", label ?? "", 20f, Vector2.zero, Vector2.one, Vector2.zero);
            Stretch(tmp.rectTransform);
            tmp.alignment = TextAlignmentOptions.MidlineLeft;
            tmp.margin = new Vector4(16f, 0f, 16f, 0f);
            var btn = go.GetComponent<Button>();
            btn.interactable = canPick;
            if (canPick)
            {
                string id = profileId;
                btn.onClick.AddListener(() => ConfirmMenuLoadProfile(id));
            }
            y -= 56f;
        }

        TMP_InputField MakeMenuNameField(Transform parent)
        {
            var go = new GameObject("ProfileName", typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(480f, 48f);
            rt.anchoredPosition = new Vector2(0f, 36f);
            go.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.18f, 1f);
            var area = new GameObject("Text Area", typeof(RectTransform), typeof(RectMask2D));
            area.transform.SetParent(go.transform, false);
            var art = area.GetComponent<RectTransform>();
            art.anchorMin = Vector2.zero;
            art.anchorMax = Vector2.one;
            art.offsetMin = new Vector2(12f, 6f);
            art.offsetMax = new Vector2(-12f, -6f);
            var placeholder = MakeTmp(area.transform, "Placeholder", "Profile name", 20f, Vector2.zero, Vector2.one, Vector2.zero);
            Stretch(placeholder.rectTransform);
            placeholder.fontStyle = FontStyles.Italic;
            placeholder.color = new Color(1f, 1f, 1f, 0.35f);
            var text = MakeTmp(area.transform, "Text", "", 20f, Vector2.zero, Vector2.one, Vector2.zero);
            Stretch(text.rectTransform);
            var field = go.GetComponent<TMP_InputField>();
            field.textViewport = art;
            field.textComponent = text;
            field.placeholder = placeholder;
            field.characterLimit = PlayerProfileStore.ProfileNameMaxLength;
            field.lineType = TMP_InputField.LineType.SingleLine;
            return field;
        }

        void ShowOptionsPanel()
        {
            EnsureBuilt();
            HideProfilePanels();
            EnsureOptionsPanel();
            listeningHotkey = -1;
            RefreshOptionsLabels();
            if (optionsPanel != null) optionsPanel.SetActive(true);
            SetStatus("Options — sound, screen, unit panel side, and hotkeys persist.");
        }

        void HideOptionsPanel()
        {
            listeningHotkey = -1;
            if (optionsPanel != null) optionsPanel.SetActive(false);
        }

        void EnsureOptionsPanel()
        {
            if (menuRoot == null || optionsPanel != null) return;
            optionsPanel = new GameObject("OptionsPanel", typeof(RectTransform), typeof(Image));
            optionsPanel.transform.SetParent(menuRoot.transform, false);
            var rt = optionsPanel.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(760f, 720f);
            rt.anchoredPosition = new Vector2(0f, -20f);
            optionsPanel.GetComponent<Image>().color = new Color(0.1f, 0.12f, 0.14f, 0.98f);

            var title = MakeTmp(optionsPanel.transform, "OptionsTitle", "OPTIONS", 28f,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(700f, 36f));
            title.alignment = TextAlignmentOptions.Center;
            title.rectTransform.anchoredPosition = new Vector2(0f, -24f);
            title.color = new Color(0.92f, 0.86f, 0.7f);

            optionsStatusText = MakeTmp(optionsPanel.transform, "OptionsStatus", "", 18f,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(700f, 28f));
            optionsStatusText.alignment = TextAlignmentOptions.Center;
            optionsStatusText.rectTransform.anchoredPosition = new Vector2(0f, -54f);

            soundToggleButton = MakeButton(optionsPanel.transform, "OptionsSound", "Sound: On",
                new Vector2(-170f, 220f), new Vector2(300f, 40f));
            musicToggleButton = MakeButton(optionsPanel.transform, "OptionsMusic", "Music: On",
                new Vector2(170f, 220f), new Vector2(300f, 40f));
            screenModeButton = MakeButton(optionsPanel.transform, "ScreenMode", "Fullscreen",
                new Vector2(-170f, 170f), new Vector2(300f, 40f));
            resolutionButton = MakeButton(optionsPanel.transform, "Resolution", "1920x1080",
                new Vector2(170f, 170f), new Vector2(300f, 40f));
            soundToggleButton.onClick.AddListener(OnToggleSound);
            musicToggleButton.onClick.AddListener(OnToggleMusic);
            screenModeButton.onClick.AddListener(() =>
            {
                SomersetControlSettings.SetFullscreen(!SomersetControlSettings.Fullscreen);
                RefreshOptionsLabels();
            });
            resolutionButton.onClick.AddListener(() =>
            {
                SomersetControlSettings.CycleResolution();
                RefreshOptionsLabels();
            });

            optionsUnitPanelLeftButton = MakeButton(optionsPanel.transform, "OptionsUnitPanelLeft", "Unit Panel: Left",
                new Vector2(-170f, 120f), new Vector2(300f, 40f));
            optionsUnitPanelRightButton = MakeButton(optionsPanel.transform, "OptionsUnitPanelRight", "Unit Panel: Right",
                new Vector2(170f, 120f), new Vector2(300f, 40f));
            optionsUnitPanelLeftButton.onClick.AddListener(() => ApplyUnitInfoDock(UnitInfoDock.Left));
            optionsUnitPanelRightButton.onClick.AddListener(() => ApplyUnitInfoDock(UnitInfoDock.Right));

            hotkeyButtons = new Button[SomersetControlSettings.ActionCount];
            for (int i = 0; i < SomersetControlSettings.ActionCount; i++)
            {
                int action = i;
                float y = 70f - i * 42f;
                hotkeyButtons[i] = MakeButton(optionsPanel.transform, "Hotkey" + i, "",
                    new Vector2(0f, y), new Vector2(520f, 36f));
                hotkeyButtons[i].onClick.AddListener(() => BeginHotkeyListen(action));
            }

            var reset = MakeButton(optionsPanel.transform, "ResetHotkeys", "Reset Hotkeys",
                new Vector2(-140f, -320f), new Vector2(240f, 40f));
            reset.onClick.AddListener(() =>
            {
                SomersetControlSettings.ResetHotkeys();
                RefreshHotkeyLabels();
                SetOptionsStatus("Hotkeys restored to defaults.");
            });
            var back = MakeButton(optionsPanel.transform, "OptionsBack", "Back",
                new Vector2(140f, -320f), new Vector2(180f, 40f));
            back.onClick.AddListener(HideOptionsPanel);
            optionsPanel.SetActive(false);
            RefreshOptionsLabels();
        }

        void BeginHotkeyListen(int action)
        {
            listeningHotkey = action;
            RefreshHotkeyLabels();
            SetOptionsStatus("Press a key or mouse button for "
                             + SomersetControlSettings.ActionLabel((SomersetHotkeyAction)action)
                             + ". Esc cancels.");
        }

        void CaptureHotkeyListen()
        {
            if (listeningHotkey < 0) return;
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                listeningHotkey = -1;
                RefreshHotkeyLabels();
                SetOptionsStatus("Hotkey calibration cancelled.");
                return;
            }
            SomersetHotkeyBind bind = default;
            bool got = false;
            if (Input.GetMouseButtonDown(0)) { bind = new SomersetHotkeyBind { mouse = true, mouseButton = 0 }; got = true; }
            else if (Input.GetMouseButtonDown(1)) { bind = new SomersetHotkeyBind { mouse = true, mouseButton = 1 }; got = true; }
            else if (Input.GetMouseButtonDown(2)) { bind = new SomersetHotkeyBind { mouse = true, mouseButton = 2 }; got = true; }
            else
            {
                foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
                {
                    if (key == KeyCode.None || key == KeyCode.Escape) continue;
                    if (key >= KeyCode.Mouse0 && key <= KeyCode.Mouse6) continue;
                    if (!Input.GetKeyDown(key)) continue;
                    bind = new SomersetHotkeyBind { mouse = false, key = key };
                    got = true;
                    break;
                }
            }
            if (!got) return;
            if (!SomersetControlSettings.TrySet((SomersetHotkeyAction)listeningHotkey, bind, out string error))
            {
                SetOptionsStatus(error);
                return;
            }
            listeningHotkey = -1;
            RefreshHotkeyLabels();
            SetOptionsStatus("Hotkey saved.");
        }

        void RefreshOptionsLabels()
        {
            RefreshAudioToggleLabels();
            SomersetControlSettings.EnsureLoaded();
            SetButtonLabel(screenModeButton, SomersetControlSettings.Fullscreen ? "Screen: Fullscreen" : "Screen: Windowed");
            SetButtonLabel(resolutionButton, "Resolution: " + SomersetControlSettings.ScreenWidth + "x" + SomersetControlSettings.ScreenHeight);
            UnitInfoDock.Load();
            SetButtonLabel(optionsUnitPanelLeftButton, UnitInfoDock.Current == UnitInfoDock.Left
                ? "Unit Panel: Left  [on]" : "Unit Panel: Left");
            SetButtonLabel(optionsUnitPanelRightButton, UnitInfoDock.Current == UnitInfoDock.Right
                ? "Unit Panel: Right  [on]" : "Unit Panel: Right");
            RefreshUnitInfoDockLabels();
            RefreshHotkeyLabels();
        }

        void RefreshHotkeyLabels()
        {
            if (hotkeyButtons == null) return;
            for (int i = 0; i < hotkeyButtons.Length; i++)
            {
                if (hotkeyButtons[i] == null) continue;
                var action = (SomersetHotkeyAction)i;
                string label = SomersetControlSettings.ActionLabel(action) + ": "
                               + (listeningHotkey == i ? "press input…" : SomersetControlSettings.Format(action));
                SetButtonLabel(hotkeyButtons[i], label);
            }
        }

        void SetOptionsStatus(string msg)
        {
            if (optionsStatusText != null) optionsStatusText.text = msg ?? "";
            SetStatus(msg);
        }

        private void SetStatus(string msg)
        {
            if (statusText != null) statusText.text = msg ?? "";
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static TextMeshProUGUI MakeTmp(Transform parent, string name, string text, float size,
            Vector2 anchorMin, Vector2 anchorMax, Vector2 sizeDelta)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.sizeDelta = sizeDelta;
            rt.anchoredPosition = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static Button MakeButton(Transform parent, string name, string label, Vector2 anchoredPos,
            Vector2? size = null)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = size ?? new Vector2(300f, 52f);
            rt.anchoredPosition = anchoredPos;
            var img = go.GetComponent<Image>();
            img.color = new Color(0.22f, 0.28f, 0.36f, 1f);
            img.raycastTarget = true;
            var tmp = MakeTmp(go.transform, "Label", label, 22f, Vector2.zero, Vector2.one, Vector2.zero);
            Stretch(tmp.rectTransform);
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 22f;
            tmp.raycastTarget = false;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.interactable = true;
            return btn;
        }
    }
}
