// tip: unit-info-button-slots — Tab 9 Unit info lists Recruit, Scout, Investigate, Full Report, Bookmark, Sell, Attack, HP, and Speed; SoftPromote Persist untouched.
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
// tip: architect-ui-playmode-apply — Tab 9 UI panels (png/jpeg/jpg slices) and Tab 10 HUD/menu button fonts; Tabs 1–8 stay; SoftPromote Persist untouched.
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
// tip: tab8-playlist — Architect Tab 8 music playlist; Tab 7 Combat Timeline stays; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — Architect UiBuildId follows Awards HUD; purple rivalry covers stay; SoftPromote Persist untouched.
// tip: rivalry-highlight — Architect UiBuildId follows purple rivalry covers; SoftPromote Persist untouched.
// tip: upgrade-hud — Architect UiBuildId follows Awards HUD; SoftPromote Persist untouched.
// tip: battle-attack-leap — Architect UiBuildId follows attack leaps; SoftPromote Persist untouched.
// tip: battle-dice-turns — Architect UiBuildId follows sequential dice battle turns; SoftPromote Persist untouched.
// tip: victory-leaderboard — Architect UiBuildId follows the victory leaderboard tip; SoftPromote Persist untouched.
// tip: victory-panel-spacing — Architect UiBuildId follows the victory layout tip; SoftPromote Persist untouched.
// tip: tab7-battle-custom-frames — Tab 7 battle plays Action 1 / Basic Attack 1 only when custom frames are saved; SoftPromote Persist untouched.
// tip: tab7-battle-custom-frames — Force Sync must land CombatPresentationPlayer using System / System.StringComparison; SoftPromote Persist untouched.
// tip: tab7-stringcomparison-cs0103 — CombatPresentationPlayer StringComparison CS0103; SoftPromote Persist untouched.
// tip: tab7-action1-battle — Action 1 is a battle attack alias; Tab 7 frames win over Tab 6; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — BACK volley / FRONT defend; SoftPromote Persist untouched.
// tip: tab7-play-basic-attack — Tab 7 defaults to Basic Attack 1 and Save always lands the live Resources profile; SoftPromote Persist untouched.
// tip: tab7-fps-time-grid — slot animator FPS, time grid, frame hold seconds; SoftPromote Persist untouched.
// tip: tab7-timeline-preview — Tab 7 Editor preview plays anim frames + SFX on the timeline; SoftPromote Persist untouched.
// tip: architect-cs0104-land — Tab 7 preview uses UnityEngine.Object; 6-tab enum comment stays for a keyboard-selector Sync; SoftPromote Persist untouched.
// tip: seatview-sync-land — 7-tab Architect still lands with the seat/church Force Sync; SoftPromote Persist untouched.
// tip: seatview-compile-scope — 7-tab Architect still lands with the seat view Force Sync; SoftPromote Persist untouched.
// tip: seatview-flashthief-cs0103 — 7-tab Architect still lands with the seat/church pair; SoftPromote Persist untouched.
// tip: overhaul-autobattler-cs0246 — 7-tab Architect lands with GameLoop and AutoBattlerEngine; SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — CombatTimelineKeyframe.vfxDuration CS1061; SoftPromote Persist untouched.
// tip: tab7-architect-window-land — Force Sync lands 7-tab Architect + Tab 7 Combat Timeline; SoftPromote Persist untouched.
// tip: tab7-vfxduration-cs1061 — CombatTimelineKeyframe.vfxDuration CS1061; SoftPromote Persist untouched.
// tip: architect-tab7-combat-timeline — Tab 7 keyframe anim/SFX/VFX + battle runtime; SoftPromote Persist untouched.
// tip: keyboard-selector — WASD/arrows pew/unit selector; SoftPromote Persist untouched.
// tip: warband-intel-thief — warband gates match church + Full Report THIEF; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — successor of somerset-church-unityaction-wrap; SoftPromote Persist never FORCE overwrite.
// tip: intel-unlock-stat-gates — Scout=HP/ATK; Investigate=traits; Full Report=potential; SoftPromote Persist untouched.
// tip: dice-three-strike-bets — 3 busts lock ante per wave; bet steps 5/20/50g; SoftPromote Persist untouched.
// tip: investigate-potential-band — Investigate=traits+Potential band; Full Report=exact Full Potential; SoftPromote Persist untouched.
// tip: survive-wave-gold — wave survivors +20g each (was +10); SoftPromote Persist untouched.
#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.Build.Reporting;
using UnityEditor.Build;
using System.Text;
using System.Reflection;
using ArthurianAutobattler;
using UnityEditor;
using UnityEngine;
using UnityEngine.Video;
using TMPro;
#pragma warning disable CS0618 // TextureImporter.spritesheet — splice export still uses SpriteMetaData API

/// <summary>
/// Master Spec Phase 3 — Art &amp; Stage Architect.
/// Menu: Arthurian → Art &amp; Stage Architect
/// Tabs: Sheet Splicer | Stage Placer | Scene Backgrounds | Class Sprites / Unit Pools | Legend / Pew Portraits | Battle Good/Evil | Combat Timeline | Playlist | UI Panels | HUD & Menu Buttons
/// Single sprite category only (no paperdoll / multi-layer body·outfit·head).
/// </summary>
public class ArthurianArtArchitectWindow : EditorWindow
{
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef HardWrite FULL Editor tip (Arthurian menus without Assembly-CSharp-Editor); SoftPromote Persist untouched.

    /// <summary>Visible in window title/header — must match DemonKnightPackageVersion.Id tip.</summary>
    // tip: architect-tab7-combat-timeline — Tab 7 combat timeline; SoftPromote Persist never edit.
    // tip: tipladder-church-lambda-pin — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
    public const string UiBuildId = "battle-flip-removal";
    
    // tip: intel-unlock-stat-gates — SoftPromote Persist strings untouched (Id bumps only); intel unlock stat gates.
    // tip: tipladder-church-lambda-pin — TipEscape TipLadder FIRST HardTip-pin Church (lambda) then GameLoop/UVA/VSB; SoftPromote Persist never FORCE overwrite.
    // tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched.
    // tip: sync-accept-tip-actors — Sync ACCEPT tip UnitVisualActor facing + VictoryStarBadge SetSuppressed; SoftPromote Persist untouched.
    // tip: battle-bg-fullscreen — still+video cover full battleground stage (14×8); SoftPromote Persist untouched.
    // tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched.
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — SoftPromote Persist strings untouched (Id bumps only); static Tab 6 class slots.
    // tip: pew-return-stars-night — SoftPromote Persist strings untouched (Id bumps only); pew return with ★.
    // tip: timer-auto-march-countdown — SoftPromote Persist strings untouched (Id bumps only); Horde 0 → 10s auto-march.
    // tip: trait-rivalry-renames — SoftPromote Persist strings untouched (Id bumps only); Volunteer/Crusader rivalries.
    // tip: full-report-traits-gate — SoftPromote Persist strings untouched (Id bumps only); Full Report traits gate.
    // tip: train-live-refresh — SoftPromote Persist strings untouched (Id bumps only); Train live refresh.
    // tip: warband-panel-intel-gate — SoftPromote Persist strings untouched (Id bumps only); warband panel intel gate.
    // tip: warband-pew-persist — SoftPromote Persist strings untouched (Id bumps only); survivors/pew persist.
    // tip: battle-class-sprite-slots — SoftPromote Persist strings untouched (Id bumps only); Tab 6 battle class sprites.
// tip: fix-manual-facing-buttons — SoftPromote Persist strings untouched (Id bumps only); Flip Good / Flip Evil.
    // tip: fix-separate-good-evil-facing — SoftPromote Persist strings untouched (Id bumps only); independent good/evil facing.
        // tip: fix-battleground-good-faces-east — SoftPromote Persist strings untouched (Id bumps only); good faces east.
    // tip: fix-tmp-menu-glyph — SoftPromote Persist strings untouched (Id bumps only); HUD Menu Esc ASCII.
    // tip: restore-tryblock-paused-town-action — SoftPromote Persist strings untouched (Id bumps only); TryBlockPausedTownAction CS1061 restore.
    // tip: battleground-architect-bg-slot — SoftPromote Persist strings untouched (Id bumps only); Tab2 battle BG preview+slot.
    // tip: fix-tryblock-paused-town-action — SoftPromote Persist strings untouched (Id bumps only); TryBlockPausedTownAction CS1061.
    // tip: fix-church-recruit-inspect — SoftPromote Persist strings untouched (Id bumps only); recruit-inspect companion.
    // tip: fix-gameloop-exception-cs0246 — SoftPromote Persist strings untouched (Id bumps only); GameLoop CS0246 companion.
    // tip: fix-tipescape-chardbpath-cs0128 — TipEscape DiskNeedsEscape rename charDbPath/charDefPath (CS0128); SoftPromote Persist untouched.
    // tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
    // tip: enter-church-pool-stage — TipLadder TownRNG+church+thin CharDB; SoftPromote Persist untouched.
    // tip: fixmissing-runquiet-api — TipLadder FixMissing+Ensure RunQuiet pair (CS0117); SoftPromote Persist untouched.
    // tip: hard-gdt-partial-land — offline HardWrite GDT Character* to partial + TipLadder refuse non-partial; SoftPromote Persist untouched.

    // tip: fix-church-stagelayout-remap — host HardWrite ONLY from Force Sync / Tip Escape / Diagnose (never OnLoad).
// tip: fix-menu-eventsystem-raycast — host HardWrite ONLY from Force Sync / Tip Escape / Diagnose (never OnLoad).
    // tip: force-strip-hosts-once — host HardWrite only from Force Sync / Tip Escape (never OnLoad).
    // tip: force-sync-host-strip-apis — Sync ForceOverwrite FIRST before TipEscape (CS0117).
    // tip: force-escape-strip-autorepair — ALWAYS ForceOverwrite this host (no content-equal skip).
    // tip: force-autorepair-gate-inline — zero external gate type (CS0103 impossible).
    static bool ScriptsCompiling => EditorApplication.isCompiling;
    static bool ScriptsBusyLocal => EditorApplication.isCompiling || EditorApplication.isUpdating;

    /// <summary>Compiled vs disk tip Id mismatch — SoftPromote lifecycle must no-op. Local only.</summary>
    static bool TipPackageMismatch()
    {
        try
        {
            string diskId = DemonKnightPackageVersion.Id;
            var verType = Type.GetType("DemonKnightPackageVersion")
                          ?? Type.GetType("DemonKnightPackageVersion, Assembly-CSharp-Editor");
            string compiled = verType?.GetField("Id")?.GetValue(null) as string;
            if (!string.IsNullOrEmpty(compiled)
                && !string.Equals(compiled, diskId, StringComparison.Ordinal))
                return true;

            var archType = Type.GetType("ArthurianArtArchitectWindow")
                           ?? Type.GetType("ArthurianArtArchitectWindow, Assembly-CSharp-Editor");
            string ui = archType?.GetField("UiBuildId")?.GetValue(null) as string;
            if (!string.IsNullOrEmpty(ui)
                && !string.Equals(ui, diskId, StringComparison.Ordinal))
                return true;
        }
        catch
        {
            return true;
        }
        return false;
    }

    const string DefaultLibraryPath = "Assets/Art/Modular/ModularSpriteLibrary.asset";
    const string DefaultSliceFolder = "Assets/Art/Modular/ArchitectSliced";
    const string SplicedRootFolder = "Assets/Art/Spliced";
    const string SpriteCategory = "Sprite";
    const string DefaultExportFolder = SplicedRootFolder + "/" + SpriteCategory;
    const string StageProfilePath = "Assets/Resources/StageLayoutProfile.asset";
    const string SceneBgProfilePath = "Assets/Resources/SceneBackgroundProfile.asset";
    const string ClassPoolProfilePath = "Assets/Resources/ClassSpritePoolProfile.asset";
    const string LegendPewProfilePath = "Assets/Resources/LegendPewPortraitProfile.asset";
    const string BattleGoodEvilProfilePath = "Assets/Resources/BattleGoodEvilSpritePoolProfile.asset";
    /// <summary>tip: architect-tab7-combat-timeline — live Tab 7 profile battle runtime loads.</summary>
    const string CombatPresentationProfilePath = "Assets/Resources/UnitCombatPresentationProfile.asset";
    /// <summary>Named Save/Load Pool Profile snapshots (tip fix-architect-pool-load-list).</summary>
    const string ArchitectPoolsRoot = "Assets/Resources/ArchitectPools";
    const string ArchitectPoolsBodyFolder = ArchitectPoolsRoot + "/Body";
    const string ArchitectPoolsFaceFolder = ArchitectPoolsRoot + "/Face";
    const string ArchitectPoolsBattleFolder = ArchitectPoolsRoot + "/Battle";
    /// <summary>Named Save/Load Stage Layout snapshots (tip fix-stage-placer-profiles).</summary>
    const string ArchitectPoolsStageFolder = ArchitectPoolsRoot + "/Stage";
    /// <summary>Named Save/Load Tab 7 combat timeline snapshots.</summary>
    const string ArchitectPoolsCombatFolder = ArchitectPoolsRoot + "/Combat";
    /// <summary>Same art as SomersetChurchUI / SomersetPewLayout (play stage).</summary>
    const string ChurchBackgroundPath = "Assets/Art/Backgrounds/SomersetChurchInterior.jpg";
    /// <summary>Reference pixel size of SomersetChurchInterior (play layout tuned to this).</summary>
    const float ChurchRefWidth = 1408f;
    const float ChurchRefHeight = 768f;
    /// <summary>
    /// tip: battleground-architect-bg-slot — default still for Tab 2 ChurchyardBattle preview
    /// (matches BattlefieldVisualizer / SceneBuilder drop path). SoftPromote Persist untouched.
    /// </summary>
    const string BattleBackgroundPathJpg = "Assets/Art/Backgrounds/Battlefield.jpg";
    const string BattleBackgroundPathPng = "Assets/Art/Backgrounds/Battlefield.png";
    /// <summary>BattleVideoBackground localScale XY (Visualizer EnsureVideoSurface) — still preview matches this plane.</summary>
    const float BattleVideoPlaneWidth = 14f;
    const float BattleVideoPlaneHeight = 8f;
    /// <summary>Fallback hitbox when StageLayoutProfile prefs missing (Architect Layout tab).</summary>
    // tip: battleground-yellow-boxes — SoftPromote Persist companion (yellow SoftQuad candle boxes gated off).
    static readonly Vector2 PlayPewBaseSize = new Vector2(64f, 84f); // tip: fix-architect-48-seat-preview

    // tip: architect-ui-playmode-apply — 10-tab toolbar. Legacy 8/7/6-tab enum strings kept in comments
    // so a stale Downloads Sync IsTipArchitectBody still accepts this window on first Force Sync:
    // enum ArchitectTab { Splicer, StagePlacer, SceneBackgrounds, ClassSprites, LegendPewPortraits, BattleGoodEvil }
    // enum ArchitectTab { Splicer, StagePlacer, SceneBackgrounds, ClassSprites, LegendPewPortraits, BattleGoodEvil, CombatTimeline }
    // enum ArchitectTab { Splicer, StagePlacer, SceneBackgrounds, ClassSprites, LegendPewPortraits, BattleGoodEvil, CombatTimeline, MusicPlaylist }
    // enum ArchitectTab { Splicer, StagePlacer, SceneBackgrounds, ClassSprites, LegendPewPortraits, BattleGoodEvil, CombatTimeline, MusicPlaylist, UiPanels, HudButtons }
    // tip: hardcore-profile-story — 11-tab window. Keep the 10-tab enum string in comments so a stale Downloads Sync still accepts this window on first overwrite.
    enum ArchitectTab { Splicer, StagePlacer, SceneBackgrounds, ClassSprites, LegendPewPortraits, BattleGoodEvil, CombatTimeline, MusicPlaylist, UiPanels, HudButtons, StoryMode }
    enum StageViewMode { SomersetChurch, ChurchyardBattle }
    enum BattleSlotSide { Player, Enemy }
    enum CropToolMode { ManualBox, GridCrop, AutoIsland }
    enum BoxPivotMode { BottomCenter, Center, Custom }
    enum ClassPoolKind { Peasant, Warrior, Knight }
    enum PewFacePoolKind { Peasant, Warrior, Knight }
    enum BattleGoodPoolKind { Peasant, Warrior, Knight, Priest }
    enum BattleEvilPoolKind { DemonImp, Hellhound, DreadLord }
    enum BattleSideSection { GoodTroops, GoodLegends, EvilWave, EvilBosses, CombatAnims }

    ArchitectTab tab;
    Vector2 scroll;
    SceneBackgroundProfile sceneBgProfile;
    Vector2 sceneBgScroll;
    int selectedSceneBgSlot;
    ClassSpritePoolProfile classPoolProfile;
    Vector2 classPoolScroll;
    ClassPoolKind selectedClassPool = ClassPoolKind.Peasant;
    Sprite classPoolAddSprite;
    string classPoolSaveName = "MyClassBodyPool";
    int classPoolLoadIndex;
    string[] classPoolSavedNames; // null = dirty list
    LegendPewPortraitProfile legendPewProfile;
    Vector2 legendPewScroll;
    Vector2 legendSlotScroll;
    PewFacePoolKind selectedPewFacePool = PewFacePoolKind.Peasant;
    Sprite pewFaceAddSprite;
    int legendPewSection; // 0 = Legends, 1 = Townsfolk pew faces
    string legendPoolSaveName = "MyLegendFacePool";
    int legendPoolLoadIndex;
    string[] legendPoolSavedNames; // null = dirty list
    BattleGoodEvilSpritePoolProfile battleGoodEvilProfile;
    Vector2 battleGoodEvilScroll;
    Vector2 battleLegendSlotScroll;
    Vector2 battleBossSlotScroll;
    BattleSideSection battleSideSection = BattleSideSection.GoodTroops;
    BattleGoodPoolKind selectedBattleGoodPool = BattleGoodPoolKind.Peasant;
    BattleEvilPoolKind selectedBattleEvilPool = BattleEvilPoolKind.DemonImp;
    Sprite battlePoolAddSprite;
    string battlePoolSaveName = "MyBattlePool";
    int battlePoolLoadIndex;
    string[] battlePoolSavedNames; // null = dirty list
    // tip: mainmenuui-full-host — SoftPromote Persist strings untouched (Id bumps only); FULL Sync/MainMenu HardWrite companion.
    // tip: arthurian-menu-recovery — SoftPromote Persist strings untouched (Id bumps only); MenuLess HardWrite companion.
    // tip: fix-enter-church-full-hosts — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-silent-boot — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-trace-force — SoftPromote Persist strings untouched (Id bumps only).
// tip: fix-enter-church-menu-loop — SoftPromote Persist strings untouched (Id bumps only); Enter Church menu-loop.
// tip: fix-parchment-enter-church — SoftPromote Persist strings untouched (Id bumps only); parchment Enter Church companion.
// tip: force-pair-method-def-live — SoftPromote Persist strings untouched (Id bumps only); PAIR_METHOD_DEF_LIVE companion.
    // tip: force-tipescape-ensure-pair — SoftPromote Persist strings untouched (Id bumps only); TipEscape+Ensure pair companion.
    // tip: force-sync-cs1003-fix — SoftPromote Persist strings untouched (Id bumps only); Sync CS1003 companion.
    // tip: force-ensure-quiet-remap-api — SoftPromote Persist strings untouched (Id bumps only); Ensure+TipEscape pair companion.
    // tip: force-church-enter-hardwrite — SoftPromote Persist strings untouched (Id bumps only); TipEscape TipLadder HardWrite companion.
    // tip: force-sync-tip-latch — SoftPromote Persist strings untouched (Id bumps only); TipLadder ForceOverwrite companion.
    // tip: fix-church-enter-remap-reload — SoftPromote Persist strings untouched; domain-reload Quiet Remap + LoadAll flood fix.
    // tip: fix-church-stagelayout-remap — SoftPromote Persist strings untouched; Quiet Remap WaitGate for StageLayoutProfile Missing Script.
// tip: fix-menu-eventsystem-raycast — SoftPromote Persist strings untouched; host HardWrite menu only.
    // tip: force-strip-hosts-once — SoftPromote Persist strings untouched; host HardWrite once/menu only.
    // tip: force-sync-host-strip-apis — SoftPromote Persist strings untouched; Sync ForceOverwrite first.
    // tip: force-escape-strip-autorepair — SoftPromote Persist strings untouched; strip host ForceOverwrite.
    // tip: force-autorepair-gate-inline — no gate type; SoftPromote Persist strings untouched.
    // tip: force-autorepair-gate-editor — prior MenuBootstrap embed (Force Sync still CS0103).
    // tip: force-autorepair-gate-embed — prior PackageVersion embed.
    // tip: force-compile-thrash-kill — SoftPromote Persist skip OnDisable/OnDestroy/PlayMode while tip mismatch/compile.
    // tip: force-compile-loop-halt — SoftPromote Persist skip mid-compile; Remap only when typed Load broken.
    // tip: force-profile-monoscript-remap — named Profile MonoScripts; SoftPromote Persist unchanged.
    // tip: force-fusion-legend-gdt-embed — CardFusion/BattleLegend GDT embed SoftPromote-safe companion tip.
    // tip: force-chardb-gdt-embed — CharacterDatabase embed SoftPromote-safe companion tip.
    // tip: tab6-battle-combat-legend — Tab 6 Attack/Defend + SoftPromote Persist recovery.
    Vector2 battleCombatAnimScroll;
    int selectedCombatAnimIndex = -1;
    Sprite combatAnimPickSprite;
    float combatAnimFps = 8f;
    bool combatAnimLoop;

    // ── Tab 7: Combat Timeline ─────────────────────────────────────────────
    // tip: architect-tab7-combat-timeline — SoftPromote Persist untouched.
    UnitCombatPresentationProfile combatPresentationProfile;
    UnitType combatTimelineUnit = UnitType.Peasant;
    int combatTimelineSlotIndex;
    bool combatTimelineSlotDefaulted;
    UnitType combatTimelineSlotDefaultUnit = UnitType.Peasant;
    int combatTimelineSelectedKey = -1;
    float combatTimelinePlayhead;
    bool combatTimelinePlaying;
    double combatTimelinePlayStartEditorTime;
    float combatTimelinePlayStartPlayhead;
    Vector2 combatTimelineSlotScroll;
    Vector2 combatTimelineKeyScroll;
    string combatPoolSaveName = "PeasantBasicAttack";
    int combatPoolLoadIndex;
    string[] combatPoolSavedNames;
    CombatTimelineTrack combatAddTrack = CombatTimelineTrack.Animation;
    // tip: tab7-timeline-preview — Editor preview state (no Play Mode required).
    float combatTimelinePrevPlayhead;
    string combatPreviewSfxLabel = "";
    string combatPreviewAnimLabel = "";
    readonly HashSet<int> combatPreviewFiredSoundKeys = new HashSet<int>();

    // ── Tab 8: Music Playlist ──────────────────────────────────────────────
    // tip: tab8-playlist — MP3 playlist for main menu + church pews; SoftPromote Persist untouched.
    MusicPlaylistProfile musicPlaylistProfile;
    Vector2 musicPlaylistScroll;
    int musicPlaylistSelected = -1;
    string musicPlaylistStatus = "";

    // ── Tab 9: UI Panels ───────────────────────────────────────────────────
    // tip: architect-ui-playmode-apply — nine-slice panel art; SoftPromote Persist untouched.
    UiPanelDesignProfile uiPanelDesignProfile;
    Vector2 uiPanelScroll;
    int uiPanelSelected;
    int uiPanelSectionFilter;
    bool uiPanelUnsaved;
    string uiPanelStatus = "";
    int uiUnitInfoButtonSelected;

    // ── Tab 10: HUD & Menu Buttons ─────────────────────────────────────────
    UiButtonDesignProfile uiButtonDesignProfile;
    Vector2 uiButtonScroll;
    int uiButtonSelected;
    bool uiButtonUnsaved;
    string uiButtonStatus = "";

    // ── Tab 1: Splicer ─────────────────────────────────────────────────────
    Texture2D sheetTexture;
    ModularSpriteLibrary targetLibrary;
    Color keyColor = new Color(28f / 255f, 37f / 255f, 50f / 255f, 1f);
    float keyTolerance = 18f;
    int cellWidth = 64;
    int cellHeight = 64;
    readonly List<Sprite> croppedFrames = new List<Sprite>();
    readonly List<bool> frameSelected = new List<bool>();
    string clipName = SpriteAnimClip.Idle;
    float clipFps = 6f;
    bool clipLoop = true;
    string sliceOutputFolder = DefaultSliceFolder;
    string targetExportFolder = DefaultExportFolder;

    // Save Splices chroma key (#FF00FF) + optional corner detect + magenta defringe
    static readonly Color MagentaChromaKey = new Color(1f, 0f, 1f, 1f); // #FF00FF
    Color saveChromaKey = MagentaChromaKey;
    bool autoDetectCornerColor;
    float colorTolerance = 0.34f; // stronger default — cut magenta sheet bleed (0.01–0.65)
    bool defringeMagentaEdges = true;
    int defringePasses = 2;

    // Interactive Manual Box Splicer (default crop tool)
    CropToolMode cropTool = CropToolMode.ManualBox;
    readonly List<RectInt> manualBoxes = new List<RectInt>();
    int selectedBox = -1;
    BoxPivotMode boxPivot = BoxPivotMode.BottomCenter;
    Vector2 customPivot = new Vector2(0.5f, 0f);
    float sheetZoom = 1f;
    Vector2 sheetPan;
    bool sheetDraggingPan;
    bool boxDrawing;
    bool boxMoving;
    bool boxResizing;
    int resizeHandle = -1; // 0..7: NW N NE E SE S SW W
    Vector2Int boxDragStartTex;
    RectInt boxDragOrig;
    const float HandlePx = 8f;
    static Texture2D _checkerTex;

    // ── Tab 2: Stage Placer ────────────────────────────────────────────────
    StageLayoutProfile stageProfile;
    StageViewMode stageView = StageViewMode.SomersetChurch;
    BattleSlotSide battleSide = BattleSlotSide.Player;
    int selectedSlot;
    bool draggingSlot;
    Vector2 stagePan;
    float stageZoom = 28f;
    Vector2 parallaxScroll;
    Vector2 paletteScroll;
    readonly List<Sprite> splicedPalette = new List<Sprite>();
    Sprite paletteSelectedSprite;
    double lastPaletteRefresh;
    bool showChurchBackground = true;
    bool usePlayPewLayoutPreview = true;
    Texture2D cachedChurchBg;
    Sprite cachedChurchSprite;
    Vector2 tab1ChurchPreviewPan;
    float tab1ChurchPreviewZoom = 1f;
    // tip: battleground-architect-bg-slot — Tab 2 ChurchyardBattle labeled BG preview + attach still.
    bool showBattleBackground = true;
    Texture2D cachedBattleBg;
    Sprite cachedBattleSprite;
    string cachedBattleBgSourceLabel = "";
    bool scalingSlot;
    int churchDragSeat = -1;
    Rect lastChurchContentRect;
    // tip: fix-stage-placer-profiles — named Save/Load Stage Layout Profile (SoftPromote Persist).
    string stageLayoutSaveName = "MyStageLayout";
    int stageLayoutLoadIndex;
    string[] stageLayoutSavedNames; // null = dirty list

    // tip: fix-manual-facing-buttons — Designer Flip menus (Play Mode + Edit). SoftPromote Persist untouched.
    [MenuItem("Arthurian/Facing/Flip Good", false, 36)]
    public static void MenuFlipGoodFacing()
    {
        UnitVisualActor.FlipGoodFacing();
        Debug.Log($"[DemonKnight] Flip Good → {(UnitVisualActor.GoodFacesEast ? "EAST" : "WEST")} (evil untouched)");
    }

    [MenuItem("Arthurian/Facing/Flip Evil", false, 37)]
    public static void MenuFlipEvilFacing()
    {
        UnitVisualActor.FlipEvilFacing();
        Debug.Log($"[DemonKnight] Flip Evil → {(UnitVisualActor.EvilFacesEast ? "EAST" : "WEST")} (good untouched)");
    }

    [MenuItem("Arthurian/Facing/Good Face East", false, 38)]
    public static void MenuGoodFaceEast() => UnitVisualActor.SetGoodFaceEast(true);

    [MenuItem("Arthurian/Facing/Good Face West", false, 39)]
    public static void MenuGoodFaceWest() => UnitVisualActor.SetGoodFaceEast(false);

    [MenuItem("Arthurian/Facing/Evil Face East", false, 40)]
    public static void MenuEvilFaceEast() => UnitVisualActor.SetEvilFaceEast(true);

    [MenuItem("Arthurian/Facing/Evil Face West", false, 41)]
    public static void MenuEvilFaceWest() => UnitVisualActor.SetEvilFaceEast(false);

    // Single menu path only — do not also register under DemonKnight/.
    [MenuItem("Arthurian/Art & Stage Architect", false, 35)]
    [MenuItem("Somerset/Art & Stage Architect", false, 20)]
    public static void Open()
    {
        OpenOnTab(ArchitectTab.Splicer);
    }

    static ArthurianArtArchitectWindow OpenOnTab(ArchitectTab startTab)
    {
        // Drop cached/stale EditorWindow instances so tip type + layout always show.
        CloseAllArchitectWindows();
        string title = "Art & Stage Architect · " + UiBuildId;
        var win = CreateInstance<ArthurianArtArchitectWindow>();
        win.titleContent = new GUIContent(title);
        win.minSize = new Vector2(980, 560);
        win.tab = startTab;
        win.Show();
        win.Focus();
        Debug.Log($"[DemonKnight] Opened Art & Stage Architect ({UiBuildId}) — Category: Sprite, 11 tabs.");
        return win;
    }

    [MenuItem("Somerset/UI Panel Designer", false, 21)]
    public static void OpenUiPanels()
    {
        OpenOnTab(ArchitectTab.UiPanels);
    }

    [MenuItem("Somerset/HUD & Menu Button Designer", false, 22)]
    public static void OpenHudButtons()
    {
        OpenOnTab(ArchitectTab.HudButtons);
    }

    [MenuItem("Somerset/UI Panel Preview", false, 23)]
    public static void OpenUiPanelPreviewMenu()
    {
        var win = OpenOnTab(ArchitectTab.UiPanels);
        if (win != null) win.OpenSelectedPanelPreview();
    }

    public static void CloseAllArchitectWindows()
    {
        var windows = Resources.FindObjectsOfTypeAll<EditorWindow>();
        foreach (var w in windows)
        {
            if (w == null) continue;
            if (w is ArthurianArtArchitectWindow
                || (w.titleContent?.text != null
                    && w.titleContent.text.IndexOf("Art & Stage Architect", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                try { w.Close(); } catch { /* ignore */ }
            }
        }
    }

    void OnEnable()
    {
        wantsMouseMove = true;
        titleContent = new GUIContent("Art & Stage Architect · " + UiBuildId);
        if (targetLibrary == null)
            targetLibrary = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(DefaultLibraryPath)
                            ?? ModularSpriteLibrary.Load();
        // NEVER StageLayoutProfile.Load() here — that CreateInstance fallback is not an asset
        // and SetDirty/SaveAssets will not persist seat sprites across sessions.
        ReloadProfilesFromDisk("OnEnable");
        SyncDefaultExportFolder();
        EditorApplication.playModeStateChanged -= OnArchitectPlayModeChanged;
        EditorApplication.playModeStateChanged += OnArchitectPlayModeChanged;
    }

    /// <summary>
    /// Always re-Ensure from disk so Tab 2/4/5 show current saved layout + pools
    /// (not a stale CreateInstance stand-in). Rematerialize Missing sprites from path backups.
    /// </summary>
    void ReloadProfilesFromDisk(string reason)
    {
        stageProfile = ArthurianStageLayoutProfileEnsure.EnsureAsset();
        stageProfile?.EnsureSlotCounts();
        if (stageProfile != null && stageProfile.churchPewSlots != null)
            EnsureChurchSlotsSeededFromPlayLayout(stageProfile.churchPewSlots);

        sceneBgProfile = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
        sceneBgProfile?.EnsureDefaultEntries();

        classPoolProfile = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
        classPoolProfile?.EnsureLists();
        int poolRestored = classPoolProfile != null ? classPoolProfile.RematerializeSpritesFromPaths() : 0;

        legendPewProfile = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
        legendPewProfile?.EnsureSlotsAndLists();
        int faceRestored = legendPewProfile != null ? legendPewProfile.RematerializeSpritesFromPaths() : 0;

        battleGoodEvilProfile = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
        battleGoodEvilProfile?.EnsureSlotsAndLists();
        int battleRestored = battleGoodEvilProfile != null ? battleGoodEvilProfile.RematerializeSpritesFromPaths() : 0;

        combatPresentationProfile = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
        combatPresentationProfile?.EnsureUnitsAndSlots();
        int combatRestored = combatPresentationProfile != null ? combatPresentationProfile.RematerializeFromPaths() : 0;

        musicPlaylistProfile = EnsureMusicPlaylistAsset();
        musicPlaylistProfile?.EnsureLists();
        int playlistRestored = musicPlaylistProfile != null ? musicPlaylistProfile.RematerializeFromPaths() : 0;
        try { ArthurianStageLayoutProfileEnsure.EnsureUiDesignProfileScripts(); } catch { /* ignore */ }
        uiPanelDesignProfile = EnsureUiPanelDesignAsset();
        uiPanelDesignProfile?.EnsureDefaults();
        int panelRestored = uiPanelDesignProfile != null ? uiPanelDesignProfile.RematerializeFromPaths() : 0;
        uiButtonDesignProfile = EnsureUiButtonDesignAsset();
        uiButtonDesignProfile?.EnsureDefaults();
        int buttonRestored = uiButtonDesignProfile != null ? uiButtonDesignProfile.RematerializeFromPaths() : 0;
        try { CombatPresentationPlayer.InvalidateCache(); } catch { /* ignore */ }
        try { SomersetUiDesignApplier.InvalidateCache(); } catch { /* ignore */ }

        try { ClassSpritePoolApplier.InvalidateCache(); } catch { /* ignore */ }
        try { LegendPewPortraitApplier.InvalidateCache(); } catch { /* ignore */ }
        try { BattleGoodEvilSpritePoolApplier.InvalidateCache(); } catch { /* ignore */ }
        try { SomersetChurchUI.InvalidateChurchAssignCache(); } catch { /* ignore */ }

        if (poolRestored > 0 || faceRestored > 0 || battleRestored > 0 || combatRestored > 0 || playlistRestored > 0
            || panelRestored > 0 || buttonRestored > 0)
            Debug.Log(
                $"[DemonKnight] Architect reload ({reason}): rematerialized pools={poolRestored} faces={faceRestored} battle={battleRestored} combat={combatRestored} playlist={playlistRestored} panels={panelRestored} buttons={buttonRestored}.");
    }

    void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnArchitectPlayModeChanged;
        StopCombatTimelinePreviewAudio();
        PersistAllProfiles("OnDisable");
    }

    void OnDestroy()
    {
        // Belt: some EditorWindow close paths hit OnDestroy without a reliable OnDisable Persist.
        StopCombatTimelinePreviewAudio();
        PersistAllProfiles("OnDestroy");
    }

    /// <summary>
    /// Flush every Architect profile to disk + SoftPromote into Resources/ArchitectArt.
    /// tip: tab6-battle-combat-legend — Remap+Adopt typed Resources profiles first (no empty stand-in wipe);
    /// SoftPromote must land so Play Mode / player builds read Architect edits.
    /// tip: force-compile-thrash-kill — skip OnDisable/OnDestroy/PlayMode while compiling OR tip mismatch;
    /// never Remap/write from OnGUI. SoftPromote Persist button/API strings unchanged.
    /// </summary>
    void PersistAllProfiles(string reason)
    {
        bool lifecycle = reason == "OnDisable"
                         || reason == "OnDestroy"
                         || reason.StartsWith("PlayMode", StringComparison.Ordinal);

        // tip: force-compile-thrash-kill — domain reload / PlayMode must not Remap+SaveAssets mid-compile.
        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            Debug.LogWarning(
                "[DemonKnight] SoftPromote Persist skipped during compile/import (" + reason
                + ") — tip force-compile-thrash-kill.");
            return;
        }

        // tip: force-autorepair-gate-inline — tip mismatch (Force Sync mid-upgrade) → no SoftPromote Persist.
        if (TipPackageMismatch())
        {
            Debug.LogWarning(
                "[DemonKnight] SoftPromote Persist skipped tip-mismatch (" + reason
                + ") — tip force-autorepair-gate-inline.");
            return;
        }

        if (lifecycle && ScriptsBusyLocal)
        {
            Debug.LogWarning(
                "[DemonKnight] SoftPromote Persist skipped lifecycle while compiling (" + reason
                + ") — tip force-autorepair-gate-inline.");
            return;
        }

        // tip: tab6-battle-combat-legend — Persist must land typed profiles (Missing Script → Remap).
        // tip: force-autorepair-gate-inline — Remap only when idle AND typed Load broken (never OnGUI).
        try
        {
            if (!ScriptsBusyLocal
                && !ArthurianStageLayoutProfileEnsure.ProfilesTypedLoadIdleOk())
            {
                bool allowImport = !EditorApplication.isPlayingOrWillChangePlaymode;
                ArthurianStageLayoutProfileEnsure.RemapAllBrokenProfileScripts(import: allowImport);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] Persist RemapAll soft-fail: " + ex.Message);
        }
        AdoptTypedProfilesFromDisk(reason);

        PersistStageProfile(reason);
        PersistSceneBgProfile(reason);
        PersistClassPoolProfile(reason);
        PersistLegendPewProfile(reason);
        PersistBattleGoodEvilProfile(reason);
        // tip: architect-tab7-combat-timeline — direct Resources save (SoftPromote Persist class untouched).
        PersistCombatPresentationProfile(reason);
        PersistMusicPlaylistProfile(reason);
        PersistUiPanelDesignProfile(reason);
        PersistUiButtonDesignProfile(reason);

        try { ArthurianArchitectBuildPersist.FlushDeferredSoftPromoteImports(); }
        catch { /* soft */ }
    }

    /// <summary>
    /// tip: tab6-battle-combat-legend — window fields must point at typed Resources assets before SoftPromote.
    /// </summary>
    void AdoptTypedProfilesFromDisk(string reason)
    {
        if (stageProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(stageProfile)))
            stageProfile = ArthurianStageLayoutProfileEnsure.EnsureAsset();
        if (sceneBgProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(sceneBgProfile)))
            sceneBgProfile = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
        if (classPoolProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(classPoolProfile)))
            classPoolProfile = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
        if (legendPewProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(legendPewProfile)))
            legendPewProfile = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
        if (battleGoodEvilProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(battleGoodEvilProfile)))
            battleGoodEvilProfile = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
        if (combatPresentationProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(combatPresentationProfile)))
            combatPresentationProfile = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
        Debug.Log(
            "[DemonKnight] SoftPromote Persist adopt typed profiles (" + reason + "): "
            + "Stage=" + (stageProfile != null)
            + " SceneBg=" + (sceneBgProfile != null)
            + " Body=" + (classPoolProfile != null)
            + " Face=" + (legendPewProfile != null)
            + " Battle=" + (battleGoodEvilProfile != null)
            + " Combat=" + (combatPresentationProfile != null));
    }

    void OnArchitectPlayModeChanged(PlayModeStateChange state)
    {
        if (state == PlayModeStateChange.ExitingEditMode)
        {
            // tip: tab6-battle-combat-legend — SoftPromote filesystem copy + path backups BEFORE Play
            // (ImportAsset during Play exits Play Mode; deferred import flushes on return).
            PersistAllProfiles("PlayMode:ExitingEditMode");
        }
        else if (state == PlayModeStateChange.EnteredEditMode)
        {
            try { ArthurianArchitectBuildPersist.FlushDeferredSoftPromoteImports(); }
            catch { /* soft */ }
            PersistAllProfiles("PlayMode:EnteredEditMode");
            ReloadProfilesFromDisk("PlayModeEnteredEdit");
        }
    }

    void OnGUI()
    {
        DrawToolbar();
        scroll = EditorGUILayout.BeginScrollView(scroll);
        switch (tab)
        {
            case ArchitectTab.Splicer: DrawSplicerTab(); break;
            case ArchitectTab.StagePlacer: DrawStagePlacerTab(); break;
            case ArchitectTab.SceneBackgrounds: DrawSceneBackgroundsTab(); break;
            case ArchitectTab.ClassSprites: DrawClassSpritesTab(); break;
            case ArchitectTab.LegendPewPortraits: DrawLegendPewPortraitsTab(); break;
            case ArchitectTab.BattleGoodEvil: DrawBattleGoodEvilTab(); break;
            case ArchitectTab.CombatTimeline: DrawCombatTimelineTab(); break;
            case ArchitectTab.MusicPlaylist: DrawMusicPlaylistTab(); break;
            case ArchitectTab.UiPanels: DrawUiPanelsTab(); break;
            case ArchitectTab.HudButtons: DrawHudButtonsTab(); break;
            case ArchitectTab.StoryMode: DrawStoryModeTab(); break;
        }
        EditorGUILayout.EndScrollView();
    }

    void DrawToolbar()
    {
        // tip: somerset-gameplay-overhaul — wrap tabs so 7 · Combat Timeline is never clipped off-toolbar.
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(tab == ArchitectTab.Splicer, "1 · Sheet Splicer & Animation", EditorStyles.toolbarButton))
            tab = ArchitectTab.Splicer;
        if (GUILayout.Toggle(tab == ArchitectTab.StagePlacer, "2 · Stage Placer & Parallax", EditorStyles.toolbarButton))
            tab = ArchitectTab.StagePlacer;
        if (GUILayout.Toggle(tab == ArchitectTab.SceneBackgrounds, "3 · Scene Backgrounds", EditorStyles.toolbarButton))
            tab = ArchitectTab.SceneBackgrounds;
        if (GUILayout.Toggle(tab == ArchitectTab.ClassSprites, "4 · Class Sprites / Unit Pools", EditorStyles.toolbarButton))
            tab = ArchitectTab.ClassSprites;
        GUILayout.FlexibleSpace();
        GUILayout.Label(UiBuildId, EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(tab == ArchitectTab.LegendPewPortraits, "5 · Legend / Pew Portraits", EditorStyles.toolbarButton))
            tab = ArchitectTab.LegendPewPortraits;
        if (GUILayout.Toggle(tab == ArchitectTab.BattleGoodEvil, "6 · Battle Good / Evil", EditorStyles.toolbarButton))
            tab = ArchitectTab.BattleGoodEvil;
        if (GUILayout.Toggle(tab == ArchitectTab.CombatTimeline, "7 · Combat Timeline", EditorStyles.toolbarButton))
            tab = ArchitectTab.CombatTimeline;
        if (GUILayout.Toggle(tab == ArchitectTab.MusicPlaylist, "8 · Playlist", EditorStyles.toolbarButton))
            tab = ArchitectTab.MusicPlaylist;
        GUILayout.FlexibleSpace();
        // tip: tab6-battle-combat-legend — SoftPromote Persist lands typed Resources for Play.
        // tip: architect-tab7-combat-timeline — also persists Tab 7 combat profile (SoftPromote Persist class untouched).
        if (GUILayout.Button("SoftPromote Persist → Play", EditorStyles.toolbarButton, GUILayout.Width(180)))
        {
            PersistAllProfiles("ToolbarSoftPromotePlay");
            EditorUtility.DisplayDialog(
                "SoftPromote Persist → Play",
                "Remapped + SoftPromoted Stage / SceneBg / Body / Face / Battle into Resources.\n"
                +                 "Tab 7 Combat Timeline saved to UnitCombatPresentationProfile (battle runtime).\n"
                + "Tab 8 Playlist saved to MusicPlaylistProfile (main menu + church pews).\n"
                + "Tab 9 UI Panels saved to UiPanelDesignProfile (Play Mode panel slices).\n"
                + "Tab 10 HUD & Menu Buttons saved to UiButtonDesignProfile (fonts and titles).\n"
                + "Path backups written under ArchitectArt. Play Mode + player builds rematerialize from these.\n"
                + "tip: " + UiBuildId,
                "OK");
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(tab == ArchitectTab.UiPanels, "9 · UI Panels", EditorStyles.toolbarButton))
            tab = ArchitectTab.UiPanels;
        if (GUILayout.Toggle(tab == ArchitectTab.HudButtons, "10 · HUD & Menu Buttons", EditorStyles.toolbarButton))
            tab = ArchitectTab.HudButtons;
        if (GUILayout.Toggle(tab == ArchitectTab.StoryMode, "11 · Story Mode", EditorStyles.toolbarButton))
            tab = ArchitectTab.StoryMode;
        GUILayout.FlexibleSpace();
        GUILayout.Label("Tabs 1–8 stay", EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.LabelField(
            $"Art & Stage Architect  ·  {UiBuildId}  ·  Category: {SpriteCategory} (no paperdoll)",
            EditorStyles.boldLabel);
    }

    /// <summary>
    /// Flush StageLayoutProfile to disk. Refuses runtime CreateInstance stand-ins —
    /// those were the assign-only “saves that vanish after Unity restart” root cause.
    /// </summary>
    void PersistStageProfile(string reason)
    {
        if (stageProfile == null) return;
        string path = AssetDatabase.GetAssetPath(stageProfile);
        if (string.IsNullOrEmpty(path))
        {
            var disk = ArthurianStageLayoutProfileEnsure.EnsureAsset();
            if (disk != null && !ReferenceEquals(disk, stageProfile))
            {
                // tip: fix-assets-wipe-each-play — refuse empty stand-in overwrite of assigned seats.
                int standInN = ArthurianStageLayoutProfileEnsure.CountAssignedSprites(stageProfile);
                int diskN = ArthurianStageLayoutProfileEnsure.CountAssignedSprites(disk);
                if (standInN > 0 || diskN == 0)
                    CopyStageSlots(stageProfile, disk);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Persist refused empty stand-in overwrite of StageLayoutProfile "
                        + "(disk assigned=" + diskN + ") — tip fix-assets-wipe-each-play (" + reason + ").");
                stageProfile = disk;
                path = AssetDatabase.GetAssetPath(stageProfile);
                Debug.LogWarning(
                    "[DemonKnight] Architect was editing a non-asset StageLayoutProfile — adopted "
                    + path + " (" + reason + ").");
            }
        }
        if (stageProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(stageProfile)))
            return;
        SoftPromoteStageLayoutIntoResources(stageProfile);
        EditorUtility.SetDirty(stageProfile);
        AssetDatabase.SaveAssets();
        try { SomersetChurchUI.InvalidateChurchAssignCache(); } catch { /* ignore */ }
    }

    void PersistSceneBgProfile(string reason)
    {
        if (sceneBgProfile == null) return;
        string path = AssetDatabase.GetAssetPath(sceneBgProfile);
        if (string.IsNullOrEmpty(path))
        {
            // tip: tab6-battle-combat-legend — refuse empty stand-in overwrite of assigned scene BGs.
            var disk = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
            if (disk != null && !ReferenceEquals(disk, sceneBgProfile))
            {
                int standInN = CountSceneBgAssigned(sceneBgProfile);
                int diskN = CountSceneBgAssigned(disk);
                if (standInN > 0 || diskN == 0)
                    CopySceneBgEntries(sceneBgProfile, disk);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Persist refused empty stand-in overwrite of SceneBackgroundProfile "
                        + "(disk assigned=" + diskN + ") — tip tab6-battle-combat-legend (" + reason + ").");
                sceneBgProfile = disk;
                path = AssetDatabase.GetAssetPath(sceneBgProfile);
                Debug.LogWarning(
                    "[DemonKnight] Architect was editing a non-asset SceneBackgroundProfile — adopted "
                    + path + " (" + reason + ").");
            }
        }
        if (sceneBgProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(sceneBgProfile)))
            return;
        // tip: fix-architect-pool-load-list — SoftPromote images+videos into Resources; never clear.
        SoftPromoteSceneBackgroundIntoResources(sceneBgProfile);
        sceneBgProfile.RematerializeSpritesFromPaths();
        EditorUtility.SetDirty(sceneBgProfile);
        AssetDatabase.SaveAssets();
        try { SceneBackgroundApplier.InvalidateCache(); } catch { /* ignore */ }
    }

    static void CopySceneBgEntries(SceneBackgroundProfile from, SceneBackgroundProfile to)
    {
        if (from == null || to == null) return;
        from.EnsureDefaultEntries();
        to.EnsureDefaultEntries();
        if (from.entries == null) return;
        to.entries ??= new List<SceneBackgroundEntry>();
        for (int i = 0; i < from.entries.Count; i++)
        {
            var src = from.entries[i];
            if (src == null) continue;
            SceneBackgroundEntry dest = null;
            for (int j = 0; j < to.entries.Count; j++)
            {
                if (to.entries[j] != null && to.entries[j].slot == src.slot)
                {
                    dest = to.entries[j];
                    break;
                }
            }
            if (dest == null)
            {
                dest = new SceneBackgroundEntry { slot = src.slot, displayName = src.displayName };
                to.entries.Add(dest);
            }
            dest.displayName = src.displayName;
            dest.imageSprite = src.imageSprite;
            dest.videoClip = src.videoClip;
            dest.imageAssetPath = src.imageAssetPath;
            dest.videoAssetPath = src.videoAssetPath;
        }
    }

    void PersistClassPoolProfile(string reason)
    {
        if (classPoolProfile == null) return;
        string path = AssetDatabase.GetAssetPath(classPoolProfile);
        if (string.IsNullOrEmpty(path))
        {
            // Non-asset CreateInstance stand-in — copy lists into disk asset (Stage Persist lesson).
            // tip: fix-assets-wipe-each-play — NEVER copy an empty stand-in over a populated disk pool.
            var disk = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
            if (disk != null && !ReferenceEquals(disk, classPoolProfile))
            {
                int standInUsable = 0;
                try
                {
                    standInUsable = classPoolProfile.CountUsable(UnitType.Peasant)
                                   + classPoolProfile.CountUsable(UnitType.Warrior)
                                   + classPoolProfile.CountUsable(UnitType.Knight);
                }
                catch { standInUsable = 0; }
                int diskUsable = 0;
                try
                {
                    disk.RematerializeSpritesFromPaths();
                    diskUsable = disk.CountUsable(UnitType.Peasant)
                                + disk.CountUsable(UnitType.Warrior)
                                + disk.CountUsable(UnitType.Knight);
                }
                catch { diskUsable = 0; }
                if (standInUsable > 0 || diskUsable == 0)
                    CopyClassPoolLists(classPoolProfile, disk);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Persist refused empty stand-in overwrite of ClassSpritePoolProfile "
                        + "(disk usable=" + diskUsable + ") — tip fix-assets-wipe-each-play (" + reason + ").");
                classPoolProfile = disk;
                path = AssetDatabase.GetAssetPath(classPoolProfile);
                Debug.LogWarning(
                    "[DemonKnight] Architect was editing a non-asset ClassSpritePoolProfile — adopted "
                    + path + " (" + reason + ").");
            }
        }
        if (classPoolProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(classPoolProfile)))
            return;
        // tip: fix-architect-pool-load-list — Sync path backups FIRST (so individual ObjectField
        // picks survive SoftPromote / rematerialize), then SoftPromote into Resources, then Save.
        // Never Clear() pools here.
        SyncClassPoolAssetPaths(classPoolProfile);
        SoftPromoteClassPoolIntoResources(classPoolProfile);
        SyncClassPoolAssetPaths(classPoolProfile);
        // Rematerialize only fills Missing — never wipes live ObjectField assigns.
        classPoolProfile.RematerializeSpritesFromPaths();
        EditorUtility.SetDirty(classPoolProfile);
        AssetDatabase.SaveAssets();
        try { ClassSpritePoolApplier.InvalidateCache(); } catch { /* ignore */ }
    }

    void PersistLegendPewProfile(string reason)
    {
        if (legendPewProfile == null) return;
        string path = AssetDatabase.GetAssetPath(legendPewProfile);
        if (string.IsNullOrEmpty(path))
        {
            // tip: tab6-battle-combat-legend — refuse empty stand-in overwrite of FACE pools.
            var disk = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
            if (disk != null && !ReferenceEquals(disk, legendPewProfile))
            {
                int standInN = CountLegendPewUsable(legendPewProfile);
                int diskN = CountLegendPewUsable(disk);
                if (standInN > 0 || diskN == 0)
                    CopyLegendPewLists(legendPewProfile, disk);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Persist refused empty stand-in overwrite of LegendPewPortraitProfile "
                        + "(disk usable=" + diskN + ") — tip tab6-battle-combat-legend (" + reason + ").");
                legendPewProfile = disk;
                path = AssetDatabase.GetAssetPath(legendPewProfile);
                Debug.LogWarning(
                    "[DemonKnight] Architect was editing a non-asset LegendPewPortraitProfile — adopted "
                    + path + " (" + reason + ").");
            }
        }
        if (legendPewProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(legendPewProfile)))
            return;
        // tip: fix-architect-pool-load-list — Sync → SoftPromote → Rematerialize (no clear).
        SyncLegendPewAssetPaths(legendPewProfile);
        SoftPromoteLegendPewIntoResources(legendPewProfile);
        SyncLegendPewAssetPaths(legendPewProfile);
        legendPewProfile.RematerializeSpritesFromPaths();
        EditorUtility.SetDirty(legendPewProfile);
        AssetDatabase.SaveAssets();
        try { LegendPewPortraitApplier.InvalidateCache(); } catch { /* ignore */ }
        try { CharacterDatabase.InvalidateCache(); } catch { /* ignore */ }
    }

    void PersistBattleGoodEvilProfile(string reason)
    {
        if (battleGoodEvilProfile == null) return;
        string path = AssetDatabase.GetAssetPath(battleGoodEvilProfile);
        if (string.IsNullOrEmpty(path))
        {
            // tip: tab6-battle-combat-legend — NEVER copy an empty stand-in over a populated disk Tab 6 pool.
            var disk = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
            if (disk != null && !ReferenceEquals(disk, battleGoodEvilProfile))
            {
                int standInUsable = CountBattleProfileUsable(battleGoodEvilProfile);
                int diskUsable = 0;
                try
                {
                    disk.RematerializeSpritesFromPaths();
                    diskUsable = CountBattleProfileUsable(disk);
                }
                catch { diskUsable = 0; }
                if (standInUsable > 0 || diskUsable == 0)
                    CopyBattleGoodEvilLists(battleGoodEvilProfile, disk);
                else
                    Debug.LogWarning(
                        "[DemonKnight] Persist refused empty stand-in overwrite of BattleGoodEvilSpritePoolProfile "
                        + "(disk usable=" + diskUsable + ") — tip tab6-battle-combat-legend (" + reason + ").");
                battleGoodEvilProfile = disk;
                path = AssetDatabase.GetAssetPath(battleGoodEvilProfile);
                Debug.LogWarning(
                    "[DemonKnight] Architect was editing a non-asset BattleGoodEvilSpritePoolProfile — adopted "
                    + path + " (" + reason + ").");
            }
        }
        if (battleGoodEvilProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(battleGoodEvilProfile)))
            return;
        // tip: fix-architect-pool-load-list — Sync → SoftPromote → Rematerialize (no clear).
        // tip: tab6-battle-combat-legend — SoftPromote Persist PromoteBattle*(profile,bool); combat anims included.
        SyncBattleGoodEvilAssetPaths(battleGoodEvilProfile);
        SoftPromoteBattleGoodEvilIntoResources(battleGoodEvilProfile);
        SyncBattleGoodEvilAssetPaths(battleGoodEvilProfile);
        battleGoodEvilProfile.RematerializeSpritesFromPaths();
        EditorUtility.SetDirty(battleGoodEvilProfile);
        AssetDatabase.SaveAssets();
        try { BattleGoodEvilSpritePoolApplier.InvalidateCache(); } catch { /* ignore */ }
    }

    /// <summary>tip: tab6-battle-combat-legend — troop/legend/boss/anim assigns that block empty Persist wipe.</summary>
    static int CountBattleProfileUsable(BattleGoodEvilSpritePoolProfile p)
    {
        if (p == null) return 0;
        try
        {
            p.EnsureSlotsAndLists();
            return p.CountUsablePool(UnitType.Peasant)
                   + p.CountUsablePool(UnitType.Warrior)
                   + p.CountUsablePool(UnitType.Knight)
                   + p.CountUsablePool(UnitType.Priest)
                   + p.CountUsablePool(UnitType.DemonImp)
                   + p.CountUsablePool(UnitType.DemonHellhound)
                   + p.CountUsablePool(UnitType.DemonDreadLord)
                   + p.CountAssignedLegendBattles()
                   + p.CountAssignedBossBattles()
                   + p.CountCombatAnimBindings();
        }
        catch { return 0; }
    }

    static int CountSceneBgAssigned(SceneBackgroundProfile p)
    {
        if (p == null) return 0;
        try
        {
            p.EnsureDefaultEntries();
            int n = 0;
            if (p.entries == null) return 0;
            for (int i = 0; i < p.entries.Count; i++)
            {
                var e = p.entries[i];
                if (e == null) continue;
                if (e.imageSprite != null || e.videoClip != null
                    || !string.IsNullOrEmpty(e.imageAssetPath)
                    || !string.IsNullOrEmpty(e.videoAssetPath))
                    n++;
            }
            return n;
        }
        catch { return 0; }
    }

    static int CountLegendPewUsable(LegendPewPortraitProfile p)
    {
        if (p == null) return 0;
        try
        {
            p.EnsureSlotsAndLists();
            return p.CountUsablePewFaces(UnitType.Peasant)
                   + p.CountUsablePewFaces(UnitType.Warrior)
                   + p.CountUsablePewFaces(UnitType.Knight)
                   + p.CountAssignedLegendFaces();
        }
        catch { return 0; }
    }

    static void CopyBattleGoodEvilLists(BattleGoodEvilSpritePoolProfile from, BattleGoodEvilSpritePoolProfile to)
    {
        if (from == null || to == null) return;
        from.EnsureSlotsAndLists();
        to.EnsureSlotsAndLists();
        to.peasantBattleSprites = new List<Sprite>(from.peasantBattleSprites);
        to.warriorBattleSprites = new List<Sprite>(from.warriorBattleSprites);
        to.knightBattleSprites = new List<Sprite>(from.knightBattleSprites);
        to.priestBattleSprites = new List<Sprite>(from.priestBattleSprites);
        to.peasantBattleAssetPaths = new List<string>(from.peasantBattleAssetPaths);
        to.warriorBattleAssetPaths = new List<string>(from.warriorBattleAssetPaths);
        to.knightBattleAssetPaths = new List<string>(from.knightBattleAssetPaths);
        to.priestBattleAssetPaths = new List<string>(from.priestBattleAssetPaths);
        to.demonImpBattleSprites = new List<Sprite>(from.demonImpBattleSprites);
        to.hellhoundBattleSprites = new List<Sprite>(from.hellhoundBattleSprites);
        to.dreadLordBattleSprites = new List<Sprite>(from.dreadLordBattleSprites);
        to.demonImpBattleAssetPaths = new List<string>(from.demonImpBattleAssetPaths);
        to.hellhoundBattleAssetPaths = new List<string>(from.hellhoundBattleAssetPaths);
        to.dreadLordBattleAssetPaths = new List<string>(from.dreadLordBattleAssetPaths);
        CopyBattleSlots(from.goodLegendSlots, to.goodLegendSlots);
        CopyBattleSlots(from.evilBossSlots, to.evilBossSlots);
        CopySpriteCombatAnims(from.spriteCombatAnims, to);
    }

    static void CopySpriteCombatAnims(List<SpriteCombatAnimBinding> from, BattleGoodEvilSpritePoolProfile to)
    {
        if (to == null) return;
        to.spriteCombatAnims ??= new List<SpriteCombatAnimBinding>();
        to.spriteCombatAnims.Clear();
        if (from == null) return;
        for (int i = 0; i < from.Count; i++)
        {
            var src = from[i];
            if (src == null) continue;
            src.EnsureLists();
            var dest = new SpriteCombatAnimBinding
            {
                anchorSprite = src.anchorSprite,
                anchorAssetPath = src.anchorAssetPath,
                attackClip = CloneAnimClip(src.attackClip, SpriteAnimClip.Attack),
                defendClip = CloneAnimClip(src.defendClip, SpriteAnimClip.Defend),
                attackFramePaths = new List<string>(src.attackFramePaths ?? new List<string>()),
                defendFramePaths = new List<string>(src.defendFramePaths ?? new List<string>())
            };
            dest.EnsureLists();
            to.spriteCombatAnims.Add(dest);
        }
    }

    static SpriteAnimClip CloneAnimClip(SpriteAnimClip src, string defaultName)
    {
        var clip = new SpriteAnimClip
        {
            clipName = defaultName,
            framesPerSecond = 8f,
            loop = false,
            frames = new List<Sprite>()
        };
        if (src == null) return clip;
        clip.clipName = string.IsNullOrEmpty(src.clipName) ? defaultName : src.clipName;
        clip.framesPerSecond = src.framesPerSecond > 0.1f ? src.framesPerSecond : 8f;
        clip.loop = src.loop;
        clip.frames = src.frames != null ? new List<Sprite>(src.frames) : new List<Sprite>();
        return clip;
    }

    static void CopyBattleSlots(List<BattleSpriteSlotEntry> from, List<BattleSpriteSlotEntry> to)
    {
        if (from == null || to == null) return;
        for (int i = 0; i < from.Count; i++)
        {
            var src = from[i];
            if (src == null) continue;
            BattleSpriteSlotEntry dest = null;
            for (int j = 0; j < to.Count; j++)
            {
                if (to[j] != null && to[j].unitType == src.unitType) { dest = to[j]; break; }
            }
            if (dest == null)
            {
                dest = new BattleSpriteSlotEntry
                {
                    unitType = src.unitType,
                    displayName = src.displayName,
                    softOptional = src.softOptional
                };
                to.Add(dest);
            }
            dest.battleSprite = src.battleSprite;
            dest.assetPath = src.assetPath;
            dest.displayName = src.displayName;
            dest.softOptional = src.softOptional;
        }
    }

    static void SyncBattleGoodEvilAssetPaths(BattleGoodEvilSpritePoolProfile p)
    {
        if (p == null) return;
        p.EnsureSlotsAndLists();
        SyncPathList(p.peasantBattleSprites, p.peasantBattleAssetPaths);
        SyncPathList(p.warriorBattleSprites, p.warriorBattleAssetPaths);
        SyncPathList(p.knightBattleSprites, p.knightBattleAssetPaths);
        SyncPathList(p.priestBattleSprites, p.priestBattleAssetPaths);
        SyncPathList(p.demonImpBattleSprites, p.demonImpBattleAssetPaths);
        SyncPathList(p.hellhoundBattleSprites, p.hellhoundBattleAssetPaths);
        SyncPathList(p.dreadLordBattleSprites, p.dreadLordBattleAssetPaths);
        SyncBattleSlotPaths(p.goodLegendSlots);
        SyncBattleSlotPaths(p.evilBossSlots);
        SyncSpriteCombatAnimPaths(p);
    }

    static void SyncSpriteCombatAnimPaths(BattleGoodEvilSpritePoolProfile p)
    {
        if (p == null) return;
        p.EnsureSlotsAndLists();
        if (p.spriteCombatAnims == null) return;
        for (int i = 0; i < p.spriteCombatAnims.Count; i++)
        {
            var b = p.spriteCombatAnims[i];
            if (b == null) continue;
            b.EnsureLists();
            if (b.anchorSprite != null)
            {
                string ap = AssetDatabase.GetAssetPath(b.anchorSprite);
                if (!string.IsNullOrEmpty(ap))
                {
                    if (string.IsNullOrEmpty(b.anchorAssetPath)
                        || b.anchorAssetPath.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) < 0
                        || ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                        b.anchorAssetPath = ap;
                }
            }
            SyncPathList(b.attackClip.frames, b.attackFramePaths);
            SyncPathList(b.defendClip.frames, b.defendFramePaths);
        }
    }

    static void SyncBattleSlotPaths(List<BattleSpriteSlotEntry> slots)
    {
        if (slots == null) return;
        for (int i = 0; i < slots.Count; i++)
        {
            var e = slots[i];
            if (e == null || e.battleSprite == null) continue;
            string ap = AssetDatabase.GetAssetPath(e.battleSprite);
            if (!string.IsNullOrEmpty(ap)) e.assetPath = ap;
        }
    }

    // ── Named Save / Load Pool Profile (tip fix-architect-pool-load-list) ──
    // Load popup + Load button ALWAYS visible (never EditorPrefs / empty-list early return).
    // After Save: SaveAssets + Refresh + ForceReserialize; rebuild name list immediately.
    // Scan: filesystem *.asset under role folder AND FindAssets t:ClassSpritePoolProfile/etc (subfolders).

    const string NamedPoolNoneSavedLabel = "(none saved)";

    void DrawNamedPoolProfileBar(
        string kindLabel,
        string folder,
        string typeFilter,
        ref string saveName,
        ref int loadIndex,
        ref string[] cachedNames,
        System.Action saveAction,
        System.Action<string> loadAction,
        string sectionTitle = null,
        string saveButtonLabel = "Save Pool Profile",
        string loadPopupLabel = "Load Pool Profile",
        string helpText = null)
    {
        EditorGUILayout.Space(4);
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(
            string.IsNullOrEmpty(sectionTitle) ? ("Named Pool Profiles · " + kindLabel) : sectionTitle,
            EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            string.IsNullOrEmpty(helpText)
                ? ("Save Pool Profile → uses the name you type (filesystem-safe) → "
                   + folder + "/{name}.asset + SoftPromote Persist.\n"
                   + "Load Pool Profile → always visible; copies sprites into the live Resources profile Play uses, then SoftPromote Persist.")
                : helpText,
            MessageType.Info);

        // Save: ALWAYS bind EditorGUILayout.TextField → sanitize on click → write {folder}/{name}.asset
        EditorGUILayout.BeginHorizontal();
        saveName = EditorGUILayout.TextField("Save as name", saveName ?? "");
        if (GUILayout.Button(saveButtonLabel, GUILayout.Width(150), GUILayout.Height(22)))
            saveAction?.Invoke();
        EditorGUILayout.EndHorizontal();

        RefreshNamedPoolNameCache(folder, typeFilter, ref cachedNames);
        bool hasSaved = cachedNames != null && cachedNames.Length > 0;
        // ALWAYS show popup + Load — empty list uses "(none saved)" placeholder.
        string[] displayNames = hasSaved ? cachedNames : new[] { NamedPoolNoneSavedLabel };
        EditorGUILayout.BeginHorizontal();
        loadIndex = Mathf.Clamp(loadIndex, 0, displayNames.Length - 1);
        int next = EditorGUILayout.Popup(loadPopupLabel, loadIndex, displayNames);
        if (next != loadIndex) loadIndex = next;
        EditorGUI.BeginDisabledGroup(!hasSaved);
        if (GUILayout.Button("Load", GUILayout.Width(70), GUILayout.Height(22)) && hasSaved)
            loadAction?.Invoke(cachedNames[loadIndex]);
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Refresh list", GUILayout.Width(100), GUILayout.Height(22)))
        {
            cachedNames = null;
            RebuildNamedPoolNameList(folder, typeFilter, ref cachedNames);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    /// <summary>
    /// tip: fix-architect-pool-load-list — dual scan so Missing-Script / delayed-import assets still list.
    /// 1) filesystem *.asset under folder (AllDirectories)
    /// 2) FindAssets typeFilter under folder + ArchitectPools root (subfolders)
    /// null cache = dirty; empty array = scanned none. Never Refresh from OnLoad.
    /// </summary>
    static void RefreshNamedPoolNameCache(string folder, string typeFilter, ref string[] cachedNames)
    {
        if (cachedNames != null) return;
        RebuildNamedPoolNameList(folder, typeFilter, ref cachedNames);
    }

    /// <summary>Force rebuild of Load dropdown names (after Save / Refresh list).</summary>
    static void RebuildNamedPoolNameList(string folder, string typeFilter, ref string[] cachedNames)
    {
        EnsureArchitectPoolsFolder(folder);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names = new List<string>();

        void AddName(string n)
        {
            if (string.IsNullOrEmpty(n)) return;
            if (string.Equals(n, "README", StringComparison.OrdinalIgnoreCase)) return;
            if (n.StartsWith("_", StringComparison.Ordinal)) return; // probes / temp
            if (seen.Add(n)) names.Add(n);
        }

        // 1) Filesystem scan — finds .assets even when Missing Script (FindAssets typed miss).
        try
        {
            string projectRoot = Directory.GetParent(Application.dataPath)!.FullName;
            string fullFolder = Path.Combine(projectRoot, folder.Replace('/', Path.DirectorySeparatorChar));
            if (Directory.Exists(fullFolder))
            {
                foreach (string file in Directory.GetFiles(fullFolder, "*.asset", SearchOption.AllDirectories))
                    AddName(Path.GetFileNameWithoutExtension(file));
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] Named pool filesystem scan: " + ex.Message);
        }

        // 2) FindAssets typed filter including subfolders under role folder.
        if (AssetDatabase.IsValidFolder(folder) && !string.IsNullOrEmpty(typeFilter))
        {
            string[] guids = AssetDatabase.FindAssets(typeFilter, new[] { folder });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path) || !path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                    continue;
                AddName(Path.GetFileNameWithoutExtension(path));
            }
        }

        // 3) FindAssets under ArchitectPools root (nested / stray subfolders), keep those under role folder.
        if (AssetDatabase.IsValidFolder(ArchitectPoolsRoot) && !string.IsNullOrEmpty(typeFilter))
        {
            string folderNorm = folder.Replace('\\', '/').TrimEnd('/');
            string[] guids = AssetDatabase.FindAssets(typeFilter, new[] { ArchitectPoolsRoot });
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (string.IsNullOrEmpty(path) || !path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase))
                    continue;
                string norm = path.Replace('\\', '/');
                if (!norm.StartsWith(folderNorm + "/", StringComparison.OrdinalIgnoreCase))
                    continue;
                AddName(Path.GetFileNameWithoutExtension(norm));
            }
        }

        names.Sort(StringComparer.OrdinalIgnoreCase);
        cachedNames = names.ToArray();
    }

    static void EnsureArchitectPoolsFolder(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder)) return;
        if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            AssetDatabase.CreateFolder("Assets", "Resources");
        if (!AssetDatabase.IsValidFolder(ArchitectPoolsRoot))
            AssetDatabase.CreateFolder("Assets/Resources", "ArchitectPools");
        string leaf = Path.GetFileName(folder.Replace('\\', '/'));
        string parent = Path.GetDirectoryName(folder.Replace('\\', '/'))?.Replace('\\', '/');
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureArchitectPoolsFolder(parent);
        if (!AssetDatabase.IsValidFolder(folder) && !string.IsNullOrEmpty(parent))
            AssetDatabase.CreateFolder(parent, leaf);
    }

    static string SanitizePoolProfileName(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "";
        var sb = new StringBuilder(raw.Length);
        foreach (char c in raw.Trim())
        {
            if (char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == ' ')
                sb.Append(c == ' ' ? '_' : c);
        }
        string s = sb.ToString().Trim('_');
        while (s.Contains("__")) s = s.Replace("__", "_");
        return s;
    }

    /// <summary>
    /// tip: fix-architect-pool-load-list — user-initiated Save only.
    /// SaveAssets + Refresh + ForceReserialize, then rebuild Load dropdown immediately.
    /// NEVER call from InitializeOnLoad (compile-loop).
    /// </summary>
    static void FinalizeNamedPoolSave(
        string dest,
        string name,
        string folder,
        string typeFilter,
        ref string[] cachedNames,
        ref int loadIndex,
        ref string saveNameField)
    {
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        if (!string.IsNullOrEmpty(dest) && !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(dest)))
            AssetDatabase.ForceReserializeAssets(new[] { dest });
        AssetDatabase.SaveAssets();
        cachedNames = null;
        RebuildNamedPoolNameList(folder, typeFilter, ref cachedNames);
        saveNameField = name;
        loadIndex = 0;
        if (cachedNames != null)
        {
            for (int i = 0; i < cachedNames.Length; i++)
            {
                if (string.Equals(cachedNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    loadIndex = i;
                    break;
                }
            }
        }
        Debug.Log("[DemonKnight] Save Pool Profile path → " + dest
                  + " (listed=" + (cachedNames?.Length ?? 0) + ")");
    }

    void SaveNamedClassPoolProfile()
    {
        if (classPoolProfile == null) return;
        string name = SanitizePoolProfileName(classPoolSaveName);
        if (string.IsNullOrEmpty(name))
        {
            EditorUtility.DisplayDialog("Save Pool Profile", "Enter a name for this BODY pool.", "OK");
            return;
        }
        PersistClassPoolProfile("SaveNamedPool:" + name);
        EnsureArchitectPoolsFolder(ArchitectPoolsBodyFolder);
        string dest = ArchitectPoolsBodyFolder + "/" + name + ".asset";
        var named = EnsureNamedPoolAssetAtPath<ClassSpritePoolProfile>(dest);
        if (named == null)
        {
            Debug.LogError("[DemonKnight] Save Pool Profile FAILED (BODY) → " + dest);
            EditorUtility.DisplayDialog("Save Pool Profile", "Could not create:\n" + dest, "OK");
            return;
        }
        CopyClassPoolLists(classPoolProfile, named);
        SyncClassPoolAssetPaths(named);
        named.name = name;
        EditorUtility.SetDirty(named);
        FinalizeNamedPoolSave(
            dest, name, ArchitectPoolsBodyFolder, "t:ClassSpritePoolProfile",
            ref classPoolSavedNames, ref classPoolLoadIndex, ref classPoolSaveName);
        EditorUtility.DisplayDialog(
            "Save Pool Profile",
            "Saved BODY pool as '" + name + "'.\n\n" + dest + "\n\nLive Resources profile SoftPromoted for Play.",
            "OK");
    }

    void LoadNamedClassPoolProfile(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        string path = ArchitectPoolsBodyFolder + "/" + name + ".asset";
        var named = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(path);
        if (named == null)
        {
            // Missing Script / stale fileID — remap then retry (multi-class GDT).
            string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
                path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)
                && ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(ClassSpritePoolProfile)))
            {
                AssetDatabase.ImportAsset(path);
                named = AssetDatabase.LoadAssetAtPath<ClassSpritePoolProfile>(path);
            }
        }
        if (named == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Missing asset:\n" + path, "OK");
            classPoolSavedNames = null;
            return;
        }
        if (classPoolProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(classPoolProfile)))
            classPoolProfile = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
        if (classPoolProfile == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Could not ensure live ClassSpritePoolProfile.", "OK");
            return;
        }
        named.RematerializeSpritesFromPaths();
        Undo.RecordObject(classPoolProfile, "Load Named Class Pool Profile");
        CopyClassPoolLists(named, classPoolProfile);
        PersistClassPoolProfile("LoadNamedPool:" + name);
        classPoolSaveName = name;
        Debug.Log("[DemonKnight] Load Pool Profile (BODY) ← " + path + " → SoftPromote Persist live Resources.");
    }

    void SaveNamedLegendPoolProfile()
    {
        if (legendPewProfile == null) return;
        string name = SanitizePoolProfileName(legendPoolSaveName);
        if (string.IsNullOrEmpty(name))
        {
            EditorUtility.DisplayDialog("Save Pool Profile", "Enter a name for this FACE pool.", "OK");
            return;
        }
        PersistLegendPewProfile("SaveNamedPool:" + name);
        EnsureArchitectPoolsFolder(ArchitectPoolsFaceFolder);
        string dest = ArchitectPoolsFaceFolder + "/" + name + ".asset";
        var named = EnsureNamedPoolAssetAtPath<LegendPewPortraitProfile>(dest);
        if (named == null)
        {
            Debug.LogError("[DemonKnight] Save Pool Profile FAILED (FACE) → " + dest);
            EditorUtility.DisplayDialog("Save Pool Profile", "Could not create:\n" + dest, "OK");
            return;
        }
        CopyLegendPewLists(legendPewProfile, named);
        SyncLegendPewAssetPaths(named);
        named.name = name;
        EditorUtility.SetDirty(named);
        FinalizeNamedPoolSave(
            dest, name, ArchitectPoolsFaceFolder, "t:LegendPewPortraitProfile",
            ref legendPoolSavedNames, ref legendPoolLoadIndex, ref legendPoolSaveName);
        EditorUtility.DisplayDialog(
            "Save Pool Profile",
            "Saved FACE pool as '" + name + "'.\n\n" + dest + "\n\nLive Resources profile SoftPromoted for Play.",
            "OK");
    }

    void LoadNamedLegendPoolProfile(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        string path = ArchitectPoolsFaceFolder + "/" + name + ".asset";
        var named = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(path);
        if (named == null)
        {
            string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
                path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)
                && ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(LegendPewPortraitProfile)))
            {
                AssetDatabase.ImportAsset(path);
                named = AssetDatabase.LoadAssetAtPath<LegendPewPortraitProfile>(path);
            }
        }
        if (named == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Missing asset:\n" + path, "OK");
            legendPoolSavedNames = null;
            return;
        }
        if (legendPewProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(legendPewProfile)))
            legendPewProfile = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
        if (legendPewProfile == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Could not ensure live LegendPewPortraitProfile.", "OK");
            return;
        }
        named.RematerializeSpritesFromPaths();
        Undo.RecordObject(legendPewProfile, "Load Named Legend Face Pool Profile");
        CopyLegendPewLists(named, legendPewProfile);
        PersistLegendPewProfile("LoadNamedPool:" + name);
        legendPoolSaveName = name;
        Debug.Log("[DemonKnight] Load Pool Profile (FACE) ← " + path + " → SoftPromote Persist live Resources.");
    }

    void SaveNamedBattlePoolProfile()
    {
        if (battleGoodEvilProfile == null) return;
        string name = SanitizePoolProfileName(battlePoolSaveName);
        if (string.IsNullOrEmpty(name))
        {
            EditorUtility.DisplayDialog("Save Pool Profile", "Enter a name for this BATTLE pool.", "OK");
            return;
        }
        PersistBattleGoodEvilProfile("SaveNamedPool:" + name);
        EnsureArchitectPoolsFolder(ArchitectPoolsBattleFolder);
        string dest = ArchitectPoolsBattleFolder + "/" + name + ".asset";
        var named = EnsureNamedPoolAssetAtPath<BattleGoodEvilSpritePoolProfile>(dest);
        if (named == null)
        {
            Debug.LogError("[DemonKnight] Save Pool Profile FAILED (BATTLE) → " + dest);
            EditorUtility.DisplayDialog("Save Pool Profile", "Could not create:\n" + dest, "OK");
            return;
        }
        CopyBattleGoodEvilLists(battleGoodEvilProfile, named);
        SyncBattleGoodEvilAssetPaths(named);
        named.name = name;
        EditorUtility.SetDirty(named);
        FinalizeNamedPoolSave(
            dest, name, ArchitectPoolsBattleFolder, "t:BattleGoodEvilSpritePoolProfile",
            ref battlePoolSavedNames, ref battlePoolLoadIndex, ref battlePoolSaveName);
        EditorUtility.DisplayDialog(
            "Save Pool Profile",
            "Saved BATTLE pool as '" + name + "'.\n\n" + dest + "\n\nLive Resources profile SoftPromoted for Play.",
            "OK");
    }

    /// <summary>
    /// Create or reopen a named pool .asset at exactly {folder}/{sanitizedName}.asset.
    /// Missing Script / multi-class GameDataTypes: Type.GetType CreateInstance + YAML m_Script fileID remap.
    /// tip: fix-assets-wipe-each-play — never CreateInstance / delete mid-compile.
    /// </summary>
    static T EnsureNamedPoolAssetAtPath<T>(string dest) where T : ScriptableObject
    {
        if (string.IsNullOrEmpty(dest)) return null;
        var existing = AssetDatabase.LoadAssetAtPath<T>(dest);
        if (existing != null) return existing;

        string full = Path.Combine(
            Directory.GetParent(Application.dataPath)!.FullName,
            dest.Replace('/', Path.DirectorySeparatorChar));

        // Path occupied by wrong/missing script → remap YAML fileID first (preserve if possible).
        if (File.Exists(full))
        {
            if (ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(T)))
            {
                AssetDatabase.ImportAsset(dest);
                existing = AssetDatabase.LoadAssetAtPath<T>(dest);
                if (existing != null) return existing;
            }
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                Debug.LogWarning(
                    "[DemonKnight] EnsureNamedPoolAssetAtPath deferred during compile: " + dest);
                return null;
            }
            AssetDatabase.DeleteAsset(dest);
            try { if (File.Exists(full)) File.Delete(full); } catch { /* ignore */ }
            try { if (File.Exists(full + ".meta")) File.Delete(full + ".meta"); } catch { /* ignore */ }
        }
        else if (!string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(dest)))
        {
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
                return null;
            AssetDatabase.DeleteAsset(dest);
        }

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            Debug.LogWarning(
                "[DemonKnight] EnsureNamedPoolAssetAtPath CreateInstance skipped during compile: "
                + typeof(T).Name);
            return null;
        }

        // CreateInstance via Type.GetType for multi-class GameDataTypes MonoScript fileID.
        T created = ArthurianStageLayoutProfileEnsure.CreateNamedPoolInstance<T>();
        if (created == null)
        {
            Debug.LogError(
                "[DemonKnight] EnsureNamedPoolAssetAtPath CreateInstance failed for "
                + typeof(T).Name + " @ " + dest);
            return null;
        }
        AssetDatabase.CreateAsset(created, dest);
        AssetDatabase.SaveAssets();

        var loaded = AssetDatabase.LoadAssetAtPath<T>(dest);
        if (loaded == null && File.Exists(full))
        {
            if (ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(T)))
            {
                AssetDatabase.ImportAsset(dest);
                loaded = AssetDatabase.LoadAssetAtPath<T>(dest);
            }
        }
        if (loaded == null)
        {
            Debug.LogError(
                "[DemonKnight] Named pool Missing Script after create: " + dest
                + " (type " + typeof(T).Name + "). Check GameDataTypes MonoScript fileID.");
        }
        else
        {
            Debug.Log("[DemonKnight] EnsureNamedPoolAssetAtPath OK → " + dest);
        }
        return loaded ?? created;
    }

    void LoadNamedBattlePoolProfile(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        string path = ArchitectPoolsBattleFolder + "/" + name + ".asset";
        var named = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(path);
        if (named == null)
        {
            string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
                path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)
                && ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(BattleGoodEvilSpritePoolProfile)))
            {
                AssetDatabase.ImportAsset(path);
                named = AssetDatabase.LoadAssetAtPath<BattleGoodEvilSpritePoolProfile>(path);
            }
        }
        if (named == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Missing asset:\n" + path, "OK");
            battlePoolSavedNames = null;
            return;
        }
        if (battleGoodEvilProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(battleGoodEvilProfile)))
            battleGoodEvilProfile = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
        if (battleGoodEvilProfile == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Could not ensure live BattleGoodEvilSpritePoolProfile.", "OK");
            return;
        }
        named.RematerializeSpritesFromPaths();
        Undo.RecordObject(battleGoodEvilProfile, "Load Named Battle Pool Profile");
        CopyBattleGoodEvilLists(named, battleGoodEvilProfile);
        PersistBattleGoodEvilProfile("LoadNamedPool:" + name);
        battlePoolSaveName = name;
        Debug.Log("[DemonKnight] Load Pool Profile (BATTLE) ← " + path + " → SoftPromote Persist live Resources.");
    }

    // ── Named Save / Load Stage Layout Profile (tip fix-stage-placer-profiles) ──

    void SaveNamedStageLayoutProfile()
    {
        if (stageProfile == null) return;
        string name = SanitizePoolProfileName(stageLayoutSaveName);
        if (string.IsNullOrEmpty(name))
        {
            EditorUtility.DisplayDialog("Save Profile", "Enter a name for this Stage Layout profile.", "OK");
            return;
        }
        PersistStageProfile("SaveNamedStage:" + name);
        EnsureArchitectPoolsFolder(ArchitectPoolsStageFolder);
        string dest = ArchitectPoolsStageFolder + "/" + name + ".asset";
        var named = EnsureNamedPoolAssetAtPath<StageLayoutProfile>(dest);
        if (named == null)
        {
            Debug.LogError("[DemonKnight] Save Profile FAILED (STAGE) → " + dest);
            EditorUtility.DisplayDialog("Save Profile", "Could not create:\n" + dest, "OK");
            return;
        }
        CopyStageSlots(stageProfile, named);
        named.name = name;
        EditorUtility.SetDirty(named);
        FinalizeNamedPoolSave(
            dest, name, ArchitectPoolsStageFolder, "t:StageLayoutProfile",
            ref stageLayoutSavedNames, ref stageLayoutLoadIndex, ref stageLayoutSaveName);
        Debug.Log("[DemonKnight] Save Profile (STAGE) path → " + dest
                  + " → SoftPromote Persist live Resources.");
        EditorUtility.DisplayDialog(
            "Save Profile",
            "Saved Stage Layout as '" + name + "'.\n\n" + dest
            + "\n\nLive Resources StageLayoutProfile SoftPromoted for Play.",
            "OK");
    }

    void LoadNamedStageLayoutProfile(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        string path = ArchitectPoolsStageFolder + "/" + name + ".asset";
        var named = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(path);
        if (named == null)
        {
            string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
                path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)
                && ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(StageLayoutProfile)))
            {
                AssetDatabase.ImportAsset(path);
                named = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(path);
            }
        }
        if (named == null)
        {
            EditorUtility.DisplayDialog("Load Profile", "Missing asset:\n" + path, "OK");
            stageLayoutSavedNames = null;
            return;
        }
        if (stageProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(stageProfile)))
            stageProfile = ArthurianStageLayoutProfileEnsure.EnsureAsset();
        if (stageProfile == null)
        {
            EditorUtility.DisplayDialog("Load Profile", "Could not ensure live StageLayoutProfile.", "OK");
            return;
        }
        named.RematerializeSpritesFromPaths();
        Undo.RecordObject(stageProfile, "Load Named Stage Layout Profile");
        CopyStageSlots(named, stageProfile);
        PersistStageProfile("LoadNamedStage:" + name);
        stageLayoutSaveName = name;
        Debug.Log("[DemonKnight] Load Profile (STAGE) ← " + path + " → SoftPromote Persist live Resources.");
        Repaint();
    }

    static void CopyClassPoolLists(ClassSpritePoolProfile from, ClassSpritePoolProfile to)
    {
        if (from == null || to == null) return;
        from.EnsureLists();
        to.EnsureLists();
        to.peasantSprites = new List<Sprite>(from.peasantSprites);
        to.warriorSprites = new List<Sprite>(from.warriorSprites);
        to.knightSprites = new List<Sprite>(from.knightSprites);
        to.peasantAssetPaths = new List<string>(from.peasantAssetPaths);
        to.warriorAssetPaths = new List<string>(from.warriorAssetPaths);
        to.knightAssetPaths = new List<string>(from.knightAssetPaths);
    }

    static void CopyLegendPewLists(LegendPewPortraitProfile from, LegendPewPortraitProfile to)
    {
        if (from == null || to == null) return;
        from.EnsureSlotsAndLists();
        to.EnsureSlotsAndLists();
        to.peasantFaceProfiles = new List<Sprite>(from.peasantFaceProfiles);
        to.warriorFaceProfiles = new List<Sprite>(from.warriorFaceProfiles);
        to.knightFaceProfiles = new List<Sprite>(from.knightFaceProfiles);
        to.peasantFaceAssetPaths = new List<string>(from.peasantFaceAssetPaths);
        to.warriorFaceAssetPaths = new List<string>(from.warriorFaceAssetPaths);
        to.knightFaceAssetPaths = new List<string>(from.knightFaceAssetPaths);
        if (from.legendPortraits == null) return;
        to.legendPortraits ??= new List<LegendPortraitEntry>();
        for (int i = 0; i < from.legendPortraits.Count; i++)
        {
            var src = from.legendPortraits[i];
            if (src == null) continue;
            var dest = to.FindLegendEntry(src.unitType);
            if (dest == null)
            {
                dest = new LegendPortraitEntry
                {
                    unitType = src.unitType,
                    displayName = src.displayName,
                    softOptional = src.softOptional
                };
                to.legendPortraits.Add(dest);
            }
            dest.facePortrait = src.facePortrait;
            dest.assetPath = src.assetPath;
            dest.displayName = src.displayName;
            dest.softOptional = src.softOptional;
        }
    }

    static void SyncClassPoolAssetPaths(ClassSpritePoolProfile p)
    {
        if (p == null) return;
        p.EnsureLists();
        SyncPathList(p.peasantSprites, p.peasantAssetPaths);
        SyncPathList(p.warriorSprites, p.warriorAssetPaths);
        SyncPathList(p.knightSprites, p.knightAssetPaths);
    }

    static void SyncLegendPewAssetPaths(LegendPewPortraitProfile p)
    {
        if (p == null) return;
        p.EnsureSlotsAndLists();
        SyncPathList(p.peasantFaceProfiles, p.peasantFaceAssetPaths);
        SyncPathList(p.warriorFaceProfiles, p.warriorFaceAssetPaths);
        SyncPathList(p.knightFaceProfiles, p.knightFaceAssetPaths);
        if (p.legendPortraits == null) return;
        for (int i = 0; i < p.legendPortraits.Count; i++)
        {
            var e = p.legendPortraits[i];
            if (e == null) continue;
            // Keep assetPath backup when face is temporarily Missing — never wipe.
            if (e.facePortrait == null) continue;
            string ap = AssetDatabase.GetAssetPath(e.facePortrait);
            if (!string.IsNullOrEmpty(ap)) e.assetPath = ap;
        }
    }

    static void SyncPathList(List<Sprite> sprites, List<string> paths)
    {
        if (sprites == null || paths == null) return;
        while (paths.Count < sprites.Count) paths.Add("");
        // Keep path backups for trailing Missing slots — do not Truncate paths below sprites.
        // Only trim paths when sprites were intentionally removed (shorter list).
        if (paths.Count > sprites.Count)
            paths.RemoveRange(sprites.Count, paths.Count - sprites.Count);
        for (int i = 0; i < sprites.Count; i++)
        {
            // CRITICAL: never wipe path backups when sprite is temporarily Missing
            // (reimport / Force Sync). RematerializeSpritesFromPaths restores from paths.
            if (sprites[i] == null) continue;
            string ap = AssetDatabase.GetAssetPath(sprites[i]);
            if (string.IsNullOrEmpty(ap)) continue;
            // tip: fix-architect-pool-load-list — SoftPromote writes Resources path backups
            // while keeping live ObjectField sprites outside Resources. Do not overwrite a
            // Resources path with the non-Resources live asset path (that wiped pools on exit).
            if (!string.IsNullOrEmpty(paths[i])
                && paths[i].IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0
                && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) < 0)
                continue;
            paths[i] = ap;
        }
    }

    static int CountNonEmptyPaths(List<string> paths)
    {
        if (paths == null) return 0;
        int n = 0;
        for (int i = 0; i < paths.Count; i++)
            if (!string.IsNullOrEmpty(paths[i])) n++;
        return n;
    }

    static void CopyStageSlots(StageLayoutProfile from, StageLayoutProfile to)
    {
        if (from == null || to == null) return;
        to.churchPewSlots = CloneSlots(from.churchPewSlots);
        to.playerBattleSlots = CloneSlots(from.playerBattleSlots);
        to.enemyBattleSlots = CloneSlots(from.enemyBattleSlots);
        to.parallaxLayers = CloneParallaxLayers(from.parallaxLayers);
        to.enableRainFX = from.enableRainFX;
        to.enableLightningFlashes = from.enableLightningFlashes;
        to.enableCandleFlicker = from.enableCandleFlicker;
        // tip: battleground-yellow-boxes — SoftPromote Persist copies debug candle SoftQuad flag.
        to.showDebugCandleSprites = from.showDebugCandleSprites;
        // tip: fix-stage-placer-profiles — layout prefs SoftPromote with named Save/Load.
        to.churchHitboxSize = from.churchHitboxSize;
        to.churchSpriteScale = from.churchSpriteScale;
        to.churchSeatGap = from.churchSeatGap;
        to.churchSeatSpreadMul = from.churchSeatSpreadMul;
        // tip: fix-assets-wipe-each-play — battle aisle/spacing SoftPromote with Save/Load.
        to.battleAisleGap = from.battleAisleGap;
        to.battleSeatGap = from.battleSeatGap;
        to.battleDepthGap = from.battleDepthGap;
        to.battleLayoutVersion = from.battleLayoutVersion;
        // tip: fix-battle-facing-apply — SoftPromote named Save/Load + stand-in→disk must copy facing.
        to.battleGoodFaceEast = from.battleGoodFaceEast;
        to.battleEvilFaceEast = from.battleEvilFaceEast;
        to.EnsureSlotCounts();
    }

    static List<SlotTransformConfig> CloneSlots(List<SlotTransformConfig> src)
    {
        var list = new List<SlotTransformConfig>();
        if (src == null) return list;
        for (int i = 0; i < src.Count; i++)
        {
            var s = src[i];
            if (s == null) { list.Add(null); continue; }
            list.Add(new SlotTransformConfig
            {
                slotNumber = s.slotNumber,
                position = s.position,
                scale = s.scale,
                aspectMultiplier = s.aspectMultiplier,
                sortingOrder = s.sortingOrder,
                bonusHP = s.bonusHP,
                bonusATK = s.bonusATK,
                bonusSPD = s.bonusSPD,
                previewOrOverrideSprite = s.previewOrOverrideSprite,
                previewAssetPath = s.previewAssetPath,
                assignedCharacterId = s.assignedCharacterId
            });
        }
        return list;
    }

    static List<StageParallaxLayer> CloneParallaxLayers(List<StageParallaxLayer> src)
    {
        var list = new List<StageParallaxLayer>();
        if (src == null) return list;
        for (int i = 0; i < src.Count; i++)
        {
            var l = src[i];
            if (l == null) { list.Add(null); continue; }
            list.Add(new StageParallaxLayer
            {
                layerName = l.layerName,
                layerSprite = l.layerSprite,
                sortingOrder = l.sortingOrder,
                scrollSpeed = l.scrollSpeed,
                swayAmplitude = l.swayAmplitude,
                swayFrequency = l.swayFrequency,
                layerTint = l.layerTint
            });
        }
        return list;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 1 — Sheet Splicer & Animation Builder (+ Interactive Manual Box Splicer)
    // ═══════════════════════════════════════════════════════════════════════

    void DrawSplicerTab()
    {
        EditorGUILayout.HelpBox(
            "Drop a sprite sheet → Auto-Prepare → crop with Manual Box (default), Grid, or Auto-Island → " +
            "Save Splices / Create Animation Clip (single Sprite category). Manual: LMB drag green boxes; select gold + handles.",
            MessageType.Info);

        sheetTexture = (Texture2D)EditorGUILayout.ObjectField(
            "Sprite Sheet  ·  Suggested art 1024×1024 px or larger grid", sheetTexture, typeof(Texture2D), false);
        EditorGUILayout.LabelField("Category", SpriteCategory);
        EditorGUILayout.HelpBox(
            "One sprite category only — crop/export full sprites (no body / outfit / head layers).",
            MessageType.None);
        if (string.IsNullOrEmpty(targetExportFolder))
            SyncDefaultExportFolder();
        targetLibrary = (ModularSpriteLibrary)EditorGUILayout.ObjectField(
            "ModularSpriteLibrary", targetLibrary, typeof(ModularSpriteLibrary), false);
        targetExportFolder = EditorGUILayout.TextField("Target Export Folder", targetExportFolder);
        EditorGUILayout.LabelField($"Default: {DefaultExportFolder}", EditorStyles.miniLabel);
        sliceOutputFolder = EditorGUILayout.TextField("Working Slice Folder", sliceOutputFolder);
        keyColor = EditorGUILayout.ColorField("Key Color", keyColor);
        keyTolerance = EditorGUILayout.Slider("Key Tolerance", keyTolerance, 0f, 64f);

        EditorGUILayout.Space(4);
        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(cropTool == CropToolMode.ManualBox, "Manual Box Crop", EditorStyles.toolbarButton))
            cropTool = CropToolMode.ManualBox;
        if (GUILayout.Toggle(cropTool == CropToolMode.GridCrop, "Grid Crop", EditorStyles.toolbarButton))
            cropTool = CropToolMode.GridCrop;
        if (GUILayout.Toggle(cropTool == CropToolMode.AutoIsland, "Auto-Island Crop", EditorStyles.toolbarButton))
            cropTool = CropToolMode.AutoIsland;
        EditorGUILayout.EndHorizontal();

        EditorGUI.BeginDisabledGroup(sheetTexture == null);
        if (GUILayout.Button("Auto-Prepare Sheet", GUILayout.Height(28)))
            AutoPrepareSheet();
        EditorGUI.EndDisabledGroup();

        if (cropTool == CropToolMode.ManualBox)
            DrawManualBoxSplicer();
        else if (cropTool == CropToolMode.GridCrop)
            DrawGridCropControls();
        else
            DrawIslandCropControls();

        DrawCroppedFramePicker();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Create Animation Clip", EditorStyles.boldLabel);
        clipName = EditorGUILayout.TextField("Clip Name (Idle/Attack/Hit/Death)", clipName);
        clipFps = EditorGUILayout.Slider("FPS", clipFps, 1f, 24f);
        clipLoop = EditorGUILayout.Toggle("Loop", clipLoop);

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Save Splices — Chroma Key", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        saveChromaKey = EditorGUILayout.ColorField("Chroma Key", saveChromaKey);
        if (GUILayout.Button("#FF00FF", GUILayout.Width(70)))
            saveChromaKey = MagentaChromaKey;
        EditorGUILayout.EndHorizontal();
        autoDetectCornerColor = EditorGUILayout.ToggleLeft(
            "Auto-Detect Corner Color (overrides key from sheet/frame corners)", autoDetectCornerColor);
        colorTolerance = EditorGUILayout.Slider("Color Tolerance", colorTolerance, 0.01f, 0.65f);
        defringeMagentaEdges = EditorGUILayout.ToggleLeft(
            "Defringe Magenta Edges (after key → Color.clear)", defringeMagentaEdges);
        if (defringeMagentaEdges)
            defringePasses = EditorGUILayout.IntSlider("Defringe Passes", defringePasses, 1, 4);

        int selectedCount = CountSelectedFrames();
        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginDisabledGroup(selectedCount == 0);
        if (GUILayout.Button($"Save Splices to Folder ({selectedCount})", GUILayout.Height(36)))
            SaveSplicesToFolder();
        EditorGUI.EndDisabledGroup();
        EditorGUI.BeginDisabledGroup(selectedCount == 0 || targetLibrary == null);
        if (GUILayout.Button($"Create Animation Clip ({selectedCount} frames) → Register Library", GUILayout.Height(36)))
            CreateAndRegisterClip();
        EditorGUI.EndDisabledGroup();
        EditorGUILayout.EndHorizontal();
        if (GUILayout.Button("Re-bake Existing Splices (chroma + alpha)", GUILayout.Height(28)))
            RebakeExistingSplicesInExportFolder();

        EditorGUILayout.Space(8);
        DrawTab1ChurchPewPreview();

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Play library (single Sprite)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Sprite Library → Resources", GUILayout.Height(28)))
        {
            string report = ClearPaperdollLibraryLocal();
            EditorUtility.DisplayDialog(
                "Sprite Library Saved",
                report + "\n\nStop Play → New Game. Bind: outfit=NULL head=NULL.\n"
                + "StageLayoutProfile is pew/battle slots only — not required for sprites.",
                "OK");
        }
        if (GUILayout.Button("Clear Paperdoll Layers", GUILayout.Height(28)))
        {
            string report = ClearPaperdollLibraryLocal();
            EditorUtility.DisplayDialog("Paperdoll Cleared", report, "OK");
        }
        EditorGUILayout.EndHorizontal();

        if (targetLibrary != null && targetLibrary.animClips != null && targetLibrary.animClips.Count > 0)
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField($"Registered clips: {targetLibrary.animClips.Count}", EditorStyles.miniLabel);
            for (int i = 0; i < Mathf.Min(12, targetLibrary.animClips.Count); i++)
            {
                var e = targetLibrary.animClips[i];
                if (e?.clip == null) continue;
                EditorGUILayout.LabelField(
                    $"  [{e.category}] {e.clip.clipName} · {e.clip.FrameCount}f @ {e.clip.framesPerSecond:0.#}fps " +
                    (e.clip.loop ? "loop" : "once"),
                    EditorStyles.miniLabel);
            }
        }
    }

    void DrawGridCropControls()
    {
        EditorGUILayout.BeginHorizontal();
        cellWidth = Mathf.Max(4, EditorGUILayout.IntField("Cell Width", cellWidth));
        cellHeight = Mathf.Max(4, EditorGUILayout.IntField("Cell Height", cellHeight));
        EditorGUILayout.EndHorizontal();
        EditorGUI.BeginDisabledGroup(sheetTexture == null);
        if (GUILayout.Button("Grid Crop", GUILayout.Height(32)))
            RunGridCrop();
        EditorGUI.EndDisabledGroup();
    }

    void DrawIslandCropControls()
    {
        EditorGUI.BeginDisabledGroup(sheetTexture == null);
        if (GUILayout.Button("Auto-Island Crop", GUILayout.Height(32)))
            RunIslandCrop();
        EditorGUI.EndDisabledGroup();
    }

    void DrawManualBoxSplicer()
    {
        Event ke = Event.current;
        if (ke.type == EventType.KeyDown
            && (ke.keyCode == KeyCode.Delete || ke.keyCode == KeyCode.Backspace)
            && selectedBox >= 0
            && !(EditorGUIUtility.editingTextField))
        {
            RemoveSelectedBox();
            ke.Use();
        }

        EditorGUILayout.LabelField("Interactive Manual Box Splicer", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Scroll-wheel zoom · MMB/Alt+LMB pan · LMB drag empty area = new green box · " +
            "Click box = gold select · drag body move · 8×8 corner/edge handles resize · " +
            "Delete/Backspace removes selection.",
            MessageType.None);

        EditorGUILayout.BeginHorizontal();
        sheetZoom = EditorGUILayout.Slider("Zoom", sheetZoom, 0.25f, 8f);
        if (GUILayout.Button("Fit", GUILayout.Width(40)))
        {
            sheetZoom = 1f;
            sheetPan = Vector2.zero;
        }
        EditorGUILayout.EndHorizontal();

        DrawManualBoxCanvas();

        // Selection inspector: X/Y/W/H + Pivot
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"Boxes: {manualBoxes.Count}", GUILayout.Width(80));
        if (GUILayout.Button("Remove Selected", GUILayout.Width(120)))
            RemoveSelectedBox();
        if (GUILayout.Button("Clear All", GUILayout.Width(80)))
        {
            manualBoxes.Clear();
            selectedBox = -1;
            Repaint();
        }
        EditorGUILayout.EndHorizontal();

        boxPivot = (BoxPivotMode)EditorGUILayout.EnumPopup("Pivot", boxPivot);
        if (boxPivot == BoxPivotMode.Custom)
            customPivot = EditorGUILayout.Vector2Field("Custom Pivot (0–1)", customPivot);

        if (selectedBox >= 0 && selectedBox < manualBoxes.Count)
        {
            var r = manualBoxes[selectedBox];
            EditorGUI.BeginChangeCheck();
            int x = EditorGUILayout.IntField("X", r.x);
            int y = EditorGUILayout.IntField("Y", r.y);
            int w = Mathf.Max(1, EditorGUILayout.IntField("W", r.width));
            int h = Mathf.Max(1, EditorGUILayout.IntField("H", r.height));
            if (EditorGUI.EndChangeCheck() && sheetTexture != null)
            {
                r = ClampBox(new RectInt(x, y, w, h), sheetTexture.width, sheetTexture.height);
                manualBoxes[selectedBox] = r;
            }
        }
        else
        {
            EditorGUILayout.HelpBox("No box selected — drag on the preview to draw one.", MessageType.None);
        }

        EditorGUI.BeginDisabledGroup(sheetTexture == null || manualBoxes.Count == 0);
        if (GUILayout.Button("Slice Manual Boxes → Point Sprites", GUILayout.Height(34)))
            SliceManualBoxes();
        EditorGUI.EndDisabledGroup();
    }

    void DrawManualBoxCanvas()
    {
        float viewH = Mathf.Clamp(position.height * 0.42f, 280f, 520f);
        Rect canvas = GUILayoutUtility.GetRect(10, viewH, GUILayout.ExpandWidth(true), GUILayout.MinHeight(260f));
        DrawCheckerboard(canvas);

        if (sheetTexture == null)
        {
            GUI.Label(canvas, "Assign a Sprite Sheet to preview.", EditorStyles.centeredGreyMiniLabel);
            return;
        }

        Event e = Event.current;
        // Zoom with scroll wheel over canvas
        if (e.type == EventType.ScrollWheel && canvas.Contains(e.mousePosition))
        {
            float old = sheetZoom;
            sheetZoom = Mathf.Clamp(sheetZoom * (e.delta.y > 0 ? 0.9f : 1.1f), 0.25f, 8f);
            // Zoom toward cursor
            Vector2 local = e.mousePosition - canvas.center - sheetPan;
            sheetPan += local * (1f - sheetZoom / old);
            e.Use();
            Repaint();
        }

        Rect texRect = SheetDrawRect(canvas);
        GUI.DrawTexture(texRect, sheetTexture, ScaleMode.StretchToFill, true);

        // Draw boxes (texture y-up → GUI y-down)
        for (int i = 0; i < manualBoxes.Count; i++)
        {
            Rect gr = TexToGui(manualBoxes[i], texRect);
            bool sel = i == selectedBox;
            Color fill = sel ? new Color(1f, 0.85f, 0.15f, 0.18f) : new Color(0.2f, 0.95f, 0.35f, 0.12f);
            Color edge = sel ? new Color(1f, 0.85f, 0.15f, 1f) : new Color(0.25f, 0.95f, 0.4f, 1f);
            EditorGUI.DrawRect(gr, fill);
            DrawRectOutline(gr, edge, sel ? 2f : 1.5f);
            GUI.Label(new Rect(gr.x + 2f, gr.y + 1f, 40f, 14f), i.ToString(), EditorStyles.miniBoldLabel);
            if (sel)
                DrawBoxHandles(gr);
        }

        // Live rubber-band while drawing
        if (boxDrawing && e.type == EventType.Repaint)
        {
            Vector2Int cur = GuiToTex(e.mousePosition, texRect, sheetTexture.width, sheetTexture.height);
            RectInt live = ClampBox(RectFromCorners(boxDragStartTex, cur), sheetTexture.width, sheetTexture.height);
            DrawRectOutline(TexToGui(live, texRect), new Color(0.3f, 1f, 0.45f, 0.9f), 1.5f);
        }

        HandleManualBoxInput(canvas, texRect, e);
    }

    void HandleManualBoxInput(Rect canvas, Rect texRect, Event e)
    {
        if (!canvas.Contains(e.mousePosition) && e.type != EventType.MouseDrag && e.type != EventType.MouseUp)
            return;

        // Pan: MMB or Alt+LMB
        if (e.type == EventType.MouseDown && (e.button == 2 || (e.button == 0 && e.alt)))
        {
            sheetDraggingPan = true;
            e.Use();
        }
        if (sheetDraggingPan && e.type == EventType.MouseDrag)
        {
            sheetPan += e.delta;
            e.Use();
            Repaint();
        }
        if (sheetDraggingPan && e.type == EventType.MouseUp)
        {
            sheetDraggingPan = false;
            e.Use();
        }
        if (e.alt) return;

        Vector2Int texPt = GuiToTex(e.mousePosition, texRect, sheetTexture.width, sheetTexture.height);

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            // Resize handle on selection?
            if (selectedBox >= 0 && selectedBox < manualBoxes.Count)
            {
                Rect gr = TexToGui(manualBoxes[selectedBox], texRect);
                int h = HitHandle(gr, e.mousePosition);
                if (h >= 0)
                {
                    boxResizing = true;
                    resizeHandle = h;
                    boxDragOrig = manualBoxes[selectedBox];
                    boxDragStartTex = texPt;
                    e.Use();
                    Repaint();
                    return;
                }
            }

            // Hit existing box?
            int hit = HitBox(texPt);
            if (hit >= 0)
            {
                selectedBox = hit;
                boxMoving = true;
                boxDragOrig = manualBoxes[hit];
                boxDragStartTex = texPt;
                e.Use();
                Repaint();
                return;
            }

            // Start new box
            selectedBox = -1;
            boxDrawing = true;
            boxDragStartTex = texPt;
            e.Use();
            Repaint();
        }

        if (e.type == EventType.MouseDrag && e.button == 0)
        {
            if (boxResizing && selectedBox >= 0)
            {
                manualBoxes[selectedBox] = ResizeBox(boxDragOrig, resizeHandle, texPt,
                    sheetTexture.width, sheetTexture.height);
                e.Use();
                Repaint();
            }
            else if (boxMoving && selectedBox >= 0)
            {
                int dx = texPt.x - boxDragStartTex.x;
                int dy = texPt.y - boxDragStartTex.y;
                var r = boxDragOrig;
                r.x += dx;
                r.y += dy;
                manualBoxes[selectedBox] = ClampBox(r, sheetTexture.width, sheetTexture.height);
                e.Use();
                Repaint();
            }
            else if (boxDrawing)
            {
                e.Use();
                Repaint();
            }
        }

        if (e.type == EventType.MouseUp && e.button == 0)
        {
            if (boxDrawing)
            {
                RectInt live = ClampBox(RectFromCorners(boxDragStartTex, texPt),
                    sheetTexture.width, sheetTexture.height);
                if (live.width >= 2 && live.height >= 2)
                {
                    manualBoxes.Add(live);
                    selectedBox = manualBoxes.Count - 1;
                }
                boxDrawing = false;
                e.Use();
                Repaint();
            }
            if (boxMoving || boxResizing)
            {
                boxMoving = false;
                boxResizing = false;
                resizeHandle = -1;
                e.Use();
            }
        }
    }

    Rect SheetDrawRect(Rect canvas)
    {
        float tw = sheetTexture.width * sheetZoom;
        float th = sheetTexture.height * sheetZoom;
        return new Rect(
            canvas.center.x - tw * 0.5f + sheetPan.x,
            canvas.center.y - th * 0.5f + sheetPan.y,
            tw, th);
    }

    Rect TexToGui(RectInt tex, Rect drawRect)
    {
        float ux = drawRect.width / Mathf.Max(1f, sheetTexture.width);
        float uy = drawRect.height / Mathf.Max(1f, sheetTexture.height);
        float x = drawRect.x + tex.x * ux;
        float y = drawRect.y + (sheetTexture.height - tex.y - tex.height) * uy;
        return new Rect(x, y, tex.width * ux, tex.height * uy);
    }

    Vector2Int GuiToTex(Vector2 gui, Rect drawRect, int texW, int texH)
    {
        float ux = drawRect.width / Mathf.Max(1f, texW);
        float uy = drawRect.height / Mathf.Max(1f, texH);
        int x = Mathf.RoundToInt((gui.x - drawRect.x) / ux);
        int yFromTop = Mathf.RoundToInt((gui.y - drawRect.y) / uy);
        int y = texH - yFromTop;
        return new Vector2Int(Mathf.Clamp(x, 0, texW), Mathf.Clamp(y, 0, texH));
    }

    void DrawBoxHandles(Rect gr)
    {
        for (int i = 0; i < 8; i++)
        {
            Rect h = HandleRect(gr, i);
            EditorGUI.DrawRect(h, new Color(1f, 0.9f, 0.2f, 1f));
            DrawRectOutline(h, Color.black, 1f);
        }
    }

    static Rect HandleRect(Rect gr, int handle)
    {
        float hx = HandlePx, hy = HandlePx;
        Vector2 c = gr.center;
        switch (handle)
        {
            case 0: return new Rect(gr.xMin - hx * 0.5f, gr.yMin - hy * 0.5f, hx, hy); // NW
            case 1: return new Rect(c.x - hx * 0.5f, gr.yMin - hy * 0.5f, hx, hy); // N
            case 2: return new Rect(gr.xMax - hx * 0.5f, gr.yMin - hy * 0.5f, hx, hy); // NE
            case 3: return new Rect(gr.xMax - hx * 0.5f, c.y - hy * 0.5f, hx, hy); // E
            case 4: return new Rect(gr.xMax - hx * 0.5f, gr.yMax - hy * 0.5f, hx, hy); // SE
            case 5: return new Rect(c.x - hx * 0.5f, gr.yMax - hy * 0.5f, hx, hy); // S
            case 6: return new Rect(gr.xMin - hx * 0.5f, gr.yMax - hy * 0.5f, hx, hy); // SW
            default: return new Rect(gr.xMin - hx * 0.5f, c.y - hy * 0.5f, hx, hy); // W
        }
    }

    static int HitHandle(Rect gr, Vector2 mouse)
    {
        for (int i = 0; i < 8; i++)
            if (HandleRect(gr, i).Contains(mouse)) return i;
        return -1;
    }

    int HitBox(Vector2Int texPt)
    {
        for (int i = manualBoxes.Count - 1; i >= 0; i--)
            if (manualBoxes[i].Contains(new Vector2Int(texPt.x, texPt.y)))
                return i;
        return -1;
    }

    void RemoveSelectedBox()
    {
        if (selectedBox < 0 || selectedBox >= manualBoxes.Count) return;
        manualBoxes.RemoveAt(selectedBox);
        if (selectedBox >= manualBoxes.Count) selectedBox = manualBoxes.Count - 1;
        Repaint();
    }

    static RectInt RectFromCorners(Vector2Int a, Vector2Int b)
    {
        int x0 = Mathf.Min(a.x, b.x);
        int y0 = Mathf.Min(a.y, b.y);
        int x1 = Mathf.Max(a.x, b.x);
        int y1 = Mathf.Max(a.y, b.y);
        return new RectInt(x0, y0, Mathf.Max(1, x1 - x0), Mathf.Max(1, y1 - y0));
    }

    static RectInt ClampBox(RectInt r, int texW, int texH)
    {
        r.width = Mathf.Max(1, r.width);
        r.height = Mathf.Max(1, r.height);
        r.x = Mathf.Clamp(r.x, 0, Mathf.Max(0, texW - r.width));
        r.y = Mathf.Clamp(r.y, 0, Mathf.Max(0, texH - r.height));
        if (r.xMax > texW) r.width = texW - r.x;
        if (r.yMax > texH) r.height = texH - r.y;
        return r;
    }

    static RectInt ResizeBox(RectInt orig, int handle, Vector2Int texPt, int texW, int texH)
    {
        // Handles in GUI space: 0=NW 1=N 2=NE 3=E 4=SE 5=S 6=SW 7=W
        // Texture y-up: GUI-N pulls tex.yMax, GUI-S pulls tex.yMin.
        int x0 = orig.xMin, y0 = orig.yMin, x1 = orig.xMax, y1 = orig.yMax;
        switch (handle)
        {
            case 0: x0 = texPt.x; y1 = texPt.y; break;
            case 1: y1 = texPt.y; break;
            case 2: x1 = texPt.x; y1 = texPt.y; break;
            case 3: x1 = texPt.x; break;
            case 4: x1 = texPt.x; y0 = texPt.y; break;
            case 5: y0 = texPt.y; break;
            case 6: x0 = texPt.x; y0 = texPt.y; break;
            case 7: x0 = texPt.x; break;
        }
        return ClampBox(RectFromCorners(new Vector2Int(x0, y0), new Vector2Int(x1, y1)), texW, texH);
    }

    void SliceManualBoxes()
    {
        if (sheetTexture == null || manualBoxes.Count == 0) return;
        string path = AssetDatabase.GetAssetPath(sheetTexture);
        Texture2D readable = LoadReadableCopy(sheetTexture, path);
        if (readable == null)
        {
            EditorUtility.DisplayDialog("Slice Manual Boxes", "Could not read sheet pixels (isReadable?).", "OK");
            return;
        }
        EnsureFolder(sliceOutputFolder);
        string sheetPath = $"{sliceOutputFolder}/{sheetTexture.name}_ManualBoxes.png";
        File.WriteAllBytes(sheetPath, readable.EncodeToPNG());
        AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceUpdate);
        ConfigureManualBoxImporter(sheetPath, new List<RectInt>(manualBoxes), boxPivot, customPivot);
        AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceUpdate);
        LoadFramesFromAsset(sheetPath);
        Debug.Log($"[DemonKnight] Slice Manual Boxes → {croppedFrames.Count} Point sprites @ {sheetPath}");
        EditorUtility.DisplayDialog(
            "Slice Manual Boxes",
            $"Created {croppedFrames.Count} Point sprites from {manualBoxes.Count} boxes.\n"
            + "Select frames below → Create Animation Clip.",
            "OK");
    }

    static void ConfigureManualBoxImporter(
        string assetPath, List<RectInt> boxes, BoxPivotMode pivotMode, Vector2 custom)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;

        SpriteAlignment align;
        Vector2 pivot;
        switch (pivotMode)
        {
            case BoxPivotMode.BottomCenter:
                align = SpriteAlignment.BottomCenter;
                pivot = new Vector2(0.5f, 0f);
                break;
            case BoxPivotMode.Center:
                align = SpriteAlignment.Center;
                pivot = new Vector2(0.5f, 0.5f);
                break;
            default:
                align = SpriteAlignment.Custom;
                pivot = new Vector2(Mathf.Clamp01(custom.x), Mathf.Clamp01(custom.y));
                break;
        }

        var metas = new SpriteMetaData[boxes.Count];
        for (int i = 0; i < boxes.Count; i++)
        {
            var r = boxes[i];
            metas[i] = new SpriteMetaData
            {
                name = Path.GetFileNameWithoutExtension(assetPath) + "_" + i,
                rect = new Rect(r.x, r.y, r.width, r.height),
                alignment = (int)align,
                pivot = pivot
            };
        }
#pragma warning disable CS0618 // TextureImporter.spritesheet — keep until ISpriteEditorDataProvider migrate
        importer.spritesheet = metas;
#pragma warning restore CS0618
        importer.SaveAndReimport();
    }

    static void DrawCheckerboard(Rect rect)
    {
        if (_checkerTex == null)
        {
            _checkerTex = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Repeat,
                hideFlags = HideFlags.HideAndDontSave
            };
            _checkerTex.SetPixels32(new[]
            {
                new Color32(48, 48, 52, 255), new Color32(62, 62, 68, 255),
                new Color32(62, 62, 68, 255), new Color32(48, 48, 52, 255)
            });
            _checkerTex.Apply();
        }
        GUI.DrawTextureWithTexCoords(rect, _checkerTex,
            new Rect(0, 0, rect.width / 16f, rect.height / 16f));
    }

    void DrawCroppedFramePicker()
    {
        if (croppedFrames.Count == 0)
        {
            EditorGUILayout.HelpBox("No cropped frames yet.", MessageType.None);
            return;
        }
        EditorGUILayout.LabelField($"Cropped frames ({croppedFrames.Count}) — click to select", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Select All", GUILayout.Width(90)))
            for (int i = 0; i < frameSelected.Count; i++) frameSelected[i] = true;
        if (GUILayout.Button("Select None", GUILayout.Width(90)))
            for (int i = 0; i < frameSelected.Count; i++) frameSelected[i] = false;
        EditorGUILayout.EndHorizontal();

        const float thumb = 56f;
        int cols = Mathf.Max(1, Mathf.FloorToInt((position.width - 40f) / (thumb + 6f)));
        int row = 0;
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < croppedFrames.Count; i++)
        {
            if (i > 0 && i % cols == 0)
            {
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal();
                row++;
            }
            var sp = croppedFrames[i];
            Rect r = GUILayoutUtility.GetRect(thumb, thumb, GUILayout.Width(thumb), GUILayout.Height(thumb));
            if (sp != null)
                DrawSprite(r, sp, Color.white);
            else
                EditorGUI.DrawRect(r, new Color(0.2f, 0.2f, 0.2f));
            if (frameSelected[i])
                DrawRectOutline(r, new Color(1f, 0.85f, 0.2f, 1f), 2f);
            if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
            {
                frameSelected[i] = !frameSelected[i];
                Event.current.Use();
                Repaint();
            }
            GUI.Label(new Rect(r.x, r.yMax - 14f, r.width, 14f), i.ToString(), EditorStyles.miniLabel);
        }
        EditorGUILayout.EndHorizontal();
    }

    void AutoPrepareSheet()
    {
        if (sheetTexture == null) return;
        string path = AssetDatabase.GetAssetPath(sheetTexture);
        if (string.IsNullOrEmpty(path))
        {
            EditorUtility.DisplayDialog("Auto-Prepare", "Sheet must be a project asset.", "OK");
            return;
        }
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.sRGBTexture = true;
        importer.isReadable = true;
        var settings = new TextureImporterPlatformSettings
        {
            name = "DefaultTexturePlatform",
            overridden = true,
            format = TextureImporterFormat.RGBA32,
            maxTextureSize = 8192,
            textureCompression = TextureImporterCompression.Uncompressed
        };
        importer.SetPlatformTextureSettings(settings);
        importer.SaveAndReimport();

        // Key-out solid background into a _Prepared copy when possible.
        Texture2D readable = LoadReadableCopy(sheetTexture, path);
        if (readable != null)
        {
            Texture2D cleaned = KeyOut(readable, keyColor, keyTolerance);
            EnsureFolder(sliceOutputFolder);
            string outPath = $"{sliceOutputFolder}/{sheetTexture.name}_Prepared.png";
            File.WriteAllBytes(outPath, cleaned.EncodeToPNG());
            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
            ConfigurePreparedImporter(outPath);
            AssetDatabase.ImportAsset(outPath, ImportAssetOptions.ForceUpdate);
            sheetTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(outPath);
            Debug.Log($"[DemonKnight] Auto-Prepare → {outPath}");
        }
        else
        {
            Debug.Log("[DemonKnight] Auto-Prepare importer settings applied (no pixel key-out).");
        }
    }

    void RunGridCrop()
    {
        if (sheetTexture == null) return;
        string path = AssetDatabase.GetAssetPath(sheetTexture);
        Texture2D readable = LoadReadableCopy(sheetTexture, path);
        if (readable == null)
        {
            EditorUtility.DisplayDialog("Grid Crop", "Could not read sheet pixels (isReadable?).", "OK");
            return;
        }
        int cols = Mathf.Max(1, readable.width / cellWidth);
        int rows = Mathf.Max(1, readable.height / cellHeight);
        EnsureFolder(sliceOutputFolder);
        string cleanPath = $"{sliceOutputFolder}/{sheetTexture.name}_Grid.png";
        File.WriteAllBytes(cleanPath, readable.EncodeToPNG());
        AssetDatabase.ImportAsset(cleanPath, ImportAssetOptions.ForceUpdate);
        ConfigureGridImporter(cleanPath, cols, rows, cellWidth, cellHeight);
        AssetDatabase.ImportAsset(cleanPath, ImportAssetOptions.ForceUpdate);
        LoadFramesFromAsset(cleanPath);
        Debug.Log($"[DemonKnight] Grid Crop {cols}×{rows} → {croppedFrames.Count} frames");
    }

    void RunIslandCrop()
    {
        if (sheetTexture == null) return;
        string path = AssetDatabase.GetAssetPath(sheetTexture);
        Texture2D readable = LoadReadableCopy(sheetTexture, path);
        if (readable == null)
        {
            EditorUtility.DisplayDialog("Island Crop", "Could not read sheet pixels.", "OK");
            return;
        }
        Texture2D keyed = KeyOut(readable, keyColor, keyTolerance);
        var islands = FindOpaqueIslands(keyed);
        if (islands.Count == 0)
        {
            EditorUtility.DisplayDialog("Island Crop", "No opaque islands found.", "OK");
            return;
        }
        EnsureFolder(sliceOutputFolder);
        string sheetPath = $"{sliceOutputFolder}/{sheetTexture.name}_Islands.png";
        File.WriteAllBytes(sheetPath, keyed.EncodeToPNG());
        AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceUpdate);
        ConfigureIslandImporter(sheetPath, islands);
        AssetDatabase.ImportAsset(sheetPath, ImportAssetOptions.ForceUpdate);
        LoadFramesFromAsset(sheetPath);
        Debug.Log($"[DemonKnight] Auto-Island Crop → {croppedFrames.Count} islands");
    }

    void LoadFramesFromAsset(string assetPath)
    {
        croppedFrames.Clear();
        frameSelected.Clear();
        var ordered = new List<(int idx, Sprite sp)>();
        foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(assetPath))
        {
            if (obj is Sprite sp)
            {
                int idx = ParseTrailingIndex(sp.name);
                ordered.Add((idx >= 0 ? idx : ordered.Count, sp));
            }
        }
        ordered.Sort((a, b) => a.idx.CompareTo(b.idx));
        foreach (var o in ordered)
        {
            croppedFrames.Add(o.sp);
            frameSelected.Add(true);
        }
        if (croppedFrames.Count == 0)
        {
            var single = AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
            if (single != null)
            {
                croppedFrames.Add(single);
                frameSelected.Add(true);
            }
        }
        Repaint();
    }

    int CountSelectedFrames()
    {
        int n = 0;
        for (int i = 0; i < frameSelected.Count; i++)
            if (frameSelected[i] && i < croppedFrames.Count && croppedFrames[i] != null) n++;
        return n;
    }

    void SyncDefaultExportFolder()
    {
        string cur = (targetExportFolder ?? "").Replace('\\', '/').TrimEnd('/');
        // Migrate old paperdoll category folders → single Sprite export root.
        if (string.IsNullOrEmpty(cur) || cur == SplicedRootFolder || IsLegacyCategoryExportFolder(cur))
            targetExportFolder = DefaultExportFolder;
    }

    static bool IsLegacyCategoryExportFolder(string path)
    {
        if (string.IsNullOrEmpty(path)) return false;
        string n = path.Replace('\\', '/').TrimEnd('/');
        string[] legacy = { "Pose", "Outfit", "Head", "Weapon", "EnemyBoss", SpriteCategory };
        foreach (string c in legacy)
            if (string.Equals(n, $"{SplicedRootFolder}/{c}", StringComparison.OrdinalIgnoreCase))
                return true;
        return false;
    }

    void SaveSplicesToFolder()
    {
        SyncDefaultExportFolder();
        string folder = string.IsNullOrWhiteSpace(targetExportFolder)
            ? DefaultExportFolder
            : targetExportFolder.Replace('\\', '/').TrimEnd('/');
        EnsureFolder(folder);

        var frames = new List<Sprite>();
        for (int i = 0; i < croppedFrames.Count; i++)
        {
            if (i < frameSelected.Count && frameSelected[i] && croppedFrames[i] != null)
                frames.Add(croppedFrames[i]);
        }
        if (frames.Count == 0)
        {
            EditorUtility.DisplayDialog("Save Splices", "Select at least one cropped frame first.", "OK");
            return;
        }

        var saved = new List<Sprite>();
        string baseName = sheetTexture != null ? sheetTexture.name : "splice";
        for (int i = 0; i < frames.Count; i++)
        {
            Sprite src = frames[i];
            string assetPath = $"{folder}/{baseName}_{SpriteCategory}_{i:00}.png";
            Sprite written = WriteSpritePngPointBottomCenter(src, assetPath);
            if (written != null) saved.Add(written);
        }

        if (saved.Count == 0)
        {
            EditorUtility.DisplayDialog("Save Splices", "Failed to write PNGs (readable texture?).", "OK");
            return;
        }

        // Refresh croppedFrames to the exported Point/Bottom-Center sprites.
        croppedFrames.Clear();
        frameSelected.Clear();
        foreach (var sp in saved)
        {
            croppedFrames.Add(sp);
            frameSelected.Add(true);
        }

        RegisterSpritesIntoLibrary(saved);
        RefreshSplicedPalette(force: true);
        Debug.Log($"[DemonKnight] Saved {saved.Count} splices → {folder} + ModularSpriteLibrary");
        string keyDesc = autoDetectCornerColor ? "Auto-Corner" : ColorUtility.ToHtmlStringRGB(saveChromaKey);
        EditorUtility.DisplayDialog(
            "Save Splices to Folder",
            $"Wrote {saved.Count} PNG(s)\n"
            + $"Chroma {keyDesc} tol={colorTolerance:0.00}"
            + (defringeMagentaEdges ? $" + magenta defringe×{defringePasses}" : "") + "\n"
            + "Importer: Sprite / alphaIsTransparency / FromInput / Point / Uncompressed / Bottom-Center\n"
            + $"→ {folder}\nRegistered into ModularSpriteLibrary.",
            "OK");
    }

    /// <summary>
    /// Re-key every PNG under Target Export Folder (default Assets/Art/Spliced/Sprite)
    /// with current chroma/defringe settings and reimport alphaIsTransparency.
    /// </summary>
    void RebakeExistingSplicesInExportFolder()
    {
        SyncDefaultExportFolder();
        string folder = string.IsNullOrWhiteSpace(targetExportFolder)
            ? DefaultExportFolder
            : targetExportFolder.Replace('\\', '/').TrimEnd('/');
        if (!AssetDatabase.IsValidFolder(folder))
        {
            EditorUtility.DisplayDialog("Re-bake Splices", "Folder missing:\n" + folder, "OK");
            return;
        }

        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { folder });
        int ok = 0, miss = 0;
        var saved = new List<Sprite>();
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                continue;
            try
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                if (sp == null)
                {
                    // Ensure sprite import then retry.
                    ConfigureSingleSpritePointBottomCenter(path);
                    sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                }
                if (sp == null) { miss++; continue; }
                Sprite written = WriteSpritePngPointBottomCenter(sp, path);
                if (written != null) { ok++; saved.Add(written); }
                else miss++;
            }
            catch (Exception ex)
            {
                miss++;
                Debug.LogWarning("[DemonKnight] Re-bake miss " + path + ": " + ex.Message);
            }
        }

        if (saved.Count > 0)
            RegisterSpritesIntoLibrary(saved);
        RefreshSplicedPalette(force: true);
        ClearPaperdollLibraryLocal();
        EditorUtility.DisplayDialog(
            "Re-bake Existing Splices",
            $"Re-keyed {ok} PNG(s), miss={miss}\n"
            + $"Chroma tol={colorTolerance:0.00}"
            + (defringeMagentaEdges ? $" + defringe×{defringePasses}" : "") + "\n"
            + "alphaIsTransparency + FromInput baked.\n→ " + folder,
            "OK");
    }

    Sprite WriteSpritePngPointBottomCenter(Sprite src, string assetPath)
    {
        if (src == null || src.texture == null) return null;
        Texture2D readable = ExtractSpriteTexture(src);
        if (readable == null) return null;

        Color key = saveChromaKey;
        if (autoDetectCornerColor)
            key = DetectCornerKeyColor(readable);
        // Always also punch pure #FF00FF when keying (magenta sheets).
        ApplyChromaKeyClearAndDefringe(
            readable, key, colorTolerance, defringeMagentaEdges, defringePasses);

        // EncodeToPNG preserves alpha — bake clear pixels into the file.
        byte[] png = readable.EncodeToPNG();
        UnityEngine.Object.DestroyImmediate(readable);
        if (png == null || png.Length < 32) return null;
        File.WriteAllBytes(assetPath, png);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        ConfigureSingleSpritePointBottomCenter(assetPath);
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    /// <summary>Sample four corners; pick the most saturated / modal corner as chroma key.</summary>
    static Color DetectCornerKeyColor(Texture2D tex)
    {
        if (tex == null) return MagentaChromaKey;
        int w = tex.width, h = tex.height;
        if (w < 1 || h < 1) return MagentaChromaKey;
        Color c0 = tex.GetPixel(0, 0);
        Color c1 = tex.GetPixel(w - 1, 0);
        Color c2 = tex.GetPixel(0, h - 1);
        Color c3 = tex.GetPixel(w - 1, h - 1);
        // Prefer the corner closest to magenta, else average of similar corners.
        Color[] corners = { c0, c1, c2, c3 };
        Color best = c0;
        float bestMagenta = -1f;
        for (int i = 0; i < corners.Length; i++)
        {
            Color c = corners[i];
            float mag = (c.r + c.b) * 0.5f - c.g; // magenta-ness
            if (mag > bestMagenta)
            {
                bestMagenta = mag;
                best = c;
            }
        }
        // If corners agree (within 0.08), average them for a stabler key.
        float agree = 0f;
        for (int i = 0; i < corners.Length; i++)
            agree += ColorRgbDistance(corners[i], best);
        if (agree / 4f < 0.08f)
        {
            best = (c0 + c1 + c2 + c3) * 0.25f;
            best.a = 1f;
        }
        return best;
    }

    /// <summary>
    /// Pixel pass: near-key → Color.clear; optional magenta edge defringe; mutates tex in place.
    /// Stronger defaults: higher tol + multi-pass defringe so sheet BG does not show on pews.
    /// </summary>
    static void ApplyChromaKeyClearAndDefringe(
        Texture2D tex, Color key, float tolerance, bool defringeMagenta, int passes = 2)
    {
        if (tex == null) return;
        int w = tex.width, h = tex.height;
        Color[] pixels = tex.GetPixels();
        float tol = Mathf.Clamp(tolerance, 0.01f, 0.65f);
        float softTol = tol * 1.35f;

        // Pass 1: chroma key → Color.clear (also always clear near #FF00FF + magenta cast).
        for (int i = 0; i < pixels.Length; i++)
        {
            Color p = pixels[i];
            if (p.a < 0.008f) { pixels[i] = Color.clear; continue; }
            float dKey = ColorRgbDistance(p, key);
            float dMag = ColorRgbDistance(p, MagentaChromaKey);
            float magCast = (p.r + p.b) * 0.5f - p.g;
            bool nearKey = dKey <= tol || dMag <= tol;
            // Soft punch: magenta-cast pixels near key range → clear (kills sheet bleed).
            bool softMagenta = magCast > 0.18f && p.r > 0.35f && p.b > 0.35f && p.g < 0.55f
                               && (dKey <= softTol || dMag <= softTol);
            if (nearKey || softMagenta)
                pixels[i] = Color.clear;
        }

        // Pass 2+: defringe magenta edges (semi-magenta pixels next to clear) — multi-pass.
        if (defringeMagenta)
        {
            int n = Mathf.Clamp(passes, 1, 4);
            for (int pass = 0; pass < n; pass++)
            {
                var outPx = (Color[])pixels.Clone();
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;
                        Color p = pixels[i];
                        if (p.a < 0.008f) continue;
                        if (!IsMagentaFringe(p)) continue;
                        if (!HasClearNeighbor(pixels, w, h, x, y)) continue;
                        outPx[i] = DefringeMagentaPixel(p);
                    }
                }
                pixels = outPx;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply(false, false);
    }

    static bool HasClearNeighbor(Color[] pixels, int w, int h, int x, int y)
    {
        for (int dy = -1; dy <= 1; dy++)
        for (int dx = -1; dx <= 1; dx++)
        {
            if (dx == 0 && dy == 0) continue;
            int nx = x + dx, ny = y + dy;
            if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
            if (pixels[ny * w + nx].a < 0.04f) return true;
        }
        return false;
    }

    static bool IsMagentaFringe(Color p)
    {
        // More aggressive: catch faint magenta halo left by soft anti-alias against #FF00FF.
        float mag = (p.r + p.b) * 0.5f - p.g;
        return mag > 0.06f && p.r > 0.18f && p.b > 0.18f;
    }

    static Color DefringeMagentaPixel(Color p)
    {
        float excess = Mathf.Max(0f, Mathf.Min(p.r, p.b) - p.g);
        // Pull toward green channel more aggressively.
        p.r = Mathf.Clamp01(p.r - excess * 1.35f);
        p.b = Mathf.Clamp01(p.b - excess * 1.35f);
        float luma = p.r * 0.3f + p.g * 0.59f + p.b * 0.11f;
        float magLeft = (p.r + p.b) * 0.5f - p.g;
        if (luma < 0.06f || magLeft > 0.22f)
            return Color.clear;
        p.a *= Mathf.Clamp01(1f - excess * 2.2f);
        if (p.a < 0.08f) return Color.clear;
        return p;
    }

    static float ColorRgbDistance(Color a, Color b)
    {
        float dr = a.r - b.r, dg = a.g - b.g, db = a.b - b.b;
        return Mathf.Sqrt(dr * dr + dg * dg + db * db);
    }

    static Texture2D ExtractSpriteTexture(Sprite src)
    {
        if (src == null || src.texture == null) return null;
        Rect tr = src.textureRect;
        int x = Mathf.FloorToInt(tr.x);
        int y = Mathf.FloorToInt(tr.y);
        int w = Mathf.Max(1, Mathf.FloorToInt(tr.width));
        int h = Mathf.Max(1, Mathf.FloorToInt(tr.height));
        string path = AssetDatabase.GetAssetPath(src.texture);
        Texture2D full = null;
        bool madeCopy = false;
        if (src.texture.isReadable)
            full = src.texture;
        else
        {
            full = LoadReadableCopy(src.texture, path);
            madeCopy = full != null;
            if (full == null) return null;
        }
        try
        {
            Color[] pixels = full.GetPixels(x, y, w, h);
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }
        finally
        {
            if (madeCopy && full != null)
                UnityEngine.Object.DestroyImmediate(full);
        }
    }

    static void ConfigureSingleSpritePointBottomCenter(string assetPath)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaSource = TextureImporterAlphaSource.FromInput;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;
        var settings = new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.textureType = TextureImporterType.Sprite;
        settings.spriteMode = (int)SpriteImportMode.Single;
        settings.alphaSource = TextureImporterAlphaSource.FromInput;
        settings.alphaIsTransparency = true;
        settings.filterMode = FilterMode.Point;
        settings.spriteAlignment = (int)SpriteAlignment.BottomCenter;
        settings.spritePivot = new Vector2(0.5f, 0f); // Bottom-Center
        importer.SetTextureSettings(settings);
        importer.SaveAndReimport();
    }

    void RegisterSpritesIntoLibrary(List<Sprite> sprites)
    {
        if (sprites == null || sprites.Count == 0) return;
        EnsureLibraryAsset();
        if (targetLibrary == null) return;
        Undo.RecordObject(targetLibrary, "Register Spliced Sprites");
        foreach (var sp in sprites)
            AssignStaticAppend(sp);

        string name = string.IsNullOrWhiteSpace(clipName) ? SpriteAnimClip.Idle : clipName.Trim();
        var clip = new SpriteAnimClip
        {
            clipName = name,
            framesPerSecond = Mathf.Max(0.1f, clipFps),
            loop = clipLoop,
            frames = new List<Sprite>(sprites)
        };
        targetLibrary.RegisterAnimClip(SpriteCategory, clip);
        EditorUtility.SetDirty(targetLibrary);
        AssetDatabase.SaveAssets();
        SyncLibraryToResources();
    }

    /// <summary>Single-sprite workflow: store in basePoses so pews / Verify still resolve a filled library.</summary>
    void AssignStaticAppend(Sprite sp)
    {
        if (sp == null || targetLibrary == null) return;
        targetLibrary.EnsureSizedArrays();
        targetLibrary.basePoses = AppendSprite(targetLibrary.basePoses, sp);
    }

    static Sprite[] AppendSprite(Sprite[] arr, Sprite sp)
    {
        if (sp == null) return arr;
        var list = new List<Sprite>();
        if (arr != null)
        {
            foreach (var s in arr)
            {
                if (s == null) continue;
                if (s == sp) return arr; // already present
                list.Add(s);
            }
        }
        list.Add(sp);
        return list.ToArray();
    }

    void CreateAndRegisterClip()
    {
        EnsureLibraryAsset();
        if (targetLibrary == null) return;
        var frames = new List<Sprite>();
        for (int i = 0; i < croppedFrames.Count; i++)
        {
            if (i < frameSelected.Count && frameSelected[i] && croppedFrames[i] != null)
                frames.Add(croppedFrames[i]);
        }
        if (frames.Count == 0) return;

        string name = string.IsNullOrWhiteSpace(clipName) ? SpriteAnimClip.Idle : clipName.Trim();
        var clip = new SpriteAnimClip
        {
            clipName = name,
            framesPerSecond = Mathf.Max(0.1f, clipFps),
            loop = clipLoop,
            frames = frames
        };
        Undo.RecordObject(targetLibrary, "Register Anim Clip");
        targetLibrary.RegisterAnimClip(SpriteCategory, clip);

        // Also push first frame into basePoses when empty (single-sprite pew library).
        AssignStaticIfEmpty(frames[0]);

        EditorUtility.SetDirty(targetLibrary);
        AssetDatabase.SaveAssets();
        SyncLibraryToResources();
        Debug.Log($"[DemonKnight] Registered [{SpriteCategory}] clip '{name}' ({frames.Count} frames).");
        EditorUtility.DisplayDialog(
            "Animation Clip",
            $"Registered [{SpriteCategory}] {name}\n{frames.Count} frames @ {clipFps:0.#} fps\n→ {AssetDatabase.GetAssetPath(targetLibrary)}",
            "OK");
    }

    void AssignStaticIfEmpty(Sprite first)
    {
        if (first == null || targetLibrary == null) return;
        targetLibrary.EnsureSizedArrays();
        if (targetLibrary.basePoses[0] == null) targetLibrary.basePoses[0] = first;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 2 — Numbered Stage Placer & Moving Background Editor
    // ═══════════════════════════════════════════════════════════════════════

    void DrawStagePlacerTab()
    {
        EditorGUILayout.LabelField("Numbered Stage Placer & Moving Background Editor", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "StageLayoutProfile pew slots are POSITION/SCALE placement guides (and optional "
            + "empty-seat preview sprites). Gameplay church visuals pick from Tab 4 Class "
            + "Sprite pools by Peasant/Warrior/Knight. Ensure remaps script GUID / transplants "
            + "YAML — never wipes seat guides. Empty seats stay empty (no auto-fill).",
            MessageType.Info);
        EditorGUILayout.BeginHorizontal();
        stageProfile = (StageLayoutProfile)EditorGUILayout.ObjectField(
            "StageLayoutProfile", stageProfile, typeof(StageLayoutProfile), false);
        if (GUILayout.Button("Reload from disk", GUILayout.Width(120)))
            ReloadProfilesFromDisk("ReloadButton");
        EditorGUILayout.EndHorizontal();
        if (stageProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(stageProfile)))
        {
            if (GUILayout.Button("Ensure Stage Layout Profile Asset"))
            {
                stageProfile = ArthurianStageLayoutProfileEnsure.EnsureAsset();
            }
            if (stageProfile == null) return;
        }
        stageProfile.EnsureSlotCounts();
        if (stageProfile.churchPewSlots != null)
            EnsureChurchSlotsSeededFromPlayLayout(stageProfile.churchPewSlots);
        EditorGUILayout.LabelField(
            $"Assigned pew sprites: {ArthurianStageLayoutProfileEnsure.CountAssignedSprites(stageProfile)} / {StageLayoutProfile.ChurchPewCount}  ·  asset={AssetDatabase.GetAssetPath(stageProfile)}",
            EditorStyles.miniLabel);

        // tip: fix-stage-placer-profiles — Save/Load named Stage Layout (slots + layout prefs + parallax/FX).
        DrawNamedPoolProfileBar(
            "STAGE",
            ArchitectPoolsStageFolder,
            "t:StageLayoutProfile",
            ref stageLayoutSaveName,
            ref stageLayoutLoadIndex,
            ref stageLayoutSavedNames,
            SaveNamedStageLayoutProfile,
            LoadNamedStageLayoutProfile,
            sectionTitle: "Named Stage Layout Profiles · STAGE",
            saveButtonLabel: "Save Profile",
            loadPopupLabel: "Load Profile",
            helpText: "Save Profile → name you type → "
                + ArchitectPoolsStageFolder + "/{name}.asset + SoftPromote Persist.\n"
                + "Load Profile → always visible; copies pew/battle seats, hitbox/sprite prefs, parallax layers & FX into the live StageLayoutProfile Play uses, then SoftPromote Persist.");

        stageView = (StageViewMode)EditorGUILayout.EnumPopup("Stage View", stageView);
        if (stageView == StageViewMode.ChurchyardBattle)
        {
            battleSide = (BattleSlotSide)EditorGUILayout.EnumPopup(
                "Inspector Side (click canvas to switch)", battleSide);
            DrawBattleLayoutPrefsPanel();
            // tip: battleground-architect-bg-slot — mirror church Tab 2 labeled BG + attachable still.
            DrawBattleBackgroundPreviewControls();
        }
        else
        {
            showChurchBackground = EditorGUILayout.ToggleLeft(
                "Church background (SomersetChurchInterior — match play stage)", showChurchBackground);
            usePlayPewLayoutPreview = EditorGUILayout.ToggleLeft(
                "Play pew layout + scale (SomersetPewLayout · 12×4 · 48 seats · Layout preview)",
                usePlayPewLayoutPreview);
            DrawChurchLayoutPrefsPanel();
        }

        EditorGUILayout.BeginHorizontal();
        stageZoom = EditorGUILayout.Slider("Zoom", stageZoom, 8f, 64f);
        if (GUILayout.Button("Fit Church", GUILayout.Width(90)))
        {
            stagePan = Vector2.zero;
            stageZoom = 28f;
        }
        if (GUILayout.Button("Auto-Arrange 48/20 Aisle-Outward", GUILayout.Height(28)))
            AutoArrangeOverflowFormation();
        EditorGUILayout.EndHorizontal();
        if (stageView == StageViewMode.ChurchyardBattle)
        {
            EditorGUILayout.HelpBox(
                "Mini battle layout · Good 48 LEFT/WEST (faces RIGHT) · Evil 20 RIGHT/EAST (faces LEFT). "
                + "Player front row sits east of the back rows, toward the aisle and the enemy. "
                + "Front fills from aisle/inside outward. Slots are points on the churchyard background; "
                + "the fight maps those same formation slots onto the video. Church pew seats are not battle positions. "
                + "Full Tab 6 pool sprites on slots when set; "
                + "else assign Preview / Palette. Battle still/video COVER the stage (14×8 plane, no letterbox). "
                + "SoftPromote Persist + Save Profile keep layout.",
                MessageType.Info);
        }
        else
        {
            EditorGUILayout.HelpBox(
                "Assigned sprites only (no auto-fill). Drag seats to move; SE handle or Seat scale slider. "
                + "Positions save as normalized 0–1 on StageLayoutProfile (play reads them).",
                MessageType.Info);
        }

        EditorGUILayout.BeginHorizontal();
        DrawStageCanvas();
        DrawSlotInspector();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(6);
        DrawSplicedAndCharacterPalette();

        EditorGUILayout.Space(8);
        DrawParallaxAndFxDrawer();
    }

    List<SlotTransformConfig> ActiveSlots()
    {
        if (stageProfile == null) return null;
        if (stageView == StageViewMode.SomersetChurch)
            return stageProfile.churchPewSlots;
        return battleSide == BattleSlotSide.Player
            ? stageProfile.playerBattleSlots
            : stageProfile.enemyBattleSlots;
    }

    /// <summary>
    /// tip: battleground-architect-bg-slot — Tab 2 ChurchyardBattle labeled still preview + attach
    /// slot (SceneBackgroundProfile ChurchyardBattle). SoftPromote Persist path unchanged.
    /// </summary>
    void DrawBattleBackgroundPreviewControls()
    {
        if (sceneBgProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(sceneBgProfile)))
            sceneBgProfile = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
        sceneBgProfile?.EnsureDefaultEntries();

        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(
            "Churchyard Battle background (preview + attach still)",
            EditorStyles.boldLabel);
        showBattleBackground = EditorGUILayout.ToggleLeft(
            "Battle background preview (COVER full stage · 14×8 plane — match play)",
            showBattleBackground);

        SceneBackgroundEntry entry = sceneBgProfile != null
            ? sceneBgProfile.GetEntry(SceneBackgroundSlot.ChurchyardBattle)
            : null;
        Sprite assigned = entry != null ? entry.imageSprite : null;
        EditorGUI.BeginChangeCheck();
        Sprite next = (Sprite)EditorGUILayout.ObjectField(
            "Attach still (jpg/png Sprite)  ·  Suggested art 1920×1080 px",
            assigned,
            typeof(Sprite),
            false);
        if (EditorGUI.EndChangeCheck() && sceneBgProfile != null && entry != null)
        {
            Undo.RecordObject(sceneBgProfile, "Attach Battle Background Still");
            entry.imageSprite = next;
            entry.imageAssetPath = next != null ? AssetDatabase.GetAssetPath(next) : "";
            if (string.IsNullOrEmpty(entry.displayName))
                entry.displayName = "Churchyard Battle";
            cachedBattleBg = null;
            cachedBattleSprite = null;
            cachedBattleBgSourceLabel = "";
            PersistSceneBgProfile("Tab2BattleBgStill");
            Repaint();
        }

        string stillLabel = ResolveBattleBackgroundSourceLabel();
        string videoLabel = "(none — drop BattlefieldLoop.mp4 or Tab 3 Video)";
        if (entry != null && entry.videoClip != null)
            videoLabel = entry.videoClip.name;
        else if (entry != null && !string.IsNullOrEmpty(entry.videoAssetPath))
            videoLabel = entry.videoAssetPath;
        EditorGUILayout.LabelField("Preview source", stillLabel, EditorStyles.miniLabel);
        EditorGUILayout.LabelField("Video (play)", videoLabel, EditorStyles.miniLabel);
        EditorGUILayout.HelpBox(
            "Attach a still here (or Tab 3 · Churchyard Battle). Play uses the video loop when set; "
            + "still + video COVER the full battleground (14×8 design plane, camera cover — no letterbox inset). "
            + "Empty still → Battlefield.jpg default if present.",
            MessageType.None);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Open Tab 3 · Scene Backgrounds", GUILayout.Height(22)))
            tab = ArchitectTab.SceneBackgrounds;
        if (GUILayout.Button("Clear still", GUILayout.Width(90)))
        {
            if (sceneBgProfile != null && entry != null)
            {
                Undo.RecordObject(sceneBgProfile, "Clear Battle Background Still");
                entry.imageSprite = null;
                entry.imageAssetPath = "";
                cachedBattleBg = null;
                cachedBattleSprite = null;
                cachedBattleBgSourceLabel = "";
                PersistSceneBgProfile("Tab2ClearBattleBgStill");
                Repaint();
            }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    }

    /// <summary>
    /// Battle mini-layout prefs (aisle / seat / depth) — SoftPromote Persist like church prefs.
    /// tip: fix-assets-wipe-each-play
    /// </summary>
    void DrawBattleLayoutPrefsPanel()
    {
        if (stageProfile == null) return;
        stageProfile.EnsureBattleLayoutPrefs();
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField(
            $"Battle layout · Good {StageLayoutProfile.PlayerBattleCount} LEFT · Evil {StageLayoutProfile.EnemyBattleCount} RIGHT",
            EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        stageProfile.battleAisleGap = EditorGUILayout.Slider(
            "Aisle gap (inside)", stageProfile.battleAisleGap, 0.4f, 3.5f);
        stageProfile.battleSeatGap = EditorGUILayout.Slider(
            "Seat gap (along front)", stageProfile.battleSeatGap, 0.5f, 2.2f);
        stageProfile.battleDepthGap = EditorGUILayout.Slider(
            "Depth gap (back rows)", stageProfile.battleDepthGap, 0.45f, 1.8f);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Re-apply aisle-outward defaults", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Reset Battle Layout Aisle-Outward");
            stageProfile.ApplyAisleOutwardBattleDefaults(preservePreviewSprites: true);
            PersistStageProfile("ResetBattleLayoutAisle");
            Repaint();
        }
        GUILayout.Label(
            $"front {StageLayoutProfile.PlayerFrontWidth}/{StageLayoutProfile.EnemyFrontWidth} · v{stageProfile.battleLayoutVersion}",
            EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(stageProfile, "Edit Battle Layout Prefs");
            PersistStageProfile("BattleLayoutPrefs");
            Repaint();
        }
        // tip: fix-manual-facing-buttons — Designer Flip Good / Flip Evil (independent); SoftPromote Persist untouched.
        DrawBattleFacingDesignerControls();
        EditorGUILayout.EndVertical();
    }

    /// <summary>
    /// Tab 2 ChurchyardBattle: Flip Good / Flip Evil + Face East/West per side.
    /// tip: fix-manual-facing-buttons — SoftPromote Persist untouched (uses existing PersistStageProfile).
    /// </summary>
    void DrawBattleFacingDesignerControls()
    {
        if (stageProfile == null) return;
        stageProfile.EnsureBattleFacingPrefs();
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Facing · Flip Good / Flip Evil (independent)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Art authored facing RIGHT. Flip Good never touches evil; Flip Evil never touches good. "
            + "Works in Edit Mode mini + Play Mode live tokens. SoftPromote Persist untouched.",
            MessageType.Info);
        string goodDir = stageProfile.battleGoodFaceEast ? "EAST" : "WEST";
        string evilDir = stageProfile.battleEvilFaceEast ? "EAST" : "WEST";
        EditorGUILayout.LabelField(
            $"Good → {goodDir}   ·   Evil → {evilDir}",
            EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Flip Good", GUILayout.Height(26)))
        {
            Undo.RecordObject(stageProfile, "Flip Good Facing");
            stageProfile.battleGoodFaceEast = !stageProfile.battleGoodFaceEast;
            ApplyDesignerFacingToRuntime("FlipGood");
        }
        if (GUILayout.Button("Flip Evil", GUILayout.Height(26)))
        {
            Undo.RecordObject(stageProfile, "Flip Evil Facing");
            stageProfile.battleEvilFaceEast = !stageProfile.battleEvilFaceEast;
            ApplyDesignerFacingToRuntime("FlipEvil");
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Good Face East", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Good Face East");
            stageProfile.battleGoodFaceEast = true;
            ApplyDesignerFacingToRuntime("GoodFaceEast");
        }
        if (GUILayout.Button("Good Face West", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Good Face West");
            stageProfile.battleGoodFaceEast = false;
            ApplyDesignerFacingToRuntime("GoodFaceWest");
        }
        if (GUILayout.Button("Evil Face East", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Evil Face East");
            stageProfile.battleEvilFaceEast = true;
            ApplyDesignerFacingToRuntime("EvilFaceEast");
        }
        if (GUILayout.Button("Evil Face West", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Evil Face West");
            stageProfile.battleEvilFaceEast = false;
            ApplyDesignerFacingToRuntime("EvilFaceWest");
        }
        EditorGUILayout.EndHorizontal();
    }

    void ApplyDesignerFacingToRuntime(string reason)
    {
        if (stageProfile == null) return;
        // tip: fix-battle-facing-apply — write SO + prefs belt so March SyncFacingFromProfile sees Flip.
        UnitVisualActor.GoodFacingScaleX = stageProfile.battleGoodFaceEast ? 1f : -1f;
        UnitVisualActor.EvilFacingScaleX = stageProfile.battleEvilFaceEast ? 1f : -1f;
        UnitVisualActor.WriteFacingPrefsBelt();
        PersistStageProfile("BattleFacing_" + reason);
        if (Application.isPlaying)
            UnitVisualActor.ApplyFacingToAllLiveActors();
        Repaint();
    }

    /// <summary>
    /// Architect Layout tab: live hitbox/sprite prefs (persist via StageLayoutProfile SoftPromote).
    /// tip: fix-architect-48-seat-preview
    /// </summary>
    void DrawChurchLayoutPrefsPanel()
    {
        if (stageProfile == null) return;
        stageProfile.EnsureChurchLayoutPrefs();
        EditorGUILayout.BeginVertical("box");
        EditorGUILayout.LabelField("Layout preview · 48 pew hitboxes (12×4)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Hitbox = clickable seat size (must fit 4 per pew). Sprite scale is independent — "
            + "unit art can be larger/smaller than the hitbox. SoftPromote Persist saves these prefs.",
            MessageType.Info);
        EditorGUI.BeginChangeCheck();
        Vector2 hb = stageProfile.churchHitboxSize;
        hb.x = EditorGUILayout.Slider("Hitbox width", hb.x, 28f, 96f);
        hb.y = EditorGUILayout.Slider("Hitbox height", hb.y, 36f, 120f);
        stageProfile.churchHitboxSize = hb;
        stageProfile.churchSpriteScale = EditorGUILayout.Slider(
            "Unit sprite scale", stageProfile.churchSpriteScale, 0.35f, 2.5f);
        stageProfile.churchSeatGap = EditorGUILayout.Slider(
            "Seat gap (spacing)", stageProfile.churchSeatGap, 0f, 0.06f);
        stageProfile.churchSeatSpreadMul = EditorGUILayout.Slider(
            "Pew strip width ×", stageProfile.churchSeatSpreadMul, 0.5f, 1.6f);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Reset layout defaults", GUILayout.Height(22)))
        {
            Undo.RecordObject(stageProfile, "Reset Church Layout Prefs");
            stageProfile.churchHitboxSize = SomersetPewLayout.DefaultHitboxSize;
            stageProfile.churchSpriteScale = SomersetPewLayout.DefaultSpriteScale;
            stageProfile.churchSeatGap = 0.008f;
            stageProfile.churchSeatSpreadMul = 1f;
            PersistStageProfile("ResetChurchLayoutPrefs");
        }
        GUILayout.Label(
            $"{StageLayoutProfile.ChurchPewCount} seats · hitbox {hb.x:0}×{hb.y:0} · sprite ×{stageProfile.churchSpriteScale:0.00}",
            EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(stageProfile, "Edit Church Layout Prefs");
            PersistStageProfile("ChurchLayoutPrefs");
            Repaint();
        }
        EditorGUILayout.EndVertical();
    }

    void DrawStageCanvas()
    {
        var slots = ActiveSlots();
        Rect canvas = GUILayoutUtility.GetRect(420, 360, GUILayout.ExpandWidth(true), GUILayout.MinHeight(320));
        EditorGUI.DrawRect(canvas, new Color(0.10f, 0.12f, 0.16f, 1f));

        Rect content = canvas;
        bool churchMode = stageView == StageViewMode.SomersetChurch
                          && showChurchBackground
                          && usePlayPewLayoutPreview;
        if (showChurchBackground && stageView == StageViewMode.SomersetChurch)
            content = DrawChurchBackgroundInRect(canvas, stagePan, stageZoom / 28f);
        else if (showBattleBackground && stageView == StageViewMode.ChurchyardBattle)
            content = DrawBattleBackgroundInRect(canvas, stagePan, stageZoom / 28f);
        else if (stageView == StageViewMode.ChurchyardBattle)
            content = ResolveBattlePlaneRect(canvas, stagePan, stageZoom / 28f);
        else
        {
            Handles.BeginGUI();
            Vector2 origin = CanvasToScreen(canvas, Vector2.zero);
            Handles.color = new Color(1f, 1f, 1f, 0.15f);
            Handles.DrawLine(new Vector3(canvas.x, origin.y), new Vector3(canvas.xMax, origin.y));
            Handles.DrawLine(new Vector3(origin.x, canvas.y), new Vector3(origin.x, canvas.yMax));
            Handles.EndGUI();
        }

        if (slots == null) return;
        Event e = Event.current;

        if (churchMode)
            DrawPlayPewLayoutOnChurch(canvas, content, slots, e);
        else if (stageView == StageViewMode.ChurchyardBattle)
            DrawBattleMiniLayout(canvas, content, e); // tip: fight-layout-on-video — slots sit on the 14×8 background plane
        else
            DrawAbstractSlotHandles(canvas, slots, e);

        // Pan with middle mouse / alt-drag
        if (e.type == EventType.MouseDrag && (e.button == 2 || (e.button == 0 && e.alt)))
        {
            stagePan += e.delta;
            e.Use();
            Repaint();
        }
        if (e.type == EventType.ScrollWheel && canvas.Contains(e.mousePosition))
        {
            stageZoom = Mathf.Clamp(stageZoom * (e.delta.y > 0 ? 0.92f : 1.08f), 8f, 64f);
            e.Use();
            Repaint();
        }
    }

    void DrawAbstractSlotHandles(Rect canvas, List<SlotTransformConfig> slots, Event e)
    {
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            if (s == null) continue;
            Vector2 screen = CanvasToScreen(canvas, s.position);
            float size = 18f * Mathf.Clamp(s.scale.x, 0.5f, 1.5f);
            Rect handle = new Rect(screen.x - size * 0.5f, screen.y - size * 0.5f, size, size);
            bool sel = i == selectedSlot;

            Sprite preview = ResolveSlotPreviewSprite(s);
            if (preview != null)
            {
                float pw = size * 2.2f * Mathf.Max(0.5f, s.aspectMultiplier.x);
                float ph = size * 2.8f * Mathf.Max(0.5f, s.aspectMultiplier.y);
                Rect pr = new Rect(screen.x - pw * 0.5f, screen.y - ph * 0.85f, pw, ph);
                DrawSprite(pr, preview, Color.white);
            }

            EditorGUI.DrawRect(handle, sel ? new Color(1f, 0.85f, 0.25f, 0.95f) : new Color(0.35f, 0.65f, 0.95f, 0.85f));
            GUI.Label(handle, i.ToString("00"), EditorStyles.centeredGreyMiniLabel);

            if (e.type == EventType.MouseDown && e.button == 0 && handle.Contains(e.mousePosition))
            {
                selectedSlot = i;
                draggingSlot = true;
                e.Use();
                Repaint();
            }
        }

        if (draggingSlot && selectedSlot >= 0 && selectedSlot < slots.Count)
        {
            if (e.type == EventType.MouseDrag && e.button == 0)
            {
                Undo.RecordObject(stageProfile, "Move Stage Slot");
                slots[selectedSlot].position = ScreenToCanvas(canvas, e.mousePosition);
                slots[selectedSlot].sortingOrder = Mathf.RoundToInt(-slots[selectedSlot].position.y * 10f);
                EditorUtility.SetDirty(stageProfile);
                e.Use();
                Repaint();
            }
            if (e.type == EventType.MouseUp && e.button == 0)
            {
                draggingSlot = false;
                PersistStageProfile("BattleSlotDragEnd");
                e.Use();
            }
        }
    }

    /// <summary>
    /// Mini battle ground: Good 48 LEFT + Evil 20 RIGHT on one canvas with full sprite previews.
    /// tip: fix-assets-wipe-each-play
    /// </summary>
    void DrawBattleMiniLayout(Rect canvas, Rect plane, Event e)
    {
        if (stageProfile == null) return;
        stageProfile.EnsureSlotCounts();

        Handles.BeginGUI();
        Vector2 origin = BattleLayoutToScreen(plane, Vector2.zero);
        Handles.color = new Color(1f, 0.85f, 0.35f, 0.55f);
        Handles.DrawLine(new Vector3(origin.x, canvas.y + 8f), new Vector3(origin.x, canvas.yMax - 8f));
        Handles.EndGUI();
        GUI.Label(new Rect(origin.x - 78f, canvas.y + 4f, 72f, 16f), "GOOD →", EditorStyles.miniLabel);
        GUI.Label(new Rect(origin.x + 8f, canvas.y + 4f, 72f, 16f), "← EVIL", EditorStyles.miniLabel);

        DrawBattleSideHandles(plane, stageProfile.playerBattleSlots, BattleSlotSide.Player, e);
        DrawBattleSideHandles(plane, stageProfile.enemyBattleSlots, BattleSlotSide.Enemy, e);

        if (draggingSlot && selectedSlot >= 0)
        {
            var slots = ActiveSlots();
            if (slots != null && selectedSlot < slots.Count && slots[selectedSlot] != null)
            {
                if (e.type == EventType.MouseDrag && e.button == 0)
                {
                    Undo.RecordObject(stageProfile, "Move Battle Slot");
                    slots[selectedSlot].position = ScreenToBattleLayout(plane, e.mousePosition);
                    slots[selectedSlot].sortingOrder =
                        Mathf.RoundToInt(-slots[selectedSlot].position.y * 10f);
                    EditorUtility.SetDirty(stageProfile);
                    e.Use();
                    Repaint();
                }
                if (e.type == EventType.MouseUp && e.button == 0)
                {
                    draggingSlot = false;
                    PersistStageProfile("BattleMiniDragEnd");
                    e.Use();
                }
            }
        }
    }

    void DrawBattleSideHandles(
        Rect plane, List<SlotTransformConfig> slots, BattleSlotSide side, Event e)
    {
        if (slots == null) return;
        bool evil = side == BattleSlotSide.Enemy;
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            if (s == null) continue;
            Vector2 screen = BattleLayoutToScreen(plane, s.position);
            float size = 22f * Mathf.Clamp(s.scale.x, 0.45f, 1.8f);
            bool sel = battleSide == side && i == selectedSlot;

            Sprite preview = ResolveBattleSlotPreviewSprite(s, side, i);
            if (preview != null)
            {
                float pw = size * 2.6f * Mathf.Max(0.5f, s.aspectMultiplier.x);
                float ph = size * 3.2f * Mathf.Max(0.5f, s.aspectMultiplier.y);
                Rect pr = new Rect(screen.x - pw * 0.5f, screen.y - ph * 0.88f, pw, ph);
                // tip: fix-manual-facing-buttons — Art authored facing RIGHT (Sync tip-shape).
                // Mirror when that side's designer facing is WEST (Flip Good / Flip Evil independent).
                // Defaults when profile null: good east, evil west.
                bool faceEast = stageProfile == null
                    ? !evil
                    : (evil ? stageProfile.battleEvilFaceEast : stageProfile.battleGoodFaceEast);
                if (!faceEast)
                {
                    Matrix4x4 prev = GUI.matrix;
                    GUIUtility.ScaleAroundPivot(new Vector2(-1f, 1f), pr.center);
                    DrawSprite(pr, preview, Color.white);
                    GUI.matrix = prev;
                }
                else
                {
                    DrawSprite(pr, preview, Color.white);
                }
            }

            Rect handle = new Rect(screen.x - size * 0.5f, screen.y - size * 0.5f, size, size);
            Color box = sel
                ? new Color(1f, 0.85f, 0.25f, 0.92f)
                : (evil
                    ? new Color(0.85f, 0.28f, 0.32f, 0.78f)
                    : new Color(0.30f, 0.62f, 0.95f, 0.78f));
            // Only draw empty handle box when no sprite — otherwise keep a thin rim so drag stays easy.
            if (preview == null)
                EditorGUI.DrawRect(handle, box);
            else
            {
                EditorGUI.DrawRect(new Rect(handle.x, handle.y, handle.width, 2f), box);
                EditorGUI.DrawRect(new Rect(handle.x, handle.yMax - 2f, handle.width, 2f), box);
            }
            GUI.Label(handle, i.ToString("00"), EditorStyles.centeredGreyMiniLabel);

            float hitPad = preview != null ? size * 1.35f : size;
            Rect hit = new Rect(screen.x - hitPad * 0.5f, screen.y - hitPad * 0.75f, hitPad, hitPad * 1.35f);
            if (e.type == EventType.MouseDown && e.button == 0 && hit.Contains(e.mousePosition))
            {
                battleSide = side;
                selectedSlot = i;
                draggingSlot = true;
                e.Use();
                Repaint();
            }
        }
    }

    /// <summary>
    /// Church pew preview: only assigned StageLayoutProfile sprites (no palette RNG fill).
    /// Drag move + SE scale handle; positions stored as normalized 0–1 (play-matched).
    /// </summary>
    void DrawPlayPewLayoutOnChurch(Rect canvas, Rect content, List<SlotTransformConfig> slots, Event e)
    {
        lastChurchContentRect = content;
        EnsureChurchSlotsSeededFromPlayLayout(slots);

        var anchors = SomersetPewLayout.CreateDefaultPews();
        var order = new List<int>(SomersetPewLayout.TotalSeats);
        for (int i = 0; i < SomersetPewLayout.TotalSeats; i++) order.Add(i);
        order.Sort((a, b) =>
        {
            int rowA = SomersetPewLayout.GetStaticPewRow(a);
            int rowB = SomersetPewLayout.GetStaticPewRow(b);
            int cmp = rowB.CompareTo(rowA);
            return cmp != 0 ? cmp : a.CompareTo(b);
        });

        float pxScale = content.width / ChurchRefWidth;
        float pyScale = content.height / ChurchRefHeight;
        int assignedDrawn = 0;
        // tip: fix-architect-48-seat-preview — layout prefs drive hitbox vs sprite independently.
        if (stageProfile != null) stageProfile.EnsureChurchLayoutPrefs();
        Vector2 hitbox = stageProfile != null
            ? stageProfile.ResolveChurchHitboxSize()
            : PlayPewBaseSize;
        float spriteScale = stageProfile != null
            ? stageProfile.ResolveChurchSpriteScale()
            : SomersetPewLayout.DefaultSpriteScale;
        float seatGap = stageProfile != null ? stageProfile.ResolveChurchSeatGap() : 0.008f;
        float spreadMul = stageProfile != null ? stageProfile.ResolveChurchSeatSpreadMul() : 1f;
        int boxesDrawn = 0;

        foreach (int seatIndex in order)
        {
            if (!SeatShowsSpriteSafe(seatIndex)) continue;
            if (seatIndex >= slots.Count || slots[seatIndex] == null) continue;
            var s = slots[seatIndex];

            Vector2 norm = GetChurchNormalizedPosition(s, anchors, seatIndex, spreadMul, seatGap);
            Vector2 screen = NormToScreen(content, norm);

            float rowScale = GetPlaySeatScale(anchors, seatIndex);
            float mul = Mathf.Clamp(s.scale.x > 0.01f ? s.scale.x : 1f, 0.2f, 3f);
            float hw = hitbox.x * rowScale * mul * pxScale;
            float hh = hitbox.y * rowScale * mul * pyScale;
            Rect hit = new Rect(screen.x - hw * 0.5f, screen.y - hh * 0.88f, hw, hh);
            float pw = hw * spriteScale;
            float ph = hh * spriteScale;
            Rect pr = new Rect(screen.x - pw * 0.5f, screen.y - ph * 0.88f, pw, ph);

            // Assigned only — never cycle splicedPalette onto empty seats.
            Sprite preview = ResolveSlotPreviewSprite(s);
            if (preview == null && paletteSelectedSprite != null && seatIndex == selectedSlot)
                preview = paletteSelectedSprite;

            bool sel = seatIndex == selectedSlot;
            // Hitbox outline always (all 48) — cyan wash so 4-per-pew packing is visible.
            EditorGUI.DrawRect(hit, new Color(0.20f, 0.55f, 0.75f, sel ? 0.28f : 0.14f));
            DrawRectOutline(hit, sel ? new Color(1f, 0.85f, 0.25f, 0.95f) : new Color(0.45f, 0.80f, 1f, 0.55f), sel ? 2f : 1f);
            boxesDrawn++;

            if (preview != null)
            {
                DrawSprite(pr, preview, Color.white);
                assignedDrawn++;
            }
            else
            {
                // Empty marker inside hitbox (no sprite copy).
                EditorGUI.DrawRect(pr, new Color(0.15f, 0.18f, 0.28f, sel ? 0.35f : 0.12f));
            }

            float handle = Mathf.Clamp(hw * 0.28f, 14f, 22f);
            Rect hr = new Rect(screen.x - handle * 0.5f, screen.y - handle * 0.5f, handle, handle);
            EditorGUI.DrawRect(hr, sel ? new Color(1f, 0.85f, 0.25f, 0.95f) : new Color(0.35f, 0.65f, 0.95f, 0.55f));
            GUI.Label(hr, seatIndex.ToString("00"), EditorStyles.centeredGreyMiniLabel);

            // SE scale handle (selected assigned seats).
            Rect scaleHandle = new Rect(hit.xMax - 10f, hit.yMax - 10f, 12f, 12f);
            if (sel)
            {
                EditorGUI.DrawRect(scaleHandle, new Color(1f, 0.55f, 0.2f, 0.95f));
                GUI.Label(new Rect(hit.x, hit.y - 14f, hit.width, 14f),
                    $"seat×{mul:0.00} sprite×{spriteScale:0.00}", EditorStyles.miniLabel);
            }

            if (e.type == EventType.MouseDown && e.button == 0)
            {
                if (sel && scaleHandle.Contains(e.mousePosition))
                {
                    selectedSlot = seatIndex;
                    churchDragSeat = seatIndex;
                    scalingSlot = true;
                    draggingSlot = false;
                    e.Use();
                    Repaint();
                }
                else if (hr.Contains(e.mousePosition) || hit.Contains(e.mousePosition) || pr.Contains(e.mousePosition))
                {
                    selectedSlot = seatIndex;
                    churchDragSeat = seatIndex;
                    draggingSlot = true;
                    scalingSlot = false;
                    e.Use();
                    Repaint();
                }
            }
        }

        if ((draggingSlot || scalingSlot) && churchDragSeat >= 0 && churchDragSeat < slots.Count
            && slots[churchDragSeat] != null)
        {
            var s = slots[churchDragSeat];
            if (e.type == EventType.MouseDrag && e.button == 0)
            {
                Undo.RecordObject(stageProfile, scalingSlot ? "Scale Church Pew" : "Move Church Pew");
                if (scalingSlot)
                {
                    Vector2 norm = GetChurchNormalizedPosition(s, anchors, churchDragSeat);
                    Vector2 pivot = NormToScreen(content, norm);
                    float dist = Vector2.Distance(e.mousePosition, pivot);
                    Vector2 hbDrag = stageProfile != null ? stageProfile.ResolveChurchHitboxSize() : PlayPewBaseSize;
                    float baseDist = Mathf.Max(20f, hbDrag.y * GetPlaySeatScale(anchors, churchDragSeat) * pyScale * 0.5f);
                    float mul = Mathf.Clamp(dist / baseDist, 0.2f, 3f);
                    s.scale = new Vector2(mul, mul);
                }
                else
                {
                    Vector2 norm = ScreenToNorm(content, e.mousePosition);
                    s.position = new Vector2(
                        Mathf.Clamp01(norm.x),
                        Mathf.Clamp01(norm.y));
                    s.sortingOrder = Mathf.RoundToInt(-s.position.y * 100f);
                }
                EditorUtility.SetDirty(stageProfile);
                e.Use();
                Repaint();
            }
            if (e.type == EventType.MouseUp && e.button == 0)
            {
                draggingSlot = false;
                scalingSlot = false;
                churchDragSeat = -1;
                PersistStageProfile("ChurchPewDragEnd");
                e.Use();
            }
        }

        // Selected seat scale slider (precise).
        if (selectedSlot >= 0 && selectedSlot < slots.Count && slots[selectedSlot] != null
            && SeatShowsSpriteSafe(selectedSlot))
        {
            var s = slots[selectedSlot];
            float mul = Mathf.Clamp(s.scale.x > 0.01f ? s.scale.x : 1f, 0.2f, 3f);
            Rect sliderR = new Rect(canvas.x + 8f, canvas.y + 6f, Mathf.Min(220f, canvas.width - 16f), 18f);
            EditorGUI.BeginChangeCheck();
            float nMul = EditorGUI.Slider(sliderR, "Seat scale", mul, 0.2f, 3f);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(stageProfile, "Scale Church Pew");
                s.scale = new Vector2(nMul, nMul);
                PersistStageProfile("ChurchPewScaleSlider");
            }
        }

        GUI.Label(
            new Rect(canvas.x + 6f, canvas.yMax - 18f, canvas.width - 12f, 16f),
            $"48 hitboxes ({boxesDrawn}) · assigned sprites {assignedDrawn} · hitbox≠sprite scale · 12×4",
            EditorStyles.miniLabel);
    }

    static Vector2 NormToScreen(Rect content, Vector2 norm)
        => new Vector2(
            content.x + norm.x * content.width,
            content.yMax - norm.y * content.height);

    static Vector2 ScreenToNorm(Rect content, Vector2 screen)
    {
        float x = content.width > 1f ? (screen.x - content.x) / content.width : 0.5f;
        float y = content.height > 1f ? (content.yMax - screen.y) / content.height : 0.5f;
        return new Vector2(x, y);
    }

    static bool IsChurchNormalizedPosition(Vector2 pos)
        => pos.x >= 0f && pos.x <= 1f && pos.y >= 0f && pos.y <= 1f;

    Vector2 GetChurchNormalizedPosition(SlotTransformConfig s, PewAnchor[] anchors, int seatIndex)
        => GetChurchNormalizedPosition(s, anchors, seatIndex, 1f, 0f);

    Vector2 GetChurchNormalizedPosition(
        SlotTransformConfig s, PewAnchor[] anchors, int seatIndex, float spreadMul, float gap01)
    {
        if (s != null && IsChurchNormalizedPosition(s.position))
            return s.position;
        return GetPlayNormalizedSeatPosition(anchors, seatIndex, spreadMul, gap01);
    }

    void EnsureChurchSlotsSeededFromPlayLayout(List<SlotTransformConfig> slots)
    {
        if (slots == null || stageProfile == null) return;
        var anchors = SomersetPewLayout.CreateDefaultPews();
        bool any = false;
        for (int i = 0; i < slots.Count && i < SomersetPewLayout.TotalSeats; i++)
        {
            if (slots[i] == null) continue;
            if (IsChurchNormalizedPosition(slots[i].position)) continue;
            // Old ChurchPewDefault world coords → seed play layout normalized.
            slots[i].position = GetPlayNormalizedSeatPosition(anchors, i);
            if (slots[i].scale.x < 0.05f) slots[i].scale = Vector2.one;
            any = true;
        }
        // Always pad to exactly 48 (stale SoftPromote assets sometimes shipped fewer guides).
        stageProfile.EnsureSlotCounts();
        if (slots.Count != SomersetPewLayout.TotalSeats)
        {
            Debug.LogWarning(
                $"[DemonKnight] churchPewSlots count was {slots.Count} — EnsureSlotCounts → {SomersetPewLayout.TotalSeats}.");
            any = true;
        }
        if (any)
        {
            EditorUtility.SetDirty(stageProfile);
            Debug.Log("[DemonKnight] Seeded church pew slots to play-normalized 0–1 positions.");
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 3 — Scene / Screen Backgrounds (jpg·png or mp4)
    // ═══════════════════════════════════════════════════════════════════════

    void DrawSceneBackgroundsTab()
    {
        EditorGUILayout.LabelField("Scene / Screen Backgrounds", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Assign-only: pick a jpg/png Sprite and/or mp4 VideoClip per game screen. "
            + "Suggested art is 1920×1080 px. Battle stills cover the 14×8 churchyard plane. "
            + "Empty slots keep each screen’s built-in default. Persists on "
            + SceneBgProfilePath + " (same discipline as StageLayoutProfile).",
            MessageType.Info);

        sceneBgProfile = (SceneBackgroundProfile)EditorGUILayout.ObjectField(
            "SceneBackgroundProfile", sceneBgProfile, typeof(SceneBackgroundProfile), false);
        if (sceneBgProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(sceneBgProfile)))
        {
            if (GUILayout.Button("Ensure Scene Background Profile Asset"))
                sceneBgProfile = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
            if (sceneBgProfile == null) return;
        }
        sceneBgProfile.EnsureDefaultEntries();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save SceneBackgroundProfile", GUILayout.Height(26)))
            PersistSceneBgProfile("SaveButton");
        if (GUILayout.Button("Ping Asset", GUILayout.Width(90)))
        {
            Selection.activeObject = sceneBgProfile;
            EditorGUIUtility.PingObject(sceneBgProfile);
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.LabelField(
            "Asset: " + AssetDatabase.GetAssetPath(sceneBgProfile), EditorStyles.miniLabel);

        sceneBgScroll = EditorGUILayout.BeginScrollView(sceneBgScroll, GUILayout.MinHeight(360f));
        var entries = sceneBgProfile.entries;
        for (int i = 0; i < entries.Count; i++)
        {
            var e = entries[i];
            if (e == null) continue;
            bool selected = selectedSceneBgSlot == (int)e.slot;
            EditorGUILayout.BeginVertical(selected ? EditorStyles.helpBox : "box");
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(selected, e.displayName + "  (" + e.slot + ")", EditorStyles.foldoutHeader))
                selectedSceneBgSlot = (int)e.slot;
            GUILayout.FlexibleSpace();
            GUILayout.Label("Suggested art 1920×1080 px", EditorStyles.miniLabel, GUILayout.Width(170));
            bool has = e.imageSprite != null || e.videoClip != null
                       || !string.IsNullOrEmpty(e.imageAssetPath)
                       || !string.IsNullOrEmpty(e.videoAssetPath);
            GUILayout.Label(has ? "ASSIGNED" : "empty", EditorStyles.miniLabel, GUILayout.Width(70));
            EditorGUILayout.EndHorizontal();

            EditorGUI.BeginChangeCheck();
            e.displayName = EditorGUILayout.TextField("Label", e.displayName);
            e.imageSprite = (Sprite)EditorGUILayout.ObjectField(
                "Image (jpg/png Sprite)  ·  Suggested art 1920×1080 px", e.imageSprite, typeof(Sprite), false);
            e.videoClip = (VideoClip)EditorGUILayout.ObjectField(
                "Video (mp4)  ·  Suggested art 1920×1080 px", e.videoClip, typeof(VideoClip), false);

            if (e.imageSprite != null)
            {
                string p = AssetDatabase.GetAssetPath(e.imageSprite);
                if (!string.IsNullOrEmpty(p)) e.imageAssetPath = p;
            }
            if (e.videoClip != null)
            {
                string p = AssetDatabase.GetAssetPath(e.videoClip);
                if (!string.IsNullOrEmpty(p)) e.videoAssetPath = p;
            }

            EditorGUILayout.LabelField("Image path", string.IsNullOrEmpty(e.imageAssetPath) ? "(none)" : e.imageAssetPath, EditorStyles.miniLabel);
            EditorGUILayout.LabelField("Video path", string.IsNullOrEmpty(e.videoAssetPath) ? "(none)" : e.videoAssetPath, EditorStyles.miniLabel);

            // Preview strip
            Rect prev = GUILayoutUtility.GetRect(64f, 72f, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(prev, new Color(0.12f, 0.12f, 0.14f));
            if (e.imageSprite != null)
            {
                Rect sprR = new Rect(prev.x + 8f, prev.y + 4f, 64f, 64f);
                DrawSprite(sprR, e.imageSprite, Color.white);
            }
            else if (e.videoClip != null)
            {
                GUI.Label(new Rect(prev.x + 8f, prev.y + 24f, prev.width - 16f, 24f),
                    "Video: " + e.videoClip.name, EditorStyles.boldLabel);
            }
            else
            {
                GUI.Label(new Rect(prev.x + 8f, prev.y + 24f, prev.width - 16f, 24f),
                    "(no assignment — screen keeps default)", EditorStyles.miniLabel);
            }

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Clear slot", GUILayout.Width(100)))
            {
                Undo.RecordObject(sceneBgProfile, "Clear Scene Background");
                e.imageSprite = null;
                e.videoClip = null;
                e.imageAssetPath = "";
                e.videoAssetPath = "";
                PersistSceneBgProfile("ClearSceneBg");
            }
            GUILayout.FlexibleSpace();
            EditorGUILayout.EndHorizontal();

            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(sceneBgProfile, "Edit Scene Background");
                PersistSceneBgProfile("EditSceneBg");
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4);
        }
        EditorGUILayout.EndScrollView();
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 4 — Class Sprites / Unit Pools (Peasant · Warrior · Knight)
    // ═══════════════════════════════════════════════════════════════════════

    void DrawClassSpritesTab()
    {
        EditorGUILayout.LabelField("Class Sprites / Unit Pools", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "BODY sprites only (full pew avatar). Peasant / Warrior / Knight pools. "
            + "Church pews pick from the matching class pool (deterministic by unitID). "
            + "Do NOT put face portraits here (Tab 5) or Autobattle-only art (Tab 6). "
            + "Cross-assign soft-fails (sprite skipped, no crash). "
            + "Empty pool → StageLayout assign-guide / solid fallback. "
            + "Persists on " + ClassPoolProfilePath + " (must ship in player builds under Resources). "
            + "Use Save/Load Pool Profile for named snapshots under " + ArchitectPoolsBodyFolder + ".",
            MessageType.Info);

        classPoolProfile = (ClassSpritePoolProfile)EditorGUILayout.ObjectField(
            "ClassSpritePoolProfile", classPoolProfile, typeof(ClassSpritePoolProfile), false);
        if (classPoolProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(classPoolProfile)))
        {
            if (GUILayout.Button("Ensure Class Sprite Pool Profile Asset"))
                classPoolProfile = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
            if (classPoolProfile == null) return;
        }
        classPoolProfile.EnsureLists();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save ClassSpritePoolProfile", GUILayout.Height(26)))
            PersistClassPoolProfile("SaveButton");
        if (GUILayout.Button("Ping Asset", GUILayout.Width(90)))
        {
            Selection.activeObject = classPoolProfile;
            EditorGUIUtility.PingObject(classPoolProfile);
        }
        EditorGUILayout.EndHorizontal();
        DrawNamedPoolProfileBar(
            "Tab 4 BODY",
            ArchitectPoolsBodyFolder,
            "t:ClassSpritePoolProfile",
            ref classPoolSaveName,
            ref classPoolLoadIndex,
            ref classPoolSavedNames,
            SaveNamedClassPoolProfile,
            LoadNamedClassPoolProfile);
        EditorGUILayout.LabelField(
            "Asset: " + AssetDatabase.GetAssetPath(classPoolProfile), EditorStyles.miniLabel);
        EditorGUILayout.LabelField(
            $"Counts — Peasant {classPoolProfile.CountUsable(UnitType.Peasant)} · "
            + $"Warrior {classPoolProfile.CountUsable(UnitType.Warrior)} · "
            + $"Knight {classPoolProfile.CountUsable(UnitType.Knight)}",
            EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(selectedClassPool == ClassPoolKind.Peasant, "Peasant", EditorStyles.toolbarButton))
            selectedClassPool = ClassPoolKind.Peasant;
        if (GUILayout.Toggle(selectedClassPool == ClassPoolKind.Warrior, "Warrior", EditorStyles.toolbarButton))
            selectedClassPool = ClassPoolKind.Warrior;
        if (GUILayout.Toggle(selectedClassPool == ClassPoolKind.Knight, "Knight", EditorStyles.toolbarButton))
            selectedClassPool = ClassPoolKind.Knight;
        EditorGUILayout.EndHorizontal();

        List<Sprite> pool = selectedClassPool switch
        {
            ClassPoolKind.Warrior => classPoolProfile.warriorSprites,
            ClassPoolKind.Knight => classPoolProfile.knightSprites,
            _ => classPoolProfile.peasantSprites
        };

        EditorGUILayout.BeginHorizontal();
        classPoolAddSprite = (Sprite)EditorGUILayout.ObjectField(
            "Add Sprite  ·  Suggested art 256×256 px (pew draw 64×84)", classPoolAddSprite, typeof(Sprite), false);
        EditorGUI.BeginDisabledGroup(classPoolAddSprite == null);
        if (GUILayout.Button("Add to pool", GUILayout.Width(110)))
        {
            if (TryAddBodyPoolSprite(pool, classPoolAddSprite))
            {
                classPoolAddSprite = null;
                PersistClassPoolProfile("AddClassPoolSprite");
            }
        }
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Add selected palette", GUILayout.Width(150))
            && paletteSelectedSprite != null)
        {
            if (TryAddBodyPoolSprite(pool, paletteSelectedSprite))
                PersistClassPoolProfile("AddPaletteToClassPool");
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Clear this pool", GUILayout.Width(140)))
        {
            if (EditorUtility.DisplayDialog(
                    "Clear class pool",
                    "Remove all sprites from the " + selectedClassPool + " pool?",
                    "Clear", "Cancel"))
            {
                Undo.RecordObject(classPoolProfile, "Clear Class Pool");
                pool.Clear();
                PersistClassPoolProfile("ClearClassPool");
            }
        }

        classPoolScroll = EditorGUILayout.BeginScrollView(classPoolScroll, GUILayout.MinHeight(320f));
        if (pool.Count == 0)
        {
            // ClassPoolKind ≠ UnitType (CS0019) — map UI enum → gameplay UnitType first.
            UnitType classPoolUnit = selectedClassPool switch
            {
                ClassPoolKind.Warrior => UnitType.Warrior,
                ClassPoolKind.Knight => UnitType.Knight,
                _ => UnitType.Peasant
            };
            int pathBackups = CountNonEmptyPaths(
                classPoolUnit == UnitType.Peasant ? classPoolProfile?.peasantAssetPaths
                : classPoolUnit == UnitType.Warrior ? classPoolProfile?.warriorAssetPaths
                : classPoolProfile?.knightAssetPaths);

            if (pathBackups > 0)
            {
                EditorGUILayout.HelpBox(
                    "Sprite refs empty but " + pathBackups + " path backup(s) remain — click "
                    + "'Reload from disk' or Save to rematerialize. If list stays blank after reload, "
                    + "run Arthurian → Ensure Stage Layout Profile (remaps MonoScript GUID/fileID).",
                    MessageType.Warning);
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Tab 4 BODY pool empty for " + selectedClassPool + ".\n"
                    + "• Add full-body sprites here (Peasant / Warrior / Knight) then Save.\n"
                    + "• Empty seats fall back to StageLayout assign-guides / solid color.\n"
                    + "• Optional: if Tab 6 Good battle pools have troops, Play may use those as "
                    + "pew BODY fallback ONLY while Tab 4 stays empty (prefer filling Tab 4).\n"
                    + "• Assigns stick after close — tip fix-architect-pool-load-list Persists on OnDisable/OnDestroy.",
                    MessageType.Warning);
            }
        }
        for (int i = 0; i < pool.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck();
            pool[i] = (Sprite)EditorGUILayout.ObjectField(
                "#" + i, pool[i], typeof(Sprite), false, GUILayout.Height(64f));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(classPoolProfile, "Edit Class Pool Sprite");
                PersistClassPoolProfile("EditClassPoolSprite");
            }
            if (GUILayout.Button("×", GUILayout.Width(28), GUILayout.Height(64f)))
            {
                Undo.RecordObject(classPoolProfile, "Remove Class Pool Sprite");
                pool.RemoveAt(i);
                PersistClassPoolProfile("RemoveClassPoolSprite");
                i--;
            }
            EditorGUILayout.EndHorizontal();
            if (i >= 0 && i < pool.Count && pool[i] != null)
            {
                Rect prev = GUILayoutUtility.GetRect(48f, 48f, GUILayout.ExpandWidth(false));
                DrawSprite(prev, pool[i], Color.white);
                EditorGUILayout.LabelField(pool[i].name, EditorStyles.miniLabel);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Spliced palette (quick add)", EditorStyles.boldLabel);
        RefreshSplicedPalette();
        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.Height(120f));
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < splicedPalette.Count; i++)
        {
            Sprite sp = splicedPalette[i];
            if (sp == null) continue;
            Rect r = GUILayoutUtility.GetRect(56f, 56f, GUILayout.Width(56f), GUILayout.Height(56f));
            if (Event.current.type == EventType.Repaint)
                DrawSprite(r, sp, Color.white);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                paletteSelectedSprite = sp;
                if (TryAddBodyPoolSprite(pool, sp))
                    PersistClassPoolProfile("PaletteClickClassPool");
            }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }

    bool TryAddBodyPoolSprite(List<Sprite> pool, Sprite sp)
    {
        if (pool == null || sp == null) return false;
        if (LegendPewPortraitApplier.IsFacePoolSprite(sp))
        {
            Debug.LogWarning(
                "[DemonKnight] Soft-fail: refusing face-pool sprite '" + sp.name
                + "' as Tab 4 BODY. Use Tab 5 · Legend / Pew Portraits for faces.");
            EditorUtility.DisplayDialog(
                "Body vs Face",
                "That sprite is already in a Tab 5 FACE pool.\n"
                + "Tab 4 is BODY (full pew/combat avatar) only.\n"
                + "Assign faces on Tab 5.",
                "OK");
            return false;
        }
        Undo.RecordObject(classPoolProfile, "Add Class Pool Sprite");
        pool.Add(sp);
        return true;
    }

    bool TryAddFacePoolSprite(List<Sprite> pool, Sprite sp)
    {
        if (pool == null || sp == null) return false;
        if (LegendPewPortraitApplier.IsBodyPoolSprite(sp))
        {
            Debug.LogWarning(
                "[DemonKnight] Soft-fail: refusing body-pool sprite '" + sp.name
                + "' as Tab 5 FACE. Use Tab 4 · Class Sprites for full-body avatars.");
            EditorUtility.DisplayDialog(
                "Body vs Face",
                "That sprite is already in a Tab 4 BODY pool.\n"
                + "Tab 5 is FACE only (Legends FacePortrait + optional pew face overlay).\n"
                + "Assign full-body avatars on Tab 4.",
                "OK");
            return false;
        }
        Undo.RecordObject(legendPewProfile, "Add Pew Face Profile");
        pool.Add(sp);
        return true;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 5 — Legend face portraits + townsfolk pew FACE profiles
    // ═══════════════════════════════════════════════════════════════════════

    void DrawLegendPewPortraitsTab()
    {
        EditorGUILayout.LabelField("Legend / Pew Portraits", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "FACE only. Assign Legends FacePortrait (14; Merlin soft) + townsfolk pew FACE overlays "
            + "for Peasant / Warrior / Knight. Distinct from Tab 4 BODY (full pew/combat avatar). "
            + "Never put full-body class sprites here — cross-assign soft-fails. "
            + "Persists on " + LegendPewProfilePath + " (must ship in player builds under Resources). "
            + "Use Save/Load Pool Profile for named snapshots under " + ArchitectPoolsFaceFolder + ".",
            MessageType.Info);

        legendPewProfile = (LegendPewPortraitProfile)EditorGUILayout.ObjectField(
            "LegendPewPortraitProfile", legendPewProfile, typeof(LegendPewPortraitProfile), false);
        if (legendPewProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(legendPewProfile)))
        {
            if (GUILayout.Button("Ensure Legend Pew Portrait Profile Asset"))
                legendPewProfile = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
            if (legendPewProfile == null) return;
        }
        legendPewProfile.EnsureSlotsAndLists();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save LegendPewPortraitProfile", GUILayout.Height(26)))
            PersistLegendPewProfile("SaveButton");
        if (GUILayout.Button("Ping Asset", GUILayout.Width(90)))
        {
            Selection.activeObject = legendPewProfile;
            EditorGUIUtility.PingObject(legendPewProfile);
        }
        EditorGUILayout.EndHorizontal();
        DrawNamedPoolProfileBar(
            "Tab 5 FACE",
            ArchitectPoolsFaceFolder,
            "t:LegendPewPortraitProfile",
            ref legendPoolSaveName,
            ref legendPoolLoadIndex,
            ref legendPoolSavedNames,
            SaveNamedLegendPoolProfile,
            LoadNamedLegendPoolProfile);
        EditorGUILayout.LabelField(
            "Asset: " + AssetDatabase.GetAssetPath(legendPewProfile), EditorStyles.miniLabel);
        EditorGUILayout.LabelField(
            $"Assigned legends {legendPewProfile.CountAssignedLegendFaces()}/14 · "
            + $"Pew faces P={legendPewProfile.CountUsablePewFaces(UnitType.Peasant)} "
            + $"W={legendPewProfile.CountUsablePewFaces(UnitType.Warrior)} "
            + $"K={legendPewProfile.CountUsablePewFaces(UnitType.Knight)}",
            EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(legendPewSection == 0, "Legends (14 + Merlin soft)", EditorStyles.toolbarButton))
            legendPewSection = 0;
        if (GUILayout.Toggle(legendPewSection == 1, "Townsfolk pew faces", EditorStyles.toolbarButton))
            legendPewSection = 1;
        EditorGUILayout.EndHorizontal();

        if (legendPewSection == 0)
            DrawLegendPortraitSlots();
        else
            DrawTownsfolkPewFacePools();
    }

    void DrawLegendPortraitSlots()
    {
        EditorGUILayout.HelpBox(
            "One face sprite per playable Legend. Empty → soft grey FacePortrait placeholder "
            + "(CharacterDatabase / battleSprite fallback still tried). Merlin is soft-optional.",
            MessageType.None);

        legendSlotScroll = EditorGUILayout.BeginScrollView(legendSlotScroll, GUILayout.MinHeight(360f));
        var slots = legendPewProfile.legendPortraits;
        for (int i = 0; i < slots.Count; i++)
        {
            var entry = slots[i];
            if (entry == null) continue;
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            string label = string.IsNullOrEmpty(entry.displayName)
                ? entry.unitType.ToString()
                : entry.displayName;
            if (entry.softOptional) label += "  [soft]";
            EditorGUILayout.LabelField(label + "  ·  Suggested art 256×256 px", EditorStyles.boldLabel, GUILayout.Width(320f));
            EditorGUI.BeginChangeCheck();
            entry.facePortrait = (Sprite)EditorGUILayout.ObjectField(
                entry.facePortrait, typeof(Sprite), false, GUILayout.Height(72f));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(legendPewProfile, "Assign Legend Face Portrait");
                PersistLegendPewProfile("EditLegendFace");
            }
            if (GUILayout.Button("Clear", GUILayout.Width(52), GUILayout.Height(72f)))
            {
                Undo.RecordObject(legendPewProfile, "Clear Legend Face Portrait");
                entry.facePortrait = null;
                entry.assetPath = "";
                PersistLegendPewProfile("ClearLegendFace");
            }
            EditorGUILayout.EndHorizontal();
            if (entry.facePortrait != null)
            {
                Rect prev = GUILayoutUtility.GetRect(56f, 56f, GUILayout.ExpandWidth(false));
                DrawSprite(prev, entry.facePortrait, Color.white);
                EditorGUILayout.LabelField(entry.facePortrait.name, EditorStyles.miniLabel);
            }
            else if (paletteSelectedSprite != null && GUILayout.Button("Use selected palette sprite", GUILayout.Width(200)))
            {
                Undo.RecordObject(legendPewProfile, "Palette → Legend Face");
                entry.facePortrait = paletteSelectedSprite;
                PersistLegendPewProfile("PaletteLegendFace");
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        DrawLegendPewPaletteQuickAdd(forLegendSlots: true);
    }

    void DrawTownsfolkPewFacePools()
    {
        EditorGUILayout.HelpBox(
            "Townsfolk pew FACE overlays only (Head layer). Body avatars stay on Tab 4 ClassSpritePool. "
            + "Deterministic by unitID. Empty face pool → body-only pew (no crash).",
            MessageType.None);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(selectedPewFacePool == PewFacePoolKind.Peasant, "Peasant", EditorStyles.toolbarButton))
            selectedPewFacePool = PewFacePoolKind.Peasant;
        if (GUILayout.Toggle(selectedPewFacePool == PewFacePoolKind.Warrior, "Warrior", EditorStyles.toolbarButton))
            selectedPewFacePool = PewFacePoolKind.Warrior;
        if (GUILayout.Toggle(selectedPewFacePool == PewFacePoolKind.Knight, "Knight", EditorStyles.toolbarButton))
            selectedPewFacePool = PewFacePoolKind.Knight;
        EditorGUILayout.EndHorizontal();

        List<Sprite> pool = selectedPewFacePool switch
        {
            PewFacePoolKind.Warrior => legendPewProfile.warriorFaceProfiles,
            PewFacePoolKind.Knight => legendPewProfile.knightFaceProfiles,
            _ => legendPewProfile.peasantFaceProfiles
        };

        EditorGUILayout.BeginHorizontal();
        pewFaceAddSprite = (Sprite)EditorGUILayout.ObjectField(
            "Add Sprite  ·  Suggested art 256×256 px", pewFaceAddSprite, typeof(Sprite), false);
        EditorGUI.BeginDisabledGroup(pewFaceAddSprite == null);
        if (GUILayout.Button("Add to pool", GUILayout.Width(110)))
        {
            if (TryAddFacePoolSprite(pool, pewFaceAddSprite))
            {
                pewFaceAddSprite = null;
                PersistLegendPewProfile("AddPewFace");
            }
        }
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Add selected palette", GUILayout.Width(150))
            && paletteSelectedSprite != null)
        {
            if (TryAddFacePoolSprite(pool, paletteSelectedSprite))
                PersistLegendPewProfile("AddPalettePewFace");
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Clear this pool", GUILayout.Width(140)))
        {
            if (EditorUtility.DisplayDialog(
                    "Clear pew face pool",
                    "Remove all sprites from the " + selectedPewFacePool + " pew face pool?",
                    "Clear", "Cancel"))
            {
                Undo.RecordObject(legendPewProfile, "Clear Pew Face Pool");
                pool.Clear();
                PersistLegendPewProfile("ClearPewFacePool");
            }
        }

        legendPewScroll = EditorGUILayout.BeginScrollView(legendPewScroll, GUILayout.MinHeight(280f));
        if (pool.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "Face pool empty — pews show Tab 4 BODY only (no face overlay).",
                MessageType.Warning);
        }
        for (int i = 0; i < pool.Count; i++)
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            EditorGUI.BeginChangeCheck();
            pool[i] = (Sprite)EditorGUILayout.ObjectField(
                "#" + i, pool[i], typeof(Sprite), false, GUILayout.Height(64f));
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(legendPewProfile, "Edit Pew Face Profile");
                PersistLegendPewProfile("EditPewFace");
            }
            if (GUILayout.Button("×", GUILayout.Width(28), GUILayout.Height(64f)))
            {
                Undo.RecordObject(legendPewProfile, "Remove Pew Face Profile");
                pool.RemoveAt(i);
                PersistLegendPewProfile("RemovePewFace");
                i--;
            }
            EditorGUILayout.EndHorizontal();
            if (i >= 0 && i < pool.Count && pool[i] != null)
            {
                Rect prev = GUILayoutUtility.GetRect(48f, 48f, GUILayout.ExpandWidth(false));
                DrawSprite(prev, pool[i], Color.white);
                EditorGUILayout.LabelField(pool[i].name, EditorStyles.miniLabel);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();

        DrawLegendPewPaletteQuickAdd(forLegendSlots: false);
    }

    void DrawLegendPewPaletteQuickAdd(bool forLegendSlots)
    {
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Spliced palette (quick pick)", EditorStyles.boldLabel);
        RefreshSplicedPalette();
        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.Height(120f));
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < splicedPalette.Count; i++)
        {
            Sprite sp = splicedPalette[i];
            if (sp == null) continue;
            Rect r = GUILayoutUtility.GetRect(56f, 56f, GUILayout.Width(56f), GUILayout.Height(56f));
            if (Event.current.type == EventType.Repaint)
                DrawSprite(r, sp, Color.white);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                paletteSelectedSprite = sp;
                if (!forLegendSlots && legendPewProfile != null)
                {
                    List<Sprite> pool = selectedPewFacePool switch
                    {
                        PewFacePoolKind.Warrior => legendPewProfile.warriorFaceProfiles,
                        PewFacePoolKind.Knight => legendPewProfile.knightFaceProfiles,
                        _ => legendPewProfile.peasantFaceProfiles
                    };
                    if (TryAddFacePoolSprite(pool, sp))
                        PersistLegendPewProfile("PaletteClickPewFace");
                }
            }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 6 — Battle Good / Evil sprite pools (UnitVisualActor Autobattle)
    // Keep separate from Tab 4 BODY pew pools and Tab 5 FACE portraits.
    // ═══════════════════════════════════════════════════════════════════════

    void DrawBattleGoodEvilTab()
    {
        EditorGUILayout.LabelField("Battle Good / Evil Sprite Pools", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Autobattle UnitVisualActor sprites only — NOT church pew art. "
            + "GOOD: Peasant / Warrior / Knight / Priest class battle pools + Legend slots. "
            + "EVIL: DemonImp / Hellhound / DreadLord wave pools + Wave 3–10+ boss slots. "
            + "Battle uses the FIRST usable sprite in each class pool (static per class — "
            + "all Peasants share Peasant[0], etc.). Put the designated class art in slot 0. "
            + "Attack / Defend: bind flipbooks to an exact sprite (not a whole class). "
            + "Church pew BODY = Tab 4 · Class Sprites; pew FACE = Tab 5; scene stills/video = Tab 3. "
            + "Same unit stats, different visual slots — Tab 6 never paints pews. "
            + "Persists on " + BattleGoodEvilProfilePath + " (must ship in player builds under Resources). "
            + "Use Save/Load Pool Profile for named snapshots under " + ArchitectPoolsBattleFolder + ". "
            + "tip: stable-tab6-battle-sprites",
            MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        battleGoodEvilProfile = (BattleGoodEvilSpritePoolProfile)EditorGUILayout.ObjectField(
            "BattleGoodEvilSpritePoolProfile", battleGoodEvilProfile, typeof(BattleGoodEvilSpritePoolProfile), false);
        if (GUILayout.Button("Reload from disk", GUILayout.Width(120)))
            ReloadProfilesFromDisk("Tab6Reload");
        EditorGUILayout.EndHorizontal();

        // tip: tab6-battle-combat-legend — recover null / Missing Script ObjectField without wipe.
        if (battleGoodEvilProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(battleGoodEvilProfile)))
        {
            EditorGUILayout.HelpBox(
                "Tab 6 profile is null or Missing Script (empty ObjectField). "
                + "Remap Broken Profile Scripts + Ensure recovers YAML without DeleteAsset wipe. "
                + "SoftPromote Persist then keeps SoftInvoke PromoteBattleGoodEvilIntoResources(profile, bool).",
                MessageType.Warning);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Remap Broken Profile Scripts", GUILayout.Height(26)))
            {
                try { ArthurianStageLayoutProfileEnsure.RemapAllBrokenProfileScripts(import: true); }
                catch (Exception ex) { Debug.LogWarning("[DemonKnight] Tab 6 RemapAll: " + ex.Message); }
                battleGoodEvilProfile = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
            }
            if (GUILayout.Button("Ensure Battle Good/Evil Pool Profile Asset", GUILayout.Height(26)))
            {
                try { ArthurianStageLayoutProfileEnsure.RemapAllBrokenProfileScripts(import: true); }
                catch { /* soft */ }
                battleGoodEvilProfile = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();
            }
            EditorGUILayout.EndHorizontal();
            // tip: force-compile-thrash-kill — NEVER Remap/Ensure/write .asset from OnGUI (compile thrash).
            // Use the Remap / Ensure buttons above after Diagnose.
            if (battleGoodEvilProfile == null) return;
        }
        battleGoodEvilProfile.EnsureSlotsAndLists();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save BattleGoodEvilSpritePoolProfile", GUILayout.Height(26)))
            PersistBattleGoodEvilProfile("SaveButton");
        if (GUILayout.Button("Ping Asset", GUILayout.Width(90)))
        {
            Selection.activeObject = battleGoodEvilProfile;
            EditorGUIUtility.PingObject(battleGoodEvilProfile);
        }
        EditorGUILayout.EndHorizontal();
        DrawNamedPoolProfileBar(
            "Tab 6 BATTLE",
            ArchitectPoolsBattleFolder,
            "t:BattleGoodEvilSpritePoolProfile",
            ref battlePoolSaveName,
            ref battlePoolLoadIndex,
            ref battlePoolSavedNames,
            SaveNamedBattlePoolProfile,
            LoadNamedBattlePoolProfile);
        EditorGUILayout.LabelField(
            "Asset: " + AssetDatabase.GetAssetPath(battleGoodEvilProfile), EditorStyles.miniLabel);
        EditorGUILayout.LabelField(
            $"Good legends {battleGoodEvilProfile.CountAssignedLegendBattles()}/14 · "
            + $"Bosses {battleGoodEvilProfile.CountAssignedBossBattles()}/8 · "
            + $"P {battleGoodEvilProfile.CountUsablePool(UnitType.Peasant)} · "
            + $"Priest {battleGoodEvilProfile.CountUsablePool(UnitType.Priest)} · "
            + $"Imp {battleGoodEvilProfile.CountUsablePool(UnitType.DemonImp)}",
            EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
        if (GUILayout.Toggle(battleSideSection == BattleSideSection.GoodTroops, "Good · Troops", EditorStyles.toolbarButton))
            battleSideSection = BattleSideSection.GoodTroops;
        if (GUILayout.Toggle(battleSideSection == BattleSideSection.GoodLegends, "Good · Legends", EditorStyles.toolbarButton))
            battleSideSection = BattleSideSection.GoodLegends;
        if (GUILayout.Toggle(battleSideSection == BattleSideSection.EvilWave, "Evil · Wave", EditorStyles.toolbarButton))
            battleSideSection = BattleSideSection.EvilWave;
        if (GUILayout.Toggle(battleSideSection == BattleSideSection.EvilBosses, "Evil · Bosses", EditorStyles.toolbarButton))
            battleSideSection = BattleSideSection.EvilBosses;
        if (GUILayout.Toggle(battleSideSection == BattleSideSection.CombatAnims, "Attack / Defend", EditorStyles.toolbarButton))
            battleSideSection = BattleSideSection.CombatAnims;
        EditorGUILayout.EndHorizontal();

        switch (battleSideSection)
        {
            case BattleSideSection.GoodTroops: DrawBattleTroopPools(good: true); break;
            case BattleSideSection.GoodLegends: DrawBattleLegendSlots(); break;
            case BattleSideSection.EvilWave: DrawBattleTroopPools(good: false); break;
            case BattleSideSection.EvilBosses: DrawBattleBossSlots(); break;
            case BattleSideSection.CombatAnims: DrawBattleSpriteCombatAnims(); break;
        }
    }

    void DrawBattleTroopPools(bool good)
    {
        if (good)
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Toggle(selectedBattleGoodPool == BattleGoodPoolKind.Peasant, "Peasant", EditorStyles.toolbarButton))
                selectedBattleGoodPool = BattleGoodPoolKind.Peasant;
            if (GUILayout.Toggle(selectedBattleGoodPool == BattleGoodPoolKind.Warrior, "Warrior", EditorStyles.toolbarButton))
                selectedBattleGoodPool = BattleGoodPoolKind.Warrior;
            if (GUILayout.Toggle(selectedBattleGoodPool == BattleGoodPoolKind.Knight, "Knight", EditorStyles.toolbarButton))
                selectedBattleGoodPool = BattleGoodPoolKind.Knight;
            if (GUILayout.Toggle(selectedBattleGoodPool == BattleGoodPoolKind.Priest, "Priest", EditorStyles.toolbarButton))
                selectedBattleGoodPool = BattleGoodPoolKind.Priest;
            EditorGUILayout.EndHorizontal();
        }
        else
        {
            EditorGUILayout.BeginHorizontal(EditorStyles.toolbar);
            if (GUILayout.Toggle(selectedBattleEvilPool == BattleEvilPoolKind.DemonImp, "DemonImp", EditorStyles.toolbarButton))
                selectedBattleEvilPool = BattleEvilPoolKind.DemonImp;
            if (GUILayout.Toggle(selectedBattleEvilPool == BattleEvilPoolKind.Hellhound, "Hellhound", EditorStyles.toolbarButton))
                selectedBattleEvilPool = BattleEvilPoolKind.Hellhound;
            if (GUILayout.Toggle(selectedBattleEvilPool == BattleEvilPoolKind.DreadLord, "DreadLord", EditorStyles.toolbarButton))
                selectedBattleEvilPool = BattleEvilPoolKind.DreadLord;
            EditorGUILayout.EndHorizontal();
        }

        UnitType poolType = good
            ? selectedBattleGoodPool switch
            {
                BattleGoodPoolKind.Warrior => UnitType.Warrior,
                BattleGoodPoolKind.Knight => UnitType.Knight,
                BattleGoodPoolKind.Priest => UnitType.Priest,
                _ => UnitType.Peasant
            }
            : selectedBattleEvilPool switch
            {
                BattleEvilPoolKind.Hellhound => UnitType.DemonHellhound,
                BattleEvilPoolKind.DreadLord => UnitType.DemonDreadLord,
                _ => UnitType.DemonImp
            };
        List<Sprite> pool = battleGoodEvilProfile.GetTroopOrWavePool(poolType);

        EditorGUILayout.BeginHorizontal();
        battlePoolAddSprite = (Sprite)EditorGUILayout.ObjectField(
            "Add Sprite  ·  Suggested art 256×256 px", battlePoolAddSprite, typeof(Sprite), false);
        EditorGUI.BeginDisabledGroup(battlePoolAddSprite == null);
        if (GUILayout.Button("Add to pool", GUILayout.Width(110)))
        {
            if (TryAddBattlePoolSprite(pool, battlePoolAddSprite))
            {
                battlePoolAddSprite = null;
                PersistBattleGoodEvilProfile("AddBattlePoolSprite");
            }
        }
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Add selected palette", GUILayout.Width(150))
            && paletteSelectedSprite != null)
        {
            if (TryAddBattlePoolSprite(pool, paletteSelectedSprite))
                PersistBattleGoodEvilProfile("AddPaletteToBattlePool");
        }
        EditorGUILayout.EndHorizontal();

        if (GUILayout.Button("Clear this pool", GUILayout.Width(140)))
        {
            if (EditorUtility.DisplayDialog(
                    "Clear battle pool",
                    "Remove all sprites from the " + poolType + " battle pool?",
                    "Clear", "Cancel"))
            {
                Undo.RecordObject(battleGoodEvilProfile, "Clear Battle Pool");
                pool.Clear();
                PersistBattleGoodEvilProfile("ClearBattlePool");
            }
        }

        battleGoodEvilScroll = EditorGUILayout.BeginScrollView(battleGoodEvilScroll, GUILayout.MinHeight(280f));
        if (pool == null || pool.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "Pool empty — Autobattle falls back to CharacterDatabase / demon color blocks.",
                MessageType.Warning);
        }
        else
        {
            for (int i = 0; i < pool.Count; i++)
            {
                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.BeginHorizontal();
                EditorGUI.BeginChangeCheck();
                pool[i] = (Sprite)EditorGUILayout.ObjectField(
                    "#" + i, pool[i], typeof(Sprite), false, GUILayout.Height(64f));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Edit Battle Pool Sprite");
                    PersistBattleGoodEvilProfile("EditBattlePoolSprite");
                }
                EditorGUI.BeginDisabledGroup(pool[i] == null);
                if (GUILayout.Button("Anim", GUILayout.Width(44), GUILayout.Height(64f)))
                    OpenCombatAnimEditorForSprite(pool[i]);
                EditorGUI.EndDisabledGroup();
                if (GUILayout.Button("×", GUILayout.Width(28), GUILayout.Height(64f)))
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Remove Battle Pool Sprite");
                    pool.RemoveAt(i);
                    PersistBattleGoodEvilProfile("RemoveBattlePoolSprite");
                    i--;
                }
                EditorGUILayout.EndHorizontal();
                if (i >= 0 && i < pool.Count && pool[i] != null)
                {
                    Rect prev = GUILayoutUtility.GetRect(48f, 48f, GUILayout.ExpandWidth(false));
                    DrawSprite(prev, pool[i], Color.white);
                    var binding = battleGoodEvilProfile.FindCombatAnimForSprite(pool[i]);
                    string animTag = binding != null && (binding.HasAttack || binding.HasDefend)
                        ? $" · A{binding.attackClip.FrameCount}/D{binding.defendClip.FrameCount}"
                        : "";
                    EditorGUILayout.LabelField(pool[i].name + animTag, EditorStyles.miniLabel);
                }
                EditorGUILayout.EndVertical();
            }
        }
        EditorGUILayout.EndScrollView();
        DrawBattlePaletteQuickAdd(pool);
    }

    void DrawBattleLegendSlots()
    {
        EditorGUILayout.HelpBox(
            "One battle sprite per playable Legend (Merlin soft). Used by UnitVisualActor on March.",
            MessageType.None);
        battleLegendSlotScroll = EditorGUILayout.BeginScrollView(battleLegendSlotScroll, GUILayout.MinHeight(360f));
        var slots = battleGoodEvilProfile.goodLegendSlots;
        for (int i = 0; i < slots.Count; i++)
        {
            var e = slots[i];
            if (e == null) continue;
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            string label = string.IsNullOrEmpty(e.displayName) ? e.unitType.ToString() : e.displayName;
            if (e.softOptional) label += " (soft)";
            EditorGUI.BeginChangeCheck();
            e.battleSprite = (Sprite)EditorGUILayout.ObjectField(
                label + "  ·  Suggested art 256×256 px", e.battleSprite, typeof(Sprite), false, GUILayout.Height(56f));
            if (EditorGUI.EndChangeCheck())
            {
                if (e.battleSprite != null && LegendPewPortraitApplier.IsFacePoolSprite(e.battleSprite))
                {
                    EditorUtility.DisplayDialog(
                        "Battle vs Face",
                        "That sprite is in a Tab 5 FACE pool.\nTab 6 is Autobattle sprites only.",
                        "OK");
                    e.battleSprite = null;
                }
                else
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Assign Legend Battle Sprite");
                    PersistBattleGoodEvilProfile("EditLegendBattle");
                }
            }
            EditorGUI.BeginDisabledGroup(e.battleSprite == null);
            if (GUILayout.Button("Anim", GUILayout.Width(44), GUILayout.Height(56f)))
                OpenCombatAnimEditorForSprite(e.battleSprite);
            EditorGUI.EndDisabledGroup();
            if (GUILayout.Button("Clear", GUILayout.Width(56), GUILayout.Height(56f)))
            {
                Undo.RecordObject(battleGoodEvilProfile, "Clear Legend Battle Sprite");
                e.battleSprite = null;
                PersistBattleGoodEvilProfile("ClearLegendBattle");
            }
            EditorGUILayout.EndHorizontal();
            if (e.battleSprite != null)
            {
                Rect prev = GUILayoutUtility.GetRect(48f, 48f, GUILayout.ExpandWidth(false));
                DrawSprite(prev, e.battleSprite, Color.white);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    void DrawBattleBossSlots()
    {
        EditorGUILayout.HelpBox(
            "Wave 3–10+ boss battle sprites (lore-boss-wave-order). Soft-fail empty → CharacterDatabase / dreadLord fallback.",
            MessageType.None);
        battleBossSlotScroll = EditorGUILayout.BeginScrollView(battleBossSlotScroll, GUILayout.MinHeight(360f));
        var slots = battleGoodEvilProfile.evilBossSlots;
        for (int i = 0; i < slots.Count; i++)
        {
            var e = slots[i];
            if (e == null) continue;
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.BeginHorizontal();
            string label = string.IsNullOrEmpty(e.displayName) ? e.unitType.ToString() : e.displayName;
            EditorGUI.BeginChangeCheck();
            e.battleSprite = (Sprite)EditorGUILayout.ObjectField(
                label + "  ·  Suggested art 256×256 px", e.battleSprite, typeof(Sprite), false, GUILayout.Height(56f));
            if (EditorGUI.EndChangeCheck())
            {
                if (e.battleSprite != null && LegendPewPortraitApplier.IsFacePoolSprite(e.battleSprite))
                {
                    EditorUtility.DisplayDialog(
                        "Battle vs Face",
                        "That sprite is in a Tab 5 FACE pool.\nTab 6 is Autobattle sprites only.",
                        "OK");
                    e.battleSprite = null;
                }
                else
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Assign Boss Battle Sprite");
                    PersistBattleGoodEvilProfile("EditBossBattle");
                }
            }
            EditorGUI.BeginDisabledGroup(e.battleSprite == null);
            if (GUILayout.Button("Anim", GUILayout.Width(44), GUILayout.Height(56f)))
                OpenCombatAnimEditorForSprite(e.battleSprite);
            EditorGUI.EndDisabledGroup();
            if (GUILayout.Button("Clear", GUILayout.Width(56), GUILayout.Height(56f)))
            {
                Undo.RecordObject(battleGoodEvilProfile, "Clear Boss Battle Sprite");
                e.battleSprite = null;
                PersistBattleGoodEvilProfile("ClearBossBattle");
            }
            EditorGUILayout.EndHorizontal();
            if (e.battleSprite != null)
            {
                Rect prev = GUILayoutUtility.GetRect(48f, 48f, GUILayout.ExpandWidth(false));
                DrawSprite(prev, e.battleSprite, Color.white);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    /// <summary>
    /// tip: tab6-battle-combat-legend — attach Attack / Defend flipbooks to an exact battle sprite.
    /// </summary>
    void DrawBattleSpriteCombatAnims()
    {
        if (battleGoodEvilProfile == null)
        {
            EditorGUILayout.HelpBox(
                "BattleGoodEvilSpritePoolProfile missing — use Remap/Ensure on Tab 6 root first.",
                MessageType.Warning);
            return;
        }
        EditorGUILayout.HelpBox(
            "Attach Attack and/or Defend animations to one exact battle sprite (not a whole class).\n"
            + "1) Pick the idle/body sprite used in a troop pool or Legend/Boss slot.\n"
            + "2) Add Attack frames and/or Defend frames (from Object fields or Tab 1 selected splices).\n"
            + "3) SoftPromote Persist saves into BattleGoodEvilSpritePoolProfile — Force Sync keeps path backups.\n"
            + "Play: UnitVisualActor → ModularSpriteAnimator plays these on Attack lunge / Hit flash.\n"
            + "tip: tab6-battle-combat-legend",
            MessageType.Info);

        battleGoodEvilProfile.EnsureSlotsAndLists();
        EditorGUILayout.LabelField(
            "Bindings with frames: " + battleGoodEvilProfile.CountCombatAnimBindings()
            + " · total rows: " + (battleGoodEvilProfile.spriteCombatAnims?.Count ?? 0),
            EditorStyles.miniLabel);

        EditorGUILayout.BeginHorizontal();
        combatAnimPickSprite = (Sprite)EditorGUILayout.ObjectField(
            "Exact sprite", combatAnimPickSprite, typeof(Sprite), false);
        EditorGUI.BeginDisabledGroup(combatAnimPickSprite == null);
        if (GUILayout.Button("Bind / Edit", GUILayout.Width(100)))
        {
            Undo.RecordObject(battleGoodEvilProfile, "Bind Sprite Combat Anim");
            var b = battleGoodEvilProfile.UpsertCombatAnim(combatAnimPickSprite);
            selectedCombatAnimIndex = battleGoodEvilProfile.spriteCombatAnims.IndexOf(b);
            PersistBattleGoodEvilProfile("UpsertCombatAnim");
        }
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Use palette pick", GUILayout.Width(120)) && paletteSelectedSprite != null)
        {
            combatAnimPickSprite = paletteSelectedSprite;
            Undo.RecordObject(battleGoodEvilProfile, "Bind Palette Combat Anim");
            var b = battleGoodEvilProfile.UpsertCombatAnim(combatAnimPickSprite);
            selectedCombatAnimIndex = battleGoodEvilProfile.spriteCombatAnims.IndexOf(b);
            PersistBattleGoodEvilProfile("UpsertCombatAnimPalette");
        }
        EditorGUILayout.EndHorizontal();

        combatAnimFps = EditorGUILayout.Slider("Default FPS (new frames)", combatAnimFps, 1f, 24f);
        combatAnimLoop = EditorGUILayout.Toggle("Loop clips (usually off)", combatAnimLoop);

        EditorGUILayout.BeginHorizontal();
        int selCount = CountSelectedFrames();
        EditorGUI.BeginDisabledGroup(selectedCombatAnimIndex < 0 || selCount == 0);
        if (GUILayout.Button($"Tab 1 selected → Attack ({selCount})", GUILayout.Height(28)))
            PushSelectedFramesToCombatClip(attack: true);
        if (GUILayout.Button($"Tab 1 selected → Defend ({selCount})", GUILayout.Height(28)))
            PushSelectedFramesToCombatClip(attack: false);
        EditorGUI.EndDisabledGroup();
        EditorGUILayout.EndHorizontal();

        battleCombatAnimScroll = EditorGUILayout.BeginScrollView(battleCombatAnimScroll, GUILayout.MinHeight(320f));
        var list = battleGoodEvilProfile.spriteCombatAnims;
        if (list == null || list.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No per-sprite combat anims yet. Bind an exact sprite above, or press Anim on a troop/legend/boss row.",
                MessageType.Warning);
        }
        else
        {
            for (int i = 0; i < list.Count; i++)
            {
                var b = list[i];
                if (b == null) continue;
                b.EnsureLists();
                bool selected = i == selectedCombatAnimIndex;
                EditorGUILayout.BeginVertical(selected ? "selectionRect" : "box");
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Toggle(selected, "Edit", EditorStyles.miniButton, GUILayout.Width(44)))
                    selectedCombatAnimIndex = i;
                EditorGUI.BeginChangeCheck();
                b.anchorSprite = (Sprite)EditorGUILayout.ObjectField(
                    "Anchor #" + i + "  ·  Suggested art 256×256 px", b.anchorSprite, typeof(Sprite), false, GUILayout.Height(48f));
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Edit Combat Anim Anchor");
                    PersistBattleGoodEvilProfile("EditCombatAnimAnchor");
                }
                if (GUILayout.Button("×", GUILayout.Width(28), GUILayout.Height(48f)))
                {
                    Undo.RecordObject(battleGoodEvilProfile, "Remove Combat Anim");
                    list.RemoveAt(i);
                    if (selectedCombatAnimIndex >= list.Count)
                        selectedCombatAnimIndex = list.Count - 1;
                    PersistBattleGoodEvilProfile("RemoveCombatAnim");
                    i--;
                    EditorGUILayout.EndHorizontal();
                    EditorGUILayout.EndVertical();
                    continue;
                }
                EditorGUILayout.EndHorizontal();

                if (b.anchorSprite != null)
                {
                    Rect prev = GUILayoutUtility.GetRect(40f, 40f, GUILayout.ExpandWidth(false));
                    DrawSprite(prev, b.anchorSprite, Color.white);
                    EditorGUILayout.LabelField(b.anchorSprite.name, EditorStyles.miniLabel);
                }

                if (selected)
                {
                    DrawCombatClipEditor("Attack", b.attackClip, b.attackFramePaths);
                    DrawCombatClipEditor("Defend (Hit)", b.defendClip, b.defendFramePaths);
                    if (GUILayout.Button("SoftPromote Persist this binding", GUILayout.Height(24)))
                        PersistBattleGoodEvilProfile("PersistCombatAnimRow");
                }
                else
                {
                    EditorGUILayout.LabelField(
                        $"Attack {b.attackClip.FrameCount}f · Defend {b.defendClip.FrameCount}f"
                        + (string.IsNullOrEmpty(b.anchorAssetPath) ? "" : " · " + b.anchorAssetPath),
                        EditorStyles.miniLabel);
                }
                EditorGUILayout.EndVertical();
            }
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Spliced palette (pick as anchor)", EditorStyles.boldLabel);
        RefreshSplicedPalette();
        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.Height(100f));
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < splicedPalette.Count; i++)
        {
            Sprite sp = splicedPalette[i];
            if (sp == null) continue;
            Rect r = GUILayoutUtility.GetRect(48f, 48f, GUILayout.Width(48f), GUILayout.Height(48f));
            if (Event.current.type == EventType.Repaint)
                DrawSprite(r, sp, Color.white);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                paletteSelectedSprite = sp;
                combatAnimPickSprite = sp;
            }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }

    void DrawCombatClipEditor(string label, SpriteAnimClip clip, List<string> paths)
    {
        if (clip == null) return;
        clip.frames ??= new List<Sprite>();
        paths ??= new List<string>();
        EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
        EditorGUI.BeginChangeCheck();
        clip.framesPerSecond = EditorGUILayout.Slider(label + " FPS", clip.framesPerSecond, 1f, 24f);
        clip.loop = EditorGUILayout.Toggle(label + " Loop", clip.loop);
        int newCount = Mathf.Max(0, EditorGUILayout.IntField(label + " frame count", clip.frames.Count));
        while (clip.frames.Count < newCount) clip.frames.Add(null);
        while (clip.frames.Count > newCount) clip.frames.RemoveAt(clip.frames.Count - 1);
        for (int f = 0; f < clip.frames.Count; f++)
        {
            EditorGUILayout.BeginHorizontal();
            clip.frames[f] = (Sprite)EditorGUILayout.ObjectField(
                "  f" + f + "  ·  Suggested art 256×256 px", clip.frames[f], typeof(Sprite), false);
            if (GUILayout.Button("×", GUILayout.Width(24)))
            {
                clip.frames.RemoveAt(f);
                f--;
            }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button("Add empty " + label + " frame", GUILayout.Width(180)))
            clip.frames.Add(null);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(battleGoodEvilProfile, "Edit " + label + " Combat Clip");
            PersistBattleGoodEvilProfile("EditCombatClip:" + label);
        }
    }

    void PushSelectedFramesToCombatClip(bool attack)
    {
        if (battleGoodEvilProfile == null) return;
        battleGoodEvilProfile.EnsureSlotsAndLists();
        if (selectedCombatAnimIndex < 0
            || selectedCombatAnimIndex >= battleGoodEvilProfile.spriteCombatAnims.Count)
            return;
        var b = battleGoodEvilProfile.spriteCombatAnims[selectedCombatAnimIndex];
        if (b == null) return;
        b.EnsureLists();
        var frames = new List<Sprite>();
        for (int i = 0; i < croppedFrames.Count; i++)
        {
            if (i < frameSelected.Count && frameSelected[i] && croppedFrames[i] != null)
                frames.Add(croppedFrames[i]);
        }
        if (frames.Count == 0) return;
        Undo.RecordObject(battleGoodEvilProfile, attack ? "Push Attack Frames" : "Push Defend Frames");
        var clip = attack ? b.attackClip : b.defendClip;
        clip.frames = new List<Sprite>(frames);
        clip.framesPerSecond = Mathf.Max(0.1f, combatAnimFps);
        clip.loop = combatAnimLoop;
        clip.clipName = attack ? SpriteAnimClip.Attack : SpriteAnimClip.Defend;
        PersistBattleGoodEvilProfile(attack ? "PushAttackFrames" : "PushDefendFrames");
        Debug.Log("[DemonKnight] Combat anim " + (attack ? "Attack" : "Defend")
                  + " ← " + frames.Count + " Tab 1 frames on "
                  + (b.anchorSprite != null ? b.anchorSprite.name : "anchor"));
    }

    void OpenCombatAnimEditorForSprite(Sprite sp)
    {
        if (sp == null || battleGoodEvilProfile == null) return;
        Undo.RecordObject(battleGoodEvilProfile, "Open Combat Anim Editor");
        combatAnimPickSprite = sp;
        var b = battleGoodEvilProfile.UpsertCombatAnim(sp);
        selectedCombatAnimIndex = battleGoodEvilProfile.spriteCombatAnims.IndexOf(b);
        battleSideSection = BattleSideSection.CombatAnims;
        PersistBattleGoodEvilProfile("OpenCombatAnimEditor");
    }

    void DrawBattlePaletteQuickAdd(List<Sprite> pool)
    {
        EditorGUILayout.Space(8);
        EditorGUILayout.LabelField("Spliced palette (quick add)", EditorStyles.boldLabel);
        RefreshSplicedPalette();
        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.Height(120f));
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < splicedPalette.Count; i++)
        {
            Sprite sp = splicedPalette[i];
            if (sp == null) continue;
            Rect r = GUILayoutUtility.GetRect(56f, 56f, GUILayout.Width(56f), GUILayout.Height(56f));
            if (Event.current.type == EventType.Repaint)
                DrawSprite(r, sp, Color.white);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none))
            {
                paletteSelectedSprite = sp;
                if (TryAddBattlePoolSprite(pool, sp))
                    PersistBattleGoodEvilProfile("PaletteClickBattlePool");
            }
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndScrollView();
    }

    bool TryAddBattlePoolSprite(List<Sprite> pool, Sprite sp)
    {
        if (pool == null || sp == null) return false;
        if (LegendPewPortraitApplier.IsFacePoolSprite(sp))
        {
            Debug.LogWarning(
                "[DemonKnight] Soft-fail: refusing face-pool sprite '" + sp.name
                + "' as Tab 6 BATTLE. Use Tab 5 for faces.");
            EditorUtility.DisplayDialog(
                "Battle vs Face",
                "That sprite is already in a Tab 5 FACE pool.\n"
                + "Tab 6 is Autobattle UnitVisualActor sprites only.\n"
                + "Assign faces on Tab 5; pew bodies on Tab 4.",
                "OK");
            return false;
        }
        Undo.RecordObject(battleGoodEvilProfile, "Add Battle Pool Sprite");
        pool.Add(sp);
        return true;
    }

    /// <summary>
    /// Local copy of SomersetPewLayout.SeatShowsSprite — avoids CS0117 when tip Architect
    /// compiles before tip PewLayout lands (Break-Glass partial / stale Downloads).
    /// </summary>
    static bool SeatShowsSpriteSafe(int pewSeatIndex)
    {
        // tip: fix-architect-48-seat-preview — all 4 rows × 12 pews = 48 hitboxes.
        const int total = 48;
        const int seatsPerPew = 4;
        const int pewColumns = 3;
        const int visualRows = 4;
        int pew = Mathf.Clamp(pewSeatIndex, 0, total - 1) / seatsPerPew;
        int pewRow = pew / pewColumns;
        return pewRow < visualRows;
    }

    static Vector2 GetPlayNormalizedSeatPosition(PewAnchor[] pews, int globalSeatIndex)
        => GetPlayNormalizedSeatPosition(pews, globalSeatIndex, 1f, 0f);

    static Vector2 GetPlayNormalizedSeatPosition(
        PewAnchor[] pews, int globalSeatIndex, float spreadMul, float gap01)
        => SomersetPewLayout.GetStaticNormalizedSeatPosition(pews, globalSeatIndex, spreadMul, gap01);

    static float GetPlaySeatScale(PewAnchor[] pews, int globalSeatIndex)
    {
        if (pews == null || pews.Length == 0) return 1f;
        int remaining = Mathf.Clamp(globalSeatIndex, 0, SomersetPewLayout.TotalSeats - 1);
        for (int p = 0; p < pews.Length; p++)
        {
            int cap = Mathf.Max(1, pews[p].seatCapacity);
            if (remaining < cap) return pews[p].scale;
            remaining -= cap;
        }
        return pews[pews.Length - 1].scale;
    }

    Texture2D EnsureChurchBackgroundTexture()
    {
        if (cachedChurchBg != null) return cachedChurchBg;
        cachedChurchSprite = AssetDatabase.LoadAssetAtPath<Sprite>(ChurchBackgroundPath);
        cachedChurchBg = AssetDatabase.LoadAssetAtPath<Texture2D>(ChurchBackgroundPath);
        if (cachedChurchBg == null && cachedChurchSprite != null)
            cachedChurchBg = cachedChurchSprite.texture;
        return cachedChurchBg;
    }

    /// <summary>
    /// tip: battleground-architect-bg-slot — resolve Tab 2 battle still (Architect slot → default jpg).
    /// SoftPromote Persist untouched.
    /// </summary>
    Texture2D EnsureBattleBackgroundTexture()
    {
        if (cachedBattleBg != null) return cachedBattleBg;

        Sprite fromSlot = null;
        if (sceneBgProfile == null)
            sceneBgProfile = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
        sceneBgProfile?.EnsureDefaultEntries();
        try
        {
            var entry = sceneBgProfile != null
                ? sceneBgProfile.GetEntry(SceneBackgroundSlot.ChurchyardBattle)
                : null;
            fromSlot = SceneBackgroundApplier.ResolveSprite(entry);
        }
        catch { /* soft */ }

        if (fromSlot != null)
        {
            cachedBattleSprite = fromSlot;
            cachedBattleBg = fromSlot.texture;
            cachedBattleBgSourceLabel = "Architect · Churchyard Battle still";
            return cachedBattleBg;
        }

        cachedBattleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BattleBackgroundPathJpg);
        cachedBattleBg = AssetDatabase.LoadAssetAtPath<Texture2D>(BattleBackgroundPathJpg);
        if (cachedBattleBg == null)
        {
            cachedBattleSprite = AssetDatabase.LoadAssetAtPath<Sprite>(BattleBackgroundPathPng);
            cachedBattleBg = AssetDatabase.LoadAssetAtPath<Texture2D>(BattleBackgroundPathPng);
        }
        if (cachedBattleBg == null && cachedBattleSprite != null)
            cachedBattleBg = cachedBattleSprite.texture;
        if (cachedBattleBg != null)
            cachedBattleBgSourceLabel = "Default · Battlefield.jpg/png";
        else
            cachedBattleBgSourceLabel = "Missing still — attach jpg/png or drop Battlefield.jpg";
        return cachedBattleBg;
    }

    string ResolveBattleBackgroundSourceLabel()
    {
        EnsureBattleBackgroundTexture();
        return string.IsNullOrEmpty(cachedBattleBgSourceLabel)
            ? "(none)"
            : cachedBattleBgSourceLabel;
    }

    /// <summary>
    /// Draw Somerset church art preserveAspect inside canvas (letterbox like play Image).
    /// Returns the drawn content rect used for pew normalized mapping.
    /// </summary>
    Rect DrawChurchBackgroundInRect(Rect canvas, Vector2 pan, float zoomMul)
    {
        Texture2D tex = EnsureChurchBackgroundTexture();
        EditorGUI.DrawRect(canvas, new Color(0.06f, 0.05f, 0.07f, 1f));
        if (tex == null)
        {
            GUI.Label(canvas, "Missing " + ChurchBackgroundPath, EditorStyles.centeredGreyMiniLabel);
            return canvas;
        }

        float z = Mathf.Clamp(zoomMul, 0.5f, 3f);
        float spriteAspect = ChurchRefWidth / ChurchRefHeight;
        float rectAspect = canvas.width / Mathf.Max(1f, canvas.height);
        Rect content;
        if (spriteAspect > rectAspect)
        {
            float h = canvas.width / spriteAspect;
            content = new Rect(canvas.x, canvas.y + (canvas.height - h) * 0.5f, canvas.width, h);
        }
        else
        {
            float w = canvas.height * spriteAspect;
            content = new Rect(canvas.x + (canvas.width - w) * 0.5f, canvas.y, w, canvas.height);
        }

        // Zoom about content center + pan (pew math uses this same rect).
        Vector2 center = content.center + pan;
        float w2 = content.width * z;
        float h2 = content.height * z;
        Rect draw = new Rect(center.x - w2 * 0.5f, center.y - h2 * 0.5f, w2, h2);
        GUI.BeginClip(canvas);
        Rect local = new Rect(draw.x - canvas.x, draw.y - canvas.y, draw.width, draw.height);
        GUI.DrawTexture(local, tex, ScaleMode.StretchToFill, true);
        GUI.EndClip();
        return draw;
    }

    /// <summary>
    /// Same 14×8 cover rect as the battle background, used when the preview still is hidden.
    /// tip: fight-layout-on-video
    /// </summary>
    Rect ResolveBattlePlaneRect(Rect canvas, Vector2 pan, float zoomMul)
    {
        float z = Mathf.Clamp(zoomMul, 0.5f, 3f);
        float spriteAspect = BattleVideoPlaneWidth / Mathf.Max(0.01f, BattleVideoPlaneHeight);
        float rectAspect = canvas.width / Mathf.Max(1f, canvas.height);
        Rect content;
        if (spriteAspect > rectAspect)
        {
            float w = canvas.height * spriteAspect;
            content = new Rect(canvas.x + (canvas.width - w) * 0.5f, canvas.y, w, canvas.height);
        }
        else
        {
            float h = canvas.width / spriteAspect;
            content = new Rect(canvas.x, canvas.y + (canvas.height - h) * 0.5f, canvas.width, h);
        }

        Vector2 center = content.center + pan;
        float w2 = content.width * z;
        float h2 = content.height * z;
        return new Rect(center.x - w2 * 0.5f, center.y - h2 * 0.5f, w2, h2);
    }

    /// <summary>
    /// Authored formation point on the 14×8 background. Negative x is west/left.
    /// tip: fight-layout-on-video
    /// </summary>
    Vector2 BattleLayoutToScreen(Rect plane, Vector2 layout)
    {
        float w = Mathf.Max(1f, plane.width);
        float h = Mathf.Max(1f, plane.height);
        return new Vector2(
            plane.center.x + (layout.x / BattleVideoPlaneWidth) * w,
            plane.center.y - (layout.y / BattleVideoPlaneHeight) * h);
    }

    Vector2 ScreenToBattleLayout(Rect plane, Vector2 screen)
    {
        float w = Mathf.Max(1f, plane.width);
        float h = Mathf.Max(1f, plane.height);
        return new Vector2(
            ((screen.x - plane.center.x) / w) * BattleVideoPlaneWidth,
            -((screen.y - plane.center.y) / h) * BattleVideoPlaneHeight);
    }

    /// <summary>
    /// tip: battle-bg-fullscreen — draw battle still COVERING the canvas at video plane aspect (14×8).
    /// No letterbox bars / cropped inset — overflow clipped (matches Play cover). SoftPromote Persist untouched.
    /// </summary>
    Rect DrawBattleBackgroundInRect(Rect canvas, Vector2 pan, float zoomMul)
    {
        Texture2D tex = EnsureBattleBackgroundTexture();
        EditorGUI.DrawRect(canvas, new Color(0.07f, 0.06f, 0.05f, 1f));
        float z = Mathf.Clamp(zoomMul, 0.5f, 3f);
        float spriteAspect = BattleVideoPlaneWidth / Mathf.Max(0.01f, BattleVideoPlaneHeight);
        float rectAspect = canvas.width / Mathf.Max(1f, canvas.height);
        Rect content;
        // Cover (opposite of letterbox): fill canvas, clip overflow outside BeginClip.
        if (spriteAspect > rectAspect)
        {
            float w = canvas.height * spriteAspect;
            content = new Rect(canvas.x + (canvas.width - w) * 0.5f, canvas.y, w, canvas.height);
        }
        else
        {
            float h = canvas.width / spriteAspect;
            content = new Rect(canvas.x, canvas.y + (canvas.height - h) * 0.5f, canvas.width, h);
        }

        Vector2 center = content.center + pan;
        float w2 = content.width * z;
        float h2 = content.height * z;
        Rect draw = new Rect(center.x - w2 * 0.5f, center.y - h2 * 0.5f, w2, h2);

        GUI.BeginClip(canvas);
        Rect local = new Rect(draw.x - canvas.x, draw.y - canvas.y, draw.width, draw.height);
        if (tex != null)
            GUI.DrawTexture(local, tex, ScaleMode.StretchToFill, true);
        else
            GUI.Label(local, ResolveBattleBackgroundSourceLabel(), EditorStyles.centeredGreyMiniLabel);
        GUI.EndClip();

        // Labeled overlay like church stage — Andrew sees which BG plane he is editing.
        string label = "Churchyard Battle BG · " + ResolveBattleBackgroundSourceLabel()
                       + " · cover " + BattleVideoPlaneWidth.ToString("0") + "×"
                       + BattleVideoPlaneHeight.ToString("0") + " plane";
        Rect labelR = new Rect(canvas.x + 8f, canvas.y + 6f, canvas.width - 16f, 18f);
        EditorGUI.DrawRect(labelR, new Color(0f, 0f, 0f, 0.45f));
        GUI.Label(labelR, label, EditorStyles.whiteMiniLabel);
        return draw;
    }

    void DrawTab1ChurchPewPreview()
    {
        EditorGUILayout.LabelField("Church pew preview (assigned only)", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Shows StageLayoutProfile assigned pew sprites only — never auto-fills empty seats. "
            + "Assign on Tab 2 (palette → slot). Drag/scale on Tab 2 church canvas.",
            MessageType.None);
        if (stageProfile == null)
            stageProfile = AssetDatabase.LoadAssetAtPath<StageLayoutProfile>(StageProfilePath);
        EditorGUILayout.BeginHorizontal();
        tab1ChurchPreviewZoom = EditorGUILayout.Slider("Preview Zoom", tab1ChurchPreviewZoom, 0.6f, 2f);
        if (GUILayout.Button("Open Tab 2", GUILayout.Width(90)))
            tab = ArchitectTab.StagePlacer;
        if (GUILayout.Button("Reset", GUILayout.Width(60)))
        {
            tab1ChurchPreviewZoom = 1f;
            tab1ChurchPreviewPan = Vector2.zero;
        }
        EditorGUILayout.EndHorizontal();

        Rect canvas = GUILayoutUtility.GetRect(10, 220, GUILayout.ExpandWidth(true), GUILayout.MinHeight(200));
        Rect content = DrawChurchBackgroundInRect(canvas, tab1ChurchPreviewPan, tab1ChurchPreviewZoom);

        float pxScale = content.width / ChurchRefWidth;
        float pyScale = content.height / ChurchRefHeight;
        var anchors = SomersetPewLayout.CreateDefaultPews();
        var slots = stageProfile != null ? stageProfile.churchPewSlots : null;
        if (slots != null) EnsureChurchSlotsSeededFromPlayLayout(slots);

        int drawn = 0;
        if (slots != null)
        {
            for (int seat = 0; seat < SomersetPewLayout.TotalSeats && seat < slots.Count; seat++)
            {
                if (!SeatShowsSpriteSafe(seat)) continue;
                var s = slots[seat];
                if (s == null) continue;
                Sprite sp = ResolveSlotPreviewSprite(s);
                if (sp == null) continue; // assigned only — skip empty

                Vector2 norm = GetChurchNormalizedPosition(s, anchors, seat);
                Vector2 screen = NormToScreen(content, norm);
                float rowScale = GetPlaySeatScale(anchors, seat);
                float mul = Mathf.Clamp(s.scale.x > 0.01f ? s.scale.x : 1f, 0.2f, 3f);
                Vector2 hb = stageProfile != null ? stageProfile.ResolveChurchHitboxSize() : PlayPewBaseSize;
                float spr = stageProfile != null ? stageProfile.ResolveChurchSpriteScale() : 1.15f;
                float pw = hb.x * rowScale * mul * spr * pxScale;
                float ph = hb.y * rowScale * mul * spr * pyScale;
                Rect pr = new Rect(screen.x - pw * 0.5f, screen.y - ph * 0.88f, pw, ph);
                DrawSprite(pr, sp, Color.white);
                drawn++;
            }
        }

        Event e = Event.current;
        if (e.type == EventType.MouseDrag && canvas.Contains(e.mousePosition)
            && (e.button == 2 || (e.button == 0 && e.alt)))
        {
            tab1ChurchPreviewPan += e.delta;
            e.Use();
            Repaint();
        }
        GUI.Label(
            new Rect(canvas.x + 6f, canvas.yMax - 16f, canvas.width - 12f, 14f),
            drawn == 0
                ? "No assigned pew sprites — Tab 2 → Assign Palette Sprite → Slot"
                : drawn + " assigned · no auto-fill",
            EditorStyles.miniLabel);
    }

    Vector2 CanvasToScreen(Rect canvas, Vector2 world)
    {
        Vector2 c = canvas.center + stagePan;
        return new Vector2(c.x + world.x * stageZoom, c.y - world.y * stageZoom);
    }

    Vector2 ScreenToCanvas(Rect canvas, Vector2 screen)
    {
        Vector2 c = canvas.center + stagePan;
        return new Vector2((screen.x - c.x) / stageZoom, -(screen.y - c.y) / stageZoom);
    }

    void DrawSlotInspector()
    {
        var slots = ActiveSlots();
        EditorGUILayout.BeginVertical(GUILayout.Width(280));
        EditorGUILayout.LabelField("Slot Inspector", EditorStyles.boldLabel);
        if (slots == null || selectedSlot < 0 || selectedSlot >= slots.Count)
        {
            EditorGUILayout.HelpBox("Select a numbered handle.", MessageType.Info);
            EditorGUILayout.EndVertical();
            return;
        }
        var s = slots[selectedSlot];
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.LabelField($"Slot #{selectedSlot:00}", EditorStyles.boldLabel);
        s.slotNumber = selectedSlot;
        s.position = EditorGUILayout.Vector2Field("Position", s.position);
        s.scale = EditorGUILayout.Vector2Field("Scale", s.scale);
        s.aspectMultiplier = EditorGUILayout.Vector2Field("Aspect Multiplier", s.aspectMultiplier);
        s.sortingOrder = EditorGUILayout.IntField("Sorting Order", s.sortingOrder);
        s.previewOrOverrideSprite = (Sprite)EditorGUILayout.ObjectField(
            "Preview / Override Sprite  ·  Suggested art 256×256 px", s.previewOrOverrideSprite, typeof(Sprite), false);
        s.assignedCharacterId = EditorGUILayout.TextField("Assigned Character Id", s.assignedCharacterId ?? "");
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Slot Stat Upgrades", EditorStyles.miniBoldLabel);
        s.bonusHP = EditorGUILayout.IntField("Bonus HP", s.bonusHP);
        s.bonusATK = EditorGUILayout.IntField("Bonus ATK", s.bonusATK);
        s.bonusSPD = EditorGUILayout.IntField("Bonus SPD", s.bonusSPD);
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(stageProfile, "Edit Stage Slot");
            PersistStageProfile("EditSlotInspector");
        }

        EditorGUILayout.Space(4);
        EditorGUI.BeginDisabledGroup(paletteSelectedSprite == null);
        if (GUILayout.Button("Assign Palette Sprite → Slot", GUILayout.Height(26)))
            AssignPaletteToSelectedSlot();
        EditorGUI.EndDisabledGroup();
        EditorGUI.BeginDisabledGroup(ResolveSlotPreviewSprite(s) == null && paletteSelectedSprite == null);
        if (GUILayout.Button("Quick Add to Parallax Layer", GUILayout.Height(26)))
            QuickAddPreviewToParallax(ResolveSlotPreviewSprite(s) ?? paletteSelectedSprite);
        if (GUILayout.Button("Add Sprite → Pew Library (play)", GUILayout.Height(26)))
            AddSpriteToPewLibrary(ResolveSlotPreviewSprite(s) ?? paletteSelectedSprite);
        EditorGUI.EndDisabledGroup();

        if (GUILayout.Button("Clear Slot Preview"))
        {
            Undo.RecordObject(stageProfile, "Clear Slot Preview");
            s.previewOrOverrideSprite = null;
            s.assignedCharacterId = "";
            PersistStageProfile("ClearSlotPreview");
        }
        if (GUILayout.Button("Save StageLayoutProfile"))
            PersistStageProfile("SaveButton");
        EditorGUILayout.EndVertical();
    }

    Sprite ResolveSlotPreviewSprite(SlotTransformConfig s)
    {
        if (s == null) return null;
        if (s.previewOrOverrideSprite != null) return s.previewOrOverrideSprite;
        // tip: fix-assets-wipe-each-play — fall back to Tab 6 pool art on battle slots.
        if (stageView == StageViewMode.ChurchyardBattle)
            return ResolveBattleSlotPreviewSprite(s, battleSide, s.slotNumber);
        return null;
    }

    /// <summary>
    /// Full unit art on battle layout slots: override first, else Tab 6 Good/Evil pools.
    /// tip: fix-assets-wipe-each-play
    /// </summary>
    Sprite ResolveBattleSlotPreviewSprite(SlotTransformConfig s, BattleSlotSide side, int index)
    {
        if (s != null && s.previewOrOverrideSprite != null)
            return s.previewOrOverrideSprite;
        try
        {
            if (battleGoodEvilProfile == null)
                battleGoodEvilProfile = BattleGoodEvilSpritePoolProfile.Load();
            var pool = battleGoodEvilProfile;
            if (pool == null) return null;
            pool.RematerializeSpritesFromPaths();
            if (side == BattleSlotSide.Player)
            {
                UnitType[] cycle =
                {
                    UnitType.Peasant, UnitType.Warrior, UnitType.Knight, UnitType.Priest
                };
                UnitType t = cycle[Mathf.Abs(index) % cycle.Length];
                return FirstPoolSprite(pool.GetTroopOrWavePool(t))
                       ?? FirstPoolSprite(pool.peasantBattleSprites)
                       ?? FirstPoolSprite(pool.warriorBattleSprites)
                       ?? FirstPoolSprite(pool.knightBattleSprites);
            }
            UnitType[] evilCycle =
            {
                UnitType.DemonImp, UnitType.DemonHellhound, UnitType.DemonDreadLord
            };
            UnitType et = evilCycle[Mathf.Abs(index) % evilCycle.Length];
            return FirstPoolSprite(pool.GetTroopOrWavePool(et))
                   ?? FirstPoolSprite(pool.demonImpBattleSprites)
                   ?? FirstPoolSprite(pool.hellhoundBattleSprites)
                   ?? FirstPoolSprite(pool.dreadLordBattleSprites);
        }
        catch
        {
            return null;
        }
    }

    static Sprite FirstPoolSprite(List<Sprite> list)
    {
        if (list == null) return null;
        for (int i = 0; i < list.Count; i++)
            if (list[i] != null) return list[i];
        return null;
    }

    void DrawSplicedAndCharacterPalette()
    {
        RefreshSplicedPalette();

        EditorGUILayout.LabelField("Spliced Sprite Palette", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            $"Single-type sprites from {SplicedRootFolder}/ (default {DefaultExportFolder}). " +
            "Click a tile, then Assign to the selected slot. Quick Add → parallax layer.",
            MessageType.None);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Refresh Palette", GUILayout.Width(120)))
            RefreshSplicedPalette(force: true);
        if (paletteSelectedSprite != null)
            EditorGUILayout.LabelField($"Sprite: {paletteSelectedSprite.name}", EditorStyles.miniLabel);
        else
            EditorGUILayout.LabelField("Nothing selected", EditorStyles.miniLabel);
        EditorGUILayout.EndHorizontal();

        paletteScroll = EditorGUILayout.BeginScrollView(paletteScroll, GUILayout.Height(120));
        const float thumb = 48f;
        int cols = Mathf.Max(1, Mathf.FloorToInt((position.width - 40f) / (thumb + 6f)));
        EditorGUILayout.LabelField($"Sprites ({splicedPalette.Count})", EditorStyles.miniBoldLabel);
        DrawSpritePaletteRow(splicedPalette, cols, thumb);
        EditorGUILayout.EndScrollView();
    }

    void DrawSpritePaletteRow(List<Sprite> sprites, int cols, float thumb)
    {
        if (sprites == null || sprites.Count == 0)
        {
            EditorGUILayout.LabelField("  (empty — Save Splices from Tab 1)", EditorStyles.miniLabel);
            return;
        }
        EditorGUILayout.BeginHorizontal();
        for (int i = 0; i < sprites.Count; i++)
        {
            if (i > 0 && i % cols == 0)
            {
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.BeginHorizontal();
            }
            var sp = sprites[i];
            Rect r = GUILayoutUtility.GetRect(thumb, thumb, GUILayout.Width(thumb), GUILayout.Height(thumb));
            if (sp != null) DrawSprite(r, sp, Color.white);
            else EditorGUI.DrawRect(r, new Color(0.2f, 0.2f, 0.2f));
            bool sel = sp != null && sp == paletteSelectedSprite;
            if (sel) DrawRectOutline(r, new Color(1f, 0.85f, 0.2f), 2f);
            if (Event.current.type == EventType.MouseDown && r.Contains(Event.current.mousePosition))
            {
                paletteSelectedSprite = sp;
                Event.current.Use();
                Repaint();
            }
        }
        EditorGUILayout.EndHorizontal();
    }

    void AssignPaletteToSelectedSlot()
    {
        var slots = ActiveSlots();
        if (slots == null || selectedSlot < 0 || selectedSlot >= slots.Count) return;
        if (paletteSelectedSprite == null) return;
        if (stageProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(stageProfile)))
        {
            stageProfile = ArthurianStageLayoutProfileEnsure.EnsureAsset();
            slots = ActiveSlots();
            if (slots == null || selectedSlot < 0 || selectedSlot >= slots.Count) return;
        }
        var s = slots[selectedSlot];
        Undo.RecordObject(stageProfile, "Assign Palette To Slot");
        s.previewOrOverrideSprite = paletteSelectedSprite;
        // Clear other church seats' accidental copies? No — only this slot.
        PersistStageProfile("AssignPalette");
        Debug.Log(
            $"[DemonKnight] Assigned '{paletteSelectedSprite.name}' → church seat #{selectedSlot:00} only "
            + $"(persisted → {AssetDatabase.GetAssetPath(stageProfile)}).");
        Repaint();
    }

    void QuickAddPreviewToParallax(Sprite sp)
    {
        if (stageProfile == null || sp == null) return;
        stageProfile.parallaxLayers ??= new List<StageParallaxLayer>();
        Undo.RecordObject(stageProfile, "Quick Add Parallax Layer");
        stageProfile.parallaxLayers.Add(new StageParallaxLayer
        {
            layerName = sp.name,
            layerSprite = sp,
            sortingOrder = stageProfile.parallaxLayers.Count,
            layerTint = Color.white,
            swayFrequency = 1f,
            scrollSpeed = new Vector2(0.05f, 0f),
            swayAmplitude = new Vector2(0f, 0.02f)
        });
        EditorUtility.SetDirty(stageProfile);
        // Also register into pew ModularSpriteLibrary so play can use the same splice.
        AddSpriteToPewLibrary(sp);
        Debug.Log($"[DemonKnight] Quick-added parallax layer '{sp.name}' (+ pew library)");
        Repaint();
    }

    /// <summary>Register a Spliced/Sprite into ModularSpriteLibrary.basePoses + Resources copy.</summary>
    void AddSpriteToPewLibrary(Sprite sp)
    {
        if (sp == null) return;
        if (ArthurianStageLayoutProfileEnsure.IsPaperdollPlaceholderName(sp.name))
        {
            Debug.LogWarning("[DemonKnight] Refusing placeholder " + sp.name + " for pew library.");
            return;
        }
        EnsureLibraryAsset();
        if (targetLibrary == null) return;
        targetLibrary.ClearPaperdollLayersKeepSprites();
        targetLibrary.basePoses = AppendSprite(targetLibrary.basePoses, sp);
        // Dedup by name.
        var list = new List<Sprite>();
        var seen = new HashSet<string>();
        if (targetLibrary.basePoses != null)
        {
            foreach (var s in targetLibrary.basePoses)
            {
                if (s == null || !seen.Add(s.name)) continue;
                if (ArthurianStageLayoutProfileEnsure.IsPaperdollPlaceholderName(s.name)) continue;
                list.Add(s);
            }
        }
        targetLibrary.basePoses = list.ToArray();
        EditorUtility.SetDirty(targetLibrary);
        AssetDatabase.SaveAssets();
        SyncLibraryToResources();
        TownsfolkVisualApplier.SetLibrary(null);
        Debug.Log($"[DemonKnight] Pew library += '{sp.name}' (basePoses={list.Count}). New Game to see in pews.");
    }

    void RefreshSplicedPalette(bool force = false)
    {
        if (!force && EditorApplication.timeSinceStartup - lastPaletteRefresh < 2.0) return;
        lastPaletteRefresh = EditorApplication.timeSinceStartup;
        splicedPalette.Clear();
        if (!AssetDatabase.IsValidFolder(SplicedRootFolder))
        {
            EnsureFolder(SplicedRootFolder);
            return;
        }
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { SplicedRootFolder });
        var seen = new HashSet<string>();
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (!seen.Add(path)) continue;
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp != null) splicedPalette.Add(sp);
        }
        splicedPalette.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
    }

    void AutoArrangeOverflowFormation()
    {
        if (stageProfile == null) return;
        stageProfile.EnsureSlotCounts();
        Undo.RecordObject(stageProfile, "Auto-Arrange 48/20 Aisle-Outward");
        // tip: fix-assets-wipe-each-play — Good 48 LEFT / Evil 20 RIGHT; front from aisle outward.
        stageProfile.ApplyAisleOutwardBattleDefaults(preservePreviewSprites: true);
        EditorUtility.SetDirty(stageProfile);
        PersistStageProfile("AutoArrangeBattle48x20");
        stageView = StageViewMode.ChurchyardBattle;
        battleSide = BattleSlotSide.Player;
        Debug.Log(
            "[DemonKnight] Auto-arranged battle layout: good 0.."
            + (StageLayoutProfile.PlayerBattleCount - 1)
            + " LEFT aisle-outward; evil 0.."
            + (StageLayoutProfile.EnemyBattleCount - 1)
            + " RIGHT aisle-outward.");
        Repaint();
    }

    void DrawParallaxAndFxDrawer()
    {
        EditorGUILayout.LabelField("Stage Layers & FX", EditorStyles.boldLabel);
        stageProfile.parallaxLayers ??= new List<StageParallaxLayer>();
        EditorGUI.BeginChangeCheck();
        stageProfile.enableRainFX = EditorGUILayout.Toggle("Rain FX", stageProfile.enableRainFX);
        stageProfile.enableLightningFlashes = EditorGUILayout.Toggle("Lightning Flashes", stageProfile.enableLightningFlashes);
        stageProfile.enableCandleFlicker = EditorGUILayout.Toggle("Candle Flicker (lights)", stageProfile.enableCandleFlicker);
        // tip: battleground-yellow-boxes — yellow SoftQuad candle boxes off unless debug flag.
        using (new EditorGUI.DisabledScope(!stageProfile.enableCandleFlicker))
        {
            stageProfile.showDebugCandleSprites = EditorGUILayout.Toggle(
                new GUIContent(
                    "Debug Candle SoftQuads",
                    "OFF by default. When on, spawns solid yellow SoftQuad placeholders (look like debug boxes on the battleground)."),
                stageProfile.showDebugCandleSprites);
        }
        if (EditorGUI.EndChangeCheck())
            EditorUtility.SetDirty(stageProfile);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Parallax Layer"))
        {
            Undo.RecordObject(stageProfile, "Add Parallax Layer");
            stageProfile.parallaxLayers.Add(new StageParallaxLayer
            {
                layerName = $"Layer {stageProfile.parallaxLayers.Count}",
                layerTint = Color.white,
                swayFrequency = 1f
            });
            EditorUtility.SetDirty(stageProfile);
        }
        EditorGUILayout.EndHorizontal();

        parallaxScroll = EditorGUILayout.BeginScrollView(parallaxScroll, GUILayout.MaxHeight(180));
        for (int i = 0; i < stageProfile.parallaxLayers.Count; i++)
        {
            var layer = stageProfile.parallaxLayers[i];
            if (layer == null) continue;
            EditorGUILayout.BeginVertical("box");
            EditorGUI.BeginChangeCheck();
            EditorGUILayout.BeginHorizontal();
            layer.layerName = EditorGUILayout.TextField(layer.layerName);
            if (GUILayout.Button("↑", GUILayout.Width(24)) && i > 0)
            {
                (stageProfile.parallaxLayers[i - 1], stageProfile.parallaxLayers[i]) =
                    (stageProfile.parallaxLayers[i], stageProfile.parallaxLayers[i - 1]);
            }
            if (GUILayout.Button("↓", GUILayout.Width(24)) && i < stageProfile.parallaxLayers.Count - 1)
            {
                (stageProfile.parallaxLayers[i + 1], stageProfile.parallaxLayers[i]) =
                    (stageProfile.parallaxLayers[i], stageProfile.parallaxLayers[i + 1]);
            }
            if (GUILayout.Button("X", GUILayout.Width(24)))
            {
                Undo.RecordObject(stageProfile, "Remove Parallax Layer");
                stageProfile.parallaxLayers.RemoveAt(i);
                EditorUtility.SetDirty(stageProfile);
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndVertical();
                break;
            }
            EditorGUILayout.EndHorizontal();
            layer.layerSprite = (Sprite)EditorGUILayout.ObjectField("Sprite", layer.layerSprite, typeof(Sprite), false);
            layer.sortingOrder = EditorGUILayout.IntField("Sorting Order", layer.sortingOrder);
            layer.scrollSpeed = EditorGUILayout.Vector2Field("Scroll Speed", layer.scrollSpeed);
            layer.swayAmplitude = EditorGUILayout.Vector2Field("Sway Amplitude", layer.swayAmplitude);
            layer.swayFrequency = EditorGUILayout.FloatField("Sway Frequency", layer.swayFrequency);
            layer.layerTint = EditorGUILayout.ColorField("Tint", layer.layerTint);
            if (EditorGUI.EndChangeCheck())
                EditorUtility.SetDirty(stageProfile);
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Shared helpers
    // ═══════════════════════════════════════════════════════════════════════

    void EnsureLibraryAsset()
    {
        if (targetLibrary != null) return;
        targetLibrary = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(DefaultLibraryPath);
        if (targetLibrary != null) return;
        string dir = Path.GetDirectoryName(DefaultLibraryPath)?.Replace('\\', '/');
        if (!string.IsNullOrEmpty(dir)) EnsureFolder(dir);
        targetLibrary = CreateInstance<ModularSpriteLibrary>();
        targetLibrary.EnsureSizedArrays();
        targetLibrary.animClips = new List<ModularAnimRegistration>();
        AssetDatabase.CreateAsset(targetLibrary, DefaultLibraryPath);
        AssetDatabase.SaveAssets();
    }

    /// <summary>
    /// Fully local wipe — NO PackageVersion.Wipe* / Bootstrap.Clear* (CS0117 when tip Architect
    /// lands before tip PackageVersion/Bootstrap).
    /// </summary>
    string ClearPaperdollLibraryLocal()
    {
        var log = new System.Text.StringBuilder();
        log.AppendLine("Architect local wipe (no PackageVersion/Bootstrap deps)");
        const string artPath = DefaultLibraryPath;
        const string resPath = "Assets/Resources/Art/Modular/ModularSpriteLibrary.asset";
        const string splicedFolder = DefaultExportFolder;

        EnsureFolder("Assets/Art/Modular");
        EnsureFolder("Assets/Resources/Art/Modular");
        EnsureFolder(splicedFolder);
        EnsureLibraryAsset();

        // Import Spliced/Sprite PNGs into basePoses; clear outfits/heads/props + legacy clips.
        var spliced = new List<Sprite>();
        if (AssetDatabase.IsValidFolder(splicedFolder))
        {
            foreach (string g in AssetDatabase.FindAssets("t:Sprite", new[] { splicedFolder }))
            {
                var sp = AssetDatabase.LoadAssetAtPath<Sprite>(AssetDatabase.GUIDToAssetPath(g));
                if (sp == null) continue;
                string n = sp.name ?? "";
                if (n.StartsWith("Pose_", StringComparison.OrdinalIgnoreCase)) continue;
                if (n.StartsWith("Outfit_", StringComparison.OrdinalIgnoreCase)) continue;
                if (n.StartsWith("Head_", StringComparison.OrdinalIgnoreCase)) continue;
                if (n.StartsWith("DK_", StringComparison.OrdinalIgnoreCase)) continue;
                if (n.IndexOf("Prepared_Pose", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (n.IndexOf("Prepared_Outfit", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                spliced.Add(sp);
            }
            spliced.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        }

        void WipeLib(ModularSpriteLibrary lib, string path)
        {
            if (lib == null) return;
            lib.outfits = Array.Empty<Sprite>();
            lib.heads = Array.Empty<ModularHeadEntry>();
            lib.props = Array.Empty<Sprite>();
            if (lib.animClips != null)
            {
                lib.animClips.RemoveAll(e =>
                    e == null || !string.Equals(e.category, "Sprite", StringComparison.OrdinalIgnoreCase));
            }
            if (spliced.Count > 0)
                lib.basePoses = spliced.ToArray();
            else
            {
                // Empty — never seed Pose_/Outfit_ silhouette placeholders.
                lib.basePoses = new Sprite[4];
            }
            EditorUtility.SetDirty(lib);
            log.AppendLine("Wiped " + path + " spliced=" + spliced.Count);
        }

        WipeLib(targetLibrary, artPath);
        AssetDatabase.SaveAssets();

        if (AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(resPath) != null)
            AssetDatabase.DeleteAsset(resPath);
        if (!string.IsNullOrEmpty(AssetDatabase.GetAssetPath(targetLibrary)))
            AssetDatabase.CopyAsset(AssetDatabase.GetAssetPath(targetLibrary), resPath);
        var res = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(resPath);
        WipeLib(res, resPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        targetLibrary = AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(artPath);
        TownsfolkVisualApplier.SetLibrary(null);
        log.AppendLine(spliced.Count == 0
            ? "No Spliced/Sprite yet — pews solid color until Save Splices."
            : "Pew library ← Assets/Art/Spliced/Sprite. New Game → outfit=NULL.");
        return log.ToString().TrimEnd();
    }

    void SyncLibraryToResources()
    {
        if (targetLibrary == null) return;
        string resourcesDir = "Assets/Resources/Art/Modular";
        EnsureFolder(resourcesDir);
        string resourcesAsset = resourcesDir + "/ModularSpriteLibrary.asset";
        string srcPath = AssetDatabase.GetAssetPath(targetLibrary);
        if (string.IsNullOrEmpty(srcPath)) return;
        if (AssetDatabase.LoadAssetAtPath<ModularSpriteLibrary>(resourcesAsset) != null)
            AssetDatabase.DeleteAsset(resourcesAsset);
        AssetDatabase.CopyAsset(srcPath, resourcesAsset);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        TownsfolkVisualApplier.SetLibrary(null);
    }

    static void EnsureFolder(string folder)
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

    static Texture2D LoadReadableCopy(Texture2D source, string path)
    {
        if (source == null) return null;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        bool wasReadable = false;
        TextureImporterCompression wasCompression = TextureImporterCompression.Uncompressed;
        FilterMode wasFilter = FilterMode.Bilinear;
        if (importer != null)
        {
            wasReadable = importer.isReadable;
            wasCompression = importer.textureCompression;
            wasFilter = importer.filterMode;
            importer.isReadable = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            source = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
        Texture2D copy = null;
        try
        {
            RenderTexture rt = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(source, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            copy = new Texture2D(source.width, source.height, TextureFormat.RGBA32, false);
            copy.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            copy.Apply();
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);
        }
        finally
        {
            if (importer != null)
            {
                importer.isReadable = wasReadable;
                importer.textureCompression = wasCompression;
                importer.filterMode = wasFilter;
                importer.SaveAndReimport();
            }
        }
        return copy;
    }

    static Texture2D KeyOut(Texture2D src, Color key, float tolerance)
    {
        int w = src.width, h = src.height;
        var dst = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color32[] pixels = src.GetPixels32();
        byte kr = (byte)Mathf.RoundToInt(key.r * 255f);
        byte kg = (byte)Mathf.RoundToInt(key.g * 255f);
        byte kb = (byte)Mathf.RoundToInt(key.b * 255f);
        float tol = Mathf.Max(0f, tolerance);
        for (int i = 0; i < pixels.Length; i++)
        {
            Color32 p = pixels[i];
            float dist = Mathf.Abs(p.r - kr) + Mathf.Abs(p.g - kg) + Mathf.Abs(p.b - kb);
            if (dist <= tol * 3f)
                pixels[i] = new Color32(0, 0, 0, 0);
        }
        dst.SetPixels32(pixels);
        dst.Apply();
        return dst;
    }

    static List<RectInt> FindOpaqueIslands(Texture2D tex)
    {
        int w = tex.width, h = tex.height;
        var pixels = tex.GetPixels32();
        var visited = new bool[w * h];
        var islands = new List<RectInt>();
        int[] qx = new int[w * h];
        int[] qy = new int[w * h];

        bool Opaque(int x, int y) => pixels[y * w + x].a > 8;

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int i = y * w + x;
                if (visited[i] || !Opaque(x, y)) continue;
                int qh = 0, qt = 0;
                qx[qt] = x; qy[qt] = y; qt++;
                visited[i] = true;
                int minX = x, maxX = x, minY = y, maxY = y;
                while (qh < qt)
                {
                    int cx = qx[qh], cy = qy[qh]; qh++;
                    minX = Mathf.Min(minX, cx); maxX = Mathf.Max(maxX, cx);
                    minY = Mathf.Min(minY, cy); maxY = Mathf.Max(maxY, cy);
                    for (int dy = -1; dy <= 1; dy++)
                    for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = cx + dx, ny = cy + dy;
                        if (nx < 0 || ny < 0 || nx >= w || ny >= h) continue;
                        int ni = ny * w + nx;
                        if (visited[ni] || !Opaque(nx, ny)) continue;
                        visited[ni] = true;
                        qx[qt] = nx; qy[qt] = ny; qt++;
                    }
                }
                int bw = maxX - minX + 1;
                int bh = maxY - minY + 1;
                if (bw >= 4 && bh >= 4)
                    islands.Add(new RectInt(minX, minY, bw, bh));
            }
        }
        islands.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        return islands;
    }

    static void ConfigurePreparedImporter(string assetPath)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;
        importer.SaveAndReimport();
    }

    static void ConfigureGridImporter(string assetPath, int cols, int rows, int cellW, int cellH)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;

        var metas = new List<SpriteMetaData>();
        int idx = 0;
        // Unity sprite rects: y=0 at bottom
        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
        int texH = tex != null ? tex.height : rows * cellH;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                int x = col * cellW;
                int yFromTop = row * cellH;
                int y = texH - yFromTop - cellH;
                metas.Add(new SpriteMetaData
                {
                    name = Path.GetFileNameWithoutExtension(assetPath) + "_" + idx,
                    rect = new Rect(x, Mathf.Max(0, y), cellW, cellH),
                    alignment = (int)SpriteAlignment.Center,
                    pivot = new Vector2(0.5f, 0.5f)
                });
                idx++;
            }
        }
#pragma warning disable CS0618 // TextureImporter.spritesheet — keep until ISpriteEditorDataProvider migrate
        importer.spritesheet = metas.ToArray();
#pragma warning restore CS0618
        importer.SaveAndReimport();
    }

    static void ConfigureIslandImporter(string assetPath, List<RectInt> islands)
    {
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.isReadable = true;
        var metas = new SpriteMetaData[islands.Count];
        for (int i = 0; i < islands.Count; i++)
        {
            var r = islands[i];
            metas[i] = new SpriteMetaData
            {
                name = Path.GetFileNameWithoutExtension(assetPath) + "_" + i,
                rect = new Rect(r.x, r.y, r.width, r.height),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f)
            };
        }
#pragma warning disable CS0618 // TextureImporter.spritesheet — keep until ISpriteEditorDataProvider migrate
        importer.spritesheet = metas;
#pragma warning restore CS0618
        importer.SaveAndReimport();
    }

    static int ParseTrailingIndex(string name)
    {
        if (string.IsNullOrEmpty(name)) return -1;
        int us = name.LastIndexOf('_');
        if (us < 0) return -1;
        return int.TryParse(name.Substring(us + 1), out int n) ? n : -1;
    }

    static void DrawSprite(Rect rect, Sprite sprite, Color tint)
    {
        if (sprite == null || sprite.texture == null) return;
        Rect tr = sprite.textureRect;
        Rect uv = new Rect(
            tr.x / sprite.texture.width,
            tr.y / sprite.texture.height,
            tr.width / sprite.texture.width,
            tr.height / sprite.texture.height);
        float aspect = tr.width / Mathf.Max(1f, tr.height);
        Rect draw = rect;
        if (aspect > draw.width / Mathf.Max(1f, draw.height))
        {
            float h = draw.width / aspect;
            draw.y += (draw.height - h) * 0.5f;
            draw.height = h;
        }
        else
        {
            float w = draw.height * aspect;
            draw.x += (draw.width - w) * 0.5f;
            draw.width = w;
        }
        GUI.color = tint;
        GUI.DrawTextureWithTexCoords(draw, sprite.texture, uv, true);
        GUI.color = Color.white;
    }

    static void DrawRectOutline(Rect r, Color c, float t)
    {
        EditorGUI.DrawRect(new Rect(r.x, r.y, r.width, t), c);
        EditorGUI.DrawRect(new Rect(r.x, r.yMax - t, r.width, t), c);
        EditorGUI.DrawRect(new Rect(r.x, r.y, t, r.height), c);
        EditorGUI.DrawRect(new Rect(r.xMax - t, r.y, t, r.height), c);
    }

    // ===== SoftPromote: direct embedded BuildPersist + SoftInvoke belt =====
    // tip: fix-architect-layout-editor-gone — SoftPromote Persist restores Promote*IntoResources.
    static Type ResolveArchitectBuildPersistType()
    {
        return Type.GetType("ArthurianArchitectBuildPersist")
               ?? Type.GetType("ArthurianArchitectBuildPersist, Assembly-CSharp-Editor")
               ?? typeof(ArthurianArtArchitectWindow).Assembly.GetType("ArthurianArchitectBuildPersist");
    }

    /// <summary>
    /// Reflection belt when direct SoftPromote throws. Must match Promote*(profile, bool swapLiveRefs=false).
    /// tip: fix-architect-layout-editor-gone — prior SoftInvoke required Length==1 and missed every Promote*.
    /// </summary>
    static void SoftInvokePromote(string methodName, object arg)
    {
        try
        {
            // SoftPromote: if Profile MonoScripts still missing, arg may be null / type unload — soft-fail.
            // tip: fix-architect-pool-load-list
            if (arg == null)
            {
                Debug.LogWarning("[DemonKnight] SoftPromote " + methodName + " soft-fail: null profile (types missing?)");
                return;
            }
            Type t = ResolveArchitectBuildPersistType();
            if (t == null)
            {
                Debug.LogWarning(
                    "[DemonKnight] SoftPromote no-op: ArthurianArchitectBuildPersist missing — "
                    + "run Force Sync / Escape tip (" + UiBuildId + ").");
                return;
            }

            MethodInfo m = null;
            Type argType = arg.GetType();
            // tip: fix-architect-layout-editor-gone — SoftPromote optional bool swapLiveRefs
            // Promote*IntoResources signatures are (Profile p, bool swapLiveRefs = false).
            // GetMethod([profileType]) and Length==1 never matched → "SoftPromote missing method".
            foreach (MethodInfo cand in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (cand.Name != methodName) continue;
                ParameterInfo[] ps = cand.GetParameters();
                if (ps.Length < 1 || ps.Length > 2) continue;
                if (!ps[0].ParameterType.IsAssignableFrom(argType)) continue;
                if (ps.Length == 2 && ps[1].ParameterType != typeof(bool)) continue;
                m = cand;
                // Prefer the (profile, bool) overload used by build prepare + Editor Persist.
                if (ps.Length == 2) break;
            }

            if (m == null)
            {
                Debug.LogWarning("[DemonKnight] SoftPromote missing method " + methodName);
                return;
            }

            ParameterInfo[] invokePs = m.GetParameters();
            if (invokePs.Length >= 2)
                m.Invoke(null, new object[] { arg, false }); // Editor SoftPromote: keep live ObjectField refs
            else
                m.Invoke(null, new[] { arg });
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote " + methodName + " soft-fail: " + ex.Message);
        }
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 7 — Combat Timeline (anim / SFX / VFX keyframes → battle runtime)
    // tip: architect-tab7-combat-timeline — SoftPromote Persist class untouched.
    // ═══════════════════════════════════════════════════════════════════════

    void PersistCombatPresentationProfile(string reason)
    {
        if (combatPresentationProfile == null)
            combatPresentationProfile = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
        if (combatPresentationProfile == null) return;

        // Always write the live Resources profile battle loads — never a named pool snapshot.
        var live = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
        if (live != null && !ReferenceEquals(live, combatPresentationProfile))
        {
            UnitCombatPresentationProfile.CopyEntries(combatPresentationProfile, live);
            combatPresentationProfile = live;
        }
        string path = AssetDatabase.GetAssetPath(combatPresentationProfile);
        if (!string.IsNullOrEmpty(path)
            && path.Replace('\\', '/').IndexOf("/ArchitectPools/Combat/", StringComparison.OrdinalIgnoreCase) >= 0
            && live != null)
        {
            UnitCombatPresentationProfile.CopyEntries(combatPresentationProfile, live);
            combatPresentationProfile = live;
            path = AssetDatabase.GetAssetPath(combatPresentationProfile);
        }
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogWarning("[DemonKnight] Tab 7 Persist refused — no asset path (" + reason + ")");
            return;
        }

        combatPresentationProfile.EnsureUnitsAndSlots();
        SyncCombatPresentationAssetPaths(combatPresentationProfile);
        EditorUtility.SetDirty(combatPresentationProfile);
        AssetDatabase.SaveAssets();
        try { CombatPresentationPlayer.InvalidateCache(); } catch { /* ignore */ }
        Debug.Log("[DemonKnight] Tab 7 Combat Timeline persisted (" + reason + ") → " + path);
    }

    static void SyncCombatPresentationAssetPaths(UnitCombatPresentationProfile p)
    {
        if (p == null) return;
        p.EnsureUnitsAndSlots();
        for (int u = 0; u < p.units.Count; u++)
        {
            var entry = p.units[u];
            if (entry?.slots == null) continue;
            for (int s = 0; s < entry.slots.Count; s++)
            {
                var slot = entry.slots[s];
                if (slot?.keyframes == null) continue;
                for (int k = 0; k < slot.keyframes.Count; k++)
                {
                    var key = slot.keyframes[k];
                    if (key == null) continue;
                    key.EnsureLists();
                    key.SyncFrameHolds();
                    if (key.customClip != null)
                        key.customClip.framesPerSecond = slot.animatorFps;
                    if (key.customClip?.frames != null)
                    {
                        key.animFramePaths ??= new List<string>();
                        key.animFramePaths.Clear();
                        for (int f = 0; f < key.customClip.frames.Count; f++)
                        {
                            var sp = key.customClip.frames[f];
                            string ap = sp != null ? AssetDatabase.GetAssetPath(sp) : "";
                            key.animFramePaths.Add(ap ?? "");
                        }
                    }
                    if (key.audioClip != null)
                        key.audioClipPath = AssetDatabase.GetAssetPath(key.audioClip) ?? key.audioClipPath;
                    if (key.vfxPrefab != null)
                        key.vfxPrefabPath = AssetDatabase.GetAssetPath(key.vfxPrefab) ?? key.vfxPrefabPath;
                }
            }
        }
    }

    void DrawCombatTimelineTab()
    {
        TickCombatTimelinePlayback();

        EditorGUILayout.LabelField("Combat Timeline — Anim / SFX / VFX", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Author per-unit battle presentation profiles on a video-editing-style timeline.\n"
            + "Pick a unit → action/stance/taunt slot → add Animation, Sound, and Effect keyframes.\n"
            + "Save lands on " + CombatPresentationProfilePath + " (Resources — battle runtime loads this).\n"
            + "Named snapshots: " + ArchitectPoolsCombatFolder + ".\n"
            + "Battle hook: UnitVisualActor.PlayAttackLunge → CombatPresentationPlayer "
            + "(basic_attack_1) / PlayHitFlash → get_hit (falls back to defend) / PlayDefendStance → defend.\n"
            + "Editor Preview (no Play Mode): Play / scrub the timeline to see animation frames and hear SFX at their key times.\n"
            + "Live battle actor preview still needs Play Mode / March.\n"
            + "tip: " + UiBuildId,
            MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        combatPresentationProfile = (UnitCombatPresentationProfile)EditorGUILayout.ObjectField(
            "UnitCombatPresentationProfile", combatPresentationProfile,
            typeof(UnitCombatPresentationProfile), false);
        if (GUILayout.Button("Reload from disk", GUILayout.Width(120)))
            ReloadProfilesFromDisk("Tab7Reload");
        EditorGUILayout.EndHorizontal();

        if (combatPresentationProfile == null
            || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(combatPresentationProfile)))
        {
            EditorGUILayout.HelpBox(
                "Tab 7 profile missing — Ensure creates Resources/UnitCombatPresentationProfile.asset.",
                MessageType.Warning);
            if (GUILayout.Button("Ensure Combat Presentation Profile Asset", GUILayout.Height(26)))
                combatPresentationProfile = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
            if (combatPresentationProfile == null) return;
        }
        combatPresentationProfile.EnsureUnitsAndSlots();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save UnitCombatPresentationProfile", GUILayout.Height(26)))
            PersistCombatPresentationProfile("SaveButton");
        if (GUILayout.Button("Ping Asset", GUILayout.Width(90)))
        {
            Selection.activeObject = combatPresentationProfile;
            EditorGUIUtility.PingObject(combatPresentationProfile);
        }
        EditorGUILayout.EndHorizontal();

        DrawNamedPoolProfileBar(
            "Tab 7 COMBAT",
            ArchitectPoolsCombatFolder,
            "t:UnitCombatPresentationProfile",
            ref combatPoolSaveName,
            ref combatPoolLoadIndex,
            ref combatPoolSavedNames,
            SaveNamedCombatPoolProfile,
            LoadNamedCombatPoolProfile);

        EditorGUILayout.LabelField(
            "Asset: " + AssetDatabase.GetAssetPath(combatPresentationProfile), EditorStyles.miniLabel);

        EditorGUILayout.Space(4);
        EditorGUILayout.BeginHorizontal();
        UnitType nextUnit = (UnitType)EditorGUILayout.EnumPopup("Unit", combatTimelineUnit);
        if (GUILayout.Button("Peasant", GUILayout.Width(70)))
            nextUnit = UnitType.Peasant;
        if (GUILayout.Button("Warrior", GUILayout.Width(70)))
            nextUnit = UnitType.Warrior;
        if (GUILayout.Button("Knight", GUILayout.Width(70)))
            nextUnit = UnitType.Knight;
        if (nextUnit != combatTimelineUnit)
        {
            combatTimelineUnit = nextUnit;
            combatTimelineSlotDefaulted = false;
        }
        EditorGUILayout.EndHorizontal();

        var entry = combatPresentationProfile.FindUnit(combatTimelineUnit);
        if (entry == null)
        {
            EditorGUILayout.HelpBox("No entry for " + combatTimelineUnit, MessageType.Warning);
            return;
        }
        entry.EnsureDefaultSlots();
        if (!combatTimelineSlotDefaulted || combatTimelineSlotDefaultUnit != combatTimelineUnit)
        {
            combatTimelineSlotDefaulted = true;
            combatTimelineSlotDefaultUnit = combatTimelineUnit;
            for (int i = 0; i < entry.slots.Count; i++)
            {
                if (entry.slots[i] != null
                    && string.Equals(entry.slots[i].slotId, CombatPresentationSlots.BasicAttack1,
                        StringComparison.OrdinalIgnoreCase))
                {
                    combatTimelineSlotIndex = i;
                    break;
                }
            }
        }

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.BeginVertical(GUILayout.Width(220));
        EditorGUILayout.LabelField("Slots (Action / Stance / Taunt)", EditorStyles.boldLabel);
        combatTimelineSlotScroll = EditorGUILayout.BeginScrollView(combatTimelineSlotScroll, GUILayout.Height(220));
        for (int i = 0; i < entry.slots.Count; i++)
        {
            var slot = entry.slots[i];
            if (slot == null) continue;
            string label = $"[{slot.kind}] {slot.displayName}";
            if (string.Equals(slot.slotId, CombatPresentationSlots.BasicAttack1, StringComparison.OrdinalIgnoreCase)
                || string.Equals(slot.slotId, CombatPresentationSlots.Action1, StringComparison.OrdinalIgnoreCase)
                || string.Equals(slot.slotId, "action1", StringComparison.OrdinalIgnoreCase)
                || string.Equals(slot.displayName, "Action 1", StringComparison.OrdinalIgnoreCase))
                label += " · battle attack";
            else if (string.Equals(slot.slotId, CombatPresentationSlots.GetHit, StringComparison.OrdinalIgnoreCase))
                label += " · battle hit";
            else if (string.Equals(slot.slotId, CombatPresentationSlots.Defend, StringComparison.OrdinalIgnoreCase))
                label += " · battle Block";
            if (slot.HasCustomAnimFrames) label += " · frames";
            else if (slot.HasContent) label += $" · {slot.keyframes.Count} keys (no frames)";
            if (GUILayout.Toggle(combatTimelineSlotIndex == i, label, EditorStyles.miniButton))
            {
                if (combatTimelineSlotIndex != i)
                {
                    combatTimelineSlotIndex = i;
                    StopCombatTimelinePlayback();
                }
            }
        }
        EditorGUILayout.EndScrollView();
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("+ Action"))
            AddCombatSlot(entry, CombatPresentationSlotKind.Action);
        if (GUILayout.Button("+ Stance"))
            AddCombatSlot(entry, CombatPresentationSlotKind.Stance);
        if (GUILayout.Button("+ Taunt"))
            AddCombatSlot(entry, CombatPresentationSlotKind.Taunt);
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();

        combatTimelineSlotIndex = Mathf.Clamp(combatTimelineSlotIndex, 0, Mathf.Max(0, entry.slots.Count - 1));
        var activeSlot = entry.slots.Count > 0 ? entry.slots[combatTimelineSlotIndex] : null;
        EditorGUILayout.BeginVertical();
        if (activeSlot == null)
        {
            EditorGUILayout.HelpBox("Select or add a slot.", MessageType.Info);
            EditorGUILayout.EndVertical();
            EditorGUILayout.EndHorizontal();
            return;
        }

        Undo.RecordObject(combatPresentationProfile, "Edit Combat Slot");
        activeSlot.EnsureLists();
        activeSlot.displayName = EditorGUILayout.TextField("Slot Name", activeSlot.displayName);
        bool canonicalSlot =
            string.Equals(activeSlot.slotId, CombatPresentationSlots.Idle, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.BasicAttack1, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.GetHit, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.Defend, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.Heal, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.Taunt, StringComparison.OrdinalIgnoreCase);
        if (canonicalSlot)
            EditorGUILayout.LabelField("Slot Id", activeSlot.slotId);
        else
            activeSlot.slotId = EditorGUILayout.TextField("Slot Id", activeSlot.slotId);
        bool battleAttackSlot =
            string.Equals(activeSlot.slotId, CombatPresentationSlots.BasicAttack1, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, CombatPresentationSlots.Action1, StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.slotId, "action1", StringComparison.OrdinalIgnoreCase)
            || string.Equals(activeSlot.displayName, "Action 1", StringComparison.OrdinalIgnoreCase);
        bool getHitSlot = string.Equals(activeSlot.slotId, CombatPresentationSlots.GetHit, StringComparison.OrdinalIgnoreCase);
        bool defendSlot = string.Equals(activeSlot.slotId, CombatPresentationSlots.Defend, StringComparison.OrdinalIgnoreCase);
        if (!battleAttackSlot && !getHitSlot && !defendSlot)
        {
            EditorGUILayout.HelpBox(
                "Attack faces play Basic Attack 1 or Action 1 when that slot has custom frames. "
                + "The attacker leaps toward the target while that clip plays, then returns to its slot. "
                + "Incoming hits play Get Hit. Block faces play Defend. Heal faces play Heal when that slot has custom frames, otherwise a popup. "
                + "FRONT and BACK both roll. Idle / other custom slots preview here but do not replace the battle attack.",
                MessageType.Warning);
        }
        else if (battleAttackSlot)
        {
            EditorGUILayout.HelpBox(
                "This slot plays when a unit rolls Attack, including FRONT. The sprite leaps toward the target during the clip. "
                + "Assign custom frames, Save, then March. Tab 7 frames win over Tab 6 Attack clips when this slot has custom frames. "
                + "Keys without frames do not play in battle. Combat does not wait out a hold of up to 5 seconds.",
                MessageType.Info);
        }
        else if (getHitSlot)
        {
            EditorGUILayout.HelpBox(
                "This slot plays when the unit takes a connecting hit. "
                + "Assign custom frames, Save, then March. "
                + "If Get Hit has no frames, battle plays Defend so older profiles still show a reaction.",
                MessageType.Info);
        }
        else if (defendSlot)
        {
            EditorGUILayout.HelpBox(
                "This slot plays when the unit rolls Block. "
                + "Incoming hits play Get Hit when that slot has custom frames. "
                + "Assign custom frames, Save, then March.",
                MessageType.Info);
        }
        activeSlot.kind = (CombatPresentationSlotKind)EditorGUILayout.EnumPopup("Kind", activeSlot.kind);
        activeSlot.durationSec = Mathf.Max(0.05f, EditorGUILayout.FloatField("Duration (sec)", activeSlot.durationSec));

        EditorGUILayout.LabelField("Animator + Time Grid", EditorStyles.boldLabel);
        activeSlot.animatorFps = EditorGUILayout.Slider("Animator FPS", activeSlot.animatorFps, 1f, 60f);
        EditorGUILayout.BeginHorizontal();
        activeSlot.gridIntervalSec = EditorGUILayout.Slider("Grid (sec)", activeSlot.gridIntervalSec, 0.01f, 5f);
        if (GUILayout.Button("0.10", GUILayout.Width(42))) activeSlot.gridIntervalSec = 0.10f;
        if (GUILayout.Button("0.25", GUILayout.Width(42))) activeSlot.gridIntervalSec = 0.25f;
        if (GUILayout.Button("0.50", GUILayout.Width(42))) activeSlot.gridIntervalSec = 0.50f;
        if (GUILayout.Button("1.00", GUILayout.Width(42))) activeSlot.gridIntervalSec = 1.00f;
        EditorGUILayout.EndHorizontal();
        activeSlot.snapToGrid = EditorGUILayout.Toggle("Snap to Grid", activeSlot.snapToGrid);
        activeSlot.EnsureLists();
        EditorGUILayout.HelpBox(
            "Animator FPS is set on this slot — not on a keyframe. "
            + "Timeline keys snap to the time grid. Each sprite/frame can hold for up to 5 seconds.",
            MessageType.None);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button(combatTimelinePlaying ? "Pause Preview" : "Play Preview", GUILayout.Width(110)))
            ToggleCombatTimelinePlayback(activeSlot);
        if (GUILayout.Button("Stop", GUILayout.Width(50)))
            StopCombatTimelinePlayback();
        EditorGUI.BeginChangeCheck();
        float scrubbed = EditorGUILayout.Slider("Playhead", combatTimelinePlayhead, 0f, activeSlot.durationSec);
        if (EditorGUI.EndChangeCheck())
            ScrubCombatTimelinePreview(activeSlot, activeSlot.SnapTime(scrubbed));
        EditorGUILayout.EndHorizontal();

        DrawCombatTimelinePreview(activeSlot);
        DrawCombatTimelineTracks(activeSlot);

        EditorGUILayout.BeginHorizontal();
        combatAddTrack = (CombatTimelineTrack)EditorGUILayout.EnumPopup(combatAddTrack, GUILayout.Width(100));
        if (GUILayout.Button("Add Keyframe at Playhead", GUILayout.Height(22)))
        {
            Undo.RecordObject(combatPresentationProfile, "Add Combat Keyframe");
            var key = new CombatTimelineKeyframe
            {
                timeSec = activeSlot.SnapTime(combatTimelinePlayhead),
                track = combatAddTrack,
                label = combatAddTrack.ToString(),
                animStateName = activeSlot.slotId == CombatPresentationSlots.GetHit
                    ? SpriteAnimClip.Hit
                    : (activeSlot.slotId == CombatPresentationSlots.Defend
                        ? SpriteAnimClip.Defend
                        : SpriteAnimClip.Attack)
            };
            key.EnsureLists();
            activeSlot.keyframes.Add(key);
            combatTimelineSelectedKey = activeSlot.keyframes.Count - 1;
            PersistCombatPresentationProfile("AddKeyframe");
        }
        if (GUILayout.Button("Delete Selected Key", GUILayout.Width(140))
            && combatTimelineSelectedKey >= 0
            && combatTimelineSelectedKey < activeSlot.keyframes.Count)
        {
            Undo.RecordObject(combatPresentationProfile, "Delete Combat Keyframe");
            activeSlot.keyframes.RemoveAt(combatTimelineSelectedKey);
            combatTimelineSelectedKey = -1;
            PersistCombatPresentationProfile("DeleteKeyframe");
        }
        EditorGUILayout.EndHorizontal();

        DrawCombatKeyframeInspector(activeSlot);

        EditorGUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginDisabledGroup(!EditorApplication.isPlaying);
        if (GUILayout.Button("Preview on Live Battle Actors (Play Mode)", GUILayout.Height(28)))
            PreviewCombatSlotOnLiveActors(combatTimelineUnit, activeSlot);
        EditorGUI.EndDisabledGroup();
        if (GUILayout.Button("Seed Peasant Basic Attack 1 (demo keys)", GUILayout.Height(28)))
            SeedPeasantBasicAttackDemo(entry, activeSlot);
        EditorGUILayout.EndHorizontal();
        if (!EditorApplication.isPlaying)
            EditorGUILayout.HelpBox(
                "Enter Play Mode (March into Autobattle) to Preview on live UnitVisualActors.",
                MessageType.None);

        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
    }

    void AddCombatSlot(UnitCombatPresentationEntry entry, CombatPresentationSlotKind kind)
    {
        if (entry == null || combatPresentationProfile == null) return;
        Undo.RecordObject(combatPresentationProfile, "Add Combat Slot");
        string baseId = kind switch
        {
            CombatPresentationSlotKind.Stance => "stance",
            CombatPresentationSlotKind.Taunt => "taunt",
            _ => "action"
        };
        int n = 1;
        string id;
        do { id = baseId + "_" + n; n++; }
        while (entry.FindSlot(id) != null);
        var slot = new CombatPresentationSlot
        {
            slotId = id,
            displayName = kind + " " + (n - 1),
            kind = kind,
            durationSec = 1f,
            keyframes = new List<CombatTimelineKeyframe>()
        };
        slot.EnsureLists();
        entry.slots.Add(slot);
        combatTimelineSlotIndex = entry.slots.Count - 1;
        PersistCombatPresentationProfile("AddSlot");
    }

    void DrawCombatTimelineTracks(CombatPresentationSlot slot)
    {
        Rect trackRect = GUILayoutUtility.GetRect(10, 96, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(trackRect, new Color(0.12f, 0.12f, 0.14f, 1f));
        float dur = Mathf.Max(0.05f, slot.durationSec);
        float pad = 4f;
        float rowH = (trackRect.height - pad * 2f) / 3f;
        string[] rowNames = { "ANIM", "SFX", "VFX" };
        CombatTimelineTrack[] rows =
        {
            CombatTimelineTrack.Animation,
            CombatTimelineTrack.Sound,
            CombatTimelineTrack.Effect
        };
        Color[] rowColors =
        {
            new Color(0.35f, 0.55f, 0.95f, 0.9f),
            new Color(0.95f, 0.75f, 0.25f, 0.9f),
            new Color(0.45f, 0.9f, 0.45f, 0.9f)
        };

        for (int r = 0; r < 3; r++)
        {
            Rect row = new Rect(trackRect.x + pad, trackRect.y + pad + r * rowH, trackRect.width - pad * 2f, rowH - 2f);
            EditorGUI.DrawRect(row, new Color(0.18f, 0.18f, 0.2f, 1f));
            GUI.Label(new Rect(row.x + 4f, row.y, 48f, row.height), rowNames[r], EditorStyles.miniLabel);

            if (slot.keyframes == null) continue;
            for (int i = 0; i < slot.keyframes.Count; i++)
            {
                var key = slot.keyframes[i];
                if (key == null || key.track != rows[r]) continue;
                float x = row.x + 52f + (row.width - 56f) * Mathf.Clamp01(key.timeSec / dur);
                Rect kr = new Rect(x - 5f, row.y + 2f, 10f, row.height - 4f);
                bool sel = combatTimelineSelectedKey == i;
                EditorGUI.DrawRect(kr, sel ? Color.white : rowColors[r]);
                if (Event.current.type == EventType.MouseDown && kr.Contains(Event.current.mousePosition))
                {
                    combatTimelineSelectedKey = i;
                    combatTimelinePlayhead = slot.SnapTime(key.timeSec);
                    Event.current.Use();
                    GUI.changed = true;
                }
            }
        }

        // tip: tab7-fps-time-grid — draw customizable time grid over tracks, under playhead.
        float grid = Mathf.Max(0.01f, slot.gridIntervalSec);
        float trackLeft = trackRect.x + pad + 52f;
        float trackUsable = trackRect.width - pad * 2f - 56f;
        for (float gt = 0f; gt <= dur + 0.0001f; gt += grid)
        {
            float gx = trackLeft + trackUsable * Mathf.Clamp01(gt / dur);
            bool major = Mathf.Abs(gt - Mathf.Round(gt)) < 0.001f || grid >= 0.5f;
            EditorGUI.DrawRect(
                new Rect(gx, trackRect.y + pad, 1f, trackRect.height - pad * 2f),
                major ? new Color(0.55f, 0.55f, 0.6f, 0.55f) : new Color(0.35f, 0.35f, 0.4f, 0.35f));
        }

        // Playhead
        float px = trackRect.x + pad + 52f
                   + (trackRect.width - pad * 2f - 56f) * Mathf.Clamp01(combatTimelinePlayhead / dur);
        EditorGUI.DrawRect(new Rect(px - 1f, trackRect.y + pad, 2f, trackRect.height - pad * 2f),
            new Color(1f, 0.35f, 0.35f, 1f));

        // Scrub click on track — keep Editor preview sprite in sync and audition SFX under the playhead.
        if (Event.current.type == EventType.MouseDown && trackRect.Contains(Event.current.mousePosition)
            && Event.current.button == 0)
        {
            float local = Event.current.mousePosition.x - (trackRect.x + pad + 52f);
            float usable = trackRect.width - pad * 2f - 56f;
            float next = Mathf.Clamp01(local / Mathf.Max(1f, usable)) * dur;
            ScrubCombatTimelinePreview(slot, slot.SnapTime(next));
            Event.current.Use();
            Repaint();
        }
    }

    void DrawCombatKeyframeInspector(CombatPresentationSlot slot)
    {
        EditorGUILayout.LabelField("Keyframe Inspector", EditorStyles.boldLabel);
        if (combatTimelineSelectedKey < 0 || combatTimelineSelectedKey >= slot.keyframes.Count)
        {
            EditorGUILayout.HelpBox("Click a diamond on the timeline to edit a keyframe.", MessageType.None);
            return;
        }
        var key = slot.keyframes[combatTimelineSelectedKey];
        if (key == null) return;
        key.EnsureLists();
        Undo.RecordObject(combatPresentationProfile, "Edit Combat Keyframe");
        key.timeSec = slot.SnapTime(EditorGUILayout.FloatField("Time (sec)", key.timeSec));
        key.track = (CombatTimelineTrack)EditorGUILayout.EnumPopup("Track", key.track);
        key.label = EditorGUILayout.TextField("Label", key.label ?? "");

        switch (key.track)
        {
            case CombatTimelineTrack.Animation:
                key.animStateName = EditorGUILayout.TextField("Anim State", key.animStateName ?? SpriteAnimClip.Attack);
                EditorGUILayout.LabelField(
                    "FPS comes from the slot Animator FPS (" + slot.animatorFps.ToString("0.#")
                    + "). A keyframe does not set FPS.");
                key.customClip.loop = EditorGUILayout.Toggle("Loop", key.customClip.loop);
                EditorGUILayout.LabelField("Custom Frames — Hold (sec) syncs each sprite, max 5s. 0 = use Animator FPS.");
                key.SyncFrameHolds();
                int removeFrame = -1;
                for (int i = 0; i < key.customClip.frames.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    key.customClip.frames[i] = (Sprite)EditorGUILayout.ObjectField(
                        key.customClip.frames[i], typeof(Sprite), false);
                    float hold = i < key.frameHoldSec.Count ? key.frameHoldSec[i] : 0f;
                    hold = EditorGUILayout.FloatField(hold, GUILayout.Width(48));
                    GUILayout.Label("s", GUILayout.Width(12));
                    if (GUILayout.Button("×", GUILayout.Width(22))) removeFrame = i;
                    EditorGUILayout.EndHorizontal();
                    if (i < key.frameHoldSec.Count)
                        key.frameHoldSec[i] = hold <= 0f ? 0f : Mathf.Clamp(hold, 0.01f, CombatTimelineKeyframe.MaxFrameHoldSec);
                }
                if (removeFrame >= 0)
                {
                    key.customClip.frames.RemoveAt(removeFrame);
                    if (removeFrame < key.frameHoldSec.Count) key.frameHoldSec.RemoveAt(removeFrame);
                }
                if (GUILayout.Button("Add Frame Slot", GUILayout.Width(120)))
                {
                    key.customClip.frames.Add(null);
                    key.frameHoldSec.Add(0f);
                }
                if (paletteSelectedSprite != null && GUILayout.Button("Push Palette Sprite → Frames", GUILayout.Width(220)))
                {
                    key.customClip.frames.Add(paletteSelectedSprite);
                    key.frameHoldSec.Add(0f);
                }
                key.SyncFrameHolds();
                break;
            case CombatTimelineTrack.Sound:
                key.audioClip = (AudioClip)EditorGUILayout.ObjectField("Audio Clip", key.audioClip, typeof(AudioClip), false);
                key.audioVolume = EditorGUILayout.Slider("Volume", key.audioVolume, 0f, 1f);
                break;
            case CombatTimelineTrack.Effect:
                key.vfxPrefab = (GameObject)EditorGUILayout.ObjectField("VFX Prefab", key.vfxPrefab, typeof(GameObject), false);
                key.vfxLocalOffset = EditorGUILayout.Vector3Field("Local Offset", key.vfxLocalOffset);
                key.vfxDuration = Mathf.Max(0.05f, EditorGUILayout.FloatField("VFX Life (sec)", key.vfxDuration));
                break;
        }

        if (GUILayout.Button("Apply Keyframe Edits → Save", GUILayout.Height(22)))
            PersistCombatPresentationProfile("EditKeyframe");
        else if (GUI.changed)
            PersistCombatPresentationProfile("EditKeyframeLive");
    }

    void ToggleCombatTimelinePlayback(CombatPresentationSlot slot)
    {
        if (combatTimelinePlaying)
        {
            combatTimelinePlaying = false;
            StopCombatTimelinePreviewAudio();
            return;
        }
        combatTimelinePlaying = true;
        combatTimelinePlayStartEditorTime = EditorApplication.timeSinceStartup;
        combatTimelinePlayStartPlayhead = combatTimelinePlayhead;
        if (combatTimelinePlayhead >= slot.durationSec - 0.001f)
        {
            combatTimelinePlayhead = 0f;
            combatTimelinePlayStartPlayhead = 0f;
            combatPreviewFiredSoundKeys.Clear();
        }
        combatTimelinePrevPlayhead = combatTimelinePlayhead;
        // Fire SFX sitting on the start playhead (including t=0) when preview starts.
        FireCombatPreviewSoundsAt(slot, combatTimelinePlayhead);
        UpdateCombatPreviewLabels(slot);
    }

    void StopCombatTimelinePlayback()
    {
        combatTimelinePlaying = false;
        combatTimelinePlayhead = 0f;
        combatTimelinePrevPlayhead = 0f;
        combatPreviewFiredSoundKeys.Clear();
        combatPreviewSfxLabel = "";
        StopCombatTimelinePreviewAudio();
    }

    void TickCombatTimelinePlayback()
    {
        if (!combatTimelinePlaying || combatPresentationProfile == null) return;
        var entry = combatPresentationProfile.FindUnit(combatTimelineUnit);
        if (entry == null || entry.slots == null || entry.slots.Count == 0) return;
        combatTimelineSlotIndex = Mathf.Clamp(combatTimelineSlotIndex, 0, entry.slots.Count - 1);
        var slot = entry.slots[combatTimelineSlotIndex];
        if (slot == null) return;
        float elapsed = (float)(EditorApplication.timeSinceStartup - combatTimelinePlayStartEditorTime);
        float prev = combatTimelinePlayhead;
        combatTimelinePlayhead = combatTimelinePlayStartPlayhead + elapsed;
        if (combatTimelinePlayhead >= slot.durationSec)
        {
            combatTimelinePlayhead = slot.durationSec;
            combatTimelinePlaying = false;
        }
        FireCombatPreviewSoundsBetween(slot, prev, combatTimelinePlayhead);
        UpdateCombatPreviewLabels(slot);
        combatTimelinePrevPlayhead = combatTimelinePlayhead;
        Repaint();
    }

    /// <summary>
    /// tip: tab7-timeline-preview — Editor preview of the selected slot (anim frames + SFX).
    /// Works without Play Mode. Live battle actor preview stays on the Play Mode button.
    /// SoftPromote Persist untouched. Uses UnityEngine.Object qualification (CS0104 belt).
    /// </summary>
    void DrawCombatTimelinePreview(CombatPresentationSlot slot)
    {
        if (slot == null) return;
        slot.EnsureLists();
        UpdateCombatPreviewLabels(slot);

        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Editor Preview — Animation + SFX", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Play Preview / scrub to hear SFX at key times and see the active animation frame. "
            + "No Play Mode required. Animator FPS and the time grid live on the slot. "
            + "Assign AudioClips on Sound keys; custom frames on Animation keys "
            + "(empty anim frames fall back to the Tab 6 battle sprite + Tab 6 Attack/Defend flipbook). "
            + "Hold (sec) on each custom frame can run up to 5 seconds.",
            MessageType.None);

        EditorGUILayout.BeginHorizontal();
        Rect previewRect = GUILayoutUtility.GetRect(168f, 168f, GUILayout.Width(168f), GUILayout.Height(168f));
        EditorGUI.DrawRect(previewRect, new Color(0.08f, 0.08f, 0.1f, 1f));
        Sprite frame = ResolveCombatPreviewSprite(slot, combatTimelinePlayhead, out int frameIndex, out int frameCount);
        if (frame != null && frame.texture != null)
        {
            Rect uv = SpritePreviewUv(frame);
            Rect inner = new Rect(previewRect.x + 8f, previewRect.y + 8f, previewRect.width - 16f, previewRect.height - 16f);
            GUI.DrawTextureWithTexCoords(inner, frame.texture, uv, true);
        }
        else
        {
            GUI.Label(previewRect, "No sprite", EditorStyles.centeredGreyMiniLabel);
        }

        EditorGUILayout.BeginVertical();
        EditorGUILayout.LabelField(
            $"t = {combatTimelinePlayhead:0.00}s / {slot.durationSec:0.00}s",
            EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Anim: " + (string.IsNullOrEmpty(combatPreviewAnimLabel) ? "(idle / Tab 6 sprite)" : combatPreviewAnimLabel));
        if (frameCount > 0)
            EditorGUILayout.LabelField($"Frame {Mathf.Clamp(frameIndex + 1, 1, frameCount)} / {frameCount}");
        EditorGUILayout.LabelField("SFX: " + (string.IsNullOrEmpty(combatPreviewSfxLabel) ? "—" : combatPreviewSfxLabel));
        EditorGUILayout.LabelField(
            combatTimelinePlaying ? "Playing…" : "Paused / scrubbing",
            EditorStyles.miniLabel);
        if (GUILayout.Button("Audition SFX at Playhead", GUILayout.Width(180)))
        {
            FireCombatPreviewSoundsAt(slot, combatTimelinePlayhead);
            UpdateCombatPreviewLabels(slot);
        }
        EditorGUILayout.EndVertical();
        EditorGUILayout.EndHorizontal();
    }

    void ScrubCombatTimelinePreview(CombatPresentationSlot slot, float nextPlayhead)
    {
        if (slot == null) return;
        float prev = combatTimelinePlayhead;
        combatTimelinePlaying = false;
        combatTimelinePlayhead = Mathf.Clamp(nextPlayhead, 0f, Mathf.Max(0.05f, slot.durationSec));
        if (combatTimelinePlayhead + 0.0001f < prev)
        {
            // Scrubbing backward — reset fired SFX so forward scrub can re-audition.
            combatPreviewFiredSoundKeys.Clear();
            StopCombatTimelinePreviewAudio();
        }
        FireCombatPreviewSoundsBetween(slot, prev, combatTimelinePlayhead);
        FireCombatPreviewSoundsAt(slot, combatTimelinePlayhead);
        UpdateCombatPreviewLabels(slot);
        combatTimelinePrevPlayhead = combatTimelinePlayhead;
    }

    void UpdateCombatPreviewLabels(CombatPresentationSlot slot)
    {
        combatPreviewAnimLabel = "";
        if (slot?.keyframes == null) return;
        CombatTimelineKeyframe anim = FindActiveAnimKey(slot, combatTimelinePlayhead);
        if (anim != null)
        {
            combatPreviewAnimLabel = string.IsNullOrEmpty(anim.label)
                ? (anim.animStateName ?? SpriteAnimClip.Attack)
                : anim.label + " · " + (anim.animStateName ?? SpriteAnimClip.Attack);
        }
    }

    Sprite ResolveCombatPreviewSprite(
        CombatPresentationSlot slot, float playhead, out int frameIndex, out int frameCount)
    {
        frameIndex = 0;
        frameCount = 0;
        Sprite fallback = null;
        try { fallback = BattleGoodEvilSpritePoolApplier.ResolveBattleSprite(combatTimelineUnit); }
        catch { /* soft */ }

        CombatTimelineKeyframe anim = FindActiveAnimKey(slot, playhead);
        if (anim == null)
            return fallback;

        anim.EnsureLists();
        anim.RematerializeFromPaths();
        if (anim.customClip != null && anim.customClip.FrameCount > 0)
        {
            frameCount = anim.customClip.FrameCount;
            float fps = Mathf.Max(1f, slot.animatorFps);
            float elapsed = Mathf.Max(0f, playhead - anim.timeSec);
            int idx = anim.ResolveFrameIndex(elapsed, fps, anim.customClip.loop);
            frameIndex = idx;
            Sprite custom = anim.customClip.FrameAt(idx);
            return custom != null ? custom : fallback;
        }

        // No custom frames — use Tab 6 Attack/Defend flipbook for this battle sprite when bound.
        SpriteCombatAnimBinding binding = null;
        try
        {
            if (fallback != null)
                binding = BattleGoodEvilSpritePoolApplier.FindCombatAnimBinding(fallback);
        }
        catch { /* soft */ }

        SpriteAnimClip clip = null;
        string state = anim.animStateName ?? "";
        if (binding != null)
        {
            binding.EnsureLists();
            if (string.Equals(state, SpriteAnimClip.Idle, StringComparison.OrdinalIgnoreCase))
                clip = null;
            else if (string.Equals(state, SpriteAnimClip.Hit, StringComparison.OrdinalIgnoreCase)
                     || string.Equals(state, SpriteAnimClip.Defend, StringComparison.OrdinalIgnoreCase))
                clip = binding.defendClip;
            else
                clip = binding.attackClip;
        }

        if (clip != null && clip.FrameCount > 0)
        {
            frameCount = clip.FrameCount;
            float fps = Mathf.Max(1f, slot.animatorFps);
            float elapsed = Mathf.Max(0f, playhead - anim.timeSec);
            int idx = Mathf.FloorToInt(elapsed * fps);
            if (clip.loop && frameCount > 0) idx %= frameCount;
            else idx = Mathf.Clamp(idx, 0, frameCount - 1);
            frameIndex = idx;
            Sprite fr = clip.FrameAt(idx);
            if (fr != null) return fr;
        }

        return fallback;
    }

    static CombatTimelineKeyframe FindActiveAnimKey(CombatPresentationSlot slot, float playhead)
    {
        if (slot?.keyframes == null) return null;
        CombatTimelineKeyframe best = null;
        for (int i = 0; i < slot.keyframes.Count; i++)
        {
            var key = slot.keyframes[i];
            if (key == null || key.track != CombatTimelineTrack.Animation) continue;
            if (key.timeSec > playhead + 0.0001f) continue;
            if (best == null || key.timeSec >= best.timeSec)
                best = key;
        }
        return best;
    }

    void FireCombatPreviewSoundsBetween(CombatPresentationSlot slot, float fromExclusive, float toInclusive)
    {
        if (slot?.keyframes == null) return;
        float lo = Mathf.Min(fromExclusive, toInclusive);
        float hi = Mathf.Max(fromExclusive, toInclusive);
        for (int i = 0; i < slot.keyframes.Count; i++)
        {
            var key = slot.keyframes[i];
            if (key == null || key.track != CombatTimelineTrack.Sound) continue;
            if (key.timeSec <= lo + 0.0001f || key.timeSec > hi + 0.0001f) continue;
            if (!combatPreviewFiredSoundKeys.Add(i)) continue;
            PlayCombatPreviewSoundKey(key);
        }
    }

    void FireCombatPreviewSoundsAt(CombatPresentationSlot slot, float playhead)
    {
        if (slot?.keyframes == null) return;
        for (int i = 0; i < slot.keyframes.Count; i++)
        {
            var key = slot.keyframes[i];
            if (key == null || key.track != CombatTimelineTrack.Sound) continue;
            if (Mathf.Abs(key.timeSec - playhead) > 0.02f) continue;
            if (!combatPreviewFiredSoundKeys.Add(i)) continue;
            PlayCombatPreviewSoundKey(key);
        }
    }

    void PlayCombatPreviewSoundKey(CombatTimelineKeyframe key)
    {
        if (key == null) return;
        key.RematerializeFromPaths();
        if (key.audioClip == null)
        {
            combatPreviewSfxLabel = string.IsNullOrEmpty(key.label)
                ? "(Sound key — assign an AudioClip)"
                : key.label + " (no clip)";
            return;
        }
        combatPreviewSfxLabel = string.IsNullOrEmpty(key.label) ? key.audioClip.name : key.label + " · " + key.audioClip.name;
        PlayEditorPreviewClip(key.audioClip);
    }

    static Rect SpritePreviewUv(Sprite sprite)
    {
        if (sprite == null || sprite.texture == null) return new Rect(0, 0, 1, 1);
        Rect tr = sprite.textureRect;
        Texture2D tex = sprite.texture;
        float tw = Mathf.Max(1f, tex.width);
        float th = Mathf.Max(1f, tex.height);
        return new Rect(tr.x / tw, tr.y / th, tr.width / tw, tr.height / th);
    }

    static void PlayEditorPreviewClip(AudioClip clip)
    {
        if (clip == null) return;
        try
        {
            var audioUtil = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
            if (audioUtil == null) return;
            // Unity 6: PlayPreviewClip(AudioClip, int startSample, bool loop)
            var play = audioUtil.GetMethod(
                "PlayPreviewClip",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(AudioClip), typeof(int), typeof(bool) },
                null);
            if (play != null)
            {
                play.Invoke(null, new object[] { clip, 0, false });
                return;
            }
            play = audioUtil.GetMethod(
                "PlayClip",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                new[] { typeof(AudioClip) },
                null);
            play?.Invoke(null, new object[] { clip });
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] Tab 7 SFX preview soft-fail: " + ex.Message);
        }
    }

    static void StopCombatTimelinePreviewAudio()
    {
        try
        {
            var audioUtil = typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil");
            if (audioUtil == null) return;
            var stop = audioUtil.GetMethod(
                "StopAllPreviewClips",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (stop != null)
            {
                stop.Invoke(null, null);
                return;
            }
            stop = audioUtil.GetMethod(
                "StopAllClips",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            stop?.Invoke(null, null);
        }
        catch { /* soft */ }
    }

    void PreviewCombatSlotOnLiveActors(UnitType unitType, CombatPresentationSlot slot)
    {
        if (!EditorApplication.isPlaying || slot == null) return;
        PersistCombatPresentationProfile("PreviewSave");
        CombatPresentationPlayer.InvalidateCache();
        int n = 0;
        var actors = UnityEngine.Object.FindObjectsByType<UnitVisualActor>(FindObjectsSortMode.None);
        for (int i = 0; i < actors.Length; i++)
        {
            var a = actors[i];
            if (a == null || a.boundUnit == null) continue;
            if (a.boundUnit.unitType != unitType) continue;
            var player = CombatPresentationPlayer.EnsureOn(a.gameObject);
            player?.PlaySlot(slot, null);
            n++;
        }
        EditorUtility.DisplayDialog(
            "Tab 7 Preview",
            n > 0
                ? $"Played '{slot.displayName}' on {n} live {unitType} battle actor(s)."
                : $"No live {unitType} UnitVisualActor found. March into Autobattle first.",
            "OK");
    }

    void SeedPeasantBasicAttackDemo(UnitCombatPresentationEntry entry, CombatPresentationSlot activeSlot)
    {
        if (combatPresentationProfile == null || entry == null) return;
        Undo.RecordObject(combatPresentationProfile, "Seed Peasant Basic Attack");
        combatTimelineUnit = UnitType.Peasant;
        var attack = entry.FindSlot(CombatPresentationSlots.BasicAttack1);
        if (attack == null)
        {
            entry.EnsureDefaultSlots();
            attack = entry.FindSlot(CombatPresentationSlots.BasicAttack1);
        }
        if (attack == null) return;
        attack.displayName = "Basic Attack 1";
        attack.kind = CombatPresentationSlotKind.Action;
        attack.durationSec = 0.85f;
        attack.animatorFps = 8f;
        attack.gridIntervalSec = 0.25f;
        attack.snapToGrid = true;
        attack.keyframes = new List<CombatTimelineKeyframe>
        {
            new CombatTimelineKeyframe
            {
                timeSec = 0f,
                track = CombatTimelineTrack.Animation,
                label = "Wind-up",
                animStateName = SpriteAnimClip.Attack
            },
            new CombatTimelineKeyframe
            {
                timeSec = 0.12f,
                track = CombatTimelineTrack.Sound,
                label = "Swing SFX",
                audioVolume = 1f
            },
            new CombatTimelineKeyframe
            {
                timeSec = 0.18f,
                track = CombatTimelineTrack.Effect,
                label = "Impact VFX",
                vfxLocalOffset = new Vector3(0.4f, 0.2f, 0f),
                vfxDuration = 0.45f
            }
        };
        for (int i = 0; i < attack.keyframes.Count; i++)
            attack.keyframes[i].EnsureLists();

        for (int i = 0; i < entry.slots.Count; i++)
        {
            if (entry.slots[i] == attack) { combatTimelineSlotIndex = i; break; }
        }
        combatTimelineSelectedKey = 0;
        PersistCombatPresentationProfile("SeedPeasantBasicAttack");
        EditorUtility.DisplayDialog(
            "Tab 7 Seed",
            "Seeded Peasant basic_attack_1 with Anim @0s, Sound @0.12s, Effect @0.18s.\n"
            + "Assign AudioClip / VFX prefab on the Sound & Effect keys, Save, then March to validate in battle.\n"
            + "Saved → " + CombatPresentationProfilePath,
            "OK");
    }

    void SaveNamedCombatPoolProfile()
    {
        if (combatPresentationProfile == null) return;
        string name = SanitizePoolProfileName(combatPoolSaveName);
        if (string.IsNullOrEmpty(name))
        {
            EditorUtility.DisplayDialog("Save Pool Profile", "Enter a name for this COMBAT timeline profile.", "OK");
            return;
        }
        PersistCombatPresentationProfile("SaveNamedPool:" + name);
        EnsureArchitectPoolsFolder(ArchitectPoolsCombatFolder);
        string dest = ArchitectPoolsCombatFolder + "/" + name + ".asset";
        var named = EnsureNamedPoolAssetAtPath<UnitCombatPresentationProfile>(dest);
        if (named == null)
        {
            EditorUtility.DisplayDialog("Save Pool Profile", "Could not create:\n" + dest, "OK");
            return;
        }
        UnitCombatPresentationProfile.CopyEntries(combatPresentationProfile, named);
        SyncCombatPresentationAssetPaths(named);
        named.name = name;
        EditorUtility.SetDirty(named);
        FinalizeNamedPoolSave(
            dest, name, ArchitectPoolsCombatFolder, "t:UnitCombatPresentationProfile",
            ref combatPoolSavedNames, ref combatPoolLoadIndex, ref combatPoolSaveName);
        EditorUtility.DisplayDialog(
            "Save Pool Profile",
            "Saved COMBAT timeline as '" + name + "'.\n\n" + dest + "\n\nLive Resources profile saved for battle.",
            "OK");
    }

    void LoadNamedCombatPoolProfile(string name)
    {
        if (string.IsNullOrEmpty(name)) return;
        string path = ArchitectPoolsCombatFolder + "/" + name + ".asset";
        var named = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(path);
        if (named == null)
        {
            string full = Path.Combine(Directory.GetParent(Application.dataPath)!.FullName,
                path.Replace('/', Path.DirectorySeparatorChar));
            if (File.Exists(full)
                && ArthurianStageLayoutProfileEnsure.TryRemapNamedPoolScript(full, typeof(UnitCombatPresentationProfile)))
            {
                AssetDatabase.ImportAsset(path);
                named = AssetDatabase.LoadAssetAtPath<UnitCombatPresentationProfile>(path);
            }
        }
        if (named == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Missing asset:\n" + path, "OK");
            combatPoolSavedNames = null;
            return;
        }
        if (combatPresentationProfile == null || string.IsNullOrEmpty(AssetDatabase.GetAssetPath(combatPresentationProfile)))
            combatPresentationProfile = ArthurianStageLayoutProfileEnsure.EnsureUnitCombatPresentationAsset();
        if (combatPresentationProfile == null)
        {
            EditorUtility.DisplayDialog("Load Pool Profile", "Could not ensure live UnitCombatPresentationProfile.", "OK");
            return;
        }
        named.RematerializeFromPaths();
        Undo.RecordObject(combatPresentationProfile, "Load Named Combat Profile");
        UnitCombatPresentationProfile.CopyEntries(named, combatPresentationProfile);
        PersistCombatPresentationProfile("LoadNamedPool:" + name);
        combatPoolSaveName = name;
        Debug.Log("[DemonKnight] Load Pool Profile (COMBAT) ← " + path);
    }

    static void SoftPromoteStageLayoutIntoResources(StageLayoutProfile p)
    {
        if (p == null) { Debug.LogWarning("[DemonKnight] SoftPromote StageLayout soft-fail: null profile"); return; }
        try
        {
            // tip: fix-architect-layout-editor-gone — SoftPromote optional bool swapLiveRefs (direct embed call).
            ArthurianArchitectBuildPersist.PromoteStageLayoutIntoResources(p, swapLiveRefs: false);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote StageLayout direct soft-fail: " + ex.Message);
            SoftInvokePromote("PromoteStageLayoutIntoResources", p);
        }
    }

    static void SoftPromoteSceneBackgroundIntoResources(SceneBackgroundProfile p)
    {
        if (p == null) { Debug.LogWarning("[DemonKnight] SoftPromote SceneBg soft-fail: null profile"); return; }
        try
        {
            ArthurianArchitectBuildPersist.PromoteSceneBackgroundIntoResources(p, swapLiveRefs: false);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote SceneBg direct soft-fail: " + ex.Message);
            SoftInvokePromote("PromoteSceneBackgroundIntoResources", p);
        }
    }

    static void SoftPromoteClassPoolIntoResources(ClassSpritePoolProfile p)
    {
        if (p == null) { Debug.LogWarning("[DemonKnight] SoftPromote ClassPool soft-fail: null profile"); return; }
        try
        {
            ArthurianArchitectBuildPersist.PromoteClassPoolIntoResources(p, swapLiveRefs: false);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote ClassPool direct soft-fail: " + ex.Message);
            SoftInvokePromote("PromoteClassPoolIntoResources", p);
        }
    }

    static void SoftPromoteLegendPewIntoResources(LegendPewPortraitProfile p)
    {
        if (p == null) { Debug.LogWarning("[DemonKnight] SoftPromote LegendPew soft-fail: null profile"); return; }
        try
        {
            ArthurianArchitectBuildPersist.PromoteLegendPewIntoResources(p, swapLiveRefs: false);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote LegendPew direct soft-fail: " + ex.Message);
            SoftInvokePromote("PromoteLegendPewIntoResources", p);
        }
    }

    static void SoftPromoteBattleGoodEvilIntoResources(BattleGoodEvilSpritePoolProfile p)
    {
        if (p == null) { Debug.LogWarning("[DemonKnight] SoftPromote Battle soft-fail: null profile"); return; }
        try
        {
            ArthurianArchitectBuildPersist.PromoteBattleGoodEvilIntoResources(p, swapLiveRefs: false);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote Battle direct soft-fail: " + ex.Message);
            SoftInvokePromote("PromoteBattleGoodEvilIntoResources", p);
        }
    }



    static string SanitizePlaylistName(string logical)
    {
        if (string.IsNullOrEmpty(logical)) return "track";
        var sb = new StringBuilder(logical.Length);
        foreach (char c in logical)
        {
            if (char.IsLetterOrDigit(c) || c == '_' || c == '-') sb.Append(c);
            else sb.Append('_');
        }
        string s = sb.ToString().Trim('_');
        return string.IsNullOrEmpty(s) ? "track" : s;
    }

    static string PlaylistDestFull(string assetPath)
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        return Path.Combine(root, assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 8 — Playlist (MP3s for main menu + church pews)
    // tip: tab8-playlist — SoftPromote Persist class untouched.
    // ═══════════════════════════════════════════════════════════════════════

    const string MusicPlaylistAssetPath = "Assets/Resources/MusicPlaylistProfile.asset";
    const string MusicPlaylistTracksFolder = "Assets/Resources/MusicPlaylist";

    MusicPlaylistProfile EnsureMusicPlaylistAsset()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder(MusicPlaylistTracksFolder);
        var p = AssetDatabase.LoadAssetAtPath<MusicPlaylistProfile>(MusicPlaylistAssetPath);
        if (p != null)
        {
            p.EnsureLists();
            return p;
        }
        p = ScriptableObject.CreateInstance<MusicPlaylistProfile>();
        p.EnsureLists();
        AssetDatabase.CreateAsset(p, MusicPlaylistAssetPath);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<MusicPlaylistProfile>(MusicPlaylistAssetPath) ?? p;
    }

    void PersistMusicPlaylistProfile(string reason)
    {
        if (musicPlaylistProfile == null)
            musicPlaylistProfile = EnsureMusicPlaylistAsset();
        if (musicPlaylistProfile == null) return;
        musicPlaylistProfile.EnsureLists();
        SyncMusicPlaylistPaths(musicPlaylistProfile);
        EditorUtility.SetDirty(musicPlaylistProfile);
        AssetDatabase.SaveAssets();
        if (!string.IsNullOrEmpty(reason))
            Debug.Log("[DemonKnight] Tab 8 playlist saved (" + reason + ").");
    }

    static void SyncMusicPlaylistPaths(MusicPlaylistProfile profile)
    {
        if (profile == null) return;
        profile.EnsureLists();
        while (profile.trackPaths.Count < profile.tracks.Count) profile.trackPaths.Add("");
        while (profile.trackPaths.Count > profile.tracks.Count) profile.trackPaths.RemoveAt(profile.trackPaths.Count - 1);
        for (int i = 0; i < profile.tracks.Count; i++)
        {
            var clip = profile.tracks[i];
            if (clip == null) continue;
            string path = AssetDatabase.GetAssetPath(clip);
            if (!string.IsNullOrEmpty(path)) profile.trackPaths[i] = path;
        }
    }

    void DrawMusicPlaylistTab()
    {
        if (musicPlaylistProfile == null)
            musicPlaylistProfile = EnsureMusicPlaylistAsset();
        musicPlaylistProfile?.EnsureLists();

        EditorGUILayout.LabelField("Playlist — Main Menu + Church Pews", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "One playlist plays on the boot / Esc main menu and on the church pews.\n"
            + "Add MP3 files here. Play Mode uses MusicPlaylistProfile in Resources.\n"
            + "Sound and Music toggles live on the main menu and the Esc menu.\n"
            + "Tab 7 Combat Timeline is unchanged.",
            MessageType.Info);

        musicPlaylistProfile = (MusicPlaylistProfile)EditorGUILayout.ObjectField(
            "MusicPlaylistProfile", musicPlaylistProfile, typeof(MusicPlaylistProfile), false);
        if (musicPlaylistProfile == null)
        {
            if (GUILayout.Button("Create MusicPlaylistProfile"))
                musicPlaylistProfile = EnsureMusicPlaylistAsset();
            return;
        }

        EditorGUI.BeginChangeCheck();
        musicPlaylistProfile.volume = EditorGUILayout.Slider("Playlist Volume", musicPlaylistProfile.volume, 0f, 1f);
        musicPlaylistProfile.loopPlaylist = EditorGUILayout.Toggle("Loop Playlist", musicPlaylistProfile.loopPlaylist);
        if (EditorGUI.EndChangeCheck())
            PersistMusicPlaylistProfile("EditPlaylist");

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add MP3 Files", GUILayout.Height(28)))
            AddMp3FilesToPlaylist();
        if (GUILayout.Button("Add MP3 Folder", GUILayout.Height(28)))
            AddMp3FolderToPlaylist();
        if (GUILayout.Button("Save Playlist", GUILayout.Height(28)))
            PersistMusicPlaylistProfile("SaveButton");
        EditorGUILayout.EndHorizontal();

        var dropClip = (AudioClip)EditorGUILayout.ObjectField("Add Existing AudioClip", null, typeof(AudioClip), false);
        if (dropClip != null)
        {
            musicPlaylistProfile.tracks.Add(dropClip);
            SyncMusicPlaylistPaths(musicPlaylistProfile);
            PersistMusicPlaylistProfile("AddClip");
        }

        if (!string.IsNullOrEmpty(musicPlaylistStatus))
            EditorGUILayout.HelpBox(musicPlaylistStatus, MessageType.None);

        EditorGUILayout.LabelField("Tracks (" + musicPlaylistProfile.tracks.Count + ")", EditorStyles.boldLabel);
        musicPlaylistScroll = EditorGUILayout.BeginScrollView(musicPlaylistScroll, GUILayout.MinHeight(220f));
        for (int i = 0; i < musicPlaylistProfile.tracks.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            bool selected = musicPlaylistSelected == i;
            if (GUILayout.Toggle(selected, (i + 1).ToString(), EditorStyles.miniButton, GUILayout.Width(28)) && !selected)
                musicPlaylistSelected = i;
            EditorGUI.BeginChangeCheck();
            musicPlaylistProfile.tracks[i] = (AudioClip)EditorGUILayout.ObjectField(
                musicPlaylistProfile.tracks[i], typeof(AudioClip), false);
            if (EditorGUI.EndChangeCheck())
            {
                SyncMusicPlaylistPaths(musicPlaylistProfile);
                PersistMusicPlaylistProfile("EditTrack");
            }
            GUI.enabled = i > 0;
            if (GUILayout.Button("Up", GUILayout.Width(40)))
            {
                SwapPlaylistTracks(i, i - 1);
                musicPlaylistSelected = i - 1;
            }
            GUI.enabled = i < musicPlaylistProfile.tracks.Count - 1;
            if (GUILayout.Button("Down", GUILayout.Width(48)))
            {
                SwapPlaylistTracks(i, i + 1);
                musicPlaylistSelected = i + 1;
            }
            GUI.enabled = true;
            if (GUILayout.Button("Remove", GUILayout.Width(64)))
            {
                musicPlaylistProfile.tracks.RemoveAt(i);
                if (i < musicPlaylistProfile.trackPaths.Count) musicPlaylistProfile.trackPaths.RemoveAt(i);
                PersistMusicPlaylistProfile("RemoveTrack");
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
    }

    void SwapPlaylistTracks(int a, int b)
    {
        if (musicPlaylistProfile == null) return;
        musicPlaylistProfile.EnsureLists();
        if (a < 0 || b < 0 || a >= musicPlaylistProfile.tracks.Count || b >= musicPlaylistProfile.tracks.Count) return;
        var clip = musicPlaylistProfile.tracks[a];
        musicPlaylistProfile.tracks[a] = musicPlaylistProfile.tracks[b];
        musicPlaylistProfile.tracks[b] = clip;
        while (musicPlaylistProfile.trackPaths.Count < musicPlaylistProfile.tracks.Count)
            musicPlaylistProfile.trackPaths.Add("");
        string path = musicPlaylistProfile.trackPaths[a];
        musicPlaylistProfile.trackPaths[a] = musicPlaylistProfile.trackPaths[b];
        musicPlaylistProfile.trackPaths[b] = path;
        PersistMusicPlaylistProfile("Reorder");
    }

    void AddMp3FilesToPlaylist()
    {
        int added = 0;
        while (true)
        {
            string path = EditorUtility.OpenFilePanel("Add MP3 to playlist", "", "mp3");
            if (string.IsNullOrEmpty(path)) break;
            if (ImportMp3IntoPlaylist(path)) added++;
            if (!EditorUtility.DisplayDialog("Add another MP3?", "Added " + Path.GetFileName(path) + ". Add another MP3?", "Add another", "Done"))
                break;
        }
        musicPlaylistStatus = added > 0 ? ("Added " + added + " MP3(s) to the playlist.") : "No MP3 added.";
        if (added > 0) PersistMusicPlaylistProfile("AddMp3");
    }

    void AddMp3FolderToPlaylist()
    {
        string folder = EditorUtility.OpenFolderPanel("Add MP3 folder to playlist", "", "");
        if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder)) return;
        int added = 0;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string path in Directory.GetFiles(folder))
        {
            if (!path.EndsWith(".mp3", StringComparison.OrdinalIgnoreCase)) continue;
            if (!seen.Add(Path.GetFullPath(path))) continue;
            if (ImportMp3IntoPlaylist(path)) added++;
        }
        musicPlaylistStatus = "Added " + added + " MP3(s) from folder.";
        if (added > 0) PersistMusicPlaylistProfile("AddMp3Folder");
    }

    bool ImportMp3IntoPlaylist(string sourcePath)
    {
        if (musicPlaylistProfile == null) musicPlaylistProfile = EnsureMusicPlaylistAsset();
        if (musicPlaylistProfile == null || string.IsNullOrEmpty(sourcePath) || !File.Exists(sourcePath))
            return false;
        string ext = Path.GetExtension(sourcePath);
        if (!string.Equals(ext, ".mp3", StringComparison.OrdinalIgnoreCase))
            return false;

        EnsureFolder("Assets/Resources");
        EnsureFolder(MusicPlaylistTracksFolder);
        string baseName = SanitizePlaylistName(Path.GetFileNameWithoutExtension(sourcePath));
        if (string.IsNullOrEmpty(baseName)) baseName = "track";
        string destAsset = MusicPlaylistTracksFolder + "/" + baseName + ".mp3";
        int n = 2;
        while (File.Exists(PlaylistDestFull(destAsset)))
        {
            destAsset = MusicPlaylistTracksFolder + "/" + baseName + "_" + n + ".mp3";
            n++;
        }

        File.Copy(sourcePath, PlaylistDestFull(destAsset), overwrite: false);
        AssetDatabase.ImportAsset(destAsset, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(destAsset) as AudioImporter;
        if (importer != null)
        {
            importer.forceToMono = false;
            importer.loadInBackground = true;
            var settings = importer.defaultSampleSettings;
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            importer.defaultSampleSettings = settings;
            importer.SaveAndReimport();
        }

        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(destAsset);
        if (clip == null) return false;
        musicPlaylistProfile.EnsureLists();
        musicPlaylistProfile.tracks.Add(clip);
        musicPlaylistProfile.trackPaths.Add(destAsset);
        return true;
    }

    // ═══════════════════════════════════════════════════════════════════════
    // Tab 9 — UI Panels (backpane / borders / corners)
    // tip: architect-ui-playmode-apply — SoftPromote Persist class untouched.
    // ═══════════════════════════════════════════════════════════════════════

    const string UiPanelProfileAssetPath = "Assets/Resources/UiPanelDesignProfile.asset";
    const string UiButtonProfileAssetPath = "Assets/Resources/UiButtonDesignProfile.asset";
    const string UiDesignArtFolder = "Assets/Resources/ArchitectArt/UiDesign";

    UiPanelDesignProfile EnsureUiPanelDesignAsset()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/ArchitectArt");
        EnsureFolder(UiDesignArtFolder);
        var p = AssetDatabase.LoadAssetAtPath<UiPanelDesignProfile>(UiPanelProfileAssetPath);
        if (p == null && File.Exists(PlaylistDestFull(UiPanelProfileAssetPath)))
        {
            try { ArthurianStageLayoutProfileEnsure.EnsureUiDesignProfileScripts(); } catch { /* ignore */ }
            p = AssetDatabase.LoadAssetAtPath<UiPanelDesignProfile>(UiPanelProfileAssetPath);
        }
        if (p != null)
        {
            p.EnsureDefaults();
            p.RematerializeFromPaths();
            return p;
        }
        if (File.Exists(PlaylistDestFull(UiPanelProfileAssetPath)))
        {
            Debug.LogError("[DemonKnight] UiPanelDesignProfile.asset exists but will not typed-load. Play Mode cannot show Tab 9 designs.");
            return null;
        }
        p = ScriptableObject.CreateInstance<UiPanelDesignProfile>();
        p.EnsureDefaults();
        AssetDatabase.CreateAsset(p, UiPanelProfileAssetPath);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<UiPanelDesignProfile>(UiPanelProfileAssetPath) ?? p;
    }

    UiButtonDesignProfile EnsureUiButtonDesignAsset()
    {
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/ArchitectArt");
        EnsureFolder(UiDesignArtFolder);
        var p = AssetDatabase.LoadAssetAtPath<UiButtonDesignProfile>(UiButtonProfileAssetPath);
        if (p == null && File.Exists(PlaylistDestFull(UiButtonProfileAssetPath)))
        {
            try { ArthurianStageLayoutProfileEnsure.EnsureUiDesignProfileScripts(); } catch { /* ignore */ }
            p = AssetDatabase.LoadAssetAtPath<UiButtonDesignProfile>(UiButtonProfileAssetPath);
        }
        if (p != null)
        {
            p.EnsureDefaults();
            p.RematerializeFromPaths();
            return p;
        }
        if (File.Exists(PlaylistDestFull(UiButtonProfileAssetPath)))
        {
            Debug.LogError("[DemonKnight] UiButtonDesignProfile.asset exists but will not typed-load. Play Mode cannot show Tab 10 designs.");
            return null;
        }
        p = ScriptableObject.CreateInstance<UiButtonDesignProfile>();
        p.EnsureDefaults();
        AssetDatabase.CreateAsset(p, UiButtonProfileAssetPath);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<UiButtonDesignProfile>(UiButtonProfileAssetPath) ?? p;
    }

    void PersistUiPanelDesignProfile(string reason)
    {
        if (uiPanelDesignProfile == null)
            uiPanelDesignProfile = EnsureUiPanelDesignAsset();
        if (uiPanelDesignProfile == null) return;
        uiPanelDesignProfile.EnsureDefaults();
        SyncUiPanelSlicePaths(uiPanelDesignProfile);
        EditorUtility.SetDirty(uiPanelDesignProfile);
        AssetDatabase.SaveAssets();
        try { SomersetUiDesignApplier.InvalidateCache(); } catch { /* ignore */ }
        if (!string.IsNullOrEmpty(reason))
            Debug.Log("[DemonKnight] Tab 9 UI panels saved (" + reason + ").");
    }

    void PersistUiButtonDesignProfile(string reason)
    {
        if (uiButtonDesignProfile == null)
            uiButtonDesignProfile = EnsureUiButtonDesignAsset();
        if (uiButtonDesignProfile == null) return;
        uiButtonDesignProfile.EnsureDefaults();
        SyncUiButtonPaths(uiButtonDesignProfile);
        EditorUtility.SetDirty(uiButtonDesignProfile);
        AssetDatabase.SaveAssets();
        try { SomersetUiDesignApplier.InvalidateCache(); } catch { /* ignore */ }
        if (!string.IsNullOrEmpty(reason))
            Debug.Log("[DemonKnight] Tab 10 HUD / menu buttons saved (" + reason + ").");
    }

    static void SyncUiPanelSlicePaths(UiPanelDesignProfile profile)
    {
        if (profile == null) return;
        profile.EnsureDefaults();
        for (int i = 0; i < profile.panels.Count; i++)
        {
            var panel = profile.panels[i];
            if (panel == null) continue;
            panel.EnsureSlices();
            var s = panel.slices;
            s.backpanePath = SpritePathOrKeep(s.backpane, s.backpanePath);
            s.borderLeftPath = SpritePathOrKeep(s.borderLeft, s.borderLeftPath);
            s.borderRightPath = SpritePathOrKeep(s.borderRight, s.borderRightPath);
            s.borderTopPath = SpritePathOrKeep(s.borderTop, s.borderTopPath);
            s.borderBottomPath = SpritePathOrKeep(s.borderBottom, s.borderBottomPath);
            s.cornerLeftBottomPath = SpritePathOrKeep(s.cornerLeftBottom, s.cornerLeftBottomPath);
            s.cornerLeftTopPath = SpritePathOrKeep(s.cornerLeftTop, s.cornerLeftTopPath);
            s.cornerRightTopPath = SpritePathOrKeep(s.cornerRightTop, s.cornerRightTopPath);
            s.cornerRightBottomPath = SpritePathOrKeep(s.cornerRightBottom, s.cornerRightBottomPath);
        }
    }

    static void SyncUiButtonPaths(UiButtonDesignProfile profile)
    {
        if (profile == null) return;
        profile.EnsureDefaults();
        for (int i = 0; i < profile.buttons.Count; i++)
        {
            var b = profile.buttons[i];
            if (b == null) continue;
            if (b.font != null)
            {
                string path = AssetDatabase.GetAssetPath(b.font);
                if (!string.IsNullOrEmpty(path)) b.fontPath = path;
            }
            b.fillPath = SpritePathOrKeep(b.fillSprite, b.fillPath);
            if (b.lockTitle) b.title = UiButtonDesignProfile.HudLegendsTitle;
        }
    }

    static string SpritePathOrKeep(Sprite sprite, string keep)
    {
        if (sprite == null) return keep ?? "";
        string path = AssetDatabase.GetAssetPath(sprite);
        return string.IsNullOrEmpty(path) ? (keep ?? "") : path;
    }

    // tip: architect-ui-playmode-apply — suggested export sizes sit next to Architect art labels.
    const float UiArtRefW = 1920f;
    const float UiArtRefH = 1080f;

    static string FormatArtPx(float w, float h)
    {
        return Mathf.RoundToInt(w) + "×" + Mathf.RoundToInt(h) + " px";
    }

    internal static Vector2 SuggestedPanelArtPixels(UiPanelDesign panel)
    {
        string id = panel != null ? (panel.id ?? "") : "";
        if (string.Equals(id, "unit-info", StringComparison.OrdinalIgnoreCase)) return new Vector2(520f, 720f);
        if (string.Equals(id, "legends", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.92f, UiArtRefH * 0.88f);
        if (string.Equals(id, "parish-help", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.64f, UiArtRefH * 0.68f);
        if (string.Equals(id, "church-intro", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.76f, UiArtRefH * 0.54f);
        if (string.Equals(id, "warband", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.84f, UiArtRefH * 0.84f);
        if (string.Equals(id, "warband-extras", StringComparison.OrdinalIgnoreCase)) return new Vector2(268f, 168f);
        if (string.Equals(id, "save-slots", StringComparison.OrdinalIgnoreCase)) return new Vector2(560f, 300f);
        if (string.Equals(id, "victory", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW, UiArtRefH);
        if (string.Equals(id, "victory-gold", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.235f, UiArtRefH * 0.292f);
        if (string.Equals(id, "victory-top", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.230f, UiArtRefH * 0.292f);
        if (string.Equals(id, "victory-deaths", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.230f, UiArtRefH * 0.292f);
        if (string.Equals(id, "victory-survivors", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.235f, UiArtRefH * 0.292f);
        if (string.Equals(id, "victory-promotions", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW * 0.88f, UiArtRefH * 0.122f);
        if (string.Equals(id, "victory-reward-0", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "victory-reward-1", StringComparison.OrdinalIgnoreCase))
            return new Vector2(UiArtRefW * 0.34f, UiArtRefH * 0.166f);
        if (id.StartsWith("kings-draft-", StringComparison.OrdinalIgnoreCase))
            return new Vector2(UiArtRefW * 0.26f, UiArtRefH * 0.144f);
        if (string.Equals(id, "battle-legend", StringComparison.OrdinalIgnoreCase)) return new Vector2(420f, 268f);
        if (string.Equals(id, "battle-legend-toggle", StringComparison.OrdinalIgnoreCase)) return new Vector2(120f, 36f);
        if (string.Equals(id, "war-march", StringComparison.OrdinalIgnoreCase)) return new Vector2(640f, 300f);
        if (string.Equals(id, "church-hud", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW - 8f, 88f);
        if (string.Equals(id, "awards", StringComparison.OrdinalIgnoreCase)) return new Vector2(460f, 540f);
        if (string.Equals(id, "dice", StringComparison.OrdinalIgnoreCase)) return new Vector2(560f, 520f);
        if (string.Equals(id, "negotiate", StringComparison.OrdinalIgnoreCase)) return new Vector2(520f * 0.92f, 720f * 0.84f);
        if (string.Equals(id, "main-menu", StringComparison.OrdinalIgnoreCase)) return new Vector2(UiArtRefW, UiArtRefH);
        if (panel != null && string.Equals(panel.section, "victory", StringComparison.OrdinalIgnoreCase))
            return new Vector2(UiArtRefW * 0.34f, UiArtRefH * 0.18f);
        if (panel != null && string.Equals(panel.section, "quest", StringComparison.OrdinalIgnoreCase))
            return new Vector2(UiArtRefW * 0.72f, UiArtRefH * 0.62f);
        return new Vector2(640f, 400f);
    }

    internal static string SuggestedPanelArtSize(UiPanelDesign panel)
    {
        Vector2 size = SuggestedPanelArtPixels(panel);
        return "Suggested art " + FormatArtPx(size.x, size.y) + " at 1920×1080";
    }

    internal static string SuggestedSliceArtSize(UiPanelDesign panel, string sliceLabel)
    {
        Vector2 panelSize = SuggestedPanelArtPixels(panel);
        float border = panel != null && panel.slices != null ? panel.slices.borderThickness : 18f;
        float corner = panel != null && panel.slices != null ? panel.slices.cornerSize : 28f;
        border = Mathf.Max(4f, border);
        corner = Mathf.Max(8f, corner);
        string key = sliceLabel ?? "";
        if (key.IndexOf("backpane", StringComparison.OrdinalIgnoreCase) >= 0)
            return FormatArtPx(panelSize.x, panelSize.y);
        if (key.IndexOf("border left", StringComparison.OrdinalIgnoreCase) >= 0
            || key.IndexOf("border right", StringComparison.OrdinalIgnoreCase) >= 0)
            return FormatArtPx(border, panelSize.y);
        if (key.IndexOf("border top", StringComparison.OrdinalIgnoreCase) >= 0
            || key.IndexOf("border bottom", StringComparison.OrdinalIgnoreCase) >= 0)
            return FormatArtPx(panelSize.x, border);
        if (key.IndexOf("corner", StringComparison.OrdinalIgnoreCase) >= 0)
            return FormatArtPx(corner, corner);
        return FormatArtPx(panelSize.x, panelSize.y);
    }

    internal static string SuggestedButtonArtSize(UiButtonDesign btn)
    {
        string id = btn != null ? (btn.id ?? "") : "";
        if (string.Equals(id, "hud-menu", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(120f, 60f);
        if (string.Equals(id, "hud-dice", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(108f, 60f);
        if (string.Equals(id, "hud-legends", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(128f, 60f);
        if (string.Equals(id, "hud-warband", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(160f, 60f);
        if (string.Equals(id, "hud-awards", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(128f, 60f);
        if (string.Equals(id, "hud-march", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(196f, 60f);
        if (string.Equals(id, "unit-recruit", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(444f, 46f);
        if (string.Equals(id, "unit-bookmark", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "unit-sell", StringComparison.OrdinalIgnoreCase))
            return FormatArtPx(217f, 44f);
        if (string.Equals(id, "unit-attack", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "unit-hp", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "unit-speed", StringComparison.OrdinalIgnoreCase))
            return FormatArtPx(141f, 44f);
        if (string.Equals(id, "unit-scout", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "unit-investigate", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "unit-full-report", StringComparison.OrdinalIgnoreCase))
            return FormatArtPx(141f, 42f);
        if (string.Equals(id, "victory-next-night", StringComparison.OrdinalIgnoreCase)
            || string.Equals(id, "victory-end-run", StringComparison.OrdinalIgnoreCase))
            return FormatArtPx(156f, 34f);
        if (id.StartsWith("menu-", StringComparison.OrdinalIgnoreCase)) return FormatArtPx(300f, 52f);
        return FormatArtPx(300f, 52f);
    }

    void DrawUiPanelsTab()
    {
        if (uiPanelDesignProfile == null)
            uiPanelDesignProfile = EnsureUiPanelDesignAsset();
        uiPanelDesignProfile?.EnsureDefaults();

        EditorGUILayout.LabelField("UI Panels — backpane, borders, and corners", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Sections: Unit info (Panel_Dossier), Quest / Legends (CodexPanel), Warband, Save slots (SlotsPanel), Victory styles, Battle scene legend (LegendPanel).\n"
            + "Each panel uses backpane, border left, border right, border top, border bottom, "
            + "corner left-bottom, corner left-top, corner right-top, corner right-bottom, plus background color.\n"
            + "Suggested art sizes sit next to each panel and slice. Sizes are Play Mode pixels at 1920×1080.\n"
            + "Accepts png, jpeg, and jpg. Preview windows show unsaved changes. Save UI Panels writes Play Mode.\n"
            + "Unit info buttons Recruit (HireBtn), Scout (ScoutBtn), Investigate (InvestigateBtn), Full Report (FullReportBtn), Bookmark (Mediate), Sell (DismissBtn), Attack (TrainATK), HP (TrainHP), and Speed (TrainSPD) sit with the Unit info panel.\n"
            + "Tabs 1–8 stay. HUD button label stays Legends.",
            MessageType.Info);

        uiPanelDesignProfile = (UiPanelDesignProfile)EditorGUILayout.ObjectField(
            "UiPanelDesignProfile", uiPanelDesignProfile, typeof(UiPanelDesignProfile), false);
        if (uiPanelDesignProfile == null)
        {
            if (GUILayout.Button("Create UiPanelDesignProfile"))
                uiPanelDesignProfile = EnsureUiPanelDesignAsset();
            return;
        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save UI Panels", GUILayout.Height(28)))
        {
            PersistUiPanelDesignProfile("SaveButton");
            PersistUiButtonDesignProfile("SaveUnitInfoButtons");
            uiPanelUnsaved = false;
            uiButtonUnsaved = false;
            uiPanelStatus = "Saved UI panels and Unit info buttons. Play Mode will use this design.";
        }
        if (GUILayout.Button("Open Preview Window", GUILayout.Height(28)))
            OpenSelectedPanelPreview();
        if (GUILayout.Button("Add Custom Panel", GUILayout.Height(28)))
        {
            uiPanelDesignProfile.EnsureLists();
            int n = uiPanelDesignProfile.panels.Count + 1;
            uiPanelDesignProfile.panels.Add(new UiPanelDesign
            {
                id = "custom-" + n,
                displayName = "Custom panel " + n,
                targetObjectName = "CustomPanel" + n,
                section = "other",
                slices = new UiPanelSliceSet()
            });
            uiPanelSelected = uiPanelDesignProfile.panels.Count - 1;
            uiPanelUnsaved = true;
            uiPanelStatus = "Custom panel added. Preview, then Save UI Panels.";
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField("Design sections", EditorStyles.boldLabel);
        uiPanelSectionFilter = GUILayout.Toolbar(uiPanelSectionFilter, UiPanelSectionLabels);
        if (uiPanelUnsaved)
            EditorGUILayout.HelpBox("Preview only. Changes are visible now and write when you click Save UI Panels.", MessageType.Warning);

        if (!string.IsNullOrEmpty(uiPanelStatus))
            EditorGUILayout.HelpBox(uiPanelStatus, MessageType.None);

        uiPanelScroll = EditorGUILayout.BeginScrollView(uiPanelScroll, GUILayout.MinHeight(280f));
        string lastSection = "";
        for (int i = 0; i < uiPanelDesignProfile.panels.Count; i++)
        {
            var panel = uiPanelDesignProfile.panels[i];
            if (panel == null) continue;
            panel.EnsureSlices();
            string section = string.IsNullOrEmpty(panel.section) ? "other" : panel.section;
            if (!PanelMatchesSectionFilter(section)) continue;
            if (!string.Equals(lastSection, section, StringComparison.OrdinalIgnoreCase))
            {
                lastSection = section;
                EditorGUILayout.Space(6f);
                EditorGUILayout.LabelField(UiPanelDesignProfile.SectionLabel(section), EditorStyles.boldLabel);
            }
            bool selected = uiPanelSelected == i;
            EditorGUILayout.BeginVertical(selected ? EditorStyles.helpBox : "box");
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(selected, panel.displayName + "  (" + panel.id + ")", EditorStyles.foldoutHeader) && !selected)
                uiPanelSelected = i;
            GUILayout.FlexibleSpace();
            GUILayout.Label(SuggestedPanelArtSize(panel), EditorStyles.miniLabel, GUILayout.Width(250));
            GUILayout.Label(panel.HasCustomDesign() ? "styled" : "empty", EditorStyles.miniLabel, GUILayout.Width(52));
            EditorGUILayout.EndHorizontal();

            if (uiPanelSelected == i)
            {
                EditorGUI.BeginChangeCheck();
                panel.displayName = EditorGUILayout.TextField("Panel name", panel.displayName);
                panel.id = EditorGUILayout.TextField("Panel id", panel.id);
                panel.targetObjectName = EditorGUILayout.TextField("Play Mode object", panel.targetObjectName);
                panel.section = EditorGUILayout.TextField("Section", panel.section);
                panel.applyBackgroundColor = EditorGUILayout.Toggle("Apply background color", panel.applyBackgroundColor);
                panel.backgroundColor = EditorGUILayout.ColorField("Background color", panel.backgroundColor);
                EditorGUILayout.LabelField("Suggested art", SuggestedPanelArtSize(panel));
                panel.slices.borderThickness = EditorGUILayout.Slider("Border thickness", panel.slices.borderThickness, 4f, 64f);
                panel.slices.cornerSize = EditorGUILayout.Slider("Corner size", panel.slices.cornerSize, 8f, 96f);

                DrawPanelSliceRow(panel, "backpane", ref panel.slices.backpane, ref panel.slices.backpanePath);
                DrawPanelSliceRow(panel, "border left", ref panel.slices.borderLeft, ref panel.slices.borderLeftPath);
                DrawPanelSliceRow(panel, "border right", ref panel.slices.borderRight, ref panel.slices.borderRightPath);
                DrawPanelSliceRow(panel, "border top", ref panel.slices.borderTop, ref panel.slices.borderTopPath);
                DrawPanelSliceRow(panel, "border bottom", ref panel.slices.borderBottom, ref panel.slices.borderBottomPath);
                DrawPanelSliceRow(panel, "corner left-bottom", ref panel.slices.cornerLeftBottom, ref panel.slices.cornerLeftBottomPath);
                DrawPanelSliceRow(panel, "corner left-top", ref panel.slices.cornerLeftTop, ref panel.slices.cornerLeftTopPath);
                DrawPanelSliceRow(panel, "corner right-top", ref panel.slices.cornerRightTop, ref panel.slices.cornerRightTopPath);
                DrawPanelSliceRow(panel, "corner right-bottom", ref panel.slices.cornerRightBottom, ref panel.slices.cornerRightBottomPath);

                DrawUiPanelPreview(panel);
                if (GUILayout.Button("Open Preview Window"))
                    SomersetUiPanelPreviewWindow.Open(panel);
                if (EditorGUI.EndChangeCheck())
                {
                    uiPanelUnsaved = true;
                    uiPanelStatus = "Preview updated. Click Save UI Panels to write the design.";
                    SomersetUiPanelPreviewWindow.RepaintOpen();
                }
                if (string.Equals(panel.id, "unit-info", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(panel.targetObjectName, "Panel_Dossier", StringComparison.Ordinal))
                    DrawUnitInfoButtonSlots();
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    void DrawUnitInfoButtonSlots()
    {
        // tip: unit-info-button-slots — Unit info button controls live on Tab 9 with Panel_Dossier.
        if (uiButtonDesignProfile == null)
            uiButtonDesignProfile = EnsureUiButtonDesignAsset();
        uiButtonDesignProfile?.EnsureDefaults();
        if (uiButtonDesignProfile == null || uiButtonDesignProfile.buttons == null) return;

        EditorGUILayout.Space(8f);
        EditorGUILayout.LabelField("Unit info buttons", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Recruit HireBtn, Scout ScoutBtn, Investigate InvestigateBtn, Full Report FullReportBtn, Bookmark Mediate, Sell DismissBtn, Attack TrainATK, HP TrainHP, Speed TrainSPD.\n"
            + "Change the label, font, font style, size, color, and button fill png/jpg. Live cost text stays live unless Apply title is on.\n"
            + "Save UI Panels writes these buttons to Play Mode.",
            MessageType.Info);
        if (GUILayout.Button("Save Unit info buttons", GUILayout.Height(26)))
        {
            PersistUiPanelDesignProfile("SaveUnitInfoButtons");
            PersistUiButtonDesignProfile("SaveUnitInfoButtons");
            uiPanelUnsaved = false;
            uiButtonUnsaved = false;
            uiPanelStatus = "Saved Unit info buttons. Play Mode will use this design.";
        }

        int shown = 0;
        for (int i = 0; i < uiButtonDesignProfile.buttons.Count; i++)
        {
            var btn = uiButtonDesignProfile.buttons[i];
            if (!UiButtonDesignProfile.IsUnitInfoButton(btn)) continue;
            bool selected = uiUnitInfoButtonSelected == i;
            EditorGUILayout.BeginVertical(selected ? EditorStyles.helpBox : "box");
            EditorGUILayout.BeginHorizontal();
            string label = (string.IsNullOrEmpty(btn.title) ? btn.displayName : btn.title) + "  (" + btn.objectName + ")";
            if (GUILayout.Toggle(selected, label, EditorStyles.foldoutHeader) && !selected)
                uiUnitInfoButtonSelected = i;
            GUILayout.FlexibleSpace();
            GUILayout.Label("Suggested art " + SuggestedButtonArtSize(btn), EditorStyles.miniLabel, GUILayout.Width(160));
            GUILayout.Label(btn.font != null ? "FONT" : "default", EditorStyles.miniLabel, GUILayout.Width(64));
            EditorGUILayout.EndHorizontal();
            if (uiUnitInfoButtonSelected == i)
            {
                EditorGUI.BeginChangeCheck();
                btn.displayName = EditorGUILayout.TextField("Button name", btn.displayName);
                EditorGUILayout.LabelField("Play Mode object", btn.objectName);
                btn.applyTitle = EditorGUILayout.Toggle("Apply title", btn.applyTitle);
                btn.title = EditorGUILayout.TextField("Title", btn.title);
                btn.font = (TMP_FontAsset)EditorGUILayout.ObjectField("Font", btn.font, typeof(TMP_FontAsset), false);
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Import TTF / OTF font", GUILayout.Width(160)))
                {
                    var imported = ImportUiDesignFont(btn);
                    if (imported != null)
                    {
                        btn.font = imported;
                        btn.fontPath = AssetDatabase.GetAssetPath(imported);
                        uiPanelStatus = "Imported font → " + btn.fontPath;
                    }
                }
                EditorGUILayout.EndHorizontal();
                EditorGUI.BeginChangeCheck();
                btn.fontStyle = (UiButtonFontStyle)EditorGUILayout.EnumPopup("Font style", btn.fontStyle);
                if (EditorGUI.EndChangeCheck()) btn.applyFontStyle = true;
                btn.applyFontStyle = EditorGUILayout.Toggle("Apply font style", btn.applyFontStyle);
                EditorGUI.BeginChangeCheck();
                btn.fontSize = EditorGUILayout.Slider("Font size", btn.fontSize <= 1f ? 18f : btn.fontSize, 10f, 48f);
                if (EditorGUI.EndChangeCheck()) btn.applyFontSize = true;
                btn.applyFontSize = EditorGUILayout.Toggle("Apply font size", btn.applyFontSize);
                EditorGUI.BeginChangeCheck();
                btn.fontColor = EditorGUILayout.ColorField("Font color", btn.fontColor);
                if (EditorGUI.EndChangeCheck()) btn.applyFontColor = true;
                btn.applyFontColor = EditorGUILayout.Toggle("Apply font color", btn.applyFontColor);
                btn.fillSprite = (Sprite)EditorGUILayout.ObjectField(
                    "Button fill (png/jpg)  ·  Suggested art " + SuggestedButtonArtSize(btn),
                    btn.fillSprite, typeof(Sprite), false);
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Import fill png/jpg", GUILayout.Width(150)))
                {
                    var fill = ImportUiDesignImage("fill for " + btn.id);
                    if (fill != null)
                    {
                        btn.fillSprite = fill;
                        btn.fillPath = AssetDatabase.GetAssetPath(fill);
                    }
                }
                EditorGUILayout.EndHorizontal();
                DrawButtonPreview(btn);
                if (GUILayout.Button("Open Preview Window"))
                    SomersetUiButtonPreviewWindow.Open(btn);
                if (EditorGUI.EndChangeCheck())
                {
                    uiPanelUnsaved = true;
                    uiButtonUnsaved = true;
                    uiPanelStatus = "Preview updated. Click Save UI Panels to write the Unit info buttons.";
                    SomersetUiButtonPreviewWindow.RepaintOpen();
                }
            }
            EditorGUILayout.EndVertical();
            shown++;
        }
        if (shown == 0)
            EditorGUILayout.HelpBox("Unit info buttons are missing from UiButtonDesignProfile. Reopen this tab to restore Recruit, Scout, Investigate, Full Report, Bookmark, Sell, Attack, HP, and Speed.", MessageType.Warning);
    }

    static readonly string[] UiPanelSectionKeys = { "", "unit-info", "quest", "warband", "slots", "victory", "battle-legend", "other" };
    static readonly string[] UiPanelSectionLabels = { "All", "Unit info", "Quest", "Warband", "Save slots", "Victory", "Battle legend", "Other" };

    bool PanelMatchesSectionFilter(string section)
    {
        if (uiPanelSectionFilter <= 0 || uiPanelSectionFilter >= UiPanelSectionKeys.Length) return true;
        return string.Equals(section, UiPanelSectionKeys[uiPanelSectionFilter], StringComparison.OrdinalIgnoreCase);
    }

    void OpenSelectedPanelPreview()
    {
        if (uiPanelDesignProfile == null)
            uiPanelDesignProfile = EnsureUiPanelDesignAsset();
        uiPanelDesignProfile?.EnsureDefaults();
        if (uiPanelDesignProfile == null || uiPanelDesignProfile.panels == null || uiPanelDesignProfile.panels.Count == 0)
            return;
        int index = Mathf.Clamp(uiPanelSelected, 0, uiPanelDesignProfile.panels.Count - 1);
        SomersetUiPanelPreviewWindow.Open(uiPanelDesignProfile.panels[index]);
    }

    void DrawPanelSliceRow(UiPanelDesign panel, string label, ref Sprite sprite, ref string path)
    {
        EditorGUILayout.BeginHorizontal();
        sprite = (Sprite)EditorGUILayout.ObjectField(label + "  ·  " + SuggestedSliceArtSize(panel, label), sprite, typeof(Sprite), false);
        if (GUILayout.Button("Import png/jpg", GUILayout.Width(110)))
        {
            var imported = ImportUiDesignImage(label + " for " + (panel != null ? panel.id : "panel"));
            if (imported != null)
            {
                sprite = imported;
                path = AssetDatabase.GetAssetPath(imported);
                uiPanelStatus = "Imported " + label + " → " + path;
            }
        }
        if (GUILayout.Button("Clear", GUILayout.Width(52)))
        {
            sprite = null;
            path = "";
        }
        EditorGUILayout.EndHorizontal();
        if (sprite != null)
        {
            string p = AssetDatabase.GetAssetPath(sprite);
            if (!string.IsNullOrEmpty(p)) path = p;
        }
        EditorGUILayout.LabelField(" ", string.IsNullOrEmpty(path) ? "(no file)" : path, EditorStyles.miniLabel);
    }

    void DrawUiPanelPreview(UiPanelDesign panel)
    {
        if (panel == null) return;
        panel.EnsureSlices();
        UiPanelSliceSet slices = panel.slices;
        Rect r = GUILayoutUtility.GetRect(280f, 180f, GUILayout.ExpandWidth(true));
        DrawUiPanelPreviewRect(r, panel, slices, SamplePanelCopy(panel));
    }

    internal static void DrawUiPanelPreviewRect(Rect r, UiPanelDesign panel, UiPanelSliceSet slices, string sample)
    {
        Color fill = panel != null && panel.applyBackgroundColor
            ? panel.backgroundColor
            : new Color(0.08f, 0.09f, 0.11f, 1f);
        EditorGUI.DrawRect(r, fill);
        if (slices != null)
        {
            float c = Mathf.Clamp(slices.cornerSize, 12f, 40f);
            float b = Mathf.Clamp(slices.borderThickness, 6f, 28f);
            DrawPreviewSprite(new Rect(r.x + c, r.y + c, r.width - c * 2f, r.height - c * 2f), slices.backpane);
            DrawPreviewSprite(new Rect(r.x, r.y + c, b, r.height - c * 2f), slices.borderLeft);
            DrawPreviewSprite(new Rect(r.xMax - b, r.y + c, b, r.height - c * 2f), slices.borderRight);
            DrawPreviewSprite(new Rect(r.x + c, r.y, r.width - c * 2f, b), slices.borderTop);
            DrawPreviewSprite(new Rect(r.x + c, r.yMax - b, r.width - c * 2f, b), slices.borderBottom);
            DrawPreviewSprite(new Rect(r.x, r.yMax - c, c, c), slices.cornerLeftBottom);
            DrawPreviewSprite(new Rect(r.x, r.y, c, c), slices.cornerLeftTop);
            DrawPreviewSprite(new Rect(r.xMax - c, r.y, c, c), slices.cornerRightTop);
            DrawPreviewSprite(new Rect(r.xMax - c, r.yMax - c, c, c), slices.cornerRightBottom);
        }
        if (!string.IsNullOrEmpty(sample))
        {
            var style = new GUIStyle(EditorStyles.wordWrappedLabel) { alignment = TextAnchor.UpperLeft };
            style.normal.textColor = new Color(0.94f, 0.9f, 0.78f, 1f);
            GUI.Label(new Rect(r.x + 16f, r.y + 16f, r.width - 32f, r.height - 32f), sample, style);
        }
    }

    internal static string SamplePanelCopy(UiPanelDesign panel)
    {
        if (panel == null) return "";
        string id = panel.id ?? "";
        if (id.StartsWith("unit-info", StringComparison.OrdinalIgnoreCase) || id == "unit-info")
            return "UNIT INFO\nPeasant  HP 22  ATK 8  SPD 11\nHire  Negotiate  Train  Bookmark";
        if (string.Equals(panel.section, "quest", StringComparison.OrdinalIgnoreCase))
            return "QUEST / LEGENDS\nNeed: 8 Peasants\nSir Kay  locked";
        if (string.Equals(panel.section, "warband", StringComparison.OrdinalIgnoreCase))
            return "WARBAND\nUnits: 10/10\nFront  Back  extras";
        if (string.Equals(panel.section, "slots", StringComparison.OrdinalIgnoreCase))
            return "SAVE SLOTS\nSlot 1   Load   Save\nSlot 2   Load   Save\nSlot 3   Load   Save";
        if (string.Equals(panel.section, "victory", StringComparison.OrdinalIgnoreCase))
            return "VICTORY\nGold ledger   TOP UNITS\nDeaths   Survivors\nReward cards stay clickable";
        if (string.Equals(panel.section, "battle-legend", StringComparison.OrdinalIgnoreCase))
            return "BATTLE LEGEND\nAttack / Defend / verbs\nRelics and Need copy";
        return string.IsNullOrEmpty(panel.displayName) ? panel.targetObjectName : panel.displayName;
    }

    static void DrawPreviewSprite(Rect rect, Sprite sprite)
    {
        if (sprite == null || sprite.texture == null) return;
        GUI.DrawTexture(rect, sprite.texture, ScaleMode.StretchToFill, true);
    }

    void DrawHudButtonsTab()
    {
        if (uiButtonDesignProfile == null)
            uiButtonDesignProfile = EnsureUiButtonDesignAsset();
        uiButtonDesignProfile?.EnsureDefaults();

        EditorGUILayout.LabelField("HUD & Menu Buttons — titles and font styles", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Design HUD and menu buttons. Customize the title, font asset, font style, size, and color.\n"
            + "Suggested art sizes sit next to each button fill. Sizes are Play Mode pixels at 1920×1080.\n"
            + "The HUD Legends button title stays Legends. Live Warband and Awards counts stay live until Apply title is on.\n"
            + "Unit info buttons are on Tab 9 with the Unit info panel. Play Mode reads UiButtonDesignProfile in Resources. Tabs 1–9 stay.",
            MessageType.Info);

        uiButtonDesignProfile = (UiButtonDesignProfile)EditorGUILayout.ObjectField(
            "UiButtonDesignProfile", uiButtonDesignProfile, typeof(UiButtonDesignProfile), false);
        if (uiButtonDesignProfile == null)
        {
            if (GUILayout.Button("Create UiButtonDesignProfile"))
                uiButtonDesignProfile = EnsureUiButtonDesignAsset();
            return;
        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save HUD & Menu Buttons", GUILayout.Height(28)))
        {
            PersistUiButtonDesignProfile("SaveButton");
            uiButtonUnsaved = false;
            uiButtonStatus = "Saved HUD and menu buttons. Play Mode will use this design.";
        }
        if (GUILayout.Button("Open Preview Window", GUILayout.Height(28)))
        {
            if (uiButtonDesignProfile.buttons != null && uiButtonDesignProfile.buttons.Count > 0)
            {
                int index = Mathf.Clamp(uiButtonSelected, 0, uiButtonDesignProfile.buttons.Count - 1);
                SomersetUiButtonPreviewWindow.Open(uiButtonDesignProfile.buttons[index]);
            }
        }
        if (GUILayout.Button("Add Custom Button", GUILayout.Height(28)))
        {
            uiButtonDesignProfile.EnsureLists();
            int n = uiButtonDesignProfile.buttons.Count + 1;
            uiButtonDesignProfile.buttons.Add(new UiButtonDesign
            {
                id = "custom-btn-" + n,
                displayName = "Custom button " + n,
                objectName = "CustomButton" + n,
                title = "Button",
                fontSize = 18f,
                fontColor = Color.white
            });
            uiButtonSelected = uiButtonDesignProfile.buttons.Count - 1;
            uiButtonUnsaved = true;
            uiButtonStatus = "Custom button added. Preview, then Save HUD & Menu Buttons.";
        }
        EditorGUILayout.EndHorizontal();

        if (uiButtonUnsaved)
            EditorGUILayout.HelpBox("Preview only. Changes are visible now and write when you click Save HUD & Menu Buttons.", MessageType.Warning);

        if (!string.IsNullOrEmpty(uiButtonStatus))
            EditorGUILayout.HelpBox(uiButtonStatus, MessageType.None);

        uiButtonScroll = EditorGUILayout.BeginScrollView(uiButtonScroll, GUILayout.MinHeight(280f));
        for (int i = 0; i < uiButtonDesignProfile.buttons.Count; i++)
        {
            var btn = uiButtonDesignProfile.buttons[i];
            if (btn == null) continue;
            if (UiButtonDesignProfile.IsUnitInfoButton(btn)) continue;
            bool selected = uiButtonSelected == i;
            EditorGUILayout.BeginVertical(selected ? EditorStyles.helpBox : "box");
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Toggle(selected, btn.displayName + "  (" + btn.objectName + ")", EditorStyles.foldoutHeader) && !selected)
                uiButtonSelected = i;
            GUILayout.FlexibleSpace();
            GUILayout.Label("Suggested art " + SuggestedButtonArtSize(btn), EditorStyles.miniLabel, GUILayout.Width(160));
            GUILayout.Label(btn.lockTitle ? "Legends" : (btn.font != null ? "FONT" : "default"), EditorStyles.miniLabel, GUILayout.Width(64));
            EditorGUILayout.EndHorizontal();

            if (uiButtonSelected == i)
            {
                EditorGUI.BeginChangeCheck();
                btn.displayName = EditorGUILayout.TextField("Button name", btn.displayName);
                btn.objectName = EditorGUILayout.TextField("Play Mode object", btn.objectName);
                if (btn.lockTitle)
                {
                    btn.title = UiButtonDesignProfile.HudLegendsTitle;
                    btn.applyTitle = true;
                    EditorGUILayout.LabelField("Title", UiButtonDesignProfile.HudLegendsTitle + "  (HUD label stays Legends)");
                }
                else
                {
                    btn.applyTitle = EditorGUILayout.Toggle("Apply title", btn.applyTitle);
                    btn.title = EditorGUILayout.TextField("Title", btn.title);
                }
                btn.font = (TMP_FontAsset)EditorGUILayout.ObjectField("Font", btn.font, typeof(TMP_FontAsset), false);
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Import TTF / OTF font", GUILayout.Width(160)))
                {
                    var imported = ImportUiDesignFont(btn);
                    if (imported != null)
                    {
                        btn.font = imported;
                        btn.fontPath = AssetDatabase.GetAssetPath(imported);
                        uiButtonStatus = "Imported font → " + btn.fontPath;
                    }
                }
                EditorGUILayout.EndHorizontal();
                EditorGUI.BeginChangeCheck();
                btn.fontStyle = (UiButtonFontStyle)EditorGUILayout.EnumPopup("Font style", btn.fontStyle);
                if (EditorGUI.EndChangeCheck()) btn.applyFontStyle = true;
                btn.applyFontStyle = EditorGUILayout.Toggle("Apply font style", btn.applyFontStyle);
                EditorGUI.BeginChangeCheck();
                btn.fontSize = EditorGUILayout.Slider("Font size", btn.fontSize <= 1f ? 18f : btn.fontSize, 10f, 48f);
                if (EditorGUI.EndChangeCheck()) btn.applyFontSize = true;
                btn.applyFontSize = EditorGUILayout.Toggle("Apply font size", btn.applyFontSize);
                EditorGUI.BeginChangeCheck();
                btn.fontColor = EditorGUILayout.ColorField("Font color", btn.fontColor);
                if (EditorGUI.EndChangeCheck()) btn.applyFontColor = true;
                btn.applyFontColor = EditorGUILayout.Toggle("Apply font color", btn.applyFontColor);
                btn.fillSprite = (Sprite)EditorGUILayout.ObjectField(
                    "Button fill (png/jpg)  ·  Suggested art " + SuggestedButtonArtSize(btn),
                    btn.fillSprite, typeof(Sprite), false);
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("Import fill png/jpg", GUILayout.Width(150)))
                {
                    var fill = ImportUiDesignImage("fill for " + btn.id);
                    if (fill != null)
                    {
                        btn.fillSprite = fill;
                        btn.fillPath = AssetDatabase.GetAssetPath(fill);
                    }
                }
                EditorGUILayout.EndHorizontal();
                DrawButtonPreview(btn);
                if (GUILayout.Button("Open Preview Window"))
                    SomersetUiButtonPreviewWindow.Open(btn);
                if (EditorGUI.EndChangeCheck())
                {
                    uiButtonUnsaved = true;
                    uiButtonStatus = "Preview updated. Click Save HUD & Menu Buttons to write the design.";
                    SomersetUiButtonPreviewWindow.RepaintOpen();
                }
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    void DrawButtonPreview(UiButtonDesign btn)
    {
        if (btn == null) return;
        Rect r = GUILayoutUtility.GetRect(220f, 42f, GUILayout.ExpandWidth(true));
        EditorGUI.DrawRect(r, new Color(0.16f, 0.18f, 0.22f, 1f));
        if (btn.fillSprite != null && btn.fillSprite.texture != null)
            GUI.DrawTexture(r, btn.fillSprite.texture, ScaleMode.StretchToFill, true);
        var style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Mathf.RoundToInt(btn.fontSize), 10, 28),
            fontStyle = btn.fontStyle == UiButtonFontStyle.Bold || btn.fontStyle == UiButtonFontStyle.BoldItalic
                ? FontStyle.Bold
                : (btn.fontStyle == UiButtonFontStyle.Italic ? FontStyle.Italic : FontStyle.Normal)
        };
        style.normal.textColor = btn.fontColor;
        GUI.Label(r, btn.lockTitle ? UiButtonDesignProfile.HudLegendsTitle : (string.IsNullOrEmpty(btn.title) ? btn.displayName : btn.title), style);
    }

    internal static void DrawButtonPreviewRect(Rect r, UiButtonDesign btn)
    {
        if (btn == null) return;
        EditorGUI.DrawRect(r, new Color(0.16f, 0.18f, 0.22f, 1f));
        if (btn.fillSprite != null && btn.fillSprite.texture != null)
            GUI.DrawTexture(r, btn.fillSprite.texture, ScaleMode.StretchToFill, true);
        var style = new GUIStyle(EditorStyles.boldLabel)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = Mathf.Clamp(Mathf.RoundToInt(btn.fontSize), 10, 36),
            fontStyle = btn.fontStyle == UiButtonFontStyle.Bold || btn.fontStyle == UiButtonFontStyle.BoldItalic
                ? FontStyle.Bold
                : (btn.fontStyle == UiButtonFontStyle.Italic ? FontStyle.Italic : FontStyle.Normal)
        };
        style.normal.textColor = btn.fontColor;
        GUI.Label(r, btn.lockTitle ? UiButtonDesignProfile.HudLegendsTitle : (string.IsNullOrEmpty(btn.title) ? btn.displayName : btn.title), style);
    }

    Sprite ImportUiDesignImage(string hint)
    {
        string path = EditorUtility.OpenFilePanelWithFilters(
            "Import panel / button art (" + hint + ")",
            "",
            new[] { "Image files", "png,jpg,jpeg", "All files", "*" });
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        if (!SomersetUiDesignAssets.IsAcceptedImageExtension(path))
        {
            uiPanelStatus = "Only png, jpeg, and jpg files are accepted.";
            uiButtonStatus = uiPanelStatus;
            return null;
        }
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/ArchitectArt");
        EnsureFolder(UiDesignArtFolder);
        string ext = Path.GetExtension(path).ToLowerInvariant();
        string baseName = SanitizePlaylistName(Path.GetFileNameWithoutExtension(path));
        if (string.IsNullOrEmpty(baseName)) baseName = "ui_art";
        string destAsset = UiDesignArtFolder + "/" + baseName + ext;
        int n = 2;
        while (File.Exists(PlaylistDestFull(destAsset)))
        {
            destAsset = UiDesignArtFolder + "/" + baseName + "_" + n + ext;
            n++;
        }
        File.Copy(path, PlaylistDestFull(destAsset), overwrite: false);
        AssetDatabase.ImportAsset(destAsset, ImportAssetOptions.ForceUpdate);
        var importer = AssetImporter.GetAtPath(destAsset) as TextureImporter;
        if (importer != null)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
            importer.SaveAndReimport();
        }
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(destAsset);
        if (sprite != null) return sprite;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(destAsset);
        if (tex == null) return null;
        return Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
    }

    TMP_FontAsset ImportUiDesignFont(UiButtonDesign btn)
    {
        string path = EditorUtility.OpenFilePanelWithFilters(
            "Import button font",
            "",
            new[] { "Font files", "ttf,otf", "All files", "*" });
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        string ext = Path.GetExtension(path);
        if (!string.Equals(ext, ".ttf", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(ext, ".otf", StringComparison.OrdinalIgnoreCase))
        {
            uiButtonStatus = "Fonts must be TTF or OTF, or pick an existing TMP_FontAsset.";
            return null;
        }
        EnsureFolder("Assets/Resources");
        EnsureFolder("Assets/Resources/ArchitectArt");
        EnsureFolder(UiDesignArtFolder);
        string baseName = SanitizePlaylistName(Path.GetFileNameWithoutExtension(path));
        if (string.IsNullOrEmpty(baseName)) baseName = "ui_font";
        string destFont = UiDesignArtFolder + "/" + baseName + ext.ToLowerInvariant();
        int n = 2;
        while (File.Exists(PlaylistDestFull(destFont)))
        {
            destFont = UiDesignArtFolder + "/" + baseName + "_" + n + ext.ToLowerInvariant();
            n++;
        }
        File.Copy(path, PlaylistDestFull(destFont), overwrite: false);
        AssetDatabase.ImportAsset(destFont, ImportAssetOptions.ForceUpdate);
        var source = AssetDatabase.LoadAssetAtPath<Font>(destFont);
        if (source == null)
        {
            uiButtonStatus = "Unity could not load " + Path.GetFileName(path) + " as a Font.";
            return null;
        }
        TMP_FontAsset created = null;
        try { created = TMP_FontAsset.CreateFontAsset(source); }
        catch (Exception ex)
        {
            uiButtonStatus = "TMP font create failed: " + ex.Message;
            return null;
        }
        if (created == null) return null;
        string destAsset = UiDesignArtFolder + "/" + baseName + " SDF.asset";
        n = 2;
        while (File.Exists(PlaylistDestFull(destAsset)))
        {
            destAsset = UiDesignArtFolder + "/" + baseName + "_" + n + " SDF.asset";
            n++;
        }
        AssetDatabase.CreateAsset(created, destAsset);
        if (created.material != null)
            AssetDatabase.AddObjectToAsset(created.material, destAsset);
        if (created.atlasTexture != null)
            AssetDatabase.AddObjectToAsset(created.atlasTexture, destAsset);
        AssetDatabase.SaveAssets();
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(destAsset) ?? created;
    }

    // tip: drawstorymodetab-compile — DrawStoryModeTab is a member of ArthurianArtArchitectWindow, before the BuildPersist embed.
    // tip: hardcore-profile-story — Tab 11 authors opening and closing story as video or scripted unit events.
    StoryModeData storyModeData;
    int storyEditWhich;
    Vector2 storyEventScroll;
    int storyPreviewEvent;

    void DrawStoryModeTab()
    {
        EditorGUILayout.LabelField("11 · Story Mode", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "Author the opening story and the closing story. Each can be a video or scripted unit events. "
            + "Preview Opening Story and Preview Closing Story play in Play Mode. SoftPromote Persist untouched.",
            MessageType.Info);

        if (storyModeData == null)
            storyModeData = StoryModeRuntime.Load();
        storyModeData.opening ??= new StorySequenceData();
        storyModeData.closing ??= new StorySequenceData();
        storyModeData.opening.events ??= new System.Collections.Generic.List<StoryUnitEvent>();
        storyModeData.closing.events ??= new System.Collections.Generic.List<StoryUnitEvent>();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Toggle(storyEditWhich == 0, "Opening Story", EditorStyles.toolbarButton))
            storyEditWhich = 0;
        if (GUILayout.Toggle(storyEditWhich == 1, "Closing Story", EditorStyles.toolbarButton))
            storyEditWhich = 1;
        EditorGUILayout.EndHorizontal();

        var seq = storyEditWhich == 0 ? storyModeData.opening : storyModeData.closing;
        seq.mode = EditorGUILayout.Popup("Playback", seq.mode, new[] { "Video", "Scripted unit events" });
        if (seq.mode == (int)StoryPlaybackMode.Video)
        {
            seq.videoAssetPath = EditorGUILayout.TextField("Video asset path", seq.videoAssetPath ?? "");
            var clip = string.IsNullOrEmpty(seq.videoAssetPath)
                ? null
                : AssetDatabase.LoadAssetAtPath<UnityEngine.Video.VideoClip>(seq.videoAssetPath);
            var picked = (UnityEngine.Video.VideoClip)EditorGUILayout.ObjectField("VideoClip", clip, typeof(UnityEngine.Video.VideoClip), false);
            if (picked != null)
                seq.videoAssetPath = AssetDatabase.GetAssetPath(picked);
        }
        else
        {
            EditorGUILayout.LabelField("Scripted unit events", EditorStyles.boldLabel);
            storyEventScroll = EditorGUILayout.BeginScrollView(storyEventScroll, GUILayout.MinHeight(220f));
            for (int i = 0; i < seq.events.Count; i++)
            {
                var ev = seq.events[i] ?? new StoryUnitEvent();
                seq.events[i] = ev;
                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.LabelField("Event " + (i + 1), EditorStyles.miniBoldLabel);
                ev.speakerName = EditorGUILayout.TextField("Speaker", ev.speakerName ?? "");
                ev.unitType = EditorGUILayout.TextField("Unit type", ev.unitType ?? "Peasant");
                ev.pewSeatIndex = EditorGUILayout.IntSlider("Pew seat", ev.pewSeatIndex, 0, 47);
                ev.action = EditorGUILayout.TextField("Action", ev.action ?? "speak");
                ev.line = EditorGUILayout.TextField("Line", ev.line ?? "");
                ev.durationSec = EditorGUILayout.Slider("Seconds", ev.durationSec <= 0f ? 3f : ev.durationSec, 0.6f, 12f);
                if (GUILayout.Button("Remove event"))
                {
                    seq.events.RemoveAt(i);
                    break;
                }
                EditorGUILayout.EndVertical();
            }
            EditorGUILayout.EndScrollView();
            if (GUILayout.Button("Add unit event"))
                seq.events.Add(new StoryUnitEvent());
        }

        storyModeData.creditsText = EditorGUILayout.TextField("Credits", storyModeData.creditsText ?? StoryModeRuntime.DefaultCredits);

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Save Story Mode"))
        {
            StoryModeRuntime.Save(storyModeData);
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Story Mode", "Saved opening and closing story.", "OK");
        }
        if (GUILayout.Button("Reload Story Mode"))
            storyModeData = StoryModeRuntime.Load();
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);
        DrawStoryPreview(seq);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Preview Opening Story"))
            PreviewStoryInPlayMode("opening");
        if (GUILayout.Button("Preview Closing Story"))
            PreviewStoryInPlayMode("closing");
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.HelpBox(
            "Editor preview steps through the authored events below. Play Mode preview uses StoryModeRuntime on the boot scene.",
            MessageType.None);
    }

    void DrawStoryPreview(StorySequenceData seq)
    {
        if (seq == null) return;
        if (seq.mode == (int)StoryPlaybackMode.Video)
        {
            EditorGUILayout.LabelField("Video preview path: " + (string.IsNullOrEmpty(seq.videoAssetPath) ? "(none)" : seq.videoAssetPath));
            return;
        }
        if (seq.events == null || seq.events.Count == 0)
        {
            EditorGUILayout.LabelField("No events to preview.");
            return;
        }
        storyPreviewEvent = Mathf.Clamp(storyPreviewEvent, 0, seq.events.Count - 1);
        var ev = seq.events[storyPreviewEvent] ?? new StoryUnitEvent();
        EditorGUILayout.HelpBox(
            (storyEditWhich == 0 ? "OPENING" : "CLOSING") + "  " + (storyPreviewEvent + 1) + "/" + seq.events.Count
            + "\n" + (ev.speakerName ?? "") + " · " + (ev.unitType ?? "") + " · pew " + ev.pewSeatIndex
            + " · " + (ev.action ?? "") + "\n" + (ev.line ?? ""),
            MessageType.None);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Prev event") && storyPreviewEvent > 0) storyPreviewEvent--;
        if (GUILayout.Button("Next event") && storyPreviewEvent < seq.events.Count - 1) storyPreviewEvent++;
        EditorGUILayout.EndHorizontal();
    }

    void PreviewStoryInPlayMode(string which)
    {
        if (storyModeData != null) StoryModeRuntime.Save(storyModeData);
        StoryModeRuntime.PreviewWhich = which;
        if (!EditorApplication.isPlaying)
        {
            EditorApplication.isPlaying = true;
            return;
        }
        var runtime = StoryModeRuntime.EnsureExists();
        if (string.Equals(which, "closing", System.StringComparison.OrdinalIgnoreCase))
            runtime.PlayClosing(null);
        else
            runtime.PlayOpening(null);
    }
}

/// <summary>Unsaved Tab 9 panel preview. Save UI Panels writes the design.</summary>
public class SomersetUiPanelPreviewWindow : EditorWindow
{
    [System.NonSerialized] UiPanelDesign design;

    public static void Open(UiPanelDesign panel)
    {
        var win = GetWindow<SomersetUiPanelPreviewWindow>("UI Panel Preview");
        win.minSize = new Vector2(420f, 320f);
        win.design = panel;
        win.Show();
        win.Focus();
        win.Repaint();
    }

    public static void RepaintOpen()
    {
        var windows = Resources.FindObjectsOfTypeAll<SomersetUiPanelPreviewWindow>();
        if (windows == null) return;
        for (int i = 0; i < windows.Length; i++)
            windows[i]?.Repaint();
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Panel preview — unsaved until Save UI Panels", EditorStyles.boldLabel);
        if (design == null)
        {
            EditorGUILayout.HelpBox("Select a panel on Tab 9 · UI Panels, then Open Preview Window.", MessageType.Info);
            return;
        }
        design.EnsureSlices();
        EditorGUILayout.LabelField(design.displayName + "  →  " + design.targetObjectName);
        EditorGUILayout.LabelField("Section", UiPanelDesignProfile.SectionLabel(design.section));
        EditorGUILayout.LabelField("Suggested art", ArthurianArtArchitectWindow.SuggestedPanelArtSize(design));
        Rect r = GUILayoutUtility.GetRect(360f, 240f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        ArthurianArtArchitectWindow.DrawUiPanelPreviewRect(
            r, design, design.slices, ArthurianArtArchitectWindow.SamplePanelCopy(design));
        EditorGUILayout.HelpBox("This window shows the current edit. Click Save UI Panels on Tab 9 to write Play Mode.", MessageType.None);
    }
}

/// <summary>Unsaved Tab 10 button preview. Save HUD & Menu Buttons writes the design.</summary>
public class SomersetUiButtonPreviewWindow : EditorWindow
{
    [System.NonSerialized] UiButtonDesign design;

    public static void Open(UiButtonDesign button)
    {
        var win = GetWindow<SomersetUiButtonPreviewWindow>("HUD Button Preview");
        win.minSize = new Vector2(360f, 180f);
        win.design = button;
        win.Show();
        win.Focus();
        win.Repaint();
    }

    public static void RepaintOpen()
    {
        var windows = Resources.FindObjectsOfTypeAll<SomersetUiButtonPreviewWindow>();
        if (windows == null) return;
        for (int i = 0; i < windows.Length; i++)
            windows[i]?.Repaint();
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Button preview — unsaved until Save HUD & Menu Buttons", EditorStyles.boldLabel);
        if (design == null)
        {
            EditorGUILayout.HelpBox("Select a button on Tab 10, then Open Preview Window.", MessageType.Info);
            return;
        }
        EditorGUILayout.LabelField(design.displayName + "  →  " + design.objectName);
        EditorGUILayout.LabelField("Suggested art", ArthurianArtArchitectWindow.SuggestedButtonArtSize(design));
        Rect r = GUILayoutUtility.GetRect(280f, 64f, GUILayout.ExpandWidth(true));
        ArthurianArtArchitectWindow.DrawButtonPreviewRect(r, design);
        EditorGUILayout.HelpBox("HUD Legends title stays Legends. Click Save HUD & Menu Buttons on Tab 10 to write Play Mode.", MessageType.None);
    }
}

// ===== fix-architect-pool-load-list EMBEDDED ArthurianArchitectBuildPersist (Force Sync nuclear — do not remove) =====
// Standalone ArthurianArchitectBuildPersist.cs is a stub only. Type lives HERE so MustRestore
// Architect host always compiles Promote* + IPreprocessBuild (CS0103 hard fix after #47).
/// <summary>
/// Keeps Architect Resources profiles + artwork in player builds.
/// tip: fix-assets-wipe-each-play (embedded in ArthurianArtArchitectWindow)
///
/// Profiles (StageLayout, ClassSpritePool, SceneBackground, LegendPewPortrait, BattleGoodEvil) live under
/// Assets/Resources/ and must ship with the build. Ensure/Load rematerialize from path
/// backups via Resources.Load / StreamingAssets — never Editor-only wipe at runtime.
/// SoftPromote runs from Architect PersistAll on OnDisable/OnDestroy/Save.
/// </summary>
public class ArthurianArchitectBuildPersist : IPreprocessBuildWithReport
{
    public const string TipId = "arthurian-menu-recovery";
    public const string ArchitectArtRoot = "Assets/Resources/ArchitectArt";
    public const string StreamingRel = "Assets/StreamingAssets/DemonKnightArchitect";
    public const string ManifestRel = "Assets/StreamingAssets/DemonKnightArchitect/BUILD_INCLUDE.txt";

    public int callbackOrder => 50;

    [MenuItem("Arthurian/Prepare Architect Art for Player Build", false, 52)]
    public static void PrepareMenu()
    {
        string report = PrepareForPlayerBuild(forceCopyStreaming: true);
        EditorUtility.DisplayDialog(
            "Architect Build Persist",
            report + "\n\nInclude these in File → Build Settings / Build:\n"
            + "• Assets/Resources/*.asset profiles\n"
            + "• Assets/Resources/ArchitectArt/**\n"
            + "• Assets/StreamingAssets/DemonKnightArchitect/** (optional fallback)\n"
            + "• Referenced sprite textures (or their ArchitectArt copies)",
            "OK");
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        try
        {
            // tip: fix-assets-wipe-each-play — never Ensure CreateInstance mid-compile;
            // soft-skip so player builds do not abort on stale Profile MonoScript.
            if (EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                Debug.LogWarning(
                    "[DemonKnight] Architect build persist skipped during compile/import ("
                    + TipId + ") — profiles remapped after scripts finish.");
                return;
            }
            string msg = PrepareForPlayerBuild(forceCopyStreaming: true);
            Debug.Log("[DemonKnight] Architect build persist (" + TipId + "):\n" + msg);
        }
        catch (Exception ex)
        {
            // Soft-fail — never wipe profiles / never abort build for missing optional art.
            Debug.LogWarning("[DemonKnight] Architect build persist soft-fail: " + ex.Message);
        }
    }

    /// <summary>
    /// Ensure profile assets exist, rematerialize path backups, promote sprites into
    /// Resources/ArchitectArt, mirror files into StreamingAssets. Never deletes profile YAML.
    /// tip: fix-assets-wipe-each-play — soft when Ensure returns null mid-compile.
    /// </summary>
    public static string PrepareForPlayerBuild(bool forceCopyStreaming)
    {
        var log = new StringBuilder();
        log.AppendLine("tip=" + TipId);

        if (EditorApplication.isCompiling || EditorApplication.isUpdating)
        {
            log.AppendLine("SKIP Ensure during compile/import (no CreateInstance / no recreate).");
            return log.ToString().TrimEnd();
        }

        EnsureFolder("Assets/Resources");
        EnsureFolder(ArchitectArtRoot);
        EnsureFolder(ArchitectArtRoot + "/Body");
        EnsureFolder(ArchitectArtRoot + "/Face");
        EnsureFolder(ArchitectArtRoot + "/Stage");
        EnsureFolder(ArchitectArtRoot + "/SceneBg");
        EnsureFolder(ArchitectArtRoot + "/Battle");
        EnsureFolder("Assets/StreamingAssets");
        EnsureFolder(StreamingRel);

        var stage = ArthurianStageLayoutProfileEnsure.EnsureAsset();
        var scene = ArthurianStageLayoutProfileEnsure.EnsureSceneBackgroundAsset();
        var body = ArthurianStageLayoutProfileEnsure.EnsureClassSpritePoolAsset();
        var face = ArthurianStageLayoutProfileEnsure.EnsureLegendPewPortraitAsset();
        var battle = ArthurianStageLayoutProfileEnsure.EnsureBattleGoodEvilSpritePoolAsset();

        int promoted = 0;
        // Build prepare swaps live refs onto Resources copies so player builds keep sprites.
        promoted += PromoteStageLayoutIntoResources(stage, swapLiveRefs: true);
        promoted += PromoteSceneBackgroundIntoResources(scene, swapLiveRefs: true);
        promoted += PromoteClassPoolIntoResources(body, swapLiveRefs: true);
        promoted += PromoteLegendPewIntoResources(face, swapLiveRefs: true);
        promoted += PromoteBattleGoodEvilIntoResources(battle, swapLiveRefs: true);

        // Rematerialize after promote (Editor + runtime-safe paths).
        stage?.RematerializeSpritesFromPaths();
        body?.RematerializeSpritesFromPaths();
        face?.RematerializeSpritesFromPaths();
        battle?.RematerializeSpritesFromPaths();

        if (forceCopyStreaming)
            CopyReferencedTexturesToStreaming(stage, scene, body, face, battle, log);

        WriteManifest(stage, scene, body, face, battle, promoted, log);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        log.AppendLine(
            $"Profiles: Stage={(stage != null)} SceneBg={(scene != null)} "
            + $"ClassPool={(body != null)} LegendPew={(face != null)} "
            + $"Battle={(battle != null)}; promotedSprites≈{promoted}");
        log.AppendLine("NO Editor wipe of Resources profiles during build preprocess.");
        return log.ToString().TrimEnd();
    }

    public static int PromoteClassPoolIntoResources(ClassSpritePoolProfile p, bool swapLiveRefs = false)
    {
        if (p == null) return 0;
        p.EnsureLists();
        int n = 0;
        n += PromoteList(p.peasantSprites, p.peasantAssetPaths, "Body/Peasant", swapLiveRefs);
        n += PromoteList(p.warriorSprites, p.warriorAssetPaths, "Body/Warrior", swapLiveRefs);
        n += PromoteList(p.knightSprites, p.knightAssetPaths, "Body/Knight", swapLiveRefs);
        EditorUtility.SetDirty(p);
        return n;
    }

    public static int PromoteLegendPewIntoResources(LegendPewPortraitProfile p, bool swapLiveRefs = false)
    {
        if (p == null) return 0;
        p.EnsureSlotsAndLists();
        int n = 0;
        n += PromoteList(p.peasantFaceProfiles, p.peasantFaceAssetPaths, "Face/Peasant", swapLiveRefs);
        n += PromoteList(p.warriorFaceProfiles, p.warriorFaceAssetPaths, "Face/Warrior", swapLiveRefs);
        n += PromoteList(p.knightFaceProfiles, p.knightFaceAssetPaths, "Face/Knight", swapLiveRefs);
        if (p.legendPortraits != null)
        {
            for (int i = 0; i < p.legendPortraits.Count; i++)
            {
                var e = p.legendPortraits[i];
                if (e == null || e.facePortrait == null) continue;
                Sprite original = e.facePortrait;
                Sprite promoted = PromoteSprite(original, "Face/Legend/" + e.unitType);
                if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferred)
                    && deferred.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.assetPath = deferred;
                    n++;
                }
                if (promoted != null)
                {
                    string ap = AssetDatabase.GetAssetPath(promoted);
                    if (!string.IsNullOrEmpty(ap)
                        && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        e.assetPath = ap;
                        n++;
                    }
                    if (swapLiveRefs || e.facePortrait == null)
                        e.facePortrait = promoted;
                }
                if (string.IsNullOrEmpty(e.assetPath) && e.facePortrait != null)
                {
                    string ap = AssetDatabase.GetAssetPath(e.facePortrait);
                    if (!string.IsNullOrEmpty(ap)) e.assetPath = ap;
                }
            }
        }
        EditorUtility.SetDirty(p);
        return n;
    }

    public static int PromoteBattleGoodEvilIntoResources(BattleGoodEvilSpritePoolProfile p, bool swapLiveRefs = false)
    {
        if (p == null) return 0;
        p.EnsureSlotsAndLists();
        int n = 0;
        n += PromoteList(p.peasantBattleSprites, p.peasantBattleAssetPaths, "Battle/Good/Peasant", swapLiveRefs);
        n += PromoteList(p.warriorBattleSprites, p.warriorBattleAssetPaths, "Battle/Good/Warrior", swapLiveRefs);
        n += PromoteList(p.knightBattleSprites, p.knightBattleAssetPaths, "Battle/Good/Knight", swapLiveRefs);
        n += PromoteList(p.priestBattleSprites, p.priestBattleAssetPaths, "Battle/Good/Priest", swapLiveRefs);
        n += PromoteList(p.demonImpBattleSprites, p.demonImpBattleAssetPaths, "Battle/Evil/Imp", swapLiveRefs);
        n += PromoteList(p.hellhoundBattleSprites, p.hellhoundBattleAssetPaths, "Battle/Evil/Hellhound", swapLiveRefs);
        n += PromoteList(p.dreadLordBattleSprites, p.dreadLordBattleAssetPaths, "Battle/Evil/DreadLord", swapLiveRefs);
        n += PromoteBattleSlots(p.goodLegendSlots, "Battle/Good/Legend", swapLiveRefs);
        n += PromoteBattleSlots(p.evilBossSlots, "Battle/Evil/Boss", swapLiveRefs);
        n += PromoteSpriteCombatAnims(p.spriteCombatAnims, swapLiveRefs);
        EditorUtility.SetDirty(p);
        return n;
    }

    /// <summary>tip: tab6-battle-combat-legend — SoftPromote Attack/Defend frames into ArchitectArt/Battle.</summary>
    static int PromoteSpriteCombatAnims(List<SpriteCombatAnimBinding> bindings, bool swapLiveRefs)
    {
        if (bindings == null) return 0;
        int n = 0;
        for (int i = 0; i < bindings.Count; i++)
        {
            var b = bindings[i];
            if (b == null) continue;
            // SoftPromote belt: null clips after Force Sync rematerialize must not NRE SoftInvoke.
            b.EnsureLists();
            if (b.attackClip == null || b.defendClip == null) continue;
            b.attackClip.frames ??= new List<Sprite>();
            b.defendClip.frames ??= new List<Sprite>();
            b.attackFramePaths ??= new List<string>();
            b.defendFramePaths ??= new List<string>();
            string sub = "Battle/CombatAnim/" + i;
            if (b.anchorSprite != null)
            {
                Sprite original = b.anchorSprite;
                Sprite promoted = PromoteSprite(original, sub + "/Anchor");
                if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferred)
                    && deferred.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    b.anchorAssetPath = deferred;
                    n++;
                }
                if (promoted != null)
                {
                    string ap = AssetDatabase.GetAssetPath(promoted);
                    if (!string.IsNullOrEmpty(ap)
                        && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        b.anchorAssetPath = ap;
                        n++;
                    }
                    if (swapLiveRefs || b.anchorSprite == null)
                        b.anchorSprite = promoted;
                }
                if (string.IsNullOrEmpty(b.anchorAssetPath) && b.anchorSprite != null)
                {
                    string ap = AssetDatabase.GetAssetPath(b.anchorSprite);
                    if (!string.IsNullOrEmpty(ap)) b.anchorAssetPath = ap;
                }
            }
            n += PromoteList(b.attackClip.frames, b.attackFramePaths, sub + "/Attack", swapLiveRefs);
            n += PromoteList(b.defendClip.frames, b.defendFramePaths, sub + "/Defend", swapLiveRefs);
        }
        return n;
    }

    static int PromoteBattleSlots(List<BattleSpriteSlotEntry> slots, string sub, bool swapLiveRefs)
    {
        if (slots == null) return 0;
        int n = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            var e = slots[i];
            if (e == null || e.battleSprite == null) continue;
            Sprite original = e.battleSprite;
            Sprite promoted = PromoteSprite(original, sub + "/" + e.unitType);
            if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferred)
                && deferred.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                e.assetPath = deferred;
                n++;
            }
            if (promoted != null)
            {
                string ap = AssetDatabase.GetAssetPath(promoted);
                if (!string.IsNullOrEmpty(ap)
                    && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.assetPath = ap;
                    n++;
                }
                if (swapLiveRefs || e.battleSprite == null)
                    e.battleSprite = promoted;
            }
            if (string.IsNullOrEmpty(e.assetPath) && e.battleSprite != null)
            {
                string ap = AssetDatabase.GetAssetPath(e.battleSprite);
                if (!string.IsNullOrEmpty(ap)) e.assetPath = ap;
            }
        }
        return n;
    }

    public static int PromoteStageLayoutIntoResources(StageLayoutProfile p, bool swapLiveRefs = false)
    {
        if (p == null) return 0;
        p.EnsureSlotCounts();
        int n = 0;
        n += PromoteSlots(p.churchPewSlots, "Stage/Church", swapLiveRefs);
        n += PromoteSlots(p.playerBattleSlots, "Stage/Player", swapLiveRefs);
        n += PromoteSlots(p.enemyBattleSlots, "Stage/Enemy", swapLiveRefs);
        EditorUtility.SetDirty(p);
        return n;
    }

    public static int PromoteSceneBackgroundIntoResources(SceneBackgroundProfile p, bool swapLiveRefs = false)
    {
        if (p == null) return 0;
        p.EnsureDefaultEntries();
        int n = 0;
        if (p.entries == null) return 0;
        for (int i = 0; i < p.entries.Count; i++)
        {
            var e = p.entries[i];
            if (e == null) continue;
            if (e.imageSprite != null)
            {
                Sprite original = e.imageSprite;
                Sprite promoted = PromoteSprite(original, "SceneBg/" + e.slot);
                if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferred)
                    && deferred.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.imageAssetPath = deferred;
                    n++;
                }
                if (promoted != null)
                {
                    string ap = AssetDatabase.GetAssetPath(promoted);
                    if (!string.IsNullOrEmpty(ap)
                        && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        e.imageAssetPath = ap;
                        n++;
                    }
                    if (swapLiveRefs || e.imageSprite == null)
                        e.imageSprite = promoted;
                }
                if (string.IsNullOrEmpty(e.imageAssetPath) && e.imageSprite != null)
                {
                    string ap = AssetDatabase.GetAssetPath(e.imageSprite);
                    if (!string.IsNullOrEmpty(ap)) e.imageAssetPath = ap;
                }
            }
            // tip: fix-architect-pool-load-list — SoftPromote videos into Resources too
            // (layouts/videos were not reaching scene slots after exit / player build).
            if (e.videoClip != null)
            {
                VideoClip originalVid = e.videoClip;
                VideoClip promotedVid = PromoteVideoClip(originalVid, "SceneBg/" + e.slot);
                if (TryTakeDeferredPromotePath(DeferredPromoteId(originalVid), out string deferredVid)
                    && deferredVid.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    e.videoAssetPath = deferredVid;
                    n++;
                }
                if (promotedVid != null)
                {
                    string vp = AssetDatabase.GetAssetPath(promotedVid);
                    if (!string.IsNullOrEmpty(vp)
                        && vp.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        e.videoAssetPath = vp;
                        n++;
                    }
                    if (swapLiveRefs || e.videoClip == null)
                        e.videoClip = promotedVid;
                }
                if (string.IsNullOrEmpty(e.videoAssetPath) && e.videoClip != null)
                {
                    string vp = AssetDatabase.GetAssetPath(e.videoClip);
                    if (!string.IsNullOrEmpty(vp)) e.videoAssetPath = vp;
                }
            }
        }
        EditorUtility.SetDirty(p);
        return n;
    }

    /// <summary>
    /// Copy mp4 VideoClip into Resources/ArchitectArt when not already under Resources.
    /// Soft-fail — never clears the source assignment.
    /// </summary>
    public static VideoClip PromoteVideoClip(VideoClip clip, string logicalSubPath)
    {
        if (clip == null) return null;
        string src = AssetDatabase.GetAssetPath(clip);
        if (string.IsNullOrEmpty(src)) return clip;
        string norm = src.Replace('\\', '/');
        if (norm.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
            return clip;
        // tip: tab6-battle-combat-legend — mid-Play: never Import. ExitingEditMode: filesystem SoftPromote.
        if (EditorApplication.isPlaying)
            return clip;

        try
        {
            string dest = ComputePromoteDestPath(norm, logicalSubPath, "_video", ".mp4");
            if (string.IsNullOrEmpty(dest)) return clip;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                // ExitingEditMode SoftPromote: File.Copy without ImportAsset (keeps Play Mode).
                if (!FilesystemCopyIfMissing(norm, dest)) return clip;
                RememberDeferredPromotePath(DeferredPromoteId(clip), dest);
                EnqueueDeferredImport(dest);
                return clip;
            }

            if (!File.Exists(DestFull(dest)))
            {
                if (!AssetDatabase.CopyAsset(norm, dest))
                {
                    Debug.LogWarning("[DemonKnight] PromoteVideoClip CopyAsset soft-fail: " + norm + " → " + dest);
                    return clip;
                }
            }

            AssetDatabase.ImportAsset(dest);
            var copy = AssetDatabase.LoadAssetAtPath<VideoClip>(dest);
            return copy != null ? copy : clip;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] PromoteVideoClip soft-fail: " + ex.Message);
            return clip;
        }
    }

    static int PromoteSlots(List<SlotTransformConfig> slots, string sub, bool swapLiveRefs = false)
    {
        if (slots == null) return 0;
        int n = 0;
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            if (s == null || s.previewOrOverrideSprite == null) continue;
            Sprite original = s.previewOrOverrideSprite;
            Sprite promoted = PromoteSprite(original, sub + "/Seat" + i);
            if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferred)
                && deferred.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                s.previewAssetPath = deferred;
                n++;
            }
            if (promoted != null)
            {
                string ap = AssetDatabase.GetAssetPath(promoted);
                if (!string.IsNullOrEmpty(ap)
                    && ap.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    s.previewAssetPath = ap;
                    n++;
                }
                if (swapLiveRefs || s.previewOrOverrideSprite == null)
                    s.previewOrOverrideSprite = promoted;
            }
            if (string.IsNullOrEmpty(s.previewAssetPath) && s.previewOrOverrideSprite != null)
            {
                string ap = AssetDatabase.GetAssetPath(s.previewOrOverrideSprite);
                if (!string.IsNullOrEmpty(ap)) s.previewAssetPath = ap;
            }
        }
        return n;
    }

    static int PromoteList(List<Sprite> sprites, List<string> paths, string sub, bool swapLiveRefs = false)
    {
        if (sprites == null) return 0;
        paths ??= new List<string>();
        while (paths.Count < sprites.Count) paths.Add("");
        int n = 0;
        for (int i = 0; i < sprites.Count; i++)
        {
            if (sprites[i] == null) continue;
            Sprite original = sprites[i];
            Sprite promoted = PromoteSprite(original, sub + "/" + i);
            // tip: fix-architect-pool-load-list — write Resources path backup always, but
            // keep the live ObjectField sprite when it is still valid (SoftPromote used to swap
            // to a mid-import Missing Sprite → picks stuck briefly then vanished).
            // Build prepare passes swapLiveRefs:true so player builds bind Resources copies.
            // tip: tab6-battle-combat-legend — ExitingEditMode deferred SoftPromote still writes Resources path.
            if (TryTakeDeferredPromotePath(DeferredPromoteId(original), out string deferredPath)
                && !string.IsNullOrEmpty(deferredPath)
                && deferredPath.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                paths[i] = deferredPath;
                n++;
            }
            if (promoted != null)
            {
                string promotedPath = AssetDatabase.GetAssetPath(promoted);
                if (!string.IsNullOrEmpty(promotedPath)
                    && promotedPath.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    paths[i] = promotedPath;
                    n++;
                }
                if (swapLiveRefs || sprites[i] == null)
                    sprites[i] = promoted;
            }
            if (string.IsNullOrEmpty(paths[i]))
            {
                string ap = AssetDatabase.GetAssetPath(sprites[i] != null ? sprites[i] : original);
                if (!string.IsNullOrEmpty(ap)) paths[i] = ap;
            }
        }
        return n;
    }

    // ===== tip: tab6-battle-combat-legend — SoftPromote Persist lands into Play =====
    // ExitingEditMode sets isPlayingOrWillChangePlaymode=true; ImportAsset/CopyAsset there exits Play.
    // Filesystem SoftPromote still copies into Resources/ArchitectArt + writes path backups so Play
    // rematerialize / player builds see Architect edits. ImportAsset flushes on EnteredEditMode.
    static readonly List<string> DeferredSoftPromoteImports = new List<string>();
#if UNITY_6000_5_OR_NEWER
    // Unity 6.5 marks GetInstanceID obsolete-as-error (CS0619). Keep the deferred SoftPromote map on EntityId.
    static readonly Dictionary<EntityId, string> DeferredPromotePathByInstance = new Dictionary<EntityId, string>();
#else
    static readonly Dictionary<int, string> DeferredPromotePathByInstance = new Dictionary<int, string>();
#endif

    static void EnqueueDeferredImport(string dest)
    {
        if (string.IsNullOrEmpty(dest)) return;
        if (!DeferredSoftPromoteImports.Contains(dest))
            DeferredSoftPromoteImports.Add(dest);
    }

#if UNITY_6000_5_OR_NEWER
    static EntityId DeferredPromoteId(UnityEngine.Object obj)
    {
        return obj != null ? obj.GetEntityId() : EntityId.None;
    }

    static void RememberDeferredPromotePath(EntityId instanceId, string dest)
    {
        if (!instanceId.IsValid() || string.IsNullOrEmpty(dest)) return;
        DeferredPromotePathByInstance[instanceId] = dest;
    }

    static bool TryTakeDeferredPromotePath(EntityId instanceId, out string dest)
    {
        dest = null;
        if (!instanceId.IsValid()) return false;
        if (!DeferredPromotePathByInstance.TryGetValue(instanceId, out dest)) return false;
        DeferredPromotePathByInstance.Remove(instanceId);
        return !string.IsNullOrEmpty(dest);
    }
#else
    static int DeferredPromoteId(UnityEngine.Object obj)
    {
        return obj != null ? obj.GetInstanceID() : 0;
    }

    static void RememberDeferredPromotePath(int instanceId, string dest)
    {
        if (instanceId == 0 || string.IsNullOrEmpty(dest)) return;
        DeferredPromotePathByInstance[instanceId] = dest;
    }

    static bool TryTakeDeferredPromotePath(int instanceId, out string dest)
    {
        dest = null;
        if (instanceId == 0) return false;
        if (!DeferredPromotePathByInstance.TryGetValue(instanceId, out dest)) return false;
        DeferredPromotePathByInstance.Remove(instanceId);
        return !string.IsNullOrEmpty(dest);
    }
#endif

    /// <summary>Import SoftPromote copies deferred across Play Mode entry. tip: tab6-battle-combat-legend</summary>
    public static int FlushDeferredSoftPromoteImports()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return 0;
        int n = 0;
        for (int i = 0; i < DeferredSoftPromoteImports.Count; i++)
        {
            string dest = DeferredSoftPromoteImports[i];
            if (string.IsNullOrEmpty(dest) || !File.Exists(DestFull(dest))) continue;
            try
            {
                EnsureSpriteImporter(dest, null);
                AssetDatabase.ImportAsset(dest, ImportAssetOptions.ForceUpdate);
                n++;
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Deferred SoftPromote Import soft-fail: " + dest + " — " + ex.Message);
            }
        }
        DeferredSoftPromoteImports.Clear();
        DeferredPromotePathByInstance.Clear();
        if (n > 0)
        {
            AssetDatabase.SaveAssets();
            Debug.Log("[DemonKnight] SoftPromote Persist flushed " + n + " deferred Resources import(s) (" + TipId + ").");
        }
        return n;
    }

    static string ComputePromoteDestPath(string srcNorm, string logicalSubPath, string nameSuffix, string defaultExt)
    {
        if (string.IsNullOrEmpty(srcNorm) || string.IsNullOrEmpty(logicalSubPath)) return null;
        string ext = Path.GetExtension(srcNorm);
        if (string.IsNullOrEmpty(ext)) ext = defaultExt;
        string safe = Sanitize(logicalSubPath) + (nameSuffix ?? "") + ext;
        string destFolder = ArchitectArtRoot + "/" + Path.GetDirectoryName(logicalSubPath)!.Replace('\\', '/');
        EnsureFolder(destFolder);
        string dest = destFolder + "/" + Path.GetFileName(safe);
        string guid = AssetDatabase.AssetPathToGUID(srcNorm);
        if (!string.IsNullOrEmpty(guid) && guid.Length >= 8)
        {
            string baseName = Path.GetFileNameWithoutExtension(safe);
            dest = destFolder + "/" + baseName + "_" + guid.Substring(0, 8) + ext;
        }
        return dest;
    }

    static bool FilesystemCopyIfMissing(string srcNorm, string dest)
    {
        try
        {
            string fullDest = DestFull(dest);
            if (File.Exists(fullDest)) return true;
            string fullSrc = DestFull(srcNorm);
            if (!File.Exists(fullSrc)) return false;
            string parent = Path.GetDirectoryName(fullDest);
            if (!string.IsNullOrEmpty(parent) && !Directory.Exists(parent))
                Directory.CreateDirectory(parent);
            File.Copy(fullSrc, fullDest, overwrite: false);
            return File.Exists(fullDest);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SoftPromote filesystem copy soft-fail: " + ex.Message);
            return false;
        }
    }

    /// <summary>
    /// Copy sprite texture into Resources/ArchitectArt if it is not already under Resources.
    /// Returns the Resources sprite (or original when already in Resources / copy fails).
    /// Soft-fail — never clears the source assignment.
    /// tip: tab6-battle-combat-legend — ExitingEditMode still SoftPromotes via filesystem + path backups.
    /// </summary>
    public static Sprite PromoteSprite(Sprite sp, string logicalSubPath)
    {
        if (sp == null) return null;
        string src = AssetDatabase.GetAssetPath(sp);
        if (string.IsNullOrEmpty(src)) return sp;
        string norm = src.Replace('\\', '/');
        if (norm.IndexOf("/Resources/", StringComparison.OrdinalIgnoreCase) >= 0)
            return sp; // already build-safe
        // tip: tab6-battle-combat-legend — mid-Play never Import; ExitingEditMode filesystem SoftPromote.
        if (EditorApplication.isPlaying)
            return sp;

        try
        {
            string dest = ComputePromoteDestPath(norm, logicalSubPath, "", ".png");
            if (string.IsNullOrEmpty(dest)) return sp;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                if (!FilesystemCopyIfMissing(norm, dest)) return sp;
                RememberDeferredPromotePath(DeferredPromoteId(sp), dest);
                EnqueueDeferredImport(dest);
                return sp; // keep live ObjectField; path backup written by PromoteList
            }

            if (!File.Exists(DestFull(dest)))
            {
                if (!AssetDatabase.CopyAsset(norm, dest))
                {
                    Debug.LogWarning("[DemonKnight] PromoteSprite CopyAsset soft-fail: " + norm + " → " + dest);
                    return sp;
                }
            }

            // tip: fix-architect-pool-load-list — force Sprite importer so SoftPromote
            // ObjectField picks stick (CopyAsset alone left Texture without Sprite → Missing).
            EnsureSpriteImporter(dest, sp);
            AssetDatabase.ImportAsset(dest, ImportAssetOptions.ForceUpdate);
            var copy = AssetDatabase.LoadAssetAtPath<Sprite>(dest);
            if (copy == null)
            {
                var objs = AssetDatabase.LoadAllAssetsAtPath(dest);
                if (objs != null)
                {
                    for (int i = 0; i < objs.Length; i++)
                        if (objs[i] is Sprite s) { copy = s; break; }
                }
            }
            // Soft-fail: keep original assignment if promote Sprite load failed (never clear).
            return copy != null ? copy : sp;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] PromoteSprite soft-fail: " + ex.Message);
            return sp;
        }
    }

    static void EnsureSpriteImporter(string assetPath, Sprite sourceHint)
    {
        try
        {
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) return;
            bool dirty = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                dirty = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                dirty = true;
            }
            if (importer.mipmapEnabled)
            {
                importer.mipmapEnabled = false;
                dirty = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                dirty = true;
            }
            if (importer.filterMode != FilterMode.Point)
            {
                importer.filterMode = FilterMode.Point;
                dirty = true;
            }
            if (sourceHint != null)
            {
                var srcPath = AssetDatabase.GetAssetPath(sourceHint);
                var srcImp = AssetImporter.GetAtPath(srcPath) as TextureImporter;
                if (srcImp != null && Math.Abs(importer.spritePixelsPerUnit - srcImp.spritePixelsPerUnit) > 0.01f)
                {
                    importer.spritePixelsPerUnit = srcImp.spritePixelsPerUnit;
                    dirty = true;
                }
            }
            // Do NOT SaveAndReimport here — caller ImportAsset once. Avoids ObjectField flicker /
            // endless import loops during SoftPromote-on-every-change.
            if (dirty)
            {
                // TextureImporter settings apply on next ImportAsset(ForceUpdate).
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] EnsureSpriteImporter soft-fail: " + ex.Message);
        }
    }

    static void CopyReferencedTexturesToStreaming(
        StageLayoutProfile stage,
        SceneBackgroundProfile scene,
        ClassSpritePoolProfile body,
        LegendPewPortraitProfile face,
        BattleGoodEvilSpritePoolProfile battle,
        StringBuilder log)
    {
        var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        CollectPaths(body?.peasantAssetPaths, paths);
        CollectPaths(body?.warriorAssetPaths, paths);
        CollectPaths(body?.knightAssetPaths, paths);
        CollectPaths(face?.peasantFaceAssetPaths, paths);
        CollectPaths(face?.warriorFaceAssetPaths, paths);
        CollectPaths(face?.knightFaceAssetPaths, paths);
        if (face?.legendPortraits != null)
        {
            foreach (var e in face.legendPortraits)
                if (e != null && !string.IsNullOrEmpty(e.assetPath)) paths.Add(e.assetPath);
        }
        CollectPaths(battle?.peasantBattleAssetPaths, paths);
        CollectPaths(battle?.warriorBattleAssetPaths, paths);
        CollectPaths(battle?.knightBattleAssetPaths, paths);
        CollectPaths(battle?.priestBattleAssetPaths, paths);
        CollectPaths(battle?.demonImpBattleAssetPaths, paths);
        CollectPaths(battle?.hellhoundBattleAssetPaths, paths);
        CollectPaths(battle?.dreadLordBattleAssetPaths, paths);
        if (battle?.goodLegendSlots != null)
        {
            foreach (var e in battle.goodLegendSlots)
                if (e != null && !string.IsNullOrEmpty(e.assetPath)) paths.Add(e.assetPath);
        }
        if (battle?.evilBossSlots != null)
        {
            foreach (var e in battle.evilBossSlots)
                if (e != null && !string.IsNullOrEmpty(e.assetPath)) paths.Add(e.assetPath);
        }
        if (stage != null)
        {
            CollectSlotPaths(stage.churchPewSlots, paths);
            CollectSlotPaths(stage.playerBattleSlots, paths);
            CollectSlotPaths(stage.enemyBattleSlots, paths);
        }
        if (scene?.entries != null)
        {
            foreach (var e in scene.entries)
                if (e != null && !string.IsNullOrEmpty(e.imageAssetPath)) paths.Add(e.imageAssetPath);
        }

        int copied = 0;
        foreach (string ap in paths)
        {
            if (string.IsNullOrEmpty(ap)) continue;
            string full = DestFull(ap);
            if (!File.Exists(full)) continue;
            string ext = Path.GetExtension(full).ToLowerInvariant();
            if (ext != ".png" && ext != ".jpg" && ext != ".jpeg") continue;
            string dest = Path.Combine(DestFull(StreamingRel), Path.GetFileName(full));
            try
            {
                File.Copy(full, dest, overwrite: true);
                copied++;
            }
            catch (Exception ex)
            {
                log.AppendLine("Streaming copy soft-fail " + ap + ": " + ex.Message);
            }
        }
        log.AppendLine("StreamingAssets texture copies: " + copied);
    }

    static void CollectPaths(List<string> list, HashSet<string> into)
    {
        if (list == null) return;
        for (int i = 0; i < list.Count; i++)
            if (!string.IsNullOrEmpty(list[i])) into.Add(list[i]);
    }

    static void CollectSlotPaths(List<SlotTransformConfig> slots, HashSet<string> into)
    {
        if (slots == null) return;
        for (int i = 0; i < slots.Count; i++)
        {
            var s = slots[i];
            if (s == null) continue;
            if (!string.IsNullOrEmpty(s.previewAssetPath)) into.Add(s.previewAssetPath);
            else if (s.previewOrOverrideSprite != null)
            {
                string ap = AssetDatabase.GetAssetPath(s.previewOrOverrideSprite);
                if (!string.IsNullOrEmpty(ap))
                {
                    s.previewAssetPath = ap;
                    into.Add(ap);
                }
            }
        }
    }

    static void WriteManifest(
        StageLayoutProfile stage,
        SceneBackgroundProfile scene,
        ClassSpritePoolProfile body,
        LegendPewPortraitProfile face,
        BattleGoodEvilSpritePoolProfile battle,
        int promoted,
        StringBuilder log)
    {
        var sb = new StringBuilder();
        sb.AppendLine("DemonKnight Architect — player build include list");
        sb.AppendLine("tip=" + TipId);
        sb.AppendLine("generated=" + DateTime.UtcNow.ToString("o"));
        sb.AppendLine();
        sb.AppendLine("REQUIRED Resources profiles (Assets/Resources/):");
        sb.AppendLine("  StageLayoutProfile.asset");
        sb.AppendLine("  ClassSpritePoolProfile.asset");
        sb.AppendLine("  SceneBackgroundProfile.asset");
        sb.AppendLine("  LegendPewPortraitProfile.asset");
        sb.AppendLine("  BattleGoodEvilSpritePoolProfile.asset");
        sb.AppendLine();
        sb.AppendLine("REQUIRED promoted art:");
        sb.AppendLine("  Assets/Resources/ArchitectArt/** (Body + Face + Battle + Stage + SceneBg)");
        sb.AppendLine();
        sb.AppendLine("OPTIONAL fallback:");
        sb.AppendLine("  Assets/StreamingAssets/DemonKnightArchitect/*.(png|jpg)");
        sb.AppendLine();
        sb.AppendLine("Counts:");
        sb.AppendLine("  Body P/W/K = "
            + (body?.CountUsable(UnitType.Peasant) ?? 0) + "/"
            + (body?.CountUsable(UnitType.Warrior) ?? 0) + "/"
            + (body?.CountUsable(UnitType.Knight) ?? 0));
        sb.AppendLine("  Face P/W/K = "
            + (face?.CountUsablePewFaces(UnitType.Peasant) ?? 0) + "/"
            + (face?.CountUsablePewFaces(UnitType.Warrior) ?? 0) + "/"
            + (face?.CountUsablePewFaces(UnitType.Knight) ?? 0));
        sb.AppendLine("  Legend faces = " + (face?.CountAssignedLegendFaces() ?? 0));
        sb.AppendLine("  Battle good legends = " + (battle?.CountAssignedLegendBattles() ?? 0));
        sb.AppendLine("  Battle bosses = " + (battle?.CountAssignedBossBattles() ?? 0));
        sb.AppendLine("  Battle P/Priest/Imp = "
            + (battle?.CountUsablePool(UnitType.Peasant) ?? 0) + "/"
            + (battle?.CountUsablePool(UnitType.Priest) ?? 0) + "/"
            + (battle?.CountUsablePool(UnitType.DemonImp) ?? 0));
        sb.AppendLine("  Promoted this pass ≈ " + promoted);
        sb.AppendLine();
        sb.AppendLine("Body = Tab 4 Class Sprites (full pew avatar → bodySprite).");
        sb.AppendLine("Face = Tab 5 Legend/Pew Portraits (FacePortrait + optional Head overlay).");
        sb.AppendLine("Battle = Tab 6 Good/Evil pools (UnitVisualActor Autobattle sprites).");
        sb.AppendLine("Keep Tab 4 BODY / Tab 5 FACE / Tab 6 BATTLE separate (soft-fail cross-assign).");
        sb.AppendLine("Runtime Load rematerializes from path backups — no Editor wipe in player.");

        string full = DestFull(ManifestRel);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        File.WriteAllText(full, sb.ToString());
        log.AppendLine("Wrote " + ManifestRel);
    }

    static void EnsureFolder(string assetPath)
    {
        assetPath = assetPath.Replace('\\', '/').TrimEnd('/');
        if (AssetDatabase.IsValidFolder(assetPath)) return;
        string[] parts = assetPath.Split('/');
        string cur = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = cur + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(cur, parts[i]);
            cur = next;
        }
    }

    static string Sanitize(string logical)
    {
        if (string.IsNullOrEmpty(logical)) return "sprite";
        var sb = new StringBuilder(logical.Length);
        foreach (char c in logical)
        {
            if (char.IsLetterOrDigit(c) || c == '_' || c == '-' || c == '/') sb.Append(c);
            else sb.Append('_');
        }
        return sb.ToString().Trim('/');
    }

    static string DestFull(string assetPath)
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        return Path.Combine(root, assetPath.Replace('/', Path.DirectorySeparatorChar));
    }

}
#endif
