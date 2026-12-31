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
// tip: new-game-profile — New Game requires a named profile before the church run; SoftPromote Persist untouched.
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
// tip: bribe-plus-2g — Pay Bribe charges discounted BribeFee plus 2g; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: no-gold-on-wipe — wave loss or warband wipe pays no wave gold; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: clean-orange-highlight — cleaner dear-friend orange sprite rim; SoftPromote Persist untouched.
// tip: church-alliances-dice — church alliances, thief flash, Negotiate copy, dice antes; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: legends-panel — church HUD Legends opens the panel; pews stay put. SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: hud-purse-legends — church HUD keeps Royal Gold and Legends; pews stay put. SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: hud-horizontal — church HUD bar stays readable; pews stay put. SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sprite-hug-highlight — rivalry/friend marks hug the body sprite; SoftPromote Persist untouched.
// tip: march-sprite-highlight — March creates AutoBattlerEngine when the scene is missing it; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: church-select-dock — star redraw keeps existing pews; LMB select / RMB deselect; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: church-hud-dock — Horde timer + wave on HUD; runtime dice panel; unit info dock; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — FormatVictoryGoldLedgerHeader for the gold scroll panel; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: hearts-inline-lists — victory ♥ in name rows (header-only Format*ColumnHeader); SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: favorite-heart-land — FavoriteHeartBadge compiles from GameDataTypes + HardRestore; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: battle-alt-turns — living good and evil alternate one unit at a time; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: victory-hearts — victory layout split + favorite hearts; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: negotiate-stakes — taller dossier + Negotiate rivalry stakes copy; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — church pews share the Tab 8 playlist; TryBlockPausedTownAction retained; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — HUD awards count, stacked dice awards, TryBlockPausedTownAction retained; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: architect-cs0104-land — keyboard-selector Sync still requires fix-characterdatabase-cs0246 or tab6-battle-combat-legend; SoftPromote Persist untouched.
// tip: fix-characterdatabase-cs0246 — kept so a stale keyboard-selector Sync accepts this GameLoop; SoftPromote Persist untouched.
// tip: tab6-battle-combat-legend — kept so a stale keyboard-selector Sync accepts this GameLoop; SoftPromote Persist untouched.
// tip: overhaul-autobattler-cs0246 — Force Sync lands GameLoopManager with AutoBattlerEngine; SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — 240g, tick thieves, early-start, victory ledger; SoftPromote Persist untouched.
// tip: keyboard-selector — WASD/arrows pew/unit selector; SoftPromote Persist untouched.
// tip: warband-intel-thief — warband gates match church + Full Report THIEF; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: rivalry-highlight — GameLoop companion; Mediate still suspends live rivalries this wave; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: upgrade-hud — HUD awards count, stacked dice awards, TryBlockPausedTownAction retained; SoftPromote Persist untouched.
// tip: battle-attack-leap — GameLoop companion for attack leaps; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: battle-dice-turns — GameLoop companion for sequential dice battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: victory-hearts — favorite hearts persist on RecruitInstance; SoftPromote Persist untouched.
// tip: victory-leaderboard — top-units board ranked by survival, stars, then HP/ATK/SPD; SoftPromote Persist untouched.
// tip: victory-panel-spacing — spaced Deaths / Survivors / Morale columns; SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
// tip: investigate-potential-band — Investigate=traits+Potential band; Full Report=exact Full Potential; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — companion tip bump; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
// tip: row-attack-defense — King's Draft joins the warband past the old 6-deploy cap; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

namespace ArthurianAutobattler
{
    /// <summary>tip: battle-bg-fullscreen — battle BG cover fullscreen; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: fix-stars-bleed-panels — pew ★ under modals; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: tab6-battle-token-lock — lock battle tokens to Tab 6 (no lib Idle cycle); SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: stable-tab6-battle-sprites — Tab 6 battle class sprites static per class; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: pew-return-stars-night — wave→town survivors reappear on pews with ★ for Train/Mediate/Scout; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: timer-auto-march-countdown — Horde timer 0 → 10s auto-march (no Hold); SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: trait-rivalry-renames — Volunteer/Crusader + Mediate rivalry pairs; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: survive-wave-gold — wave survivors +20g each (was +10); SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: dice-three-strike-bets — 3 busts lock ante per wave; bet steps 5/20/50g; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: investigate-potential-band — Investigate=traits+Potential band; Full Report=exact Full Potential; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: intel-unlock-stat-gates — Scout=HP/ATK; Investigate=traits; Full Report=potential; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: full-report-traits-gate — prior Full Report traits gate; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: train-live-refresh — Train purchase live-refreshes ATK/HP/SPD display companion; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: warband-intel-thief — warband gates match church + Full Report THIEF; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: warband-panel-intel-gate — warband panel Scout gate companion; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: warband-pew-persist — survivors carry hired; pew pool persists; end on win or can't purchase; SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: battle-class-sprite-slots — Tab 6 battle class sprites (not church pew); SoftPromote Persist untouched. TryBlockPausedTownAction retained.</summary>
    /// <summary>tip: fix-manual-facing-buttons — Flip Good / Flip Evil companion; SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-separate-good-evil-facing — independent good/evil facing companion; SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-battleground-good-faces-east — good faces east companion; SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-tmp-menu-glyph — HUD Menu Esc ASCII companion; SoftPromote Persist untouched.</summary>
    /// <summary>tip: restore-tryblock-paused-town-action — TryBlockPausedTownAction public API (CS1061 restore); SoftPromote Persist untouched.</summary>
    /// <summary>tip: battleground-architect-bg-slot — companion tip mark for TipLadder; SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-tryblock-paused-town-action — TryBlockPausedTownAction public API (CS1061); SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-gameloop-exception-cs0246 — System.Exception CS0246; SoftPromote Persist untouched.</summary>
    /// <summary>tip: fix-architect-48-seat-preview — Force Sync AtomicCritical tip marker (HardWrite/Escape coherent).</summary>
    // tip: battleground-yellow-boxes — SoftPromote Persist companion (yellow SoftQuad candle boxes gated off).
    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
    // tip: fix-error-pause-lognoise — demote Play Mode milestone logs (Console Error Pause was freezing Editor).
    public class GameLoopManager : MonoBehaviour
    {
        public static GameLoopManager Instance;

#if UNITY_EDITOR
        /// <summary>
        /// tip: mainmenuui-full-host — FULL host ~99685 B; SoftPromote Persist untouched.
    // tip: full-script-tree-sync — FULL GameLoop (Mediate/Tavern/wave/GetWaveBoss) + StageParallax NESTED here (not separate file); SoftPromote Persist untouched.
        /// tip: fix-tipescape-sync-pair — Sync+TipEscape pair companion; SoftPromote Persist untouched.
        /// tip: fix-tipescape-chardbpath-cs0128 — TipEscape CS0128 companion; SoftPromote Persist untouched.
        /// tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
        /// tip: enter-church-pool-stage — TipLadder pool+church hosts; ultra-minimal pew fill + non-blue camera; SoftPromote Persist untouched.
        /// tip: arthurian-menu-recovery — FULL GameLoop EnsureExists + StageParallax embed; SoftPromote Persist untouched.
        /// tip: fix-enter-church-full-hosts — EnsureExists DontDestroyOnLoad when scene missing GameLoop; SoftPromote Persist untouched.
        /// tip: fix-townrng-object-ambiguity — TownRNG UnityEngine.Object CS0104; SoftPromote Persist untouched.
        /// tip: fix-church-recruit-inspect — SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — bare Exception → System.Exception (CS0246); SoftPromote Persist untouched.
        /// tip: fix-church-backdrop-seats — HUD_Bar + church backdrop/seat fallbacks companion; SoftPromote Persist untouched.
        /// tip: fix-church-missing-scripts — EnsureChurchStageRoots + StageParallax/PewSeatHover thin MonoScripts; SoftPromote Persist untouched.
        /// tip: fix-church-blue-chardb — TownRNG EnsureExists + empty pool belt; church BG after Enter Church; SoftPromote Persist untouched.
        /// tip: fix-enter-church-silent-boot — step logs InitializeFreshCampaign/BeginTownNight/StartTownPhase; SoftPromote Persist untouched.
        /// tip: fix-enter-church-trace-force — StartTownPhase/ShowMenu trace; SoftPromote Persist untouched.
        /// tip: fix-enter-church-menu-loop — parchment Enter Church StageParallax soft-fail companion.
        /// tip: fix-enter-church-menu-loop — fresh New Game never Merlin priced-out abandon → ShowMenu; SoftPromote Persist untouched.
        /// tip: force-church-enter-hardwrite — TipEscape TipLadder / Quiet Remap sync companion; SoftPromote Persist untouched.
        /// tip: force-sync-tip-latch — TipLadder companion; SoftPromote Persist untouched.
        /// tip: fix-church-enter-remap-reload — domain-reload Quiet Remap companion; SoftPromote Persist untouched.
        /// tip: fix-church-stagelayout-remap — Quiet Remap WaitGate companion; SoftPromote Persist untouched.
        /// tip: force-ensure-waitgate-quiet — DA-59 OnLoad DELETE DISABLED permanently.
        /// Prior OnLoad deleted thin `public partial class` Profile MonoScripts every domain reload
        /// (force-profile-monoscript-remap / force-strip-hosts-once) → Refresh → TipEscape/HardWrite restored them → compile forever.
        /// SoftPromote Persist untouched. Menu Force Sync only. Body stays empty forever.
        /// </summary>
        [UnityEditor.InitializeOnLoadMethod]
        static void DkDeleteDuplicatePhase25Standalones()
        {
            // Intentionally empty — tip arthurian-menu-recovery (permanent DA-59 OnLoad DELETE DISABLED).
            // Keep method + attribute so stale compiled hosts still bind; body must never write/delete .cs/.meta.
            // NEVER File.Delete / AssetDatabase.Refresh from InitializeOnLoad.
            Debug.Log(
                "[DemonKnight] DA-59 OnLoad DELETE DISABLED (tip arthurian-menu-recovery). "
                + "Use Force Sync / Tip Escape / Menu-less Tip Recovery / Diagnose only.");
        }
#endif

        /// <summary>
        /// tip: horde-timer-5min — exact Horde Arrives countdown every night/wave (5:00).
        /// </summary>
        public const float HordeArrivalSeconds = 300f;

        [Header("Timer Settings")]
        [Tooltip("Town recruitment countdown before Horde Arrives. Fixed at exactly 5:00 (300s) every night.")]
        [Range(180f, 600f)]
        public float townTimeLimit = HordeArrivalSeconds;
        private float currentTimer;
        public bool isTimerRunning = false;
        public bool disableTownTimer = false;
        public float townSecondsSpentThisPhase;

        [Header("Scene References")]
        public TownRNGGenerator rngGenerator;
        public TownSplitUIController townUI;
        /// <summary>
        /// Prefer SomersetChurchUI (has UpdateWarbandHudLabel / FlashMarchBlocked).
        /// ChurchStageUIController is only a thin subclass alias — do not call those APIs
        /// through a compile-time ChurchStageUIController when Downloads has a fat stub.
        /// </summary>
        public SomersetChurchUI churchUI;
        public AutoBattlerEngine battleEngine;
        public GameObject townCanvasObj;
        public GameObject battlefieldArenaObj;

        [Header("Active Run Roster")]
        public List<RecruitInstance> recruitedParty = new List<RecruitInstance>();
        public List<RecruitInstance> currentTownPool = new List<RecruitInstance>();
        public GamePhase currentPhase;

        /// <summary>tip: draft-cap-rewards — run draft cap (starts 10, max 48). Reset on New Game.</summary>
        public int unlockedDraftCap = DraftCapRewards.StartingDraftCap;
        public int maxTotalDraftPool = DraftCapRewards.MaxDraftPool;
        public int bonusFrontlineSlots;
        public int freeDiceRollsRemaining;
        public bool nextWaveRecruitDiscountActive;
        public bool nextWavePeaceTreatyActive;
        /// <summary>Live Peace Treaty window covering the town phase and the following wave.</summary>
        public bool peaceTreatyLive;
        public int nextWaveBonusTownSeconds;
        public bool nextWaveHarderHordeActive;
        public int bountyTargetSeatIndex = -1;
        public string bountyTargetUnitId = "";
        public bool nextWaveFrontlineShieldActive;
        public bool victoryRewardPicked;
        /// <summary>tip: warband-hp-persist — Heal a Selected Unit waits for a living warband pick.</summary>
        public bool pendingVictoryHealPick;
        public int offeredVictoryReward0 = -1;
        public int offeredVictoryReward1 = -1;
        public int offeredVictoryReward2 = -1;

        public const int BaseFrontlineSize = DraftCapRewards.BaseFrontlineSize;
        public int EffectiveFrontlineSize => BaseFrontlineSize + Mathf.Max(0, bonusFrontlineSlots);

        [Header("Timeline")]
        [Tooltip("Which night of the endless Merlin timeline the player is on.")]
        public int currentNight = 1;

        /// <summary>tip: church-panels-fear-price — won waves this run. Friend hire discount starts after the first win.</summary>
        public int wavesWonThisRun;
        /// <summary>tip: hardcore-profile-story — gold actually awarded this run (not starting 240g).</summary>
        public int goldEarnedThisRun;
        /// <summary>tip: warband-gallery-grades — run combat and thievery tallies for the wave-10 grade.</summary>
        public int runAttackCount;
        public int runDefendCount;
        public int runMissCount;
        public int runKillCount;
        public int runThiefGoldStolen;

        /// <summary>
        /// Set true when a March/AutoBattle wave starts. Cleared only after
        /// <see cref="EnsureDisbandedAfterWave"/> runs. Lets StartTownPhase / perk
        /// return paths force a disband even if a stale AutoBattlerEngine skipped it.
        /// Per-WAVE (every AutoBattle), not only full-run Merlin wipe.
        /// </summary>
        public bool mustDisbandPartyAfterCurrentWave;

        /// <summary>Last wave outcome for hire pricing on disband (true=win discount, false=loss penalty).</summary>
        public bool? lastWaveWon;

        /// <summary>
        /// tip: negotiate-bribe — retired global Mediate wave suspend. Kept for save/compile compat;
        /// always treated as false. Use per-unit <see cref="RecruitInstance.isBribedThisWave"/>.
        /// </summary>
        public bool rivalriesSuspendedThisWave;

        /// <summary>
        /// Buy Tavern Round (30g) → −10g hire for every recruit until this wave ends.
        /// Cleared on <see cref="EnsureDisbandedAfterWave"/> / new night.
        /// </summary>
        public bool tavernRoundHireDiscountActive;

        /// <summary>Legacy Mediate constant (retired). Negotiate uses tier BribeFee instead.</summary>
        public const int MediateCostGold = 40;
        public const int EarlyStartBonusGold = 15;
        public const float EarlyStartRemainSeconds = 60f;
        public const float LegendHireLockSeconds = 30f;
        public const int SafeParishBonusGold = 25;
        public const int FlawlessWaveBonusGold = 50;
        public const int UnderdogBonusPerSlotGold = 15;
        public const int SurvivorStarBonusGold = 10;
        public const int KingsDraftSalvageGold = 60;

        /// <summary>
        /// tip: pause-dice-mediate-warband-priests — Esc/Menu pause freezes Horde timer and blocks
        /// town moves/purchases until the player returns to church.
        /// </summary>
        public bool IsGameplayPaused
        {
            get
            {
                var menu = MainMenuUI.Instance;
                if (menu != null && menu.IsMenuOpen) return true;
                return churchIntroOpen || parishHelpOpen;
            }
        }

        /// <summary>One-shot guard so timer expiry does not re-fire every frame.</summary>
        bool townTimerExpiryHandled;

        /// <summary>Gold cost to Buy Tavern Round. Balance V2: 30g.</summary>
        public const int TavernRoundCostGold = 30;

        /// <summary>Hire discount for all units after Buy Tavern Round (this wave).</summary>
        public const int TavernRoundHireDiscount = 10;

        /// <summary>tip: survive-wave-gold — +20g per living marcher at wave end (was Balance V2 +10).</summary>
        public const int SurvivorBountyGold = 20;

        /// <summary>Phase 5 Dice Big Win — free Train purchases. Unused vouchers stack across waves.</summary>
        public int trainingVouchers;

        /// <summary>Phase 5 Shepherd's Vow — combat deaths this run (fusions do not count).</summary>
        public int soulsLostThisRun;

        /// <summary>
        /// tip: fix-survivor-stats-victory-morale — cumulative combat deaths that tax party morale.
        /// Each death → −5% HP/ATK on remaining recruits (capped at −25%).
        /// </summary>
        public int moraleDeathStacksThisRun;

        public const float MoraleLossPerDeath = 0.05f;
        public const float MoraleLossCap = 0.25f;

        /// <summary>Last wave flock upkeep breakdown (Victory UI).</summary>
        [System.NonSerialized] public string lastFlockUpkeepBreakdown = "";

        /// <summary>Last wave death / survivor rows for DeathsSurvivorsMorale panel.</summary>
        [System.NonSerialized] public readonly List<WaveCasualtyEntry> lastWaveDeaths = new List<WaveCasualtyEntry>();
        [System.NonSerialized] public readonly List<WaveCasualtyEntry> lastWaveSurvivors = new List<WaveCasualtyEntry>();
        /// <summary>tip: fix-night-wave-hud-progression — combat-dead unitIDs pruned before Next Night.</summary>
        [System.NonSerialized] public readonly HashSet<string> lastWaveDeadUnitIds = new HashSet<string>();
        /// <summary>This wave's morale hit as percent points (e.g. 10 = −10%), before cumulative cap display.</summary>
        [System.NonSerialized] public float lastWaveMoraleLossPercent;

        private Coroutine seatPopulateRoutine;
        private const string NightPrefsKey = "SomersetNight";
        private GamePhase previousPhase;

        /// <summary>Base purse for a fresh night / New Game (before bank rune bonus). Overhaul: 240g.</summary>
        public const int StartingGold = 240;
        public const int WaveVictoryGold = 200;
        /// <summary>tip: no-gold-on-wipe — a lost or wiped wave pays no consolation gold.</summary>
        public const int WaveLossGold = 0;

        /// <summary>
        /// tip: somerset-gameplay-overhaul — New Game Normal / Hard / Nightmare. Easy migrates to Normal.
        /// </summary>
        public GameDifficulty runDifficulty = GameDifficulty.Normal;

        /// <summary>
        /// tip: negotiate-bribe — Free Bribe charges from 20g+ Dice hands. Each qualifying hand
        /// grants +1 charge. Consumed (−1) on Negotiate free bribe. Persists across waves until spent or New Game.
        /// </summary>
        public int freeBribeCharges;

        /// <summary>Legacy alias — true when <see cref="freeBribeCharges"/> &gt; 0.</summary>
        public bool diceWin20PlusThisNight
        {
            get => freeBribeCharges > 0;
            set
            {
                if (value)
                {
                    if (freeBribeCharges <= 0) freeBribeCharges = 1;
                }
                else freeBribeCharges = 0;
            }
        }

        public bool parishSafeAtBattleStart;
        public float thiefStealFrozenUntilUnscaled;
        public float thiefStealAccum;
        /// <summary>tip: thief-intel-stop — infection-stopped notice fires once per run.</summary>
        public bool thiefInfectionStoppedNotified;
        public bool churchIntroOpen;
        public bool parishHelpOpen;
        public int campaignRunCount;
        [System.NonSerialized] public string lastVictoryLedgerText = "";
        [System.NonSerialized] public string lastPromotionCardText = "";
        [System.NonSerialized] public RecruitInstance pendingKingsDraft;
        [System.NonSerialized] public bool kingsDraftOpened;
        [System.NonSerialized] public int lastEarlyStartBonusGold;

        public bool IsLegendHireLocked()
        {
            if (currentPhase != GamePhase.TownRecruit) return false;
            return GetRemainingTime() <= LegendHireLockSeconds;
        }

        public int CurrentMediateCost()
        {
            return CurrentMediateCost(null);
        }

        /// <summary>Legacy Mediate cost API — unused after tip: negotiate-bribe (BribeFee replaces it).</summary>
        public int CurrentMediateCost(RecruitInstance unit)
        {
            if (freeBribeCharges > 0) return 0;
            int cut = unit != null ? Mathf.Max(0, unit.mediateCostReduction) : 0;
            if (cut <= 0 && recruitedParty != null)
            {
                for (int i = 0; i < recruitedParty.Count; i++)
                {
                    var r = recruitedParty[i];
                    if (r != null) cut = Mathf.Max(cut, r.mediateCostReduction);
                }
            }
            return Mathf.Max(0, MediateCostGold - cut);
        }

        /// <summary>tip: negotiate-bribe — discounted BribeFee for this unit (Investigate → −50% to nearest 5g).</summary>
        public int CurrentBribeBaseFee(RecruitInstance unit) => RivalryEvaluator.EffectiveBribeFee(unit);

        /// <summary>tip: bribe-plus-2g — Pay Bribe gold = discounted BribeFee + 2g.</summary>
        public int CurrentBribeFee(RecruitInstance unit) => RivalryEvaluator.PaidBribeFee(unit);

        public bool TryConsumeFreeBribeCharge()
        {
            if (freeBribeCharges <= 0) return false;
            freeBribeCharges--;
            return true;
        }

        public void NotifyDiceHandWon(int goldWon)
        {
            // tip: negotiate-bribe — each 20g+ Dice hand awards +1 Free Bribe charge (consumed on use).
            if (goldWon >= 20) freeBribeCharges++;
        }

        /// <summary>tip: negotiate-bribe — reset per-unit bribe flags on Next Night survivors.</summary>
        public void ResetWaveNegotiateFlags()
        {
            rivalriesSuspendedThisWave = false;
            void ClearList(List<RecruitInstance> list)
            {
                if (list == null) return;
                for (int i = 0; i < list.Count; i++)
                {
                    var r = list[i];
                    if (r == null) continue;
                    r.isBribedThisWave = false;
                    r.waveHireMarkupPaid = 0;
                }
            }
            ClearList(recruitedParty);
            ClearList(currentTownPool);
        }

        /// <summary>Unclaimed Dice Jackpot free hires still sitting on the pews.</summary>
        public int CountUnclaimedFreeHires()
        {
            int n = 0;
            if (currentTownPool == null) return 0;
            for (int i = 0; i < currentTownPool.Count; i++)
            {
                var r = currentTownPool[i];
                if (r != null && r.hireCostForcedZero) n++;
            }
            return n;
        }

        /// <summary>HUD count: free jackpot hires plus unused Training Vouchers.</summary>
        public int CountHeldFreeItemsAndUpgrades()
        {
            return Mathf.Max(0, trainingVouchers) + CountUnclaimedFreeHires();
        }

        /// <summary>tip: church-panels-fear-price — keep hidden thieves at the high class hire. UI never names the flag from price.</summary>
        public void ApplyHiddenThiefHighClassHires()
        {
            void ApplyList(List<RecruitInstance> list)
            {
                if (list == null) return;
                for (int i = 0; i < list.Count; i++)
                    list[i]?.ApplyHiddenThiefHighClassHire();
            }
            ApplyList(currentTownPool);
            ApplyList(recruitedParty);
        }

        /// <summary>
        /// tip: church-panels-fear-price — +5g hire for each pew soul who sat out this fought wave.
        /// Hired / marched units skip the markup. New Game regenerates pews at 0.
        /// </summary>
        public void TickPewFearMarkupForUnhired(List<RecruitInstance> marchedParty)
        {
            if (currentTownPool == null) return;
            var hired = new HashSet<string>();
            if (marchedParty != null)
            {
                for (int i = 0; i < marchedParty.Count; i++)
                {
                    var r = marchedParty[i];
                    if (r != null && !string.IsNullOrEmpty(r.unitID))
                        hired.Add(r.unitID);
                }
            }
            for (int i = 0; i < currentTownPool.Count; i++)
            {
                var r = currentTownPool[i];
                if (r == null) continue;
                if (!string.IsNullOrEmpty(r.unitID) && hired.Contains(r.unitID)) continue;
                r.pewUnrecruitedWaves = Mathf.Max(0, r.pewUnrecruitedWaves) + 1;
            }
        }

        /// <summary>Restore stacked dice awards after autosave Continue. Missing fields stay at current values.</summary>
        public void RestoreDiceAwardsFromAutosave(WarbandAutosaveData data)
        {
            if (data == null || data.diceAwardsSchema < 1) return;
            trainingVouchers = Mathf.Max(0, data.trainingVouchers);
            // tip: negotiate-bribe — prefer freeBribeCharges; migrate legacy diceWin20Plus bool → 1 charge.
            if (data.freeBribeCharges > 0)
                freeBribeCharges = Mathf.Max(0, data.freeBribeCharges);
            else if (data.diceWin20Plus)
                freeBribeCharges = Mathf.Max(freeBribeCharges, 1);
            else
                freeBribeCharges = Mathf.Max(0, freeBribeCharges);
            var dice = DiceManager.Ensure();
            dice.freeRollsRemaining = Mathf.Max(0, data.freeRollsRemaining);
            dice.freeRollGrantedNight = Mathf.Max(0, data.freeRollGrantedNight);
            dice.giftJackpotSpinsRemaining = Mathf.Max(0, data.giftJackpotSpinsRemaining);
            if (data.fearPriceSchema >= 1)
                wavesWonThisRun = Mathf.Max(0, data.wavesWonThisRun);
            else if (data.battleNumber > 1)
                wavesWonThisRun = Mathf.Max(wavesWonThisRun, data.battleNumber - 1);
            thiefInfectionStoppedNotified = data.thiefInfectionStoppedNotified;
            if (data.draftCapSchema >= 1)
            {
                unlockedDraftCap = Mathf.Clamp(data.unlockedDraftCap, DraftCapRewards.StartingDraftCap, DraftCapRewards.MaxDraftPool);
                maxTotalDraftPool = DraftCapRewards.MaxDraftPool;
                bonusFrontlineSlots = Mathf.Max(0, data.bonusFrontlineSlots);
                freeDiceRollsRemaining = Mathf.Max(0, data.freeDiceRollsRemaining);
                nextWaveRecruitDiscountActive = data.nextWaveRecruitDiscountActive;
                nextWavePeaceTreatyActive = data.nextWavePeaceTreatyActive;
                peaceTreatyLive = data.peaceTreatyLive;
                nextWaveBonusTownSeconds = Mathf.Max(0, data.nextWaveBonusTownSeconds);
                nextWaveHarderHordeActive = data.nextWaveHarderHordeActive;
                bountyTargetSeatIndex = data.bountyTargetSeatIndex;
                bountyTargetUnitId = data.bountyTargetUnitId ?? "";
                nextWaveFrontlineShieldActive = data.nextWaveFrontlineShieldActive;
            }
            DraftCapRewards.SyncGiftCounter(this);
        }

        public void HoldTownClockForOverlay(bool intro, bool help)
        {
            churchIntroOpen = intro;
            parishHelpOpen = help;
        }

        /// <summary>
        /// tip: fix-enter-church-full-hosts — set before EnsureExists creates a new GameLoop so Start()
        /// does not ShowMenu(boot) and undo Enter Church.
        /// </summary>
        public static bool SuppressBootMenuOnce;

        public static GameLoopManager Resolve()
        {
            if (Instance != null) return Instance;
            Instance = FindFirstObjectByType<GameLoopManager>();
            return Instance;
        }

        /// <summary>
        /// tip: fix-enter-church-full-hosts — Downloads scenes often have MainMenuUI but no GameLoopManager.
        /// Create one (DontDestroyOnLoad) like MainMenuUI.EnsureExists. SoftPromote Persist untouched.
        /// </summary>
        public static GameLoopManager EnsureExists()
        {
            var existing = Resolve();
            if (existing != null) return existing;

            var go = new GameObject("GameLoopManager");
            Object.DontDestroyOnLoad(go);
            var loop = go.AddComponent<GameLoopManager>();
            // Awake sets Instance; Start may run same frame — SuppressBootMenuOnce must be set by caller first.
            if (Instance == null) Instance = loop;
            Debug.Log(
                "[DemonKnight] GameLoopManager.EnsureExists — created GameLoopManager (DontDestroyOnLoad) tip "
                + "fix-enter-church-full-hosts");
            return Resolve() ?? loop;
        }

        /// <summary>
        /// Always resolve as SomersetChurchUI so UpdateWarbandHudLabel / FlashMarchBlocked
        /// compile against the class that actually declares them (CS1061-safe for Downloads).
        /// </summary>
        public SomersetChurchUI ResolveChurchUI()
        {
            if (churchUI != null) return churchUI;
            churchUI = FindFirstObjectByType<SomersetChurchUI>();
            if (churchUI == null)
            {
                var alias = FindFirstObjectByType<ChurchStageUIController>();
                if (alias != null) churchUI = alias;
            }
            return churchUI;
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
            currentNight = Mathf.Max(1, PlayerPrefs.GetInt(NightPrefsKey, 1));
            previousPhase = currentPhase;
            // Earliest possible menu spawn (Downloads often never rebuilt the scene).
            MainMenuUI.EnsureExists();
            Debug.Log("[DemonKnight] GameLoopManager.Awake — MainMenuUI.EnsureExists() called.");
        }

        private void Start()
        {
            ResolveChurchUI();
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            if (rngGenerator == null) rngGenerator = FindFirstObjectByType<TownRNGGenerator>();
            EnsureBattleEngineReady();

            // tip: fix-menu-eventsystem-raycast — belt before ShowMenu (Merlin may be missing in Downloads).
            MainMenuUI.EnsureEventSystem();
            var menu = MainMenuUI.EnsureExists();
            if (townCanvasObj != null) townCanvasObj.SetActive(true);

            // tip: fix-enter-church-full-hosts — EnsureExists during Enter Church must NOT reopen Main Menu.
            if (SuppressBootMenuOnce)
            {
                SuppressBootMenuOnce = false;
                Debug.Log(
                    "[DemonKnight] GameLoopManager.Start — boot menu SUPPRESSED (EnsureExists during Enter Church) tip "
                    + "fix-enter-church-full-hosts");
                return;
            }

            PlayerProfileStore.Load();
            PlayerProfileStore.SettleAbandonedLeftoverRun();
            StoryModeRuntime.EnsureExists();
            HardcoreRunDirector.EnsureExists();

            if (menu != null)
            {
                menu.ShowMenu(boot: true);
                Debug.Log("[DemonKnight] GameLoopManager.Start — MAIN MENU OPEN. Hardcore: New / Profile / Story.");
                return;
            }

            // tip: fix-architect-layout-editor-gone — Error Pause regress: recoverable → LogWarning (not LogError).
            Debug.LogWarning("[DemonKnight] MainMenuUI MISSING after EnsureExists — BootWithoutMenu fallback.");
            BootWithoutMenu();
        }

        /// <summary>Used when no MainMenuUI exists, or after Continue from a missing-menu build.</summary>
        public void BootWithoutMenu()
        {
            PlayerProfileStore.SettleAbandonedLeftoverRun();
            PlayerProfileStore.EnsureProfileForBootWithoutMenu();
            InitializeFreshCampaign();
        }

        /// <summary>
        /// Brand-new campaign. Wipes leftover economy (autosave, grudges, Merlin bank,
        /// perks, relics, sins, pacts) and starts at exactly <see cref="StartingGold"/> (240g).
        /// </summary>
        public void InitializeFreshCampaign()
        {
            // tip: fix-enter-church-silent-boot — step logs (Andrew paste ended after BeginFreshCampaign ENTER).
            Debug.Log("[DemonKnight] InitializeFreshCampaign ENTER tip fix-enter-church-full-hosts");
            if (!PlayerProfileStore.HasActiveNamedProfile)
            {
                Debug.LogError("[DemonKnight] InitializeFreshCampaign blocked — create or load a named profile first. tip new-game-profile");
                return;
            }
            Debug.Log("[DemonKnight] InitializeFreshCampaign step ResetEconomyForNewGame profile="
                      + PlayerProfileStore.ActiveProfileName);
            ResetEconomyForNewGame();
            Debug.Log("[DemonKnight] InitializeFreshCampaign step Clear party/autosave");
            recruitedParty.Clear();
            WarbandAutosave.ClearAllRunFiles();
            currentNight = 1;
            wavesWonThisRun = 0;
            goldEarnedThisRun = 0;
            runAttackCount = 0;
            runDefendCount = 0;
            runMissCount = 0;
            runKillCount = 0;
            runThiefGoldStolen = 0;
            PlayerProfileStore.BeginRun();
            PlayerProfileStore.ApplyPurchasesToNewRun();
            thiefInfectionStoppedNotified = false;
            pendingMidRunWaveVictory = false;
            campaignRunCount = PlayerPrefs.GetInt("SomersetCampaignRuns", 0) + 1;
            PlayerPrefs.SetInt("SomersetCampaignRuns", campaignRunCount);
            PlayerPrefs.SetInt(NightPrefsKey, 1);
            PlayerPrefs.Save();
            if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
            if (battleEngine != null)
            {
                battleEngine.isBattling = false;
                battleEngine.currentBattleNumber = 1;
            }
            Debug.Log("[DemonKnight] InitializeFreshCampaign step BeginTownNight CALL");
            BeginTownNight(
                keepSurvivors: false,
                restoreGoldFromSave: false,
                veterans: null,
                applyBankStartingBonus: false);
            Debug.Log("[DemonKnight] InitializeFreshCampaign step BeginTownNight RETURN phase=" + currentPhase);

            // Belt-and-suspenders: New Game purse is always exactly StartingGold.
            Debug.Log("[DemonKnight] InitializeFreshCampaign step ForceStartingGoldExact");
            ForceStartingGoldExact();
            Debug.Log(
                "[DemonKnight] New Game purse locked at " + StartingGold
                + "g (bank/perks/relics wiped) tip fix-enter-church-full-hosts");
        }

        /// <summary>Legacy name — fresh start only (does not wipe an in-progress Merlin timeline).</summary>
        public void InitializeNewRun() => InitializeFreshCampaign();

        /// <summary>
        /// Wipe run + meta economy so New Game cannot inherit Merlin Treasury, Writ,
        /// bank runes, sin runes, relics, perks, pacts, or autosaved gold.
        /// Clears <b>every</b> scene manager copy (not only Instance) so Inspector defaults
        /// / duplicate components cannot keep modifiers alive.
        /// </summary>
        public void ResetEconomyForNewGame()
        {
            GrudgeSaveManager.Instance?.WipeAllSavedMemory();
            WarbandAutosave.ClearAllRunFiles();

            // Profile bank / runes / saved warbands survive New Game. Merlin run fields reset, then profile applies.
            MerlinResurrectionManager.WipeBankPlayerPrefs();

            var merlins = FindObjectsByType<MerlinResurrectionManager>(FindObjectsSortMode.None);
            if (merlins != null)
            {
                foreach (var m in merlins)
                    m?.ResetBankForNewGame();
            }

            PerkDraftManager.SuppressAllPerkUi();
            var perks = FindObjectsByType<PerkDraftManager>(FindObjectsSortMode.None);
            if (perks != null)
            {
                foreach (var p in perks)
                {
                    if (p == null) continue;
                    p.unlockedPerks ??= new HashSet<RunPerkID>();
                    p.unlockedPerks.Clear();
                    if (p.perkDraftPanel != null) p.perkDraftPanel.SetActive(false);
                }
            }

            var relics = FindObjectsByType<RelicManager>(FindObjectsSortMode.None);
            if (relics != null)
            {
                foreach (var r in relics)
                    r?.ClearAllRelics();
            }

            var sins = FindObjectsByType<SinRuneManager>(FindObjectsSortMode.None);
            if (sins != null)
            {
                foreach (var s in sins)
                    s?.ClearAllSins();
            }

            var pacts = FindObjectsByType<DemonicPactManager>(FindObjectsSortMode.None);
            if (pacts != null)
            {
                foreach (var d in pacts)
                    d?.ClearPact();
            }

            SomersetRunes.ClearPact();
            SomersetRunes.SetGrudgeDeltaMultiplier(1f);

            rivalriesSuspendedThisWave = false;
            tavernRoundHireDiscountActive = false;
            DraftCapRewards.ResetRunFields(this);
            disableTownTimer = false;
            lastWaveWon = null;
            wavesWonThisRun = 0;
            thiefInfectionStoppedNotified = false;
            mustDisbandPartyAfterCurrentWave = false;
            pendingMidRunWaveVictory = false;
            townSecondsSpentThisPhase = 0f;
            trainingVouchers = 0;
            freeBribeCharges = 0;
            soulsLostThisRun = 0;
            moraleDeathStacksThisRun = 0;
            lastWaveMoraleLossPercent = 0f;
            lastWaveDeaths.Clear();
            lastWaveSurvivors.Clear();
            lastFlockUpkeepBreakdown = "";
            // tip: horde-timer-5min — every night starts at exactly 5:00.
            townTimeLimit = HordeArrivalSeconds;
            DiceManager.Ensure().ResetAwardsForNewGame();
            // Meta unlocks persist; only per-run counters reset.
            LegendUnlockManager.Ensure()?.ResetRunCounters();
            LegendUnlockManager.Ensure()?.LoadOrCreate();
            // tip: warband-hero-unlocks — wave hero unlocks clear on New Game.
            CardFusionSystem.Ensure()?.ResetWaveUnlocks();

            if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
            if (battleEngine != null)
            {
                battleEngine.isBattling = false;
                battleEngine.currentBattleNumber = 1;
            }

            PlayerProfileStore.ApplyPurchasesToNewRun();
            LogNewGameModifierAudit();
        }

        public void NoteGoldEarned(int amount)
        {
            if (amount <= 0) return;
            PlayerProfileStore.NoteGoldEarned(amount);
            goldEarnedThisRun = PlayerProfileStore.GoldEarnedThisRun;
        }

        /// <summary>Console proof that New Game left runes/perks/relics/sins/pacts disabled.</summary>
        public void LogNewGameModifierAudit()
        {
            var merlin = MerlinResurrectionManager.Instance
                         ?? FindFirstObjectByType<MerlinResurrectionManager>();
            int gossip = SomersetRunes.GetRank(BankRuneID.Gossip);
            int gambler = SomersetRunes.GetRank(BankRuneID.Gambler);
            int blood = SomersetRunes.GetRank(BankRuneID.BloodOath);
            int crown = SomersetRunes.GetRank(BankRuneID.PeasantsCrown);
            int writ = merlin != null ? merlin.GetGlobalCostDiscount() : 0;
            int treasury = merlin != null ? merlin.GetBonusStartingGold() : 0;
            int perkCount = PerkDraftManager.Instance != null
                ? PerkDraftManager.Instance.unlockedPerks.Count : 0;
            int relicCount = RelicManager.Instance != null
                ? RelicManager.Instance.ownedRelics.Count : 0;
            bool jealousy = SomersetRunes.IsSinActive(SinRuneID.Jealousy);
            bool lust = SomersetRunes.IsSinActive(SinRuneID.Lust);
            var pact = SomersetRunes.GetActivePact();

            bool clean = pact == DemonicPactID.None && !disableTownTimer;

            Debug.Log(
                $"[DemonKnight] New Game modifier audit: clean={clean} | "
                + $"Treasury+{treasury}g Writ-{writ}g | "
                + $"Runes G{gossip}/Gm{gambler}/B{blood}/C{crown} | "
                + $"perks={perkCount} relics={relicCount} | "
                + $"Jealousy={jealousy} Lust={lust} Pact={pact} timerOff={disableTownTimer}");
        }

        /// <summary>Force HUD / town purse to exactly StartingGold (240).</summary>
        public void ForceStartingGoldExact()
        {
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            int treasury = PlayerProfileStore.Current.treasuryLevel * 15;
            if (townUI != null) townUI.playerGold = StartingGold + Mathf.Max(0, treasury);
            var church = ResolveChurchUI();
            church?.SyncGoldFromTownUI();
            church?.RefreshHUD();
            townUI?.UpdateHUD();
            AutosaveWarband(townUI != null ? townUI.playerGold : StartingGold);
        }

        /// <summary>Blocks nested AdvanceNight when Merlin Next Timeline fires twice in one click.</summary>
        private bool advancingNight;

        /// <summary>
        /// Set by mid-run wave victory screen. Next Night must keep
        /// <see cref="AutoBattlerEngine.currentBattleNumber"/> (already bumped in EndBattle)
        /// instead of calling defeat-style <see cref="AdvanceNightAndRestart"/> which resets wave→1.
        /// </summary>
        public bool pendingMidRunWaveVictory;

        /// <summary>
        /// Mid-wave victory fallback (Merlin missing): sync Night HUD to combat wave.
        /// Does not invent a separate calendar night — mirrors currentBattleNumber.
        /// </summary>
        public void AdvanceNightCounterAfterWaveWin()
        {
            // tip: fix-night-wave-hud-progression — Night advances on win; Wave already bumped in EndBattle.
            int from = Mathf.Max(1, currentNight);
            currentNight = from + 1;
            PlayerPrefs.SetInt(NightPrefsKey, currentNight);
            PlayerPrefs.Save();
            RefreshNightHUD();
            var church = ResolveChurchUI();
            church?.SetNight(currentNight);
            Debug.Log(
                $"[DemonKnight] Wave win HUD sync night {from} → {currentNight} (wave={CurrentWaveNumber()})");
        }

        /// <summary>
        /// Mid-run Victory → Next Night: advance night HUD, keep wave index
        /// (EndBattle already did currentBattleNumber++), return to church.
        /// Must NOT reset currentBattleNumber to 1 — that stuck players on Wave 1 forever.
        /// tip: fix-survivor-stats-victory-morale — keep pew town + trained stats (no GenerateNewRunTown).
        /// </summary>
        public void ContinueAfterWaveVictory()
        {
            if (!PlayerProfileStore.IsRunActive)
            {
                Debug.LogWarning("[DemonKnight] Hardcore run — Next Night cannot resume a finished or abandoned run.");
                HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: true);
                return;
            }
            if (advancingNight)
            {
                Debug.LogWarning(
                    "[DemonKnight] ContinueAfterWaveVictory ignored — already advancing.");
                return;
            }
            advancingNight = true;
            pendingMidRunWaveVictory = false;
            try
            {
                if (pendingKingsDraft != null)
                {
                    if (!TryAcceptKingsDraft(out _))
                        TrySalvageKingsDraft();
                }
                if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
                if (battleEngine != null)
                    battleEngine.isBattling = false;

                // tip: fix-night-wave-hud-progression
                // Victory: Night advances; Wave already bumped in EndBattle (never repeat same wave).
                // Night 1 win → Night 2 · Wave 2 (not Wave 1 again).
                int waveKeep = CurrentWaveNumber();
                int fromNight = Mathf.Max(1, currentNight);
                currentNight = fromNight + 1;
                PlayerPrefs.SetInt(NightPrefsKey, currentNight);
                PlayerPrefs.Save();

                // Dead must not carry into the next night/wave (living keep trained stats).
                int pruned = PruneDeadFromWarbandAndPews();
                Debug.Log(
                    $"[DemonKnight] Wave victory continue — HUD Night {fromNight} → {currentNight} · "
                    + $"Wave {waveKeep} (NOT reset to 1; prunedDead={pruned}).");

                int gold = townUI != null ? townUI.playerGold : StartingGold;
                AutosaveWarband(gold);

                // Mid-run: keep perks; only defeat/New Game clears them.
                // tip: horde-timer-5min — every night starts at exactly 5:00.
                townTimeLimit = HordeArrivalSeconds;

                if (battlefieldArenaObj != null) battlefieldArenaObj.SetActive(false);
                if (townCanvasObj != null) townCanvasObj.SetActive(true);

                // tip: pew-return-stars-night — keep live pew pool; survivors already returned to pews with ★.
                ContinueMidRunKeepTownAndTrainedStats(waveKeep);

                RefreshNightHUD();
                var church = ResolveChurchUI();
                church?.SetNight(currentNight);
                church?.RefreshHUD();
                DemonKnightCompatApi.RefreshWarbandPanel(church);
            }
            finally
            {
                advancingNight = false;
            }
        }

        /// <summary>
        /// Mid-run wave win: re-assert trained/★ from autosave onto the LIVE town pool.
        /// Does not call GenerateNewRunTown / BeginTownNight.
        /// tip: fix-survivor-stats-victory-morale
        /// </summary>
        public void ContinueMidRunKeepTownAndTrainedStats(int waveKeep)
        {
            waveKeep = Mathf.Max(1, waveKeep);
            if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();

            var data = WarbandAutosave.Load();
            if (data != null)
            {
                RestoreDiceAwardsFromAutosave(data);
                int savedWave = data.battleNumber > 0 ? data.battleNumber : waveKeep;
                if (battleEngine != null)
                    battleEngine.currentBattleNumber = Mathf.Max(waveKeep, savedWave);

                if (currentTownPool == null)
                    currentTownPool = new List<RecruitInstance>();

                var veterans = WarbandAutosave.ToVeteranList(data);
                if (veterans != null && veterans.Count > 0)
                {
                    // tip: fix-night-wave-hud-progression — living only (trained tip preserved).
                    if (lastWaveDeadUnitIds != null && lastWaveDeadUnitIds.Count > 0)
                        veterans.RemoveAll(v => v != null && !string.IsNullOrEmpty(v.unitID)
                                                && lastWaveDeadUnitIds.Contains(v.unitID));
                    foreach (var v in veterans)
                    {
                        if (v == null) continue;
                        // tip: scout-sell-battle-pews — purchased intel only (no free Full Report).
                        IntelGossip.ApplyRememberedIntelOnly(v);
                        RebindPaperDoll(v);
                    }
                    // Overlay trained/upgraded stats onto matching pew instances (or insert).
                    WarbandAutosave.MergeVeteransIntoTown(currentTownPool, veterans);
                }

                if (recruitedParty == null)
                    recruitedParty = new List<RecruitInstance>();

                // tip: pew-return-stars-night — only persist-across-waves legends (Mordred) stay hired.
                // Living base troops are already in the pew pool with ★ after DisbandPartyAfterMarch.
                var survivors = WarbandAutosave.ToRecruitList(data);
                if (survivors != null)
                {
                    foreach (var s in survivors)
                    {
                        if (s == null || string.IsNullOrEmpty(s.unitID)) continue;
                        if (!UnitPersistsAcrossWaves(s.unitType)) continue;
                        if (lastWaveDeadUnitIds != null && lastWaveDeadUnitIds.Contains(s.unitID))
                            continue;
                        IntelGossip.ApplyRememberedIntelOnly(s);
                        var existing = recruitedParty.Find(p => p != null && p.unitID == s.unitID);
                        if (existing != null)
                            WarbandAutosave.ApplyVeteranStats(s, existing);
                        else
                        {
                            RebindPaperDoll(s);
                            recruitedParty.Add(s);
                        }
                    }
                }

                // Belt: any leftover hired base troops from a stale save → pews with ★.
                if (recruitedParty.Count > 0
                    && recruitedParty.Exists(r => r != null && !UnitPersistsAcrossWaves(r.unitType)
                                                 && !RecruitInstance.IsLegendUnit(r.unitType)))
                {
                    DisbandPartyAfterMarch(lastWaveDeadUnitIds, lastWaveWon);
                }

                Debug.Log(
                    $"[DemonKnight] Mid-run keep-town: pews={currentTownPool.Count}, "
                    + $"hired={recruitedParty.Count}, veteransMerged={veterans?.Count ?? 0} "
                    + $"(survivors on pews with ★; pew pool persists; no GenerateNewRunTown) tip pew-return-stars-night.");
            }
            else if (battleEngine != null)
            {
                battleEngine.currentBattleNumber = waveKeep;
            }

            if (battleEngine != null && battleEngine.currentBattleNumber < waveKeep)
                battleEngine.currentBattleNumber = waveKeep;

            StartTownPhase();
            RedrawVeteranStarIcons();
            AutosaveWarband();
            TryEndRunIfCannotPurchaseAnySoldiers();
        }

        /// <summary>1.0 = full strength; each combat death −5% HP/ATK, capped at −25%.</summary>
        public float GetMoraleStatMultiplier()
        {
            float loss = Mathf.Min(MoraleLossCap, Mathf.Max(0, moraleDeathStacksThisRun) * MoraleLossPerDeath);
            return Mathf.Clamp(1f - loss, 1f - MoraleLossCap, 1f);
        }

        /// <summary>Cumulative morale loss as percent points (0–25).</summary>
        public float GetMoraleLossPercent()
        {
            return (1f - GetMoraleStatMultiplier()) * 100f;
        }

        /// <summary>
        /// Stack death morale after a wave. Returns this wave's loss percent points.
        /// tip: fix-survivor-stats-victory-morale
        /// </summary>
        public float ApplyDeathMoraleFromWave(int deathCount)
        {
            if (deathCount <= 0)
            {
                lastWaveMoraleLossPercent = 0f;
                return 0f;
            }
            moraleDeathStacksThisRun = Mathf.Max(0, moraleDeathStacksThisRun) + deathCount;
            float uncapped = deathCount * MoraleLossPerDeath * 100f;
            lastWaveMoraleLossPercent = uncapped;
            Debug.Log(
                $"[DemonKnight] Morale −{uncapped:0}% this wave from {deathCount} death(s) "
                + $"(run stacks={moraleDeathStacksThisRun}, effective −{GetMoraleLossPercent():0}% HP/ATK cap {MoraleLossCap * 100f:0}%).");
            return uncapped;
        }

        /// <summary>Build DeathsSurvivorsMorale rows from the marched army before/after end.</summary>
        public void CaptureWaveCasualties(
            System.Collections.Generic.IEnumerable<CombatUnit> playerArmy,
            HashSet<string> deadIds,
            bool playerWon)
        {
            lastWaveDeaths.Clear();
            lastWaveSurvivors.Clear();
            lastWaveDeadUnitIds.Clear();
            if (playerArmy == null) return;

            var dead = deadIds ?? new HashSet<string>();
            foreach (var u in playerArmy)
            {
                if (u == null || u.isDemon || string.IsNullOrEmpty(u.unitID)) continue;
                bool died = !u.IsAlive || dead.Contains(u.unitID);
                var entry = new WaveCasualtyEntry
                {
                    unitID = u.unitID,
                    characterName = u.unitName,
                    unitType = u.unitType,
                    effectiveHp = u.maxHealth,
                    remainingHp = died ? 0 : Mathf.Max(0, u.currentHealth),
                    effectiveAtk = u.attackDamage,
                    effectiveSpd = u.attacksPerSecond,
                    died = died,
                    damageDealt = u.waveDamageDealt,
                    damageTaken = u.waveDamageTaken
                };

                // Pull trained / ★ from canonical recruit when available.
                RecruitInstance canonical = FindCanonicalRecruit(u.unitID);
                if (canonical != null)
                {
                    entry.trainedHP = canonical.trainedHP;
                    entry.trainedATK = canonical.trainedATK;
                    entry.trainedSPD = canonical.trainedSPD;
                    entry.veteranRank = canonical.EffectiveVeteranRank;
                    if (string.IsNullOrEmpty(entry.characterName))
                        entry.characterName = canonical.characterName;
                }

                runAttackCount += Mathf.Max(0, u.waveAttackCount);
                runDefendCount += Mathf.Max(0, u.waveDefendCount);
                runMissCount += Mathf.Max(0, u.waveMissCount);
                runKillCount += Mathf.Max(0, u.waveKillCount);

                if (died)
                {
                    entry.rewardNote = $"Fallen — morale −{MoraleLossPerDeath * 100f:0}% HP/ATK";
                    lastWaveDeaths.Add(entry);
                    if (!string.IsNullOrEmpty(u.unitID))
                        lastWaveDeadUnitIds.Add(u.unitID);
                }
                else
                {
                    if (playerWon)
                    {
                        int stars = Mathf.Max(entry.veteranRank + 1, 1); // award lands around the same beat
                        entry.rewardNote = $"Survived — +1★ (now ★×{stars}) · trained kept";
                    }
                    else
                        entry.rewardNote = "Survived the fall — trained stats kept";
                    lastWaveSurvivors.Add(entry);
                }
            }
        }

        /// <summary>tip: victory-hearts — resolve a marched unit back to the live pew / party instance.</summary>
        public RecruitInstance FindCanonicalRecruit(string unitId)
        {
            if (string.IsNullOrEmpty(unitId)) return null;
            if (recruitedParty != null)
            {
                foreach (var r in recruitedParty)
                {
                    if (r != null && r.unitID == unitId) return r;
                    if (r != null && r.IsFusedLegend && r.fusionIngredients != null)
                    {
                        foreach (var leaf in r.fusionIngredients)
                            if (leaf != null && leaf.unitID == unitId) return leaf;
                    }
                }
            }
            if (currentTownPool != null)
            {
                foreach (var r in currentTownPool)
                    if (r != null && r.unitID == unitId) return r;
            }
            return null;
        }

        /// <summary>
        /// tip: warband-hp-persist — write remaining battle HP onto the canonical warband / pew unit.
        /// Dead units stay dead. Priest heals during battle are already in currentHealth.
        /// </summary>
        public void PersistWarbandHpFromBattle(
            System.Collections.Generic.IEnumerable<CombatUnit> playerArmy,
            HashSet<string> deadIds)
        {
            if (playerArmy == null) return;
            var dead = deadIds ?? new HashSet<string>();
            foreach (var u in playerArmy)
            {
                if (u == null || u.isDemon || string.IsNullOrEmpty(u.unitID)) continue;
                RecruitInstance canonical = FindCanonicalRecruit(u.unitID);
                if (canonical == null) continue;
                bool died = !u.IsAlive || dead.Contains(u.unitID);
                canonical.PersistBattleHp(u.currentHealth, u.maxHealth, !died);
            }
        }

        /// <summary>tip: hearts-inline-lists — Deaths column header only (names live in UnitRosterList).</summary>
        public string FormatDeathsColumnHeader()
        {
            return $"<color=#FF8888><b>Deaths ({lastWaveDeaths.Count})</b></color>";
        }

        /// <summary>tip: hearts-inline-lists — Survivors column header only (names live in UnitRosterList).</summary>
        public string FormatSurvivorsColumnHeader()
        {
            return $"<color=#7CFF9A><b>Survivors ({lastWaveSurvivors.Count})</b></color>";
        }

        /// <summary>tip: hearts-inline-lists — TOP UNITS header + ranking hint (names live in UnitRosterList).</summary>
        public string FormatTopUnitsLeaderboardHeader()
        {
            return "<color=#FFD700><b>TOP UNITS</b></color>\n"
                   + "<size=14>Survivors first, then ★, then HP left, ATK, SPD.</size>";
        }

        /// <summary>tip: victory-four-panels — gold ledger panel header (payout lines live in the scroll body).</summary>
        public string FormatVictoryGoldLedgerHeader()
        {
            return "<color=#FFD700><b>VICTORY GOLD</b></color>";
        }

        /// <summary>tip: victory-battle-layout — wave totals for damage dealt to enemies and damage taken.</summary>
        public string FormatWaveDamageTotals()
        {
            int dealt = 0;
            int taken = 0;
            void Add(System.Collections.Generic.List<WaveCasualtyEntry> src)
            {
                if (src == null) return;
                for (int i = 0; i < src.Count; i++)
                {
                    var e = src[i];
                    if (e == null) continue;
                    dealt += Mathf.Max(0, e.damageDealt);
                    taken += Mathf.Max(0, e.damageTaken);
                }
            }
            Add(lastWaveSurvivors);
            Add(lastWaveDeaths);
            return $"<color=#FFD27A>Damage dealt to enemies: <b>{dealt}</b></color>\n"
                   + $"<color=#FF9A8A>Damage taken: <b>{taken}</b></color>";
        }

        /// <summary>tip: victory-panel-spacing — left column: deaths with morale notes.</summary>
        public string FormatDeathsColumn()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(FormatDeathsColumnHeader());
            sb.AppendLine();
            if (lastWaveDeaths.Count == 0 && lastWaveSurvivors.Count == 0)
            {
                sb.AppendLine("<i>No march roster recorded.</i>");
                return sb.ToString().TrimEnd();
            }
            if (lastWaveDeaths.Count == 0)
            {
                sb.AppendLine("— none —");
                return sb.ToString().TrimEnd();
            }
            foreach (var d in lastWaveDeaths)
            {
                if (d == null) continue;
                var canon = FindCanonicalRecruit(d.unitID);
                string heart = canon != null && canon.isFavorite ? "<color=#EB3852>♥</color> " : "";
                sb.AppendLine($"✕  {heart}<b>{d.characterName}</b>  ({d.unitType})");
                sb.AppendLine($"     Dealt {d.damageDealt}    Taken {d.damageTaken}");
                sb.AppendLine($"     {d.rewardNote}");
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }

        /// <summary>tip: victory-panel-spacing — right column: survivors with HP / ATK / SPD / trained / ★ notes.</summary>
        public string FormatSurvivorsColumn()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine(FormatSurvivorsColumnHeader());
            sb.AppendLine();
            if (lastWaveDeaths.Count == 0 && lastWaveSurvivors.Count == 0)
            {
                sb.AppendLine("<i>No march roster recorded.</i>");
                return sb.ToString().TrimEnd();
            }
            if (lastWaveSurvivors.Count == 0)
            {
                sb.AppendLine("— none —");
                return sb.ToString().TrimEnd();
            }
            foreach (var s in lastWaveSurvivors)
            {
                if (s == null) continue;
                var canon = FindCanonicalRecruit(s.unitID);
                string heart = canon != null && canon.isFavorite ? "<color=#EB3852>♥</color> " : "";
                string train = (s.trainedHP + s.trainedATK + s.trainedSPD) > 0
                    ? $"trained  HP+{s.trainedHP}   ATK+{s.trainedATK}   SPD+{s.trainedSPD}"
                    : "trained stats kept";
                sb.AppendLine($"✓  {heart}<b>{s.characterName}</b>  ({s.unitType})");
                sb.AppendLine($"     HP {s.remainingHp}/{s.effectiveHp}    ATK {s.effectiveAtk}    SPD {s.effectiveSpd:F1}/s");
                sb.AppendLine($"     Dealt {s.damageDealt}    Taken {s.damageTaken}");
                sb.AppendLine($"     {train}");
                sb.AppendLine($"     {s.rewardNote}");
                sb.AppendLine();
            }
            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// tip: victory-leaderboard — rank this wave's marched units.
        /// Survivors first, then ★, then remaining HP, ATK, SPD. Combat damage is not tracked.
        /// tip: hearts-inline-lists — kept for runeStatus fallback; victory UI uses header + UnitRosterList.
        /// </summary>
        public string FormatTopUnitsLeaderboard(int take = 5)
        {
            var ranked = new List<WaveCasualtyEntry>();
            void AddAll(List<WaveCasualtyEntry> src)
            {
                if (src == null) return;
                for (int i = 0; i < src.Count; i++)
                {
                    var e = src[i];
                    if (e == null) continue;
                    var copy = e;
                    RecruitInstance canonical = FindCanonicalRecruit(e.unitID);
                    if (canonical != null)
                    {
                        copy.veteranRank = canonical.EffectiveVeteranRank;
                        if (string.IsNullOrEmpty(copy.characterName))
                            copy.characterName = canonical.characterName;
                    }
                    ranked.Add(copy);
                }
            }
            AddAll(lastWaveSurvivors);
            AddAll(lastWaveDeaths);
            ranked.Sort(CompareLeaderboard);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine(FormatTopUnitsLeaderboardHeader());
            sb.AppendLine();
            if (ranked.Count == 0)
            {
                sb.AppendLine("<i>No march roster recorded.</i>");
                return sb.ToString().TrimEnd();
            }
            int n = Mathf.Min(Mathf.Max(1, take), ranked.Count);
            for (int i = 0; i < n; i++)
            {
                var u = ranked[i];
                var canon = FindCanonicalRecruit(u.unitID);
                string heart = canon != null && canon.isFavorite ? "<color=#EB3852>♥</color> " : "";
                string fate = u.died ? "<color=#FF8888>Fallen</color>" : "<color=#7CFF9A>Survived</color>";
                int hpLeft = u.died ? 0 : (u.remainingHp > 0 ? u.remainingHp : u.effectiveHp);
                sb.AppendLine($"{i + 1}.  {heart}<b>{u.characterName}</b>  ({u.unitType})  ★{u.veteranRank}");
                sb.AppendLine($"     {fate}    HP {hpLeft}/{u.effectiveHp}    ATK {u.effectiveAtk}    SPD {u.effectiveSpd:F1}/s");
                sb.AppendLine($"     Dealt {u.damageDealt}    Taken {u.damageTaken}");
                sb.AppendLine();
            }
            if (ranked.Count > n)
                sb.AppendLine($"<i>Showing top {n} of {ranked.Count}.</i>");
            return sb.ToString().TrimEnd();
        }

        static int CompareLeaderboard(WaveCasualtyEntry a, WaveCasualtyEntry b)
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
        }

        /// <summary>tip: victory-panel-spacing — morale footer under the two roster columns.</summary>
        public string FormatMoraleFooter()
        {
            float waveLoss = lastWaveMoraleLossPercent;
            float runLoss = GetMoraleLossPercent();
            if (waveLoss > 0.01f || runLoss > 0.01f)
            {
                return
                    $"<color=#FFAA66>Lost Morale: −{waveLoss:0}% this wave "
                    + $"(run −{runLoss:0}% HP/ATK on remaining, cap −{MoraleLossCap * 100f:0}%)</color>";
            }
            return "<color=#B8E986>Morale steady — no deaths this wave.</color>";
        }

        /// <summary>Rich text block for victory / defeat / Merlin end screens.</summary>
        public string FormatDeathsSurvivorsMoralePanel()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<b>DEATHS / SURVIVORS / MORALE</b>");
            sb.AppendLine();
            if (lastWaveDeaths.Count == 0 && lastWaveSurvivors.Count == 0)
            {
                sb.AppendLine("<i>No march roster recorded.</i>");
                return sb.ToString().TrimEnd();
            }

            sb.AppendLine(FormatDeathsColumn());
            sb.AppendLine();
            sb.AppendLine(FormatSurvivorsColumn());
            sb.AppendLine();
            sb.AppendLine(FormatMoraleFooter());
            return sb.ToString().TrimEnd();
        }

        /// <summary>
        /// Defeat / full-run Merlin "Next Night" (or legacy Enter Next Timeline):
        /// restart combat at Wave 1; HUD Night mirrors Wave 1 (same SoT).
        /// Mid-run wave wins must use <see cref="ContinueAfterWaveVictory"/> instead.
        /// </summary>
        public void AdvanceNightAndRestart()
        {
            if (advancingNight)
            {
                Debug.LogWarning(
                    $"[DemonKnight] AdvanceNightAndRestart ignored — already advancing (would skip to Night {currentNight + 1}).");
                return;
            }
            advancingNight = true;
            pendingMidRunWaveVictory = false;
            try
            {
                int from = Mathf.Max(1, currentNight);
                // tip: fix-night-wave-hud-progression
                // Defeat Continue / Next Night: Night advances; combat restarts at Wave 1.
                // Night 1 loss → Night 2 · Wave 1 (HUD must reflect the night change).
                if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
                if (battleEngine != null)
                {
                    battleEngine.isBattling = false;
                    battleEngine.currentBattleNumber = 1;
                }
                currentNight = from + 1;
                PlayerPrefs.SetInt(NightPrefsKey, currentNight);
                PlayerPrefs.Save();

                int pruned = PruneDeadFromWarbandAndPews();
                Debug.Log(
                    $"[DemonKnight] Defeat/timeline Next Night — HUD Night {from} → {currentNight} · "
                    + $"Wave 1 (prunedDead={pruned}).");

                int gold = townUI != null ? townUI.playerGold : StartingGold;
                AutosaveWarband(gold);

                PlayerProfileStore.ApplyPurchasesToNewRun();

                // tip: horde-timer-5min — every night starts at exactly 5:00.
                townTimeLimit = HordeArrivalSeconds;

                if (battlefieldArenaObj != null) battlefieldArenaObj.SetActive(false);
                if (townCanvasObj != null) townCanvasObj.SetActive(true);

                ContinueTimelineFromAutosave();

                // Ensure load did not re-bump wave (defeat path is always Wave 1).
                if (battleEngine != null)
                    battleEngine.currentBattleNumber = 1;
                RefreshNightHUD();
                var church = ResolveChurchUI();
                church?.SetNight(currentNight);
                church?.RefreshHUD();
            }
            finally
            {
                advancingNight = false;
            }
        }

        /// <summary>
        /// Load autosave and start the next town night.
        /// tip: pew-return-stars-night — pew pool restores (returned ★ troops + unhired); hired party empty after EnsureDisband.
        /// </summary>
        public void ContinueTimelineFromAutosave()
        {
            // tip: hardcore-profile-story — in-session defeat Next Night still restores this run.
            // Menu Continue / Load / leftover boot cannot call this; leftover runs are abandoned first.
            if (!PlayerProfileStore.IsRunActive)
            {
                Debug.LogWarning("[DemonKnight] Hardcore run — ContinueTimelineFromAutosave refused. No active run.");
                return;
            }

            var data = WarbandAutosave.Load();
            recruitedParty.Clear();
            List<RecruitInstance> veterans = null;
            campaignRunCount = Mathf.Max(1, PlayerPrefs.GetInt("SomersetCampaignRuns", 1));

            if (data != null)
            {
                // Prefer the live advanced night (Next Night already bumped) over a stale save.
                if (data.night > 0)
                    currentNight = Mathf.Max(Mathf.Max(1, currentNight), data.night);
                PlayerPrefs.SetInt(NightPrefsKey, currentNight);
                PlayerPrefs.Save();

                // Easy saves migrate to Normal; Nightmare is valid.
                runDifficulty = ThiefTaxSystem.NormalizeDifficulty(
                    (GameDifficulty)Mathf.Clamp(data.runDifficulty, 0, (int)GameDifficulty.Nightmare));

                // Restore wave index from autosave (mid-run victory keeps battleNumber > 1).
                if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
                if (battleEngine != null && data.battleNumber > 0)
                    battleEngine.currentBattleNumber = Mathf.Max(1, data.battleNumber);

                RestoreDiceAwardsFromAutosave(data);
                recruitedParty = WarbandAutosave.ToRecruitList(data);
                veterans = WarbandAutosave.ToVeteranList(data);
                // tip: fix-night-wave-hud-progression — dead never restore into next night.
                if (veterans != null && lastWaveDeadUnitIds != null && lastWaveDeadUnitIds.Count > 0)
                    veterans.RemoveAll(v => v != null && !string.IsNullOrEmpty(v.unitID)
                                            && lastWaveDeadUnitIds.Contains(v.unitID));
                if (recruitedParty != null && lastWaveDeadUnitIds != null && lastWaveDeadUnitIds.Count > 0)
                    recruitedParty.RemoveAll(r => r != null && !string.IsNullOrEmpty(r.unitID)
                                                  && lastWaveDeadUnitIds.Contains(r.unitID));
                // tip: pew-return-stars-night — heroes wave-only; base troops return to pews via EnsureDisband after load.
                if (recruitedParty != null)
                    recruitedParty.RemoveAll(r => r != null && RecruitInstance.IsLegendUnit(r.unitType));
                foreach (var r in recruitedParty)
                {
                    if (r == null) continue;
                    // tip: scout-sell-battle-pews — never free Full Report across nights.
                    IntelGossip.ApplyRememberedIntelOnly(r);
                    RebindPaperDoll(r);
                }

                Debug.Log(
                    $"[DemonKnight] Night {currentNight}: restored party {recruitedParty.Count}, pews {veterans?.Count ?? 0} tip pew-return-stars-night.");
            }

            // tip: warband-pew-persist / pew-return-stars-night — never GenerateNewRunTown mid-run; pews persist.
            BeginTownNight(
                keepSurvivors: recruitedParty.Count > 0,
                restoreGoldFromSave: true,
                savedGold: data != null ? data.playerGold : -1,
                veterans: veterans,
                applyBankStartingBonus: true,
                refillTownPool: false);
            PlayerProfileStore.ApplyPurchasesToNewRun();
        }

        private void BeginTownNight(
            bool keepSurvivors,
            bool restoreGoldFromSave,
            int savedGold = -1,
            List<RecruitInstance> veterans = null,
            bool applyBankStartingBonus = true,
            bool refillTownPool = true)
        {
            Debug.Log(
                "[DemonKnight] BeginTownNight ENTER keepSurvivors=" + keepSurvivors
                + " restoreGold=" + restoreGoldFromSave
                + " applyBankBonus=" + applyBankStartingBonus
                + " refillTown=" + refillTownPool
                + " tip scout-sell-battle-pews");
            disableTownTimer = false;
            townSecondsSpentThisPhase = 0f;
            SomersetRunes.SetGrudgeDeltaMultiplier(1f);
            SomersetRunes.ClearPact();
            tavernRoundHireDiscountActive = false;
            // tip: negotiate-bribe — clear per-unit bribe flags each Next Night (charges persist).
            ResetWaveNegotiateFlags();

            if (rngGenerator == null) rngGenerator = FindFirstObjectByType<TownRNGGenerator>();
            if (rngGenerator == null)
            {
                try { rngGenerator = TownRNGGenerator.EnsureExists(); }
                catch (System.Exception ex)
                {
                    Debug.LogWarning("[DemonKnight] BeginTownNight TownRNG EnsureExists soft-fail: " + ex.Message
                        + " tip " + "fix-church-blue-chardb");
                }
            }

            if (refillTownPool)
            {
                Debug.Log("[DemonKnight] BeginTownNight step GenerateNewRunTown tip enter-church-pool-stage");
                try
                {
                    currentTownPool = rngGenerator != null
                        ? rngGenerator.GenerateNewRunTown()
                        : new List<RecruitInstance>();
                }
                catch (System.Exception ex)
                {
                    Debug.LogError("[DemonKnight] BeginTownNight GenerateNewRunTown threw: " + ex.Message
                        + " — empty pool belt tip enter-church-pool-stage");
                    currentTownPool = new List<RecruitInstance>();
                }
                if (currentTownPool == null || currentTownPool.Count == 0)
                {
                    Debug.LogError(
                        "[DemonKnight] BeginTownNight poolCount=0 — retry EnsureExists + GenerateNewRunTown tip enter-church-pool-stage");
                    try
                    {
                        rngGenerator = TownRNGGenerator.EnsureExists();
                        currentTownPool = rngGenerator != null
                            ? rngGenerator.GenerateNewRunTown()
                            : new List<RecruitInstance>();
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError("[DemonKnight] BeginTownNight empty-pool retry failed: " + ex.Message);
                        currentTownPool = currentTownPool ?? new List<RecruitInstance>();
                    }
                }
                // tip: enter-church-pool-stage — absolute last belt when TownRNG host is stale / CharDB Missing Script.
                if (currentTownPool == null || currentTownPool.Count == 0)
                {
                    Debug.LogError(
                        "[DemonKnight] BeginTownNight poolCount=0 after retry — BuildUltraMinimalTownPool tip enter-church-pool-stage");
                    try { currentTownPool = TownRNGGenerator.BuildUltraMinimalTownPool(); }
                    catch (System.Exception ex)
                    {
                        Debug.LogError("[DemonKnight] BuildUltraMinimalTownPool failed: " + ex.Message);
                        currentTownPool = new List<RecruitInstance>();
                    }
                }
            }
            else
            {
                // tip: warband-pew-persist — keep live pews; never wipe unhired. Autosave merge fills gaps.
                if (currentTownPool == null)
                    currentTownPool = new List<RecruitInstance>();
                Debug.Log(
                    "[DemonKnight] BeginTownNight KEEP pew pool (no GenerateNewRunTown) tip warband-pew-persist "
                    + "liveCount=" + currentTownPool.Count);
            }

            Debug.Log(
                "[DemonKnight] BeginTownNight step poolCount="
                + (currentTownPool != null ? currentTownPool.Count : -1)
                + " tip warband-pew-persist");

            // Overlay veterans onto pews (kept stats / upgrades / purchased intel for rehire).
            if (veterans != null && veterans.Count > 0)
            {
                foreach (var v in veterans)
                {
                    if (v == null) continue;
                    IntelGossip.ApplyRememberedIntelOnly(v);
                    RebindPaperDoll(v);
                }
                WarbandAutosave.MergeVeteransIntoTown(currentTownPool, veterans);
            }

            // Anyone still hired stays out of the pew pool.
            if (keepSurvivors && recruitedParty != null && recruitedParty.Count > 0)
            {
                var partyIds = new HashSet<string>();
                foreach (var m in recruitedParty)
                {
                    if (m != null && !string.IsNullOrEmpty(m.unitID))
                        partyIds.Add(m.unitID);
                }
                currentTownPool.RemoveAll(p => p != null && partyIds.Contains(p.unitID));
            }

            // tip: fix-enter-church-menu-loop — NEVER End-Run abandon on fresh New Game.
            // Priced-out → Merlin → End Run → ShowMenu looked like Enter Church looping to main menu.
            // Fresh campaign: applyBankStartingBonus=false && !restoreGoldFromSave && !keepSurvivors.
            bool freshNewGame = !restoreGoldFromSave && !keepSurvivors && !applyBankStartingBonus;

            runDifficulty = ThiefTaxSystem.NormalizeDifficulty(runDifficulty);
            ThiefTaxSystem.ResetNightStealCounters(currentTownPool, recruitedParty);
            // tip: thief-infection — seed 3 hidden thieves only on a fresh New Game. Later nights keep scout/kill/infection counts.
            if (freshNewGame)
            {
                ThiefTaxSystem.SeedHiddenThieves(
                    currentTownPool,
                    ThiefTaxSystem.StartingHiddenThieves);
            }
            // tip: thief-infection-cap — keep three recruiters this wave if a recruit is still available.
            ThiefTaxSystem.EnsureRecruitersForWave(this);
            ApplyHiddenThiefHighClassHires();
            ThiefTaxSystem.NotifyIfInfectionStopped(this);
            // tip: negotiate-bribe — freeBribeCharges persist across waves until spent or New Game.
            thiefStealAccum = 0f;
            thiefStealFrozenUntilUnscaled = 0f;
            parishSafeAtBattleStart = false;
            pendingKingsDraft = null;
            kingsDraftOpened = false;

            // Bank Treasury only applies to a true fresh start — never re-add onto autosaved gold
            // (that compounded +15g×level every Merlin night / Continue).
            int bonusGold = 0;
            if (applyBankStartingBonus || freshNewGame)
                bonusGold = PlayerProfileStore.Current.treasuryLevel * 15;

            if (townUI != null)
            {
                if (restoreGoldFromSave && savedGold >= 0)
                    townUI.playerGold = Mathf.Max(0, savedGold);
                else
                    townUI.playerGold = StartingGold + Mathf.Max(0, bonusGold);
            }
            if (churchUI != null) churchUI.SyncGoldFromTownUI();

            int gold = townUI != null
                ? townUI.playerGold
                : (restoreGoldFromSave && savedGold >= 0
                    ? Mathf.Max(0, savedGold)
                    : StartingGold + Mathf.Max(0, bonusGold));
            Debug.Log(
                "[DemonKnight] BeginTownNight freshNewGame=" + freshNewGame
                + " gold=" + gold + " pool=" + (currentTownPool != null ? currentTownPool.Count : -1)
                + " tip enter-church-pool-stage");
            // tip: warband-pew-persist — run ends when player wins OR cannot purchase any soldiers
            // (empty warband + priced-out / empty pews). Survivors carrying over skip this.
            if (!freshNewGame && TryEndRunIfCannotPurchaseAnySoldiers(gold))
                return;
            if (freshNewGame
                && currentTownPool.Count > 0
                && IsTownCompletelyPricedOut(gold)
                && recruitedParty.Count == 0)
            {
                Debug.LogWarning(
                    "[DemonKnight] Fresh New Game pews priced out of "
                    + gold + "g — still entering TownRecruit (tip fix-enter-church-full-hosts).");
            }

            Debug.Log("[DemonKnight] BeginTownNight step StartTownPhase CALL tip fix-enter-church-full-hosts");
            StartTownPhase();
            Debug.Log("[DemonKnight] BeginTownNight step StartTownPhase RETURN tip fix-enter-church-full-hosts");
            // tip: fix-enter-church-silent-boot — ensure Main Menu stays closed when town boots from parchment.
            try { MainMenuUI.Instance?.HideMenu(); } catch { /* soft */ }
            RefreshNightHUD();
            AutosaveWarband(gold);
            Debug.Log("[DemonKnight] BeginTownNight EXIT tip fix-enter-church-full-hosts");
        }

        /// <summary>Automatic snapshot — call after hire, battle, or Merlin advance. No UI.</summary>
        public void AutosaveWarband(int playerGold = -1)
        {
            if (playerGold < 0)
                playerGold = townUI != null ? townUI.playerGold : StartingGold;
            WarbandAutosave.SaveFromLoop(this, playerGold);
        }

        /// <summary>
        /// Master Spec Phase 1: map surviving battle clones → canonical party recruits by
        /// unitID and increment veteranRank. Fused products also push +1 onto leaf clones
        /// so unfuse keeps the stars.
        /// </summary>
        public void AwardWaveVictoryVeteranRanks(HashSet<string> survivingUnitIds)
        {
            ApplyWaveVictoryProgression(survivingUnitIds, flawless: false);
        }

        public void ApplyWaveVictoryProgression(HashSet<string> survivingUnitIds, bool flawless)
        {
            if (survivingUnitIds == null || survivingUnitIds.Count == 0) return;
            if (recruitedParty == null) return;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<b>WARBAND PROMOTIONS</b>");
            int awarded = 0;
            bool mythicBanner = false;
            var survivors = new List<RecruitInstance>();
            foreach (var r in recruitedParty)
            {
                if (r == null || string.IsNullOrEmpty(r.unitID)) continue;
                if (!survivingUnitIds.Contains(r.unitID)) continue;
                survivors.Add(r);
                int beforeStars = r.EffectiveVeteranRank;
                HiddenPotentialSystem.ApplyWaveSurvivorGrowth(
                    r, out int bHp, out int bAtk, out int aHp, out int aAtk);
                HiddenPotentialSystem.TryAscendSurvivor(r);
                // tip: veteran-stars — one ★ per survived wave, uncapped; keep higher grants.
                r.RefreshStarRankFromWaves();
                float pct = bHp > 0 ? 100f * (aHp - bHp) / bHp : 0f;
                sb.AppendLine(
                    $"{r.characterName}: HP {bHp}→{aHp}  ATK {bAtk}→{aAtk}  (+{pct:0.#}%)"
                    + (r.EffectiveVeteranRank > beforeStars ? $"  ★{r.EffectiveVeteranRank}" : ""));
                awarded++;
                if (r.hasAscended && r.secretArchetype == SecretArchetype.MythicVessel)
                    mythicBanner = true;
            }

            if (flawless && survivors.Count > 0)
            {
                var pick = survivors[Random.Range(0, survivors.Count)];
                pick.AddVeteranRank(1);
                sb.AppendLine($"Flawless: {pick.characterName} +1★");
            }

            ApplyLegendVeteranStars(survivors, sb);

            // tip: church-panels-fear-price — a won wave unlocks friend hire discounts for the rest of the run.
            wavesWonThisRun = Mathf.Max(0, wavesWonThisRun) + 1;

            // tip: peasant-hit-victory — after a won wave, former rivals earn respect with the current party.
            // Purple rivalry rims drop. Former rivals keep an orange friend rim so the player can see it.
            var currentParty = new List<RecruitInstance>(survivors);
            foreach (var r in recruitedParty)
            {
                if (r == null || string.IsNullOrEmpty(r.unitID)) continue;
                if (survivingUnitIds.Contains(r.unitID)) continue;
                if (r.isDeployed) continue; // marched and died — not in the current party
                currentParty.Add(r);
            }
            int settled = RivalryEvaluator.SettleExperiencedWaveRivalries(currentParty);
            if (settled > 0)
                sb.AppendLine($"Party respect: {settled} settled rivalr{(settled == 1 ? "y" : "ies")}");

            lastPromotionCardText = sb.ToString();
            if (mythicBanner)
                lastMythicVesselAscensionBanner = true;
            Debug.Log($"[DemonKnight] WaveVictory progression on {awarded} survivor(s) tip somerset-gameplay-overhaul");
        }

        void ApplyLegendVeteranStars(List<RecruitInstance> survivors, System.Text.StringBuilder sb)
        {
            if (survivors == null || recruitedParty == null) return;
            foreach (var legend in recruitedParty)
            {
                if (legend == null || !RecruitInstance.IsLegendUnit(legend.unitType)) continue;
                bool lived = false;
                for (int i = 0; i < survivors.Count; i++)
                    if (survivors[i] != null && survivors[i].unitID == legend.unitID) { lived = true; break; }
                if (!lived) continue;
                var row = new List<RecruitInstance>();
                foreach (var t in survivors)
                {
                    if (t == null || RecruitInstance.IsLegendUnit(t.unitType) || t.isDraftHero) continue;
                    if (t.assignedRole == legend.assignedRole
                        || (legend.assignedRole != CombatRole.BacklineRanged
                            && t.assignedRole != CombatRole.BacklineRanged)
                        || (legend.assignedRole == CombatRole.BacklineRanged
                            && t.assignedRole == CombatRole.BacklineRanged))
                        row.Add(t);
                }
                int grants = 0;
                while (grants < 2 && row.Count > 0)
                {
                    int idx = Random.Range(0, row.Count);
                    row[idx].AddVeteranRank(1);
                    sb.AppendLine($"Legend veteran: {row[idx].characterName} +1★");
                    row.RemoveAt(idx);
                    grants++;
                }
            }
        }

        /// <summary>Set when a MythicVessel ascends this wave — victory UI may append a banner line.</summary>
        public bool lastMythicVesselAscensionBanner;

        /// <summary>Spec alias — same as <see cref="StartTownPhase"/>.</summary>
        public void StartTownRecruitPhase() => StartTownPhase();

        /// <summary>
        /// Force ★ badges on pews + warband after Next Night / StartTownRecruitPhase.
        /// </summary>
        public void RedrawVeteranStarIcons()
        {
            var church = ResolveChurchUI();
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            // tip: church-select-dock — redraw ★ / ♥ on the live seats. Do not rebuild pews.
            if (church != null && church.pewSeatLayer != null)
                church.RefreshPewVeteranBadges();
            else if (currentTownPool != null)
                townUI?.PopulateTownGrid(currentTownPool);
            church?.RefreshHUD();
            DemonKnightCompatApi.UpdateWarbandHudLabel(church);
            DemonKnightCompatApi.RefreshWarbandPanel(church);
            townUI?.UpdateHUD();
        }

        /// <summary>
        /// After every AutoBattle WAVE: living base troops return to pews with kept stats/★.
        /// tip: pew-return-stars-night — survivors reappear on pews for Train/Mediate/Scout; unhired pews untouched.
        /// tip: warband-hero-unlocks — heroes are wave-only (never carry); ★/XP kept on troops.
        /// </summary>
        public void DisbandPartyAfterMarch(HashSet<string> deadUnitIds = null, bool? waveWon = null)
        {
            if (waveWon.HasValue) lastWaveWon = waveWon;
            bool won = lastWaveWon ?? false;

            if (recruitedParty == null) recruitedParty = new List<RecruitInstance>();
            if (recruitedParty.Count == 0)
            {
                mustDisbandPartyAfterCurrentWave = false;
                rivalriesSuspendedThisWave = false;
                tavernRoundHireDiscountActive = false;
                CardFusionSystem.Ensure()?.ResetWaveUnlocks();
                CardFusionSystem.PurgeHeroesFromTownPool(currentTownPool);
                return;
            }

            int before = recruitedParty.Count;

            // Legacy fused-product leaf death tax (old saves only).
            var combatDead = deadUnitIds ?? new HashSet<string>();
            var fusionLeafDead = new HashSet<string>();
            CollectFusionLeafDeaths(combatDead, fusionLeafDead);

            // tip: pew-return-stars-night — expand fuse leaves; return living base troops to pews with ★;
            // drop heroes (wave-only); prune dead from warband + pews.
            var returning = CardFusionSystem.UnfusePartyToOriginals(recruitedParty);
            recruitedParty.Clear();

            if (currentTownPool == null)
                currentTownPool = new List<RecruitInstance>();

            // Living returnees: win −10 hire staging / loss +0 (Balance V2).
            int livingDelta = won
                ? GrudgeSaveManager.MarchWinHireDiscount
                : GrudgeSaveManager.MarchLossHirePenalty;

            var seenIds = new HashSet<string>();
            int returned = 0;
            int prunedDead = 0;
            int droppedHeroes = 0;
            foreach (var r in returning)
            {
                if (r == null) continue;
                if (RecruitInstance.IsLegendUnit(r.unitType))
                {
                    droppedHeroes++;
                    continue; // heroes never reseat
                }
                if ((r.isDraftHero || r.persistsUntilKilled)
                    && (combatDead == null || string.IsNullOrEmpty(r.unitID) || !combatDead.Contains(r.unitID)))
                {
                    r.isDeployed = true;
                    recruitedParty.Add(r);
                    continue; // King's Draft heroes stay in the warband until killed
                }
                if (r.IsFusedLegend)
                {
                    foreach (var leaf in CardFusionSystem.UnfusePartyToOriginals(
                                 new List<RecruitInstance> { r }))
                    {
                        if (leaf == null || RecruitInstance.IsLegendUnit(leaf.unitType))
                        {
                            if (leaf != null) droppedHeroes++;
                            continue;
                        }
                        ReturnOneToPew(
                            leaf, combatDead, fusionLeafDead, livingDelta, won, seenIds,
                            ref returned, ref prunedDead);
                    }
                    continue;
                }
                ReturnOneToPew(
                    r, combatDead, fusionLeafDead, livingDelta, won, seenIds,
                    ref returned, ref prunedDead);
            }

            CardFusionSystem.PurgeHeroesFromTownPool(currentTownPool);
            CardFusionSystem.Ensure()?.ResetWaveUnlocks();

            // Rivalries / Mediate / Tavern Round hire discount are per-wave — expire when the wave ends.
            rivalriesSuspendedThisWave = false;
            tavernRoundHireDiscountActive = false;
            peaceTreatyLive = false;

            mustDisbandPartyAfterCurrentWave = false;
            Debug.Log(
                $"[DemonKnight] WAVE disband ({(won ? "WIN −10 hire" : "LOSS +0 hire")}; survivors → pews with ★; heroes wave-only): "
                + $"party {before} → pews+={returned}, deadPruned={prunedDead}, heroesDropped={droppedHeroes}, hired={recruitedParty.Count} "
                + $"tip pew-return-stars-night.");
            RefreshTownAfterDisband();
            // tip: thief-intel-stop — wave-victory returnees cannot become thieves.
            if (won)
                ThiefTaxSystem.MarkWaveVictoryReturnees(this);
            // tip: thief-infection-cap — refill recruiter slots after combat deaths.
            ThiefTaxSystem.EnsureRecruitersForWave(this);
            ApplyHiddenThiefHighClassHires();
            ThiefTaxSystem.NotifyIfInfectionStopped(this);
        }

        /// <summary>
        /// tip: pew-return-stars-night — living base troop reseats on pew with ★; dead leave warband + pews.
        /// </summary>
        void ReturnOneToPew(
            RecruitInstance r,
            HashSet<string> combatDead,
            HashSet<string> fusionLeafDead,
            int livingDelta,
            bool waveWon,
            HashSet<string> seenIds,
            ref int returned,
            ref int prunedDead)
        {
            if (r == null) return;
            // tip: warband-hero-unlocks — heroes / persist legends never reseat for next night.
            if (RecruitInstance.IsLegendUnit(r.unitType) || UnitPersistsAcrossWaves(r.unitType))
            {
                Debug.Log($"[DemonKnight] {r.characterName} discarded on disband — wave hero / no pew carry.");
                return;
            }
            if (!string.IsNullOrEmpty(r.unitID) && !seenIds.Add(r.unitID))
                return;

            // tip: scout-sell-battle-pews — keep purchased scout only; never free Full Report on return.
            r.fusionIngredients = null;
            IntelGossip.ApplyRememberedIntelOnly(r);

            // WaveVictory ★ is awarded via AwardWaveVictoryVeteranRanks (clone→canonical)
            // before disband so fused products can push rank onto leaves. Sync here only.
            r.SyncVeteranRankFields();

            bool diedInCombat = combatDead != null && !string.IsNullOrEmpty(r.unitID)
                                && combatDead.Contains(r.unitID);
            bool diedAsFusionLeaf = fusionLeafDead != null && !string.IsNullOrEmpty(r.unitID)
                                    && fusionLeafDead.Contains(r.unitID);

            if (diedInCombat)
            {
                if (!string.IsNullOrEmpty(r.unitID))
                {
                    lastWaveDeadUnitIds.Add(r.unitID);
                    if (currentTownPool != null)
                        currentTownPool.RemoveAll(t => t != null && t.unitID == r.unitID);
                }
                prunedDead++;
                Debug.Log(
                    $"[DemonKnight] {r.characterName} died in combat — pruned from pews (no carry).");
                return;
            }

            if (diedAsFusionLeaf)
                GrudgeSaveManager.Instance?.RecordArmyDeath(r.unitID);
            else if (livingDelta != 0)
                GrudgeSaveManager.Instance?.ModifyGrudgeStaging(r.unitID, livingDelta);

            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(r.unitID) : 0;
            r.RefreshBodyPostureFromTraits(Mathf.Max(0, grudge));

            if (!string.IsNullOrEmpty(r.unitID) && currentTownPool != null)
                currentTownPool.RemoveAll(t => t != null && t.unitID == r.unitID && t != r);

            if (!currentTownPool.Contains(r))
                currentTownPool.Add(r);
            // tip: thief-intel-stop — units added from a wave victory cannot become thieves.
            if (waveWon)
                r.joinedFromWaveVictory = true;
            returned++;
        }

        public static bool UnitPersistsAcrossWaves(UnitType type)
        {
            var db = CharacterDatabase.Load();
            if (db != null) return db.PersistsAcrossWaves(type);
            return type == UnitType.Mordred;
        }

        /// <summary>
        /// When a fused Legend's product unitID is in combatDead, add its leaf pew unitIDs
        /// (not already in combatDead) so they receive death hire tax after unfuse.
        /// </summary>
        private void CollectFusionLeafDeaths(HashSet<string> combatDead, HashSet<string> intoLeaves)
        {
            if (combatDead == null || intoLeaves == null || recruitedParty == null) return;
            foreach (var r in recruitedParty)
            {
                if (r == null || string.IsNullOrEmpty(r.unitID) || !r.IsFusedLegend) continue;
                if (!combatDead.Contains(r.unitID)) continue;
                CollectLeafUnitIds(r, intoLeaves);
            }
            intoLeaves.RemoveWhere(id => string.IsNullOrEmpty(id) || combatDead.Contains(id));
        }

        private static void CollectLeafUnitIds(RecruitInstance r, HashSet<string> into)
        {
            if (r == null) return;
            if (r.IsFusedLegend)
            {
                foreach (var ing in r.fusionIngredients)
                    CollectLeafUnitIds(ing, into);
                return;
            }
            if (!string.IsNullOrEmpty(r.unitID))
                into.Add(r.unitID);
        }

        /// <summary>
        /// Idempotent wave-end hook. Ends with recruitedParty empty of base troops;
        /// survivors sit in pews with ★ for Train/Mediate/Scout.
        /// tip: pew-return-stars-night — return to pews; heroes purged; dead pruned; unhired pews untouched.
        /// </summary>
        public void EnsureDisbandedAfterWave(HashSet<string> deadUnitIds = null, bool? waveWon = null)
        {
            if (waveWon.HasValue) lastWaveWon = waveWon;
            if (recruitedParty == null) recruitedParty = new List<RecruitInstance>();
            // tip: church-panels-fear-price — souls who stayed unrecruited through this fought wave pay +5g next hire.
            if (mustDisbandPartyAfterCurrentWave)
                TickPewFearMarkupForUnhired(recruitedParty);
            int before = recruitedParty.Count;
            Debug.Log(
                $"[DemonKnight] EnsureDisbandedAfterWave START (party={before}, flag={mustDisbandPartyAfterCurrentWave}, won={lastWaveWon}) tip pew-return-stars-night.");

            // Clear every GameLoopManager copy (Downloads sometimes has stale duplicates).
            var allLoops = FindObjectsByType<GameLoopManager>(FindObjectsSortMode.None);
            if (allLoops == null || allLoops.Length == 0)
                allLoops = new[] { this };

            foreach (var g in allLoops)
            {
                if (g == null) continue;
                if (waveWon.HasValue) g.lastWaveWon = waveWon;
                if (g.recruitedParty != null && g.recruitedParty.Count > 0)
                    g.DisbandPartyAfterMarch(deadUnitIds, g.lastWaveWon);
                else
                    g.mustDisbandPartyAfterCurrentWave = false;
            }

            // Nuclear: if Disband left non-persist troops hired, force pew return again.
            if (recruitedParty.Exists(r => r != null
                                           && !UnitPersistsAcrossWaves(r.unitType)))
            {
                Debug.LogWarning(
                    $"[DemonKnight] Disband left hired base/hero troops — force ReturnOneToPew tip pew-return-stars-night.");
                DisbandPartyAfterMarch(deadUnitIds, lastWaveWon);
            }

            mustDisbandPartyAfterCurrentWave = false;
            rivalriesSuspendedThisWave = false;
            tavernRoundHireDiscountActive = false;
            // Persist legends never belong in pews (fuse/Legend only).
            currentTownPool?.RemoveAll(r => r != null && UnitPersistsAcrossWaves(r.unitType));
            AutosaveWarband();
            RefreshTownAfterDisband();

            int after = recruitedParty.Count;
            int nonPersist = 0;
            for (int i = 0; i < recruitedParty.Count; i++)
            {
                var r = recruitedParty[i];
                if (r != null && !UnitPersistsAcrossWaves(r.unitType))
                    nonPersist++;
            }
            Debug.Log(
                $"[DemonKnight] EnsureDisbandedAfterWave END (party={after}, nonPersistLeft={nonPersist}) tip pew-return-stars-night.");
            if (nonPersist != 0)
                Debug.LogError("[DemonKnight] WAVE PEW RETURN FAILED — non-persist troop still hired after Ensure.");
        }

        /// <summary>
        /// tip: warband-pew-persist — game ends when the player wins OR cannot purchase any soldiers
        /// (no hired survivors and pews empty or fully priced out).
        /// </summary>
        public bool TryEndRunIfCannotPurchaseAnySoldiers(int availableGold = -1)
        {
            if (recruitedParty != null && recruitedParty.Count > 0)
                return false;

            if (availableGold < 0)
                availableGold = townUI != null ? townUI.playerGold : StartingGold;

            bool poolEmpty = currentTownPool == null || currentTownPool.Count == 0;
            bool pricedOut = poolEmpty || IsTownCompletelyPricedOut(availableGold);
            if (!pricedOut)
                return false;

            string reason = poolEmpty
                ? "CAMELOT ABANDONED: The Somerset pews are empty — no souls left to hire.\n"
                  + "THE GRAIL NIGHTMARE — Broken Vigil. Merlin remains missing. Grudge Memory endures."
                : "CAMELOT ABANDONED: Every soul in the Somerset pews priced you out.\n"
                  + "THE GRAIL NIGHTMARE — Broken Vigil. Merlin remains missing. Grudge Memory endures.";
            Debug.Log(
                "[DemonKnight] Run end — cannot purchase any soldiers (poolEmpty="
                + poolEmpty + ", gold=" + availableGold + ") tip warband-pew-persist.");
            HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: true);
            return true;
        }

        private void RefreshTownAfterDisband()
        {
            var church = ResolveChurchUI();
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            if (currentTownPool != null)
            {
                currentTownPool.RemoveAll(r => r != null && UnitPersistsAcrossWaves(r.unitType));
                if (church != null && church.pewSeatLayer != null)
                    church.PopulatePews(currentTownPool);
                else
                    townUI?.PopulateTownGrid(currentTownPool);
            }
            church?.RefreshHUD();
            // Compat bridge avoids CS1061/CS0122 when Downloads has a partial/old church .cs.
            DemonKnightCompatApi.UpdateWarbandHudLabel(church);
            DemonKnightCompatApi.RefreshWarbandPanel(church);
            townUI?.UpdateHUD();
        }

        private void RebindPaperDoll(RecruitInstance r)
        {
            if (r == null || rngGenerator == null) return;
            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(r.unitID) : 0;
            r.RefreshBodyPostureFromTraits(grudge);
            // Restore modular look (indices survive JSON; sprites rebind from library).
            var lib = rngGenerator.modularLibrary != null
                ? rngGenerator.modularLibrary
                : ModularSpriteLibrary.Load();
            if (r.appearance == null)
                r.appearance = TownsfolkAppearance.Generate(r.unitType, r.unitID, r.pewSeatIndex, lib);
            else
                r.appearance.BindSeatSalt(r.pewSeatIndex);
            if (lib != null)
                TownsfolkVisualApplier.SetLibrary(lib);

            // BODY = Tab 4 ClassSpritePool. FACE overlay = Tab 5 → headSprite (never bodySprite).
            Sprite architectBody = LegendPewPortraitApplier.ResolvePewVisual(r);
            if (architectBody != null && TownsfolkVisualApplier.IsUsablePewSprite(architectBody)
                && !LegendPewPortraitApplier.IsFacePoolSprite(architectBody))
            {
                r.bodySprite = architectBody;
                r.randomAvatar = architectBody;
            }
            else if (lib != null)
            {
                var pose = lib.GetPose(r.appearance.poseIndex);
                if (pose != null && !LegendPewPortraitApplier.IsFacePoolSprite(pose))
                {
                    r.bodySprite = pose;
                    if (r.randomAvatar == null) r.randomAvatar = pose;
                }
            }
            Sprite face = LegendPewPortraitApplier.ResolvePewFaceOverlay(r);
            r.headSprite = (face != null && !LegendPewPortraitApplier.IsBodyPoolSprite(face)) ? face : null;
            // Best-effort avatar from type pools (sprites are not stored in JSON).
            List<Sprite> pool = null;
            if (r.unitType == UnitType.Knight) pool = rngGenerator.knightAvatars;
            else if (r.unitType == UnitType.Warrior) pool = rngGenerator.warriorAvatars;
            else if (r.unitType == UnitType.Peasant) pool = rngGenerator.peasantAvatars;
            if (pool != null && pool.Count > 0 && r.randomAvatar == null)
                r.randomAvatar = pool[UnityEngine.Random.Range(0, pool.Count)];
            if (r.bodySprite == null) r.bodySprite = r.randomAvatar;
        }

        /// <summary>
        /// tip: fix-night-wave-hud-progression — remove combat-dead from hired party + pews
        /// before Next Night. Living keep trained/★ stats. Returns pruned count.
        /// </summary>
        public int PruneDeadFromWarbandAndPews(HashSet<string> extraDeadIds = null)
        {
            var dead = new HashSet<string>();
            if (lastWaveDeadUnitIds != null)
            {
                foreach (var id in lastWaveDeadUnitIds)
                    if (!string.IsNullOrEmpty(id)) dead.Add(id);
            }
            if (lastWaveDeaths != null)
            {
                foreach (var d in lastWaveDeaths)
                    if (d != null && !string.IsNullOrEmpty(d.unitID)) dead.Add(d.unitID);
            }
            if (extraDeadIds != null)
            {
                foreach (var id in extraDeadIds)
                    if (!string.IsNullOrEmpty(id)) dead.Add(id);
            }
            if (dead.Count == 0) return 0;

            int pruned = 0;
            if (recruitedParty != null)
            {
                for (int i = recruitedParty.Count - 1; i >= 0; i--)
                {
                    var r = recruitedParty[i];
                    if (r == null || string.IsNullOrEmpty(r.unitID) || !dead.Contains(r.unitID))
                        continue;
                    recruitedParty.RemoveAt(i);
                    pruned++;
                }
            }
            if (currentTownPool != null)
            {
                for (int i = currentTownPool.Count - 1; i >= 0; i--)
                {
                    var r = currentTownPool[i];
                    if (r == null || string.IsNullOrEmpty(r.unitID) || !dead.Contains(r.unitID))
                        continue;
                    currentTownPool.RemoveAt(i);
                    pruned++;
                }
            }
            if (pruned > 0)
            {
                Debug.Log(
                    $"[DemonKnight] Pruned {pruned} dead unit(s) from warband/pews before next night "
                    + $"(ids={dead.Count}).");
                RefreshTownAfterDisband();
            }
            // tip: thief-infection-cap — a killed recruiter passes the slot to a new hidden unit when a recruit is available.
            ThiefTaxSystem.EnsureRecruitersForWave(this);
            ApplyHiddenThiefHighClassHires();
            ThiefTaxSystem.NotifyIfInfectionStopped(this);
            return pruned;
        }

        /// <summary>
        /// Legacy Sync helper kept for Force Sync critical checks.
        /// tip: fix-night-wave-hud-progression — Night and Wave are independent:
        /// Night advances on every Next Night; Wave advances on victory only.
        /// This no longer forces currentNight = currentBattleNumber.
        /// </summary>
        public void SyncNightToCombatWave()
        {
            // Intentionally does not overwrite currentNight from wave.
            // Callers should RefreshNightHUD / SetNight after night or wave changes.
            currentNight = Mathf.Max(1, currentNight);
            PlayerPrefs.SetInt(NightPrefsKey, currentNight);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Updates the top-HUD Night/Wave label by GameObject name only.
        /// Deliberately does NOT call ChurchStageUIController.SetNight / SomersetChurchUI.SetNight
        /// so this file compiles even when those UI scripts are a stale partial Sync.
        /// tip: fix-night-wave-hud-progression — Night and Wave may differ (e.g. Night 2 · Wave 1 after loss).
        /// </summary>
        public void RefreshNightHUD()
        {
            int night = Mathf.Max(1, currentNight);
            int wave = CurrentWaveNumber();
            ApplyNightLabel(FormatNightWaveLabel(night, wave));
        }

        /// <summary>
        /// Upcoming / current AutoBattle wave index (1-based).
        /// Same value DemonHordeGenerator / GetBossForWave / EndBattle bump use.
        /// </summary>
        public int CurrentWaveNumber()
        {
            if (battleEngine == null) battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
            return battleEngine != null ? Mathf.Max(1, battleEngine.currentBattleNumber) : 1;
        }

        /// <summary>
        /// HUD bar label. tip: fix-night-wave-hud-progression —
        /// Night (calendar) and Wave (combat) are independent and both shown.
        /// e.g. loss → "Night 2 · Wave 1 (Horde)"; victory → "Night 2 · Wave 2 (Horde)".
        /// </summary>
        public static string FormatNightWaveLabel(int night, int wave)
        {
            int n = Mathf.Max(1, night);
            int w = Mathf.Max(1, wave > 0 ? wave : n);
            return $"Night {n} · {DescribeWave(w)}";
        }

        /// <summary>Wave number + boss/horde type for HUD (CharacterDatabase schedule).</summary>
        public static string DescribeWave(int wave)
        {
            wave = Mathf.Max(1, wave);
            var db = CharacterDatabase.Load();
            if (db != null) return db.DescribeWave(wave);
            // Legacy fallback aligned with DemonHordeGenerator lore order (boss from wave 3).
            return wave switch
            {
                1 => "Wave 1 (Horde)",
                2 => "Wave 2 (Horde)",
                3 => "Wave 3: The Black Knight",
                4 => "Wave 4: Sir Meleagant",
                5 => "Wave 5: King Lot of Lothian",
                6 => "Wave 6: Vortigern, Usurper King",
                7 => "Wave 7: Accolon of Gaul",
                8 => "Wave 8: The Questing Beast",
                9 => "Wave 9: The Green Knight",
                _ => $"Wave {wave}: Nimue, Queen of Thorns"
            };
        }

        /// <summary>Upcoming/active wave boss definition (null on horde-only waves).</summary>
        public static CharacterDefinition GetWaveBossDefinition(int wave = -1)
        {
            if (wave < 0)
            {
                var loop = Instance;
                wave = loop != null ? loop.CurrentWaveNumber() : 1;
            }
            return CharacterDatabase.Load()?.GetBossForWave(wave);
        }

        private static void ApplyNightLabel(string label)
        {
            Transform nightTf = null;
            var hud = GameObject.Find("HUD_Bar");
            if (hud != null) nightTf = hud.transform.Find("NightText");
            if (nightTf == null)
            {
                var found = GameObject.Find("NightText");
                if (found != null) nightTf = found.transform;
            }
            if (nightTf == null) return;

            var tmp = nightTf.GetComponent<TMPro.TextMeshProUGUI>();
            if (tmp != null)
            {
                tmp.text = label;
                // Soft call — WaveBossHudView may lag one Force Sync behind (ScriptPaths is compiled).
                int wave = Instance != null ? Instance.CurrentWaveNumber() : 1;
                DemonKnightCompatApi.RefreshWaveBossHud(tmp, wave);
            }
        }

        private bool IsTownCompletelyPricedOut(int availableGold)
        {
            if (currentTownPool == null || currentTownPool.Count == 0)
                return true;
            int discount = MerlinResurrectionManager.Instance != null
                ? MerlinResurrectionManager.Instance.GetGlobalCostDiscount()
                : 0;
            int cheapest = int.MaxValue;
            foreach (var person in currentTownPool)
            {
                if (person == null) continue;
                int grudge = GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(person.unitID)
                    : 0;
                int cost = person.GetFinalHireCost(grudge, discount);
                if (cost < cheapest) cheapest = cost;
            }

            return cheapest == int.MaxValue || cheapest > availableGold;
        }

        private void Update()
        {
            // Esc fallback only when MainMenuUI.Update did not run (Downloads edge cases).
            // If Instance exists, MainMenuUI owns Esc (avoid double-toggle same frame).
            if (Input.GetKeyDown(KeyCode.Escape)
                && currentPhase != GamePhase.AutoBattle
                && MainMenuUI.Instance == null)
            {
                var menu = MainMenuUI.EnsureExists();
                menu?.HandleEscapeKey();
                Debug.Log("[DemonKnight] GameLoop Esc fallback → HandleEscapeKey.");
            }

            if (currentPhase != GamePhase.TownRecruit) return;

            // tip: pause-dice-mediate-warband-priests — pause freezes Horde timer + blocks hotkeys/moves.
            if (IsGameplayPaused) return;

            TickTownThieves();

            if (isTimerRunning && !disableTownTimer)
            {
                currentTimer -= Time.deltaTime;
                townSecondsSpentThisPhase += Time.deltaTime;
                if (currentTimer <= 0f)
                {
                    currentTimer = 0f;
                    isTimerRunning = false;
                    HandleTownTimerExpired();
                }
            }
            else if (disableTownTimer)
            {
                townSecondsSpentThisPhase += Time.deltaTime;
            }

            churchUI?.HandleHotkeys();
        }

        /// <summary>
        /// tip: timer-auto-march-countdown — Horde timer hit 0.
        /// Party ready → 10s auto-march countdown (no Hold) → battleground.
        /// Empty party → end/game-over screen with Main Menu path.
        /// Prior tip: pause-dice-mediate-warband-priests.
        /// </summary>
        void HandleTownTimerExpired()
        {
            if (townTimerExpiryHandled) return;
            townTimerExpiryHandled = true;

            if (recruitedParty != null && recruitedParty.Count > 0)
            {
                BeginAutoMarchCountdownAfterTimer();
                return;
            }

            Debug.Log(
                "[DemonKnight] Horde timer expired with empty warband — hardcore abandon. Profile kept, warband lost.");
            HardcoreRunDirector.EnsureExists().SettleLossOrAbandon(showMenu: true);
        }

        /// <summary>
        /// tip: timer-auto-march-countdown — after Horde 0 with a warband: 10s counter, no Hold,
        /// then auto BeginConfirmedBattle. SoftPromote Persist untouched.
        /// </summary>
        void BeginAutoMarchCountdownAfterTimer()
        {
            if (TryBlockPausedTownAction("March")) return;

            MainMenuUI.Instance?.HideMenu();
            var church = ResolveChurchUI();

            if (recruitedParty == null || recruitedParty.Count == 0)
            {
                DemonKnightCompatApi.FlashMarchBlocked(church, "Hire at least one soul before March to War.");
                return;
            }

            if (EnsureBattleEngineReady() == null)
            {
                Debug.LogError("[DemonKnight] AUTO-MARCH blocked — AutoBattlerEngine missing in scene.");
                return;
            }

            church?.CloseAllModals();
            Debug.Log(
                "[DemonKnight] Horde timer expired — 10s auto-march countdown (no Hold). tip timer-auto-march-countdown");
            WarMarchConfirmUI.Ensure().PresentAutoMarchCountdown(
                BuildWarMarchMessage() + "\nThe Horde Arrives — no holding the line.",
                BeginConfirmedBattle,
                WarMarchConfirmUI.AutoMarchSeconds);
        }

        /// <summary>
        /// tip: march-sprite-highlight — find or create AutoBattlerEngine. March must not block
        /// when the engine can be created. SoftPromote Persist untouched.
        /// </summary>
        public AutoBattlerEngine EnsureBattleEngineReady()
        {
            try
            {
                battleEngine = AutoBattlerEngine.EnsureExists();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] AutoBattlerEngine.EnsureExists failed: " + ex.Message);
                if (battleEngine == null)
                    battleEngine = FindFirstObjectByType<AutoBattlerEngine>();
            }
            return battleEngine;
        }

        /// <summary>
        /// tip: restore-tryblock-paused-town-action — public gate for TownSplit/Somerset CS1061 restore;
        /// SoftPromote Persist untouched. Blocks hire/train/mediate/dice/march while Esc pause is open.
        /// Prior tip: fix-tryblock-paused-town-action.
        /// </summary>
        public bool TryBlockPausedTownAction(string actionLabel = null)
        {
            if (!IsGameplayPaused) return false;
            string label = string.IsNullOrEmpty(actionLabel) ? "That action" : actionLabel;
            var church = ResolveChurchUI() ?? churchUI;
            church?.FlashMarchBlocked($"Paused — {label} locked. Return to Church first.");
            Debug.Log($"[DemonKnight] Paused — blocked town action: {label}");
            return true;
        }

        private void LateUpdate()
        {
            // Failsafe for Downloads stale AutoBattlerEngine: any exit from AutoBattle
            // with a hired party forces per-wave disband (mid-wave win → town included).
            if (previousPhase == GamePhase.AutoBattle && currentPhase != GamePhase.AutoBattle)
            {
                if (recruitedParty != null && recruitedParty.Count > 0)
                {
                    Debug.LogWarning(
                        $"[DemonKnight] Left AutoBattle with {recruitedParty.Count} still hired — forcing EnsureDisbandedAfterWave.");
                    EnsureDisbandedAfterWave();
                }
            }

            if (mustDisbandPartyAfterCurrentWave && currentPhase != GamePhase.AutoBattle)
                EnsureDisbandedAfterWave();

            previousPhase = currentPhase;
        }

        public void StartTownPhase()
        {
            Debug.Log(
                "[DemonKnight] StartTownPhase ENTER phaseWas=" + currentPhase
                + " tip fix-church-missing-scripts");
            // tip: pew-return-stars-night — resolve dead/heroes; living base troops return to pews with ★.
            if (mustDisbandPartyAfterCurrentWave
                || (recruitedParty != null && recruitedParty.Count > 0
                    && (currentPhase == GamePhase.AutoBattle || currentPhase == GamePhase.Rewards)))
            {
                EnsureDisbandedAfterWave();
            }

            currentPhase = GamePhase.TownRecruit;
            Debug.Log("[DemonKnight] StartTownPhase → TownRecruit tip fix-church-missing-scripts");
            // tip: horde-timer-5min — clamp playable town/horde countdown to exactly 5:00 every night.
            // tip: draft-cap-rewards — Extra Draft Time +60s applies once at this town start, then 0.
            float townSeconds = DraftCapRewards.ConsumeTownTimerBonus(this, HordeArrivalSeconds);
            townTimeLimit = townSeconds;
            currentTimer = townSeconds;
            DraftCapRewards.OnTownPhaseStart(this);
            isTimerRunning = !disableTownTimer;
            townSecondsSpentThisPhase = 0f;
            // tip: pause-dice-mediate-warband-priests — allow a fresh expiry each town night.
            townTimerExpiryHandled = false;
            thiefStealAccum = 0f;
            if (currentNight <= 1)
            {
                churchIntroOpen = true;
            }
            else
                churchIntroOpen = false;
            parishHelpOpen = false;

            // tip: fix-church-missing-scripts — recreate ChurchStage/TownCanvas roots even when
            // scene Behaviours are Missing Script (Force Sync GUID churn / empty named stubs).
            try
            {
                Debug.Log("[DemonKnight] StartTownPhase step EnsureChurchStageRoots tip enter-church-pool-stage");
                EnsureChurchStageRoots();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StartTownPhase EnsureChurchStageRoots soft-fail: " + ex.Message);
            }

            if (townCanvasObj != null) townCanvasObj.SetActive(true);
            if (battlefieldArenaObj != null) battlefieldArenaObj.SetActive(false);
            Debug.Log("[DemonKnight] StartTownPhase step EnsureOnStageRoots tip enter-church-pool-stage");
            try { StageParallaxController.EnsureOnStageRoots(); }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StartTownPhase EnsureOnStageRoots soft-fail: " + ex.Message);
            }
            // tip: enter-church-pool-stage / fix-church-stage-visuals — kill default blue camera clear.
            try { StageParallaxController.EnsureChurchCameraNotBlueClear(); }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StartTownPhase church camera soft-fail: " + ex.Message);
            }
            // tip: fix-architect-apply-persist-facing — StageLayout + SceneBackground on town enter.
            try
            {
                Debug.Log("[DemonKnight] StartTownPhase step ApplyArchitectOnTownEnter tip enter-church-pool-stage");
                var church = ResolveChurchUI();
                church?.ApplyArchitectOnTownEnter();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StartTownPhase ApplyArchitect soft-fail: " + ex.Message);
            }
            // Re-assert camera + backdrop after Architect apply — SoftPromote miss / Missing Script can leave clear blue.
            try { StageParallaxController.EnsureChurchCameraNotBlueClear(); }
            catch { /* soft */ }
            try
            {
                var churchAgain = ResolveChurchUI();
                churchAgain?.ApplyArchitectOnTownEnter();
            }
            catch { /* soft */ }

            if (seatPopulateRoutine != null) StopCoroutine(seatPopulateRoutine);
            seatPopulateRoutine = StartCoroutine(PopulateTownSeatsNextFrame());
            Debug.Log("[DemonKnight] StartTownPhase EXIT (PopulateTownSeatsNextFrame armed) tip enter-church-pool-stage");
        }

        /// <summary>
        /// tip: fix-church-missing-scripts — Downloads scenes often keep Missing Script slots on TownCanvas
        /// (ChurchStageUIController / SomersetPewLayout / StageParallax / PaperDoll) after Force Sync GUID churn.
        /// Create/repair roots + wire refs so Enter Church still paints (not Unity blue) even when Behaviours are Unknown.
        /// SoftPromote Persist untouched.
        /// </summary>
        public void EnsureChurchStageRoots()
        {
            GameObject canvas = townCanvasObj;
            if (canvas == null)
                canvas = GameObject.Find("TownCanvas");
            if (canvas == null)
            {
                // Prefer any canvas that already hosts church UI (even if sibling Missing Scripts exist).
                var existingChurch = Object.FindFirstObjectByType<SomersetChurchUI>()
                                     ?? (SomersetChurchUI)Object.FindFirstObjectByType<ChurchStageUIController>();
                if (existingChurch != null)
                    canvas = existingChurch.gameObject;
            }

            if (canvas == null)
            {
                canvas = new GameObject("TownCanvas", typeof(RectTransform), typeof(Canvas),
                    typeof(CanvasScaler), typeof(GraphicRaycaster));
                var c = canvas.GetComponent<Canvas>();
                c.renderMode = RenderMode.ScreenSpaceOverlay;
                c.sortingOrder = 0;
                var scaler = canvas.GetComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920f, 1080f);
                scaler.matchWidthOrHeight = 0.5f;
                Debug.Log("[DemonKnight] EnsureChurchStageRoots created TownCanvas (tip fix-church-missing-scripts)");
            }

            canvas.SetActive(true);
            townCanvasObj = canvas;

            // Missing Script slots do NOT satisfy GetComponent — AddComponent restores live types.
            var church = canvas.GetComponent<ChurchStageUIController>();
            if (church == null)
            {
                var somerset = canvas.GetComponent<SomersetChurchUI>();
                if (somerset != null)
                    church = somerset as ChurchStageUIController;
                if (church == null && somerset == null)
                    church = canvas.AddComponent<ChurchStageUIController>();
            }

            var pew = canvas.GetComponent<SomersetPewLayout>();
            if (pew == null)
            {
                var legacy = canvas.GetComponent<ChurchPewLayout>();
                pew = legacy != null ? (SomersetPewLayout)legacy : canvas.AddComponent<SomersetPewLayout>();
            }

            var split = canvas.GetComponent<TownSplitUIController>();
            if (split == null)
                split = canvas.AddComponent<TownSplitUIController>();

            // ChurchBackground Image — without this, Game view stays camera-clear blue.
            Transform bgT = canvas.transform.Find("ChurchBackground");
            Image bgImg = null;
            if (bgT == null)
            {
                var bgGo = new GameObject("ChurchBackground", typeof(RectTransform), typeof(Image));
                bgGo.transform.SetParent(canvas.transform, false);
                bgGo.transform.SetAsFirstSibling();
                var bgRt = bgGo.GetComponent<RectTransform>();
                bgRt.anchorMin = Vector2.zero;
                bgRt.anchorMax = Vector2.one;
                bgRt.offsetMin = Vector2.zero;
                bgRt.offsetMax = Vector2.zero;
                bgImg = bgGo.GetComponent<Image>();
                bgImg.color = new Color(0.14f, 0.11f, 0.09f, 1f);
                bgImg.raycastTarget = false;
                bgT = bgGo.transform;
                Debug.Log("[DemonKnight] EnsureChurchStageRoots created ChurchBackground (tip fix-church-missing-scripts)");
            }
            else
            {
                bgImg = bgT.GetComponent<Image>();
                if (bgImg == null) bgImg = bgT.gameObject.AddComponent<Image>();
            }

            Transform seatT = bgT != null ? bgT.Find("PewSeatLayer") : null;
            if (seatT == null)
                seatT = canvas.transform.Find("PewSeatLayer");
            RectTransform seatRt;
            if (seatT == null)
            {
                var seatGo = new GameObject("PewSeatLayer", typeof(RectTransform));
                seatGo.transform.SetParent(bgT != null ? bgT : canvas.transform, false);
                seatRt = seatGo.GetComponent<RectTransform>();
                seatRt.anchorMin = Vector2.zero;
                seatRt.anchorMax = Vector2.one;
                seatRt.offsetMin = Vector2.zero;
                seatRt.offsetMax = Vector2.zero;
            }
            else
            {
                seatRt = seatT as RectTransform ?? seatT.gameObject.AddComponent<RectTransform>();
            }

            if (pew != null)
            {
                if (pew.backgroundRect == null && bgT != null)
                    pew.backgroundRect = bgT as RectTransform;
                try { pew.ResetToChurchArtDefaults(); }
                catch { /* soft */ }
            }

            if (church != null)
            {
                if (church.churchBackgroundImage == null) church.churchBackgroundImage = bgImg;
                if (church.pewLayout == null) church.pewLayout = pew;
                if (church.pewSeatLayer == null) church.pewSeatLayer = seatRt;
                churchUI = church;
            }
            else
            {
                // SomersetChurchUI without ChurchStage alias (rare Downloads partial).
                var somersetOnly = canvas.GetComponent<SomersetChurchUI>();
                if (somersetOnly != null)
                {
                    if (somersetOnly.churchBackgroundImage == null) somersetOnly.churchBackgroundImage = bgImg;
                    if (somersetOnly.pewLayout == null) somersetOnly.pewLayout = pew;
                    if (somersetOnly.pewSeatLayer == null) somersetOnly.pewSeatLayer = seatRt;
                    churchUI = somersetOnly;
                }
            }

            if (split != null)
            {
                if (split.pewLayout == null) split.pewLayout = pew;
                if (split.townGridContainer == null) split.townGridContainer = seatRt;
                townUI = split;
            }

            // tip: fix-gameloop-exception-cs0246 — HUD_Bar soft-fail uses System.Exception (CS0246).
            // tip: fix-church-backdrop-seats — HUD_Bar required for March/Dice/Warband wire after Safe Mode.
            try
            {
                Transform hud = canvas.transform.Find("HUD_Bar");
                if (hud == null)
                {
                    var churchForHud = canvas.GetComponent<SomersetChurchUI>()
                                       ?? (SomersetChurchUI)canvas.GetComponent<ChurchStageUIController>();
                    if (churchForHud != null)
                        churchForHud.EnsureHudBar();
                    else if (church != null)
                        church.EnsureHudBar();
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] EnsureChurchStageRoots HUD_Bar soft-fail: " + ex.Message);
            }

            // Also attach StageParallax on named stage roots (Missing Script safe via AddComponent).
            TryEnsureStageParallax(canvas);
            TryEnsureStageParallax(GameObject.Find("SomersetChurch"));
            TryEnsureStageParallax(GameObject.Find("ChurchStage"));
            TryEnsureStageParallax(GameObject.Find("Churchyard"));
            TryEnsureStageParallax(battlefieldArenaObj);
            TryEnsureStageParallax(GameObject.Find("BattlefieldArena"));

            MainMenuUI.EnsureEventSystem();
        }

        static void TryEnsureStageParallax(GameObject go)
        {
            if (go == null) return;
            if (go.GetComponent<StageParallaxController>() == null)
                go.AddComponent<StageParallaxController>();
        }

        private System.Collections.IEnumerator PopulateTownSeatsNextFrame()
        {
            yield return null;
            Canvas.ForceUpdateCanvases();

            if (rngGenerator == null) rngGenerator = FindFirstObjectByType<TownRNGGenerator>();
            if (currentTownPool == null || currentTownPool.Count == 0)
            {
                if (rngGenerator != null)
                    currentTownPool = rngGenerator.GenerateNewRunTown();
            }

            var church = ResolveChurchUI();
            if (church != null && church.pewSeatLayer != null)
                church.PopulatePews(currentTownPool);
            else if (townUI != null)
                townUI.PopulateTownGrid(currentTownPool);
            else
                church?.PopulatePews(currentTownPool);

            townUI?.UpdateHUD();
            church?.RefreshHUD();
            // tip: upgrade-hud — +1 free stakes roll each night; unused rolls stack.
            DiceManager.Ensure().GrantTownPhaseFreeRoll();
            townUI?.UpdateHUD();
            // Master Spec: redraw veteran ★ after Next Night / StartTownRecruitPhase.
            RedrawVeteranStarIcons();
        }

        public void StartBattlePhase()
        {
            if (TryBlockPausedTownAction("March")) return;

            MainMenuUI.Instance?.HideMenu();
            var church = ResolveChurchUI();

            if (recruitedParty == null || recruitedParty.Count == 0)
            {
                Debug.Log("[DemonKnight] MARCH blocked — hire at least one recruit first (party empty).");
                DemonKnightCompatApi.FlashMarchBlocked(church, "Hire at least one soul before March to War.");
                return;
            }

            // tip: march-sprite-highlight — create the engine at runtime; do not block March when it can be created.
            if (EnsureBattleEngineReady() == null)
            {
                Debug.LogError("[DemonKnight] MARCH blocked — AutoBattlerEngine missing in scene.");
                return;
            }

            // tip: scout-sell-battle-pews — war message + Begin Battle button before auto-combat.
            church?.CloseAllModals();
            DraftCapRewards.OnMarchStart(this);
            WarMarchConfirmUI.Ensure().Present(
                BuildWarMarchMessage(),
                BeginConfirmedBattle);
        }

        string BuildWarMarchMessage()
        {
            int wave = battleEngine != null ? Mathf.Max(1, battleEngine.currentBattleNumber) : 1;
            int night = Mathf.Max(1, currentNight);
            int n = recruitedParty != null ? recruitedParty.Count : 0;
            int thieves = ThiefTaxSystem.CountLivingThieves(currentTownPool, recruitedParty);
            int rate = ThiefTaxSystem.StealPerTickFor(runDifficulty);
            string thiefLine = thieves > 0
                ? (ThiefTaxSystem.CanInfectionMultiply(currentTownPool, recruitedParty)
                    ? $"\nPickpockets active — {thieves} thief(ves) steal {rate}g every 20s. The red flash only shows where a thief is. Scout to arrest (+15g). A kill also removes that thief. After a steal, each remaining recruiter can still infect a new thief."
                    : $"\nPickpockets active — {thieves} thief(ves) steal {rate}g every 20s. The thief infection has stopped. Remaining thieves still steal until they die.")
                : "\nParish Safe (+25g at Wave Start).";
            return $"Night {night} · Wave {wave}\n"
                   + $"Your warband of {n} marches into the rainy churchyard.\n"
                   + "Steel yourselves — the horde answers no mercy."
                   + thiefLine;
        }

        void BeginConfirmedBattle()
        {
            var church = ResolveChurchUI();
            if (recruitedParty == null || recruitedParty.Count == 0)
            {
                DemonKnightCompatApi.FlashMarchBlocked(church, "Hire at least one soul before March to War.");
                return;
            }
            if (EnsureBattleEngineReady() == null) return;

            lastEarlyStartBonusGold = 0;
            if (GetRemainingTime() >= EarlyStartRemainSeconds)
            {
                lastEarlyStartBonusGold = EarlyStartBonusGold;
                if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
                if (townUI != null)
                {
                    townUI.playerGold += EarlyStartBonusGold;
                    NoteGoldEarned(EarlyStartBonusGold);
                    townUI.UpdateHUD();
                }
            }

            // Snapshot parish safety; tick steal already ran during town.
            ThiefTaxSystem.ApplyMarchTax(this, runDifficulty);

            isTimerRunning = false;
            churchIntroOpen = false;
            parishHelpOpen = false;
            currentPhase = GamePhase.AutoBattle;
            // Every wave that starts MUST end with a pew disband (win or lose).
            mustDisbandPartyAfterCurrentWave = true;
            // tip: fix-night-wave-hud-progression — show calendar Night + combat Wave independently.
            RefreshNightHUD();
            church?.SetNight(currentNight);
            // Snapshot before March (pre-disband). Wave-end EnsureDisbanded overwrites this.
            AutosaveWarband();
            if (townCanvasObj != null) townCanvasObj.SetActive(false);
            // tip: fight-video-after-march — arena and visualizer must exist before video Play and the first-frame wait.
            EnsureBattlefieldArenaActive();
            battleEngine?.EnsureBattleHosts();
            DemonKnightCompatApi.PrepareBattlefield();
            try
            {
                SceneBackgroundApplier.InvalidateCache();
                BattleGoodEvilSpritePoolApplier.InvalidateCache();
                var viz = BattlefieldVisualizer.Instance
                          ?? FindFirstObjectByType<BattlefieldVisualizer>();
                viz?.ResolveArenaBindings();
                // tip: battle-zoom-out — zoom out so FRONT/BACK rows and the churchyard BG fit.
                viz?.FitBattleCamera();
            }
            catch { /* soft */ }
            try { BattleCombatLegendHUD.Ensure()?.ShowForBattle(); }
            catch { /* soft */ }
            Debug.Log($"[DemonKnight] MARCH TO WAR — party {recruitedParty.Count}, wave {battleEngine.currentBattleNumber}.");
            // tip: fight-video-start-order — scene and first video frame before combat.
            StartCoroutine(StartBattleAfterVideoReady(recruitedParty));
        }

        void EnsureBattlefieldArenaActive()
        {
            if (battlefieldArenaObj == null)
                battlefieldArenaObj = BattlefieldVisualizer.EnsureBattlefieldArena();
            if (battlefieldArenaObj != null && !battlefieldArenaObj.activeSelf)
                battlefieldArenaObj.SetActive(true);
        }

        System.Collections.IEnumerator StartBattleAfterVideoReady(List<RecruitInstance> party)
        {
            EnsureBattlefieldArenaActive();
            battleEngine?.EnsureBattleHosts();
            var viz = BattlefieldVisualizer.Instance
                      ?? FindFirstObjectByType<BattlefieldVisualizer>();
            // tip: battle-moves-after-wave1 — wave 2+ must wait on a fresh first frame,
            // then unlock combat even if ResolveArenaBindings restarts the player.
            viz?.ArmBattleVideoStartGate();
            viz?.ApplyVideoBackground();
            float waited = 0f;
            const float timeout = 2.5f;
            while (viz != null && viz.BattleVideoWaitingForFirstFrame && waited < timeout)
            {
                waited += Time.unscaledDeltaTime;
                yield return null;
            }
            if (viz != null && viz.BattleVideoWaitingForFirstFrame)
            {
                Debug.LogWarning("[DemonKnight] Battle video first frame timed out — fight starts.");
                viz.ReleaseBattleVideoStartGate();
            }
            if (battleEngine != null)
                battleEngine.StartAutoBattle(party);
        }

        public float GetRemainingTime() => currentTimer;

        public void AddTownTimeBonus(float seconds)
        {
            currentTimer = Mathf.Min(600f, currentTimer + seconds);
            townTimeLimit = Mathf.Min(600f, townTimeLimit + seconds);
        }

        void TickTownThieves()
        {
            if (currentPhase != GamePhase.TownRecruit) return;
            if (!isTimerRunning && !disableTownTimer) { /* still tick while clock runs or hourglass */ }
            thiefStealAccum += Time.deltaTime;
            if (thiefStealAccum < ThiefTaxSystem.StealIntervalSeconds) return;
            thiefStealAccum = 0f;
            ThiefTaxSystem.TickSteal(this);
        }

        public int CountDeployedMarchers()
        {
            int n = 0;
            if (recruitedParty == null) return 0;
            for (int i = 0; i < recruitedParty.Count; i++)
            {
                var r = recruitedParty[i];
                if (r != null && r.isDeployed) n++;
            }
            return n;
        }

        public string BuildVictoryLedger(int survivors, int survivorStars, bool flawless, bool parishSafe, int deployed)
        {
            int underSlots = Mathf.Max(0, EffectiveFrontlineSize - Mathf.Max(0, deployed));
            int under = underSlots * UnderdogBonusPerSlotGold;
            int survGold = survivors * SurvivorBountyGold + survivorStars * SurvivorStarBonusGold;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("<b>VICTORY GOLD LEDGER</b>");
            sb.AppendLine();
            sb.AppendLine($"Base Wave Victory: +{WaveVictoryGold}g");
            sb.AppendLine($"Survivors: +{survGold}g    ({survivors}×{SurvivorBountyGold}g  +  {survivorStars}★×{SurvivorStarBonusGold}g)");
            if (flawless)
                sb.AppendLine($"Flawless Wave: +{FlawlessWaveBonusGold}g    +1★ to 1 survivor");
            else
                sb.AppendLine("<color=#888888>Flawless Wave: +0g    (need 0 warband deaths)</color>");
            if (parishSafe)
                sb.AppendLine($"Safe Parish: +{SafeParishBonusGold}g");
            else
                sb.AppendLine("<color=#888888>Safe Parish: +0g    (thieves still in church at March)</color>");
            if (under > 0)
                sb.AppendLine($"Underdog: +{under}g    ({underSlots} empty slot{(underSlots == 1 ? "" : "s")})");
            else
                sb.AppendLine($"<color=#888888>Underdog: +0g    (deployed a full {EffectiveFrontlineSize})</color>");
            if (lastEarlyStartBonusGold > 0)
                sb.AppendLine($"Early Start: +{lastEarlyStartBonusGold}g");
            lastVictoryLedgerText = sb.ToString();
            return lastVictoryLedgerText;
        }

        public int ComputeVictoryGoldTotal(int survivors, int survivorStars, bool flawless, bool parishSafe, int deployed)
        {
            int underSlots = Mathf.Max(0, EffectiveFrontlineSize - Mathf.Max(0, deployed));
            int gold = WaveVictoryGold
                       + survivors * SurvivorBountyGold
                       + survivorStars * SurvivorStarBonusGold
                       + (flawless ? FlawlessWaveBonusGold : 0)
                       + (parishSafe ? SafeParishBonusGold : 0)
                       + underSlots * UnderdogBonusPerSlotGold;
            return gold;
        }

        /// <summary>
        /// tip: no-gold-on-wipe — a lost or wiped wave pays no wave gold.
        /// Win path stays on <see cref="ComputeVictoryGoldTotal"/>.
        /// </summary>
        public int ComputeLossGoldTotal()
        {
            return 0;
        }

        /// <summary>
        /// tip: no-gold-on-wipe — Early Start +15g stays only when the wave is won.
        /// A loss or wipe returns that start bonus so the lost wave pays no gold.
        /// </summary>
        public int ReclaimEarlyStartBonusIfWaveLost()
        {
            int bonus = Mathf.Max(0, lastEarlyStartBonusGold);
            lastEarlyStartBonusGold = 0;
            if (bonus <= 0) return 0;
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            if (townUI != null)
            {
                townUI.playerGold = Mathf.Max(0, townUI.playerGold - bonus);
                townUI.UpdateHUD();
            }
            var church = ResolveChurchUI();
            church?.SyncGoldFromTownUI();
            church?.RefreshHUD();
            Debug.Log($"[DemonKnight] Wave lost — reclaimed Early Start {bonus}g.");
            return bonus;
        }

        public RecruitInstance RollKingsDraft()
        {
            int night = Mathf.Max(1, currentNight);
            float roll = Random.value;
            UnitType type;
            int stars;
            string name;
            bool named = false;
            if (night <= 3)
            {
                if (roll < 0.60f) { type = UnitType.Warrior; stars = 1; name = "Veteran Warrior"; }
                else if (roll < 0.90f) { type = UnitType.Knight; stars = 0; name = "Knight"; }
                else { type = UnitType.Warrior; stars = 1; name = PickNamedHero(); named = true; }
            }
            else if (night <= 6)
            {
                if (roll < 0.35f) { type = UnitType.Warrior; stars = 2; name = "Veteran Warrior"; }
                else if (roll < 0.80f) { type = UnitType.Knight; stars = 1; name = "Knight"; }
                else { type = UnitType.Knight; stars = 1; name = PickNamedHero(); named = true; }
            }
            else
            {
                if (roll < 0.40f) { type = UnitType.Knight; stars = 2; name = "Knight"; }
                else if (roll < 0.85f) { type = UnitType.Knight; stars = 2; name = PickNamedHero(); named = true; }
                else { type = UnitType.Knight; stars = 3; name = "Relic Guard"; named = true; }
            }

            var hero = new RecruitInstance
            {
                unitID = "draft_" + Random.Range(100000, 999999) + "_" + Random.Range(100, 999),
                characterName = name,
                unitType = type,
                maxHealth = type == UnitType.Knight ? 130 : 55,
                attackDamage = type == UnitType.Knight ? 16 : 8,
                attackSpeed = type == UnitType.Knight ? 1.8f : 1.4f,
                assignedRole = type == UnitType.Peasant ? CombatRole.BacklineRanged : CombatRole.FrontlineTank,
                intelTierUnlocked = 3,
                isScouted = true,
                isDraftHero = true,
                persistsUntilKilled = true,
                veteranRank = stars,
                victoryStars = stars,
                lastHirePaidGold = 0,
                isDeployed = true,
                potentialMultiplier = named ? 1.35f : 1.1f
            };
            pendingKingsDraft = hero;
            kingsDraftOpened = false;
            return hero;
        }

        static string PickNamedHero()
        {
            string[] names =
            {
                "Sir Bors", "Lady Lynette", "Owen the Red", "Mira of the Ford",
                "Gareth Ash", "Elaine Cart", "Pellinore Pike", "Nimue's Squire"
            };
            return names[Random.Range(0, names.Length)];
        }

        public bool TryAcceptKingsDraft(out string fail)
        {
            fail = null;
            if (pendingKingsDraft == null) { fail = "No draft card."; return false; }
            if (currentTownPool == null) currentTownPool = new List<RecruitInstance>();
            pendingKingsDraft.isDeployed = true;
            pendingKingsDraft.isDraftHero = true;
            pendingKingsDraft.persistsUntilKilled = true;
            if (recruitedParty == null) recruitedParty = new List<RecruitInstance>();
            int deployed = CountDeployedMarchers();
            // tip: row-attack-defense — draft hero marches whenever a battle slot remains (48), not only under 6.
            // tip: draft-cap-rewards — hard warband cap still applies.
            if (deployed < StageLayoutProfile.PlayerBattleCount && !DraftCapRewards.IsWarbandFull())
                recruitedParty.Add(pendingKingsDraft);
            else
                currentTownPool.Add(pendingKingsDraft);
            pendingKingsDraft = null;
            kingsDraftOpened = true;
            AutosaveWarband();
            return true;
        }

        public bool TrySalvageKingsDraft()
        {
            if (pendingKingsDraft == null) return false;
            if (townUI == null) townUI = FindFirstObjectByType<TownSplitUIController>();
            if (townUI != null)
            {
                townUI.playerGold += KingsDraftSalvageGold;
                NoteGoldEarned(KingsDraftSalvageGold);
                townUI.UpdateHUD();
            }
            pendingKingsDraft = null;
            kingsDraftOpened = true;
            AutosaveWarband();
            return true;
        }

        public bool TrySwapKingsDraft(string unitId, out string fail)
        {
            fail = null;
            if (pendingKingsDraft == null) { fail = "No draft card."; return false; }
            RecruitInstance drop = null;
            if (currentTownPool != null)
                drop = currentTownPool.Find(r => r != null && r.unitID == unitId);
            if (drop == null && recruitedParty != null)
                drop = recruitedParty.Find(r => r != null && r.unitID == unitId);
            if (drop == null) { fail = "Pick a unit to swap."; return false; }
            if (currentTownPool != null) currentTownPool.Remove(drop);
            if (recruitedParty != null) recruitedParty.Remove(drop);
            return TryAcceptKingsDraft(out fail);
        }
    }

    // ===== DA-59 EMBEDDED StageParallaxController (Force Sync nuclear — do not remove) =====
    // tip: full-script-tree-sync — StageParallaxController body lives HERE; named thin MonoScript at Systems/StageParallaxController.cs
    // tip: fix-church-missing-scripts — partial + named MonoScript so scene Behaviours stop Missing Script after Force Sync.
    /// <summary>
    /// Master Spec Phase 4 — parallax scroll/sway + atmosphere FX from StageLayoutProfile.
    /// Attach to Church stage root and/or Churchyard/Battlefield arena root.
    /// Also hosts a 0.15s micro-screen-shake used on Legend fuse, boss wave, and fatal blows.
    /// </summary>
    [DisallowMultipleComponent]
    public partial class StageParallaxController : MonoBehaviour
    {
        public static StageParallaxController Instance { get; private set; }

        [Tooltip("Defaults to Resources/StageLayoutProfile.")]
        public StageLayoutProfile profile;

        readonly List<LayerRuntime> layers = new List<LayerRuntime>();
        Transform layerRoot;
        ParticleSystem rainFx;
        Image lightningFlash;
        readonly List<Component> candleLights = new List<Component>();
        readonly List<SpriteRenderer> candleSprites = new List<SpriteRenderer>();

        Vector3 shakeOrigin;
        bool shaking;
        float shakeTimer;
        const float ShakeDuration = 0.15f;
        const float ShakeMagnitude = 0.12f;

        class LayerRuntime
        {
            public StageParallaxLayer data;
            public Transform transform;
            public SpriteRenderer sr;
            public RawImage uiImage;
            public Vector3 basePos;
            public Vector2 uvOffset;
            public Material runtimeMat;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Bootstrap()
        {
            // Ensure at least one controller exists near town / battlefield when Play starts.
            if (Object.FindFirstObjectByType<StageParallaxController>() != null) return;
            var host = new GameObject("StageParallaxController");
            host.AddComponent<StageParallaxController>();
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            // tip: fix-church-enter-remap-reload — Load must not throw / flood; stand-in OK until Remap.
            try
            {
                if (profile == null) profile = StageLayoutProfile.Load();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StageParallax StageLayoutProfile.Load soft-fail: " + ex.Message);
            }
            shakeOrigin = transform.localPosition;
            try { RebuildFromProfile(); }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StageParallax RebuildFromProfile soft-fail: " + ex.Message);
            }
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
            foreach (var layer in layers)
            {
                if (layer.runtimeMat != null)
                    Destroy(layer.runtimeMat);
            }
        }

        void Update()
        {
            float dt = Time.deltaTime;
            TickLayers(dt);
            TickCandles(dt);
            TickLightning(dt);
            TickShake(dt);
        }

        /// <summary>0.15s micro-screen-shake — Legend fuse / boss wave / fatal blow.</summary>
        public static void MicroShake()
        {
            var c = Instance ?? Object.FindFirstObjectByType<StageParallaxController>();
            if (c == null)
            {
                var cam = Camera.main;
                if (cam != null)
                {
                    c = cam.GetComponent<StageParallaxController>();
                    if (c == null) c = cam.gameObject.AddComponent<StageParallaxController>();
                }
            }
            c?.BeginShake();
            // Also nudge every other controller in scene (church + churchyard).
            foreach (var other in Object.FindObjectsByType<StageParallaxController>(FindObjectsSortMode.None))
            {
                if (other != null && other != c) other.BeginShake();
            }
        }

        public void BeginShake()
        {
            if (!shaking) shakeOrigin = transform.localPosition;
            shaking = true;
            shakeTimer = ShakeDuration;
        }

        public void RebuildFromProfile()
        {
            // tip: fix-enter-church-menu-loop — never throw if SoftPromote StageLayout Missing Script.
            try
            {
                if (profile == null) profile = StageLayoutProfile.Load();
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StageParallax Load soft-fail: " + ex.Message);
                profile = null;
            }
            if (profile == null) return;
            try { profile.EnsureSlotCounts(); }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] StageParallax EnsureSlotCounts soft-fail: " + ex.Message);
                profile = null;
                return;
            }

            if (layerRoot != null) Destroy(layerRoot.gameObject);
            layers.Clear();
            candleLights.Clear();
            candleSprites.Clear();

            layerRoot = new GameObject("ParallaxLayers").transform;
            layerRoot.SetParent(transform, false);
            layerRoot.SetAsFirstSibling();

            if (profile.parallaxLayers != null)
            {
                for (int i = 0; i < profile.parallaxLayers.Count; i++)
                {
                    var data = profile.parallaxLayers[i];
                    if (data == null) continue;
                    SpawnLayer(data, i);
                }
            }

            ConfigureRain(profile.enableRainFX);
            ConfigureLightning(profile.enableLightningFlashes);
            ConfigureCandles(profile.enableCandleFlicker);
        }

        void SpawnLayer(StageParallaxLayer data, int index)
        {
            var go = new GameObject(string.IsNullOrEmpty(data.layerName) ? $"Parallax_{index}" : data.layerName);
            go.transform.SetParent(layerRoot, false);
            var rt = new LayerRuntime
            {
                data = data,
                transform = go.transform,
                basePos = new Vector3(data.scrollSpeed.x * 0f, data.scrollSpeed.y * 0f, 0f)
            };

            // Prefer SpriteRenderer for world stages; fall back to UI RawImage under a Canvas.
            var canvas = GetComponentInParent<Canvas>();
            if (canvas != null && canvas.renderMode != RenderMode.WorldSpace)
            {
                var img = go.AddComponent<RawImage>();
                img.color = data.layerTint;
                img.raycastTarget = false;
                if (data.layerSprite != null && data.layerSprite.texture != null)
                {
                    img.texture = data.layerSprite.texture;
                    var mat = new Material(Shader.Find("UI/Default"));
                    img.material = mat;
                    rt.runtimeMat = mat;
                }
                var rect = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                rt.uiImage = img;
            }
            else
            {
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = data.layerSprite;
                sr.color = data.layerTint;
                sr.sortingOrder = data.sortingOrder;
                rt.sr = sr;
            }

            go.transform.localPosition = rt.basePos;
            layers.Add(rt);
        }

        void TickLayers(float dt)
        {
            float time = Time.time;
            for (int i = 0; i < layers.Count; i++)
            {
                var layer = layers[i];
                if (layer?.data == null || layer.transform == null) continue;
                var d = layer.data;
                layer.uvOffset += d.scrollSpeed * dt;
                Vector2 sway = new Vector2(
                    Mathf.Sin(time * d.swayFrequency + i) * d.swayAmplitude.x,
                    Mathf.Cos(time * d.swayFrequency * 0.85f + i * 0.7f) * d.swayAmplitude.y);
                Vector3 pos = layer.basePos + new Vector3(sway.x, sway.y, 0f);
                // Position scroll (seamless-ish wrap for world sprites).
                pos.x += Mathf.Repeat(layer.uvOffset.x, 20f) - 10f;
                pos.y += Mathf.Repeat(layer.uvOffset.y, 12f) - 6f;
                layer.transform.localPosition = pos;

                if (layer.uiImage != null && layer.uiImage.texture != null)
                {
                    // UV scroll via uvRect when possible.
                    var uv = layer.uiImage.uvRect;
                    uv.x = Mathf.Repeat(layer.uvOffset.x * 0.05f, 1f);
                    uv.y = Mathf.Repeat(layer.uvOffset.y * 0.05f, 1f);
                    layer.uiImage.uvRect = uv;
                }
            }
        }

        void ConfigureRain(bool enable)
        {
            if (rainFx != null)
            {
                Destroy(rainFx.gameObject);
                rainFx = null;
            }
            if (!enable) return;

            var go = new GameObject("RainFX");
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, 4f, 0f);
            rainFx = go.AddComponent<ParticleSystem>();
            var main = rainFx.main;
            main.startLifetime = 0.9f;
            main.startSpeed = 8f;
            main.startSize = 0.05f;
            main.startColor = new Color(0.7f, 0.8f, 0.95f, 0.55f);
            main.maxParticles = 400;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var emission = rainFx.emission;
            emission.rateOverTime = 120f;
            var shape = rainFx.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(14f, 0.2f, 1f);
            var vel = rainFx.velocityOverLifetime;
            vel.enabled = true;
            vel.x = new ParticleSystem.MinMaxCurve(-0.5f, 0.5f);
            vel.y = new ParticleSystem.MinMaxCurve(-6f, -10f);
            rainFx.Play();
        }

        float lightningTimer = 3f;
        void ConfigureLightning(bool enable)
        {
            if (lightningFlash != null)
            {
                Destroy(lightningFlash.gameObject);
                lightningFlash = null;
            }
            if (!enable) return;

            var canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                // World flash via SpriteRenderer
                var go = new GameObject("LightningFlash");
                go.transform.SetParent(transform, false);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = WhiteSprite();
                sr.color = new Color(1f, 1f, 1f, 0f);
                sr.sortingOrder = 500;
                go.transform.localScale = new Vector3(40f, 24f, 1f);
                lightningWorld = sr;
            }
            else
            {
                var go = new GameObject("LightningFlash", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                go.transform.SetParent(canvas.transform, false);
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                lightningFlash = go.GetComponent<Image>();
                lightningFlash.color = new Color(1f, 1f, 1f, 0f);
                lightningFlash.raycastTarget = false;
            }
            lightningTimer = Random.Range(2.5f, 5.5f);
        }

        SpriteRenderer lightningWorld;

        void TickLightning(float dt)
        {
            if (lightningFlash == null && lightningWorld == null) return;
            lightningTimer -= dt;
            if (lightningTimer > 0f) return;
            lightningTimer = Random.Range(3f, 7f);
            StartCoroutine(LightningPulse());
        }

        IEnumerator LightningPulse()
        {
            for (int i = 0; i < 2; i++)
            {
                SetLightningAlpha(0.55f);
                yield return new WaitForSeconds(0.04f);
                SetLightningAlpha(0f);
                yield return new WaitForSeconds(0.05f);
            }
            SetLightningAlpha(0.35f);
            yield return new WaitForSeconds(0.06f);
            SetLightningAlpha(0f);
        }

        void SetLightningAlpha(float a)
        {
            if (lightningFlash != null)
            {
                var c = lightningFlash.color;
                c.a = a;
                lightningFlash.color = c;
            }
            if (lightningWorld != null)
            {
                var c = lightningWorld.color;
                c.a = a;
                lightningWorld.color = c;
            }
        }

        void ConfigureCandles(bool enable)
        {
            foreach (var sr in candleSprites)
                if (sr != null) Destroy(sr.gameObject);
            candleSprites.Clear();
            candleLights.Clear();
            if (!enable) return;

            // tip: battleground-yellow-boxes — solid SoftQuad candles look like yellow debug boxes
            // on the battleground. Spawn them only when showDebugCandleSprites is on.
            bool spawnDebugSprites = profile != null && profile.showDebugCandleSprites;

            // Up to 4 candle flickers along the stage.
            for (int i = 0; i < 4; i++)
            {
                var go = new GameObject($"Candle_{i}");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = new Vector3(-4.5f + i * 3f, -1.2f, 0f);

                if (spawnDebugSprites)
                {
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = WhiteSprite();
                    sr.color = new Color(1f, 0.72f, 0.35f, 0.85f);
                    sr.sortingOrder = 40;
                    go.transform.localScale = new Vector3(0.15f, 0.35f, 1f);
                    candleSprites.Add(sr);
                }

                // Optional URP Light2D via reflection (no hard asmdef dependency).
                var lightType = System.Type.GetType(
                    "UnityEngine.Rendering.Universal.Light2D, Unity.RenderPipelines.Universal.Runtime");
                if (lightType != null)
                {
                    var light = go.AddComponent(lightType);
                    candleLights.Add(light);
                    TrySetLightFloat(light, "intensity", 0.8f);
                    TrySetLightColor(light, new Color(1f, 0.7f, 0.35f, 1f));
                }
            }
        }

        void TickCandles(float dt)
        {
            float time = Time.time;
            int n = Mathf.Max(candleSprites.Count, candleLights.Count);
            for (int i = 0; i < n; i++)
            {
                float flicker = 0.75f + 0.25f * Mathf.PerlinNoise(time * 3.5f, i * 1.7f);
                if (i < candleSprites.Count)
                {
                    var sr = candleSprites[i];
                    if (sr != null)
                    {
                        var c = sr.color;
                        c.a = 0.55f + 0.35f * flicker;
                        sr.color = c;
                        sr.transform.localScale = new Vector3(0.15f * flicker, 0.35f * flicker, 1f);
                    }
                }
                if (i < candleLights.Count && candleLights[i] != null)
                    TrySetLightFloat(candleLights[i], "intensity", 0.5f + 0.6f * flicker);
            }
        }

        void TickShake(float dt)
        {
            if (!shaking) return;
            shakeTimer -= dt;
            if (shakeTimer <= 0f)
            {
                shaking = false;
                transform.localPosition = shakeOrigin;
                return;
            }
            float damp = shakeTimer / ShakeDuration;
            Vector2 offset = Random.insideUnitCircle * ShakeMagnitude * damp;
            transform.localPosition = shakeOrigin + new Vector3(offset.x, offset.y, 0f);
        }

        static void TrySetLightFloat(Component light, string prop, float value)
        {
            if (light == null) return;
            var p = light.GetType().GetProperty(prop);
            if (p != null && p.CanWrite) p.SetValue(light, value);
        }

        static void TrySetLightColor(Component light, Color color)
        {
            if (light == null) return;
            var p = light.GetType().GetProperty("color");
            if (p != null && p.CanWrite) p.SetValue(light, color);
        }

        static Sprite s_white;
        static Sprite WhiteSprite()
        {
            if (s_white != null) return s_white;
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var px = new Color[16];
            for (int i = 0; i < 16; i++) px[i] = Color.white;
            tex.SetPixels(px);
            tex.Apply();
            s_white = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);
            return s_white;
        }

        /// <summary>Ensure controllers on known church / battlefield roots.</summary>
        public static void EnsureOnStageRoots()
        {
            TryAttach(GameObject.Find("SomersetChurch"));
            TryAttach(GameObject.Find("ChurchStage"));
            TryAttach(GameObject.Find("BattlefieldArena"));
            TryAttach(GameObject.Find("Churchyard"));
            var loop = GameLoopManager.Instance;
            if (loop != null)
            {
                if (loop.townCanvasObj != null) TryAttach(loop.townCanvasObj);
                if (loop.battlefieldArenaObj != null) TryAttach(loop.battlefieldArenaObj);
            }
            EnsureChurchCameraNotBlueClear();
        }

        /// <summary>
        /// tip: enter-church-pool-stage / fix-church-stage-visuals / fix-church-blue-chardb —
        /// Enter Church succeeded but stage showed Unity default blue clear.
        /// Force a dark church clear on every active camera (SolidColor / Skybox / Depth).
        /// SoftPromote Persist strings untouched.
        /// </summary>
        public static void EnsureChurchCameraNotBlueClear()
        {
            try
            {
                var cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
                foreach (var cam in cams)
                {
                    if (cam == null || !cam.isActiveAndEnabled) continue;
                    Color c = cam.backgroundColor;
                    bool looksDefaultBlue = c.b > 0.35f && c.b > c.r && c.b > c.g;
                    bool needsDark = cam.clearFlags == CameraClearFlags.Skybox
                                     || cam.clearFlags == CameraClearFlags.Depth
                                     || looksDefaultBlue
                                     || cam.clearFlags == CameraClearFlags.SolidColor;
                    // tip: enter-church-pool-stage — always darken church-phase clears (not only heuristic blue).
                    if (needsDark)
                    {
                        cam.clearFlags = CameraClearFlags.SolidColor;
                        cam.backgroundColor = new Color(0.10f, 0.08f, 0.07f, 1f);
                        if (looksDefaultBlue || cam.clearFlags == CameraClearFlags.Skybox)
                            Debug.Log("[DemonKnight] Church camera clear recolored (was blue/skybox) tip enter-church-pool-stage");
                    }
                }
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] EnsureChurchCameraNotBlueClear: " + ex.Message);
            }
        }

        static void TryAttach(GameObject go)
        {
            if (go == null) return;
            if (go.GetComponent<StageParallaxController>() == null)
                go.AddComponent<StageParallaxController>();
        }
    }

}

