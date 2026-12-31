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
// tip: architect-ui-playmode-apply — Safe Mode restore lands SomersetRunes, PerkDraftManager, BattleBossDialogUI, ChurchStage, Relic, Sin, Pact, and ChurchPewLayout; SoftPromote Persist untouched.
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
// tip: unity-slow-open — SafeMode OnLoad skips a healthy later package; Refresh only after a real write; SoftPromote Persist untouched.
// tip: fix-gameloop-exception-cs0246 — GameLoop CS0246 System.Exception; TipLadder ForceOverwrite GameLoop; SoftPromote Persist untouched.
// tip: fix-church-backdrop-seats — SafeMode companion TipId bump; SoftPromote Persist untouched.
// tip: safe-mode-arthurian-menu-restore — asmdef-isolated Arthurian menu HardWrite + CS0260 escape.
// Compiles WITHOUT Assembly-CSharp / Assembly-CSharp-Editor siblings (no TipEscape/Sync type refs).
// Drop THIS folder (or overwrite this one .cs) outside Unity → OnLoad HardWrites FULL Editor tip set
// so Arthurian menus return even while Assembly-CSharp-Editor is Safe Mode / broken.
// SoftPromote Persist tip strings untouched.
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Safe Mode / broken Assembly-CSharp-Editor escape:
/// 1) HardWrite FULL Editor tip hosts from raw tip/main (Arthurian menus).
/// 2) CS0260 Character* / GDT partial offline fix.
/// Runs from DemonKnight.SafeModeEscape asmdef (references: none → no sibling Editor compile coupling).
/// SoftPromote Persist tip strings untouched.
/// </summary>
[InitializeOnLoad]
public static class DemonKnightSafeModeCs0260Escape
{
    public const string TipId = "fix-gameloop-exception-cs0246";
    /// <summary>Current Force Sync package. Disk health must not require the stale TipId above.</summary>
    public const string PackageTipId = "battle-flip-removal";
    // tip: fix-church-backdrop-seats — TipId + HardWrite Editor tip set; SoftPromote Persist untouched.
    // tip: safe-mode-arthurian-menu-restore — FULL Editor tip HardWrite from SafeMode asmdef; SoftPromote Persist untouched.
    // tip: safe-mode-cs0260-escape — prior Character* / GDT CS0260-only escape; SoftPromote Persist untouched.
    // tip: fix-tipescape-chardbpath-cs0128 — TipEscape charDbUnderCharsPath companion; SoftPromote Persist untouched.
    // tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
    // tip: unity-slow-open — OnLoad restore is for missing/truncated hosts, never a later package Id.

    const string Repo = "airizarry9938/DemonKnight";
    const string RawBase = "https://raw.githubusercontent.com/" + Repo + "/";
    /// <summary>Updated to this tip feature SHA after ship pin; raw@main still preferred first.</summary>
    public const string HardTipSha = "09d58dbc6ad3ea5785ceff4e328109a59a878a61";
    const int DownloadTimeoutMs = 20000;

    const string SessionGate = "DemonKnight.SafeModeArthurianRestore.Done." + PackageTipId;
    const string PrefsOkKey = "DemonKnight.SafeModeArthurianRestore.LastOk." + PackageTipId;

    /// <summary>
    /// FULL Editor tip set TipEscape/Sync TipLadder HardWrites must pair.
    /// SoftPromote Persist untouched. Order: MenuLess/PackageVersion/Sync early, TipEscape last of core.
    /// </summary>
    public static readonly string[] EditorTipHostPaths =
    {
        // Self first — future tips can self-heal this asmdef escape.
        "Assets/Editor/SafeModeCs0260Escape/DemonKnightSafeModeCs0260Escape.cs",
        "Assets/Editor/SafeModeCs0260Escape/DemonKnight.SafeModeEscape.asmdef",
        "Assets/Editor/DemonKnightMenuLessBootstrap.cs",
        "Assets/Editor/DemonKnightPackageVersion.cs",
        "Assets/Editor/ArthurianSyncFromGitHub.cs",
        "Assets/Editor/ArthurianMenuBootstrap.cs",
        "Assets/Editor/ArthurianFixMissingScripts.cs",
        "Assets/Editor/ArthurianStageLayoutProfileEnsure.cs",
        "Assets/Editor/ArthurianArchitectBuildPersist.cs",
        "Assets/Editor/ArthurianArtArchitectWindow.cs",
        "Assets/Editor/DemonKnightAutoRepairGate.cs",
        "Assets/Editor/ArthurianAlignCrowdPews.cs",
        "Assets/Editor/ArthurianFixMisplacedScripts.cs",
        "Assets/Editor/ArthurianRepairChurchStage.cs",
        "Assets/Editor/ArthurianSceneBuilder.cs",
        "Assets/Editor/SomersetAssetStudioWindow.cs",
        "Assets/Editor/ArthurianModularSpriteSheetImporterWindow.cs",
        "Assets/Editor/ArthurianBattleSpriteSheetSlicerWindow.cs",
        "Assets/Editor/ArthurianCharacterDatabaseEditor.cs",
        "Assets/Editor/ArthurianCharacterCatalogSeeder.cs",
        // TipEscape LAST of menu-critical trio with Ensure+FixMissing already landed.
        "Assets/Editor/DemonKnightTipEscape.cs",
    };

    /// <summary>
    /// tip: profile-compile-errors — Safe Mode writes profile type files whose callers already landed.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static readonly string[] RuntimeCompileTypePaths =
    {
        "Assets/Scripts/Data/GameDataTypes.cs",
        "Assets/Scripts/Persistence/PlayerProfileStore.cs",
        "Assets/Scripts/Persistence/ConquestWarbandExport.cs",
        "Assets/Scripts/Systems/StoryModeRuntime.cs",
        "Assets/Scripts/Systems/HardcoreRunDirector.cs",
        "Assets/Scripts/UI/PlayerProfileBankUI.cs",
        "Assets/Scripts/Systems/WarbandGrade.cs",
        "Assets/Scripts/UI/WarbandGalleryUI.cs",
        "Assets/Scripts/Systems/RelicManager.cs",
        "Assets/Scripts/UI/SomersetChurchUI.cs",
        "Assets/Scripts/Systems/GameLoopManager.cs",
        "Assets/Scripts/UI/MainMenuUI.cs",
    };

    static DemonKnightSafeModeCs0260Escape()
    {
        EditorApplication.delayCall += RunOnce;
    }

    [MenuItem("DemonKnight Safe Mode/Restore Arthurian Menus (FULL Editor tip)", false, 0)]
    public static void MenuRestoreArthurian()
    {
        SessionState.EraseBool(SessionGate);
        string report = HardWriteEditorTipHosts(force: true);
        report += HardWriteRuntimeCompileTypes(out int typeWrote);
        report += "\nRuntime compile types wrote=" + typeWrote;
        int n = EscapeCs0260Now(force: true);
        report += "\nCS0260Escape touched=" + n;
        EditorUtility.DisplayDialog(
            "Safe Mode → Arthurian Restore",
            report + "\n\nWait for compile spinner / exit Safe Mode.\n"
            + "Arthurian menu should return (no TipEscape compile required for THIS menu).\n"
            + "Then: Arthurian → Force Delete+Sync ALL Scripts once.\n"
            + "Diagnose tip: " + PackageTipId,
            "OK");
        AssetDatabase.Refresh();
    }

    [MenuItem("DemonKnight Safe Mode/Escape CS0260 (Character* / GDT)", false, 1)]
    public static void MenuEscapeCs0260()
    {
        SessionState.EraseBool(SessionGate);
        int n = EscapeCs0260Now(force: true);
        EditorUtility.DisplayDialog(
            "Safe Mode CS0260 Escape",
            n > 0
                ? ("Wrote " + n + " file(s). Wait for compile / exit Safe Mode, then Arthurian → Force Delete+Sync.\nDiagnose tip: " + PackageTipId)
                : ("No writes needed (GDT already partial Character* / named stubs safe).\nDiagnose tip: " + PackageTipId),
            "OK");
        if (n > 0)
            AssetDatabase.Refresh();
    }

    static void RunOnce()
    {
        if (SessionState.GetBool(SessionGate, false)) return;
        SessionState.SetBool(SessionGate, true);
        try
        {
            bool needMenus = NeedsArthurianEditorRestore();
            bool needCs0260 = NeedsCs0260Escape();
            bool needTypes = NeedsRuntimeCompileTypes();
            if (!needMenus && !needCs0260 && !needTypes)
            {
                Debug.Log("[DemonKnight] SafeModeArthurianRestore OnLoad skip — disk OK tip " + PackageTipId);
                return;
            }

            var log = new StringBuilder();
            int wrote = 0;
            if (needMenus)
                log.AppendLine(HardWriteEditorTipHosts(force: false, out wrote));
            int typeWrote = 0;
            if (needTypes)
                log.AppendLine(HardWriteRuntimeCompileTypes(out typeWrote));
            int csTouched = 0;
            if (needCs0260)
            {
                csTouched = EscapeCs0260Now(force: true);
                log.AppendLine("CS0260Escape touched=" + csTouched);
            }

            Debug.LogWarning(
                "[DemonKnight] SafeModeArthurianRestore OnLoad:\n" + log
                + "\nExit Safe Mode → Arthurian menus should return. Diagnose: " + PackageTipId);
            // tip: unity-slow-open — Refresh only after a real disk write. A later package Id is not a restore.
            if (wrote > 0 || csTouched > 0 || typeWrote > 0)
                AssetDatabase.Refresh();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SafeModeArthurianRestore: " + ex.Message);
        }
    }

    /// <summary>
    /// Disk heuristics — no TipEscape/Sync type deps. SoftPromote Persist untouched.
    /// </summary>
    public static bool NeedsArthurianEditorRestore()
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        string tipEsc = Path.Combine(root, "Assets", "Editor", "DemonKnightTipEscape.cs");
        string sync = Path.Combine(root, "Assets", "Editor", "ArthurianSyncFromGitHub.cs");
        string menuLess = Path.Combine(root, "Assets", "Editor", "DemonKnightMenuLessBootstrap.cs");
        string pv = Path.Combine(root, "Assets", "Editor", "DemonKnightPackageVersion.cs");
        string ensure = Path.Combine(root, "Assets", "Editor", "ArthurianStageLayoutProfileEnsure.cs");
        string fixMissing = Path.Combine(root, "Assets", "Editor", "ArthurianFixMissingScripts.cs");
        string menuBoot = Path.Combine(root, "Assets", "Editor", "ArthurianMenuBootstrap.cs");
        string self = Path.Combine(root, "Assets", "Editor", "SafeModeCs0260Escape", "DemonKnightSafeModeCs0260Escape.cs");
        string arch = Path.Combine(root, "Assets", "Editor", "ArthurianArtArchitectWindow.cs");

        if (!File.Exists(tipEsc) || !File.Exists(sync) || !File.Exists(menuLess) || !File.Exists(pv)
            || !File.Exists(ensure) || !File.Exists(fixMissing) || !File.Exists(menuBoot) || !File.Exists(self)
            || !File.Exists(arch))
            return true;
        if (!StoryModeTabLivesOnArchitectWindow(File.ReadAllText(arch)))
            return true;
        if (NeedsRuntimeCompileTypes())
            return true;

        string tipBody = File.ReadAllText(tipEsc);
        string syncBody = File.ReadAllText(sync);
        string mlBody = File.ReadAllText(menuLess);
        string pvBody = File.ReadAllText(pv);
        string selfBody = File.ReadAllText(self);

        if (selfBody.IndexOf("safe-mode-arthurian-menu-restore", StringComparison.Ordinal) < 0
            || selfBody.IndexOf("HardWriteEditorTipHosts", StringComparison.Ordinal) < 0
            || selfBody.IndexOf(PackageTipId, StringComparison.Ordinal) < 0)
            return true;

        if (tipBody.Length < 20000
            || tipBody.IndexOf("EscapeNow", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("charDbUnderCharsPath", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("HardWriteMenuRecoveryCoreFromMainLocal", StringComparison.Ordinal) < 0)
            return true;

        if (syncBody.Length < 200000
            || syncBody.IndexOf("MenuLessBootstrapSyntaxOk", StringComparison.Ordinal) < 0
            || syncBody.IndexOf("ForceDeleteSyncAll", StringComparison.Ordinal) < 0
            || syncBody.IndexOf("SealGdtCharacterPartialsAfterSync", StringComparison.Ordinal) < 0)
            return true;

        if (mlBody.Length < 500
            || mlBody.IndexOf("HardWriteFullScriptsAndEditorTreeFromMain", StringComparison.Ordinal) < 0
            || !MenuLessSyntaxOk(mlBody))
            return true;

        // tip: unity-slow-open — any assigned package Id is enough. The stale TipId is not the live package.
        if (!HasAssignedPackageId(pvBody))
            return true;

        return false;
    }

    static bool HasAssignedPackageId(string pvBody)
    {
        const string needle = "public const string Id = \"";
        if (string.IsNullOrEmpty(pvBody)) return false;
        int i = pvBody.IndexOf(needle, StringComparison.Ordinal);
        if (i < 0) return false;
        int start = i + needle.Length;
        int end = pvBody.IndexOf('"', start);
        return end > start;
    }

    public static bool NeedsRuntimeCompileTypes()
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        foreach (string rel in RuntimeCompileTypePaths)
        {
            string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
            if (!File.Exists(dest) || new FileInfo(dest).Length < 80)
                return true;
        }
        string gdt = Path.Combine(root, "Assets", "Scripts", "Data", "GameDataTypes.cs");
        if (!File.Exists(gdt)
            || File.ReadAllText(gdt).IndexOf("partial class PlayerProfileStore", StringComparison.Ordinal) < 0
            || File.ReadAllText(gdt).IndexOf("partial class WarbandGalleryUI", StringComparison.Ordinal) < 0
            || File.ReadAllText(gdt).IndexOf("TryCreateNamedProfile", StringComparison.Ordinal) < 0
            || File.ReadAllText(gdt).IndexOf("partial class PlayerProfileSelectUI", StringComparison.Ordinal) < 0)
            return true;
        string relic = Path.Combine(root, "Assets", "Scripts", "Systems", "RelicManager.cs");
        if (File.Exists(relic) && File.ReadAllText(relic).IndexOf("ownedRelics ??=", StringComparison.Ordinal) >= 0)
            return true;
        string church = Path.Combine(root, "Assets", "Scripts", "UI", "SomersetChurchUI.cs");
        if (File.Exists(church) && File.ReadAllText(church).IndexOf("legacyExtrasScroll", StringComparison.Ordinal) < 0)
            return true;
        return false;
    }

    public static string HardWriteRuntimeCompileTypes(out int wrote)
    {
        wrote = 0;
        var log = new StringBuilder();
        log.AppendLine("SafeMode runtime compile types → " + PackageTipId);
        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tip = TryResolveTipSha() ?? "main";
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        foreach (string rel in RuntimeCompileTypePaths)
        {
            try
            {
                string body = DownloadRaw(rel, tip);
                if (string.IsNullOrEmpty(body) || LooksTiny404(body))
                    throw new Exception("empty/404");
                if (rel.EndsWith("GameDataTypes.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("partial class PlayerProfileStore", StringComparison.Ordinal) < 0
                        || body.IndexOf("SettleRunGold", StringComparison.Ordinal) < 0
                        || body.IndexOf("partial class WarbandGalleryUI", StringComparison.Ordinal) < 0
                        || body.IndexOf("areliverivals-compile", StringComparison.Ordinal) < 0
                        || body.IndexOf("AreLiveRivals", StringComparison.Ordinal) < 0
                        || body.IndexOf("TryCreateNamedProfile", StringComparison.Ordinal) < 0
                        || body.IndexOf("partial class PlayerProfileSelectUI", StringComparison.Ordinal) < 0))
                    throw new Exception("GameDataTypes missing profile type embeds, AreLiveRivals, or named-profile create/load");
                if (rel.EndsWith("PlayerProfileStore.cs", StringComparison.OrdinalIgnoreCase)
                    && body.IndexOf("partial class PlayerProfileStore", StringComparison.Ordinal) < 0)
                    throw new Exception("PlayerProfileStore missing thin partial");
                if (rel.EndsWith("RelicManager.cs", StringComparison.OrdinalIgnoreCase)
                    && body.IndexOf("ownedRelics ??=", StringComparison.Ordinal) >= 0)
                    throw new Exception("RelicManager still assigns readonly ownedRelics");
                if (rel.EndsWith("SomersetChurchUI.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("legacyExtrasScroll", StringComparison.Ordinal) < 0
                        || body.IndexOf("\"Legends\"", StringComparison.Ordinal) < 0
                        || body.IndexOf("OpenWarbandUnitInfo", StringComparison.Ordinal) < 0
                        || body.IndexOf("WarbandInfoButton", StringComparison.Ordinal) < 0))
                    throw new Exception("SomersetChurchUI missing extrasScroll CS0136 rename, Legends HUD, or warband Info");
                if (rel.EndsWith("GameLoopManager.cs", StringComparison.OrdinalIgnoreCase)
                    && (body.IndexOf("unlockedDraftCap", StringComparison.Ordinal) < 0
                        || body.IndexOf("TryBlockPausedTownAction", StringComparison.Ordinal) < 0))
                    throw new Exception("GameLoopManager missing draft-cap callers");
                string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                string dir = Path.GetDirectoryName(dest);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(dest, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                wrote++;
                log.AppendLine("WROTE " + rel + " (" + body.Length + " B)");
            }
            catch (Exception ex)
            {
                log.AppendLine("FAIL  " + rel + ": " + ex.Message);
            }
        }
        return log.ToString();
    }

    public static bool NeedsCs0260Escape()
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        string gdtPath = Path.Combine(root, "Assets", "Scripts", "Data", "GameDataTypes.cs");
        string namedDb = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDatabase.cs");
        string namedDef = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDefinition.cs");
        bool gdtPartial = GdtHasPartials(gdtPath);
        bool namedRisk = DeclaresType(namedDb, "CharacterDatabase") || DeclaresType(namedDef, "CharacterDefinition");
        if (!gdtPartial && namedRisk) return true;
        if (File.Exists(gdtPath) && !gdtPartial) return true;
        return false;
    }

    /// <summary>
    /// HardWrite FULL Editor tip hosts from tip/main. Zero TipEscape/Sync type deps.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static string HardWriteEditorTipHosts(bool force)
    {
        return HardWriteEditorTipHosts(force, out _);
    }

    public static string HardWriteEditorTipHosts(bool force, out int wrote)
    {
        wrote = 0;
        var log = new StringBuilder();
        log.AppendLine("SafeMode Arthurian Editor tip HardWrite → " + PackageTipId);
        if (!force && !NeedsArthurianEditorRestore())
        {
            log.AppendLine("Already recovered — skip.");
            return log.ToString();
        }

        ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        string tip = TryResolveTipSha() ?? "main";
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        int ok = 0;
        wrote = 0;

        try
        {
            EditorUtility.DisplayProgressBar("DemonKnight Safe Mode", "HardWrite FULL Editor tip…", 0f);
            for (int i = 0; i < EditorTipHostPaths.Length; i++)
            {
                string rel = EditorTipHostPaths[i];
                EditorUtility.DisplayProgressBar(
                    "DemonKnight Safe Mode", rel, (float)i / Math.Max(1, EditorTipHostPaths.Length));
                try
                {
                    string body = DownloadRaw(rel, tip);
                    if (string.IsNullOrEmpty(body) || LooksTiny404(body))
                        throw new Exception("empty/404");
                    if (!EditorBodyOk(rel, body, out string why))
                        throw new Exception(why);

                    string dest = Path.Combine(root, rel.Replace('/', Path.DirectorySeparatorChar));
                    string dir = Path.GetDirectoryName(dest);
                    if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

                    bool changed = true;
                    if (File.Exists(dest))
                    {
                        string cur = File.ReadAllText(dest);
                        if (string.Equals(Normalize(cur), Normalize(body), StringComparison.Ordinal))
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
                    Debug.LogError("[DemonKnight] SafeMode Editor HardWrite FAIL " + rel + ": " + ex.Message);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        if (wrote > 0)
            EditorPrefs.SetString(PrefsOkKey, tip + "|" + DateTime.UtcNow.ToString("o"));

        log.AppendLine("ok=" + ok + "/" + EditorTipHostPaths.Length + " wrote=" + wrote + " tipSha=" + tip);
        return log.ToString();
    }

    /// <summary>
    /// Prior CS0260 escape (kept). SoftPromote Persist untouched.
    /// </summary>
    public static int EscapeCs0260Now(bool force)
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        int touched = 0;
        string gdtPath = Path.Combine(root, "Assets", "Scripts", "Data", "GameDataTypes.cs");
        string namedDb = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDatabase.cs");
        string namedDef = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDefinition.cs");

        bool gdtPartial = GdtHasPartials(gdtPath);
        bool namedRisk = DeclaresType(namedDb, "CharacterDatabase") || DeclaresType(namedDef, "CharacterDefinition");

        if (!gdtPartial && namedRisk)
        {
            if (WriteEmptyStub(namedDb, "CharacterDatabase")) touched++;
            if (WriteEmptyStub(namedDef, "CharacterDefinition")) touched++;
            Debug.LogWarning("[DemonKnight] SafeModeCs0260Escape stripped named Character* class decls (CS0260)");
        }
        else if (force && namedRisk && !gdtPartial)
        {
            if (WriteEmptyStub(namedDb, "CharacterDatabase")) touched++;
            if (WriteEmptyStub(namedDef, "CharacterDefinition")) touched++;
        }

        if (File.Exists(gdtPath) && !GdtHasPartials(gdtPath))
        {
            if (InjectGdtPartials(gdtPath)) touched++;
        }

        gdtPartial = GdtHasPartials(gdtPath);
        if (gdtPartial)
        {
            if (WriteThinPartial(namedDb, "CharacterDatabase")) touched++;
            if (WriteThinPartial(namedDef, "CharacterDefinition")) touched++;
        }

        return touched;
    }

    // ===== retained EscapeNow alias for prior menu/docs =====
    public static int EscapeNow(bool force) => EscapeCs0260Now(force);

    static bool EditorBodyOk(string rel, string body, out string why)
    {
        why = null;
        if (rel.EndsWith("DemonKnightTipEscape.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.Length < 20000
                || body.IndexOf("EscapeNow", StringComparison.Ordinal) < 0
                || body.IndexOf("charDbUnderCharsPath", StringComparison.Ordinal) < 0
                || body.IndexOf("HardWriteMenuRecoveryCoreFromMainLocal", StringComparison.Ordinal) < 0)
            {
                why = "TipEscape missing EscapeNow/charDbUnderCharsPath/MenuRecovery";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("ArthurianSyncFromGitHub.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.Length < 200000
                || body.IndexOf("MenuLessBootstrapSyntaxOk", StringComparison.Ordinal) < 0
                || body.IndexOf("ForceDeleteSyncAll", StringComparison.Ordinal) < 0
                || body.IndexOf("SealGdtCharacterPartialsAfterSync", StringComparison.Ordinal) < 0)
            {
                why = "Sync not FULL (~220KB + MenuLessBootstrapSyntaxOk/Seal)";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightMenuLessBootstrap.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (!MenuLessSyntaxOk(body)
                || body.IndexOf("HardWriteFullScriptsAndEditorTreeFromMain", StringComparison.Ordinal) < 0)
            {
                why = "MenuLess mangled / missing FullScripts HardWrite";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightPackageVersion.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (!HasAssignedPackageId(body))
            {
                why = "PackageVersion missing Id";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("DemonKnightSafeModeCs0260Escape.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("HardWriteEditorTipHosts", StringComparison.Ordinal) < 0
                || body.IndexOf(PackageTipId, StringComparison.Ordinal) < 0)
            {
                why = "SafeMode escape missing HardWriteEditorTipHosts / tip id";
                return false;
            }
            return true;
        }
        if (rel.EndsWith(".asmdef", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("DemonKnight.SafeModeEscape", StringComparison.Ordinal) < 0)
            {
                why = "asmdef missing DemonKnight.SafeModeEscape name";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("ArthurianArtArchitectWindow.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("11 · Story Mode", StringComparison.Ordinal) < 0
                || !StoryModeTabLivesOnArchitectWindow(body))
            {
                why = "Architect missing Story Mode tab method on the window class";
                return false;
            }
            return true;
        }
        // Other Editor hosts: non-empty non-404 is enough (paired TipLadder set).
        if (body.Length < 40)
        {
            why = "too short";
            return false;
        }
        return true;
    }

    static bool StoryModeTabLivesOnArchitectWindow(string body)
    {
        if (string.IsNullOrEmpty(body)) return false;
        int window = body.IndexOf("class ArthurianArtArchitectWindow", StringComparison.Ordinal);
        int method = body.IndexOf("void DrawStoryModeTab", StringComparison.Ordinal);
        int persist = body.IndexOf("class ArthurianArchitectBuildPersist", StringComparison.Ordinal);
        if (window < 0 || method < 0 || persist < 0) return false;
        return window < method && method < persist;
    }

    static bool MenuLessSyntaxOk(string body)
    {
        if (string.IsNullOrEmpty(body) || body.Length < 500) return false;
        if (LooksTiny404(body)) return false;
        if (body.IndexOf("public static class DemonKnightMenuLessBootstrap", StringComparison.Ordinal) < 0)
            return false;
        using (var reader = new StringReader(body))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string t = line.TrimStart();
                if (t.Length == 0) continue;
                if (t.StartsWith("//", StringComparison.Ordinal) || t.StartsWith("/*", StringComparison.Ordinal)
                    || t.StartsWith("*", StringComparison.Ordinal) || t.StartsWith("#", StringComparison.Ordinal))
                    continue;
                if (t.StartsWith("///", StringComparison.Ordinal)) continue;
                if (t.StartsWith("/", StringComparison.Ordinal)
                    && !t.StartsWith("/*", StringComparison.Ordinal)
                    && !t.StartsWith("//", StringComparison.Ordinal))
                    return false;
            }
        }
        return true;
    }

    static string TryResolveTipSha()
    {
        try
        {
            using (var wc = NewTimeoutClient())
            {
                wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                wc.Headers.Add("User-Agent", "DemonKnight-SafeMode/" + PackageTipId);
                wc.Headers.Add("Accept", "application/vnd.github+json");
                string json = wc.DownloadString("https://api.github.com/repos/" + Repo + "/commits/main");
                // Minimal parse: "sha":"...."
                int i = json.IndexOf("\"sha\"", StringComparison.Ordinal);
                if (i >= 0)
                {
                    int q1 = json.IndexOf('"', i + 5);
                    q1 = json.IndexOf('"', q1 + 1);
                    int q2 = json.IndexOf('"', q1 + 1);
                    if (q1 >= 0 && q2 > q1)
                    {
                        string sha = json.Substring(q1 + 1, q2 - q1 - 1);
                        if (sha.Length >= 7) return sha;
                    }
                }
            }
        }
        catch { /* offline / 403 */ }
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
            string[] urls =
            {
                RawBase + r + "/" + rel.Replace('\\', '/'),
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + r + "/" + rel.Replace('\\', '/'),
            };
            foreach (string url in urls)
            {
                try
                {
                    using (var wc = NewTimeoutClient())
                    {
                        wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                        wc.Headers.Add("User-Agent", "DemonKnight-SafeMode/" + PackageTipId);
                        string body = wc.DownloadString(url);
                        if (!string.IsNullOrEmpty(body) && !LooksTiny404(body)
                            && EditorBodyOk(rel, body, out _))
                            return body;
                    }
                }
                catch (Exception ex) { last = ex; }
            }
        }
        throw last ?? new Exception("download failed " + rel);
    }

    static TimeoutWebClient NewTimeoutClient()
    {
        return new TimeoutWebClient { TimeoutMs = DownloadTimeoutMs };
    }

    sealed class TimeoutWebClient : WebClient
    {
        public int TimeoutMs = 20000;

        protected override WebRequest GetWebRequest(Uri address)
        {
            WebRequest request = base.GetWebRequest(address);
            request.Timeout = TimeoutMs;
            if (request is HttpWebRequest http)
                http.ReadWriteTimeout = TimeoutMs;
            return request;
        }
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

    static bool GdtHasPartials(string gdtPath)
    {
        if (!File.Exists(gdtPath)) return false;
        string g = File.ReadAllText(gdtPath);
        return g.IndexOf("partial class CharacterDatabase", StringComparison.Ordinal) >= 0
               && g.IndexOf("partial class CharacterDefinition", StringComparison.Ordinal) >= 0;
    }

    static bool DeclaresType(string path, string className)
    {
        if (!File.Exists(path)) return false;
        string body = File.ReadAllText(path);
        return body.IndexOf("class " + className, StringComparison.Ordinal) >= 0;
    }

    static bool WriteEmptyStub(string path, string className)
    {
        string body =
            "// tip: " + TipId + " — SEAL/SafeMode stripped class decl (GDT missing partial).\n"
            + "// Types live in GameDataTypes.cs. SoftPromote Persist untouched.\n"
            + "// class was: " + className + "\n"
            + "namespace ArthurianAutobattler\n"
            + "{\n"
            + "}\n";
        return WriteIfChanged(path, body);
    }

    static bool WriteThinPartial(string path, string className)
    {
        if (File.Exists(path))
        {
            string existing = File.ReadAllText(path);
            if (existing.IndexOf("partial class " + className, StringComparison.Ordinal) >= 0
                && existing.IndexOf(": ScriptableObject", StringComparison.Ordinal) < 0
                && existing.IndexOf("CreateAssetMenu", StringComparison.Ordinal) < 0
                && existing.IndexOf("public class " + className, StringComparison.Ordinal) < 0)
                return false;
        }
        string body =
            "// tip: " + TipId + " — thin named MonoScript; GDT body must be partial (CS0260 belt).\n"
            + "// Full members live as `partial` in GameDataTypes.cs.\n"
            + "// SoftPromote Persist path unchanged — do not stub-delete this file.\n"
            + "namespace ArthurianAutobattler\n"
            + "{\n"
            + "    // Filename MUST match class name so .asset m_Script binds (fileID 11500000).\n"
            + "    public partial class " + className + "\n"
            + "    {\n"
            + "    }\n"
            + "}\n";
        return WriteIfChanged(path, body);
    }

    static bool InjectGdtPartials(string gdtPath)
    {
        string g = File.ReadAllText(gdtPath);
        string next = g;
        if (next.IndexOf("partial class CharacterDefinition", StringComparison.Ordinal) < 0)
        {
            next = Regex.Replace(
                next,
                @"public\s+(?!partial\b)class\s+CharacterDefinition\b",
                "public partial class CharacterDefinition");
        }
        if (next.IndexOf("partial class CharacterDatabase", StringComparison.Ordinal) < 0)
        {
            next = Regex.Replace(
                next,
                @"public\s+(?!partial\b)class\s+CharacterDatabase\b",
                "public partial class CharacterDatabase");
        }
        if (next.IndexOf(TipId, StringComparison.Ordinal) < 0
            && next.IndexOf("safe-mode-cs0260-escape", StringComparison.Ordinal) < 0)
        {
            const string mark =
                "    // tip: safe-mode-arthurian-menu-restore — GDT Character* embeds MUST stay partial (CS0260 belt).\n";
            int embed = next.IndexOf("force-chardb-gdt-embed EMBEDDED", StringComparison.Ordinal);
            if (embed >= 0)
            {
                int line = next.LastIndexOf('\n', embed);
                if (line < 0) line = 0;
                next = next.Insert(line + 1, mark);
            }
            else
                next = mark + next;
        }
        if (next.IndexOf("partial class CharacterDatabase", StringComparison.Ordinal) < 0
            || next.IndexOf("partial class CharacterDefinition", StringComparison.Ordinal) < 0)
            return false;
        if (string.Equals(Normalize(g), Normalize(next), StringComparison.Ordinal))
            return false;
        return WriteIfChanged(gdtPath, next);
    }

    static string Normalize(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        if (text.Length > 0 && text[0] == '\uFEFF')
            text = text.Substring(1);
        return text.Replace("\r\n", "\n").Replace('\r', '\n');
    }

    static bool WriteIfChanged(string path, string body)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            if (File.Exists(path))
            {
                string existing = File.ReadAllText(path);
                if (string.Equals(Normalize(existing), Normalize(body), StringComparison.Ordinal))
                    return false;
                try { File.SetAttributes(path, FileAttributes.Normal); } catch { /* ignore */ }
                try { File.Delete(path); } catch { /* ignore */ }
            }
            File.WriteAllText(path, body, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            return true;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SafeMode write fail " + path + ": " + ex.Message);
            return false;
        }
    }
}
