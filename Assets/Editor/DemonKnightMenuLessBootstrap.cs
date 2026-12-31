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
// tip: tab8-playlist — Menu-less recovery for Tab 8 playlist; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — Menu-less recovery for Awards HUD; purple rivalry covers stay; SoftPromote Persist untouched.
// tip: rivalry-highlight — Menu-less recovery for purple rivalry covers; SoftPromote Persist untouched.
// tip: upgrade-hud — Menu-less recovery for Awards HUD; SoftPromote Persist untouched.
// tip: battle-attack-leap — Menu-less recovery for battle attack leaps; SoftPromote Persist untouched.
// tip: battle-dice-turns — Menu-less recovery for sequential dice battle turns; SoftPromote Persist untouched.
// tip: victory-leaderboard — Menu-less recovery for victory leaderboard overlay; SoftPromote Persist untouched.
// tip: victory-panel-spacing — Menu-less recovery for spaced victory screens; SoftPromote Persist untouched.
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
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Reflection;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu-less tip recovery when Arthurian menus vanish (Editor compile broken / TipEscape missing).
/// Zero deps on TipEscape / Sync types so THIS file can still compile and HardWrite FULL tip hosts
/// from raw@main, then HardWrite the FULL Scripts+Editor tree (not 4 files only).
/// StageParallaxController is NESTED inside GameLoopManager.cs (DA-59 embed) — not a separate file.
/// SoftPromote Persist tip strings untouched.
/// tip: fix-menuless-cs1525 — reject mangled `/    // tip` / HTML HardWrites; tip history lives inside class body.
/// </summary>
public static class DemonKnightMenuLessBootstrap
{
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef HardWrite FULL Editor tip (Arthurian menus without Assembly-CSharp-Editor); SoftPromote Persist untouched.
        // tip: fix-tipescape-sync-pair — TipEscape+Sync pair HardWrite (CS0117 MenuLessSyntaxOk); SoftPromote Persist untouched.

    // tip: fix-tipescape-chardbpath-cs0128 — TipEscape DiskNeedsEscape rename charDbPath/charDefPath (CS0128); SoftPromote Persist untouched.
    // tip: fix-menuless-cs1525 — tip history MUST stay as // inside class (never splice into /// <summary>).
    // tip: enter-church-pool-stage — TipLadder TownRNG+church+thin CharDB; SoftPromote Persist untouched.
    // tip: fixmissing-runquiet-api — TipLadder FixMissing+Ensure RunQuiet pair; SoftPromote Persist untouched.
    // tip: safe-mode-cs0260-escape — empty Character* + asmdef Safe Mode escape; SoftPromote Persist untouched.
    // tip: hard-gdt-partial-seal — prior Seal (menus never ran in Safe Mode). SoftPromote Persist untouched.
    // tip: hard-gdt-partial-land — prior TipLadder GDT-before-Character* (still lost to stale Sync overwrite).
    // tip: fix-chardb-partial — CharacterDatabase/Definition GDT embeds must be partial (CS0260); SoftPromote Persist untouched.
    // tip: fix-church-missing-scripts — church Behaviour Missing Script companion; SoftPromote Persist untouched.
    // tip: fix-church-stage-visuals — CharDB GDT MD4 + church BG + ResolveMainSha cache companion; SoftPromote Persist untouched.
    // tip: fix-townrng-object-ambiguity — TownRNG CS0104 UnityEngine.Object companion; SoftPromote Persist untouched.
    // tip: fix-church-blue-chardb — CharacterDatabase Quiet Remap companion; SoftPromote Persist untouched.
    // tip: mainmenuui-full-host — HardWrite FULL Sync (~220KB) + MainMenuUI (~47KB); SoftPromote Persist untouched.
    // tip: full-script-tree-sync — MenuLess HardWrite FULL Scripts+Editor tree.
    // tip: tipladder-church-lambda-pin — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
    public const string TipPackageId = "battle-flip-removal";
    
    // tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
    // tip: tipladder-church-lambda-pin — TipEscape TipLadder FIRST HardTip-pin Church (lambda) then GameLoop/UVA/VSB; SoftPromote Persist never FORCE overwrite.
    // tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched.
    // tip: sync-accept-tip-actors — Sync ACCEPT tip UnitVisualActor facing + VictoryStarBadge SetSuppressed; SoftPromote Persist untouched.
    // tip: battle-bg-fullscreen — still+video cover full battleground stage (14×8); SoftPromote Persist untouched.
    // tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched.
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — MenuLess TipPackageId bump static Tab 6 class slots; SoftPromote Persist untouched.
    // tip: pew-return-stars-night — MenuLess TipPackageId bump pew return with ★; SoftPromote Persist untouched.
    // tip: timer-auto-march-countdown — MenuLess TipPackageId bump Horde 0 → 10s auto-march; SoftPromote Persist untouched.
    // tip: trait-rivalry-renames — MenuLess TipPackageId bump Volunteer/Crusader rivalries; SoftPromote Persist untouched.
    // tip: full-report-traits-gate — MenuLess TipPackageId bump Full Report traits gate; SoftPromote Persist untouched.
    // tip: train-live-refresh — MenuLess TipPackageId bump Train live refresh; SoftPromote Persist untouched.
    // tip: warband-panel-intel-gate — MenuLess TipPackageId bump warband panel Scout/Investigate gate; SoftPromote Persist untouched.
    // tip: warband-pew-persist — MenuLess TipPackageId bump survivors/pew persist; SoftPromote Persist untouched.
    // tip: battle-class-sprite-slots — MenuLess TipPackageId bump Tab 6 battle class sprites; SoftPromote Persist untouched.
// tip: fix-manual-facing-buttons — MenuLess TipPackageId bump Flip Good / Flip Evil; SoftPromote Persist untouched.
    // tip: fix-separate-good-evil-facing — MenuLess TipPackageId bump independent facing; SoftPromote Persist untouched.
        // tip: fix-battleground-good-faces-east — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: fix-tmp-menu-glyph — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: restore-tryblock-paused-town-action — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: battleground-architect-bg-slot — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: fix-tryblock-paused-town-action — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: fix-church-recruit-inspect — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — MenuLess TipPackageId bump; SoftPromote Persist untouched.
    const string Repo = "airizarry9938/DemonKnight";
    const string RawBase = "https://raw.githubusercontent.com/" + Repo + "/";
    const string SessionGate = "DemonKnight.MenuLess.OnLoadDone." + TipPackageId;
    const string PrefsOkKey = "DemonKnight.MenuLess.LastOk." + TipPackageId;
    const string FullTreeSessionGate = "DemonKnight.MenuLess.FullTreeArmed." + TipPackageId;
    /// <summary>HardTip pin → panel-cutoff-slowdown feature d153dee. SoftPromote Persist untouched.</summary>
    public const string HardTipSha = "09d58dbc6ad3ea5785ceff4e328109a59a878a61";

    /// <summary>
    /// Critical FULL hosts restored without needing Arthurian menu already present.
    /// StageParallaxController lives inside GameLoopManager.cs — do NOT add a separate path.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static readonly string[] MenuRecoveryCorePaths =
    {
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef escape (Arthurian without Editor siblings).
        "Assets/Editor/SafeModeCs0260Escape/DemonKnightSafeModeCs0260Escape.cs",
        "Assets/Editor/SafeModeCs0260Escape/DemonKnight.SafeModeEscape.asmdef",
        "Assets/Scripts/UI/MainMenuUI.cs",
        "Assets/Scripts/Systems/GameLoopManager.cs", // embeds StageParallaxController (DA-59)
        // tip: overhaul-autobattler-cs0246 — MenuLess recovery writes AutoBattlerEngine with GameLoop.
        "Assets/Scripts/Combat/AutoBattlerEngine.cs",
        "Assets/Editor/ArthurianSyncFromGitHub.cs",
        "Assets/Editor/DemonKnightTipEscape.cs",
        "Assets/Editor/ArthurianFixMissingScripts.cs",
        "Assets/Editor/ArthurianStageLayoutProfileEnsure.cs",
        "Assets/Editor/ArthurianMenuBootstrap.cs",
        "Assets/Editor/DemonKnightPackageVersion.cs",
        "Assets/Editor/DemonKnightMenuLessBootstrap.cs",
    };

    /// <summary>
    /// Full Scripts+Editor tree synced from tip of main after core HardWrite.
    /// Mirrors ArthurianSyncFromGitHub.ScriptPaths — Force Delete+Sync recovery without Arthurian menu.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static readonly string[] FullScriptsAndEditorPaths =
    {
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef FIRST.
        "Assets/Editor/SafeModeCs0260Escape/DemonKnightSafeModeCs0260Escape.cs",
        "Assets/Editor/SafeModeCs0260Escape/DemonKnight.SafeModeEscape.asmdef",
        "Assets/Editor/ArthurianSyncFromGitHub.cs",
        "Assets/Editor/ArthurianMenuBootstrap.cs",
        "Assets/Editor/DemonKnightPackageVersion.cs",
        "Assets/Editor/DemonKnightMenuLessBootstrap.cs",
        "Assets/Editor/DemonKnightTipEscape.cs",
        "Assets/Editor/DemonKnightAutoRepairGate.cs",
        "Assets/Scripts/Systems/DemonKnightCompatApi.cs",
        "Assets/Scripts/Data/GameDataTypes.cs",
        "Assets/Scripts/Data/StageLayoutProfile.cs",
        "Assets/Scripts/Data/SceneBackgroundProfile.cs",
        "Assets/Scripts/Data/ClassSpritePoolProfile.cs",
        "Assets/Scripts/Data/LegendPewPortraitProfile.cs",
        "Assets/Scripts/Data/BattleGoodEvilSpritePoolProfile.cs",
        // tip: somerset-gameplay-overhaul — Tab 7 profile + battle player with GDT.
        "Assets/Scripts/Data/UnitCombatPresentationProfile.cs",
        "Assets/Scripts/Combat/CombatPresentationPlayer.cs",
        // tip: tab8-playlist — FullScripts must include Tab 8 playlist runtime.
        "Assets/Scripts/Data/MusicPlaylistProfile.cs",
        "Assets/Scripts/Systems/MusicPlaylistPlayer.cs",
        "Assets/Scripts/Systems/SomersetAudioSettings.cs",
        "Assets/Scripts/Data/UiPanelDesignProfile.cs",
        "Assets/Scripts/Data/UiButtonDesignProfile.cs",
        "Assets/Scripts/UI/SomersetUiDesignApplier.cs",
        // tip: favorite-heart-land — FullScripts must include FavoriteHeartBadge thin partial.
        "Assets/Scripts/UI/FavoriteHeartBadge.cs",
        "Assets/Scripts/Data/ModularSpriteLibrary.cs",
        "Assets/Editor/ArthurianStageLayoutProfileEnsure.cs",
        "Assets/Editor/ArthurianArchitectBuildPersist.cs",
        "Assets/Editor/ArthurianArtArchitectWindow.cs",
        "Assets/Scripts/UI/SceneBackgroundApplier.cs",
        "Assets/Scripts/UI/ClassSpritePoolApplier.cs",
        "Assets/Scripts/UI/MenuListSortBar.cs",
        "Assets/Scripts/UI/PewSeatHoverHighlight.cs",
        "Assets/Scripts/UI/SomersetChurchUI.cs",
        // tip: seatview-flashthief-cs0103 — FullScripts writes PaperDoll with Church.
        "Assets/Scripts/UI/PaperDollSeatView.cs",
        "Assets/Scripts/UI/TownsfolkVisualApplier.cs",
        "Assets/Scripts/Systems/GameLoopManager.cs",
        // tip: overhaul-autobattler-cs0246 — FullScripts writes AutoBattlerEngine with GameLoop.
        "Assets/Scripts/Combat/AutoBattlerEngine.cs",
        "Assets/Scripts/UI/ChurchStageUIController.cs",
        "Assets/Scripts/UI/WaveBossHudView.cs",
        "Assets/Scripts/Combat/BattlefieldVisualizer.cs",
        "Assets/Scripts/Combat/BattleBossDialogUI.cs",
        "Assets/Scripts/Combat/DemonHordeGenerator.cs",
        "Assets/Scripts/Combat/FloatingCombatText.cs",
        "Assets/Scripts/Combat/BattleCombatLegendHUD.cs",
        "Assets/Scripts/Combat/UnitVisualActor.cs",
        "Assets/Scripts/Data/TownsfolkAppearance.cs",
        "Assets/Scripts/Data/Characters/CharacterDefinition.cs",
        "Assets/Scripts/Data/Characters/CharacterDatabase.cs",
        "Assets/Scripts/Data/SomersetRunes.cs",
        "Assets/Scripts/Data/SomersetVisualDatabase.cs",
        "Assets/Scripts/Persistence/GrudgeSaveManager.cs",
        "Assets/Scripts/Persistence/LegendUnlockManager.cs",
        "Assets/Scripts/Persistence/MerlinResurrectionManager.cs",
        "Assets/Scripts/Persistence/WarbandAutosave.cs",
        "Assets/Scripts/Systems/CardFusionSystem.cs",
        "Assets/Scripts/Systems/DemonicPactManager.cs",
        "Assets/Scripts/Systems/PerkDraftManager.cs",
        "Assets/Scripts/Systems/RelicManager.cs",
        "Assets/Scripts/Systems/SinRuneManager.cs",
        "Assets/Scripts/Systems/TavernDiceMinigame.cs",
        "Assets/Scripts/Systems/TownRNGGenerator.cs",
        "Assets/Scripts/Systems/HiddenPotentialSystem.cs",
        // tip: thieves-tip-compile-pin — FullScripts must include ThiefTax.
        "Assets/Scripts/Systems/ThiefTaxSystem.cs",
        "Assets/Scripts/UI/SomersetPewLayout.cs",
        "Assets/Scripts/UI/ChurchPewLayout.cs",
        "Assets/Scripts/UI/MainMenuUI.cs",
        // tip: profile-compile-errors — FullScripts must land profile types with MainMenu/GameLoop callers.
        "Assets/Scripts/Persistence/PlayerProfileStore.cs",
        "Assets/Scripts/Persistence/ConquestWarbandExport.cs",
        "Assets/Scripts/Systems/StoryModeRuntime.cs",
        "Assets/Scripts/Systems/HardcoreRunDirector.cs",
        "Assets/Scripts/UI/PlayerProfileBankUI.cs",
        "Assets/Scripts/Systems/WarbandGrade.cs",
        "Assets/Scripts/UI/WarbandGalleryUI.cs",
        "Assets/Scripts/UI/LegendCodexUI.cs",
        "Assets/Scripts/UI/PaperDollSeatView.cs",
        "Assets/Scripts/UI/TownsfolkVisualApplier.cs",
        "Assets/Scripts/UI/TownsfolkPortraitView.cs",
        "Assets/Scripts/UI/VictoryStarBadge.cs",
        // tip: favorite-heart-land — FullScripts thin FavoriteHeartBadge with VictoryStarBadge.
        "Assets/Scripts/UI/FavoriteHeartBadge.cs",
        "Assets/Scripts/UI/TownSplitUIController.cs",
        "Assets/Editor/ArthurianAlignCrowdPews.cs",
        "Assets/Editor/ArthurianFixMisplacedScripts.cs",
        "Assets/Editor/ArthurianFixMissingScripts.cs",
        "Assets/Editor/ArthurianRepairChurchStage.cs",
        "Assets/Editor/ArthurianSceneBuilder.cs",
        "Assets/Editor/SomersetAssetStudioWindow.cs",
        "Assets/Editor/ArthurianModularSpriteSheetImporterWindow.cs",
        "Assets/Editor/ArthurianBattleSpriteSheetSlicerWindow.cs",
        "Assets/Editor/ArthurianCharacterDatabaseEditor.cs",
        "Assets/Editor/ArthurianCharacterCatalogSeeder.cs",
    };

    /// <summary>
    /// Always available under Arthurian even when TipEscape.cs fails to compile.
    /// SoftPromote Persist untouched.
    /// </summary>
    
    /// <summary>
    /// tip: tipladder-church-lambda-pin — self-contained HardTip-pin GameLoop+UVA+VSB+Church.
    /// Zero TipEscape/Sync type deps. No TipLadder Force Sync. SoftPromote Persist never edit.
    /// </summary>
    public static readonly string[] ForceWriteTipActorPaths =
    {
        // tip: tipladder-church-lambda-pin — Church FIRST lambda tip.
        "Assets/Scripts/UI/SomersetChurchUI.cs",
        "Assets/Scripts/Systems/GameLoopManager.cs",
        // tip: overhaul-autobattler-cs0246 — HardTip-pin AutoBattlerEngine with GameLoop (CS0246).
        "Assets/Scripts/Combat/AutoBattlerEngine.cs",
        // tip: thieves-tip-compile-pin — HardTip-pin ThiefTax with GameLoop.
        "Assets/Scripts/Systems/ThiefTaxSystem.cs",
        "Assets/Scripts/Combat/UnitVisualActor.cs",
        "Assets/Scripts/UI/VictoryStarBadge.cs",
    };

    // Duplicate MenuItem path removed (tip church-select-dock). TipEscape owns the one registration.
    public static void ForceWriteTipActorsOnlyMenu()
    {
        string report = ForceWriteTipActorsOnlyFromHardTip();
        EditorUtility.DisplayDialog(
            "Force Write Tip Actors Only",
            report + "\n\nWait compile → Diagnose (" + TipPackageId + ").\n"
            + "No TipLadder Force Sync ran. SoftPromote Persist untouched.",
            "OK");
    }

    /// <summary>
    /// HardTipSha-only write of the four tip actors. SoftPromote Persist untouched.
    /// </summary>
    public static string ForceWriteTipActorsOnlyFromHardTip()
    {
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        var log = new StringBuilder();
        log.AppendLine("MenuLess Force Write Tip Actors Only → tip " + TipPackageId);
        log.AppendLine("HardTipSha=" + HardTipSha + " (no TipLadder Force Sync)");
        int ok = 0;
        var errors = new List<string>();
        foreach (string rel in ForceWriteTipActorPaths)
        {
            try
            {
                string body = DownloadForceWriteActorHardTip(rel, HardTipSha);
                if (string.IsNullOrEmpty(body) || body.Length < 80)
                    throw new Exception("empty/tiny HardTip body");
                if (LooksLikeHttpFailure(body))
                    throw new Exception("HTTP failure body");
                if (rel.EndsWith("GameLoopManager.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("TryBlockPausedTownAction", StringComparison.Ordinal) < 0
                        || body.IndexOf("runDifficulty", StringComparison.Ordinal) < 0
                        || body.IndexOf("ThiefTaxSystem", StringComparison.Ordinal) < 0))
                    throw new Exception("GameLoop missing TryBlockPausedTownAction / runDifficulty / ThiefTaxSystem");
                if (rel.EndsWith("ThiefTaxSystem.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("class ThiefTaxSystem", StringComparison.Ordinal) < 0
                        || body.IndexOf("ApplyMarchTax", StringComparison.Ordinal) < 0))
                    throw new Exception("ThiefTaxSystem missing ApplyMarchTax");
                if (rel.EndsWith("UnitVisualActor.cs", StringComparison.OrdinalIgnoreCase)
                    && body.IndexOf("SyncFacingFromProfile", StringComparison.Ordinal) < 0
                    && body.IndexOf("FlipGoodFacing", StringComparison.Ordinal) < 0)
                    throw new Exception("UnitVisualActor missing facing APIs");
                if (rel.EndsWith("VictoryStarBadge.cs", StringComparison.OrdinalIgnoreCase)
                    && body.IndexOf("SetSuppressedForTownModals", StringComparison.Ordinal) < 0)
                    throw new Exception("VictoryStarBadge missing SetSuppressedForTownModals");
                if (rel.EndsWith("SomersetChurchUI.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("UnityEngine.Events.UnityAction onClick", StringComparison.Ordinal) < 0
                        || body.IndexOf("() => CloseFloatingModals()", StringComparison.Ordinal) < 0
                        || body.IndexOf("AddListener(CloseFloatingModals)", StringComparison.Ordinal) >= 0
                        || body.IndexOf(", CloseFloatingModals)", StringComparison.Ordinal) >= 0
                        || body.IndexOf("UnityAction(CloseFloatingModals)", StringComparison.Ordinal) >= 0))
                    throw new Exception("SomersetChurchUI missing lambda CloseFloatingModals wraps (CS1503)");
                string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                string dir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                if (File.Exists(dest))
                {
                    try { File.SetAttributes(dest, FileAttributes.Normal); } catch { /* ignore */ }
                    try { File.Delete(dest); } catch { /* ignore */ }
                }
                File.WriteAllText(dest, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                ok++;
                Debug.Log("[DemonKnight] MenuLess Force Write Tip Actors HardTip-pin " + rel
                          + " (" + body.Length + " B) tip " + TipPackageId);
                log.AppendLine("OK " + rel + " (" + body.Length + " B)");
            }
            catch (Exception ex)
            {
                errors.Add(rel + ": " + ex.Message);
                Debug.LogError("[DemonKnight] MenuLess Force Write FAILED " + rel + ": " + ex.Message);
                log.AppendLine("FAIL " + rel + ": " + ex.Message);
            }
        }
        log.AppendLine("Wrote " + ok + "/" + ForceWriteTipActorPaths.Length
                       + " — SoftPromote Persist untouched");
        if (errors.Count > 0)
            log.AppendLine("Errors:\n" + string.Join("\n", errors));
        return log.ToString();
    }

    static string DownloadForceWriteActorHardTip(string rel, string hard)
    {
        Exception last = null;
        for (int attempt = 0; attempt < 4; attempt++)
        {
            string bust = "t=" + DateTime.UtcNow.Ticks + "&r=" + Guid.NewGuid().ToString("N") + "&a=" + attempt;
            string[] urls =
            {
                RawBase + hard + "/" + rel + "?" + bust,
                RawBase + hard + "/" + rel,
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + hard + "/" + rel + "?" + bust,
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + hard + "/" + rel,
            };
            foreach (string url in urls)
            {
                try
                {
                    using (var wc = new TimeoutWebClient())
                    {
                        wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                        wc.Headers.Add("User-Agent", "DemonKnight-MenuLess-ForceWrite/" + TipPackageId);
                        wc.Headers.Add("Cache-Control", "no-cache, no-store");
                        wc.Headers.Add("Pragma", "no-cache");
                        string body = wc.DownloadString(url);
                        if (string.IsNullOrEmpty(body) || body.Length <= 80 || LooksLikeHttpFailure(body))
                        {
                            last = new Exception("tiny/404 HardTip");
                            continue;
                        }
                        return body;
                    }
                }
                catch (Exception ex)
                {
                    last = ex;
                    if ((ex.Message ?? "").IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw;
                }
            }
        }
        throw last ?? new Exception("MenuLess ForceWrite HardTip failed " + rel);
    }

    static bool LooksLikeHttpFailure(string body)
    {
        if (string.IsNullOrEmpty(body)) return true;
        if (body.Length < 80) return true;
        string t = body.TrimStart();
        if (t.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)) return true;
        if (t.StartsWith("<html", StringComparison.OrdinalIgnoreCase)) return true;
        if (t.IndexOf("404: Not Found", StringComparison.OrdinalIgnoreCase) >= 0) return true;
        return false;
    }

    [MenuItem("Arthurian/!!! Menu-less Tip Recovery (enemy-stun)", false, 1)]
    
    public static void MenuRecoveryMenu()
    {
        SessionState.EraseBool(SessionGate);
        SessionState.EraseBool(FullTreeSessionGate);
        string report = HardWriteMenuRecoveryCoreFromMain(force: true);
        report += "\n" + HardWriteFullScriptsAndEditorTreeFromMain(force: true);
        report += "\n" + TryInvokeForceDeleteSyncAll("MenuLess menu");
        // tip: hard-gdt-partial-seal — Seal AFTER ForceDelete so stale Sync cannot leave enter-church GDT.
        try
        {
            string root = Directory.GetParent(Application.dataPath)!.FullName;
            int seal = ArthurianSyncFromGitHub.SealGdtCharacterPartialsAfterSync(root);
            report += "\nSealGdtCharacterPartialsAfterSync touched=" + seal;
        }
        catch (Exception ex) { report += "\nSealGdt: " + ex.Message; }
        EditorUtility.DisplayDialog(
            "Menu-less Tip Recovery",
            report + "\n\nWait for compile spinner → Arthurian menu should return.\n"
            + "Then: Force Delete+Sync ALL Scripts once if Diagnose still stale.\n"
            + "Diagnose must show: " + TipPackageId + "\n"
            + "StageParallaxController is nested in GameLoopManager.cs (not separate).",
            "OK");
    }

    /// <summary>
    /// tip: full-script-tree-sync — InitializeOnLoad ONLY when menu recovery is needed.
    /// Once/session + write-only-when-changed. SoftPromote Persist untouched.
    /// Does NOT call EscapeNow / TipEscape APIs (those may be missing mid-upgrade).
    /// </summary>
    [InitializeOnLoadMethod]
    static void OnLoadMenuLessRecovery()
    {
        if (SessionState.GetBool(SessionGate, false)) return;
        SessionState.SetBool(SessionGate, true);
        try
        {
            if (!NeedsMenuRecovery())
            {
                Debug.Log("[DemonKnight] MenuLess OnLoad skip — disk OK tip " + TipPackageId);
                return;
            }
            string report = HardWriteMenuRecoveryCoreFromMain(force: false);
            report += "\n" + HardWriteFullScriptsAndEditorTreeFromMain(force: false);
            report += "\n" + TryInvokeForceDeleteSyncAll("MenuLess OnLoad");
            Debug.Log("[DemonKnight] MenuLess OnLoad recovery:\n" + report);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] MenuLess OnLoad: " + ex.Message);
        }
    }

    public static bool NeedsMenuRecovery()
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        string tipEsc = Path.Combine(root, "Assets", "Editor", "DemonKnightTipEscape.cs");
        string sync = Path.Combine(root, "Assets", "Editor", "ArthurianSyncFromGitHub.cs");
        string mm = Path.Combine(root, "Assets", "Scripts", "UI", "MainMenuUI.cs");
        string gl = Path.Combine(root, "Assets", "Scripts", "Systems", "GameLoopManager.cs");
        string boot = Path.Combine(root, "Assets", "Editor", "DemonKnightMenuLessBootstrap.cs");
        string pv = Path.Combine(root, "Assets", "Editor", "DemonKnightPackageVersion.cs");

        if (!File.Exists(tipEsc) || !File.Exists(sync) || !File.Exists(mm) || !File.Exists(gl)
            || !File.Exists(boot) || !File.Exists(pv))
            return true;

        string tipBody = File.ReadAllText(tipEsc);
        string syncBody = File.ReadAllText(sync);
        string mmBody = File.ReadAllText(mm);
        string glBody = File.ReadAllText(gl);
        string bootBody = File.ReadAllText(boot);
        string pvBody = File.ReadAllText(pv);

        if (tipBody.Length < 20000
            || tipBody.IndexOf("EscapeNow", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("HardWriteEnsureTipEscapePairFromMainLocal", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("HardWriteMenuRecoveryCoreFromMainLocal", StringComparison.Ordinal) < 0
            || tipBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            return true;

        // tip: mainmenuui-full-host — short Sync (~12KB) must trigger MenuLess HardWrite FULL Sync.
        if (syncBody.Length < 200000
            || !SyncFullOk(syncBody)
            || syncBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            return true;

        if (!MainMenuFullOk(mmBody) || !GameLoopFullOk(glBody))
            return true;

        if (!MenuLessBootstrapBodyOk(bootBody))
            return true;

        if (pvBody.IndexOf("Id = \"" + TipPackageId + "\"", StringComparison.Ordinal) < 0)
            return true;

        return false;
    }

    /// <summary>
    /// HardWrite TipEscape + Sync + MainMenuUI + GameLoop (+ PackageVersion + self) from tip/main.
    /// StageParallaxController is nested in GameLoopManager.cs — covered by GameLoop FULL write.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static string HardWriteMenuRecoveryCoreFromMain(bool force)
    {
        var log = new StringBuilder();
        log.AppendLine("MenuLess Tip Recovery → " + TipPackageId + " (raw tip/main)");
        log.AppendLine("NOTE: StageParallaxController is NESTED in GameLoopManager.cs (no separate file).");
        if (!force && !NeedsMenuRecovery())
        {
            log.AppendLine("Already recovered — skip.");
            return log.ToString();
        }

        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tip = TryResolveTipSha() ?? "main";
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        int ok = 0;
        int wrote = 0;

        foreach (string rel in MenuRecoveryCorePaths)
        {
            try
            {
                string body = DownloadRaw(rel, tip);
                if (string.IsNullOrEmpty(body) || body.Length < 80 || LooksTiny404(body))
                    throw new Exception("empty/404");
                if (!CoreBodyOk(rel, body, out string why))
                    throw new Exception(why);

                string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                string dir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                bool changed = true;
                if (File.Exists(dest))
                {
                    string cur = File.ReadAllText(dest);
                    if (string.Equals(cur, body, StringComparison.Ordinal))
                        changed = false;
                    else
                    {
                        try { File.SetAttributes(dest, FileAttributes.Normal); } catch { /* ignore */ }
                        try { File.Delete(dest); } catch { /* ignore */ }
                    }
                }

                if (changed)
                {
                    File.WriteAllText(dest, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                    wrote++;
                }
                ok++;
                log.AppendLine((changed ? "WROTE " : "same  ") + rel + " (" + body.Length + " B)");
            }
            catch (Exception ex)
            {
                log.AppendLine("FAIL  " + rel + ": " + ex.Message);
                Debug.LogError("[DemonKnight] MenuLess HardWrite FAIL " + rel + ": " + ex.Message);
            }
        }

        if (wrote > 0)
        {
            try { AssetDatabase.Refresh(); } catch { /* ignore */ }
            EditorPrefs.SetString(PrefsOkKey, tip + "|" + DateTime.UtcNow.ToString("o"));
        }

        log.AppendLine("ok=" + ok + "/" + MenuRecoveryCorePaths.Length + " wrote=" + wrote
                       + " tipSha=" + tip);
        return log.ToString();
    }

    /// <summary>
    /// tip: full-script-tree-sync — HardWrite FULL Scripts+Editor tree from tip of main
    /// (not 4-file overwrite). SoftPromote Persist tip strings untouched.
    /// </summary>
    public static string HardWriteFullScriptsAndEditorTreeFromMain(bool force)
    {
        var log = new StringBuilder();
        log.AppendLine("MenuLess FULL Scripts+Editor tree → " + TipPackageId);
        if (!force && SessionState.GetBool(FullTreeSessionGate, false) && !NeedsMenuRecovery())
        {
            log.AppendLine("Full tree already armed this session — skip.");
            return log.ToString();
        }

        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tip = TryResolveTipSha() ?? "main";
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        int ok = 0;
        int wrote = 0;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        try
        {
            EditorUtility.DisplayProgressBar("DemonKnight MenuLess", "Full Scripts+Editor tip sync…", 0f);
            for (int i = 0; i < FullScriptsAndEditorPaths.Length; i++)
            {
                string rel = FullScriptsAndEditorPaths[i];
                if (!seen.Add(rel)) continue;
                EditorUtility.DisplayProgressBar(
                    "DemonKnight MenuLess", rel, (float)i / FullScriptsAndEditorPaths.Length);
                try
                {
                    string body = DownloadRaw(rel, tip);
                    if (string.IsNullOrEmpty(body) || body.Length < 40 || LooksTiny404(body))
                        throw new Exception("empty/404");
                    // Strict FULL gates for the two hosts that caused CS0117/CS1061 floods.
                    if (rel.EndsWith("GameLoopManager.cs", StringComparison.OrdinalIgnoreCase)
                        && !GameLoopFullOk(body))
                        throw new Exception("GameLoop not FULL (reject stub)");
                    if (rel.EndsWith("MainMenuUI.cs", StringComparison.OrdinalIgnoreCase)
                        && !MainMenuFullOk(body))
                        throw new Exception("MainMenuUI not FULL (reject stub)");
                    if (rel.EndsWith("ArthurianSyncFromGitHub.cs", StringComparison.OrdinalIgnoreCase)
                        && !SyncFullOk(body))
                        throw new Exception("Sync not FULL (reject stub ~12KB)");
                    if (rel.EndsWith("DemonKnightPackageVersion.cs", StringComparison.OrdinalIgnoreCase)
                        && body.IndexOf("Id = \"" + TipPackageId + "\"", StringComparison.Ordinal) < 0
                        && body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
                        throw new Exception("PackageVersion missing tip " + TipPackageId);

                    string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                    string dir = Path.GetDirectoryName(dest);
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                    bool changed = true;
                    if (File.Exists(dest))
                    {
                        string cur = File.ReadAllText(dest);
                        if (string.Equals(cur, body, StringComparison.Ordinal))
                            changed = false;
                        else
                        {
                            try { File.SetAttributes(dest, FileAttributes.Normal); } catch { /* ignore */ }
                            try { File.Delete(dest); } catch { /* ignore */ }
                        }
                    }

                    if (changed)
                    {
                        File.WriteAllText(dest, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                        wrote++;
                    }
                    ok++;
                }
                catch (Exception ex)
                {
                    log.AppendLine("FAIL  " + rel + ": " + ex.Message);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        SessionState.SetBool(FullTreeSessionGate, true);
        if (wrote > 0)
        {
            try { AssetDatabase.Refresh(); } catch { /* ignore */ }
        }

        try
        {
            int gp = 0;
            try { gp = DemonKnightTipEscape.EnsureGdtCharacterPartialsOnDiskLocal(root); }
            catch { gp = ArthurianSyncFromGitHub.EnsureGdtCharacterPartialsOnDisk(root); }
            if (gp > 0) { wrote += gp; log.AppendLine("EnsureGdtCharacterPartials HardWrite " + gp); }
        }
        catch (Exception ex) { log.AppendLine("EnsureGdtCharacterPartials: " + ex.Message); }

        log.AppendLine("full-tree ok=" + ok + "/" + FullScriptsAndEditorPaths.Length
                       + " wrote=" + wrote + " tipSha=" + tip);
        log.AppendLine("StageParallaxController: nested in GameLoopManager.cs (DA-59 embed).");
        return log.ToString();
    }

    /// <summary>
    /// After core+tree HardWrite, prefer typed Force Delete+Sync if Sync already compiles.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static string TryInvokeForceDeleteSyncAll(string reason)
    {
        var log = new StringBuilder();
        log.AppendLine("TryInvokeForceDeleteSyncAll (" + reason + ")");
        try
        {
            Type syncType = null;
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    syncType = asm.GetType("ArthurianSyncFromGitHub", false);
                    if (syncType != null) break;
                }
                catch { /* ignore */ }
            }
            if (syncType == null)
            {
                log.AppendLine("Sync type not compiled yet — full-tree HardWrite already landed bytes.");
                return log.ToString();
            }

            // Prefer silent RunSync(deleteFirst, preDeleteAll) to avoid nested dialogs from menus.
            MethodInfo runSync = syncType.GetMethod(
                "RunSync",
                BindingFlags.Public | BindingFlags.Static,
                null,
                new[] { typeof(bool), typeof(bool), typeof(bool) },
                null);
            if (runSync != null)
            {
                runSync.Invoke(null, new object[] { false, true, true });
                log.AppendLine("Invoked ArthurianSyncFromGitHub.RunSync(showDialog:false, deleteFirst:true, preDeleteAll:true).");
                return log.ToString();
            }

            MethodInfo force = syncType.GetMethod(
                "ForceDeleteSyncAll", BindingFlags.Public | BindingFlags.Static);
            if (force != null)
            {
                force.Invoke(null, null);
                log.AppendLine("Invoked ArthurianSyncFromGitHub.ForceDeleteSyncAll().");
                return log.ToString();
            }

            log.AppendLine("ForceDeleteSyncAll / RunSync not found on Sync type.");
        }
        catch (Exception ex)
        {
            log.AppendLine("ForceDelete invoke failed: " + ex.Message);
            Debug.LogWarning("[DemonKnight] MenuLess ForceDelete invoke: " + ex.Message);
        }
        return log.ToString();
    }

    /// <summary>
    /// tip: fix-menuless-cs1525 — reject truncated / HTML / mangled tip-comment injections
    /// (e.g. lone `/    // tip:` that breaks /// summary → CS1525). SoftPromote Persist untouched.
    /// </summary>
    public static bool MenuLessBootstrapBodyOk(string body)
    {
        if (string.IsNullOrEmpty(body) || body.Length < 500) return false;
        if (LooksTiny404(body)) return false;
        if (body.IndexOf("public static class DemonKnightMenuLessBootstrap", StringComparison.Ordinal) < 0)
            return false;
        if (body.IndexOf("HardWriteMenuRecoveryCoreFromMain", StringComparison.Ordinal) < 0) return false;
        if (body.IndexOf("HardWriteFullScriptsAndEditorTreeFromMain", StringComparison.Ordinal) < 0) return false;
        if (body.IndexOf("StageParallaxController is NESTED", StringComparison.Ordinal) < 0) return false;
        if (body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0) return false;
        // Line-scan only (do NOT IndexOf the needle — this source contains that string in comments/docs).
        using (var reader = new System.IO.StringReader(body))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string t = line.TrimStart();
                if (t.Length == 0) continue;
                if (t.StartsWith("//", StringComparison.Ordinal) || t.StartsWith("/*", StringComparison.Ordinal)
                    || t.StartsWith("*", StringComparison.Ordinal) || t.StartsWith("#", StringComparison.Ordinal))
                    continue;
                // Valid: /// doc comment. Invalid: single `/` then spaces then `// tip`.
                if (t.StartsWith("///", StringComparison.Ordinal)) continue;
                if (t.StartsWith("/", StringComparison.Ordinal)
                    && !t.StartsWith("/*", StringComparison.Ordinal)
                    && !t.StartsWith("//", StringComparison.Ordinal))
                    return false;
            }
        }
        return true;
    }

    static bool CoreBodyOk(string rel, string body, out string why)
    {
        why = null;
        if (rel.EndsWith("MainMenuUI.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (!MainMenuFullOk(body))
            {
                why = "MainMenuUI not FULL (EnsureEventSystem/HandleEscapeKey/ToggleMenu/BeginFreshCampaign)";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("GameLoopManager.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (!GameLoopFullOk(body))
            {
                why = "GameLoop not FULL (runDifficulty / ThiefTaxSystem / TryBlockPausedTownAction)";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("ThiefTaxSystem.cs", StringComparison.OrdinalIgnoreCase))
        {
            // tip: thieves-tip-compile-pin — MenuLess FullScripts must accept ThiefTax (CS0103).
            if (body.IndexOf("class ThiefTaxSystem", StringComparison.Ordinal) < 0
                || body.IndexOf("ApplyMarchTax", StringComparison.Ordinal) < 0
                || body.IndexOf("SeedHiddenThieves", StringComparison.Ordinal) < 0
                || (body.IndexOf("tab7-battle-custom-frames", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-stringcomparison-cs0103", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-action1-battle", StringComparison.Ordinal) < 0
                    && body.IndexOf("fix-gamedatatypes-else", StringComparison.Ordinal) < 0
                    && body.IndexOf("row-attack-defense", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-play-basic-attack", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-fps-time-grid", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-timeline-preview", StringComparison.Ordinal) < 0
                    && body.IndexOf("architect-cs0104-land", StringComparison.Ordinal) < 0
                    && body.IndexOf("seatview-sync-land", StringComparison.Ordinal) < 0
                    && body.IndexOf("seatview-compile-scope", StringComparison.Ordinal) < 0
                    && body.IndexOf("seatview-flashthief-cs0103", StringComparison.Ordinal) < 0
                    && body.IndexOf("overhaul-autobattler-cs0246", StringComparison.Ordinal) < 0
                    && body.IndexOf("somerset-gameplay-overhaul", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-architect-window-land", StringComparison.Ordinal) < 0
                    && body.IndexOf("tab7-vfxduration-cs1061", StringComparison.Ordinal) < 0
                    && body.IndexOf("architect-tab7-combat-timeline", StringComparison.Ordinal) < 0
                    && body.IndexOf("keyboard-selector", StringComparison.Ordinal) < 0
                    && body.IndexOf("warband-intel-thief", StringComparison.Ordinal) < 0
                    && body.IndexOf("thieves-tip-compile-pin", StringComparison.Ordinal) < 0
                    && body.IndexOf("difficulty-thieves", StringComparison.Ordinal) < 0
                    && body.IndexOf("thief-infection", StringComparison.Ordinal) < 0
                    && body.IndexOf("thief-infection-cap", StringComparison.Ordinal) < 0
                    && body.IndexOf("battle-world-bounds", StringComparison.Ordinal) < 0
                    && body.IndexOf("battle-churchyard-scale", StringComparison.Ordinal) < 0
                    && body.IndexOf("church-panels-fear-price", StringComparison.Ordinal) < 0))
            {
                why = "ThiefTaxSystem missing ApplyMarchTax / tip marker";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("ArthurianSyncFromGitHub.cs", StringComparison.OrdinalIgnoreCase))
        {
            // tip: mainmenuui-full-host — never HardWrite stub Sync (~12KB) after MainMenu/GameLoop land.
            if (!SyncFullOk(body))
            {
                why = "Sync not FULL tip (~220KB + AutoRepairGateDiskReport/HardTipCommitSha/WriteTextIfChanged)";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightTipEscape.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("EscapeNow", StringComparison.Ordinal) < 0
                || body.IndexOf("HardWriteEnsureTipEscapePairFromMainLocal", StringComparison.Ordinal) < 0
                || body.IndexOf("HardWriteMenuRecoveryCoreFromMainLocal", StringComparison.Ordinal) < 0)
            {
                why = "TipEscape missing EscapeNow / MenuRecovery HardWrite";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightPackageVersion.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("Id = \"" + TipPackageId + "\"", StringComparison.Ordinal) < 0
                && body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            {
                why = "PackageVersion missing tip " + TipPackageId;
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightMenuLessBootstrap.cs", StringComparison.OrdinalIgnoreCase))
        {
            // tip: fix-menuless-cs1525 — refuse mangled/truncated/HTML self HardWrite.
            if (!MenuLessBootstrapBodyOk(body))
            {
                why = "MenuLessBootstrap mangled/truncated/HTML (CS1525 belt)";
                return false;
            }
            return true;
        }
        // tip: safe-mode-arthurian-menu-restore — refuse stale SafeMode without FULL Editor HardWrite.
        if (rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs", StringComparison.OrdinalIgnoreCase)
            || rel.IndexOf("SafeModeCs0260Escape/DemonKnightSafeModeCs0260Escape.cs", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            if (body.IndexOf("HardWriteEditorTipHosts", StringComparison.Ordinal) < 0
                || body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            {
                why = "SafeMode escape missing HardWriteEditorTipHosts / tip id";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnight.SafeModeEscape.asmdef", StringComparison.OrdinalIgnoreCase)
            || rel.IndexOf("SafeModeCs0260Escape/DemonKnight.SafeModeEscape.asmdef", StringComparison.OrdinalIgnoreCase) >= 0)
        {
            if (body.IndexOf("DemonKnight.SafeModeEscape", StringComparison.Ordinal) < 0)
            {
                why = "SafeMode asmdef missing assembly name";
                return false;
            }
            return true;
        }
        return true;
    }

    // tip: mainmenuui-full-host — align with TipEscape MainMenuFullHostOk (reject ~17KB/~34KB stubs).
    static bool MainMenuFullOk(string body)
    {
        return !string.IsNullOrEmpty(body) && body.Length >= 45000
            && body.IndexOf("public static void EnsureEventSystem", StringComparison.Ordinal) >= 0
            && body.IndexOf("public void HandleEscapeKey", StringComparison.Ordinal) >= 0
            && body.IndexOf("public void ToggleMenu", StringComparison.Ordinal) >= 0
            && body.IndexOf("BeginFreshCampaign", StringComparison.Ordinal) >= 0
            && body.IndexOf("GameLoopManager.EnsureExists", StringComparison.Ordinal) >= 0
            && body.IndexOf("showMenuSuppressUntilFrame", StringComparison.Ordinal) >= 0
            && body.IndexOf("parchmentClosing", StringComparison.Ordinal) >= 0
            && body.IndexOf("ClearClickBlockersForParchment", StringComparison.Ordinal) >= 0
            && body.IndexOf("tab8-playlist", StringComparison.Ordinal) >= 0
            && body.IndexOf("EnsureAudioTogglesBuilt", StringComparison.Ordinal) >= 0
            && body.IndexOf("Sound: On", StringComparison.Ordinal) >= 0
            && body.IndexOf("Music: On", StringComparison.Ordinal) >= 0;
    }

    /// <summary>
    /// tip: mainmenuui-full-host — FULL Sync (~225598 B). SoftPromote Persist tip strings untouched.
    /// </summary>
    static bool SyncFullOk(string body)
    {
        return !string.IsNullOrEmpty(body) && body.Length >= 200000
            && body.IndexOf("ForceDeleteSyncAll", StringComparison.Ordinal) >= 0
            && body.IndexOf("StripHostsHardWriteAllowed", StringComparison.Ordinal) >= 0
            && body.IndexOf("ForceOverwriteTipLadderFromMain", StringComparison.Ordinal) >= 0
            && body.IndexOf("ForceOverwriteSyncHostsFromMain", StringComparison.Ordinal) >= 0
            && body.IndexOf("HardTipCommitSha", StringComparison.Ordinal) >= 0
            && body.IndexOf("AutoRepairGateDiskReport", StringComparison.Ordinal) >= 0
            && body.IndexOf("ArchitectTipMarkersReport", StringComparison.Ordinal) >= 0
            && body.IndexOf("WriteTextIfChanged", StringComparison.Ordinal) >= 0
            && body.IndexOf("TipLadderForceOverwritePaths", StringComparison.Ordinal) >= 0
            // tip: hard-gdt-partial-seal — reject Sync without absolute-last Seal belt.
            && body.IndexOf("SealGdtCharacterPartialsAfterSync", StringComparison.Ordinal) >= 0
            && body.IndexOf("GdtHasCharacterPartialsOnDisk", StringComparison.Ordinal) >= 0;
    }

    /// <summary>
    /// FULL GameLoop rejects Downloads stubs that lack tavern/mediate/wave APIs.
    /// StageParallaxController must be the DA-59 nested class (not a missing separate file).
    /// </summary>
    static bool GameLoopFullOk(string body)
    {
        return !string.IsNullOrEmpty(body) && body.Length >= 50000
            && body.IndexOf("public static GameLoopManager EnsureExists", StringComparison.Ordinal) >= 0
            && body.IndexOf("MediateCostGold", StringComparison.Ordinal) >= 0
            && body.IndexOf("TavernRoundCostGold", StringComparison.Ordinal) >= 0
            && body.IndexOf("tavernRoundHireDiscountActive", StringComparison.Ordinal) >= 0
            && body.IndexOf("CurrentWaveNumber", StringComparison.Ordinal) >= 0
            && body.IndexOf("GetWaveBossDefinition", StringComparison.Ordinal) >= 0
            && body.IndexOf("class StageParallaxController", StringComparison.Ordinal) >= 0
            && body.IndexOf("DA-59 EMBEDDED StageParallaxController", StringComparison.Ordinal) >= 0
            && body.IndexOf("StageParallaxController.EnsureOnStageRoots", StringComparison.Ordinal) >= 0
            && body.IndexOf("EnsureChurchStageRoots", StringComparison.Ordinal) >= 0
            && body.IndexOf("IsGameplayPaused", StringComparison.Ordinal) >= 0
            && body.IndexOf("HandleTownTimerExpired", StringComparison.Ordinal) >= 0
            && body.IndexOf("TryBlockPausedTownAction", StringComparison.Ordinal) >= 0
            && body.IndexOf("ReturnOneToPew", StringComparison.Ordinal) >= 0
            // tip: thieves-tip-compile-pin — reject GameLoop without runDifficulty / ThiefTaxSystem (CS1061).
            && body.IndexOf("runDifficulty", StringComparison.Ordinal) >= 0
            && body.IndexOf("ThiefTaxSystem", StringComparison.Ordinal) >= 0
            && ((body.IndexOf("tab7-battle-custom-frames", StringComparison.Ordinal) >= 0
                || body.IndexOf("tab7-stringcomparison-cs0103", StringComparison.Ordinal) >= 0)
                || body.IndexOf("tab7-action1-battle", StringComparison.Ordinal) >= 0
                || body.IndexOf("fix-gamedatatypes-else", StringComparison.Ordinal) >= 0
            || body.IndexOf("row-attack-defense", StringComparison.Ordinal) >= 0
            || body.IndexOf("tab7-play-basic-attack", StringComparison.Ordinal) >= 0
                || body.IndexOf("tab7-fps-time-grid", StringComparison.Ordinal) >= 0
                || body.IndexOf("tab7-timeline-preview", StringComparison.Ordinal) >= 0
                || body.IndexOf("architect-cs0104-land", StringComparison.Ordinal) >= 0
                || body.IndexOf("seatview-sync-land", StringComparison.Ordinal) >= 0
                || body.IndexOf("seatview-compile-scope", StringComparison.Ordinal) >= 0
                || body.IndexOf("seatview-flashthief-cs0103", StringComparison.Ordinal) >= 0
                || body.IndexOf("overhaul-autobattler-cs0246", StringComparison.Ordinal) >= 0
                || body.IndexOf("somerset-gameplay-overhaul", StringComparison.Ordinal) >= 0
                || body.IndexOf("tab7-architect-window-land", StringComparison.Ordinal) >= 0
                || body.IndexOf("tab7-vfxduration-cs1061", StringComparison.Ordinal) >= 0
                || body.IndexOf("architect-tab7-combat-timeline", StringComparison.Ordinal) >= 0
                || body.IndexOf("keyboard-selector", StringComparison.Ordinal) >= 0
                || body.IndexOf("warband-intel-thief", StringComparison.Ordinal) >= 0
                || body.IndexOf("thieves-tip-compile-pin", StringComparison.Ordinal) >= 0
                || body.IndexOf("difficulty-thieves", StringComparison.Ordinal) >= 0
                || body.IndexOf("investigate-potential-band", StringComparison.Ordinal) >= 0
            || body.IndexOf("survive-wave-gold", StringComparison.Ordinal) >= 0
            || body.IndexOf("intel-unlock-stat-gates", StringComparison.Ordinal) >= 0
                || body.IndexOf("sync-accept-tip-actors", StringComparison.Ordinal) >= 0
                || body.IndexOf("battle-bg-fullscreen", StringComparison.Ordinal) >= 0);
    }

    /// <summary>tip: fix-church-stage-visuals — prefer Sync ResolveMainSha cache (no API thrash / 403).</summary>
    static string TryResolveTipSha()
    {
        try
        {
            string viaSync = ArthurianSyncFromGitHub.ResolveMainSha();
            if (!string.IsNullOrEmpty(viaSync) && viaSync.Length >= 7)
                return viaSync;
        }
        catch { /* Sync missing under stale compile */ }
        return null;
    }

    static string DownloadRaw(string rel, string tipOrMain)
    {
        Exception last = null;
        var refs = new List<string>();
        if (!string.IsNullOrEmpty(tipOrMain)) refs.Add(tipOrMain);
        if (!string.IsNullOrEmpty(HardTipSha) && HardTipSha.Length >= 7
            && HardTipSha.IndexOf("PLACEHOLDER", StringComparison.OrdinalIgnoreCase) < 0
            && !refs.Exists(s => string.Equals(s, HardTipSha, StringComparison.OrdinalIgnoreCase)))
            refs.Add(HardTipSha);
        refs.Add("main");
        foreach (string r in refs)
        {
            if (string.IsNullOrEmpty(r)) continue;
            // tip: mainmenuui-full-host — raw FIRST (jsDelivr@main MainMenuUI was ~34KB partial).
            string[] urls =
            {
                RawBase + r + "/" + rel.Replace('\\', '/'),
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + r + "/" + rel.Replace('\\', '/'),
            };
            foreach (string url in urls)
            {
                try
                {
                    using (var wc = new TimeoutWebClient())
                    {
                        wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                        wc.Headers.Add("User-Agent", "DemonKnight-MenuLess/" + TipPackageId);
                        string body = wc.DownloadString(url);
                        if (!string.IsNullOrEmpty(body) && !LooksTiny404(body)
                            && CoreBodyOk(rel, body, out _))
                            return body;
                        // For non-core paths in full-tree sync, CoreBodyOk always true —
                        // still accept non-404 bodies when CoreBodyOk is generic-true.
                        if (!string.IsNullOrEmpty(body) && !LooksTiny404(body)
                            && !IsMenuRecoveryCore(rel))
                            return body;
                    }
                }
                catch (Exception ex)
                {
                    last = ex;
                    if ((ex.Message ?? "").IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0)
                        throw;
                }
            }
        }
        throw last ?? new Exception("download failed " + rel);
    }

    static bool IsMenuRecoveryCore(string rel)
    {
        foreach (string p in MenuRecoveryCorePaths)
        {
            if (string.Equals(p, rel, StringComparison.OrdinalIgnoreCase)) return true;
        }
        return false;
    }

    static bool LooksTiny404(string body)
    {
        if (string.IsNullOrEmpty(body)) return true;
        if (body.Length < 40) return true;
        string t = body.TrimStart();
        return t.StartsWith("404", StringComparison.OrdinalIgnoreCase)
               || t.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
               || t.StartsWith("<html", StringComparison.OrdinalIgnoreCase);
    }

    sealed class TimeoutWebClient : WebClient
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
}
#endif
