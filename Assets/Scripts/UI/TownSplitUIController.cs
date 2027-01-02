// tip: unit-info-buttons-restore — warband Info keeps detailed unit lines and costs; SoftPromote Persist untouched.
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
// tip: units-panel-close — church unit panel and formation hide the units popup; HUD Units: n/cap stays the formation toggle; SoftPromote Persist untouched.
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
// tip: bribe-plus-2g — Negotiate shows bribe fee plus 2g extra; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — town purse does not credit a lost or wiped wave; SoftPromote Persist untouched.
// tip: clean-orange-highlight — cleaner dear-friend orange sprite rim; SoftPromote Persist untouched.
// tip: church-alliances-dice — dice Start charges the shown 20g / 50g ante once; SoftPromote Persist untouched.
// tip: legends-panel — town HUD stays wired while Legends opens; SoftPromote Persist untouched.
// tip: hud-purse-legends — Royal Gold purse stays wired on the church HUD; SoftPromote Persist untouched.
// tip: hud-horizontal — gold and Units n/cap stay on the stretched church HUD; SoftPromote Persist untouched.
// tip: sprite-hug-highlight — rivalry/friend marks hug the body sprite; SoftPromote Persist untouched.
// tip: march-sprite-highlight — LMB selects, RMB deselects; SoftPromote Persist untouched.
// tip: church-select-dock — LMB selects, RMB deselects; SoftPromote Persist untouched.
// tip: church-hud-dock — runtime dice panel bind; hover unit info; RMB selection; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: favorite-heart-land — FavoriteHeartBadge compiles from GameDataTypes + HardRestore; SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — town pews share the Tab 8 playlist; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: upgrade-hud-stack — town HUD refreshes the church Awards count; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — Force Sync companion; SoftPromote Persist untouched.
// tip: keyboard-selector — WASD/arrows pew/unit selector; SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — companion tip bump; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: rivalry-highlight — town recruit buttons bind PewSeatHoverHighlight for purple rival covers; SoftPromote Persist untouched.
// tip: battle-bg-fullscreen — battle BG cover fullscreen; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: upgrade-hud — town HUD refreshes the church Awards count; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — Tab 6 battle class sprites static companion; SoftPromote Persist untouched.
    // tip: pew-return-stars-night — wave→town survivors reappear on pews with ★; SoftPromote Persist untouched.
    // tip: timer-auto-march-countdown — Horde timer 0 → 10s auto-march companion; SoftPromote Persist untouched.
    // tip: trait-rivalry-renames — Volunteer/Crusader rivalry companion; SoftPromote Persist untouched.
    // tip: dice-three-strike-bets — 3 busts lock ante per wave; bet steps 5/20/50g; SoftPromote Persist untouched.
// tip: investigate-potential-band — Investigate=traits+Potential band; Full Report=exact Full Potential; SoftPromote Persist untouched.
// tip: intel-unlock-stat-gates — Scout/Investigate/Full Report layer gates companion; SoftPromote Persist untouched.
    // tip: full-report-traits-gate — prior Full Report traits gate companion; SoftPromote Persist untouched.
    // tip: train-live-refresh — Train live refresh companion; SoftPromote Persist untouched.
    // tip: warband-intel-thief — warband gates match church + Full Report THIEF; SoftPromote Persist untouched.
    // tip: warband-panel-intel-gate — warband panel Scout gate companion; SoftPromote Persist untouched.
    // tip: battle-class-sprite-slots — companion tip bump; SoftPromote Persist untouched.
// tip: warband-pew-persist — survivors carry hired; pew pool persists; SoftPromote Persist untouched.
    // tip: fix-manual-facing-buttons — companion tip mark Flip Good / Flip Evil; SoftPromote Persist untouched.
    // tip: fix-separate-good-evil-facing — companion tip mark independent good/evil facing; SoftPromote Persist untouched.
    // tip: fix-battleground-good-faces-east — companion tip mark good faces east; SoftPromote Persist untouched.
    // tip: fix-tmp-menu-glyph — companion tip mark Menu Esc ASCII; SoftPromote Persist untouched.
    // tip: restore-tryblock-paused-town-action — TryBlockPausedTownAction pause gates; SoftPromote Persist untouched.
    // tip: battleground-architect-bg-slot — companion tip mark for TipLadder; SoftPromote Persist untouched.
    // tip: fix-tryblock-paused-town-action — TryBlockPausedTownAction pause gates; SoftPromote Persist untouched.
    // tip: fix-church-recruit-inspect — RememberChurchSelection + 100×100 dossier portrait; SoftPromote Persist untouched.
    // tip: pause-dice-mediate-warband-priests — Dice Roll starts gambling; Mediate rivalry-only; SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — TipLadder companion (GameLoop CS0246); SoftPromote Persist untouched.
    // tip: fix-church-backdrop-seats — TipLadder ForceOverwrite TownSplit with church/HUD hosts; SoftPromote Persist untouched.
    public class TownSplitUIController : MonoBehaviour
    {
        [Header("Global HUD")]
        public TextMeshProUGUI timerText;
        public TextMeshProUGUI goldText;
        public TextMeshProUGUI partyCountText;
        public Button goToWarButton;
        public int playerGold = 200;

        [Header("Top-Left: Tavern Dice")]
        public TavernDiceMinigame diceGame;
        public TextMeshProUGUI diceResultText;
        public TextMeshProUGUI currentPotText;
        public Button startDiceButton;
        public Button rollDiceButton;
        public Button cashOutButton;
        [Tooltip("Cycle ante down through 5/20/50g (keeps smaller fees if present).")]
        public Button betDownButton;
        [Tooltip("Cycle ante up through 5/20/50g.")]
        public Button betUpButton;

        [Header("Town Crowd → Church Pews")]
        [Tooltip("Parent for seat buttons. Prefer PewSeatLayer under ChurchBackground.")]
        public Transform townGridContainer;
        public GameObject recruitAvatarButtonPrefab;
        public SomersetPewLayout pewLayout;
        public Vector2 baseSeatSize = new Vector2(58f, 76f); // tip: fix-architect-48-seat-preview — fit 4/pew

        [Header("Bottom: Dossier, Role Training & Mediation")]
        public Image selectedAvatarImage;
        public TextMeshProUGUI characterDialogueText;
        public TextMeshProUGUI dossierStatsText;
        public Button tier1RevealButton;
        public Button tier2RevealButton;
        public Button tier3RevealButton;
        public Button hireRecruitButton;
        public TextMeshProUGUI hireButtonText;

        [Header("Role Training & Morale Buttons")]
        [Tooltip("Remapped to Train HP 50g (+20).")]
        public Button trainTankButton;
        [Tooltip("Remapped to Train ATK 50g (+20).")]
        public Button trainRangedButton;
        [Tooltip("Train SPD 50g (+20).")]
        public Button trainSpeedButton;
        public Button mediateRivalryButton; // MediateCostGold: cancel rivalries for this wave
        public Button tavernRoundButton;    // TavernRoundCostGold: −10g hire this wave

        private RecruitInstance selectedRecruit;
        private GameObject selectedButtonObj;
        private List<RecruitInstance> activeTownPool = new List<RecruitInstance>();
        static StageLayoutProfile _townChurchProfileCache;

        static SlotTransformConfig GetAuthoredChurchSlot(int seatIndex)
        {
            try
            {
                _townChurchProfileCache ??= StageLayoutProfile.Load();
                var slots = _townChurchProfileCache?.churchPewSlots;
                if (slots == null || seatIndex < 0 || seatIndex >= slots.Count) return null;
                return slots[seatIndex];
            }
            catch
            {
                return null;
            }
        }

        private void Start()
        {
            SetupButtons();
            ClearBottomDossier();
            // Church stage owns dice modal visibility — scoop always-on corner widgets
            // into Panel_TavernDice and force them hidden until the HUD Dice toggle opens.
            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            if (church != null)
            {
                DemonKnightCompatApi.ChurchEnsureDiceHudAndHidden(church);
            }
            else
            {
                HideLegacyDiceCornerIfPresent();
                ForcePanelTavernDiceInactiveLocal();
            }
        }

        /// <summary>Direct SetActive(false) on Panel_TavernDice when church UI is absent.</summary>
        private static void ForcePanelTavernDiceInactiveLocal()
        {
            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
            {
                if (t == null || !t.gameObject.scene.IsValid()) continue;
                if (t.name != "Panel_TavernDice" && t.name != "TavernDice" && t.name != "Panel_Dice")
                    continue;
                // Never the HUD strip.
                Transform p = t;
                bool underHud = false;
                while (p != null)
                {
                    if (p.name == "HUD_Bar") { underHud = true; break; }
                    p = p.parent;
                }
                if (underHud) continue;
                if (t.gameObject.activeSelf)
                    t.gameObject.SetActive(false);
            }
        }

        /// <summary>Fallback when church UI is missing — hide top-left dice chrome (never HUD_Bar).</summary>
        private void HideLegacyDiceCornerIfPresent()
        {
            void HideGo(Component c)
            {
                if (c == null) return;
                // Never touch the top HUD Dice toggle.
                Transform walk = c.transform;
                while (walk != null)
                {
                    if (walk.name == "HUD_Bar") return;
                    walk = walk.parent;
                }

                Transform p = c.transform;
                while (p != null && p.parent != null && p.parent.GetComponent<Canvas>() == null
                       && p.GetComponent<TownSplitUIController>() == null)
                {
                    string n = p.name;
                    // HUD toggle names — skip.
                    if (n.IndexOf("DiceButton", System.StringComparison.OrdinalIgnoreCase) >= 0)
                        return;
                    if (n.IndexOf("Dice", System.StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("Tavern", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        p.gameObject.SetActive(false);
                        return;
                    }
                    p = p.parent;
                }
                c.gameObject.SetActive(false);
            }

            HideGo(diceResultText);
            HideGo(currentPotText);
            HideGo(startDiceButton);
            HideGo(rollDiceButton);
            HideGo(cashOutButton);
        }

        bool runtimeDiceWired;

        /// <summary>Bind runtime Panel_TavernDice children and wire Start/Roll/Cash/Bet once.</summary>
        public void BindRuntimeDicePanel(Transform panel)
        {
            if (panel == null) return;
            // tip: church-alliances-dice — always use the visible panel buttons so Bet+ 20g/50g
            // is the same ante Start charges. Stale scene refs left gold subtracting the old 5g.
            BindDiceTmpFromPanel(panel, "DiceResult", ref diceResultText);
            BindDiceTmpFromPanel(panel, "CurrentPot", ref currentPotText);
            BindDiceButtonFromPanel(panel, "StartDice", ref startDiceButton);
            BindDiceButtonFromPanel(panel, "RollDice", ref rollDiceButton);
            BindDiceButtonFromPanel(panel, "CashOut", ref cashOutButton);
            BindDiceButtonFromPanel(panel, "BetDown", ref betDownButton);
            BindDiceButtonFromPanel(panel, "BetUp", ref betUpButton);
            if (diceGame == null)
            {
                diceGame = FindFirstObjectByType<TavernDiceMinigame>()
                           ?? gameObject.AddComponent<TavernDiceMinigame>();
            }
            EnsureDiceBetButtons();
            WireDicePanelButtons();
            RefreshDiceButtonLabels();
        }

        static void BindDiceTmpFromPanel(Transform panel, string child, ref TextMeshProUGUI slot)
        {
            TextMeshProUGUI chosen = null;
            for (int i = 0; i < panel.childCount; i++)
            {
                var t = panel.GetChild(i);
                if (t == null || t.name != child) continue;
                var tmp = t.GetComponent<TextMeshProUGUI>();
                if (tmp == null) continue;
                if (chosen != null)
                    chosen.gameObject.SetActive(false);
                chosen = tmp;
            }
            if (chosen != null)
            {
                chosen.gameObject.SetActive(true);
                slot = chosen;
            }
        }

        static void BindDiceButtonFromPanel(Transform panel, string child, ref Button slot)
        {
            Button chosen = null;
            for (int i = 0; i < panel.childCount; i++)
            {
                var t = panel.GetChild(i);
                if (t == null || t.name != child) continue;
                var btn = t.GetComponent<Button>();
                if (btn == null) continue;
                if (chosen != null)
                    chosen.gameObject.SetActive(false);
                chosen = btn;
            }
            if (chosen != null)
            {
                chosen.gameObject.SetActive(true);
                slot = chosen;
            }
        }

        void WireDicePanelButtons()
        {
            runtimeDiceWired = true;
            if (startDiceButton != null)
            {
                startDiceButton.onClick = new Button.ButtonClickedEvent();
                startDiceButton.onClick.AddListener(OnStartDiceClicked);
            }
            if (rollDiceButton != null)
            {
                rollDiceButton.onClick = new Button.ButtonClickedEvent();
                rollDiceButton.onClick.AddListener(OnRollDiceClicked);
            }
            if (cashOutButton != null)
            {
                cashOutButton.onClick = new Button.ButtonClickedEvent();
                cashOutButton.onClick.AddListener(OnCashOutOrCursedWagerClicked);
            }
            if (betDownButton != null)
            {
                betDownButton.onClick = new Button.ButtonClickedEvent();
                betDownButton.onClick.AddListener(() => AdjustDiceBet(-1));
            }
            if (betUpButton != null)
            {
                betUpButton.onClick = new Button.ButtonClickedEvent();
                betUpButton.onClick.AddListener(() => AdjustDiceBet(+1));
            }
        }

        private void Update()
        {
            var church = FindFirstObjectByType<SomersetChurchUI>();
            if (church != null) return;
            if (GameLoopManager.Instance != null && GameLoopManager.Instance.isTimerRunning)
            {
                float t = GameLoopManager.Instance.GetRemainingTime();
                if (timerText != null)
                    timerText.text = $"Horde Arrives: {Mathf.FloorToInt(t / 60f):00}:{Mathf.FloorToInt(t % 60f):00}";
            }
        }

        public void PopulateTownGrid(List<RecruitInstance> generatedTown)
        {
            activeTownPool = generatedTown ?? new List<RecruitInstance>();
            if (townGridContainer == null) return;

            // Fresh Architect layout + pools (same as SomersetChurchUI.PopulatePews).
            _townChurchProfileCache = null;
            try { ClassSpritePoolApplier.InvalidateCache(); } catch { /* ignore */ }
            try { LegendPewPortraitApplier.InvalidateCache(); } catch { /* ignore */ }

            // Disable legacy GridLayoutGroup — seats are absolute on the church art.
            var grid = townGridContainer.GetComponent<GridLayoutGroup>();
            if (grid != null) grid.enabled = false;

            if (pewLayout == null) pewLayout = GetComponent<SomersetPewLayout>();
            if (pewLayout == null) pewLayout = FindFirstObjectByType<SomersetPewLayout>();
            if (pewLayout != null) pewLayout.EnsureValid();

            foreach (Transform child in townGridContainer) Destroy(child.gameObject);

            // Index recruits by pew seat so each of the 48 boxes can receive a character later.
            var bySeat = new Dictionary<int, RecruitInstance>();
            foreach (var recruit in activeTownPool)
            {
                int seat = Mathf.Clamp(recruit.pewSeatIndex, 0, SomersetPewLayout.TotalSeats - 1);
                if (!bySeat.ContainsKey(seat)) bySeat[seat] = recruit;
            }

            if (pewLayout != null)
            {
                // Back rows first so front pews draw on top.
                var order = new List<int>(SomersetPewLayout.TotalSeats);
                for (int i = 0; i < SomersetPewLayout.TotalSeats; i++) order.Add(i);
                order.Sort((a, b) =>
                {
                    int rowA = pewLayout.GetPewRow(pewLayout.GetPewIndexForSeat(a));
                    int rowB = pewLayout.GetPewRow(pewLayout.GetPewIndexForSeat(b));
                    int cmp = rowB.CompareTo(rowA);
                    return cmp != 0 ? cmp : a.CompareTo(b);
                });

                foreach (int seatIndex in order)
                {
                    bySeat.TryGetValue(seatIndex, out RecruitInstance recruit);
                    CreatePewSeatButton(seatIndex, recruit);
                }
            }
            else
            {
                // Fallback: flat list if pew layout is missing.
                foreach (RecruitInstance recruit in activeTownPool)
                    CreatePewSeatButton(recruit.pewSeatIndex, recruit);
            }
        }

        private void CreatePewSeatButton(int seatIndex, RecruitInstance recruit)
        {
            if (recruitAvatarButtonPrefab == null || townGridContainer == null) return;

            GameObject btnObj = Instantiate(recruitAvatarButtonPrefab, townGridContainer);
            btnObj.name = recruit != null
                ? $"Seat_{seatIndex:00}_{recruit.characterName}"
                : $"Seat_{seatIndex:00}_Empty";

            var rt = btnObj.GetComponent<RectTransform>();
            if (rt == null) rt = btnObj.AddComponent<RectTransform>();

            StageLayoutProfile layoutPrefs = null;
            try { layoutPrefs = StageLayoutProfile.Load(); } catch { /* soft-fail */ }
            layoutPrefs?.EnsureChurchLayoutPrefs();
            Vector2 hitbox = layoutPrefs != null
                ? layoutPrefs.ResolveChurchHitboxSize()
                : baseSeatSize;
            float spriteScale = layoutPrefs != null
                ? layoutPrefs.ResolveChurchSpriteScale()
                : SomersetPewLayout.DefaultSpriteScale;
            float seatGap = layoutPrefs != null ? layoutPrefs.ResolveChurchSeatGap() : 0.008f;
            float spreadMul = layoutPrefs != null ? layoutPrefs.ResolveChurchSeatSpreadMul() : 1f;

            // Prefer StageLayoutProfile church authoring (normalized 0–1 + scale) when set —
            // matches SomersetChurchUI.PopulatePews so Architect Tab 2 layout shows in Play.
            SlotTransformConfig authored = GetAuthoredChurchSlot(seatIndex);
            if (pewLayout != null)
            {
                if (authored != null
                    && authored.position.x >= 0f && authored.position.x <= 1f
                    && authored.position.y >= 0f && authored.position.y <= 1f)
                {
                    float mul = authored.scale.x > 0.01f ? authored.scale.x : 1f;
                    float rowScale = pewLayout.GetSeatScale(seatIndex);
                    pewLayout.ApplyNormalizedSeatTransform(
                        rt, authored.position, hitbox, rowScale * mul, 0f);
                }
                else
                {
                    Vector2 norm = pewLayout.GetNormalizedSeatPosition(seatIndex, spreadMul, seatGap);
                    float rowScale = pewLayout.GetSeatScale(seatIndex);
                    pewLayout.ApplyNormalizedSeatTransform(rt, norm, hitbox, rowScale, 0f);
                }
            }

            // tip: fix-architect-48-seat-preview — all 48 seats visible (no row-3 hide).
            bool showSprite = SomersetPewLayout.SeatShowsSprite(seatIndex);
            Image img = btnObj.GetComponent<Image>();
            if (img == null) img = btnObj.AddComponent<Image>();
            if (!showSprite)
            {
                img.sprite = null;
                img.color = Color.clear;
                img.raycastTarget = false;
                var btnHidden = btnObj.GetComponent<Button>();
                if (btnHidden != null) btnHidden.interactable = false;
                var cg = btnObj.GetComponent<CanvasGroup>();
                if (cg == null) cg = btnObj.AddComponent<CanvasGroup>();
                cg.alpha = 0f;
                cg.blocksRaycasts = false;
                cg.interactable = false;
            }
            else if (recruit != null)
            {
                // BODY only — never paint Tab 5 face pool as the pew body image.
                Sprite poolSprite = LegendPewPortraitApplier.ResolvePewVisual(recruit);
                if (poolSprite != null && LegendPewPortraitApplier.IsFacePoolSprite(poolSprite))
                    poolSprite = null;
                Sprite visual = poolSprite != null ? poolSprite : authored?.previewOrOverrideSprite;
                if (visual != null && !LegendPewPortraitApplier.IsFacePoolSprite(visual))
                {
                    img.sprite = visual;
                    img.color = Color.white;
                }
                else if (recruit.bodySprite != null && !LegendPewPortraitApplier.IsFacePoolSprite(recruit.bodySprite))
                {
                    img.sprite = recruit.bodySprite;
                    img.color = Color.white;
                }
                else if (recruit.randomAvatar != null && !LegendPewPortraitApplier.IsFacePoolSprite(recruit.randomAvatar))
                {
                    img.sprite = recruit.randomAvatar;
                    img.color = Color.white;
                }
                else
                {
                    img.sprite = null;
                    img.color = recruit.unitType switch
                    {
                        UnitType.Knight => new Color(0.55f, 0.48f, 0.25f, 0.92f),
                        UnitType.Warrior => new Color(0.40f, 0.38f, 0.45f, 0.92f),
                        UnitType.Peasant => new Color(0.35f, 0.42f, 0.28f, 0.92f),
                        _ => new Color(0.45f, 0.40f, 0.35f, 0.90f)
                    };
                }
            }
            else if (showSprite && authored?.previewOrOverrideSprite != null)
            {
                img.sprite = authored.previewOrOverrideSprite;
                img.color = Color.white;
            }
            else
            {
                img.sprite = null;
                img.color = new Color(0.12f, 0.10f, 0.09f, 0.40f);
            }

            VictoryStarBadge.Apply(btnObj.transform, recruit);
            FavoriteHeartBadge.Apply(btnObj.transform, recruit);
            BookmarkPewBadge.Apply(btnObj.transform, recruit);
            PewChangeExclamationBadge.Apply(btnObj.transform, recruit);

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.interactable = recruit != null;
                // Outline highlight owns hover chrome — no ColorTint wash over avatar art.
                btn.transition = Selectable.Transition.None;
                if (recruit != null)
                {
                    RecruitInstance captured = recruit;
                    GameObject capturedObj = btnObj;
                    var church = FindFirstObjectByType<SomersetChurchUI>()
                                 ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
                    // Hover shows unit info; LMB selects; RMB deselects.
                    btn.onClick.AddListener(() =>
                    {
                        if (church != null) church.SelectChurchUnit(captured);
                        else SelectRecruit(captured, capturedObj);
                    });
                    PewSeatHoverHighlight.Ensure(
                        btnObj, true,
                        onHoverInfo: () =>
                        {
                            if (church != null) church.ShowHoverPreview(captured);
                            else SelectRecruit(captured, capturedObj);
                        },
                        onRightClick: () =>
                        {
                            if (church != null) church.DeselectChurchUnit();
                        });
                    btnObj.GetComponent<PewSeatHoverHighlight>()?.BindRecruit(captured);
                }
                else
                    PewSeatHoverHighlight.Ensure(btnObj, false, null, null);
            }
            else
                PewSeatHoverHighlight.Ensure(btnObj, recruit != null, null, null);
        }

        /// <summary>
        /// tip: fix-church-recruit-inspect — church pew menu already paints Panel_Dossier;
        /// only remember selection so Hire/Intel helpers share the same recruit.
        /// SoftPromote Persist untouched.
        /// </summary>
        public void RememberChurchSelection(RecruitInstance recruit)
        {
            if (recruit == null) return;
            selectedRecruit = recruit;
        }

        public void SelectRecruit(RecruitInstance recruit, GameObject btnObj)
        {
            if (recruit == null) return;
            PewChangeExclamationBadge.Acknowledge(recruit);
            selectedRecruit = recruit;
            selectedButtonObj = btnObj;

            if (selectedAvatarImage != null)
            {
                // tip: fix-church-recruit-inspect — host is SelectedAvatar (100×100); never church stage.
                var hostRt = selectedAvatarImage.rectTransform;
                if (hostRt != null)
                {
                    hostRt.anchorMin = hostRt.anchorMax = new Vector2(0f, 0f);
                    hostRt.pivot = new Vector2(0f, 0f);
                    hostRt.sizeDelta = new Vector2(
                        TownsfolkPortraitView.DossierPortraitSize,
                        TownsfolkPortraitView.DossierPortraitSize);
                }
                var portrait = TownsfolkPortraitView.EnsureOn(
                    selectedAvatarImage,
                    selectedAvatarImage.transform);
                if (portrait != null)
                {
                    portrait.ClampToDossierCardSize();
                    portrait.Apply(recruit);
                }
                else
                {
                    selectedAvatarImage.enabled = true;
                    selectedAvatarImage.sprite = recruit.randomAvatar;
                    selectedAvatarImage.color = recruit.randomAvatar != null
                        ? Color.white
                        : TownsfolkVisualApplier.PlaceholderColor(recruit.unitType);
                    selectedAvatarImage.preserveAspect = true;
                }
            }

            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(recruit.unitID)
                : 0;
            if (characterDialogueText != null)
                characterDialogueText.text = GenerateDialogue(recruit, grudge);
            RefreshDossierUI(grudge);
        }

        private string GenerateDialogue(RecruitInstance r, int grudge)
        {
            int writ = MerlinResurrectionManager.Instance != null
                ? MerlinResurrectionManager.Instance.GetGlobalCostDiscount() : 0;
            return r.FormatHireDialogue(grudge, writ);
        }

        public void UnlockIntelTier(int tier)
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Intel"))
                return;
            if (selectedRecruit == null || selectedRecruit.intelTierUnlocked >= tier) return;
            // tip: thief-intel-stop — a scouted unrecruited unit cannot be scouted again.
            if (tier == 1 && ThiefTaxSystem.BlocksRepeatPewScout(
                    selectedRecruit, GameLoopManager.Instance?.recruitedParty))
            {
                if (characterDialogueText != null)
                    characterDialogueText.text =
                        "<color=#FFAA66>Already scouted.</color> An unrecruited scouted unit cannot be scouted again.";
                return;
            }

            int cost = RecruitInstance.IntelCostForTier(tier);
            if (playerGold < cost)
            {
                characterDialogueText.text = "<color=yellow>Not enough gold!</color>";
                return;
            }

            playerGold -= cost;
            var pool = GameLoopManager.Instance?.currentTownPool ?? activeTownPool;
            IntelGossip.ApplyIntelPurchase(selectedRecruit, tier, pool);
            var churchIntel = FindFirstObjectByType<SomersetChurchUI>();
            churchIntel?.HandleIntelAftermath(selectedRecruit, tier);
            if (churchIntel == null)
                ThiefTaxSystem.OnIntelReport(GameLoopManager.Instance, selectedRecruit);
            UpdateHUD();
            RefreshDossierUI(GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                : 0);
        }

        public void AttemptHireSelected()
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Hire"))
                return;

            // Prefer single church path (one click = one hire / one payment).
            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            if (church != null)
            {
                church.HireSelected();
                return;
            }

            if (selectedRecruit == null || GameLoopManager.Instance == null) return;
            if (DraftCapRewards.IsWarbandFull())
            {
                if (characterDialogueText != null)
                    characterDialogueText.text = $"<color=#FFAA66>{DraftCapRewards.FullWarbandMessage()}</color>";
                return;
            }

            var party = GameLoopManager.Instance.recruitedParty;
            if (party == null)
            {
                party = new List<RecruitInstance>();
                GameLoopManager.Instance.recruitedParty = party;
            }
            if (party.Contains(selectedRecruit)
                || (!string.IsNullOrEmpty(selectedRecruit.unitID)
                    && party.Exists(m => m != null && m.unitID == selectedRecruit.unitID)))
            {
                Debug.Log("[DemonKnight] Town hire ignored — already in warband.");
                return;
            }

            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                : 0;
            int discount = MerlinResurrectionManager.Instance != null
                ? MerlinResurrectionManager.Instance.GetGlobalCostDiscount()
                : 0;
            int finalCost = selectedRecruit.GetFinalHireCost(grudge, discount);

            if (playerGold < finalCost)
            {
                if (characterDialogueText != null)
                    characterDialogueText.text = "<color=red>Your purse is too light.</color>";
                return;
            }

            if (!PartySynergyEvaluator.CanJoinParty(selectedRecruit, party, out string refusal))
            {
                if (characterDialogueText != null)
                    characterDialogueText.text = $"<color=red>{refusal}</color>";
                return;
            }

            DraftCapRewards.ClampHireRole(selectedRecruit, party);

            playerGold -= finalCost;
            // tip: scout-sell-battle-pews — hire does not free-unlock intel; track paid gold for Sell.
            selectedRecruit.lastHirePaidGold = finalCost;
            party.Add(selectedRecruit);
            activeTownPool.Remove(selectedRecruit);
            GameLoopManager.Instance.currentTownPool?.Remove(selectedRecruit);
            DemonKnightCompatApi.AutosaveWarband(GameLoopManager.Instance, playerGold);
            if (selectedButtonObj != null) Destroy(selectedButtonObj);
            UpdateHUD();
            ClearBottomDossier();
            if (characterDialogueText != null)
                characterDialogueText.text = "<color=green>Agreed. I will march with your warband.</color>";
        }

        public void TrainSelectedStat(RecruitInstance.TrainStatKind kind)
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Train"))
                return;
            if (selectedRecruit == null) return;
            var loop = GameLoopManager.Instance;
            int wave = loop != null ? loop.CurrentWaveNumber() : 0;
            // tip: scout-sell-battle-pews — cannot Train until scouted.
            if (!selectedRecruit.HasScoutIntel)
            {
                if (characterDialogueText != null)
                    characterDialogueText.text =
                        "<color=#FFAA66>Scout first.</color> Train unlocks after Scout (10g).";
                RefreshDossierUI(GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                    : 0);
                return;
            }
            if (selectedRecruit.HasTrainedThisWave(wave))
            {
                if (characterDialogueText != null)
                    characterDialogueText.text =
                        "<color=#FFAA66>Already trained this wave.</color> One Train per unit per wave.";
                RefreshDossierUI(GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                    : 0);
                return;
            }
            bool useVoucher = loop != null && loop.trainingVouchers > 0;
            int trainCost = selectedRecruit.TrainCostGold;
            if (!useVoucher && playerGold < trainCost) return;
            if (!selectedRecruit.TrainChosenStat(kind, wave, out string bonus))
            {
                if (characterDialogueText != null)
                    characterDialogueText.text = "<color=#FFAA66>Train failed.</color>";
                RefreshDossierUI(GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                    : 0);
                return;
            }
            if (useVoucher)
                loop.trainingVouchers--;
            else
                playerGold -= trainCost;
            UpdateHUD();
            RefreshDossierUI(GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID)
                : 0);
            if (characterDialogueText != null)
            {
                characterDialogueText.text = useVoucher
                    ? $"<color=#00FFFF>Trained {bonus}!</color> (voucher)"
                    : $"<color=#00FFFF>Trained {bonus}!</color>";
            }
        }

        /// <summary>Legacy entry — redirects to chosen-stat Train (HP for Tank, ATK for Ranged).</summary>
        public void TrainSelectedRole(CombatRole role)
        {
            var kind = role == CombatRole.BacklineRanged
                ? RecruitInstance.TrainStatKind.Attack
                : RecruitInstance.TrainStatKind.HP;
            TrainSelectedStat(kind);
        }

        public void MediateSelectedRecruit()
        {
            // tip: pew-bookmark — unit-panel button is Bookmark. Hire rivalry still opens Negotiate.
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Bookmark"))
                return;

            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            if (church != null)
            {
                church.ToggleSelectedBookmark();
                UpdateHUD();
                return;
            }
        }

        public void BuyTavernRound()
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Tavern Round"))
                return;
            int cost = GameLoopManager.TavernRoundCostGold;
            if (playerGold < cost) return;
            // One Round per wave — −10g hire only (no stacked −15 grudge staging).
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.tavernRoundHireDiscountActive)
                return;
            playerGold -= cost;

            if (GameLoopManager.Instance != null)
            {
                GameLoopManager.Instance.tavernRoundHireDiscountActive = true;
                GameLoopManager.Instance.thiefStealFrozenUntilUnscaled =
                    Time.unscaledTime + ThiefTaxSystem.TavernFreezeSeconds;
            }

            UpdateHUD();
            if (characterDialogueText != null)
            {
                characterDialogueText.text =
                    $"<color=yellow>Tavern Round ({cost}g)!</color> All hires −{GameLoopManager.TavernRoundHireDiscount}g this wave. Thief ticks frozen 60s.";
            }
            if (selectedRecruit != null)
            {
                int grudge = GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(selectedRecruit.unitID) : 0;
                RefreshDossierUI(grudge);
            }
        }

        private void RefreshDossierUI(int grudge)
        {
            if (selectedRecruit == null) return;
            int discount = MerlinResurrectionManager.Instance != null
                ? MerlinResurrectionManager.Instance.GetGlobalCostDiscount()
                : 0;

            if (dossierStatsText != null)
            {
                // tip: unit-info-buttons-restore — shared unit info keeps the detailed labeled lines, including Scout and hire costs.
                dossierStatsText.text = selectedRecruit.FormatUniformChurchUnitInfo(grudge, discount, false);
                dossierStatsText.textWrappingMode = TextWrappingModes.Normal;
                dossierStatsText.overflowMode = TextOverflowModes.Overflow;
            }
            if (hireButtonText != null)
            {
                int cost = selectedRecruit.GetFinalHireCost(grudge, discount);
                hireButtonText.text = $"Recruit {cost}g ({playerGold}g)";
            }

            if (tier1RevealButton != null)
            {
                bool scoutAgainBlocked = ThiefTaxSystem.BlocksRepeatPewScout(
                    selectedRecruit, GameLoopManager.Instance?.recruitedParty);
                tier1RevealButton.interactable = selectedRecruit.intelTierUnlocked < 1 && !scoutAgainBlocked;
                SetButtonLabel(tier1RevealButton,
                    selectedRecruit.intelTierUnlocked >= 1
                        ? "Scout done"
                        : $"Scout ({RecruitInstance.IntelTier1Cost}g)");
            }
            if (tier2RevealButton != null)
            {
                tier2RevealButton.interactable = selectedRecruit.intelTierUnlocked < 2;
                SetButtonLabel(tier2RevealButton,
                    selectedRecruit.intelTierUnlocked >= 2
                        ? "Investigate done"
                        : $"Investigate ({RecruitInstance.IntelTier2Cost}g)");
            }
            if (tier3RevealButton != null)
            {
                tier3RevealButton.interactable = selectedRecruit.intelTierUnlocked < 3;
                SetButtonLabel(tier3RevealButton,
                    selectedRecruit.intelTierUnlocked >= 3
                        ? "Full Report done"
                        : $"Full Report ({RecruitInstance.IntelTier3Cost}g)");
            }
            if (hireRecruitButton != null) hireRecruitButton.interactable = true;
            int wave = GameLoopManager.Instance != null
                ? GameLoopManager.Instance.CurrentWaveNumber()
                : 0;
            bool alreadyTrained = selectedRecruit.HasTrainedThisWave(wave);
            var loopTrain = GameLoopManager.Instance;
            bool scouted = selectedRecruit.HasScoutIntel;
            int trainCostLive = selectedRecruit.TrainCostGold;
            bool canTrainPay = scouted
                               && !alreadyTrained
                               && (playerGold >= trainCostLive
                                   || (loopTrain != null && loopTrain.trainingVouchers > 0));
            string trainLbl(string stat) => !scouted
                ? $"{stat} (Scout)"
                : alreadyTrained
                ? $"{stat} ✓"
                : $"{stat} {trainCostLive}g";
            if (trainTankButton != null)
            {
                trainTankButton.interactable = canTrainPay;
                SetButtonLabel(trainTankButton, trainLbl("HP"));
            }
            if (trainRangedButton != null)
            {
                trainRangedButton.interactable = canTrainPay;
                SetButtonLabel(trainRangedButton, trainLbl("ATK"));
            }
            if (trainSpeedButton != null)
            {
                trainSpeedButton.interactable = canTrainPay;
                SetButtonLabel(trainSpeedButton, trainLbl("SPD"));
            }
            // tip: pew-bookmark — unit-panel Negotiate becomes Bookmark.
            if (mediateRivalryButton != null)
            {
                bool show = selectedRecruit != null;
                mediateRivalryButton.gameObject.SetActive(show);
                if (show)
                {
                    mediateRivalryButton.interactable = true;
                    var medLbl = mediateRivalryButton.GetComponentInChildren<TextMeshProUGUI>();
                    if (medLbl != null)
                        medLbl.text = selectedRecruit.isBookmarked ? "Bookmarked" : "Bookmark";
                }
            }
        }

        private void ClearBottomDossier()
        {
            selectedRecruit = null;
            if (selectedAvatarImage != null) selectedAvatarImage.enabled = false;
            if (dossierStatsText != null)
                dossierStatsText.text = "Select a citizen on the right to inspect, train, mediate, or recruit.";
            if (hireButtonText != null) hireButtonText.text = "Recruit";

            if (tier1RevealButton != null) tier1RevealButton.interactable = false;
            if (tier2RevealButton != null) tier2RevealButton.interactable = false;
            if (tier3RevealButton != null) tier3RevealButton.interactable = false;
            if (hireRecruitButton != null) hireRecruitButton.interactable = false;
            if (trainTankButton != null) trainTankButton.interactable = false;
            if (trainRangedButton != null) trainRangedButton.interactable = false;
            if (trainSpeedButton != null) trainSpeedButton.interactable = false;
            if (mediateRivalryButton != null)
            {
                mediateRivalryButton.interactable = false;
                mediateRivalryButton.gameObject.SetActive(false);
            }
        }

        /// <summary>Church HireSelected reads selection when pew click landed here first.</summary>
        public RecruitInstance PeekSelectedRecruit() => selectedRecruit;

        /// <summary>Church completed a hire — drop town-side selection / pool ref.</summary>
        public void NotifyHiredFromChurch(RecruitInstance hired)
        {
            if (hired != null)
                activeTownPool.Remove(hired);
            if (selectedRecruit == hired || (hired != null && selectedRecruit != null
                                             && selectedRecruit.unitID == hired.unitID))
                ClearBottomDossier();
            UpdateHUD();
        }

        private void SetupButtons()
        {
            // Prefer church RewireMarchButton (clears persistent Inspector listeners).
            var church = FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            if (church != null)
                DemonKnightCompatApi.ChurchRewireMarch(church);
            else if (goToWarButton != null)
            {
                goToWarButton.onClick = new Button.ButtonClickedEvent();
                goToWarButton.onClick.AddListener(() =>
                    DemonKnightCompatApi.ResolveLoop()?.StartBattlePhase());
            }

            // Church owns dossier Hire/Train/Mediate/Intel/Tavern — avoid double-fire (2× gold).
            if (church != null)
            {
                DemonKnightCompatApi.ChurchRewireDossierActions(church);
                // Dice still owned here when no church wire; church hides panels.
            }
            else
            {
                tier1RevealButton?.onClick.AddListener(() => UnlockIntelTier(1));
                tier2RevealButton?.onClick.AddListener(() => UnlockIntelTier(2));
                tier3RevealButton?.onClick.AddListener(() => UnlockIntelTier(3));
                hireRecruitButton?.onClick.AddListener(AttemptHireSelected);
                trainTankButton?.onClick.AddListener(() =>
                    TrainSelectedStat(RecruitInstance.TrainStatKind.HP));
                trainRangedButton?.onClick.AddListener(() =>
                    TrainSelectedStat(RecruitInstance.TrainStatKind.Attack));
                trainSpeedButton?.onClick.AddListener(() =>
                    TrainSelectedStat(RecruitInstance.TrainStatKind.Speed));
                mediateRivalryButton?.onClick.AddListener(MediateSelectedRecruit);
                tavernRoundButton?.onClick.AddListener(BuyTavernRound);
            }

            if (startDiceButton != null)
            {
                startDiceButton.onClick = new Button.ButtonClickedEvent();
                startDiceButton.onClick.AddListener(OnStartDiceClicked);
            }
            if (rollDiceButton != null)
            {
                rollDiceButton.onClick = new Button.ButtonClickedEvent();
                rollDiceButton.onClick.AddListener(OnRollDiceClicked);
            }
            if (cashOutButton != null)
            {
                cashOutButton.onClick = new Button.ButtonClickedEvent();
                cashOutButton.onClick.AddListener(OnCashOutOrCursedWagerClicked);
            }
            EnsureDiceBetButtons();
            if (betDownButton != null)
            {
                betDownButton.onClick = new Button.ButtonClickedEvent();
                betDownButton.onClick.AddListener(() => AdjustDiceBet(-1));
            }
            if (betUpButton != null)
            {
                betUpButton.onClick = new Button.ButtonClickedEvent();
                betUpButton.onClick.AddListener(() => AdjustDiceBet(+1));
            }
            if (startDiceButton != null || rollDiceButton != null)
                runtimeDiceWired = true;

            if (diceGame != null)
            {
                diceGame.RebuildBetSteps();
                diceGame.OnRollSuccess.AddListener((roll, pot) =>
                {
                    int gambler = SomersetRunes.GetRank(BankRuneID.Gambler);
                    string extra = (gambler >= 2 && roll == 6)
                        ? " <color=#B8E986>Gambler: ×2 on 6!</color>"
                        : "";
                    UpdateDiceUI($"Rolled {roll}! Pot: {pot}g{extra}");
                });
                // tip: dice-three-strike-bets — bust counts toward per-wave three-strike lock.
                diceGame.OnBust.AddListener(OnDiceBustUi);
            }
            RefreshDiceButtonLabels();
        }

        void OnDiceBustUi()
        {
            var dm = DiceManager.Ensure();
            if (dm.IsAnteGamblingLocked)
            {
                UpdateDiceUI(
                    "<color=red>ROLLED A 1! BUST!</color> "
                    + "<color=#FF8866>Three strikes — gambling locked this wave.</color>");
            }
            else
            {
                UpdateDiceUI(
                    $"<color=red>ROLLED A 1! BUST!</color> "
                    + $"Strikes {dm.anteBustsThisWave}/{DiceManager.MaxAnteBustsPerWave} this wave.");
            }
        }

        void AdjustDiceBet(int direction)
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Dice"))
                return;
            if (diceGame == null) return;
            if (diceGame.isPlaying) return;
            if (DiceManager.Ensure().IsAnteGamblingLocked)
            {
                UpdateDiceUI("Gambling locked this wave (3 strikes).");
                RefreshDiceButtonLabels();
                return;
            }
            diceGame.CycleBet(direction);
            int ante = diceGame.CurrentAnteGold();
            UpdateDiceUI($"Ante set to {ante}g. Start subtracts {ante}g once.");
            RefreshDiceButtonLabels();
        }

        /// <summary>Create Bet− / Bet+ under the dice panel when scene refs are missing.</summary>
        void EnsureDiceBetButtons()
        {
            if (diceGame == null)
            {
                diceGame = FindFirstObjectByType<TavernDiceMinigame>()
                           ?? gameObject.AddComponent<TavernDiceMinigame>();
            }
            diceGame.RebuildBetSteps();

            Transform panel = null;
            if (startDiceButton != null) panel = startDiceButton.transform.parent;
            else if (rollDiceButton != null) panel = rollDiceButton.transform.parent;
            else if (cashOutButton != null) panel = cashOutButton.transform.parent;
            if (panel == null) return;

            if (betDownButton == null)
            {
                var existing = panel.Find("BetDown");
                if (existing != null) betDownButton = existing.GetComponent<Button>();
            }
            if (betUpButton == null)
            {
                var existing = panel.Find("BetUp");
                if (existing != null) betUpButton = existing.GetComponent<Button>();
            }

            if (betDownButton == null)
                betDownButton = CreateRuntimeDiceChromeButton(panel, "BetDown", "Bet −", new Vector2(-110f, -160f));
            if (betUpButton == null)
                betUpButton = CreateRuntimeDiceChromeButton(panel, "BetUp", "Bet +", new Vector2(110f, -160f));
        }

        static Button CreateRuntimeDiceChromeButton(Transform parent, string name, string label, Vector2 anchoredPos)
        {
            var existing = parent.Find(name);
            if (existing != null)
            {
                var b = existing.GetComponent<Button>();
                if (b != null) return b;
            }

            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(120f, 36f);
            rt.anchoredPosition = anchoredPos;
            var img = go.GetComponent<Image>();
            img.color = new Color(0.28f, 0.20f, 0.12f, 0.95f);
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(go.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            textRt.anchorMin = Vector2.zero;
            textRt.anchorMax = Vector2.one;
            textRt.offsetMin = Vector2.zero;
            textRt.offsetMax = Vector2.zero;
            var tmp = textGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 16;
            tmp.color = Color.white;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            return btn;
        }

        void OnStartDiceClicked()
        {
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Dice"))
                return;

            var dm = DiceManager.Ensure();
            // Phase 5: spend free stakes roll first when available.
            if (dm.freeRollsRemaining > 0)
            {
                if (dm.TryFreeRoll(cursedWager: false, out string msg))
                    UpdateDiceUI(msg);
                else
                    UpdateDiceUI(dm.lastResultMessage);
                UpdateHUD();
                RefreshDiceButtonLabels();
                return;
            }

            if (diceGame == null) return;
            if (DiceManager.Ensure().IsAnteGamblingLocked)
            {
                UpdateDiceUI("Three strikes — dice gambling locked this wave.");
                RefreshDiceButtonLabels();
                return;
            }
            if (!diceGame.isPlaying)
            {
                int ante = diceGame.CurrentAnteGold();
                int before = playerGold;
                diceGame.StartGame(ref playerGold);
                UpdateHUD();
                if (diceGame.isPlaying)
                    UpdateDiceUI($"Ante {diceGame.lastAntePaid}g paid. Gold {before}g → {playerGold}g. Roll or Cash Out.");
                else
                    UpdateDiceUI($"Need {ante}g to ante up.");
                RefreshDiceButtonLabels();
                return;
            }
            UpdateHUD();
            UpdateDiceUI("Gambling on — Roll or Cash Out.");
            RefreshDiceButtonLabels();
        }

        void OnRollDiceClicked()
        {
            // tip: pause-dice-mediate-warband-priests — Roll must start/enable ante gambling when idle.
            if (GameLoopManager.Instance != null
                && GameLoopManager.Instance.TryBlockPausedTownAction("Dice"))
                return;

            if (diceGame == null)
            {
                diceGame = FindFirstObjectByType<TavernDiceMinigame>()
                           ?? gameObject.AddComponent<TavernDiceMinigame>();
            }

            var dmRoll = DiceManager.Ensure();
            if (!diceGame.isPlaying && dmRoll.freeRollsRemaining > 0)
            {
                if (dmRoll.TryFreeRoll(cursedWager: false, out string freeMsg))
                    UpdateDiceUI(freeMsg);
                else
                    UpdateDiceUI(dmRoll.lastResultMessage);
                UpdateHUD();
                RefreshDiceButtonLabels();
                return;
            }

            if (!diceGame.isPlaying)
            {
                // tip: dice-three-strike-bets — lock ante start after 3 busts this wave.
                if (DiceManager.Ensure().IsAnteGamblingLocked)
                {
                    UpdateDiceUI("Three strikes — dice gambling locked this wave.");
                    RefreshDiceButtonLabels();
                    return;
                }
                // Free stakes is Start's job; Roll always ante-starts the gambling loop.
                int ante = diceGame.CurrentAnteGold();
                if (playerGold < ante)
                {
                    UpdateDiceUI($"Need {ante}g to ante up.");
                    return;
                }
                int before = playerGold;
                diceGame.StartGame(ref playerGold);
                UpdateHUD();
                if (!diceGame.isPlaying)
                {
                    UpdateDiceUI("Could not start gambling.");
                    return;
                }
                UpdateDiceUI($"Ante {diceGame.lastAntePaid}g paid. Gold {before}g → {playerGold}g. Rolling…");
            }

            if (diceGame.isPlaying)
                diceGame.RollDie();
            RefreshDiceButtonLabels();
        }

        void OnCashOutOrCursedWagerClicked()
        {
            var dm = DiceManager.Ensure();
            // Cursed Dice relic: wager +1 staged grudge for guaranteed Jackpot on free roll.
            if (dm.freeRollsRemaining > 0 && dm.HasCursedDiceRelic
                && (diceGame == null || !diceGame.isPlaying))
            {
                if (dm.TryFreeRoll(cursedWager: true, out string msg))
                    UpdateDiceUI(msg);
                else
                    UpdateDiceUI(dm.lastResultMessage);
                UpdateHUD();
                RefreshDiceButtonLabels();
                return;
            }

            if (diceGame == null || !diceGame.isPlaying) return;
            int gambler = SomersetRunes.GetRank(BankRuneID.Gambler);
            diceGame.CashOut(ref playerGold);
            UpdateHUD();
            UpdateDiceUI(gambler >= 3
                ? "Cashed out! <color=#B8E986>Gambler R3: +15s town</color>"
                : "Cashed out!");
            RefreshDiceButtonLabels();
        }

        private void UpdateDiceUI(string msg)
        {
            if (diceResultText != null) diceResultText.text = msg;
            RefreshDiceButtonLabels();
        }

        void RefreshDiceButtonLabels()
        {
            var dm = DiceManager.Ensure();
            bool antePlaying = diceGame != null && diceGame.isPlaying;
            bool anteLocked = dm.IsAnteGamblingLocked;
            if (diceGame != null) diceGame.RebuildBetSteps();

            if (currentPotText != null)
            {
                string strikes = anteLocked
                    ? "LOCKED (3 strikes)"
                    : $"Strikes {dm.anteBustsThisWave}/{DiceManager.MaxAnteBustsPerWave}";
                if (dm.freeRollsRemaining > 0 && !antePlaying)
                    currentPotText.text = dm.giftJackpotSpinsRemaining > 0
                        ? $"Free Jackpot Spin: {dm.giftJackpotSpinsRemaining} · {strikes}"
                        : $"Free roll: {dm.freeRollsRemaining} · {strikes}";
                else
                    currentPotText.text =
                        $"Pot: {(diceGame != null ? diceGame.currentPot : 0)}g · Ante {diceGame?.entryFee ?? 5}g · {strikes}";
            }

            string startLabel;
            bool startInteractable;
            if (dm.freeRollsRemaining > 0 && !antePlaying)
            {
                startInteractable = true;
                startLabel = dm.giftJackpotSpinsRemaining > 0
                    ? $"Free Jackpot Spin ({dm.giftJackpotSpinsRemaining})"
                    : "Free Stakes Roll";
            }
            else
            {
                startInteractable = !anteLocked && !antePlaying
                    && diceGame != null && playerGold >= diceGame.entryFee;
                startLabel = anteLocked
                    ? "Locked (3 strikes)"
                    : (diceGame != null ? $"Start ({diceGame.entryFee}g)" : "Start");
            }
            if (startDiceButton != null)
            {
                startDiceButton.interactable = startInteractable;
                SetButtonLabel(startDiceButton, startLabel);
            }
            PaintNamedDiceButtons("StartDice", startLabel, startInteractable);

            // tip: pause-dice-mediate-warband-priests — Roll stays clickable to start gambling.
            if (rollDiceButton != null)
            {
                bool giftSpin = dm.giftJackpotSpinsRemaining > 0 && !antePlaying;
                bool anyFree = dm.freeRollsRemaining > 0 && !antePlaying;
                rollDiceButton.interactable = antePlaying
                    || giftSpin || anyFree
                    || (!anteLocked && diceGame != null && playerGold >= diceGame.entryFee);
                if (giftSpin)
                    SetButtonLabel(rollDiceButton, $"Free Jackpot Spin ({dm.giftJackpotSpinsRemaining})");
                else if (anyFree)
                    SetButtonLabel(rollDiceButton, "Free Stakes Roll");
                else if (anteLocked && !antePlaying)
                    SetButtonLabel(rollDiceButton, "Locked");
                else if (!antePlaying)
                    SetButtonLabel(rollDiceButton, "Roll (start)");
                else
                    SetButtonLabel(rollDiceButton, "Roll");
            }

            if (cashOutButton != null)
            {
                bool cursedFree = dm.freeRollsRemaining > 0 && dm.HasCursedDiceRelic && !antePlaying;
                if (cursedFree)
                {
                    cashOutButton.interactable = true;
                    SetButtonLabel(cashOutButton, "Cursed Jackpot (+1 grudge)");
                }
                else
                {
                    cashOutButton.interactable = antePlaying && diceGame != null && diceGame.currentPot > 0;
                    SetButtonLabel(cashOutButton, "Cash Out");
                }
            }

            bool canAdjustBet = !antePlaying && !anteLocked;
            if (betDownButton != null)
            {
                betDownButton.interactable = canAdjustBet;
                SetButtonLabel(betDownButton, "Bet −");
            }
            string betUpLabel = diceGame != null ? $"Bet + ({diceGame.entryFee}g)" : "Bet +";
            if (betUpButton != null)
            {
                betUpButton.interactable = canAdjustBet;
                SetButtonLabel(betUpButton, betUpLabel);
            }
            PaintNamedDiceButtons("BetDown", "Bet −", canAdjustBet);
            PaintNamedDiceButtons("BetUp", betUpLabel, canAdjustBet);
        }

        /// <summary>
        /// tip: church-alliances-dice — keep every visible Start/Bet label on the same ante
        /// the next Start charge will subtract.
        /// </summary>
        void PaintNamedDiceButtons(string childName, string label, bool interactable)
        {
            Transform panel = null;
            if (startDiceButton != null) panel = startDiceButton.transform.parent;
            else if (betUpButton != null) panel = betUpButton.transform.parent;
            else if (rollDiceButton != null) panel = rollDiceButton.transform.parent;
            if (panel == null) return;
            for (int i = 0; i < panel.childCount; i++)
            {
                var t = panel.GetChild(i);
                if (t == null || t.name != childName || !t.gameObject.activeSelf) continue;
                var btn = t.GetComponent<Button>();
                if (btn == null) continue;
                btn.interactable = interactable;
                SetButtonLabel(btn, label);
            }
        }

        private static void SetButtonLabel(Button button, string label)
        {
            if (button == null) return;
            var tmp = button.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp != null) tmp.text = label;
        }

        public void UpdateHUD()
        {
            if (goldText != null) goldText.text = $"Royal Gold: {playerGold}g";
            int count = GameLoopManager.Instance != null
                ? GameLoopManager.Instance.recruitedParty.Count
                : 0;
            if (partyCountText != null)
            {
                partyCountText.text = DraftCapRewards.HudLabel();
                partyCountText.color = DraftCapRewards.HudColor();
            }
            RefreshDiceButtonLabels();
            if (tavernRoundButton != null)
            {
                bool active = GameLoopManager.Instance != null
                              && GameLoopManager.Instance.tavernRoundHireDiscountActive;
                tavernRoundButton.interactable = !active
                    && playerGold >= GameLoopManager.TavernRoundCostGold;
                var lbl = tavernRoundButton.GetComponentInChildren<TextMeshProUGUI>();
                if (lbl != null)
                {
                    lbl.text = active
                        ? $"Round (−{GameLoopManager.TavernRoundHireDiscount}g hire ✓)"
                        : $"Buy Round ({GameLoopManager.TavernRoundCostGold}g)";
                }
            }

            var churchHud = FindFirstObjectByType<SomersetChurchUI>();
            DemonKnightCompatApi.UpdateWarbandHudLabel(churchHud);
            churchHud?.RefreshHUD();
            FindFirstObjectByType<LegendCodexUI>()?.RefreshCodexList();
        }
    }
}
