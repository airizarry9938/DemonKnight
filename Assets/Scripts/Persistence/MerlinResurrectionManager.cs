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
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — wave loss screen pays no consolation gold; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    // tip: victory-four-panels — gold ledger is its own scroll panel in the 4-panel unit row; SoftPromote Persist untouched.
    // tip: hearts-inline-lists — victory ♥ lives in each name row (one list); SoftPromote Persist untouched.
    // tip: favorite-heart-land — FavoriteHeartBadge compiles from GameDataTypes + HardRestore; SoftPromote Persist untouched.
    // tip: victory-hearts — TOP UNITS | all-units horizontal split + favorite ♥ toggles; SoftPromote Persist untouched.
    // tip: victory-leaderboard — victory overlay: King's Draft card explainers, full roster scroll, top-units board.
    // tip: victory-panel-spacing — victory / deaths / survivors screens use smaller type, split columns, extra gap.
    // tip: fix-error-pause-lognoise — demote Play Mode milestone logs (Console Error Pause was freezing Editor).
    public class MerlinResurrectionManager : MonoBehaviour
    {
        public static MerlinResurrectionManager Instance;

        /// <summary>
        /// tip: peasant-hit-victory — a won wave must still find Merlin if the manager GO is inactive.
        /// </summary>
        public static MerlinResurrectionManager EnsureExists()
        {
            if (Instance != null)
            {
                if (!Instance.gameObject.activeSelf)
                    Instance.gameObject.SetActive(true);
                return Instance;
            }
            var found = FindFirstObjectByType<MerlinResurrectionManager>(FindObjectsInactive.Include);
            if (found != null)
            {
                Instance = found;
                if (!found.gameObject.activeSelf)
                    found.gameObject.SetActive(true);
                return found;
            }
            var go = new GameObject("MerlinResurrectionManager");
            return go.AddComponent<MerlinResurrectionManager>();
        }

        [Header("Resurrection Cutscene UI")]
        public GameObject resurrectionCanvas;
        public Animator merlinCutsceneAnimator;
        public TextMeshProUGUI loreNarrativeText;
        public GameObject legacyBankPanel;

        [Header("Persistent Bank Levels")]
        public int unspentLegacyPoints = 0;
        public int startingGoldBankLevel = 0;
        public int recruitmentDiscountLevel = 0;
        public int startingSupplyRationsLevel = 0;

        [Header("Uncapped Stackable Runes (Ranks 0–3)")]
        public int gossipRuneRank = 0;
        public int gamblerRuneRank = 0;
        public int bloodOathRuneRank = 0;
        public int peasantsCrownRuneRank = 0;

        [Header("Bank UI Labels")]
        public TextMeshProUGUI pointsAvailableText;
        public TextMeshProUGUI goldBankText;
        public TextMeshProUGUI discountBankText;
        public TextMeshProUGUI rationsBankText;
        public TextMeshProUGUI runeStatusText;

        private Button endRunButton;
        private Button nextNightButton;
        /// <summary>tip: fix-survivor-stats-victory-morale — morale footer (and fallback combined body).</summary>
        private TextMeshProUGUI deathsSurvivorsMoraleText;
        /// <summary>tip: victory-panel-spacing — left deaths column.</summary>
        private TextMeshProUGUI deathsColumnText;
        /// <summary>tip: victory-panel-spacing — right survivors column.</summary>
        private TextMeshProUGUI survivorsColumnText;
        /// <summary>tip: victory-four-panels — gold ledger sticky header.</summary>
        private TextMeshProUGUI victoryGoldLedgerHeaderText;
        /// <summary>tip: victory-four-panels — gold ledger scroll body (payout copy).</summary>
        private TextMeshProUGUI victoryGoldLedgerText;
        private string lastVictoryGoldLedger;
        /// <summary>tip: victory-leaderboard — top units from this wave's marched roster.</summary>
        private TextMeshProUGUI topUnitsLeaderboardText;
        private bool victoryDraftVisible;
        private string lastPromotionSummary;
        /// <summary>tip: survivors-promotions-scroll — sticky WARBAND PROMOTIONS header.</summary>
        private TextMeshProUGUI victoryPromotionHeaderText;
        /// <summary>tip: survivors-promotions-scroll — scroll body for the warband promotion list.</summary>
        private TextMeshProUGUI victoryPromotionBodyText;
        /// <summary>tip: victory-screen-layout — section title above the five info panels.</summary>
        private TextMeshProUGUI victoryInfoTitleText;
        /// <summary>tip: victory-screen-layout — draft status under the KING'S DRAFT title.</summary>
        private TextMeshProUGUI kingsDraftStatusText;
        /// <summary>Blocks double AdvanceNight when scene persistent + runtime listeners both fire.</summary>
        private bool advancingNight;
        /// <summary>One wire pass per victory/resurrection show — stops EndBattle double-bind logs.</summary>
        private int victoryShowId;
        private int victoryWiredForShowId = -1;
        private Coroutine victorySequenceRoutine;
        private Coroutine resurrectionSequenceRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[DemonKnight] Duplicate MerlinResurrectionManager destroyed (prevents double Next Night).");
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadBankData();
            // Runes disabled pending redesign — ranks stay zeroed.
            ZeroRuneRanks();
            if (resurrectionCanvas != null) resurrectionCanvas.SetActive(false);
            HideLegacyBankPanel();
            // Do NOT wire/promote victory UI on Awake — that activated the overlay mid-game
            // and double-fired with Start() (pause/play felt like double-click).
            CullDuplicateEventSystems();
        }

        private void Start()
        {
            HideLegacyBankPanel();
            CullDuplicateEventSystems();
            // Idle bind only (canvas stays hidden) — no PromoteVictoryCanvas.
            WireAbandonScreenButtons(promoteOverlay: false, force: false);
            // tip: fix-menu-eventsystem-raycast — Wire* must never leave ResurrectionCanvas active at boot
            // (sort 5000–32000 full-screen Image steals every Main Menu click).
            // tip: peasant-hit-victory — do not hide a victory overlay that this show already promoted.
            if (victoryShowId == 0 && resurrectionCanvas != null && resurrectionCanvas.activeSelf)
                resurrectionCanvas.SetActive(false);
            MainMenuUI.EnsureEventSystem();
        }

        /// <summary>
        /// Idempotent button bind. <paramref name="promoteOverlay"/> true only when showing
        /// victory/defeat UI. Second call for the same show is a no-op.
        /// </summary>
        void WireAbandonScreenButtons(bool promoteOverlay = true, bool force = false)
        {
            if (!force && promoteOverlay && victoryWiredForShowId == victoryShowId)
                return;

            HideLegacyBankPanel();
            WireNextNightButton(promoteOverlay);
            WireEndRunButton(promoteOverlay);
            if (promoteOverlay)
                victoryWiredForShowId = victoryShowId;
        }

        void BeginVictoryShow()
        {
            victoryShowId++;
            victoryWiredForShowId = -1;
            CullDuplicateEventSystems();
        }

        /// <summary>
        /// Legacy Merlin bank UI is removed — Next Night advances the run instead.
        /// </summary>
        void HideLegacyBankPanel()
        {
            EnsureLegacyBankPanelRef();
            if (legacyBankPanel != null)
                legacyBankPanel.SetActive(false);

            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
            {
                if (t == null || !t.gameObject.scene.IsValid()) continue;
                string n = t.gameObject.name ?? "";
                if (n.Equals("LegacyBankPanel", StringComparison.OrdinalIgnoreCase)
                    || n.Equals("BankPanel", StringComparison.OrdinalIgnoreCase))
                    t.gameObject.SetActive(false);
            }
        }

        /// <summary>
        /// Next Night → StartNextTimelineRun (mid-run keep-wave OR defeat wave→1).
        /// Single listener only — clears persistent Inspector wiring.
        /// </summary>
        private void WireNextNightButton(bool promoteOverlay)
        {
            EnsureResurrectionCanvas();
            if (promoteOverlay) PromoteVictoryCanvas();
            CullDuplicateEventSystems();
            // Parent to canvas (not the 900×520 panel) so buttons sit on screen bottom.
            Transform host = GetVictoryButtonHost();
            if (host == null) return;

            nextNightButton = FindPanelButton(host, "NextNight", "Next Night", "NextRun", "Next Timeline", "Next Run");
            if (nextNightButton == null)
                nextNightButton = FindPanelButton(GetAbandonHost(), "NextNight", "Next Night", "NextRun", "Next Timeline", "Next Run");
            if (nextNightButton == null)
                nextNightButton = CreateNextNightButton(host);
            else
                nextNightButton.transform.SetParent(host, false);

            if (nextNightButton == null) return;
            StyleVictoryActionButton(
                nextNightButton,
                "NextNight",
                "Next Night",
                new Vector2(168f, 22f),
                new Color(0.85f, 0.62f, 0.12f, 1f)); // bright amber — screen-bottom
            BindButtonOnce(nextNightButton, StartNextTimelineRun);
            nextNightButton.interactable = true;
            nextNightButton.gameObject.SetActive(true);
            nextNightButton.transform.SetAsLastSibling();
            if (promoteOverlay)
                Debug.Log("[DemonKnight] Next Night button wired + visible on victory canvas.");
        }

        /// <summary>
        /// Camelot abandon / end-of-run screen: End Run closes the cutscene and opens Main Menu.
        /// </summary>
        private void WireEndRunButton(bool promoteOverlay)
        {
            EnsureResurrectionCanvas();
            if (promoteOverlay) PromoteVictoryCanvas();
            Transform host = GetVictoryButtonHost();
            if (host == null) return;

            endRunButton = FindPanelButton(host, "EndRun", "End Run", "Abandon Camelot", "Return to Menu");
            if (endRunButton == null)
                endRunButton = FindPanelButton(GetAbandonHost(), "EndRun", "End Run", "Abandon Camelot", "Return to Menu");
            if (endRunButton == null)
                endRunButton = CreateEndRunButton(host);
            else
                endRunButton.transform.SetParent(host, false);

            if (endRunButton == null) return;
            StyleVictoryActionButton(
                endRunButton,
                "EndRun",
                "End Run",
                new Vector2(-168f, 22f),
                new Color(0.55f, 0.18f, 0.16f, 1f));
            BindButtonOnce(endRunButton, EndRunToMainMenu);
            endRunButton.interactable = true;
            endRunButton.gameObject.SetActive(true);
            endRunButton.transform.SetAsLastSibling();
        }

        /// <summary>Canvas root — buttons use screen-bottom anchors (panel-relative hid them).</summary>
        Transform GetVictoryButtonHost()
        {
            EnsureResurrectionCanvas();
            return resurrectionCanvas != null ? resurrectionCanvas.transform : null;
        }

        /// <summary>Fresh onClick with exactly one runtime listener (no stacking across Sync/domain reloads).</summary>
        static void BindButtonOnce(Button button, UnityEngine.Events.UnityAction action)
        {
            if (button == null || action == null) return;
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(action);
        }

        Transform GetAbandonHost()
        {
            EnsureResurrectionCanvas();
            if (resurrectionCanvas == null) return null;
            var panel = resurrectionCanvas.transform.Find("ResurrectionPanel");
            return panel != null ? panel : resurrectionCanvas.transform;
        }

        /// <summary>Victory overlay must beat town HUD / boss dialog / nested pew canvases.</summary>
        void PromoteVictoryCanvas()
        {
            if (resurrectionCanvas == null) return;
            // Manager must be active for coroutines / button wiring.
            if (!gameObject.activeInHierarchy)
                gameObject.SetActive(true);

            var canvas = resurrectionCanvas.GetComponent<Canvas>();
            if (canvas == null) canvas = resurrectionCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.overrideSorting = true;
            canvas.sortingOrder = 32000;
            if (resurrectionCanvas.GetComponent<GraphicRaycaster>() == null)
                resurrectionCanvas.AddComponent<GraphicRaycaster>();
            var cg = resurrectionCanvas.GetComponent<CanvasGroup>();
            if (cg == null) cg = resurrectionCanvas.AddComponent<CanvasGroup>();
            cg.alpha = 1f;
            cg.interactable = true;
            cg.blocksRaycasts = true;
            cg.ignoreParentGroups = true;
            resurrectionCanvas.SetActive(true);
            var panel = resurrectionCanvas.transform.Find("ResurrectionPanel");
            if (panel != null)
            {
                panel.gameObject.SetActive(true);
                var prt = panel as RectTransform;
                if (prt != null)
                {
                    // Stretch panel full-screen so lore + chrome aren't clipped off a tiny box.
                    prt.anchorMin = Vector2.zero;
                    prt.anchorMax = Vector2.one;
                    prt.offsetMin = Vector2.zero;
                    prt.offsetMax = Vector2.zero;
                    prt.localScale = Vector3.one;
                }
            }
            ResolveLoreNarrativeText();
            LayoutVictoryReadability();
        }

        void ResolveLoreNarrativeText()
        {
            if (loreNarrativeText != null) return;
            if (resurrectionCanvas == null) return;
            foreach (var tmp in resurrectionCanvas.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp == null) continue;
                string n = tmp.gameObject.name ?? "";
                if (n.IndexOf("Lore", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Narrative", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    loreNarrativeText = tmp;
                    return;
                }
            }
        }

        /// <summary>
        /// Exactly one EventSystem. Duplicates (domain reload / runtime create) make every
        /// UI click fire twice — Andrew's pause/play "double-click" feel.
        /// tip: fix-menu-eventsystem-raycast — also re-activate a disabled keep + restore InputModule
        /// (a disabled leftover EventSystem left ALL menu buttons looking fine but dead).
        /// </summary>
        static void CullDuplicateEventSystems()
        {
            // Shared path with MainMenuUI so boot menu never depends on Merlin existing in scene.
            MainMenuUI.EnsureEventSystem();
        }

        /// <summary>
        /// Force large, high-contrast action buttons at the bottom of the victory panel
        /// so Downloads scenes / dark purple leftovers never leave Andrew with an empty screen.
        /// </summary>
        static void StyleVictoryActionButton(
            Button button, string name, string label, Vector2 anchored, Color color)
        {
            if (button == null) return;
            button.gameObject.name = name;
            var rt = button.GetComponent<RectTransform>();
            if (rt == null) return;
            // Bottom-center of host — always on-screen regardless of panel size / aspect.
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = anchored;
            // tip: victory-screen-layout — End Run / Next Night stay large and readable.
            rt.sizeDelta = new Vector2(280f, 68f);
            rt.localScale = Vector3.one;

            var img = button.GetComponent<Image>();
            if (img == null) img = button.gameObject.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = true;
            button.targetGraphic = img;
            button.transition = Selectable.Transition.ColorTint;
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.95f, 0.8f, 1f);
            colors.pressedColor = new Color(0.85f, 0.75f, 0.55f, 1f);
            colors.selectedColor = Color.white;
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            button.colors = colors;

            var tmp = button.GetComponentInChildren<TextMeshProUGUI>(true);
            if (tmp == null)
            {
                var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
                labelGo.transform.SetParent(button.transform, false);
                var lrt = labelGo.GetComponent<RectTransform>();
                lrt.anchorMin = Vector2.zero;
                lrt.anchorMax = Vector2.one;
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                tmp = labelGo.GetComponent<TextMeshProUGUI>();
            }
            tmp.gameObject.SetActive(true);
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 28f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = new Color(0.08f, 0.06f, 0.04f, 1f); // dark ink on amber
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.lineSpacing = 4f;
        }

        void EnsureLegacyBankPanelRef()
        {
            if (legacyBankPanel != null) return;
            var found = GameObject.Find("LegacyBankPanel");
            if (found == null) found = GameObject.Find("BankPanel");
            if (found != null) legacyBankPanel = found;
        }

        void EnsureResurrectionCanvas()
        {
            if (resurrectionCanvas != null && !IsVictoryCanvasHost(resurrectionCanvas))
                resurrectionCanvas = null;
            if (resurrectionCanvas != null)
            {
                // Keep even if inactive — PromoteVictoryCanvas will activate.
                KeepVictoryCanvasAlive(resurrectionCanvas);
                return;
            }
            // GameObject.Find skips inactive — search all transforms for Downloads scenes.
            // Prefer ResurrectionCanvas. Never bind the Merlin manager GO as the overlay.
            GameObject namedCanvas = null;
            GameObject merlinNamedCanvas = null;
            var all = FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] == null) continue;
                string n = all[i].name ?? "";
                if (n.Equals("ResurrectionCanvas", StringComparison.OrdinalIgnoreCase)
                    && IsVictoryCanvasHost(all[i].gameObject))
                {
                    namedCanvas = all[i].gameObject;
                    break;
                }
                if (merlinNamedCanvas == null
                    && n.Equals("MerlinResurrection", StringComparison.OrdinalIgnoreCase)
                    && IsVictoryCanvasHost(all[i].gameObject))
                    merlinNamedCanvas = all[i].gameObject;
            }
            resurrectionCanvas = namedCanvas ?? merlinNamedCanvas;
            if (resurrectionCanvas != null)
            {
                KeepVictoryCanvasAlive(resurrectionCanvas);
                return;
            }
            BuildRuntimeVictoryCanvas();
        }

        static bool IsVictoryCanvasHost(GameObject go)
        {
            if (go == null) return false;
            if (go.GetComponent<MerlinResurrectionManager>() != null) return false;
            return true;
        }

        /// <summary>
        /// tip: peasant-hit-victory — keep the overlay off the battlefield so toggling the
        /// arena after a won wave cannot hide Gold / TOP UNITS / Deaths / Survivors / Next Night.
        /// </summary>
        static void KeepVictoryCanvasAlive(GameObject canvasGo)
        {
            if (canvasGo == null) return;
            Transform t = canvasGo.transform;
            if (t.parent == null) return;
            string parentName = t.parent.name ?? "";
            if (parentName.IndexOf("Battlefield", StringComparison.OrdinalIgnoreCase) >= 0
                || parentName.IndexOf("Arena", StringComparison.OrdinalIgnoreCase) >= 0
                || (t.parent.GetComponent<MerlinResurrectionManager>() != null))
                t.SetParent(null, true);
        }

        /// <summary>Downloads scenes sometimes lack ResurrectionCanvas — build a minimal victory overlay.</summary>
        void BuildRuntimeVictoryCanvas()
        {
            var canvasGo = new GameObject("ResurrectionCanvas", typeof(RectTransform), typeof(Canvas),
                typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 5000;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var panel = new GameObject("ResurrectionPanel", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvasGo.transform, false);
            var prt = panel.GetComponent<RectTransform>();
            prt.anchorMin = Vector2.zero;
            prt.anchorMax = Vector2.one;
            prt.offsetMin = Vector2.zero;
            prt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.08f, 0.92f);
            try
            {
                var img = panel.GetComponent<Image>();
                var rt = panel.GetComponent<RectTransform>();
                // Shared victory / Merlin canvas — prefer Merlin slot, else Victory.
                if (!SceneBackgroundApplier.ApplyToUiHost(SceneBackgroundSlot.MerlinResurrection, img, rt))
                    SceneBackgroundApplier.ApplyToUiHost(SceneBackgroundSlot.VictoryOverlay, img, rt);
            }
            catch { /* ignore */ }

            var loreGo = new GameObject("LoreNarrative", typeof(RectTransform), typeof(TextMeshProUGUI));
            loreGo.transform.SetParent(panel.transform, false);
            var lrt = loreGo.GetComponent<RectTransform>();
            lrt.anchorMin = new Vector2(0.1f, 0.35f);
            lrt.anchorMax = new Vector2(0.9f, 0.85f);
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            loreNarrativeText = loreGo.GetComponent<TextMeshProUGUI>();
            loreNarrativeText.alignment = TextAlignmentOptions.Center;
            loreNarrativeText.fontSize = 22f;
            loreNarrativeText.lineSpacing = 10f;
            loreNarrativeText.paragraphSpacing = 8f;
            loreNarrativeText.textWrappingMode = TextWrappingModes.Normal;
            loreNarrativeText.color = new Color(0.95f, 0.88f, 0.65f);

            var statusGo = new GameObject("RuneStatus", typeof(RectTransform), typeof(TextMeshProUGUI));
            statusGo.transform.SetParent(panel.transform, false);
            var srt = statusGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.15f, 0.18f);
            srt.anchorMax = new Vector2(0.85f, 0.32f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            runeStatusText = statusGo.GetComponent<TextMeshProUGUI>();
            runeStatusText.alignment = TextAlignmentOptions.Center;
            runeStatusText.fontSize = 16f;
            runeStatusText.lineSpacing = 6f;
            runeStatusText.textWrappingMode = TextWrappingModes.Normal;
            runeStatusText.color = new Color(0.8f, 0.85f, 0.9f);

            resurrectionCanvas = canvasGo;
            canvasGo.SetActive(false);
            Debug.Log("[DemonKnight] Built runtime ResurrectionCanvas for victory / Next Night.");
        }

        /// <summary>
        /// Mid-run wave win: victory message + Next Night (ContinueAfterWaveVictory — keep wave index).
        /// </summary>
        public void TriggerWaveVictoryScreen(int waveCleared, int goldEarned, string flockBreakdown = null)
        {
            if (!gameObject.activeInHierarchy)
                gameObject.SetActive(true);
            BeginVictoryShow();
            EnsureResurrectionCanvas();
            KeepVictoryCanvasAlive(resurrectionCanvas);
            PromoteVictoryCanvas();
            CullDuplicateEventSystems();
            var loopFlag = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (loopFlag != null)
                loopFlag.pendingMidRunWaveVictory = true;
            if (string.IsNullOrEmpty(flockBreakdown))
            {
                var loop = loopFlag ?? GameLoopManager.Instance;
                flockBreakdown = loop != null ? loop.lastFlockUpkeepBreakdown : null;
            }
            string mythic = "";
            var loopMythic = GameLoopManager.Instance;
            if (loopMythic != null && loopMythic.lastMythicVesselAscensionBanner)
            {
                mythic = "\n<color=#FFD700><b>MYTHIC VESSEL ASCENDED</b> — a bloodline awakens (+25% HP/ATK/SPD).</color>\n";
                loopMythic.lastMythicVesselAscensionBanner = false;
            }
            string promo = loopMythic != null && !string.IsNullOrEmpty(loopMythic.lastPromotionCardText)
                ? "\n" + loopMythic.lastPromotionCardText + "\n"
                : "";
            var dmgLoop = loopFlag ?? GameLoopManager.Instance;
            string dmgTotals = dmgLoop != null ? dmgLoop.FormatWaveDamageTotals() : "";
            lastVictoryGoldLedger = string.IsNullOrEmpty(dmgTotals)
                ? (flockBreakdown ?? "")
                : ((flockBreakdown ?? "") + "\n\n" + dmgTotals);
            lastPromotionSummary = promo;
            string msg =
                $"<b>VICTORY</b> — Wave {waveCleared} cleared (+{goldEarned}g).{mythic}\n"
                + "Pick a reward and a King's Draft card, then press <b>Next Night</b>. Survivors return to the pews with ★.";
            victoryDraftVisible = true;
            EnsureKingsDraftButtons();
            EnsureVictoryRewardCards();
            RefreshVictoryRewardCards();
            LayoutVictoryReadability();
            // Buttons once — coroutine must not re-wire (that logged Wire* twice per EndBattle).
            HideLegacyBankPanel();
            PerkDraftManager.SuppressAllPerkUi();
            ResolveLoreNarrativeText();
            if (loreNarrativeText != null)
            {
                loreNarrativeText.text = msg;
                FitVictoryNewsScroll(loreNarrativeText);
            }
            RefreshDeathsSurvivorsMoralePanel();
            WireAbandonScreenButtons(promoteOverlay: true, force: true);
            // Hard guarantee: Next Night exists, active, on canvas, clickable.
            ForceVictoryNextNightVisible();
            RefreshBankUI();
            if (victorySequenceRoutine != null)
                StopCoroutine(victorySequenceRoutine);
            victorySequenceRoutine = StartCoroutine(PlayWaveVictorySequence(msg));
        }

        /// <summary>
        /// tip: pew-return-stars-night — mid-run wave loss is NOT run end. Survivors return to pews with ★;
        /// unhired pews persist. Next Night → ContinueAfterWaveVictory (retry same wave index).
        /// Run ends only on win or when the player cannot purchase any soldiers.
        /// </summary>
        public void TriggerWaveDefeatContinueScreen(int waveFailed, int goldEarned)
        {
            goldEarned = 0; // tip: no-gold-on-wipe — defeat screen never reports consolation gold
            if (!gameObject.activeInHierarchy)
                gameObject.SetActive(true);
            BeginVictoryShow();
            EnsureResurrectionCanvas();
            PromoteVictoryCanvas();
            CullDuplicateEventSystems();
            var loopFlag = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (loopFlag != null)
                loopFlag.pendingMidRunWaveVictory = true;
            lastVictoryGoldLedger = "";
            lastPromotionSummary = "";
            victoryDraftVisible = false;
            HideKingsDraftChrome();
            string msg =
                $"<b>WAVE LOST</b> — Wave {waveFailed}. No gold this wave.\n"
                + "Survivors return to the pews. Press <b>Next Night</b> to continue, or <b>End Run</b> for the Main Menu.";
            LayoutVictoryReadability();
            HideLegacyBankPanel();
            PerkDraftManager.SuppressAllPerkUi();
            ResolveLoreNarrativeText();
            if (loreNarrativeText != null)
            {
                loreNarrativeText.text = msg;
                FitVictoryNewsScroll(loreNarrativeText);
            }
            RefreshDeathsSurvivorsMoralePanel();
            WireAbandonScreenButtons(promoteOverlay: true, force: true);
            ForceVictoryNextNightVisible();
            RefreshBankUI();
            if (victorySequenceRoutine != null)
                StopCoroutine(victorySequenceRoutine);
            victorySequenceRoutine = StartCoroutine(PlayWaveVictorySequence(msg));
            Debug.Log(
                "[DemonKnight] Wave defeat continue screen — survivors on pews tip pew-return-stars-night.");
        }

        /// <summary>
        /// tip: fix-survivor-stats-victory-morale — ensure DeathsSurvivorsMorale panel exists
        /// on the victory / Merlin canvas and fill it from GameLoopManager.
        /// </summary>
        public void RefreshDeathsSurvivorsMoralePanel()
        {
            EnsureDeathsSurvivorsMoralePanel();
            LayoutVictoryReadability();
            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            // tip: hearts-inline-lists — Body TMP is header-only; unit names live in UnitRosterList rows.
            string deaths = loop != null
                ? loop.FormatDeathsColumnHeader()
                : "<color=#FF8888><b>Deaths</b></color>";
            string survivors = loop != null
                ? loop.FormatSurvivorsColumnHeader()
                : "<color=#7CFF9A><b>Survivors</b></color>";
            string morale = loop != null
                ? loop.FormatMoraleFooter()
                : "<b>DEATHS / SURVIVORS / MORALE</b>";
            // tip: survivors-promotions-scroll — promotions stay in their own scroll panel, not the Survivors header.
            EnsureVictoryPromotionPanel();
            if (deathsColumnText != null)
            {
                deathsColumnText.text = deaths;
                deathsColumnText.gameObject.SetActive(true);
            }
            if (survivorsColumnText != null)
            {
                survivorsColumnText.text = survivors;
                survivorsColumnText.gameObject.SetActive(true);
            }
            EnsureTopUnitsLeaderboard();
            if (topUnitsLeaderboardText != null)
            {
                topUnitsLeaderboardText.text = loop != null
                    ? loop.FormatTopUnitsLeaderboardHeader()
                    : "<color=#FFD700><b>TOP UNITS</b></color>";
                topUnitsLeaderboardText.gameObject.SetActive(true);
            }
            // tip: hearts-inline-lists — one interactive ♥+name list per column (no second strip).
            RebuildVictoryFavoriteRows(loop);
            EnsureVictoryGoldLedger();
            FitRosterColumn(deathsColumnText);
            FitRosterColumn(survivorsColumnText);
            FitRosterColumn(topUnitsLeaderboardText);
            FitGoldLedgerPanel();
            FitVictoryPromotionPanel();
            if (deathsSurvivorsMoraleText != null)
            {
                deathsSurvivorsMoraleText.text = morale;
                deathsSurvivorsMoraleText.gameObject.SetActive(true);
                LayoutVictoryReadability();
                FitVictoryNewsScroll(deathsSurvivorsMoraleText);
            }
            // Also mirror into runeStatus when dedicated TMP missing (Downloads partial UI).
            else if (runeStatusText != null)
                runeStatusText.text = loop != null
                    ? loop.FormatDeathsSurvivorsMoralePanel()
                    : morale;
        }

        void EnsureDeathsSurvivorsMoralePanel()
        {
            EnsureResurrectionCanvas();
            Transform host = GetVictoryPanelHost();
            if (host == null) return;

            deathsColumnText = EnsureRosterColumn(host, "DeathsColumn", deathsColumnText);
            survivorsColumnText = EnsureRosterColumn(host, "SurvivorsColumn", survivorsColumnText);
            EnsureTopUnitsLeaderboard();
            EnsureVictoryGoldLedger();
            EnsureVictoryPromotionPanel();

            if (deathsSurvivorsMoraleText == null)
            {
                Transform existing = host.Find("DeathsSurvivorsMorale");
                if (existing == null)
                {
                    var moraleScroll = host.Find("VictoryMoraleScroll");
                    if (moraleScroll != null) existing = moraleScroll.Find("DeathsSurvivorsMorale");
                }
                if (existing != null)
                    deathsSurvivorsMoraleText = existing.GetComponent<TextMeshProUGUI>();
            }
            if (deathsSurvivorsMoraleText == null)
            {
                var go = new GameObject("DeathsSurvivorsMorale", typeof(RectTransform), typeof(TextMeshProUGUI));
                go.transform.SetParent(host, false);
                deathsSurvivorsMoraleText = go.GetComponent<TextMeshProUGUI>();
            }
            StyleReadableTmp(deathsSurvivorsMoraleText, 16f, TextAlignmentOptions.Center, new Color(0.9f, 0.88f, 0.78f, 1f));
            LayoutVictoryReadability();
        }

        Transform GetVictoryPanelHost()
        {
            if (resurrectionCanvas == null) return null;
            return resurrectionCanvas.transform.Find("ResurrectionPanel") ?? resurrectionCanvas.transform;
        }

        TextMeshProUGUI EnsureRosterColumn(Transform host, string name, TextMeshProUGUI cached)
        {
            if (cached != null)
            {
                EnsureInlineRosterChrome(cached.rectTransform.parent as RectTransform, cached);
                return cached;
            }
            Transform existing = host.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform));
            if (existing == null) go.transform.SetParent(host, false);

            Transform textTf = go.transform.Find("Body");
            TextMeshProUGUI tmp;
            if (textTf == null)
            {
                var body = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
                body.transform.SetParent(go.transform, false);
                tmp = body.GetComponent<TextMeshProUGUI>();
            }
            else tmp = textTf.GetComponent<TextMeshProUGUI>();

            var rt = go.GetComponent<RectTransform>();
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var plate = go.GetComponent<Image>();
            if (plate == null) plate = go.AddComponent<Image>();
            plate.color = new Color(0.04f, 0.05f, 0.08f, 0.35f);
            plate.raycastTarget = true;
            // tip: survivors-promotions-scroll — clip the whole column so a long roster cannot paint over reward cards.
            EnsureVictoryPanelClip(rt);
            // Viewport mask still clips the scrolling body; the column mask stops overflow clicks.
            StyleReadableTmp(tmp, 18f, TextAlignmentOptions.TopLeft, new Color(0.92f, 0.90f, 0.80f, 1f));
            tmp.lineSpacing = 2f;
            tmp.margin = new Vector4(8f, 6f, 8f, 4f);
            EnsureInlineRosterChrome(rt, tmp);
            return tmp;
        }

        /// <summary>
        /// tip: hearts-inline-lists — sticky header Body + scrollable UnitRosterList.
        /// Destroys leftover FavoriteHeartStrip so old Sync'd scenes never show two lists.
        /// </summary>
        void EnsureInlineRosterChrome(RectTransform column, TextMeshProUGUI headerBody)
        {
            if (column == null || headerBody == null) return;

            Transform legacyStrip = column.Find("FavoriteHeartStrip");
            if (legacyStrip != null)
                DestroyImmediate(legacyStrip.gameObject);

            var bodyRt = headerBody.rectTransform;
            bodyRt.SetParent(column, false);
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.sizeDelta = new Vector2(-12f, 0f);
            var bodyFitter = headerBody.GetComponent<ContentSizeFitter>();
            if (bodyFitter == null) bodyFitter = headerBody.gameObject.AddComponent<ContentSizeFitter>();
            bodyFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            bodyFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            headerBody.raycastTarget = false;
            headerBody.overflowMode = TextOverflowModes.Truncate;

            Transform viewportTf = column.Find("RosterViewport");
            GameObject viewportGo;
            if (viewportTf == null)
            {
                viewportGo = new GameObject("RosterViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
                viewportGo.transform.SetParent(column, false);
            }
            else viewportGo = viewportTf.gameObject;

            var viewportRt = viewportGo.GetComponent<RectTransform>();
            var viewportImg = viewportGo.GetComponent<Image>();
            if (viewportImg == null) viewportImg = viewportGo.AddComponent<Image>();
            viewportImg.color = new Color(0f, 0f, 0f, 0.01f);
            viewportImg.raycastTarget = true;
            if (viewportGo.GetComponent<RectMask2D>() == null)
                viewportGo.AddComponent<RectMask2D>();

            Transform listTf = column.Find("UnitRosterList");
            if (listTf == null)
                listTf = viewportGo.transform.Find("UnitRosterList");
            GameObject listGo;
            if (listTf == null)
            {
                listGo = new GameObject(
                    "UnitRosterList",
                    typeof(RectTransform),
                    typeof(VerticalLayoutGroup),
                    typeof(ContentSizeFitter));
                listGo.transform.SetParent(viewportGo.transform, false);
            }
            else
            {
                listGo = listTf.gameObject;
                if (listGo.transform.parent != viewportGo.transform)
                    listGo.transform.SetParent(viewportGo.transform, false);
            }

            var listRt = listGo.GetComponent<RectTransform>();
            listRt.anchorMin = new Vector2(0f, 1f);
            listRt.anchorMax = new Vector2(1f, 1f);
            listRt.pivot = new Vector2(0.5f, 1f);
            listRt.anchoredPosition = Vector2.zero;
            listRt.sizeDelta = new Vector2(0f, 0f);

            var vlg = listGo.GetComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.UpperLeft;
            vlg.childControlHeight = true;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.spacing = 4f;
            vlg.padding = new RectOffset(6, 6, 2, 6);

            var listFitter = listGo.GetComponent<ContentSizeFitter>();
            listFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            listFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var scroll = column.GetComponent<ScrollRect>();
            if (scroll == null) scroll = column.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewportRt;
            scroll.content = listRt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            LayoutInlineRosterChrome(column, headerBody);
        }

        static void LayoutInlineRosterChrome(RectTransform column, TextMeshProUGUI headerBody)
        {
            if (column == null || headerBody == null) return;
            Canvas.ForceUpdateCanvases();
            headerBody.ForceMeshUpdate();
            float headerH = ClampVictoryHeaderHeight(column, headerBody.preferredHeight + 10f);
            var bodyRt = headerBody.rectTransform;
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(40f, column.rect.width - 12f));
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, headerH);

            Transform viewportTf = column.Find("RosterViewport");
            if (viewportTf == null) return;
            var viewportRt = viewportTf as RectTransform;
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = new Vector2(4f, 4f);
            viewportRt.offsetMax = new Vector2(-4f, -(headerH + 6f));
            EnsureVictoryPanelClip(column);
        }

        void EnsureTopUnitsLeaderboard()
        {
            Transform host = GetVictoryPanelHost();
            if (host == null) return;
            topUnitsLeaderboardText = EnsureRosterColumn(host, "TopUnitsLeaderboard", topUnitsLeaderboardText);
        }

        static void FitRosterColumn(TextMeshProUGUI tmp)
        {
            if (tmp == null) return;
            var host = tmp.rectTransform.parent as RectTransform;
            if (host == null) return;
            LayoutInlineRosterChrome(host, tmp);
            Canvas.ForceUpdateCanvases();
            Transform listTf = host.Find("RosterViewport/UnitRosterList") ?? host.Find("UnitRosterList");
            var listRt = listTf as RectTransform;
            if (listRt != null)
            {
                float width = Mathf.Max(80f, host.rect.width - 16f);
                listRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
                LayoutRebuilder.ForceRebuildLayoutImmediate(listRt);
                float preferred = LayoutUtility.GetPreferredHeight(listRt);
                var viewport = listRt.parent as RectTransform;
                float minH = viewport != null ? Mathf.Max(24f, viewport.rect.height) : 24f;
                listRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(minH, preferred));
            }
            EnsureVictoryPanelClip(host);
            var scroll = host.GetComponent<ScrollRect>();
            if (scroll != null)
            {
                scroll.vertical = true;
                scroll.verticalNormalizedPosition = 1f;
            }
        }

        /// <summary>
        /// tip: victory-four-panels — gold ledger is the same panel type as TOP UNITS / Deaths / Survivors:
        /// sticky header + scrollable body. Migrates the old full-width TMP band.
        /// </summary>
        void EnsureVictoryGoldLedger()
        {
            Transform host = GetVictoryPanelHost();
            if (host == null) return;

            Transform existing = host.Find("VictoryGoldLedger");
            GameObject go;
            if (existing == null)
            {
                go = new GameObject("VictoryGoldLedger", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(host, false);
            }
            else go = existing.gameObject;

            var plate = go.GetComponent<Image>();
            if (plate == null) plate = go.AddComponent<Image>();
            plate.color = new Color(0.04f, 0.05f, 0.08f, 0.35f);
            plate.raycastTarget = true;
            EnsureVictoryPanelClip(go.GetComponent<RectTransform>());

            var legacyRootTmp = go.GetComponent<TextMeshProUGUI>();
            if (legacyRootTmp != null)
                DestroyImmediate(legacyRootTmp);

            Transform headerTf = go.transform.Find("Body");
            if (headerTf == null)
            {
                var body = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
                body.transform.SetParent(go.transform, false);
                victoryGoldLedgerHeaderText = body.GetComponent<TextMeshProUGUI>();
            }
            else victoryGoldLedgerHeaderText = headerTf.GetComponent<TextMeshProUGUI>();

            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (victoryGoldLedgerHeaderText != null)
            {
                victoryGoldLedgerHeaderText.text = loop != null
                    ? loop.FormatVictoryGoldLedgerHeader()
                    : "<color=#FFD700><b>VICTORY GOLD LEDGER</b></color>";
                StyleReadableTmp(victoryGoldLedgerHeaderText, 18f, TextAlignmentOptions.TopLeft, new Color(0.95f, 0.86f, 0.55f, 1f));
                victoryGoldLedgerHeaderText.lineSpacing = 2f;
                victoryGoldLedgerHeaderText.margin = new Vector4(8f, 6f, 8f, 4f);
                victoryGoldLedgerHeaderText.raycastTarget = false;
                victoryGoldLedgerHeaderText.overflowMode = TextOverflowModes.Truncate;
            }

            Transform viewportTf = go.transform.Find("LedgerViewport");
            GameObject viewportGo;
            if (viewportTf == null)
            {
                viewportGo = new GameObject("LedgerViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
                viewportGo.transform.SetParent(go.transform, false);
            }
            else viewportGo = viewportTf.gameObject;
            var viewportImg = viewportGo.GetComponent<Image>();
            if (viewportImg == null) viewportImg = viewportGo.AddComponent<Image>();
            viewportImg.color = new Color(0f, 0f, 0f, 0.01f);
            viewportImg.raycastTarget = true;
            if (viewportGo.GetComponent<RectMask2D>() == null)
                viewportGo.AddComponent<RectMask2D>();

            Transform bodyTf = viewportGo.transform.Find("LedgerBody");
            if (bodyTf == null)
                bodyTf = go.transform.Find("LedgerBody");
            if (bodyTf == null)
            {
                var ledgerGo = new GameObject("LedgerBody", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
                ledgerGo.transform.SetParent(viewportGo.transform, false);
                victoryGoldLedgerText = ledgerGo.GetComponent<TextMeshProUGUI>();
            }
            else
            {
                if (bodyTf.parent != viewportGo.transform)
                    bodyTf.SetParent(viewportGo.transform, false);
                victoryGoldLedgerText = bodyTf.GetComponent<TextMeshProUGUI>();
            }

            if (victoryGoldLedgerText != null)
            {
                StyleReadableTmp(victoryGoldLedgerText, 16f, TextAlignmentOptions.TopLeft, new Color(0.95f, 0.86f, 0.55f, 1f));
                victoryGoldLedgerText.lineSpacing = 4f;
                victoryGoldLedgerText.paragraphSpacing = 4f;
                victoryGoldLedgerText.margin = new Vector4(8f, 4f, 8f, 8f);
                victoryGoldLedgerText.text = LedgerBodyCopy(lastVictoryGoldLedger);
                var fitter = victoryGoldLedgerText.GetComponent<ContentSizeFitter>();
                if (fitter == null) fitter = victoryGoldLedgerText.gameObject.AddComponent<ContentSizeFitter>();
                fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            EnsureGoldLedgerChrome(go.GetComponent<RectTransform>(), victoryGoldLedgerHeaderText, victoryGoldLedgerText);
            bool hasGold = !string.IsNullOrEmpty(lastVictoryGoldLedger);
            go.SetActive(hasGold);
        }

        static string LedgerBodyCopy(string ledger)
        {
            if (string.IsNullOrEmpty(ledger)) return "";
            string trimmed = ledger.Trim();
            int nl = trimmed.IndexOf('\n');
            string first = nl >= 0 ? trimmed.Substring(0, nl) : trimmed;
            if (first.IndexOf("VICTORY GOLD", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return nl < 0 ? "" : trimmed.Substring(nl + 1).TrimStart();
            return ledger;
        }

        void EnsureGoldLedgerChrome(RectTransform column, TextMeshProUGUI headerBody, TextMeshProUGUI ledgerBody)
        {
            if (column == null || headerBody == null) return;

            var bodyRt = headerBody.rectTransform;
            bodyRt.SetParent(column, false);
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.sizeDelta = new Vector2(-12f, 0f);
            var bodyFitter = headerBody.GetComponent<ContentSizeFitter>();
            if (bodyFitter == null) bodyFitter = headerBody.gameObject.AddComponent<ContentSizeFitter>();
            bodyFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            bodyFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            headerBody.raycastTarget = false;
            headerBody.overflowMode = TextOverflowModes.Truncate;

            Transform viewportTf = column.Find("LedgerViewport");
            if (viewportTf != null && ledgerBody != null)
            {
                var ledgerRt = ledgerBody.rectTransform;
                ledgerRt.SetParent(viewportTf, false);
                ledgerRt.anchorMin = new Vector2(0f, 1f);
                ledgerRt.anchorMax = new Vector2(1f, 1f);
                ledgerRt.pivot = new Vector2(0.5f, 1f);
                ledgerRt.anchoredPosition = Vector2.zero;
                ledgerRt.sizeDelta = new Vector2(0f, 0f);
            }

            var scroll = column.GetComponent<ScrollRect>();
            if (scroll == null) scroll = column.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewportTf as RectTransform;
            scroll.content = ledgerBody != null ? ledgerBody.rectTransform : null;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            LayoutGoldLedgerChrome(column, headerBody, ledgerBody);
        }

        static void LayoutGoldLedgerChrome(RectTransform column, TextMeshProUGUI headerBody, TextMeshProUGUI ledgerBody)
        {
            if (column == null || headerBody == null) return;
            Canvas.ForceUpdateCanvases();
            headerBody.ForceMeshUpdate();
            float headerH = ClampVictoryHeaderHeight(column, headerBody.preferredHeight + 10f);
            var bodyRt = headerBody.rectTransform;
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(40f, column.rect.width - 12f));
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, headerH);

            Transform viewportTf = column.Find("LedgerViewport");
            if (viewportTf == null) return;
            var viewportRt = viewportTf as RectTransform;
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = new Vector2(4f, 4f);
            viewportRt.offsetMax = new Vector2(-4f, -(headerH + 6f));
            EnsureVictoryPanelClip(column);

            if (ledgerBody == null) return;
            ledgerBody.ForceMeshUpdate();
            float width = Mathf.Max(40f, viewportRt.rect.width - 8f);
            var ledgerRt = ledgerBody.rectTransform;
            ledgerRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            float height = Mathf.Max(viewportRt.rect.height, ledgerBody.preferredHeight + 16f);
            ledgerRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }

        void FitGoldLedgerPanel()
        {
            if (victoryGoldLedgerHeaderText == null) return;
            var host = victoryGoldLedgerHeaderText.rectTransform.parent as RectTransform;
            if (host == null) return;
            LayoutGoldLedgerChrome(host, victoryGoldLedgerHeaderText, victoryGoldLedgerText);
            Canvas.ForceUpdateCanvases();
            var scroll = host.GetComponent<ScrollRect>();
            if (scroll != null)
            {
                scroll.vertical = true;
                scroll.verticalNormalizedPosition = 1f;
            }
            EnsureVictoryPanelClip(host);
        }

        static void EnsureVictoryPanelClip(RectTransform panel)
        {
            if (panel == null) return;
            if (panel.GetComponent<RectMask2D>() == null)
                panel.gameObject.AddComponent<RectMask2D>();
        }

        static float ClampVictoryHeaderHeight(RectTransform column, float preferred)
        {
            float headerH = Mathf.Max(26f, preferred);
            if (column == null) return headerH;
            float panelH = column.rect.height;
            if (panelH < 40f) return headerH;
            float maxHeader = Mathf.Max(26f, panelH * 0.32f);
            return Mathf.Min(headerH, maxHeader);
        }

        /// <summary>
        /// tip: survivors-promotions-scroll — WARBAND PROMOTIONS is its own sticky-header scroll panel.
        /// </summary>
        void EnsureVictoryPromotionPanel()
        {
            Transform host = GetVictoryPanelHost();
            if (host == null) return;

            Transform existing = host.Find("VictoryPromotionPanel");
            GameObject go;
            if (existing == null)
            {
                go = new GameObject("VictoryPromotionPanel", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(host, false);
            }
            else go = existing.gameObject;

            var plate = go.GetComponent<Image>();
            if (plate == null) plate = go.AddComponent<Image>();
            plate.color = new Color(0.04f, 0.05f, 0.08f, 0.35f);
            plate.raycastTarget = true;
            EnsureVictoryPanelClip(go.GetComponent<RectTransform>());

            Transform headerTf = go.transform.Find("Body");
            if (headerTf == null)
            {
                var body = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
                body.transform.SetParent(go.transform, false);
                victoryPromotionHeaderText = body.GetComponent<TextMeshProUGUI>();
            }
            else victoryPromotionHeaderText = headerTf.GetComponent<TextMeshProUGUI>();

            if (victoryPromotionHeaderText != null)
            {
                victoryPromotionHeaderText.text = "<color=#FFD700><b>WARBAND PROMOTIONS</b></color>";
                StyleReadableTmp(victoryPromotionHeaderText, 18f, TextAlignmentOptions.TopLeft, new Color(0.95f, 0.86f, 0.55f, 1f));
                victoryPromotionHeaderText.lineSpacing = 2f;
                victoryPromotionHeaderText.margin = new Vector4(8f, 6f, 8f, 4f);
                victoryPromotionHeaderText.raycastTarget = false;
                victoryPromotionHeaderText.overflowMode = TextOverflowModes.Truncate;
            }

            Transform viewportTf = go.transform.Find("PromotionViewport");
            GameObject viewportGo;
            if (viewportTf == null)
            {
                viewportGo = new GameObject("PromotionViewport", typeof(RectTransform), typeof(RectMask2D), typeof(Image));
                viewportGo.transform.SetParent(go.transform, false);
            }
            else viewportGo = viewportTf.gameObject;
            var viewportImg = viewportGo.GetComponent<Image>();
            if (viewportImg == null) viewportImg = viewportGo.AddComponent<Image>();
            viewportImg.color = new Color(0f, 0f, 0f, 0.01f);
            viewportImg.raycastTarget = true;
            if (viewportGo.GetComponent<RectMask2D>() == null)
                viewportGo.AddComponent<RectMask2D>();

            Transform bodyTf = viewportGo.transform.Find("PromotionBody");
            if (bodyTf == null)
                bodyTf = go.transform.Find("PromotionBody");
            if (bodyTf == null)
            {
                var promoGo = new GameObject("PromotionBody", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
                promoGo.transform.SetParent(viewportGo.transform, false);
                victoryPromotionBodyText = promoGo.GetComponent<TextMeshProUGUI>();
            }
            else
            {
                if (bodyTf.parent != viewportGo.transform)
                    bodyTf.SetParent(viewportGo.transform, false);
                victoryPromotionBodyText = bodyTf.GetComponent<TextMeshProUGUI>();
            }

            if (victoryPromotionBodyText != null)
            {
                StyleReadableTmp(victoryPromotionBodyText, 16f, TextAlignmentOptions.TopLeft, new Color(0.95f, 0.90f, 0.72f, 1f));
                victoryPromotionBodyText.lineSpacing = 3f;
                victoryPromotionBodyText.paragraphSpacing = 2f;
                victoryPromotionBodyText.margin = new Vector4(8f, 4f, 8f, 8f);
                victoryPromotionBodyText.text = PromotionBodyCopy(lastPromotionSummary);
                var fitter = victoryPromotionBodyText.GetComponent<ContentSizeFitter>();
                if (fitter == null) fitter = victoryPromotionBodyText.gameObject.AddComponent<ContentSizeFitter>();
                fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            EnsurePromotionChrome(go.GetComponent<RectTransform>(), victoryPromotionHeaderText, victoryPromotionBodyText);
            // tip: victory-screen-layout — promotions stay in the five-panel row on a wave win.
            bool showPromo = victoryDraftVisible || !string.IsNullOrEmpty(lastPromotionSummary);
            go.SetActive(showPromo);
        }

        static string PromotionBodyCopy(string summary)
        {
            if (string.IsNullOrEmpty(summary)) return "";
            string trimmed = summary.Trim();
            int nl = trimmed.IndexOf('\n');
            string first = nl >= 0 ? trimmed.Substring(0, nl) : trimmed;
            if (first.IndexOf("WARBAND PROMOTIONS", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return nl < 0 ? "" : trimmed.Substring(nl + 1).TrimStart();
            return trimmed;
        }

        void EnsurePromotionChrome(RectTransform column, TextMeshProUGUI headerBody, TextMeshProUGUI promoBody)
        {
            if (column == null || headerBody == null) return;

            var bodyRt = headerBody.rectTransform;
            bodyRt.SetParent(column, false);
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.sizeDelta = new Vector2(-12f, 0f);
            var bodyFitter = headerBody.GetComponent<ContentSizeFitter>();
            if (bodyFitter == null) bodyFitter = headerBody.gameObject.AddComponent<ContentSizeFitter>();
            bodyFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            bodyFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            headerBody.raycastTarget = false;
            headerBody.overflowMode = TextOverflowModes.Truncate;

            Transform viewportTf = column.Find("PromotionViewport");
            if (viewportTf != null && promoBody != null)
            {
                var promoRt = promoBody.rectTransform;
                promoRt.SetParent(viewportTf, false);
                promoRt.anchorMin = new Vector2(0f, 1f);
                promoRt.anchorMax = new Vector2(1f, 1f);
                promoRt.pivot = new Vector2(0.5f, 1f);
                promoRt.anchoredPosition = Vector2.zero;
                promoRt.sizeDelta = new Vector2(0f, 0f);
            }

            var scroll = column.GetComponent<ScrollRect>();
            if (scroll == null) scroll = column.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewportTf as RectTransform;
            scroll.content = promoBody != null ? promoBody.rectTransform : null;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 28f;

            LayoutPromotionChrome(column, headerBody, promoBody);
        }

        static void LayoutPromotionChrome(RectTransform column, TextMeshProUGUI headerBody, TextMeshProUGUI promoBody)
        {
            if (column == null || headerBody == null) return;
            Canvas.ForceUpdateCanvases();
            headerBody.ForceMeshUpdate();
            float headerH = ClampVictoryHeaderHeight(column, headerBody.preferredHeight + 10f);
            var bodyRt = headerBody.rectTransform;
            bodyRt.anchorMin = new Vector2(0f, 1f);
            bodyRt.anchorMax = new Vector2(1f, 1f);
            bodyRt.pivot = new Vector2(0.5f, 1f);
            bodyRt.anchoredPosition = new Vector2(0f, -4f);
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(40f, column.rect.width - 12f));
            bodyRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, headerH);

            Transform viewportTf = column.Find("PromotionViewport");
            if (viewportTf == null) return;
            var viewportRt = viewportTf as RectTransform;
            viewportRt.anchorMin = Vector2.zero;
            viewportRt.anchorMax = Vector2.one;
            viewportRt.offsetMin = new Vector2(4f, 4f);
            viewportRt.offsetMax = new Vector2(-4f, -(headerH + 6f));
            EnsureVictoryPanelClip(column);

            if (promoBody == null) return;
            promoBody.ForceMeshUpdate();
            float width = Mathf.Max(40f, viewportRt.rect.width - 8f);
            var promoRt = promoBody.rectTransform;
            promoRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            float height = Mathf.Max(viewportRt.rect.height, promoBody.preferredHeight + 16f);
            promoRt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }

        void FitVictoryPromotionPanel()
        {
            EnsureVictoryPromotionPanel();
            if (victoryPromotionHeaderText == null) return;
            var host = victoryPromotionHeaderText.rectTransform.parent as RectTransform;
            if (host == null) return;
            bool showPromo = victoryDraftVisible || !string.IsNullOrEmpty(lastPromotionSummary);
            host.gameObject.SetActive(showPromo);
            if (!showPromo) return;
            if (victoryPromotionBodyText != null)
            {
                string body = PromotionBodyCopy(lastPromotionSummary);
                victoryPromotionBodyText.text = string.IsNullOrEmpty(body)
                    ? "No promotions this wave."
                    : body;
            }
            LayoutPromotionChrome(host, victoryPromotionHeaderText, victoryPromotionBodyText);
            Canvas.ForceUpdateCanvases();
            var scroll = host.GetComponent<ScrollRect>();
            if (scroll != null)
            {
                scroll.vertical = true;
                scroll.verticalNormalizedPosition = 1f;
            }
            EnsureVictoryPanelClip(host);
        }

        static void StyleReadableTmp(TextMeshProUGUI tmp, float size, TextAlignmentOptions align, Color color)
        {
            if (tmp == null) return;
            tmp.fontSize = size;
            tmp.enableAutoSizing = false;
            tmp.alignment = align;
            tmp.color = color;
            tmp.richText = true;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.lineSpacing = 8f;
            tmp.paragraphSpacing = 8f;
            tmp.overflowMode = TextOverflowModes.Overflow;
        }

        static void PlaceBand(RectTransform rt, float x0, float x1, float y0, float y1)
        {
            if (rt == null) return;
            rt.anchorMin = new Vector2(x0, y0);
            rt.anchorMax = new Vector2(x1, y1);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
        }

        /// <summary>tip: panel-cutoff-slowdown — victory lore and morale news scroll instead of clipping.</summary>
        void EnsureVictoryNewsScroll(TextMeshProUGUI tmp, string viewportName, float x0, float x1, float y0, float y1)
        {
            if (tmp == null) return;
            Transform host = GetVictoryPanelHost();
            if (host == null) host = tmp.transform.parent;
            if (host == null) return;
            Transform viewportTf = host.Find(viewportName);
            GameObject viewportGo;
            if (viewportTf == null)
            {
                viewportGo = new GameObject(viewportName, typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
                viewportGo.transform.SetParent(host, false);
            }
            else viewportGo = viewportTf.gameObject;

            PlaceBand(viewportGo.GetComponent<RectTransform>(), x0, x1, y0, y1);
            var img = viewportGo.GetComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.01f);
            img.raycastTarget = true;
            if (tmp.transform.parent != viewportGo.transform)
                tmp.rectTransform.SetParent(viewportGo.transform, false);

            var scroll = viewportGo.GetComponent<ScrollRect>();
            scroll.viewport = viewportGo.GetComponent<RectTransform>();
            scroll.content = tmp.rectTransform;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;
        }

        static void FitVictoryNewsScroll(TextMeshProUGUI tmp)
        {
            if (tmp == null) return;
            var rt = tmp.rectTransform;
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = Vector2.zero;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            var viewport = rt.parent as RectTransform;
            float width = viewport != null ? Mathf.Max(40f, viewport.rect.width - 8f) : 400f;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            tmp.ForceMeshUpdate();
            float h = Mathf.Max(viewport != null ? viewport.rect.height : 24f, tmp.preferredHeight + 12f);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
        }

        /// <summary>
        /// tip: victory-screen-layout — sketch stack:
        /// VICTORY INFORMATION, five info panels, VICTORY REWARDS, two cards,
        /// KING'S DRAFT, three cards, then End Run / Next Night.
        /// </summary>
        public void LayoutVictoryReadability()
        {
            EnsureResurrectionCanvas();
            ResolveLoreNarrativeText();
            Transform host = GetVictoryPanelHost();
            if (host == null) return;

            EnsureVictoryGoldLedger();
            EnsureTopUnitsLeaderboard();
            EnsureVictoryPromotionPanel();
            EnsureVictorySectionTitles(host);

            bool showDraft = victoryDraftVisible;
            bool showPromo = showDraft;
            // 1920×1080 sketch bands. Buttons occupy ~0.020–0.108 so draft cards stay clear.
            float titleTop = 0.992f;
            float titleBottom = showDraft ? 0.950f : 0.930f;
            float loreBottom = showDraft ? 0.900f : 0.860f;
            float unitsTop = loreBottom - 0.006f;
            float unitsBottom = showDraft ? 0.678f : 0.128f;

            if (victoryInfoTitleText != null)
            {
                PlaceBand(victoryInfoTitleText.rectTransform, 0.06f, 0.94f, titleBottom, titleTop);
                victoryInfoTitleText.text = showDraft
                    ? "<color=#FFD700><b>VICTORY INFORMATION</b></color>"
                    : "<color=#FFD700><b>WAVE INFORMATION</b></color>";
                StyleVictorySectionTitle(victoryInfoTitleText);
                victoryInfoTitleText.gameObject.SetActive(true);
            }

            if (loreNarrativeText != null)
            {
                EnsureVictoryNewsScroll(loreNarrativeText, "VictoryLoreScroll", 0.06f, 0.94f, loreBottom, titleBottom - 0.004f);
                StyleReadableTmp(loreNarrativeText, 20f, TextAlignmentOptions.Center, new Color(0.95f, 0.88f, 0.65f, 1f));
                loreNarrativeText.lineSpacing = 2f;
                loreNarrativeText.paragraphSpacing = 2f;
                FitVictoryNewsScroll(loreNarrativeText);
            }

            RectTransform goldPanel = victoryGoldLedgerHeaderText != null
                ? victoryGoldLedgerHeaderText.rectTransform.parent as RectTransform
                : (host.Find("VictoryGoldLedger") as RectTransform);
            Transform promoHost = host.Find("VictoryPromotionPanel");
            if (showDraft)
            {
                // Five panels: victory gold | warband promotions | top units | deaths | survivors
                if (goldPanel != null)
                {
                    PlaceBand(goldPanel, 0.016f, 0.206f, unitsBottom, unitsTop);
                    goldPanel.gameObject.SetActive(true);
                }
                if (promoHost != null)
                {
                    PlaceBand(promoHost as RectTransform, 0.214f, 0.404f, unitsBottom, unitsTop);
                    promoHost.gameObject.SetActive(showPromo);
                }
                if (topUnitsLeaderboardText != null)
                {
                    PlaceBand(topUnitsLeaderboardText.transform.parent as RectTransform, 0.412f, 0.602f, unitsBottom, unitsTop);
                    topUnitsLeaderboardText.gameObject.SetActive(true);
                }
                if (deathsColumnText != null)
                    PlaceBand(deathsColumnText.transform.parent as RectTransform, 0.610f, 0.800f, unitsBottom, unitsTop);
                if (survivorsColumnText != null)
                    PlaceBand(survivorsColumnText.transform.parent as RectTransform, 0.808f, 0.984f, unitsBottom, unitsTop);
            }
            else
            {
                if (goldPanel != null)
                    goldPanel.gameObject.SetActive(false);
                if (promoHost != null)
                    promoHost.gameObject.SetActive(false);
                if (topUnitsLeaderboardText != null)
                {
                    PlaceBand(topUnitsLeaderboardText.transform.parent as RectTransform, 0.02f, 0.335f, unitsBottom, unitsTop);
                    topUnitsLeaderboardText.gameObject.SetActive(true);
                }
                if (deathsColumnText != null)
                    PlaceBand(deathsColumnText.transform.parent as RectTransform, 0.345f, 0.66f, unitsBottom, unitsTop);
                if (survivorsColumnText != null)
                    PlaceBand(survivorsColumnText.transform.parent as RectTransform, 0.67f, 0.98f, unitsBottom, unitsTop);
            }

            var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (deathsSurvivorsMoraleText != null)
            {
                // Keep the morale object for Force Sync, but fold the copy into the information band.
                Transform moraleScroll = host.Find("VictoryMoraleScroll");
                if (moraleScroll != null) moraleScroll.gameObject.SetActive(false);
                deathsSurvivorsMoraleText.gameObject.SetActive(false);
                if (loreNarrativeText != null && loop != null)
                {
                    string morale = loop.FormatMoraleFooter();
                    if (!string.IsNullOrEmpty(morale)
                        && loreNarrativeText.text.IndexOf("Morale", System.StringComparison.OrdinalIgnoreCase) < 0
                        && loreNarrativeText.text.IndexOf("Lost Morale", System.StringComparison.OrdinalIgnoreCase) < 0)
                    {
                        loreNarrativeText.text = loreNarrativeText.text.TrimEnd() + "\n" + morale;
                        FitVictoryNewsScroll(loreNarrativeText);
                    }
                }
            }

            if (runeStatusText != null)
                runeStatusText.gameObject.SetActive(false);

            LayoutKingsDraftCards(showDraft);
            LayoutVictoryRewardCards(showDraft);
            Canvas.ForceUpdateCanvases();
            FitVisibleDraftCardHelps();
            FitRosterColumn(deathsColumnText);
            FitRosterColumn(survivorsColumnText);
            FitRosterColumn(topUnitsLeaderboardText);
            FitGoldLedgerPanel();
            FitVictoryPromotionPanel();
        }

        void EnsureVictorySectionTitles(Transform host)
        {
            if (host == null) return;
            victoryInfoTitleText = EnsureSectionTitle(host, "VictoryInfoTitle", victoryInfoTitleText, "<color=#FFD700><b>VICTORY INFORMATION</b></color>");
            if (kingsDraftLabel == null)
            {
                Transform existing = host.Find("KingsDraftCard");
                if (existing != null) kingsDraftLabel = existing.GetComponent<TextMeshProUGUI>();
            }
            kingsDraftStatusText = EnsureSectionTitle(host, "KingsDraftStatus", kingsDraftStatusText, "");
            if (kingsDraftStatusText != null)
            {
                StyleReadableTmp(kingsDraftStatusText, 16f, TextAlignmentOptions.Center, new Color(0.95f, 0.88f, 0.65f, 1f));
                kingsDraftStatusText.fontSize = 16f;
            }
        }

        static TextMeshProUGUI EnsureSectionTitle(Transform host, string name, TextMeshProUGUI cached, string copy)
        {
            if (cached != null) return cached;
            Transform existing = host.Find(name);
            GameObject go = existing != null ? existing.gameObject
                : new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            if (existing == null) go.transform.SetParent(host, false);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            if (!string.IsNullOrEmpty(copy)) tmp.text = copy;
            StyleVictorySectionTitle(tmp);
            return tmp;
        }

        static void StyleVictorySectionTitle(TextMeshProUGUI tmp)
        {
            if (tmp == null) return;
            StyleReadableTmp(tmp, 32f, TextAlignmentOptions.Center, new Color(1f, 0.86f, 0.4f, 1f));
            tmp.fontSize = 32f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.lineSpacing = 2f;
            tmp.paragraphSpacing = 2f;
            tmp.overflowMode = TextOverflowModes.Overflow;
        }

        /// <summary>
        /// tip: hearts-inline-lists — single interactive ♥+name roster per column.
        /// Instant toggle; pew hearts refresh via FavoriteHeartBadge (no full panel rebuild).
        /// </summary>
        void RebuildVictoryFavoriteRows(GameLoopManager loop)
        {
            RebuildUnitRosterList(topUnitsLeaderboardText, BuildTopUnitsFavoriteRows(loop));
            RebuildUnitRosterList(deathsColumnText, BuildCasualtyFavoriteRows(loop, deaths: true));
            RebuildUnitRosterList(survivorsColumnText, BuildCasualtyFavoriteRows(loop, deaths: false));
        }

        System.Collections.Generic.List<(RecruitInstance recruit, string label)> BuildTopUnitsFavoriteRows(
            GameLoopManager loop)
        {
            var rows = new System.Collections.Generic.List<(RecruitInstance, string)>(8);
            if (loop == null) return rows;
            var ranked = new System.Collections.Generic.List<WaveCasualtyEntry>();
            void AddAll(System.Collections.Generic.List<WaveCasualtyEntry> src)
            {
                if (src == null) return;
                for (int i = 0; i < src.Count; i++)
                {
                    var e = src[i];
                    if (e == null) continue;
                    var copy = e;
                    RecruitInstance canonical = loop.FindCanonicalRecruit(e.unitID);
                    if (canonical != null)
                    {
                        copy.veteranRank = canonical.EffectiveVeteranRank;
                        if (string.IsNullOrEmpty(copy.characterName))
                            copy.characterName = canonical.characterName;
                    }
                    ranked.Add(copy);
                }
            }
            AddAll(loop.lastWaveSurvivors);
            AddAll(loop.lastWaveDeaths);
            ranked.Sort((a, b) =>
            {
                if (a == null && b == null) return 0;
                if (a == null) return 1;
                if (b == null) return -1;
                int surv = (a.died ? 1 : 0).CompareTo(b.died ? 1 : 0);
                if (surv != 0) return surv;
                int stars = b.veteranRank.CompareTo(a.veteranRank);
                if (stars != 0) return stars;
                int hpA = a.died ? 0 : (a.remainingHp > 0 ? a.remainingHp : a.effectiveHp);
                int hpB = b.died ? 0 : (b.remainingHp > 0 ? b.remainingHp : b.effectiveHp);
                int hp = hpB.CompareTo(hpA);
                if (hp != 0) return hp;
                int atk = b.effectiveAtk.CompareTo(a.effectiveAtk);
                if (atk != 0) return atk;
                return b.effectiveSpd.CompareTo(a.effectiveSpd);
            });
            if (ranked.Count == 0)
            {
                rows.Add((null, "<i>No march roster recorded.</i>"));
                return rows;
            }
            int n = Mathf.Min(5, ranked.Count);
            for (int i = 0; i < n; i++)
            {
                var e = ranked[i];
                if (e == null) continue;
                var r = loop.FindCanonicalRecruit(e.unitID);
                string fate = e.died
                    ? "<color=#FF8888>Fallen</color>"
                    : "<color=#7CFF9A>Survived</color>";
                int hpLeft = e.died ? 0 : (e.remainingHp > 0 ? e.remainingHp : e.effectiveHp);
                string label =
                    $"{i + 1}.  <b>{e.characterName}</b>  ({e.unitType})  ★{e.veteranRank}\n"
                    + $"     {fate}    HP {hpLeft}/{e.effectiveHp}    ATK {e.effectiveAtk}    SPD {e.effectiveSpd:F1}/s\n"
                    + $"     Dealt {e.damageDealt}    Taken {e.damageTaken}";
                rows.Add((r, label));
            }
            if (ranked.Count > n)
                rows.Add((null, $"<i>Showing top {n} of {ranked.Count}.</i>"));
            return rows;
        }

        System.Collections.Generic.List<(RecruitInstance recruit, string label)> BuildCasualtyFavoriteRows(
            GameLoopManager loop, bool deaths)
        {
            var rows = new System.Collections.Generic.List<(RecruitInstance, string)>(16);
            if (loop == null) return rows;
            var src = deaths ? loop.lastWaveDeaths : loop.lastWaveSurvivors;
            var other = deaths ? loop.lastWaveSurvivors : loop.lastWaveDeaths;
            if ((src == null || src.Count == 0) && (other == null || other.Count == 0))
            {
                rows.Add((null, "<i>No march roster recorded.</i>"));
                return rows;
            }
            if (src == null || src.Count == 0)
            {
                rows.Add((null, "— none —"));
                return rows;
            }
            for (int i = 0; i < src.Count; i++)
            {
                var e = src[i];
                if (e == null) continue;
                var r = loop.FindCanonicalRecruit(e.unitID);
                if (deaths)
                {
                    string label =
                        $"✕  <b>{e.characterName}</b>  ({e.unitType})\n"
                        + $"     Dealt {e.damageDealt}    Taken {e.damageTaken}\n"
                        + $"     {e.rewardNote}";
                    rows.Add((r, label));
                }
                else
                {
                    string train = (e.trainedHP + e.trainedATK + e.trainedSPD) > 0
                        ? $"trained  HP+{e.trainedHP}   ATK+{e.trainedATK}   SPD+{e.trainedSPD}"
                        : "trained stats kept";
                    string label =
                        $"✓  <b>{e.characterName}</b>  ({e.unitType})\n"
                        + $"     HP {e.remainingHp}/{e.effectiveHp}    ATK {e.effectiveAtk}    SPD {e.effectiveSpd:F1}/s\n"
                        + $"     Dealt {e.damageDealt}    Taken {e.damageTaken}\n"
                        + $"     {train}\n"
                        + $"     {e.rewardNote}";
                    rows.Add((r, label));
                }
            }
            return rows;
        }

        /// <summary>
        /// tip: hearts-inline-lists — primary interactive roster under the column header.
        /// Replaces FavoriteHeartStrip; never dump the same names into Body TMP.
        /// </summary>
        void RebuildUnitRosterList(
            TextMeshProUGUI columnBody,
            System.Collections.Generic.List<(RecruitInstance recruit, string label)> rows)
        {
            if (columnBody == null) return;
            var host = columnBody.transform.parent as RectTransform;
            if (host == null) return;

            EnsureInlineRosterChrome(host, columnBody);

            Transform legacyStrip = host.Find("FavoriteHeartStrip");
            if (legacyStrip != null)
                DestroyImmediate(legacyStrip.gameObject);

            Transform listTf = host.Find("RosterViewport/UnitRosterList") ?? host.Find("UnitRosterList");
            if (listTf == null) return;
            GameObject listGo = listTf.gameObject;

            for (int i = listGo.transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(listGo.transform.GetChild(i).gameObject);

            if (rows == null || rows.Count == 0)
            {
                listGo.SetActive(false);
                columnBody.margin = new Vector4(10f, 6f, 10f, 4f);
                return;
            }

            listGo.SetActive(true);
            for (int i = 0; i < rows.Count; i++)
            {
                var entry = rows[i];
                bool interactive = entry.recruit != null;
                var row = new GameObject(
                    interactive ? "RosterRow" : "RosterNote",
                    typeof(RectTransform),
                    typeof(LayoutElement),
                    typeof(Image));
                row.transform.SetParent(listGo.transform, false);
                row.GetComponent<Image>().color = interactive
                    ? new Color(0.06f, 0.05f, 0.07f, 0.55f)
                    : new Color(0f, 0f, 0f, 0f);
                var le = row.GetComponent<LayoutElement>();
                le.minHeight = interactive ? 36f : 22f;
                le.preferredHeight = -1f;
                le.flexibleWidth = 1f;

                float labelLeft = 6f;
                if (interactive)
                {
                    // Instant toggle only — FavoriteHeartBadge already refreshes pew hearts.
                    // Avoid RefreshDeathsSurvivorsMoralePanel here (full rebuild flicker).
                    FavoriteHeartBadge.BindToggle(row.transform, entry.recruit, null);
                    var heart = row.transform.Find(FavoriteHeartBadge.ToggleChildName) as RectTransform;
                    if (heart != null)
                    {
                        heart.anchorMin = new Vector2(0f, 1f);
                        heart.anchorMax = new Vector2(0f, 1f);
                        heart.pivot = new Vector2(0f, 1f);
                        heart.anchoredPosition = new Vector2(4f, -4f);
                        heart.sizeDelta = new Vector2(24f, 24f);
                    }
                    labelLeft = 32f;
                }

                var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI), typeof(ContentSizeFitter));
                labelGo.transform.SetParent(row.transform, false);
                var lrt = labelGo.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0f, 1f);
                lrt.anchorMax = new Vector2(1f, 1f);
                lrt.pivot = new Vector2(0.5f, 1f);
                lrt.anchoredPosition = Vector2.zero;
                lrt.offsetMin = new Vector2(labelLeft, 0f);
                lrt.offsetMax = new Vector2(-4f, 0f);
                var labelFitter = labelGo.GetComponent<ContentSizeFitter>();
                labelFitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
                labelFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
                var tmp = labelGo.GetComponent<TextMeshProUGUI>();
                tmp.text = entry.label ?? "";
                tmp.fontSize = 15f;
                tmp.color = new Color(0.92f, 0.88f, 0.78f, 1f);
                tmp.alignment = TextAlignmentOptions.TopLeft;
                tmp.textWrappingMode = TextWrappingModes.Normal;
                tmp.overflowMode = TextOverflowModes.Overflow;
                tmp.raycastTarget = false;
                tmp.richText = true;
                tmp.lineSpacing = 2f;

                Canvas.ForceUpdateCanvases();
                tmp.ForceMeshUpdate();
                float rowH = Mathf.Max(le.minHeight, tmp.preferredHeight + 8f);
                le.preferredHeight = rowH;
                lrt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(18f, tmp.preferredHeight));
            }

            columnBody.margin = new Vector4(10f, 6f, 10f, 4f);
            LayoutRebuilder.ForceRebuildLayoutImmediate(listGo.GetComponent<RectTransform>());
        }

        /// <summary>Last-resort: always leave a clickable Next Night on the victory canvas.</summary>
        void ForceVictoryNextNightVisible()
        {
            EnsureResurrectionCanvas();
            PromoteVictoryCanvas();
            CullDuplicateEventSystems();
            Transform host = GetVictoryButtonHost();
            if (host == null)
            {
                // tip: fix-architect-layout-editor-gone — Error Pause: recoverable chrome race → LogWarning.
                Debug.LogWarning("[DemonKnight] ForceVictoryNextNightVisible: no victory canvas host.");
                return;
            }

            if (nextNightButton == null)
            {
                nextNightButton = FindPanelButton(host, "NextNight", "Next Night");
                if (nextNightButton == null)
                    nextNightButton = CreateNextNightButton(host);
            }
            if (nextNightButton == null)
            {
                Debug.LogError("[DemonKnight] ForceVictoryNextNightVisible: FAILED to create Next Night.");
                return;
            }

            nextNightButton.transform.SetParent(host, false);
            StyleVictoryActionButton(
                nextNightButton,
                "NextNight",
                "Next Night",
                new Vector2(168f, 22f),
                new Color(0.85f, 0.62f, 0.12f, 1f));
            BindButtonOnce(nextNightButton, StartNextTimelineRun);
            nextNightButton.interactable = true;
            nextNightButton.gameObject.SetActive(true);
            nextNightButton.transform.SetAsLastSibling();

            if (endRunButton == null)
            {
                endRunButton = FindPanelButton(host, "EndRun", "End Run");
                if (endRunButton == null)
                    endRunButton = CreateEndRunButton(host);
            }
            if (endRunButton != null)
            {
                endRunButton.transform.SetParent(host, false);
                StyleVictoryActionButton(
                    endRunButton,
                    "EndRun",
                    "End Run",
                    new Vector2(-168f, 22f),
                    new Color(0.55f, 0.18f, 0.16f, 1f));
                BindButtonOnce(endRunButton, EndRunToMainMenu);
                endRunButton.interactable = true;
                endRunButton.gameObject.SetActive(true);
                endRunButton.transform.SetAsLastSibling();
            }

            Debug.Log(
                $"[DemonKnight] Victory chrome OK: canvas={resurrectionCanvas.name} " +
                $"sort={resurrectionCanvas.GetComponent<Canvas>()?.sortingOrder} " +
                $"nextNightActive={nextNightButton.gameObject.activeInHierarchy} " +
                $"eventSystems={FindObjectsByType<EventSystem>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length}");
        }

        IEnumerator PlayWaveVictorySequence(string message)
        {
            // Lore polish only — wiring already done in TriggerWaveVictoryScreen.
            yield return new WaitForSecondsRealtime(0.35f);

            if (loreNarrativeText != null && !string.IsNullOrEmpty(loreNarrativeText.text))
            {
                if (loreNarrativeText.text.IndexOf("Next Night", StringComparison.OrdinalIgnoreCase) < 0)
                    loreNarrativeText.text += "\n\nPress <b>Next Night</b> to continue.";
                FitVictoryNewsScroll(loreNarrativeText);
            }

            HideLegacyBankPanel();
            RefreshBankUI();
            RefreshDeathsSurvivorsMoralePanel();
            PromoteVictoryCanvas();
            ForceVictoryNextNightVisible();
            Debug.Log("[DemonKnight] Wave victory screen ready — Next Night visible.");
            victorySequenceRoutine = null;
        }

        static Button FindPanelButton(Transform root, params string[] nameOrLabels)
        {
            if (root == null || nameOrLabels == null) return null;
            foreach (string key in nameOrLabels)
            {
                if (string.IsNullOrEmpty(key)) continue;
                Transform t = root.Find(key);
                if (t != null)
                {
                    var b = t.GetComponent<Button>();
                    if (b != null) return b;
                }
            }
            foreach (var b in root.GetComponentsInChildren<Button>(true))
            {
                if (b == null) continue;
                string label = b.GetComponentInChildren<TextMeshProUGUI>()?.text ?? "";
                string n = b.gameObject.name ?? "";
                foreach (string key in nameOrLabels)
                {
                    if (string.IsNullOrEmpty(key)) continue;
                    if (n.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0
                        || label.IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
                        return b;
                }
            }
            return null;
        }

        Button CreateEndRunButton(Transform parent)
        {
            return CreateAbandonButton(parent, "EndRun", "End Run",
                new Vector2(-168f, 22f), new Color(0.55f, 0.18f, 0.16f, 1f));
        }

        Button CreateNextNightButton(Transform parent)
        {
            return CreateAbandonButton(parent, "NextNight", "Next Night",
                new Vector2(168f, 22f), new Color(0.72f, 0.52f, 0.12f, 1f));
        }

        static Button CreateAbandonButton(Transform parent, string name, string label, Vector2 anchored, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var btn = go.GetComponent<Button>();
            StyleVictoryActionButton(btn, name, label, anchored, color);
            return btn;
        }

        void HideRuneUpgradeUi() => HideLegacyBankPanel();

        void ZeroRuneRanks()
        {
            gossipRuneRank = 0;
            gamblerRuneRank = 0;
            bloodOathRuneRank = 0;
            peasantsCrownRuneRank = 0;
        }

        /// <summary>Close Camelot abandon screen and open the Main Menu.</summary>
        public void EndRunToMainMenu()
        {
            if (resurrectionCanvas != null) resurrectionCanvas.SetActive(false);
            if (legacyBankPanel != null) legacyBankPanel.SetActive(false);
            var loopClear = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (loopClear != null) loopClear.pendingMidRunWaveVictory = false;

            int staged = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.CountPositiveStagedGrudges()
                : 0;
            LegendUnlockManager.Ensure()?.NotifyRunEnded(staged);

            var perk = PerkDraftManager.Instance ?? FindFirstObjectByType<PerkDraftManager>();
            if (perk != null)
            {
                perk.unlockedPerks?.Clear();
                if (perk.perkDraftPanel != null) perk.perkDraftPanel.SetActive(false);
            }

            ZeroRuneRanks();
            SaveBankData();
            HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: false);

            var loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
            if (loop != null)
            {
                DemonKnightCompatApi.EnsureDisbandedAfterWave(loop);
                if (loop.battlefieldArenaObj != null) loop.battlefieldArenaObj.SetActive(false);
                if (loop.townCanvasObj != null) loop.townCanvasObj.SetActive(true);
            }

            Debug.LogWarning(
                "[DemonKnight] EndRunToMainMenu → ShowMenu (tip fix-enter-church-silent-boot) — "
                + "if this follows Enter Church, ShowMenu suppress should block it.");
            var menu = MainMenuUI.EnsureExists();
            menu?.ShowMenu(boot: true);
            Debug.Log("[DemonKnight] End Run → Main Menu (perks/runes offline).");
        }

        public void TriggerEndOfRunResurrection(int wavesCleared, bool defeatedNimue, string customReason = "")
        {
            float mult = 1f;
            // Soft lookups so first-build projects missing these managers still compile.
            Type pactType = FindType("ArthurianAutobattler.DemonicPactManager");
            if (pactType != null)
            {
                object pact = pactType.GetProperty("Instance")?.GetValue(null)
                    ?? pactType.GetField("Instance")?.GetValue(null);
                if (pact != null)
                {
                    object active = pactType.GetProperty("ActivePact")?.GetValue(pact);
                    if (active != null && active.ToString() != "None") mult *= 1.5f;
                }
            }
            mult *= SomersetRunes.GetSinLegacyPointMultiplier();

            int earnedPoints = Mathf.Max(1, Mathf.RoundToInt((wavesCleared * 2 + (defeatedNimue ? 10 : 0)) * mult));
            unspentLegacyPoints += earnedPoints;
            SaveBankData();
            // Lose / full-run end: force per-wave disband before Merlin bank (party → pews).
            var loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
            // Defeat / Nimue clear uses AdvanceNightAndRestart (wave→1), not mid-run keep-wave.
            if (loop != null) loop.pendingMidRunWaveVictory = false;
            DemonKnightCompatApi.EnsureDisbandedAfterWave(loop);
            int staged = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.CountPositiveStagedGrudges()
                : 0;
            LegendUnlockManager.Ensure()?.NotifyRunEnded(staged);
            if (defeatedNimue)
                LegendUnlockManager.Ensure()?.NotifyFullRunVictory();
            GrudgeSaveManager.Instance?.CommitStagedGrudgesToDisk();
            HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: false);
            if (resurrectionSequenceRoutine != null)
                StopCoroutine(resurrectionSequenceRoutine);
            resurrectionSequenceRoutine = StartCoroutine(PlayResurrectionSequence(earnedPoints, defeatedNimue, customReason));
        }

        private IEnumerator PlayResurrectionSequence(int earnedPoints, bool defeatedNimue, string customReason)
        {
            BeginVictoryShow();
            lastVictoryGoldLedger = "";
            lastPromotionSummary = "";
            victoryDraftVisible = false;
            HideKingsDraftChrome();
            EnsureResurrectionCanvas();
            PromoteVictoryCanvas();
            HideLegacyBankPanel();
            // Wire once at show open — do not wire again after the lore wait.
            WireAbandonScreenButtons(promoteOverlay: true, force: true);

            if (merlinCutsceneAnimator != null)
                merlinCutsceneAnimator.SetTrigger("CastResurrection");

            if (loreNarrativeText != null)
            {
                if (!string.IsNullOrEmpty(customReason))
                    loreNarrativeText.text = customReason;
                else if (defeatedNimue)
                    loreNarrativeText.text =
                        "VICTORY — Nimue falls.\n\n"
                        + "From rain and mist Merlin emerges at last — gaunt, late, and grave.\n"
                        + "Somerset held. But while you stood the churchyard, the Demon Enchantress army overran Camelot and Britain.\n"
                        + "The reconquest war begins.";
                else
                    loreNarrativeText.text =
                        "THE GRAIL NIGHTMARE — Broken Vigil\n\n"
                        + "Somerset falls in a vision of rain and shattered pews. The churchyard is lost.\n"
                        + "Grudge Memory carries forward. Merlin remains missing — no hourglass turns, no rewind.\n"
                        + "Only the vigil broken, and the war still waiting.";
                FitVictoryNewsScroll(loreNarrativeText);
            }

            yield return new WaitForSecondsRealtime(2.0f);

            if (loreNarrativeText != null)
            {
                string outcome = defeatedNimue ? "VICTORY — Camelot Fallen" : "GRAIL NIGHTMARE — Broken Vigil";
                loreNarrativeText.text =
                    $"<b>{outcome}</b>\n\n"
                    + (defeatedNimue
                        ? "Merlin's news stands: Britain bleeds while Somerset held.\n"
                        : "Merlin is still missing. Grudge Memory endures.\n")
                    + "This hardcore run is over. Press <b>End Run</b> for the Main Menu. The warband is lost.";
                FitVictoryNewsScroll(loreNarrativeText);
            }
            HideLegacyBankPanel();
            RefreshDeathsSurvivorsMoralePanel();
            RefreshBankUI();
            PromoteVictoryCanvas();
            resurrectionSequenceRoutine = null;
        }

        public void UpgradeStartingGold() => SpendPointOn(() => startingGoldBankLevel++);
        public void UpgradeRecruitmentDiscount() => SpendPointOn(() => recruitmentDiscountLevel++);
        public void UpgradeSupplyRations() => SpendPointOn(() => startingSupplyRationsLevel++);

        public void UpgradeGossipRune() { /* runes offline */ }
        public void UpgradeGamblerRune() { /* runes offline */ }
        public void UpgradeBloodOathRune() { /* runes offline */ }
        public void UpgradePeasantsCrownRune() { /* runes offline */ }

        private void UpgradeRune(ref int rank)
        {
            // Runes disabled pending redesign.
        }

        private void SpendPointOn(System.Action apply)
        {
            if (unspentLegacyPoints <= 0) return;
            unspentLegacyPoints--;
            apply();
            SaveBankData();
            RefreshBankUI();
        }

        /// <summary>
        /// Begin the next night without relying on Build Settings. Soft-restarts the
        /// GameLoop when present; only falls back to a scene reload if needed.
        /// Mid-run wave victory → ContinueAfterWaveVictory (Night++; keep advanced Wave). tip: fix-night-wave-hud-progression
        /// Defeat / full-run end → AdvanceNightAndRestart (Night++; Wave → 1). tip: fix-night-wave-hud-progression
        /// </summary>
        public void StartNextTimelineRun()
        {
            if (advancingNight)
            {
                Debug.LogWarning("[DemonKnight] StartNextTimelineRun ignored — night advance already in progress (duplicate click/listener).");
                return;
            }
            var pendingLoop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            if (pendingLoop != null && pendingLoop.pendingVictoryHealPick)
            {
                if (victoryRewardStatus != null)
                    victoryRewardStatus.text = "Heal a Selected Unit — pick one living warband unit";
                RefreshVictoryHealPick(pendingLoop);
                return;
            }
            advancingNight = true;
            try
            {
                if (resurrectionCanvas != null) resurrectionCanvas.SetActive(false);
                if (legacyBankPanel != null) legacyBankPanel.SetActive(false);

                var loop = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
                if (loop != null)
                {
                    if (loop.pendingMidRunWaveVictory)
                    {
                        loop.ContinueAfterWaveVictory();
                        return;
                    }
                    if (!PlayerProfileStore.IsRunActive)
                    {
                        Debug.LogWarning("[DemonKnight] Hardcore run — Next Night cannot resume a finished or abandoned run.");
                        HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: true);
                        return;
                    }
                    loop.AdvanceNightAndRestart();
                    return;
                }

                var scene = SceneManager.GetActiveScene();
                if (scene.buildIndex >= 0)
                {
                    SceneManager.LoadScene(scene.buildIndex);
                    return;
                }
                if (!string.IsNullOrEmpty(scene.name))
                {
                    SceneManager.LoadScene(scene.name);
                    return;
                }

                Debug.LogError("[DemonKnight] StartNextTimelineRun failed — no GameLoopManager and scene is not loadable.");
            }
            finally
            {
                advancingNight = false;
            }
        }

        public int GetBonusStartingGold() => startingGoldBankLevel * 15;
        public int GetGlobalCostDiscount() => recruitmentDiscountLevel * 3;
        public float GetBonusHealthMultiplier() => 1f + (startingSupplyRationsLevel * 0.10f);

        /// <summary>
        /// New Game wipe — clears Merlin bank / runes / legacy points so start gold is exactly
        /// <see cref="GameLoopManager.StartingGold"/> with no leftover meta economy.
        /// PlayerPrefs are always zeroed (even when called as a static-style wipe).
        /// </summary>
        public void ResetBankForNewGame()
        {
            unspentLegacyPoints = 0;
            startingGoldBankLevel = 0;
            recruitmentDiscountLevel = 0;
            startingSupplyRationsLevel = 0;
            gossipRuneRank = 0;
            gamblerRuneRank = 0;
            bloodOathRuneRank = 0;
            peasantsCrownRuneRank = 0;
            WipeBankPlayerPrefs();
            ApplyProfileBankToRun();
            SaveBankData();
            if (resurrectionCanvas != null) resurrectionCanvas.SetActive(false);
            if (legacyBankPanel != null) legacyBankPanel.SetActive(false);
            RefreshBankUI();
            Debug.Log("[DemonKnight] Merlin bank wiped for New Game (Treasury/Writ/Rations/Runes = 0).");
        }

        /// <summary>Delete Merlin bank PlayerPrefs keys so a missing Instance cannot resurrect ranks.</summary>
        public static void WipeBankPlayerPrefs()
        {
            PlayerPrefs.DeleteKey("LegacyPoints");
            PlayerPrefs.DeleteKey("BankGoldLvl");
            PlayerPrefs.DeleteKey("BankDiscountLvl");
            PlayerPrefs.DeleteKey("BankRationsLvl");
            PlayerPrefs.DeleteKey("RuneGossip");
            PlayerPrefs.DeleteKey("RuneGambler");
            PlayerPrefs.DeleteKey("RuneBloodOath");
            PlayerPrefs.DeleteKey("RunePeasantCrown");
            PlayerPrefs.Save();
        }

        /// <summary>True when every bank/rune level is zero (New Game clean slate).</summary>
        public bool IsFullyClearedForNewGame() =>
            unspentLegacyPoints == 0
            && startingGoldBankLevel == 0
            && recruitmentDiscountLevel == 0
            && startingSupplyRationsLevel == 0
            && gossipRuneRank == 0
            && gamblerRuneRank == 0
            && bloodOathRuneRank == 0
            && peasantsCrownRuneRank == 0;

        public int GetRuneRank(BankRuneID id) => PlayerProfileStore.GetRuneRank(id);

        public void ApplyProfileBankToRun()
        {
            var p = PlayerProfileStore.Current;
            startingGoldBankLevel = Mathf.Max(0, p.treasuryLevel);
            recruitmentDiscountLevel = Mathf.Max(0, p.writLevel);
            startingSupplyRationsLevel = Mathf.Max(0, p.rationsLevel);
            gossipRuneRank = PlayerProfileStore.GetRuneRank(BankRuneID.Gossip);
            gamblerRuneRank = PlayerProfileStore.GetRuneRank(BankRuneID.Gambler);
            bloodOathRuneRank = PlayerProfileStore.GetRuneRank(BankRuneID.BloodOath);
            peasantsCrownRuneRank = PlayerProfileStore.GetRuneRank(BankRuneID.PeasantsCrown);
        }

        public void HideVictoryOverlayForHardcoreEnd()
        {
            if (resurrectionCanvas != null) resurrectionCanvas.SetActive(false);
            if (legacyBankPanel != null) legacyBankPanel.SetActive(false);
        }

        private void RefreshBankUI()
        {
            HideLegacyBankPanel();
            PerkDraftManager.SuppressAllPerkUi();
            if (pointsAvailableText != null)
                pointsAvailableText.gameObject.SetActive(false);
            if (goldBankText != null)
                goldBankText.gameObject.SetActive(false);
            if (discountBankText != null)
                discountBankText.gameObject.SetActive(false);
            if (rationsBankText != null)
                rationsBankText.gameObject.SetActive(false);
            if (runeStatusText != null)
                runeStatusText.gameObject.SetActive(false);
            if (loreNarrativeText != null)
            {
                loreNarrativeText.fontSize = 24f;
                loreNarrativeText.textWrappingMode = TextWrappingModes.Normal;
                loreNarrativeText.lineSpacing = 8f;
            }
            LayoutVictoryReadability();
        }

        private static string DescribeGossipEffect(int rank) => rank switch
        {
            0 => "off",
            1 => "adjacent pew trait whisper",
            2 => "nearby pew + grudge flag",
            _ => "full row HP/ATK whisper"
        };

        private static string DescribeGamblerEffect(int rank) => rank switch
        {
            0 => "off",
            1 => "first roll cannot bust",
            2 => "R1 + double pot on natural 6",
            _ => "R2 + +15s town on cash-out"
        };

        private static string DescribeBloodOathEffect(int rank) =>
            rank <= 0
                ? "off"
                : $"Outlaw/Coward: grudge → −{rank * 5}g hire (not +grudge)";

        private static string DescribeCrownEffect(int rank) =>
            rank <= 0
                ? "off"
                : $"Peasant hire −{rank * 2}g; battle +0.15 APS ×⌊peasants/5⌋×R{rank} (cap 2.0)";

        private void SaveBankData()
        {
            PlayerPrefs.SetInt("LegacyPoints", unspentLegacyPoints);
            PlayerPrefs.SetInt("BankGoldLvl", startingGoldBankLevel);
            PlayerPrefs.SetInt("BankDiscountLvl", recruitmentDiscountLevel);
            PlayerPrefs.SetInt("BankRationsLvl", startingSupplyRationsLevel);
            PlayerPrefs.SetInt("RuneGossip", gossipRuneRank);
            PlayerPrefs.SetInt("RuneGambler", gamblerRuneRank);
            PlayerPrefs.SetInt("RuneBloodOath", bloodOathRuneRank);
            PlayerPrefs.SetInt("RunePeasantCrown", peasantsCrownRuneRank);
            PlayerPrefs.Save();
        }

        private void LoadBankData()
        {
            unspentLegacyPoints = PlayerPrefs.GetInt("LegacyPoints", 0);
            startingGoldBankLevel = PlayerPrefs.GetInt("BankGoldLvl", 0);
            recruitmentDiscountLevel = PlayerPrefs.GetInt("BankDiscountLvl", 0);
            startingSupplyRationsLevel = PlayerPrefs.GetInt("BankRationsLvl", 0);
            ApplyProfileBankToRun();
        }

        Button kingsDraftOpenBtn;
        Button kingsDraftSalvageBtn;
        Button kingsDraftSwapBtn;
        TextMeshProUGUI kingsDraftLabel;
        TextMeshProUGUI kingsDraftOpenHelp;
        TextMeshProUGUI kingsDraftSalvageHelp;
        TextMeshProUGUI kingsDraftSwapHelp;
        RectTransform kingsDraftOpenCard;
        RectTransform kingsDraftSalvageCard;
        RectTransform kingsDraftSwapCard;
        RectTransform[] victoryRewardCards;
        TextMeshProUGUI[] victoryRewardHelps;
        Button[] victoryRewardButtons;
        TextMeshProUGUI victoryRewardStatus;
        GameObject victoryHealPickPanel;
        Transform victoryHealPickList;
        readonly List<GameObject> victoryHealPickRows = new List<GameObject>();

        void EnsureKingsDraftButtons()
        {
            EnsureResurrectionCanvas();
            Transform host = resurrectionCanvas != null
                ? (resurrectionCanvas.transform.Find("ResurrectionPanel") ?? resurrectionCanvas.transform)
                : null;
            if (host == null) return;
            if (kingsDraftLabel == null)
            {
                var go = new GameObject("KingsDraftCard", typeof(RectTransform), typeof(TextMeshProUGUI));
                go.transform.SetParent(host, false);
                kingsDraftLabel = go.GetComponent<TextMeshProUGUI>();
                StyleVictorySectionTitle(kingsDraftLabel);
            }
            kingsDraftOpenCard = EnsureDraftCard(host, "KingsDraftOpenCard", out kingsDraftOpenHelp);
            kingsDraftSalvageCard = EnsureDraftCard(host, "KingsDraftSalvageCard", out kingsDraftSalvageHelp);
            kingsDraftSwapCard = EnsureDraftCard(host, "KingsDraftSwapCard", out kingsDraftSwapHelp);
            kingsDraftOpenBtn = EnsureDraftButton(kingsDraftOpenCard, "KingsDraftOpen", "Open King's Draft Pack", OnOpenKingsDraft);
            kingsDraftSalvageBtn = EnsureDraftButton(kingsDraftSalvageCard, "KingsDraftSalvage", "Salvage +60g", OnSalvageKingsDraft);
            kingsDraftSwapBtn = EnsureDraftButton(kingsDraftSwapCard, "KingsDraftSwap", "Swap last warband unit", OnSwapKingsDraft);
            RefreshKingsDraftCard();
            LayoutVictoryReadability();
        }

        RectTransform EnsureDraftCard(Transform host, string name, out TextMeshProUGUI help)
        {
            Transform existing = host.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(Image));
            if (existing == null) go.transform.SetParent(host, false);
            var img = go.GetComponent<Image>();
            img.color = new Color(0.12f, 0.10f, 0.06f, 0.92f);
            img.raycastTarget = true;
            help = FindCardHelp(go.transform);
            if (help == null)
            {
                var helpGo = new GameObject("Help", typeof(RectTransform), typeof(TextMeshProUGUI));
                helpGo.transform.SetParent(go.transform, false);
                help = helpGo.GetComponent<TextMeshProUGUI>();
            }
            StyleCardHelpTmp(help);
            EnsureCardHelpScroll(go.transform, help);
            FitCardHelpScroll(help);
            go.SetActive(true);
            return go.GetComponent<RectTransform>();
        }

        static TextMeshProUGUI FindCardHelp(Transform card)
        {
            if (card == null) return null;
            Transform direct = card.Find("Help");
            if (direct != null) return direct.GetComponent<TextMeshProUGUI>();
            Transform nested = card.Find("HelpScroll/Help");
            if (nested != null) return nested.GetComponent<TextMeshProUGUI>();
            var labels = card.GetComponentsInChildren<TextMeshProUGUI>(true);
            TextMeshProUGUI keep = null;
            for (int i = 0; i < labels.Length; i++)
            {
                var label = labels[i];
                if (label == null || label.gameObject.name != "Help") continue;
                if (keep == null) keep = label;
                else label.gameObject.SetActive(false);
            }
            return keep;
        }

        /// <summary>tip: victory-card-text — readable 16pt card copy with tight leading so wrapped lines stay inside the panel.</summary>
        static void StyleCardHelpTmp(TextMeshProUGUI tmp)
        {
            if (tmp == null) return;
            tmp.fontSize = 17f;
            tmp.enableAutoSizing = false;
            tmp.alignment = TextAlignmentOptions.TopLeft;
            tmp.color = new Color(0.97f, 0.94f, 0.84f, 1f);
            tmp.richText = true;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.lineSpacing = 2f;
            tmp.paragraphSpacing = 2f;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.margin = new Vector4(4f, 2f, 4f, 2f);
        }

        /// <summary>tip: victory-card-text — long card help wraps and scrolls inside the card panel.</summary>
        static void EnsureCardHelpScroll(Transform card, TextMeshProUGUI help)
        {
            if (card == null || help == null) return;
            Transform viewportTf = card.Find("HelpScroll");
            GameObject viewportGo;
            if (viewportTf == null)
            {
                viewportGo = new GameObject("HelpScroll", typeof(RectTransform), typeof(Image), typeof(RectMask2D), typeof(ScrollRect));
                viewportGo.transform.SetParent(card, false);
            }
            else viewportGo = viewportTf.gameObject;

            var vrt = viewportGo.GetComponent<RectTransform>();
            vrt.anchorMin = new Vector2(0.05f, 0.30f);
            vrt.anchorMax = new Vector2(0.95f, 0.96f);
            vrt.offsetMin = Vector2.zero;
            vrt.offsetMax = Vector2.zero;
            var img = viewportGo.GetComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.01f);
            img.raycastTarget = true;

            help.rectTransform.SetParent(viewportGo.transform, false);
            var hrt = help.rectTransform;
            hrt.anchorMin = new Vector2(0f, 1f);
            hrt.anchorMax = new Vector2(1f, 1f);
            hrt.pivot = new Vector2(0.5f, 1f);
            hrt.anchoredPosition = Vector2.zero;
            // ContentSizeFitter often leaves TMP shorter than the wrapped copy, which clips the card.
            var fitter = help.GetComponent<ContentSizeFitter>();
            if (fitter != null) fitter.enabled = false;

            var scroll = viewportGo.GetComponent<ScrollRect>();
            scroll.viewport = vrt;
            scroll.content = hrt;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 24f;
        }

        static void FitCardHelpScroll(TextMeshProUGUI help)
        {
            if (help == null) return;
            Transform card = help.transform.parent != null && help.transform.parent.name == "HelpScroll"
                ? help.transform.parent.parent
                : help.transform.parent;
            EnsureCardHelpScroll(card, help);
            StyleCardHelpTmp(help);
            var rt = help.rectTransform;
            var viewport = rt.parent as RectTransform;
            float width = viewport != null ? Mathf.Max(40f, viewport.rect.width - 8f) : 280f;
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
            help.ForceMeshUpdate();
            float viewH = viewport != null ? viewport.rect.height : 24f;
            float h = Mathf.Max(viewH, help.preferredHeight + 10f);
            rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, h);
            var scroll = viewport != null ? viewport.GetComponent<ScrollRect>() : null;
            if (scroll != null)
            {
                scroll.vertical = true;
                scroll.verticalNormalizedPosition = 1f;
            }
        }

        void FitVisibleDraftCardHelps()
        {
            FitCardHelpScroll(kingsDraftOpenHelp);
            FitCardHelpScroll(kingsDraftSalvageHelp);
            FitCardHelpScroll(kingsDraftSwapHelp);
            if (victoryRewardHelps == null) return;
            for (int i = 0; i < victoryRewardHelps.Length; i++)
                FitCardHelpScroll(victoryRewardHelps[i]);
        }

        Button EnsureDraftButton(Transform card, string name, string label, UnityEngine.Events.UnityAction click)
        {
            Transform host = GetVictoryPanelHost();
            Transform existing = card != null ? card.Find(name) : null;
            if (existing == null && host != null) existing = host.Find(name);
            GameObject go = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            if (card != null) go.transform.SetParent(card, false);
            else if (existing == null && host != null) go.transform.SetParent(host, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.06f, 0.04f);
            rt.anchorMax = new Vector2(0.94f, 0.24f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(0.28f, 0.22f, 0.1f, 0.95f);
            var tmpTf = go.transform.Find("L");
            TextMeshProUGUI tmp;
            if (tmpTf == null)
            {
                var lgo = new GameObject("L", typeof(RectTransform), typeof(TextMeshProUGUI));
                lgo.transform.SetParent(go.transform, false);
                tmp = lgo.GetComponent<TextMeshProUGUI>();
            }
            else tmp = tmpTf.GetComponent<TextMeshProUGUI>();
            var lrt = tmp.rectTransform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            tmp.text = label;
            tmp.fontSize = 18f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.overflowMode = TextOverflowModes.Overflow;
            tmp.raycastTarget = false;
            tmp.color = new Color(0.98f, 0.92f, 0.72f, 1f);
            go.GetComponent<Image>().raycastTarget = true;
            go.transform.SetAsLastSibling();
            var btn = go.GetComponent<Button>();
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(click);
            go.SetActive(true);
            return btn;
        }

        void LayoutKingsDraftCards(bool show)
        {
            EnsureVictorySectionTitles(GetVictoryPanelHost());
            if (kingsDraftLabel != null)
            {
                PlaceBand(kingsDraftLabel.rectTransform, 0.08f, 0.92f, 0.404f, 0.442f);
                StyleVictorySectionTitle(kingsDraftLabel);
                kingsDraftLabel.text = "<color=#FFD700><b>KING'S DRAFT</b></color>";
                kingsDraftLabel.gameObject.SetActive(show);
            }
            if (kingsDraftStatusText != null)
            {
                PlaceBand(kingsDraftStatusText.rectTransform, 0.08f, 0.92f, 0.372f, 0.402f);
                kingsDraftStatusText.gameObject.SetActive(show);
            }
            // Three draft cards sit above End Run / Next Night (buttons end ~0.108).
            PlaceBand(kingsDraftOpenCard, 0.04f, 0.34f, 0.122f, 0.368f);
            PlaceBand(kingsDraftSalvageCard, 0.35f, 0.65f, 0.122f, 0.368f);
            PlaceBand(kingsDraftSwapCard, 0.66f, 0.96f, 0.122f, 0.368f);
            if (kingsDraftOpenCard != null) kingsDraftOpenCard.gameObject.SetActive(show);
            if (kingsDraftSalvageCard != null) kingsDraftSalvageCard.gameObject.SetActive(show);
            if (kingsDraftSwapCard != null) kingsDraftSwapCard.gameObject.SetActive(show);
            if (kingsDraftOpenBtn != null) kingsDraftOpenBtn.gameObject.SetActive(show);
            if (kingsDraftSalvageBtn != null) kingsDraftSalvageBtn.gameObject.SetActive(show);
            if (kingsDraftSwapBtn != null) kingsDraftSwapBtn.gameObject.SetActive(show);
            if (!show && kingsDraftStatusText != null)
                kingsDraftStatusText.gameObject.SetActive(false);
        }

        void HideKingsDraftChrome()
        {
            victoryDraftVisible = false;
            LayoutKingsDraftCards(false);
            HideVictoryRewardCards();
        }

        void EnsureVictoryRewardCards()
        {
            EnsureResurrectionCanvas();
            Transform host = GetVictoryPanelHost();
            if (host == null) return;
            // tip: victory-two-cards — the victory screen shows two shuffled cards, not three.
            if (victoryRewardCards == null || victoryRewardCards.Length != DraftCapRewards.VictoryOfferCount)
            {
                victoryRewardCards = new RectTransform[DraftCapRewards.VictoryOfferCount];
                victoryRewardHelps = new TextMeshProUGUI[DraftCapRewards.VictoryOfferCount];
                victoryRewardButtons = new Button[DraftCapRewards.VictoryOfferCount];
            }
            if (victoryRewardStatus == null)
            {
                Transform existing = host.Find("VictoryRewardStatus");
                GameObject go = existing != null ? existing.gameObject
                    : new GameObject("VictoryRewardStatus", typeof(RectTransform), typeof(TextMeshProUGUI));
                if (existing == null) go.transform.SetParent(host, false);
                victoryRewardStatus = go.GetComponent<TextMeshProUGUI>();
                StyleVictorySectionTitle(victoryRewardStatus);
            }
            for (int i = 0; i < DraftCapRewards.VictoryOfferCount; i++)
            {
                int captured = i;
                victoryRewardCards[i] = EnsureDraftCard(host, "VictoryRewardCard_" + i, out victoryRewardHelps[i]);
                victoryRewardButtons[i] = EnsureDraftButton(
                    victoryRewardCards[i], "VictoryRewardPick_" + i, "Take Reward",
                    () => OnPickVictoryReward(captured));
            }
            HideLegacyThirdVictoryRewardCard(host);
        }

        void RefreshVictoryRewardCards()
        {
            EnsureVictoryRewardCards();
            var loop = GameLoopManager.Instance;
            bool picked = loop != null && loop.victoryRewardPicked;
            bool healPick = loop != null && loop.pendingVictoryHealPick;
            if (victoryRewardStatus != null)
            {
                StyleVictorySectionTitle(victoryRewardStatus);
                victoryRewardStatus.text = "<color=#FFD700><b>VICTORY REWARDS</b></color>";
            }
            for (int i = 0; i < DraftCapRewards.VictoryOfferCount; i++)
            {
                var id = DraftCapRewards.OfferedAt(loop, i);
                if (victoryRewardHelps != null && victoryRewardHelps[i] != null)
                {
                    victoryRewardHelps[i].text = $"<b>{DraftCapRewards.TitleFor(id)}</b>\n{DraftCapRewards.HelpFor(id)}";
                    FitCardHelpScroll(victoryRewardHelps[i]);
                }
                if (victoryRewardButtons != null && victoryRewardButtons[i] != null)
                    victoryRewardButtons[i].interactable = !picked && !healPick;
            }
            HideLegacyThirdVictoryRewardCard(GetVictoryPanelHost());
            RefreshVictoryHealPick(loop);
        }

        void OnPickVictoryReward(int index)
        {
            var loop = GameLoopManager.Instance;
            if (DraftCapRewards.TryPick(loop, index, out string msg) && victoryRewardStatus != null)
                victoryRewardStatus.text = msg;
            RefreshVictoryRewardCards();
            loop?.ResolveChurchUI()?.UpdateWarbandHudLabel();
            loop?.AutosaveWarband();
        }

        void LayoutVictoryRewardCards(bool show)
        {
            if (!show)
            {
                HideVictoryRewardCards();
                return;
            }
            EnsureVictoryRewardCards();
            if (victoryRewardStatus != null)
            {
                PlaceBand(victoryRewardStatus.rectTransform, 0.08f, 0.92f, 0.626f, 0.672f);
                StyleVictorySectionTitle(victoryRewardStatus);
                victoryRewardStatus.gameObject.SetActive(true);
            }
            if (victoryRewardCards == null) return;
            // Two reward cards sit under VICTORY REWARDS and above KING'S DRAFT.
            PlaceBand(victoryRewardCards[0], 0.08f, 0.48f, 0.448f, 0.622f);
            PlaceBand(victoryRewardCards[1], 0.52f, 0.92f, 0.448f, 0.622f);
            for (int i = 0; i < DraftCapRewards.VictoryOfferCount; i++)
            {
                if (victoryRewardCards[i] != null)
                {
                    victoryRewardCards[i].gameObject.SetActive(true);
                    victoryRewardCards[i].SetAsLastSibling();
                }
                if (victoryRewardButtons[i] != null) victoryRewardButtons[i].gameObject.SetActive(true);
                if (victoryRewardHelps != null) FitCardHelpScroll(victoryRewardHelps[i]);
            }
            HideLegacyThirdVictoryRewardCard(GetVictoryPanelHost());
            var loop = GameLoopManager.Instance;
            RefreshVictoryHealPick(loop);
        }

        void RefreshVictoryHealPick(GameLoopManager loop)
        {
            bool show = loop != null && loop.pendingVictoryHealPick && !loop.victoryRewardPicked;
            Transform host = GetVictoryPanelHost();
            if (host == null) return;
            if (victoryHealPickPanel == null)
            {
                Transform existing = host.Find("VictoryHealPickPanel");
                victoryHealPickPanel = existing != null
                    ? existing.gameObject
                    : new GameObject("VictoryHealPickPanel", typeof(RectTransform), typeof(Image));
                if (existing == null) victoryHealPickPanel.transform.SetParent(host, false);
                var img = victoryHealPickPanel.GetComponent<Image>();
                if (img == null) img = victoryHealPickPanel.AddComponent<Image>();
                img.color = new Color(0.08f, 0.07f, 0.04f, 0.94f);
                img.raycastTarget = true;
            }
            if (victoryHealPickList == null && victoryHealPickPanel != null)
            {
                Transform found = victoryHealPickPanel.transform.Find("VictoryHealPickScroll/Viewport/VictoryHealPickList");
                if (found != null) victoryHealPickList = found;
            }
            if (victoryHealPickList == null && victoryHealPickPanel != null)
            {
                var scrollGo = new GameObject("VictoryHealPickScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
                scrollGo.transform.SetParent(victoryHealPickPanel.transform, false);
                var srt = scrollGo.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0.04f, 0.06f);
                srt.anchorMax = new Vector2(0.96f, 0.94f);
                srt.offsetMin = Vector2.zero;
                srt.offsetMax = Vector2.zero;
                scrollGo.GetComponent<Image>().color = new Color(0.06f, 0.05f, 0.03f, 0.4f);
                var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
                viewportGo.transform.SetParent(scrollGo.transform, false);
                var vrt = viewportGo.GetComponent<RectTransform>();
                vrt.anchorMin = Vector2.zero;
                vrt.anchorMax = Vector2.one;
                vrt.offsetMin = Vector2.zero;
                vrt.offsetMax = Vector2.zero;
                viewportGo.GetComponent<Image>().color = Color.white;
                viewportGo.GetComponent<Mask>().showMaskGraphic = false;
                var listGo = new GameObject("VictoryHealPickList", typeof(RectTransform));
                listGo.transform.SetParent(viewportGo.transform, false);
                victoryHealPickList = listGo.transform;
                var lrt = listGo.GetComponent<RectTransform>();
                lrt.anchorMin = new Vector2(0f, 1f);
                lrt.anchorMax = new Vector2(1f, 1f);
                lrt.pivot = new Vector2(0.5f, 1f);
                lrt.offsetMin = Vector2.zero;
                lrt.offsetMax = Vector2.zero;
                var scroll = scrollGo.GetComponent<ScrollRect>();
                scroll.viewport = vrt;
                scroll.content = lrt;
                scroll.horizontal = false;
                scroll.vertical = true;
                scroll.movementType = ScrollRect.MovementType.Clamped;
            }
            PlaceBand(victoryHealPickPanel.GetComponent<RectTransform>(), 0.08f, 0.92f, 0.448f, 0.622f);
            victoryHealPickPanel.SetActive(show);
            if (!show) return;
            victoryHealPickPanel.transform.SetAsLastSibling();
            var living = DraftCapRewards.CollectLivingWarband(loop);
            int n = living.Count;
            if (victoryHealPickList is RectTransform contentRt)
            {
                float h = Mathf.Max(120f, n * 36f);
                contentRt.sizeDelta = new Vector2(0f, h);
            }
            while (victoryHealPickRows.Count < n)
            {
                int idx = victoryHealPickRows.Count;
                var btn = EnsureDraftButton(
                    victoryHealPickList, "VictoryHealPick_" + idx,
                    "Heal",
                    () => { });
                victoryHealPickRows.Add(btn.gameObject);
            }
            for (int i = 0; i < victoryHealPickRows.Count; i++)
            {
                var row = victoryHealPickRows[i];
                if (row == null) continue;
                bool on = i < n;
                row.SetActive(on);
                if (!on) continue;
                var unit = living[i];
                unit.GetDisplayHp(out int hp, out int max);
                string capturedId = unit.unitID;
                var btn = row.GetComponent<Button>();
                if (btn != null)
                {
                    btn.onClick.RemoveAllListeners();
                    btn.onClick.AddListener(() => OnPickVictoryHealUnit(capturedId));
                }
                var label = row.transform.Find("L")?.GetComponent<TextMeshProUGUI>();
                if (label != null) label.text = $"{unit.characterName}  {hp}/{max}";
                var rt = row.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(0.5f, 1f);
                rt.sizeDelta = new Vector2(-8f, 32f);
                rt.anchoredPosition = new Vector2(0f, -4f - i * 36f);
            }
        }

        void OnPickVictoryHealUnit(string unitId)
        {
            var loop = GameLoopManager.Instance;
            if (DraftCapRewards.TryCompleteVictoryHealPick(loop, unitId, out string msg) && victoryRewardStatus != null)
                victoryRewardStatus.text = msg;
            RefreshVictoryRewardCards();
            loop?.ResolveChurchUI()?.UpdateWarbandHudLabel();
            loop?.AutosaveWarband();
        }

        static void HideLegacyThirdVictoryRewardCard(Transform host)
        {
            if (host == null) return;
            Transform leftover = host.Find("VictoryRewardCard_2");
            if (leftover != null) leftover.gameObject.SetActive(false);
        }

        void HideVictoryRewardCards()
        {
            if (victoryRewardStatus != null) victoryRewardStatus.gameObject.SetActive(false);
            if (victoryRewardCards == null) return;
            for (int i = 0; i < victoryRewardCards.Length; i++)
            {
                if (victoryRewardCards[i] != null) victoryRewardCards[i].gameObject.SetActive(false);
                if (victoryRewardButtons != null && victoryRewardButtons[i] != null)
                    victoryRewardButtons[i].gameObject.SetActive(false);
            }
            HideLegacyThirdVictoryRewardCard(GetVictoryPanelHost());
            if (victoryHealPickPanel != null) victoryHealPickPanel.SetActive(false);
        }

        void RefreshKingsDraftCard()
        {
            var loop = GameLoopManager.Instance;
            var draft = loop != null ? loop.pendingKingsDraft : null;
            if (kingsDraftLabel != null)
            {
                StyleVictorySectionTitle(kingsDraftLabel);
                kingsDraftLabel.text = "<color=#FFD700><b>KING'S DRAFT</b></color>";
            }
            if (kingsDraftStatusText == null)
                EnsureVictorySectionTitles(GetVictoryPanelHost());
            if (kingsDraftStatusText != null)
            {
                kingsDraftStatusText.text = draft != null
                    ? $"{draft.characterName}  ({draft.unitType})  ★{draft.EffectiveVeteranRank}   — pick one card"
                    : (loop != null && loop.kingsDraftOpened
                        ? "King's Draft resolved. Press Next Night when ready."
                        : "King's Draft pack sealed.");
            }
            if (kingsDraftOpenHelp != null)
            {
                kingsDraftOpenHelp.text =
                    "<b>What:</b> Take this hero.\n"
                    + "<b>Goes:</b> Warband if a battle slot is free (up to 48); else town pool / pews.\n"
                    + "<b>Use:</b> Next March. Draft heroes stay until killed. Next Night auto-opens if you skip.";
            }
            if (kingsDraftSalvageHelp != null)
            {
                kingsDraftSalvageHelp.text =
                    "<b>What:</b> Discard the hero for +60g.\n"
                    + "<b>Goes:</b> Church purse, right now.\n"
                    + "<b>Use:</b> Next night in church — hire, Train, Scout, and other town costs.";
            }
            if (kingsDraftSwapHelp != null)
            {
                kingsDraftSwapHelp.text =
                    "<b>What:</b> Drop the last warband unit (or last town-pool unit if the warband is empty).\n"
                    + "<b>Goes:</b> Draft hero takes that place, same as Open.\n"
                    + "<b>Use:</b> This victory screen, when you want the new hero instead of that last unit.";
            }
            bool pending = draft != null;
            if (kingsDraftOpenBtn != null) kingsDraftOpenBtn.interactable = pending;
            if (kingsDraftSalvageBtn != null) kingsDraftSalvageBtn.interactable = pending;
            if (kingsDraftSwapBtn != null) kingsDraftSwapBtn.interactable = pending;
            FitCardHelpScroll(kingsDraftOpenHelp);
            FitCardHelpScroll(kingsDraftSalvageHelp);
            FitCardHelpScroll(kingsDraftSwapHelp);
        }

        void OnOpenKingsDraft()
        {
            var loop = GameLoopManager.Instance;
            if (loop == null) return;
            if (loop.TryAcceptKingsDraft(out string fail))
                RefreshKingsDraftCard();
            else if (kingsDraftStatusText != null)
                kingsDraftStatusText.text = fail ?? "Could not take draft.";
        }

        void OnSalvageKingsDraft()
        {
            GameLoopManager.Instance?.TrySalvageKingsDraft();
            RefreshKingsDraftCard();
        }

        void OnSwapKingsDraft()
        {
            var loop = GameLoopManager.Instance;
            if (loop == null || loop.pendingKingsDraft == null) return;
            string id = null;
            if (loop.recruitedParty != null && loop.recruitedParty.Count > 0)
            {
                var last = loop.recruitedParty[loop.recruitedParty.Count - 1];
                if (last != null) id = last.unitID;
            }
            if (string.IsNullOrEmpty(id) && loop.currentTownPool != null && loop.currentTownPool.Count > 0)
            {
                var last = loop.currentTownPool[loop.currentTownPool.Count - 1];
                if (last != null) id = last.unitID;
            }
            if (loop.TrySwapKingsDraft(id, out string fail))
                RefreshKingsDraftCard();
            else if (kingsDraftStatusText != null)
                kingsDraftStatusText.text = fail ?? "Swap failed.";
        }

        private static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    Type t = asm.GetType(fullName, false);
                    if (t != null) return t;
                }
                catch { /* ignore */ }
            }
            return null;
        }
    }
}
