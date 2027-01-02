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
// tip: no-gold-on-wipe — wave loss or warband wipe pays no wave gold; SoftPromote Persist untouched.
// tip: clean-orange-highlight — cleaner dear-friend orange sprite rim; SoftPromote Persist untouched.
// tip: church-alliances-dice — church alliances, color key, thief flash, Negotiate stakes, dice antes; SoftPromote Persist untouched.
// tip: legends-panel — church HUD Legends opens and closes the panel; SoftPromote Persist untouched.
// tip: hud-purse-legends — church HUD shows Royal Gold and the Legends button; SoftPromote Persist untouched.
// tip: hud-horizontal — church HUD bar stretched so labels and buttons stay readable; SoftPromote Persist untouched.
// tip: sprite-hug-highlight — rivalry/friend marks hug the body sprite; SoftPromote Persist untouched.
// tip: march-sprite-highlight — March creates AutoBattlerEngine; sprite outlines; one Force Write menu; SoftPromote Persist untouched.
// tip: church-select-dock — LMB selects, RMB deselects, Left/Right dock only, pews stay put; SoftPromote Persist untouched.
// tip: church-hud-dock — church HUD timer, dice panel, awards, unit-info dock; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: favorite-heart-land — FavoriteHeartBadge compiles from GameDataTypes + HardRestore; SoftPromote Persist untouched.
// tip: battle-alt-turns — living good and evil alternate one unit at a time; SoftPromote Persist untouched.
// tip: victory-hearts — victory layout split + favorite hearts; SoftPromote Persist untouched.
// tip: negotiate-stakes — taller dossier + Negotiate rivalry stakes copy; SoftPromote Persist untouched.
// tip: negotiate-bribe — per-unit Negotiate bribe replaces global Mediate; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — Ensure tip follows Tab 8 playlist; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — Ensure tip follows Awards HUD; purple rivalry covers stay; SoftPromote Persist untouched.
// tip: rivalry-highlight — Ensure tip follows purple rivalry covers; SoftPromote Persist untouched.
// tip: upgrade-hud — Ensure tip follows Awards HUD; SoftPromote Persist untouched.
// tip: battle-attack-leap — Ensure tip follows attack leaps; SoftPromote Persist untouched.
// tip: battle-dice-turns — Ensure tip follows sequential dice battle turns; SoftPromote Persist untouched.
// tip: victory-leaderboard — Ensure tip follows victory leaderboard overlay; SoftPromote Persist untouched.
// tip: victory-panel-spacing — Ensure tip follows spaced victory screens; SoftPromote Persist untouched.
// tip: tab7-battle-custom-frames — Force Sync must land CombatPresentationPlayer using System / System.StringComparison; SoftPromote Persist untouched.
// tip: tab7-stringcomparison-cs0103 — CombatPresentationPlayer using System / System.StringComparison CS0103; SoftPromote Persist untouched.
// tip: tab7-action1-battle — Peasant Tab 7 Action 1 plays in battle; Tab 7 beats Tab 6; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — BACK volley / FRONT defend; SoftPromote Persist untouched.
// tip: tab7-play-basic-attack — Tab 7 Peasant basic_attack_1 plays in battle; SoftPromote Persist untouched.
// tip: tab7-fps-time-grid — Tab 7 slot animator FPS + time grid + frame hold seconds; SoftPromote Persist untouched.
// tip: tab7-timeline-preview — Tab 7 Editor preview anim+SFX; SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — CombatTimelineKeyframe.vfxDuration CS1061; SoftPromote Persist untouched.
// tip: tab7-architect-window-land — Force Sync lands 7-tab Architect + Tab 7 Combat Timeline; SoftPromote Persist untouched.
// tip: tab7-vfxduration-cs1061 — CombatTimelineKeyframe.vfxDuration CS1061; SoftPromote Persist untouched.
// tip: architect-tab7-combat-timeline — Tab 7 combat timeline + battle runtime; SoftPromote Persist untouched.
// tip: keyboard-selector — WASD/arrows pew/unit selector; SoftPromote Persist untouched.
// tip: warband-intel-thief — warband gates match church + Full Report THIEF; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-battle-facing-apply — successor of tipladder-church-lambda-pin; SoftPromote Persist never FORCE overwrite.
// tip: intel-unlock-stat-gates — Scout=HP/ATK; Investigate=traits; Full Report=potential; SoftPromote Persist untouched.
// tip: dice-three-strike-bets — 3 busts lock ante per wave; bet steps 5/20/50g; SoftPromote Persist untouched.
// tip: investigate-potential-band — Investigate=traits+Potential band; Full Report=exact Full Potential; SoftPromote Persist untouched.
// tip: survive-wave-gold — wave survivors +20g each (was +10); SoftPromote Persist untouched.
// tip: character-db-editor-cs0246 — StageLayoutProfileEnsure resolves ArthurianCharacterDatabaseEditor by name so a missing helper does not CS0246; SoftPromote Persist untouched.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Reflection;
using ArthurianAutobattler;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Ensures Assets/Resources/StageLayoutProfile.asset exists with 48/48/20 slots (12×4 pews).
/// Profile SO bodies live as partial in GameDataTypes; classic MonoScripts are named files
/// (tip force-profile-monoscript-remap). Prefer named MonoScript m_Script remap (fileID 11500000).
/// SoftPromote Persist unchanged.
///
/// ALSO: chicken-egg escape from architect-breakglass-hosts. This file is Force-Synced via
/// tip SHA (not HardTip host overwrite). OnLoad pulls tip PackageVersion/Sync/Bootstrap/Architect
/// from raw@main when disk is still breakglass — then wipes Pose_/Outfit_/Head_ library residue
/// and imports Assets/Art/Spliced/Sprite into ModularSpriteLibrary.
/// </summary>
public static class ArthurianStageLayoutProfileEnsure
{
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef HardWrite FULL Editor tip (Arthurian menus without Assembly-CSharp-Editor); SoftPromote Persist untouched.

    const string AssetPath = "Assets/Resources/StageLayoutProfile.asset";
    const string Repo = "airizarry9938/DemonKnight";
    const string RawBase = "https://raw.githubusercontent.com/" + Repo + "/";
        // tip: fix-tipescape-sync-pair — TipLadder Sync+TipEscape atomic pair + TipEscape-local MenuLessSyntaxOk (CS0117); SoftPromote Persist untouched.
        // tip: fix-tipescape-chardbpath-cs0128 — TipEscape DiskNeedsEscape rename charDbPath/charDefPath (CS0128); SoftPromote Persist untouched.
        // tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
        // tip: enter-church-pool-stage — TipLadder TownRNG+church+thin CharDB; SoftPromote Persist untouched.
        // tip: fixmissing-runquiet-api — TipLadder FixMissing+Ensure pair; RunQuiet via reflection (CS0117); SoftPromote Persist untouched.
        // tip: safe-mode-cs0260-escape — empty Character* + asmdef Safe Mode escape; SoftPromote Persist untouched.
        // tip: hard-gdt-partial-seal — prior Seal (menus never ran in Safe Mode). SoftPromote Persist untouched.
    // tip: hard-gdt-partial-land — prior TipLadder GDT-before-Character* (still lost to stale Sync overwrite).
    // tip: fix-chardb-partial — CharacterDatabase/Definition GDT embeds must be partial (CS0260); SoftPromote Persist untouched.
    // tip: fix-church-missing-scripts — church Behaviour Missing Script + named StageParallax/PewSeatHover MonoScripts; SoftPromote Persist untouched.
    // tip: fix-church-stage-visuals — CharDB remap prefer GDT MD4 (not empty stub .cs); SoftPromote Persist untouched.
    // tip: fix-church-blue-chardb — CharacterDatabase Quiet Remap + Ensure MonoScript; SoftPromote Persist untouched.
// tip: arthurian-menu-recovery — SoftPromote Persist strings untouched (Id bumps only); MenuLess companion.
    // tip: fix-enter-church-full-hosts — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-silent-boot — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-trace-force — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-menu-loop — SoftPromote Persist strings untouched (Id bumps only); Enter Church menu-loop.
// tip: fix-parchment-enter-church — parchment Enter Church companion; SoftPromote Persist untouched.
// tip: force-pair-method-def-live — PAIR_METHOD_DEF_LIVE companion; SoftPromote Persist untouched.
    // tip: force-tipescape-ensure-pair — TipEscape+Ensure pair companion; SoftPromote Persist untouched.
    // tip: force-sync-cs1003-fix — Sync CS1003 companion; SoftPromote Persist untouched.
    // tip: force-ensure-quiet-remap-api — RunQuietRemapSynchronous API must land with TipEscape (CS0117 belt); SoftPromote Persist untouched.
    // tip: force-church-enter-hardwrite — Quiet Remap SYNCHRONOUS on Force Sync (not only update defer); TipEscape TipLadder HardWrite FIRST; SoftPromote Persist untouched.
    // tip: force-sync-tip-latch — TipLadder companion; Quiet Remap after domain reload (Force Sync Refresh killed update + stuck EnsureDeferGate);
//   Load skips Resources.LoadAll("") Missing Script flood; parchment EnsureEventSystem on show.
// tip: fix-church-stagelayout-remap — WaitGate QUIET REMAP (RemapAll+Ensure once idle; no poll LogWarning);
    //   church Missing Script StageLayoutProfile after #98 WaitGate SILENT NO-OP left SoftPromote assets broken.
    // tip: fix-menu-eventsystem-raycast — Ensure OnLoad stays DISABLED; prior WaitGate SILENT NO-OP broke church boot.
    // tip: force-gameloop-da59-dead — Ensure OnLoad stays empty; ScheduleEnsureAfterCompile WaitGate RESTORED (spam while busy).
    // tip: force-nuclear-silence-onload — prior emptied Schedule (WaitGate lost); SoftPromote Persist untouched.
    // tip: force-strip-hosts-once — host HardWrite never from Ensure OnLoad; still-busy poll capped hard.
    // tip: force-sync-host-strip-apis — Sync ForceOverwrite FIRST before TipEscape (CS0117).
    // tip: force-escape-strip-autorepair — ALWAYS ForceOverwrite this host (no content-equal skip).
    // tip: force-autorepair-gate-inline — no gate type; ScriptsBusy / EditorApplication.isCompiling only.
    // tip: force-autorepair-gate-editor — prior MenuBootstrap embed (Force Sync stripped → CS0103).
    // tip: force-autorepair-gate-embed — prior PackageVersion embed.
    // tip: force-compile-thrash-kill — Ensure/Remap OnLoad gated until Diagnose or idle 10s; no TipEscape auto.
    // tip: force-compile-loop-halt — write-only-when-broken; typed-Load idle short-circuit; SoftPromote Persist unchanged.
    // tip: force-profile-monoscript-remap — prefer named MonoScript remap (fileID 11500000); GDT partial bodies.
    // tip: battleground-yellow-boxes — SoftPromote Persist companion (yellow SoftQuad candle boxes gated off).
    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
    // tip: fix-architect-layout-editor-gone — multi-class GDT fileID fallback only.
    // tip: hard-gdt-partial-seal — EscapeBreakglass must never overwrite GDT with non-partial (CS0260).
    // tip: tipladder-church-lambda-pin — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
    // tip: architect-tab7-combat-timeline — Tab 7 combat timeline Ensure; SoftPromote Persist untouched.
    const string TipPackageId = "battle-flip-removal";
    
    // tip: intel-unlock-stat-gates — TipLadder Ensure companion intel unlock stat gates; SoftPromote Persist untouched.
    // tip: tipladder-church-lambda-pin — TipEscape TipLadder FIRST HardTip-pin Church (lambda) then GameLoop/UVA/VSB; SoftPromote Persist never FORCE overwrite.
    // tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched.
    // tip: sync-accept-tip-actors — Sync ACCEPT tip UnitVisualActor facing + VictoryStarBadge SetSuppressed; SoftPromote Persist untouched.
    // tip: battle-bg-fullscreen — still+video cover full battleground stage (14×8); SoftPromote Persist untouched.
    // tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched.
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — TipLadder Ensure companion static Tab 6 class slots; SoftPromote Persist untouched.
    // tip: pew-return-stars-night — TipLadder Ensure companion pew return with ★; SoftPromote Persist untouched.
    // tip: timer-auto-march-countdown — TipLadder Ensure companion Horde 0 → 10s auto-march; SoftPromote Persist untouched.
    // tip: trait-rivalry-renames — TipLadder Ensure companion Volunteer/Crusader rivalries; SoftPromote Persist untouched.
    // tip: full-report-traits-gate — TipLadder Ensure companion Full Report traits gate; SoftPromote Persist untouched.
    // tip: train-live-refresh — TipLadder Ensure companion Train live refresh; SoftPromote Persist untouched.
    // tip: warband-panel-intel-gate — TipLadder Ensure companion warband panel intel gate; SoftPromote Persist untouched.
    // tip: warband-pew-persist — TipLadder Ensure companion Tab 6 battle class sprites; SoftPromote Persist untouched.
// tip: fix-manual-facing-buttons — TipLadder Ensure companion Flip Good / Flip Evil; SoftPromote Persist untouched.
    // tip: fix-separate-good-evil-facing — TipLadder Ensure companion independent facing; SoftPromote Persist untouched.
        // tip: fix-battleground-good-faces-east — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: fix-tmp-menu-glyph — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: restore-tryblock-paused-town-action — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: battleground-architect-bg-slot — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: fix-tryblock-paused-town-action — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: fix-church-recruit-inspect — TipLadder Ensure companion; SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — TipLadder Ensure companion; SoftPromote Persist untouched.
    const string SceneBgAssetPath = "Assets/Resources/SceneBackgroundProfile.asset";
    const string ClassPoolAssetPath = "Assets/Resources/ClassSpritePoolProfile.asset";
    const string LegendPewAssetPath = "Assets/Resources/LegendPewPortraitProfile.asset";
    const string BattleGoodEvilAssetPath = "Assets/Resources/BattleGoodEvilSpritePoolProfile.asset";
    // tip: architect-tab7-combat-timeline — Tab 7 live profile battle runtime loads.
    const string CombatPresentationAssetPath = "Assets/Resources/UnitCombatPresentationProfile.asset";
    // tip: fix-church-blue-chardb — CharacterDatabase Resources SO + named MonoScript Quiet Remap.
    const string CharDbAssetPath = "Assets/Resources/Data/CharacterDatabase.asset";
    const string CharDbNamedMono = "Assets/Scripts/Data/CharacterDatabase.cs";
    const string CharDefNamedMono = "Assets/Scripts/Data/CharacterDefinition.cs";
    const string ArtLibPath = "Assets/Art/Modular/ModularSpriteLibrary.asset";
    const string ResLibPath = "Assets/Resources/Art/Modular/ModularSpriteLibrary.asset";
    const string SplicedSpriteFolder = "Assets/Art/Spliced/Sprite";

    static readonly string[] StaleHostMarkers =
    {
        "draft-cap-seat",
        "draft-cap-land",
        "draft-cap-rewards",
        "warband-intel-thief",
        "thieves-tip-compile-pin",
        "tipladder-church-lambda-pin",
        "restore-tryblock-paused-town-action",
        "fixmissing-runquiet-api",
        "safe-mode-cs0260-escape",
        "hard-gdt-partial-seal",
        "hard-gdt-partial-land",
        "hard-gdt-partial-land",
        "force-chardb-partial-gdt",
        "fix-chardb-partial",
        "mainmenuui-full-host",
        "full-script-tree-sync",
        "arthurian-menu-recovery",
        "fix-enter-church-full-hosts",
        "force-tipescape-ensure-pair",
        "force-sync-cs1003-fix",
        "force-ensure-quiet-remap-api",
        "force-church-enter-hardwrite",
        "force-sync-tip-latch",
        "force-sync-tip-latch",
        "force-ensure-waitgate-quiet",
        "fix-church-enter-remap-reload",
        "force-ensure-waitgate-quiet",
        "fix-church-stagelayout-remap",
        "fix-menu-eventsystem-raycast",
        "force-gameloop-da59-dead",
        "force-nuclear-silence-onload",
        "force-disable-tipescape-onload",
        "force-strip-hosts-once",
        "force-sync-host-strip-apis",
        "force-escape-strip-autorepair",
        "force-autorepair-gate-inline",
        "force-autorepair-gate-editor",
        "force-autorepair-gate-embed",
        "force-compile-thrash-kill",
        "force-compile-loop-halt",
        "force-profile-monoscript-remap",
        "battleground-yellow-boxes",
        "force-fusion-legend-gdt-embed",
        "fix-townrng-name-pools",
        "architect-breakglass-hosts",
        "architect-disk-tip-proof",
        "architect-force-tip-ui",
        "runtime-single-sprite",
        "single-sprite-play-wipe",
        "single-sprite-auto-wipe",
        "single-sprite-no-paperdoll",
        "spliced-sprite-pews",
        "spliced-sprite-escape",
        "architect-no-bootstrap-clear",
        "breakglass-local-wipe",
        "pew-3rows-chroma-scale",
        "church-bg-pew-preview",
        "fix-seatshow-cs0436",
        "assign-only-pew-drag",
        "assign-only-runtime",
        "legend-unlocks-meta",
        "hidden-potential-bloodline",
        "architect-persist-scene-bg",
        "fix-scene-bg-applier-cs0103",
        "fix-wave-advance-stuck",
        "legends-fullwidth-column",
        "fix-hud-wave-match",
        "lore-boss-wave-order",
        "merlin-lore-narrative",
        "legends-lore-portrait",
        "architect-legend-pew-portraits",
        "fix-architect-pool-apply",
        "sprite-outline-highlight",
        "class-sprite-pools",
        "force-sync-appliers-hardfix",
        "sheet-splicer-chroma-despill",
        "church-train-scout-ux",
        "fix-somerset-church-ui-cs0246",
        "body-face-pool-build-persist",
        "battle-good-evil-sprite-pools",
        "fix-architect-build-persist-cs0103",
        "fix-build-persist-embed",
        "fix-pew-body-pool-empty",
        "fix-class-pool-kind-cs0019",
        "fix-profile-so-script-assets",
        "fix-named-profile-sync-cs0246",
        "fix-tipescape-profile-embeds",
        "fix-gdt-profile-always-compile",
        "fix-profiles-in-gdt-always",
        "fix-endless-compile-loop",
        "fix-hud-bar-button-layout",
        "fix-architect-apply-persist-facing",
        "fix-architect-load-pool-profiles",
        "fix-architect-save-load-pool-ux",
        "fix-architect-pool-load-list",
        "fix-architect-48-seat-preview",
        "fix-stage-placer-profiles",
        "fix-battle-ground-layout",
        "fix-evil-facing-profile-build",
        "fix-error-pause-lognoise",
        "fix-assets-wipe-each-play",
        "fix-battlefield-visualizer-cs0103",
        "fix-architect-layout-editor-gone",
        "architect-sprite-combat-anims",
        "horde-timer-5min",
    };

    const string OnLoadSessionGate = "DemonKnight.Ensure.OnLoadDone." + TipPackageId;

    /// <summary>tip: fix-assets-wipe-each-play — never CreateInstance / wipe assets mid-compile.</summary>
    static bool ScriptsBusy => EditorApplication.isCompiling || EditorApplication.isUpdating;

    const string ScriptRefCachePrefix = "DemonKnight.ProfileScriptRef.";
    const string EnsureDeferGate = "DemonKnight.Ensure.DeferAfterCompile." + TipPackageId;

    /// <summary>
    /// tip: fix-error-pause-lognoise — CreateInstance by Type from GameDataTypes assembly
    /// (multi-class MonoScript). NEVER during compile/import (build preprocess crash).
    /// NEVER touches .cs files.
    /// </summary>
    static T CreateProfileInstance<T>() where T : ScriptableObject
    {
        if (ScriptsBusy)
        {
            Debug.LogWarning(
                "[DemonKnight] CreateProfileInstance<" + typeof(T).Name
                + "> skipped during compile/import (tip fix-error-pause-lognoise).");
            return null;
        }
        string fullName = "ArthurianAutobattler." + typeof(T).Name;
        Type t = Type.GetType(fullName)
                 ?? Type.GetType(fullName + ", Assembly-CSharp")
                 ?? typeof(T);
        var so = ScriptableObject.CreateInstance(t) as T;
        if (so == null)
            so = ScriptableObject.CreateInstance<T>();
        return so;
    }

    /// <summary>
    /// tip: fix-church-stagelayout-remap — WaitGate QUIET REMAP while Ensure OnLoad DISABLED.
    /// #97/#98 WaitGate SILENT NO-OP left SoftPromote StageLayoutProfile.asset Missing Script forever
    /// (Force Sync Ensure* runs while ScriptsBusy → defer → no-op → Resources.Load flood → cannot enter church).
    /// Arms EditorApplication.update ONCE, silently waits until !ScriptsBusy, then RemapAllBroken + Ensure*.
    /// No still-busy LogWarning flood. SoftPromote Persist untouched.
    /// Explicit Ensure / Remap menus still run Ensure* when idle.
    /// </summary>
    static void ScheduleEnsureAfterCompile(string reason)
    {
        // WaitGate QUIET REMAP — tip fix-church-enter-remap-reload (NOT WaitGate SILENT NO-OP; gate cleared on domain reload).
        if (SessionState.GetBool(EnsureDeferGate, false)) return;
        const string pollCountKey = "DemonKnight.Ensure.QuietRemapPoll." + TipPackageId;
        // Quiet wait up to ~3 min @60fps — Force Sync + Burst can stay busy longer than the old 6s spam cap.
        const int MaxQuietPolls = 10800;
        SessionState.SetInt(pollCountKey, 0);
        SessionState.SetBool(EnsureDeferGate, true);
        string armedReason = string.IsNullOrEmpty(reason) ? "profile-remap" : reason;
        EditorApplication.update += WaitGateQuietRemap;
        void WaitGateQuietRemap()
        {
            if (ScriptsBusy)
            {
                int polls = SessionState.GetInt(pollCountKey, 0) + 1;
                SessionState.SetInt(pollCountKey, polls);
                if (polls <= MaxQuietPolls) return;
                EditorApplication.update -= WaitGateQuietRemap;
                SessionState.EraseBool(EnsureDeferGate);
                SessionState.EraseInt(pollCountKey);
                Debug.LogWarning(
                    "[DemonKnight] Quiet Remap WaitGate gave up after " + polls
                    + " polls (" + armedReason + ") — tip " + TipPackageId
                    + ". Use Arthurian → Remap Broken Profile Scripts when idle.");
                return;
            }
            EditorApplication.update -= WaitGateQuietRemap;
            SessionState.EraseBool(EnsureDeferGate);
            SessionState.EraseInt(pollCountKey);
            try
            {
                // Prefer named MonoScript remap BEFORE Ensure typed Load (church StageLayoutProfile).
                int n = RemapAllBrokenProfileScripts(import: true);
                if (ProfilesTypedLoadIdleOk())
                {
                    if (n > 0)
                        Debug.Log(
                            "[DemonKnight] Quiet Remap fixed " + n
                            + " profile asset(s); typed Load OK (" + armedReason
                            + ") — tip " + TipPackageId);
                    return;
                }
                EnsureAsset();
                EnsureSceneBackgroundAsset();
                EnsureClassSpritePoolAsset();
                EnsureLegendPewPortraitAsset();
                EnsureBattleGoodEvilSpritePoolAsset();
                try { EnsureUnitCombatPresentationAsset(); } catch { /* ignore */ }
                try { EnsureCharacterDatabaseAsset(); } catch { /* ignore */ }
                if (!ProfilesTypedLoadIdleOk())
                    Debug.LogWarning(
                        "[DemonKnight] Quiet Remap+Ensure still Missing Script after idle ("
                        + armedReason + ") — tip " + TipPackageId
                        + ". Try Arthurian → Remap Broken Profile Scripts.");
                else if (n > 0)
                    Debug.Log(
                        "[DemonKnight] Quiet Remap+Ensure OK (" + armedReason
                        + ") — tip " + TipPackageId);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Quiet Remap WaitGate soft-fail: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// tip: fix-architect-pool-load-list — Architect named Save uses this for multi-class GDT SOs.
    /// </summary>
    public static T CreateNamedPoolInstance<T>() where T : ScriptableObject
        => CreateProfileInstance<T>();

    /// <summary>
    /// tip: fix-architect-pool-load-list — remap named pool .asset m_Script to GameDataTypes fileID.
    /// </summary>
    public static bool TryRemapNamedPoolScript(string fullPath, Type soType)
        => TryRemapScriptGuid(fullPath, soType);

    /// <summary>
    /// tip: fix-church-stagelayout-remap — public Force Sync / Tip Escape hook for Quiet Remap WaitGate.
    /// SoftPromote Persist untouched.
    /// </summary>
    /// <summary>
    /// tip: force-church-enter-hardwrite — Remap/Ensure NOW (sync). WaitGate alone dies on Force Sync Refresh.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static int RunQuietRemapSynchronous(string reason = "ForceSync")
    {
        SessionState.EraseBool(EnsureDeferGate);
        SessionState.EraseInt("DemonKnight.Ensure.QuietRemapPoll." + TipPackageId);
        string armedReason = string.IsNullOrEmpty(reason) ? "ForceSync" : reason;
        int n = 0;
        try
        {
            n = RemapAllBrokenProfileScripts(import: true);
            if (!ProfilesTypedLoadIdleOk())
            {
                // Prefer Ensure even if ScriptsBusy — YAML remap already ran; typed Load may still bind.
                try { EnsureAsset(); } catch { /* ignore */ }
                try { EnsureSceneBackgroundAsset(); } catch { /* ignore */ }
                try { EnsureClassSpritePoolAsset(); } catch { /* ignore */ }
                try { EnsureLegendPewPortraitAsset(); } catch { /* ignore */ }
                try { EnsureBattleGoodEvilSpritePoolAsset(); } catch { /* ignore */ }
                try { EnsureCharacterDatabaseAsset(); } catch { /* ignore */ }
            }
            // tip: fixmissing-runquiet-api — ArthurianFixMissingScripts.RunQuiet via reflection (CS0117 belt when FixMissing lags TipLadder).
            // tip: fix-church-missing-scripts — also clear Behaviour Missing Script on church scene/prefabs.
            try
            {
                n += TryInvokeFixMissingScriptsRunQuiet();
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Quiet Remap FixMissingScripts soft-fail: " + ex.Message);
            }
            if (ProfilesTypedLoadIdleOk())
                Debug.Log(
                    "[DemonKnight] Quiet Remap SYNCHRONOUS OK (fixed=" + n
                    + ") (" + armedReason + ") — tip " + TipPackageId);
            else
                Debug.LogWarning(
                    "[DemonKnight] Quiet Remap SYNCHRONOUS still Missing Script ("
                    + armedReason + ") — tip " + TipPackageId
                    + ". WaitGate will retry when idle.");
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] Quiet Remap SYNCHRONOUS soft-fail: " + ex.Message);
        }
        return n;
    }

    /// <summary>
    /// tip: fixmissing-runquiet-api — invoke ArthurianFixMissingScripts.RunQuiet without compile-time dependency (CS0117 belt).
    /// SoftPromote Persist untouched.
    /// </summary>
    public static int TryInvokeFixMissingScriptsRunQuiet()
    {
        try
        {
            var t = Type.GetType("ArthurianFixMissingScripts")
                    ?? Type.GetType("ArthurianFixMissingScripts, Assembly-CSharp-Editor");
            if (t == null) return 0;
            var mi = t.GetMethod(
                "RunQuiet",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(bool) },
                null)
                ?? t.GetMethod("RunQuiet", BindingFlags.Public | BindingFlags.Static);
            if (mi == null)
            {
                Debug.LogWarning(
                    "[DemonKnight] FixMissingScripts.RunQuiet missing on disk — TipLadder/Force Sync must land ArthurianFixMissingScripts.cs (tip "
                    + TipPackageId + ")");
                return 0;
            }
            object raw = mi.Invoke(null, mi.GetParameters().Length == 0 ? null : new object[] { false });
            if (raw == null) return 0;
            // ValueTuple<int,int> (removed, remapped)
            var rt = raw.GetType();
            var f0 = rt.GetField("Item1");
            var f1 = rt.GetField("Item2");
            if (f0 != null && f1 != null)
                return Convert.ToInt32(f0.GetValue(raw)) + Convert.ToInt32(f1.GetValue(raw));
            var p0 = rt.GetProperty("Item1");
            var p1 = rt.GetProperty("Item2");
            if (p0 != null && p1 != null)
                return Convert.ToInt32(p0.GetValue(raw)) + Convert.ToInt32(p1.GetValue(raw));
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryInvokeFixMissingScriptsRunQuiet soft-fail: " + ex.Message);
        }
        return 0;
    }

    public static void ScheduleQuietRemapAfterSync()
    {
        // tip: force-church-enter-hardwrite — SYNCHRONOUS Remap FIRST (Force Sync Refresh kills update defer).
        // tip: fix-church-enter-remap-reload — Force Sync Refresh kills update handlers; never trust stale gate.
        SessionState.EraseBool(EnsureDeferGate);
        SessionState.EraseInt("DemonKnight.Ensure.QuietRemapPoll." + TipPackageId);
        RunQuietRemapSynchronous("PostForceSync-sync");
        // Backup WaitGate if typed Load still broken (post-compile).
        if (!ProfilesTypedLoadIdleOk())
            ScheduleEnsureAfterCompile("PostForceSync");
        else
            Debug.Log("[DemonKnight] Quiet Remap sync OK — WaitGate skip (tip " + TipPackageId + ").");
    }

    [MenuItem("Arthurian/Remap Broken Profile Scripts", false, 54)]
    public static void RemapBrokenProfileScriptsMenu()
    {
        int n = RemapAllBrokenProfileScripts(import: true);
        EditorUtility.DisplayDialog(
            "Remap Profile Scripts",
            "Remapped " + n + " Architect/Resources profile asset(s) to GameDataTypes MonoScript.\n\n"
            + "YAML sprite lists are preserved — no wipe.\n"
            + "Tip: " + TipPackageId,
            "OK");
    }

    [MenuItem("Arthurian/Ensure Stage Layout Profile", false, 55)]
    public static void EnsureFromMenu()
    {
        RemapAllBrokenProfileScripts(import: true);
        var p = EnsureAsset();
        var bg = EnsureSceneBackgroundAsset();
        var pools = EnsureClassSpritePoolAsset();
        var legendPew = EnsureLegendPewPortraitAsset();
        var battle = EnsureBattleGoodEvilSpritePoolAsset();
        var charDb = EnsureCharacterDatabaseAsset();
        Selection.activeObject = p;
        EditorGUIUtility.PingObject(p);
        int assigned = CountAssignedSprites(p);
        Debug.Log($"[DemonKnight] StageLayoutProfile ready → {AssetPath} " +
                  $"(pews={p.churchPewSlots.Count}, assignedSprites={assigned}, " +
                  $"player={p.playerBattleSlots.Count}, enemy={p.enemyBattleSlots.Count}). " +
                  $"SceneBackgroundProfile → {SceneBgAssetPath} ({bg.entries.Count} slots). " +
                  $"ClassSpritePoolProfile → {ClassPoolAssetPath} " +
                  $"(P={pools.CountUsable(UnitType.Peasant)} W={pools.CountUsable(UnitType.Warrior)} " +
                  $"K={pools.CountUsable(UnitType.Knight)}). " +
                  $"LegendPewPortraitProfile → {LegendPewAssetPath} " +
                  $"(legends={legendPew.CountAssignedLegendFaces()}/14 " +
                  $"pewFaces P={legendPew.CountUsablePewFaces(UnitType.Peasant)} " +
                  $"W={legendPew.CountUsablePewFaces(UnitType.Warrior)} " +
                  $"K={legendPew.CountUsablePewFaces(UnitType.Knight)}). " +
                  $"BattleGoodEvilSpritePoolProfile → {BattleGoodEvilAssetPath} " +
                  $"(goodLegends={battle.CountAssignedLegendBattles()} " +
                  $"bosses={battle.CountAssignedBossBattles()} " +
                  $"P={battle.CountUsablePool(UnitType.Peasant)} " +
                  $"Priest={battle.CountUsablePool(UnitType.Priest)} " +
                  $"Imp={battle.CountUsablePool(UnitType.DemonImp)}).");
    }

    [MenuItem("Arthurian/Escape Breakglass → Tip Hosts + Spliced Pew Library", false, 2)]
    public static void EscapeBreakglassMenu()
    {
        string report = EscapeStaleHostsAndRebuildPewLibrary();
        EditorUtility.DisplayDialog("Escape Breakglass", report, "OK");
    }

    [InitializeOnLoadMethod]
    static void EnsureOnLoad()
    {
        // tip: fix-church-enter-remap-reload — Ensure OnLoad DISABLED for .cs/.meta HardWrite (never compile thrash).
        // Force Sync Refresh domain-reloads AFTER ScheduleQuietRemapAfterSync arms EditorApplication.update
        // → handler dies, EnsureDeferGate stays true → Quiet Remap never runs this session → church stuck.
        // Clear stuck gates every domain reload, then Remap profile .asset YAML only (no .cs writes).
        SessionState.EraseBool(EnsureDeferGate);
        SessionState.EraseInt("DemonKnight.Ensure.QuietRemapPoll." + TipPackageId);
        // Also clear prior tip gate keys that could block after tip bump mid-session.
        SessionState.EraseBool("DemonKnight.Ensure.DeferAfterCompile." + "fix-church-stagelayout-remap");
        SessionState.EraseInt("DemonKnight.Ensure.QuietRemapPoll." + "fix-church-stagelayout-remap");

        if (SessionState.GetBool(OnLoadSessionGate, false)) return;
        SessionState.SetBool(OnLoadSessionGate, true);
        Debug.Log(
            "[DemonKnight] Ensure OnLoad DISABLED for .cs HardWrite; Quiet Remap after domain reload armed (tip "
            + TipPackageId + ").");

        EditorApplication.delayCall += () =>
        {
            try
            {
                if (ScriptsBusy)
                {
                    ScheduleEnsureAfterCompile("DomainReload");
                    return;
                }
                if (ProfilesTypedLoadIdleOk()) return;
                int n = RemapAllBrokenProfileScripts(import: true);
                if (!ProfilesTypedLoadIdleOk())
                {
                    EnsureAsset();
                    EnsureSceneBackgroundAsset();
                    EnsureClassSpritePoolAsset();
                    EnsureLegendPewPortraitAsset();
                    EnsureBattleGoodEvilSpritePoolAsset();
                }
                if (ProfilesTypedLoadIdleOk())
                    Debug.Log(
                        "[DemonKnight] Domain-reload Quiet Remap OK (fixed=" + n
                        + ") — tip " + TipPackageId);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Domain-reload Quiet Remap still Missing Script — tip "
                        + TipPackageId + ". Use Arthurian → Remap Broken Profile Scripts.");
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Domain-reload Quiet Remap soft-fail: " + ex.Message);
            }
        };
    }

    public static StageLayoutProfile EnsureAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(AssetPath);
        if (existing != null)
        {
            int before = existing.churchPewSlots != null ? existing.churchPewSlots.Count : 0;
            existing.EnsureSlotCounts();
            existing.RematerializeSpritesFromPaths();
            // Pad-only — do NOT SaveAssets on every editor load (was racing user assigns).
            if ((existing.churchPewSlots?.Count ?? 0) != before)
            {
                EditorUtility.SetDirty(existing);
                AssetDatabase.SaveAssets();
            }
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            AssetPath.Replace('/', Path.DirectorySeparatorChar));
        bool fileOnDisk = File.Exists(full) || AssetDatabase.LoadMainAssetAtPath(AssetPath) != null;

        // Prefer remapping m_Script to GameDataTypes MonoScript fileID — preserves seat sprites.
        // tip: fix-assets-wipe-each-play
        if (fileOnDisk && File.Exists(full))
        {
            if (TryRemapStageLayoutScriptGuid(full))
            {
                AssetDatabase.ImportAsset(AssetPath);
                existing = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(AssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotCounts();
                    existing.RematerializeSpritesFromPaths();
                    int n = CountAssignedSprites(existing);
                    Debug.Log(
                        $"[DemonKnight] StageLayoutProfile script GUID remapped — preserved {n} assigned seat sprite(s).");
                    return existing;
                }
            }
        }

        // Mid-compile typed Load fails with "No script asset" even when YAML is correct —
        // NEVER delete/recreate; defer until scripts compile. tip: fix-assets-wipe-each-play
        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("StageLayoutProfile");
            return null;
        }

        // tip: fix-assets-wipe-each-play — if YAML still on disk, NEVER DeleteAsset.
        // Remap m_Script:{fileID:0} in place; defer if typed Load still fails.
        if (fileOnDisk)
        {
            if (TryRemapStageLayoutScriptGuid(full))
            {
                AssetDatabase.ImportAsset(AssetPath);
                existing = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(AssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotCounts();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            // tip: fix-architect-layout-editor-gone — force MD4 multi-class fileID once more when idle.
            if (TryForceNamedMonoScriptRemap(full, typeof(StageLayoutProfile)) || TryForceMd4Remap(full, typeof(StageLayoutProfile)))
            {
                AssetDatabase.ImportAsset(AssetPath);
                existing = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(AssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotCounts();
                    existing.RematerializeSpritesFromPaths();
                    Debug.Log(
                        "[DemonKnight] StageLayoutProfile typed Load OK after MD4 fileID remap — tip "
                        + TipPackageId);
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] StageLayoutProfile.asset present but typed Load failed after remap — "
                + "KEEPING YAML (no DeleteAsset wipe). tip " + TipPackageId
                + " (not re-deferring while idle — was infinite keep-yaml loop).");
            return null;
        }

        var created = CreateProfileInstance<StageLayoutProfile>();
        if (created == null) return null;
        created.EnsureSlotCounts();
        AssetDatabase.CreateAsset(created, AssetPath);
        AssetDatabase.SaveAssets();
        // CreateAsset can bind to named stub MonoScript → rewrite to GameDataTypes immediately.
        if (File.Exists(full))
            TryRemapStageLayoutScriptGuid(full);

        AssetDatabase.ImportAsset(AssetPath);
        var stageLoaded = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(AssetPath);
        if (stageLoaded != null)
        {
            stageLoaded.EnsureSlotCounts();
            stageLoaded.RematerializeSpritesFromPaths();
        }
        return RefuseStandIn(stageLoaded, created, AssetPath);
    }

    /// <summary>Ensure SceneBackgroundProfile.asset exists (Architect Tab 3). Never wipe assignments.</summary>
    public static SceneBackgroundProfile EnsureSceneBackgroundAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<SceneBackgroundProfile>(SceneBgAssetPath);
        if (existing != null)
        {
            existing.EnsureDefaultEntries();
            existing.RematerializeSpritesFromPaths();
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            SceneBgAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (TryRemapSceneBgScriptGuid(full))
            {
                AssetDatabase.ImportAsset(SceneBgAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<SceneBackgroundProfile>(SceneBgAssetPath);
                if (existing != null)
                {
                    existing.EnsureDefaultEntries();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            // tip: fix-assets-wipe-each-play — never DeleteAsset when YAML exists.
            if (ScriptsBusy)
            {
                ScheduleEnsureAfterCompile("SceneBackgroundProfile");
                return null;
            }
            // tip: fix-architect-layout-editor-gone — MD4 fileID; no idle keep-yaml loop.
            if (TryForceNamedMonoScriptRemap(full, typeof(SceneBackgroundProfile)) || TryForceMd4Remap(full, typeof(SceneBackgroundProfile)))
            {
                AssetDatabase.ImportAsset(SceneBgAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<SceneBackgroundProfile>(SceneBgAssetPath);
                if (existing != null)
                {
                    existing.EnsureDefaultEntries();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] SceneBackgroundProfile.asset keep-yaml (no DeleteAsset) — tip "
                + TipPackageId);
            return null;
        }

        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("SceneBackgroundProfile-create");
            return null;
        }

        var created = CreateProfileInstance<SceneBackgroundProfile>();
        if (created == null) return null;
        created.EnsureDefaultEntries();
        AssetDatabase.CreateAsset(created, SceneBgAssetPath);
        AssetDatabase.SaveAssets();
        if (File.Exists(full))
            TryRemapSceneBgScriptGuid(full);

        AssetDatabase.ImportAsset(SceneBgAssetPath);
        var sceneLoaded = AssetDatabase.LoadAssetAtPath<SceneBackgroundProfile>(SceneBgAssetPath);
        if (sceneLoaded != null)
        {
            sceneLoaded.EnsureDefaultEntries();
            sceneLoaded.RematerializeSpritesFromPaths();
        }
        return RefuseStandIn(sceneLoaded, created, SceneBgAssetPath);
    }

    public static int CountAssignedSprites(StageLayoutProfile p)
    {
        if (p?.churchPewSlots == null) return 0;
        int n = 0;
        for (int i = 0; i < p.churchPewSlots.Count; i++)
            if (p.churchPewSlots[i]?.previewOrOverrideSprite != null) n++;
        return n;
    }

    /// <summary>Ensure ClassSpritePoolProfile.asset exists (Architect Tab 4). Never wipe pools.</summary>
    public static ClassSpritePoolProfile EnsureClassSpritePoolAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(ClassPoolAssetPath);
        if (existing != null)
        {
            existing.EnsureLists();
            existing.RematerializeSpritesFromPaths();
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            ClassPoolAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (TryRemapClassPoolScriptGuid(full))
            {
                AssetDatabase.ImportAsset(ClassPoolAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(ClassPoolAssetPath);
                if (existing != null)
                {
                    existing.EnsureLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            // tip: fix-assets-wipe-each-play — KEEP body-pool YAML (peasantSprites/paths); never DeleteAsset.
            if (ScriptsBusy)
            {
                ScheduleEnsureAfterCompile("ClassSpritePoolProfile");
                return null;
            }
            // tip: fix-architect-layout-editor-gone — MD4 fileID; no idle keep-yaml loop.
            if (TryForceNamedMonoScriptRemap(full, typeof(ClassSpritePoolProfile)) || TryForceMd4Remap(full, typeof(ClassSpritePoolProfile)))
            {
                AssetDatabase.ImportAsset(ClassPoolAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(ClassPoolAssetPath);
                if (existing != null)
                {
                    existing.EnsureLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] ClassSpritePoolProfile.asset keep-yaml (no DeleteAsset) — tip "
                + TipPackageId);
            return null;
        }

        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("ClassSpritePoolProfile-create");
            return null;
        }

        var created = CreateProfileInstance<ClassSpritePoolProfile>();
        if (created == null) return null;
        created.EnsureLists();
        AssetDatabase.CreateAsset(created, ClassPoolAssetPath);
        AssetDatabase.SaveAssets();
        if (File.Exists(full))
            TryRemapClassPoolScriptGuid(full);

        AssetDatabase.ImportAsset(ClassPoolAssetPath);
        var poolLoaded = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(ClassPoolAssetPath);
        if (poolLoaded != null)
        {
            poolLoaded.EnsureLists();
            poolLoaded.RematerializeSpritesFromPaths();
        }
        return RefuseStandIn(poolLoaded, created, ClassPoolAssetPath);
    }

    /// <summary>Ensure LegendPewPortraitProfile.asset exists (Architect Tab 5). Never wipe assignments.</summary>
    public static LegendPewPortraitProfile EnsureLegendPewPortraitAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(LegendPewAssetPath);
        if (existing != null)
        {
            existing.EnsureSlotsAndLists();
            existing.RematerializeSpritesFromPaths();
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            LegendPewAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (TryRemapLegendPewScriptGuid(full))
            {
                AssetDatabase.ImportAsset(LegendPewAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(LegendPewAssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotsAndLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            // tip: fix-assets-wipe-each-play — keep face-pool YAML; never DeleteAsset.
            if (ScriptsBusy)
            {
                ScheduleEnsureAfterCompile("LegendPewPortraitProfile");
                return null;
            }
            // tip: fix-architect-layout-editor-gone — MD4 fileID; no idle keep-yaml loop.
            if (TryForceNamedMonoScriptRemap(full, typeof(LegendPewPortraitProfile)) || TryForceMd4Remap(full, typeof(LegendPewPortraitProfile)))
            {
                AssetDatabase.ImportAsset(LegendPewAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(LegendPewAssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotsAndLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] LegendPewPortraitProfile.asset keep-yaml (no DeleteAsset) — tip "
                + TipPackageId);
            return null;
        }

        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("LegendPewPortraitProfile-create");
            return null;
        }

        var created = CreateProfileInstance<LegendPewPortraitProfile>();
        if (created == null) return null;
        created.EnsureSlotsAndLists();
        AssetDatabase.CreateAsset(created, LegendPewAssetPath);
        AssetDatabase.SaveAssets();
        if (File.Exists(full))
            TryRemapLegendPewScriptGuid(full);

        AssetDatabase.ImportAsset(LegendPewAssetPath);
        existing = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(LegendPewAssetPath);
        if (existing != null)
        {
            existing.EnsureSlotsAndLists();
            existing.RematerializeSpritesFromPaths();
        }
        existing = RefuseStandIn(existing, created, LegendPewAssetPath);
        existing?.EnsureSlotsAndLists();
        return existing;
    }

    /// <summary>Ensure BattleGoodEvilSpritePoolProfile.asset exists (Architect Tab 6). Never wipe pools.</summary>
    public static BattleGoodEvilSpritePoolProfile EnsureBattleGoodEvilSpritePoolAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(BattleGoodEvilAssetPath);
        if (existing != null)
        {
            existing.EnsureSlotsAndLists();
            existing.RematerializeSpritesFromPaths();
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            BattleGoodEvilAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (TryRemapBattleGoodEvilScriptGuid(full))
            {
                AssetDatabase.ImportAsset(BattleGoodEvilAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(BattleGoodEvilAssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotsAndLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            // tip: fix-assets-wipe-each-play — keep battle-pool YAML; never DeleteAsset.
            if (ScriptsBusy)
            {
                ScheduleEnsureAfterCompile("BattleGoodEvilSpritePoolProfile");
                return null;
            }
            // tip: fix-architect-layout-editor-gone — MD4 fileID; no idle keep-yaml loop.
            if (TryForceNamedMonoScriptRemap(full, typeof(BattleGoodEvilSpritePoolProfile)) || TryForceMd4Remap(full, typeof(BattleGoodEvilSpritePoolProfile)))
            {
                AssetDatabase.ImportAsset(BattleGoodEvilAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(BattleGoodEvilAssetPath);
                if (existing != null)
                {
                    existing.EnsureSlotsAndLists();
                    existing.RematerializeSpritesFromPaths();
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] BattleGoodEvilSpritePoolProfile.asset keep-yaml (no DeleteAsset) — tip "
                + TipPackageId);
            return null;
        }

        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("BattleGoodEvilSpritePoolProfile-create");
            return null;
        }

        var created = CreateProfileInstance<BattleGoodEvilSpritePoolProfile>();
        if (created == null) return null;
        created.EnsureSlotsAndLists();
        AssetDatabase.CreateAsset(created, BattleGoodEvilAssetPath);
        AssetDatabase.SaveAssets();
        if (File.Exists(full))
            TryRemapBattleGoodEvilScriptGuid(full);

        AssetDatabase.ImportAsset(BattleGoodEvilAssetPath);
        existing = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(BattleGoodEvilAssetPath);
        if (existing != null)
        {
            existing.EnsureSlotsAndLists();
            existing.RematerializeSpritesFromPaths();
        }
        existing = RefuseStandIn(existing, created, BattleGoodEvilAssetPath);
        existing?.EnsureSlotsAndLists();
        return existing;
    }

    static bool TryRemapStageLayoutScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(StageLayoutProfile));

    static bool TryRemapSceneBgScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(SceneBackgroundProfile));

    static bool TryRemapClassPoolScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(ClassSpritePoolProfile));

    static bool TryRemapLegendPewScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(LegendPewPortraitProfile));

    static bool TryRemapBattleGoodEvilScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(BattleGoodEvilSpritePoolProfile));

    static bool TryRemapCombatPresentationScriptGuid(string fullPath)
        => TryRemapScriptGuid(fullPath, typeof(UnitCombatPresentationProfile));

    /// <summary>
    /// tip: architect-tab7-combat-timeline — live Resources profile for Tab 7 / battle runtime.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static UnitCombatPresentationProfile EnsureUnitCombatPresentationAsset()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");

        var existing = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(CombatPresentationAssetPath);
        if (existing != null)
        {
            existing.EnsureUnitsAndSlots();
            existing.RematerializeFromPaths();
            return existing;
        }

        string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            CombatPresentationAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (TryRemapCombatPresentationScriptGuid(full))
            {
                AssetDatabase.ImportAsset(CombatPresentationAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(CombatPresentationAssetPath);
                if (existing != null)
                {
                    existing.EnsureUnitsAndSlots();
                    existing.RematerializeFromPaths();
                    return existing;
                }
            }
            if (ScriptsBusy)
            {
                ScheduleEnsureAfterCompile("UnitCombatPresentationProfile");
                return null;
            }
            if (TryForceNamedMonoScriptRemap(full, typeof(UnitCombatPresentationProfile))
                || TryForceMd4Remap(full, typeof(UnitCombatPresentationProfile)))
            {
                AssetDatabase.ImportAsset(CombatPresentationAssetPath);
                existing = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(CombatPresentationAssetPath);
                if (existing != null)
                {
                    existing.EnsureUnitsAndSlots();
                    existing.RematerializeFromPaths();
                    return existing;
                }
            }
            Debug.LogWarning(
                "[DemonKnight] UnitCombatPresentationProfile.asset keep-yaml (no DeleteAsset) — tip "
                + TipPackageId);
            return null;
        }

        if (ScriptsBusy)
        {
            ScheduleEnsureAfterCompile("UnitCombatPresentationProfile-create");
            return null;
        }

        var created = CreateProfileInstance<UnitCombatPresentationProfile>();
        if (created == null) return null;
        created.EnsureUnitsAndSlots();
        AssetDatabase.CreateAsset(created, CombatPresentationAssetPath);
        AssetDatabase.SaveAssets();
        if (File.Exists(full))
            TryRemapCombatPresentationScriptGuid(full);

        AssetDatabase.ImportAsset(CombatPresentationAssetPath);
        existing = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(CombatPresentationAssetPath);
        if (existing != null)
        {
            existing.EnsureUnitsAndSlots();
            existing.RematerializeFromPaths();
        }
        existing = RefuseStandIn(existing, created, CombatPresentationAssetPath);
        existing?.EnsureUnitsAndSlots();
        return existing;
    }

    /// <summary>
    /// Bind asset m_Script to GameDataTypes MonoScript for this SO type (multi-class fileID).
    /// Remap preserves YAML assigns — never wipe pools on reopen.
    /// Handles broken Unity form <c>m_Script: {fileID: 0}</c> (Missing Script) which the old
    /// full-{fileID,guid,type} regex skipped → Ensure DeleteAsset wiped assigns every Play/Sync.
    /// tip: fix-assets-wipe-each-play
    /// </summary>
    static bool TryRemapScriptGuid(string fullPath, Type soType)
    {
        try
        {
            if (!TryResolveScriptRef(soType, out long localId, out string newGuid))
                return false;
            if (string.IsNullOrEmpty(newGuid) || newGuid.Length != 32) return false;

            string yaml = File.ReadAllText(fullPath);
            string want = "m_Script: {fileID: " + localId + ", guid: " + newGuid + ", type: 3}";

            // Full Unity script ref.
            var reFull = new System.Text.RegularExpressions.Regex(
                @"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]+),\s*type:\s*3\}");
            var mFull = reFull.Match(yaml);
            if (mFull.Success)
            {
                string oldFileId = mFull.Groups[1].Value;
                string oldGuid = mFull.Groups[2].Value;
                if (string.Equals(oldGuid, newGuid, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(oldFileId, localId.ToString(), StringComparison.Ordinal))
                    return false; // already correct
                string replaced = reFull.Replace(yaml, want, 1);
                if (replaced == yaml) return false;
                File.WriteAllText(fullPath, replaced);
                Debug.Log(
                    "[DemonKnight] Remapped " + soType.Name + " m_Script fileID "
                    + oldFileId + "→" + localId + " guid " + oldGuid + "→" + newGuid);
                return true;
            }

            // Broken / Missing Script forms written after named MonoScript stubs (#if false):
            //   m_Script: {fileID: 0}
            //   m_Script: {fileID: 11500000}
            //   m_Script: {fileID: 0, guid: dead..., type: 3}  (partial — covered by reFull miss)
            var reZero = new System.Text.RegularExpressions.Regex(
                @"m_Script:\s*\{fileID:\s*(-?\d+)\s*\}");
            var mZero = reZero.Match(yaml);
            if (!mZero.Success) return false;
            string replacedZero = reZero.Replace(yaml, want, 1);
            if (replacedZero == yaml) return false;
            File.WriteAllText(fullPath, replacedZero);
            Debug.Log(
                "[DemonKnight] Remapped " + soType.Name
                + " broken m_Script:{fileID:" + mZero.Groups[1].Value + "} → "
                + localId + "/" + newGuid + " (YAML assigns preserved)");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryRemapScriptGuid: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// tip: fix-church-stage-visuals — remap/create Resources/Data/CharacterDatabase.asset to GDT embed MonoScript
    /// (MD4 fileID). Named empty stub Data/CharacterDatabase.cs often yields "No script asset for CharacterDatabase".
    /// SoftPromote Persist untouched. Resolves ArthurianCharacterDatabaseEditor by name at runtime when present.
    /// </summary>
    public static CharacterDatabase EnsureCharacterDatabaseAsset()
    {
        if (ScriptsBusy) return AssetDatabase.LoadAssetAtPath<CharacterDatabase>(CharDbAssetPath);

        string root = Directory.GetParent(Application.dataPath)!.FullName;
        string full = Path.Combine(root, CharDbAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(full))
        {
            if (!TypedLoadOk(CharDbAssetPath, typeof(CharacterDatabase)))
            {
                // Prefer GameDataTypes MD4 — named thin stub remap caused Quiet Remap "fixed 1" + still broken.
                RemapProfileUntilTyped(full, CharDbAssetPath, typeof(CharacterDatabase));
                try { AssetDatabase.ImportAsset(CharDbAssetPath); } catch { /* ignore */ }
            }
            var existing = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(CharDbAssetPath);
            if (existing != null)
            {
                CharacterDatabase.InvalidateCache();
                return existing;
            }
        }

        try
        {
            // tip: character-db-editor-cs0246 — no compile-time typeof. Missing helper falls through to asset create.
            System.Type helperType = ResolveCharacterDatabaseEditorType();
            if (helperType != null)
            {
                var mi = helperType.GetMethod(
                    "EnsureDatabaseAsset", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (mi != null)
                {
                    var db = mi.Invoke(null, null) as CharacterDatabase;
                    if (db != null)
                    {
                        // CreateAsset may bind named stub — rewrite to GDT MD4 immediately.
                        if (File.Exists(full) && !TypedLoadOk(CharDbAssetPath, typeof(CharacterDatabase)))
                            RemapProfileUntilTyped(full, CharDbAssetPath, typeof(CharacterDatabase));
                        CharacterDatabase.InvalidateCache();
                        Debug.Log("[DemonKnight] EnsureCharacterDatabaseAsset via Editor helper (tip " + TipPackageId + ")");
                        return AssetDatabase.LoadAssetAtPath<CharacterDatabase>(CharDbAssetPath) ?? db;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] EnsureCharacterDatabaseAsset editor helper: " + ex.Message);
        }

        try
        {
            string dir = Path.GetDirectoryName(full)!;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            var created = CreateProfileInstance<CharacterDatabase>();
            if (created == null) created = ScriptableObject.CreateInstance<CharacterDatabase>();
            AssetDatabase.CreateAsset(created, CharDbAssetPath);
            AssetDatabase.SaveAssets();
            if (File.Exists(full))
                RemapProfileUntilTyped(full, CharDbAssetPath, typeof(CharacterDatabase));
            try { AssetDatabase.ImportAsset(CharDbAssetPath); } catch { /* ignore */ }
            CharacterDatabase.InvalidateCache();
            var loaded = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(CharDbAssetPath) ?? created;
            Debug.Log("[DemonKnight] EnsureCharacterDatabaseAsset created " + CharDbAssetPath + " (tip " + TipPackageId + ")");
            return loaded;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] EnsureCharacterDatabaseAsset create soft-fail: " + ex.Message);
            return null;
        }
    }

    /// <summary>tip: character-db-editor-cs0246 — find the editor helper without a compile-time type reference.</summary>
    static System.Type ResolveCharacterDatabaseEditorType()
    {
        System.Type helperType = System.Type.GetType("ArthurianCharacterDatabaseEditor")
            ?? System.Type.GetType("ArthurianCharacterDatabaseEditor, Assembly-CSharp-Editor");
        if (helperType != null) return helperType;
        var asms = System.AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < asms.Length; i++)
        {
            try
            {
                helperType = asms[i].GetType("ArthurianCharacterDatabaseEditor");
                if (helperType != null) return helperType;
            }
            catch
            {
                // Ignore assemblies that cannot be inspected.
            }
        }
        return null;
    }

    /// <summary>
    /// tip: fix-church-stage-visuals — CharacterDatabase / CharacterDefinition SO bodies live in GameDataTypes.
    /// Named thin Data/*.cs stubs often fail MonoScript.GetClass → "No script asset". Prefer GDT MD4.
    /// </summary>
    static bool PrefersGameDataTypesEmbedRemap(Type soType)
        => soType == typeof(CharacterDatabase) || soType == typeof(CharacterDefinition);

    /// <summary>
    /// Remap until typed Load succeeds. For CharDB/Definition: GDT MD4 first, then named, then resolve.
    /// Returns true when YAML changed OR typed Load already OK after attempts.
    /// </summary>
    static bool RemapProfileUntilTyped(string fullPath, string assetRel, Type soType)
    {
        if (soType == null || string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath)) return false;
        if (TypedLoadOk(assetRel, soType)) return false;

        bool touched = false;
        if (PrefersGameDataTypesEmbedRemap(soType))
        {
            if (TryForceMd4Remap(fullPath, soType)) touched = true;
            try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
            if (TypedLoadOk(assetRel, soType))
            {
                Debug.Log("[DemonKnight] RemapProfileUntilTyped " + soType.Name + " → GameDataTypes MD4 OK (tip " + TipPackageId + ")");
                return true;
            }
            // Named stub last resort only — may still yield "No script asset".
            if (TryForceNamedMonoScriptRemap(fullPath, soType)) touched = true;
            try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
            if (TypedLoadOk(assetRel, soType)) return true;
            if (TryRemapScriptGuid(fullPath, soType)) touched = true;
            try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
            return TypedLoadOk(assetRel, soType) || touched;
        }

        // Profiles: named MonoScript first (stable .meta GUID), then MD4.
        if (TryForceNamedMonoScriptRemap(fullPath, soType)) touched = true;
        try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
        if (TypedLoadOk(assetRel, soType)) return true;
        if (TryForceMd4Remap(fullPath, soType)) touched = true;
        try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
        if (TypedLoadOk(assetRel, soType)) return true;
        if (TryRemapScriptGuid(fullPath, soType)) touched = true;
        try { AssetDatabase.ImportAsset(assetRel); } catch { /* ignore */ }
        return TypedLoadOk(assetRel, soType) || touched;
    }

    /// <summary>
    /// Remap every live Resources + ArchitectPools + ModularSpriteLibrary .asset whose m_Script is
    /// missing/wrong. tip: force-compile-loop-halt — idle short-circuit when typed Load succeeds
    /// (no YAML touch / ImportAsset). Never remap while compiling (false Missing Script).
    /// SoftPromote Persist unchanged.
    /// </summary>
    public static int RemapAllBrokenProfileScripts(bool import = true)
    {
        // Mid-compile typed Load fails even when YAML is correct — touching assets reimports forever.
        if (ScriptsBusy) return 0;
        // tip: force-autorepair-gate-inline — auto Remap only when not compiling/importing.

        int n = 0;
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        var jobs = new (string rel, Type t)[]
        {
            ("Assets/Resources/StageLayoutProfile.asset", typeof(StageLayoutProfile)),
            ("Assets/Resources/SceneBackgroundProfile.asset", typeof(SceneBackgroundProfile)),
            ("Assets/Resources/ClassSpritePoolProfile.asset", typeof(ClassSpritePoolProfile)),
            ("Assets/Resources/LegendPewPortraitProfile.asset", typeof(LegendPewPortraitProfile)),
            ("Assets/Resources/BattleGoodEvilSpritePoolProfile.asset", typeof(BattleGoodEvilSpritePoolProfile)),
            ("Assets/Resources/UnitCombatPresentationProfile.asset", typeof(UnitCombatPresentationProfile)),
            // tip: architect-ui-playmode-apply — Tab 9/10 Resources assets Missing Script → Play Mode stand-in, Architect edits never show.
            ("Assets/Resources/UiPanelDesignProfile.asset", typeof(UiPanelDesignProfile)),
            ("Assets/Resources/UiButtonDesignProfile.asset", typeof(UiButtonDesignProfile)),
            ("Assets/Art/Modular/ModularSpriteLibrary.asset", typeof(ModularSpriteLibrary)),
            ("Assets/Resources/Art/Modular/ModularSpriteLibrary.asset", typeof(ModularSpriteLibrary)),
            // tip: fix-church-blue-chardb — CharacterDatabase Missing Script after Force Sync → empty pews / blue church.
            (CharDbAssetPath, typeof(CharacterDatabase)),
        };
        foreach (var job in jobs)
        {
            string full = Path.Combine(root, job.rel.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(full)) continue;
            // tip: force-compile-loop-halt — typed Load OK → leave YAML alone (no named↔MD4 thrash).
            if (TypedLoadOk(job.rel, job.t)) continue;
            // tip: fix-church-stage-visuals — RemapProfileUntilTyped verifies Load; CharDB prefers GDT MD4.
            if (RemapProfileUntilTyped(full, job.rel, job.t))
            {
                n++;
                if (import) try { AssetDatabase.ImportAsset(job.rel); } catch { /* ignore */ }
            }
        }

        // Named SoftPromote snapshots under ArchitectPools also show Missing Script after stub nuke.
        string poolsRoot = Path.Combine(root, "Assets", "Resources", "ArchitectPools");
        if (Directory.Exists(poolsRoot))
        {
            foreach (string full in Directory.GetFiles(poolsRoot, "*.asset", SearchOption.AllDirectories))
            {
                Type t = GuessPoolTypeFromPath(full);
                if (t == null) continue;
                string rel = full.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, '/', '\\')
                    .Replace('\\', '/');
                if (TypedLoadOk(rel, t)) continue;
                if (!RemapProfileUntilTyped(full, rel, t)) continue;
                n++;
                if (import)
                {
                    try { AssetDatabase.ImportAsset(rel); } catch { /* ignore */ }
                }
            }
        }

        // tip: fix-church-blue-chardb / fix-church-stage-visuals — CharacterDefinition SOs prefer GDT MD4.
        string charRoot = Path.Combine(root, "Assets", "Resources", "Data", "Characters");
        if (Directory.Exists(charRoot))
        {
            foreach (string full in Directory.GetFiles(charRoot, "*.asset", SearchOption.AllDirectories))
            {
                string rel = full.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar, '/', '\\')
                    .Replace('\\', '/');
                if (TypedLoadOk(rel, typeof(CharacterDefinition))) continue;
                if (!RemapProfileUntilTyped(full, rel, typeof(CharacterDefinition))) continue;
                n++;
                if (import)
                {
                    try { AssetDatabase.ImportAsset(rel); } catch { /* ignore */ }
                }
            }
        }

        // tip: fix-church-stage-visuals — create CharDB asset when missing so Resources.Load can bind.
        try
        {
            string charDbFull = Path.Combine(root, CharDbAssetPath.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(charDbFull) || !TypedLoadOk(CharDbAssetPath, typeof(CharacterDatabase)))
                EnsureCharacterDatabaseAsset();
        }
        catch { /* soft */ }

if (n > 0)
            Debug.Log("[DemonKnight] RemapAllBrokenProfileScripts fixed " + n + " asset(s) (" + TipPackageId + ").");
        return n;
    }

    /// <summary>tip: force-compile-loop-halt — true when AssetDatabase typed Load already succeeds.</summary>
    static bool TypedLoadOk(string assetPath, Type soType)
    {
        if (string.IsNullOrEmpty(assetPath) || soType == null) return false;
        try
        {
            var obj = AssetDatabase.LoadAssetAtPath(assetPath, soType);
            return obj != null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// tip: force-compile-loop-halt — all live Resources profile SOs typed-Load OK.
    /// Used by Ensure OnLoad / SoftPromote Persist idle short-circuit.
    /// </summary>
    public static bool ProfilesTypedLoadIdleOk()
    {
        if (ScriptsBusy) return false;
        bool core = TypedLoadOk(AssetPath, typeof(StageLayoutProfile))
               && TypedLoadOk(SceneBgAssetPath, typeof(SceneBackgroundProfile))
               && TypedLoadOk(ClassPoolAssetPath, typeof(ClassSpritePoolProfile))
               && TypedLoadOk(LegendPewAssetPath, typeof(LegendPewPortraitProfile))
               && TypedLoadOk(BattleGoodEvilAssetPath, typeof(BattleGoodEvilSpritePoolProfile));
        if (!core) return false;
        // tip: architect-tab7-combat-timeline — optional until first Tab 7 Ensure/Save.
        string combatFull = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            CombatPresentationAssetPath.Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(combatFull)
            && !TypedLoadOk(CombatPresentationAssetPath, typeof(UnitCombatPresentationProfile)))
            return false;
        // tip: architect-ui-playmode-apply — Tab 9/10 assets must typed-load or Play Mode ignores saved designs.
        string panelFull = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            "Assets/Resources/UiPanelDesignProfile.asset".Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(panelFull) && !TypedLoadOk("Assets/Resources/UiPanelDesignProfile.asset", typeof(UiPanelDesignProfile)))
            return false;
        string buttonFull = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
            "Assets/Resources/UiButtonDesignProfile.asset".Replace('/', Path.DirectorySeparatorChar));
        if (File.Exists(buttonFull) && !TypedLoadOk("Assets/Resources/UiButtonDesignProfile.asset", typeof(UiButtonDesignProfile)))
            return false;
        return true;
    }

    /// <summary>
    /// tip: architect-ui-playmode-apply — rebind Tab 9/10 profile assets when Force Sync left Missing Script.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static void EnsureUiDesignProfileScripts()
    {
        if (ScriptsBusy) return;
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        RemapUiDesignProfile(root, "Assets/Resources/UiPanelDesignProfile.asset", typeof(UiPanelDesignProfile));
        RemapUiDesignProfile(root, "Assets/Resources/UiButtonDesignProfile.asset", typeof(UiButtonDesignProfile));
    }

    static void RemapUiDesignProfile(string root, string rel, Type soType)
    {
        string full = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
        if (!File.Exists(full) || TypedLoadOk(rel, soType)) return;
        if (RemapProfileUntilTyped(full, rel, soType))
        {
            try { AssetDatabase.ImportAsset(rel); } catch { /* ignore */ }
        }
    }

    static Type GuessPoolTypeFromPath(string fullPath)
    {
        string norm = fullPath.Replace('\\', '/');
        if (norm.IndexOf("/ArchitectPools/Body/", StringComparison.OrdinalIgnoreCase) >= 0)
            return typeof(ClassSpritePoolProfile);
        if (norm.IndexOf("/ArchitectPools/Face/", StringComparison.OrdinalIgnoreCase) >= 0)
            return typeof(LegendPewPortraitProfile);
        if (norm.IndexOf("/ArchitectPools/Battle/", StringComparison.OrdinalIgnoreCase) >= 0)
            return typeof(BattleGoodEvilSpritePoolProfile);
        if (norm.IndexOf("/ArchitectPools/Combat/", StringComparison.OrdinalIgnoreCase) >= 0)
            return typeof(UnitCombatPresentationProfile);
        if (norm.IndexOf("/ArchitectPools/Stage/", StringComparison.OrdinalIgnoreCase) >= 0)
            return typeof(StageLayoutProfile);
        // Fall through: sniff YAML class identifier.
        try
        {
            string yaml = File.ReadAllText(fullPath);
            if (yaml.IndexOf("ClassSpritePoolProfile", StringComparison.Ordinal) >= 0)
                return typeof(ClassSpritePoolProfile);
            if (yaml.IndexOf("LegendPewPortraitProfile", StringComparison.Ordinal) >= 0)
                return typeof(LegendPewPortraitProfile);
            if (yaml.IndexOf("BattleGoodEvilSpritePoolProfile", StringComparison.Ordinal) >= 0)
                return typeof(BattleGoodEvilSpritePoolProfile);
            if (yaml.IndexOf("UnitCombatPresentationProfile", StringComparison.Ordinal) >= 0)
                return typeof(UnitCombatPresentationProfile);
            if (yaml.IndexOf("StageLayoutProfile", StringComparison.Ordinal) >= 0)
                return typeof(StageLayoutProfile);
            if (yaml.IndexOf("SceneBackgroundProfile", StringComparison.Ordinal) >= 0)
                return typeof(SceneBackgroundProfile);
            if (yaml.IndexOf("CharacterDatabase", StringComparison.Ordinal) >= 0)
                return typeof(CharacterDatabase);
            if (yaml.IndexOf("CharacterDefinition", StringComparison.Ordinal) >= 0)
                return typeof(CharacterDefinition);
        }
        catch { /* ignore */ }
        return null;
    }

    static void CacheScriptRef(Type soType, long localId, string guid)
    {
        if (soType == null || string.IsNullOrEmpty(guid)) return;
        if (localId == 0) return;
        // tip: force-profile-monoscript-remap — 11500000 valid on named MonoScripts only.
        // 11500000 + GameDataTypes guid still poisons to WaveCasualtyEntry — reject that pair.
        if (localId == 11500000L && IsGameDataTypesGuid(guid)) return;
        EditorPrefs.SetString(ScriptRefCachePrefix + soType.Name, localId + "|" + guid);
    }

    static bool IsGameDataTypesGuid(string guid)
    {
        if (string.IsNullOrEmpty(guid)) return false;
        string gdtGuid = AssetDatabase.AssetPathToGUID("Assets/Scripts/Data/GameDataTypes.cs");
        return !string.IsNullOrEmpty(gdtGuid)
               && string.Equals(guid, gdtGuid, StringComparison.OrdinalIgnoreCase);
    }

    static bool TryReadCachedScriptRef(Type soType, out long localId, out string newGuid)
    {
        localId = 0;
        newGuid = null;
        if (soType == null) return false;
        string raw = EditorPrefs.GetString(ScriptRefCachePrefix + soType.Name, "");
        if (string.IsNullOrEmpty(raw)) return false;
        int bar = raw.IndexOf('|');
        if (bar <= 0 || bar >= raw.Length - 1) return false;
        if (!long.TryParse(raw.Substring(0, bar), out localId)) return false;
        newGuid = raw.Substring(bar + 1);
        if (localId == 0) return false;
        if (localId == 11500000L && IsGameDataTypesGuid(newGuid)) return false;
        return !string.IsNullOrEmpty(newGuid) && newGuid.Length == 32;
    }

    /// <summary>
    /// True when fileID is usable for a multi-class GameDataTypes ScriptableObject.
    /// tip: fix-architect-layout-editor-gone — 11500000 resolves to WaveCasualtyEntry (first class)
    /// → ExtensionOfNativeClass + typed Load null + Stage Placer gone.
    /// </summary>
    static bool IsValidMultiClassScriptFileId(long fileId)
        => fileId != 0 && fileId != 11500000L;

    /// <summary>
    /// Unity YAML local fileID for a MonoScript class in a multi-class .cs file:
    /// MD4("s\0\0\0" + Namespace + Name) first 4 bytes LE int32.
    /// tip: fix-architect-layout-editor-gone
    /// </summary>
    public static int ComputeUnityYamlFileId(Type soType)
    {
        if (soType == null) return 0;
        string ns = soType.Namespace ?? "";
        return UnityYamlFileIdUtil.Compute(ns, soType.Name);
    }

    static string NamedMonoScriptAssetPath(Type soType)
        => soType == null ? null : "Assets/Scripts/Data/" + soType.Name + ".cs";

    /// <summary>
    /// tip: force-profile-monoscript-remap — resolve classic named MonoScript (fileID 11500000).
    /// </summary>
    static bool TryResolveFromNamedMonoScript(Type soType, out long localId, out string newGuid)
    {
        localId = 0;
        newGuid = null;
        try
        {
            string path = NamedMonoScriptAssetPath(soType);
            if (string.IsNullOrEmpty(path)) return false;
            newGuid = AssetDatabase.AssetPathToGUID(path);
            if (string.IsNullOrEmpty(newGuid) || newGuid.Length != 32) return false;
            var ms = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
            if (ms != null
                && AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out string g2, out long fid)
                && !string.IsNullOrEmpty(g2) && g2.Length == 32 && fid != 0
                && !(fid == 11500000L && IsGameDataTypesGuid(g2)))
            {
                localId = fid;
                newGuid = g2;
                return true;
            }
            localId = 11500000L;
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryResolveFromNamedMonoScript: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// tip: force-profile-monoscript-remap — write named MonoScript guid + 11500000 into asset YAML.
    /// </summary>
    static bool TryForceNamedMonoScriptRemap(string fullPath, Type soType)
    {
        try
        {
            if (!TryResolveFromNamedMonoScript(soType, out long fid, out string guid))
                return false;
            CacheScriptRef(soType, fid, guid);
            return TryRemapScriptGuid(fullPath, soType);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryForceNamedMonoScriptRemap: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Write GameDataTypes guid + MD4 class fileID into asset YAML (preserves assigns).
    /// tip: fix-church-stage-visuals — write YAML directly (do NOT call TryRemapScriptGuid → named preference).
    /// tip: fix-architect-layout-editor-gone — fallback when named MonoScript not imported yet.
    /// </summary>
    static bool TryForceMd4Remap(string fullPath, Type soType)
    {
        try
        {
            string gdtGuid = AssetDatabase.AssetPathToGUID("Assets/Scripts/Data/GameDataTypes.cs");
            if (string.IsNullOrEmpty(gdtGuid) || gdtGuid.Length != 32) return false;
            long fid = ComputeUnityYamlFileId(soType);
            if (!IsValidMultiClassScriptFileId(fid)) return false;
            CacheScriptRef(soType, fid, gdtGuid);
            return TryWriteScriptRefYaml(fullPath, soType, fid, gdtGuid);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryForceMd4Remap: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// tip: fix-church-stage-visuals — write m_Script YAML with an explicit fileID+guid (no ResolveScriptRef).
    /// </summary>
    static bool TryWriteScriptRefYaml(string fullPath, Type soType, long localId, string newGuid)
    {
        try
        {
            if (string.IsNullOrEmpty(fullPath) || !File.Exists(fullPath)) return false;
            if (string.IsNullOrEmpty(newGuid) || newGuid.Length != 32) return false;
            if (localId == 0) return false;
            if (localId == 11500000L && IsGameDataTypesGuid(newGuid)) return false;

            string yaml = File.ReadAllText(fullPath);
            string want = "m_Script: {fileID: " + localId + ", guid: " + newGuid + ", type: 3}";
            var reFull = new System.Text.RegularExpressions.Regex(
                @"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]+),\s*type:\s*3\}");
            var mFull = reFull.Match(yaml);
            if (mFull.Success)
            {
                string oldFileId = mFull.Groups[1].Value;
                string oldGuid = mFull.Groups[2].Value;
                if (string.Equals(oldGuid, newGuid, StringComparison.OrdinalIgnoreCase)
                    && string.Equals(oldFileId, localId.ToString(), StringComparison.Ordinal))
                    return false;
                string replaced = reFull.Replace(yaml, want, 1);
                if (replaced == yaml) return false;
                File.WriteAllText(fullPath, replaced);
                Debug.Log(
                    "[DemonKnight] Wrote " + soType.Name + " m_Script fileID "
                    + oldFileId + "→" + localId + " guid " + oldGuid + "→" + newGuid
                    + " (tip " + TipPackageId + ")");
                return true;
            }
            var reZero = new System.Text.RegularExpressions.Regex(
                @"m_Script:\s*\{fileID:\s*(-?\d+)\s*\}");
            var mZero = reZero.Match(yaml);
            if (!mZero.Success) return false;
            string replacedZero = reZero.Replace(yaml, want, 1);
            if (replacedZero == yaml) return false;
            File.WriteAllText(fullPath, replacedZero);
            Debug.Log(
                "[DemonKnight] Wrote " + soType.Name
                + " broken m_Script:{fileID:" + mZero.Groups[1].Value + "} → "
                + localId + "/" + newGuid + " (tip " + TipPackageId + ")");
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryWriteScriptRefYaml: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Resolve MonoScript fileID+guid for a Profile SO.
    /// tip: fix-church-stage-visuals — CharacterDatabase/Definition PREFER GameDataTypes MD4 (named stub = No script asset).
    /// tip: force-profile-monoscript-remap — other profiles PREFER named Assets/Scripts/Data/&lt;Type&gt;.cs (fileID 11500000).
    /// SoftPromote Persist unchanged.
    /// </summary>
    static bool TryResolveScriptRef(Type soType, out long localId, out string newGuid)
    {
        localId = 0;
        newGuid = null;

        // tip: fix-church-stage-visuals — CharDB/Definition always resolve to GDT MD4 first.
        if (PrefersGameDataTypesEmbedRemap(soType))
        {
            if (TryResolveFromGameDataTypesMonoScript(soType, out localId, out newGuid)
                || TryResolveMd4FileId(soType, out localId, out newGuid))
            {
                CacheScriptRef(soType, localId, newGuid);
                return true;
            }
        }

        // Mid-compile: never CreateInstance / CreateAsset — prefer cache / named / MD4.
        if (ScriptsBusy)
        {
            if (TryReadCachedScriptRef(soType, out localId, out newGuid))
                return true;
            if (TryResolveFromNamedMonoScript(soType, out localId, out newGuid))
            {
                CacheScriptRef(soType, localId, newGuid);
                return true;
            }
            return TryResolveMd4FileId(soType, out localId, out newGuid);
        }

        // 1) Prefer classic named MonoScript (filename == class) for profiles.
        if (TryResolveFromNamedMonoScript(soType, out localId, out newGuid))
        {
            CacheScriptRef(soType, localId, newGuid);
            return true;
        }

        // 2) Fall back: MonoScript living on GameDataTypes.cs with matching GetClass().
        if (TryResolveFromGameDataTypesMonoScript(soType, out localId, out newGuid))
        {
            CacheScriptRef(soType, localId, newGuid);
            return true;
        }

        // 3) Probe CreateAsset — accept named MonoScript 11500000; reject GDT+11500000 poison.
        const string probePath = "Assets/Resources/_DkScriptRemapProbe.asset";
        try
        {
            if (AssetDatabase.LoadMainAssetAtPath(probePath) != null)
                AssetDatabase.DeleteAsset(probePath);
            string probeFull = Path.Combine(
                Directory.GetParent(Application.dataPath)!.FullName,
                probePath.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(probeFull)) try { File.Delete(probeFull); } catch { /* ignore */ }
            if (File.Exists(probeFull + ".meta")) try { File.Delete(probeFull + ".meta"); } catch { /* ignore */ }

            var probe = ScriptableObject.CreateInstance(soType);
            AssetDatabase.CreateAsset(probe, probePath);
            AssetDatabase.SaveAssets();
            if (File.Exists(probeFull))
            {
                string py = File.ReadAllText(probeFull);
                var re = new System.Text.RegularExpressions.Regex(
                    @"m_Script:\s*\{fileID:\s*(-?\d+),\s*guid:\s*([0-9a-fA-F]+),\s*type:\s*3\}");
                var m = re.Match(py);
                AssetDatabase.DeleteAsset(probePath);
                if (m.Success)
                {
                    long fid = long.Parse(m.Groups[1].Value);
                    string g = m.Groups[2].Value;
                    string gdtGuid = AssetDatabase.AssetPathToGUID("Assets/Scripts/Data/GameDataTypes.cs");
                    // tip: force-profile-monoscript-remap — accept named MonoScript (11500000) OR GDT MD4.
                    string namedGuid = AssetDatabase.AssetPathToGUID(NamedMonoScriptAssetPath(soType) ?? "");
                    bool namedHit = fid == 11500000L
                        && !string.IsNullOrEmpty(namedGuid)
                        && string.Equals(g, namedGuid, StringComparison.OrdinalIgnoreCase);
                    bool gdtHit = IsValidMultiClassScriptFileId(fid)
                        && !string.IsNullOrEmpty(g) && g.Length == 32
                        && (string.IsNullOrEmpty(gdtGuid)
                            || string.Equals(g, gdtGuid, StringComparison.OrdinalIgnoreCase));
                    if ((namedHit || gdtHit) && !string.IsNullOrEmpty(g) && g.Length == 32)
                    {
                        localId = fid;
                        newGuid = g;
                        CacheScriptRef(soType, localId, newGuid);
                        return true;
                    }
                }
            }
            else
            {
                try { AssetDatabase.DeleteAsset(probePath); } catch { /* ignore */ }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] ScriptRef probe soft-fail: " + ex.Message);
            try { AssetDatabase.DeleteAsset(probePath); } catch { /* ignore */ }
        }

        // 4) MonoScript.FromScriptableObject — prefer named path; else GameDataTypes multi-class.
        try
        {
            var tmp = ScriptableObject.CreateInstance(soType);
            var ms = MonoScript.FromScriptableObject((ScriptableObject)tmp);
            UnityEngine.Object.DestroyImmediate(tmp);
            if (ms != null)
            {
                string scriptPath = AssetDatabase.GetAssetPath(ms) ?? "";
                bool onNamed = soType != null
                    && scriptPath.Replace('\\', '/')
                        .EndsWith("/" + soType.Name + ".cs", StringComparison.OrdinalIgnoreCase);
                bool onGdt = scriptPath.Replace('\\', '/')
                    .EndsWith("GameDataTypes.cs", StringComparison.OrdinalIgnoreCase);
                if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out newGuid, out localId)
                    && !string.IsNullOrEmpty(newGuid) && newGuid.Length == 32
                    && localId != 0
                    && !(localId == 11500000L && IsGameDataTypesGuid(newGuid))
                    && (onNamed || (onGdt && IsValidMultiClassScriptFileId(localId))))
                {
                    CacheScriptRef(soType, localId, newGuid);
                    return true;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryResolveScriptRef FromSO: " + ex.Message);
        }

        if (TryReadCachedScriptRef(soType, out localId, out newGuid))
            return true;
        return TryResolveMd4FileId(soType, out localId, out newGuid);
    }

    /// <summary>
    /// Find the MonoScript asset at GameDataTypes.cs whose GetClass() equals soType.
    /// tip: fix-architect-layout-editor-gone — NO 11500000 false-success fallback.
    /// </summary>
    static bool TryResolveFromGameDataTypesMonoScript(Type soType, out long localId, out string newGuid)
    {
        localId = 0;
        newGuid = null;
        const string gdtPath = "Assets/Scripts/Data/GameDataTypes.cs";
        try
        {
            UnityEngine.Object[] all = AssetDatabase.LoadAllAssetsAtPath(gdtPath);
            if (all == null || all.Length == 0) return false;
            for (int i = 0; i < all.Length; i++)
            {
                var ms = all[i] as MonoScript;
                if (ms == null) continue;
                Type cls = null;
                try { cls = ms.GetClass(); } catch { cls = null; }
                if (cls == null || cls != soType) continue;
                if (AssetDatabase.TryGetGUIDAndLocalFileIdentifier(ms, out newGuid, out localId)
                    && !string.IsNullOrEmpty(newGuid) && newGuid.Length == 32
                    && IsValidMultiClassScriptFileId(localId))
                    return true;
            }
            // tip: fix-architect-layout-editor-gone — do NOT return 11500000 (WaveCasualtyEntry).
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] TryResolveFromGameDataTypesMonoScript: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Deterministic multi-class MonoScript fileID from Unity's MD4 YAML algorithm + GDT guid.
    /// tip: fix-architect-layout-editor-gone
    /// </summary>
    static bool TryResolveMd4FileId(Type soType, out long localId, out string newGuid)
    {
        localId = 0;
        newGuid = null;
        try
        {
            newGuid = AssetDatabase.AssetPathToGUID("Assets/Scripts/Data/GameDataTypes.cs");
            if (string.IsNullOrEmpty(newGuid) || newGuid.Length != 32) return false;
            localId = ComputeUnityYamlFileId(soType);
            if (!IsValidMultiClassScriptFileId(localId)) return false;
            CacheScriptRef(soType, localId, newGuid);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Unity YAML FileIDUtil (MD4) for multi-class MonoScript local identifiers.</summary>
    static class UnityYamlFileIdUtil
    {
        public static int Compute(string typeNamespace, string typeName)
        {
            byte[] input = Encoding.UTF8.GetBytes("s\0\0\0" + (typeNamespace ?? "") + (typeName ?? ""));
            uint a = 0x67452301u, b = 0xefcdab89u, c = 0x98badcfeu, d = 0x10325476u;
            int orig = input.Length;
            int padLen = (56 - ((orig + 1) % 64) + 64) % 64;
            byte[] padded = new byte[orig + 1 + padLen + 8];
            Buffer.BlockCopy(input, 0, padded, 0, orig);
            padded[orig] = 0x80;
            ulong bits = (ulong)orig * 8UL;
            for (int i = 0; i < 8; i++)
                padded[padded.Length - 8 + i] = (byte)((bits >> (8 * i)) & 0xff);
            for (int off = 0; off < padded.Length; off += 64)
            {
                uint[] X = new uint[16];
                for (int i = 0; i < 16; i++)
                    X[i] = BitConverter.ToUInt32(padded, off + i * 4);
                uint aa = a, bb = b, cc = c, dd = d;
                int[] i1 = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
                int[] s1 = { 3, 7, 11, 19, 3, 7, 11, 19, 3, 7, 11, 19, 3, 7, 11, 19 };
                for (int i = 0; i < 16; i++)
                {
                    a = RL(a + ((b & c) | ((~b) & d)) + X[i1[i]], s1[i]);
                    uint t = d; d = c; c = b; b = a; a = t;
                }
                int[] i2 = { 0, 4, 8, 12, 1, 5, 9, 13, 2, 6, 10, 14, 3, 7, 11, 15 };
                int[] s2 = { 3, 5, 9, 13, 3, 5, 9, 13, 3, 5, 9, 13, 3, 5, 9, 13 };
                for (int i = 0; i < 16; i++)
                {
                    a = RL(a + ((b & c) | (b & d) | (c & d)) + X[i2[i]] + 0x5a827999u, s2[i]);
                    uint t = d; d = c; c = b; b = a; a = t;
                }
                int[] i3 = { 0, 8, 4, 12, 2, 10, 6, 14, 1, 9, 5, 13, 3, 11, 7, 15 };
                int[] s3 = { 3, 9, 11, 15, 3, 9, 11, 15, 3, 9, 11, 15, 3, 9, 11, 15 };
                for (int i = 0; i < 16; i++)
                {
                    a = RL(a + (b ^ c ^ d) + X[i3[i]] + 0x6ed9eba1u, s3[i]);
                    uint t = d; d = c; c = b; b = a; a = t;
                }
                a += aa; b += bb; c += cc; d += dd;
            }
            return (int)a;
        }

        static uint RL(uint x, int n) => (x << n) | (x >> (32 - n));
    }

    /// <summary>Never hand Architect a CreateInstance stand-in — Persist would SetDirty a non-asset.</summary>
    static T RefuseStandIn<T>(T loaded, T created, string assetPath) where T : ScriptableObject
    {
        if (loaded != null && !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(loaded)))
            return loaded;
        if (created != null && !string.IsNullOrEmpty(AssetDatabase.GetAssetPath(created)))
            return created;
        Debug.LogError(
            "[DemonKnight] Ensure refused CreateInstance stand-in for " + assetPath
            + " — typed Load failed after CreateAsset. Run Arthurian → Ensure Stage Layout Profile.");
        return loaded ?? created;
    }

    /// <summary>Keep fresh m_Script header; transplant church/battle/parallax lists from backup YAML.</summary>
    static string TransplantStageLayoutLists(string freshYaml, string backupYaml)
        => TransplantFromField(freshYaml, backupYaml, "churchPewSlots:");

    static string TransplantFromField(string freshYaml, string backupYaml, string fieldMarker)
    {
        if (string.IsNullOrEmpty(freshYaml) || string.IsNullOrEmpty(backupYaml)) return freshYaml;
        int backupData = IndexOfYamlField(backupYaml, fieldMarker);
        int freshData = IndexOfYamlField(freshYaml, fieldMarker);
        if (backupData < 0 || freshData < 0) return freshYaml;
        return freshYaml.Substring(0, freshData) + backupYaml.Substring(backupData);
    }

    static int IndexOfYamlField(string yaml, string fieldMarker)
    {
        // Prefer indented Unity YAML field ("  churchPewSlots:").
        string indented = "\n  " + fieldMarker;
        int i = yaml.IndexOf(indented, StringComparison.Ordinal);
        if (i >= 0) return i;
        string bare = "\n" + fieldMarker;
        return yaml.IndexOf(bare, StringComparison.Ordinal);
    }

    public static bool HostsLookStalePublic() => HostsLookStale();

    static bool HostsLookStale()
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        string pv = Path.Combine(root, "Assets", "Editor", "DemonKnightPackageVersion.cs");
        string arch = Path.Combine(root, "Assets", "Editor", "ArthurianArtArchitectWindow.cs");
        string sync = Path.Combine(root, "Assets", "Editor", "ArthurianSyncFromGitHub.cs");
        if (!File.Exists(pv) || !File.Exists(arch)) return true;
        string tipEscape = Path.Combine(root, "Assets", "Editor", "DemonKnightTipEscape.cs");
        if (!File.Exists(tipEscape)) return true;
        string pvBody = File.ReadAllText(pv);
        string archBody = File.ReadAllText(arch);
        if (pvBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0) return true;
        if (archBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0) return true;
        if (archBody.IndexOf("WipeModularPaperdollAssets", StringComparison.Ordinal) >= 0) return true;
        foreach (string m in StaleHostMarkers)
        {
            if (m == TipPackageId) continue;
            // tip: fix-architect-pool-load-list — only Id / UiBuildId assignments (bare "m" matches
            // StalePackageIds / comment lists → false-positive → Escape every OnLoad → compile loop).
            if (archBody.IndexOf("UiBuildId = \"" + m + "\"", StringComparison.Ordinal) >= 0) return true;
            if (pvBody.IndexOf("Id = \"" + m + "\"", StringComparison.Ordinal) >= 0) return true;
        }
        if (File.Exists(sync))
        {
            string s = File.ReadAllText(sync);
            if (s.IndexOf(TipPackageId, StringComparison.Ordinal) < 0) return true;
            if (s.IndexOf("HardRestoreNamedProfileScripts", StringComparison.Ordinal) < 0) return true;
            // HardTip-first without tip/main preference = breakglass trap.
            if (s.IndexOf("HardTip-first", StringComparison.Ordinal) >= 0
                && s.IndexOf("tip of main + branch tip FIRST", StringComparison.OrdinalIgnoreCase) < 0
                && s.IndexOf("API tip + raw@main FIRST", StringComparison.OrdinalIgnoreCase) < 0)
                return true;
        }
        // CS0246: Escape must re-pull when GameDataTypes is missing Profile SO classes.
        if (DemonKnightPackageVersion.NamedProfileScriptsNeedRestore(root)) return true;
        return false;
    }

    public static string EscapeStaleHostsAndRebuildPewLibrary()
    {
        var log = new StringBuilder();
        log.AppendLine("Escape → tip package " + TipPackageId);
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tip = TryResolveTipSha() ?? "main";
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        // tip: fix-architect-pool-load-list — stub leftover named *Profile.cs before host pull.
        try
        {
            int n = ArthurianSyncFromGitHub.NukeNamedProfileFiles(root);
            if (n > 0) log.AppendLine("NukeNamedProfile files: " + n);
        }
        catch (Exception ex) { log.AppendLine("NukeNamedProfile: " + ex.Message); }
        string[] rels =
        {
            "Assets/Editor/DemonKnightTipEscape.cs",
            "Assets/Editor/DemonKnightPackageVersion.cs",
            // tip: fix-architect-pool-load-list — Profile SOs live in GameDataTypes (MustRestore).
            "Assets/Scripts/Data/GameDataTypes.cs",
            "Assets/Scripts/UI/SceneBackgroundApplier.cs",
            "Assets/Scripts/UI/ClassSpritePoolApplier.cs",
            "Assets/Editor/ArthurianSyncFromGitHub.cs",
            "Assets/Editor/ArthurianMenuBootstrap.cs",
            "Assets/Editor/ArthurianArtArchitectWindow.cs",
            "Assets/Editor/ArthurianStageLayoutProfileEnsure.cs",
            "Assets/Editor/ArthurianArchitectBuildPersist.cs",
        };
        int ok = 0;
        foreach (string rel in rels)
        {
            try
            {
                string body = DownloadMainFirst(rel, tip);
                if (string.IsNullOrEmpty(body) || body.Length < 80 || LooksTiny404(body))
                    throw new Exception("bad body len=" + (body == null ? 0 : body.Length));
                if (rel.EndsWith("DemonKnightPackageVersion.cs", StringComparison.OrdinalIgnoreCase))
                {
                    if (body.Length < 500) throw new Exception("PackageVersion too small");
                    if (body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
                        throw new Exception("PackageVersion missing " + TipPackageId);
                    // Never re-land breakglass PackageVersion.
                    if (body.IndexOf("Id = \"architect-breakglass-hosts\"", StringComparison.Ordinal) >= 0)
                        throw new Exception("rejected breakglass PackageVersion");
                }
                // tip: hard-gdt-partial-seal — NEVER EscapeBreakglass-overwrite GDT with non-partial (3888/4031 trap).
                if (rel.EndsWith("GameDataTypes.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("partial class CharacterDatabase", StringComparison.Ordinal) < 0
                        || body.IndexOf("partial class CharacterDefinition", StringComparison.Ordinal) < 0))
                    throw new Exception("REFUSED non-partial GameDataTypes Character* (CS0260 belt)");
                string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                if (ArthurianSyncFromGitHub.WriteTextIfChanged(dest, body))
                {
                    ok++;
                    log.AppendLine($"Wrote {rel} ({body.Length} B)");
                    Debug.Log($"[DemonKnight] EscapeBreakglass wrote {rel} ({body.Length} bytes)");
                }
                else
                {
                    log.AppendLine($"SKIP unchanged {rel}");
                }
            }
            catch (Exception ex)
            {
                log.AppendLine($"MISS {rel}: {ex.Message}");
                Debug.LogWarning($"[DemonKnight] EscapeBreakglass miss {rel}: {ex.Message}");
            }
        }
        // tip: hard-gdt-partial-seal — always offline-patch + Seal GDT after EscapeBreakglass host pull.
        try
        {
            int gp = ArthurianSyncFromGitHub.EnsureGdtCharacterPartialsOnDisk(root, log);
            if (gp > 0) { ok += gp; log.AppendLine("EnsureGdtCharacterPartials after EscapeBreakglass " + gp); }
            int seal = ArthurianSyncFromGitHub.SealGdtCharacterPartialsAfterSync(root);
            if (seal > 0) { ok += seal; log.AppendLine("SealGdtCharacterPartials after EscapeBreakglass " + seal); }
        }
        catch (Exception exGp) { log.AppendLine("Ensure/SealGdt after EscapeBreakglass: " + exGp.Message); }
        // tip: fix-architect-pool-load-list — Refresh only when bytes changed.
        if (ok > 0) AssetDatabase.Refresh();
        log.AppendLine($"Hosts written: {ok}/{rels.Length}");
        if (!EditorApplication.isCompiling && !EditorApplication.isUpdating)
            log.AppendLine(RebuildPewLibraryFromSplices());
        log.AppendLine("Wait compile → Diagnose must show " + TipPackageId + ".");
        log.AppendLine("Then Force Delete+Sync ALL Scripts → New Game.");
        log.AppendLine("Bind log: body=<spliced name> outfit=NULL head=NULL.");
        return log.ToString();
    }

    /// <summary>Clear Pose_/Outfit_/Head_ placeholders; fill basePoses from Assets/Art/Spliced/Sprite.</summary>
    public static string RebuildPewLibraryFromSplices()
    {
        var log = new StringBuilder();
        try
        {
            // Prefer tip PackageVersion wipe when compiled.
            // tip: fix-error-pause-lognoise — WipeModularPaperdollAssets(bool) needs args;
            // Invoke(null,null) → "Number of parameters specified does not match".
            try
            {
                var wipeType = Type.GetType("DemonKnightPackageVersion")
                               ?? Type.GetType("DemonKnightPackageVersion, Assembly-CSharp-Editor");
                var flags = System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static;
                var wipe = wipeType?.GetMethod("WipeModularPaperdollAssets", flags, null, Type.EmptyTypes, null)
                           ?? wipeType?.GetMethod("WipeModularPaperdollAssets", flags, null, new[] { typeof(bool) }, null);
                if (wipe != null)
                {
                    object r = wipe.GetParameters().Length == 0
                        ? wipe.Invoke(null, null)
                        : wipe.Invoke(null, new object[] { true });
                    log.AppendLine("PackageVersion wipe: " + r);
                }
            }
            catch (Exception ex)
            {
                log.AppendLine("PackageVersion wipe skip: " + ex.Message);
            }

            EnsureFolderPath("Assets/Art/Modular");
            EnsureFolderPath("Assets/Resources/Art/Modular");
            EnsureFolderPath(SplicedSpriteFolder);

            var art = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(ArtLibPath);
            if (art == null)
            {
                art = ScriptableObject.CreateInstance<ModularSpriteLibrary>();
                art.EnsureSizedArrays();
                AssetDatabase.CreateAsset(art, ArtLibPath);
            }

            // Strip paperdoll arrays + placeholder basePoses.
            art.outfits = Array.Empty<Sprite>();
            art.heads = Array.Empty<ModularHeadEntry>();
            art.props = Array.Empty<Sprite>();
            if (art.animClips != null)
            {
                art.animClips.RemoveAll(e =>
                    e == null || !string.Equals(e.category, "Sprite", StringComparison.OrdinalIgnoreCase));
            }

            var spliced = LoadSplicedSprites();
            if (spliced.Count > 0)
            {
                art.basePoses = spliced.ToArray();
                log.AppendLine($"basePoses ← {spliced.Count} from {SplicedSpriteFolder}");
                foreach (var sp in spliced)
                    if (sp != null) log.AppendLine("  + " + sp.name);
            }
            else
            {
                // Empty — NOT paperdoll-shaped Pose_/Outfit_ placeholders.
                art.basePoses = Array.Empty<Sprite>();
                Array.Resize(ref art.basePoses, 4);
                log.AppendLine("No sprites in " + SplicedSpriteFolder
                               + " — left empty (solid pew color until Save Splices).");
            }

            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssets();

            if (AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(ResLibPath) != null)
                AssetDatabase.DeleteAsset(ResLibPath);
            AssetDatabase.CopyAsset(ArtLibPath, ResLibPath);
            var res = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(ResLibPath);
            if (res != null)
            {
                res.outfits = Array.Empty<Sprite>();
                res.heads = Array.Empty<ModularHeadEntry>();
                res.props = Array.Empty<Sprite>();
                if (spliced.Count > 0) res.basePoses = spliced.ToArray();
                else
                {
                    res.basePoses = Array.Empty<Sprite>();
                    Array.Resize(ref res.basePoses, 4);
                }
                EditorUtility.SetDirty(res);
                AssetDatabase.SaveAssets();
            }
            AssetDatabase.Refresh();
            TownsfolkVisualApplier.SetLibrary(null);
            log.AppendLine("Resources copy updated. Stop Play → New Game.");
        }
        catch (Exception ex)
        {
            log.AppendLine("Rebuild ERROR: " + ex.Message);
            Debug.LogWarning("[DemonKnight] RebuildPewLibraryFromSplices: " + ex.Message);
        }
        return log.ToString().TrimEnd();
    }

    static List<Sprite> LoadSplicedSprites()
    {
        var list = new List<Sprite>();
        if (!AssetDatabase.IsValidFolder(SplicedSpriteFolder)) return list;
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { SplicedSpriteFolder });
        var seen = new HashSet<string>();
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (!seen.Add(path)) continue;
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null) continue;
            if (IsPaperdollPlaceholderName(sp.name)) continue;
            list.Add(sp);
        }
        list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        return list;
    }

    public static bool IsPaperdollPlaceholderName(string name)
    {
        if (string.IsNullOrEmpty(name)) return true;
        if (name.StartsWith("Pose_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("Outfit_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("Head_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("Prop_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("DK_Pose_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("DK_Outfit_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("DK_Head_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.StartsWith("DK_Sprite_", StringComparison.OrdinalIgnoreCase)) return true;
        if (name.IndexOf("Prepared_Pose", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        if (name.IndexOf("Prepared_Outfit", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        if (name.IndexOf("Prepared_Head", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    static string TryResolveTipSha()
    {
        try
        {
            using var wc = new EscapeTimeoutWebClient();
            wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
            wc.Headers.Add("User-Agent", "DemonKnight-EscapeBreakglass/" + TipPackageId);
            wc.Headers.Add("Accept", "application/vnd.github.v3+json");
            string json = wc.DownloadString("https://api.github.com/repos/" + Repo + "/commits/main");
            if (json.Length > 50 && json.TrimStart().StartsWith("{", StringComparison.Ordinal))
            {
                int colon = json.IndexOf(':');
                int q1 = colon >= 0 ? json.IndexOf('"', colon + 1) : -1;
                int q2 = q1 >= 0 ? json.IndexOf('"', q1 + 1) : -1;
                if (q1 >= 0 && q2 == q1 + 41)
                {
                    string sha = json.Substring(q1 + 1, 40);
                    if (System.Text.RegularExpressions.Regex.IsMatch(sha, "^[0-9a-f]{40}$"))
                        return sha;
                }
            }
        }
        catch { /* ignore */ }
        return null;
    }

    sealed class EscapeTimeoutWebClient : WebClient
    {
        const int TimeoutMs = 20000;

        protected override WebRequest GetWebRequest(Uri address)
        {
            WebRequest request = base.GetWebRequest(address);
            request.Timeout = TimeoutMs;
            if (request is HttpWebRequest http)
                http.ReadWriteTimeout = TimeoutMs;
            return request;
        }
    }

    static string DownloadMainFirst(string rel, string tip)
    {
        try
        {
            if (ArthurianSyncFromGitHub.TryGetForceSyncCachedBody(rel, out string cached)
                && !LooksTiny404(cached) && cached.Length > 80)
                return cached;
        }
        catch { /* Sync host missing mid-upgrade */ }

        string sha = tip;
        try
        {
            string runSha = ArthurianSyncFromGitHub.ResolveMainSha();
            if (!string.IsNullOrEmpty(runSha) && runSha.Length >= 7) sha = runSha;
        }
        catch { /* Sync host missing */ }
        if (string.IsNullOrEmpty(sha)) sha = "main";
        string[] refs = string.Equals(sha, "main", StringComparison.OrdinalIgnoreCase)
            ? new[] { "main" }
            : new[] { sha, "main" };
        Exception last = null;
        for (int i = 0; i < refs.Length; i++)
        {
            string url = RawBase + refs[i] + "/" + rel;
            try
            {
                using var wc = new EscapeTimeoutWebClient();
                wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                wc.Headers.Add("User-Agent", "DemonKnight-EscapeBreakglass/" + TipPackageId);
                wc.Headers.Add("Cache-Control", "no-cache, no-store");
                string body = wc.DownloadString(url);
                if (!LooksTiny404(body) && body.Length > 80)
                {
                    try { ArthurianSyncFromGitHub.RememberForceSyncBody(rel, body); } catch { /* ignore */ }
                    return body;
                }
                last = new Exception("tiny/404 " + url);
            }
            catch (Exception ex)
            {
                last = ex;
                string msg = ex.Message ?? "";
                if (ex is WebException web && web.Status == WebExceptionStatus.Timeout
                    || msg.IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0)
                    throw new Exception("download timed out for " + rel + ": " + msg);
            }
        }
        throw last ?? new Exception("download failed " + rel);
    }

    static bool LooksTiny404(string body)
    {
        if (string.IsNullOrEmpty(body)) return true;
        if (body.Length >= 512) return false;
        string t = body.TrimStart();
        return t.StartsWith("404", StringComparison.Ordinal)
               || t.IndexOf("404: Not Found", StringComparison.OrdinalIgnoreCase) >= 0
               || t.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
               || t.StartsWith("<html", StringComparison.OrdinalIgnoreCase);
    }

    static void EnsureFolderPath(string folder)
    {
        if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder)) return;
        string[] parts = folder.Replace('\\', '/').Split('/');
        string cur = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = cur + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(cur, parts[i]);
            cur = next;
        }
    }
}
#endif
