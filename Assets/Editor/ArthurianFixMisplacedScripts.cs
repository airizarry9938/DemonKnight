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
#if UNITY_EDITOR
// tip: warband-details-info — warband list stays; selecting a unit opens details / FRONT / BACK / Info; SoftPromote Persist untouched.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Keeps Assets/Editor clean: only Arthurian/Somerset editor tools are allowed.
/// Any gameplay script dropped into Editor (TownSplitUIController, GameLoopManager, …)
/// is moved to Scripts/ or deleted if Scripts/ already has it — stops CS0029 duplicate-type errors.
/// </summary>
// tip: force-compile-thrash-kill — no InitializeOnLoad auto move/delete of .cs/.meta.
public static class ArthurianFixMisplacedScripts
{
    private static readonly HashSet<string> AllowedEditorScripts = new HashSet<string>
    {
        "ArthurianAlignCrowdPews.cs",
        "ArthurianFixMisplacedScripts.cs",
        "ArthurianFixMissingScripts.cs",
        "ArthurianMenuBootstrap.cs",
        "ArthurianRepairChurchStage.cs",
        "ArthurianSceneBuilder.cs",
        "ArthurianSyncFromGitHub.cs",
        "DemonKnightPackageVersion.cs",
        "SomersetAssetStudioWindow.cs",
        // Art Tools (Arthurian* prefix also covered by IsAllowedEditorScript)
        "ArthurianModularSpriteSheetImporterWindow.cs",
        "ArthurianBattleSpriteSheetSlicerWindow.cs",
        "ArthurianCharacterCatalogSeeder.cs",
        "ArthurianCharacterDatabaseEditor.cs",
        // Legacy unprefixed Art Tools are NOT allowed — delete duplicates that cause
        // "menu item already exists" and keep wiping/conflicting with Arthurian* copies.
    };

    static bool IsAllowedEditorScript(string fileName)
    {
        if (string.IsNullOrEmpty(fileName)) return false;
        if (AllowedEditorScripts.Contains(fileName)) return true;
        // Match the documented rule: Arthurian* / Somerset* / DemonKnight* stay in Editor.
        // Prevents Sync/old cleaner wipes of Art Tools again.
        if (fileName.StartsWith("Arthurian", System.StringComparison.OrdinalIgnoreCase)) return true;
        if (fileName.StartsWith("Somerset", System.StringComparison.OrdinalIgnoreCase)) return true;
        if (fileName.StartsWith("DemonKnight", System.StringComparison.OrdinalIgnoreCase)) return true;
        return false;
    }

    /// <summary>
    /// Filename → path under Assets/. Keys must be unique (Dictionary ctor throws otherwise).
    /// </summary>
    private static readonly Dictionary<string, string> KnownGameplayTargets = BuildGameplayTargets();

    private static Dictionary<string, string> BuildGameplayTargets()
    {
        // Use indexer adds so a mistaken duplicate key never crashes the Editor domain reload.
        var map = new Dictionary<string, string>();
        void Add(string fileName, string assetsRelative)
        {
            if (map.ContainsKey(fileName))
            {
                Debug.LogWarning(
                    $"[DemonKnight] Duplicate KnownGameplayTargets key ignored: {fileName}");
                return;
            }
            map[fileName] = assetsRelative;
        }

        Add("ChurchStageUIController.cs", "Scripts/UI/ChurchStageUIController.cs");
        Add("SomersetPewLayout.cs", "Scripts/UI/SomersetPewLayout.cs");
        Add("SomersetChurchUI.cs", "Scripts/UI/SomersetChurchUI.cs");
        Add("ChurchPewLayout.cs", "Scripts/UI/ChurchPewLayout.cs");
        Add("MainMenuUI.cs", "Scripts/UI/MainMenuUI.cs");
        Add("PaperDollSeatView.cs", "Scripts/UI/PaperDollSeatView.cs");
        Add("PewSeatHoverHighlight.cs", "Scripts/UI/PewSeatHoverHighlight.cs");
        Add("MenuListSortBar.cs", "Scripts/UI/MenuListSortBar.cs");
        Add("TownSplitUIController.cs", "Scripts/UI/TownSplitUIController.cs");
        Add("LegendCodexUI.cs", "Scripts/UI/LegendCodexUI.cs");
        Add("SceneBackgroundApplier.cs", "Scripts/UI/SceneBackgroundApplier.cs");
        Add("ClassSpritePoolApplier.cs", "Scripts/UI/ClassSpritePoolApplier.cs");

        Add("GameLoopManager.cs", "Scripts/Systems/GameLoopManager.cs");
        // tip: fix-church-missing-scripts — named thin MonoScript (body in GameLoop); not kill-listed.
        Add("StageParallaxController.cs", "Scripts/Systems/StageParallaxController.cs");
        Add("TownRNGGenerator.cs", "Scripts/Systems/TownRNGGenerator.cs");
        Add("TavernDiceMinigame.cs", "Scripts/Systems/TavernDiceMinigame.cs");
        // DiceManager / StageLayoutProfile / SpriteAnimClip / ModularSpriteLibrary /
        // ModularSpriteAnimator standalones REMOVED — embedded (CS0101). StageParallax thin partial above.
        Add("CardFusionSystem.cs", "Scripts/Systems/CardFusionSystem.cs");
        Add("PerkDraftManager.cs", "Scripts/Systems/PerkDraftManager.cs");
        Add("DemonicPactManager.cs", "Scripts/Systems/DemonicPactManager.cs");
        Add("RelicManager.cs", "Scripts/Systems/RelicManager.cs");
        Add("SinRuneManager.cs", "Scripts/Systems/SinRuneManager.cs");

        Add("GameDataTypes.cs", "Scripts/Data/GameDataTypes.cs");
        // tip: fix-church-stage-visuals — named MonoScripts live under Data/ (thin partials); Characters/ are empty stubs only.
        Add("CharacterDefinition.cs", "Scripts/Data/CharacterDefinition.cs");
        Add("CharacterDatabase.cs", "Scripts/Data/CharacterDatabase.cs");
        Add("TownsfolkAppearance.cs", "Scripts/Data/TownsfolkAppearance.cs");
        Add("SomersetRunes.cs", "Scripts/Data/SomersetRunes.cs");
        Add("SomersetVisualDatabase.cs", "Scripts/Data/SomersetVisualDatabase.cs");
        Add("WaveBossHudView.cs", "Scripts/UI/WaveBossHudView.cs");
        Add("TownsfolkPortraitView.cs", "Scripts/UI/TownsfolkPortraitView.cs");
        Add("TownsfolkVisualApplier.cs", "Scripts/UI/TownsfolkVisualApplier.cs");

        Add("GrudgeSaveManager.cs", "Scripts/Persistence/GrudgeSaveManager.cs");
        Add("LegendUnlockManager.cs", "Scripts/Persistence/LegendUnlockManager.cs");
        Add("MerlinResurrectionManager.cs", "Scripts/Persistence/MerlinResurrectionManager.cs");

        Add("AutoBattlerEngine.cs", "Scripts/Combat/AutoBattlerEngine.cs");
        Add("BattlefieldVisualizer.cs", "Scripts/Combat/BattlefieldVisualizer.cs");
        Add("DemonHordeGenerator.cs", "Scripts/Combat/DemonHordeGenerator.cs");
        Add("FloatingCombatText.cs", "Scripts/Combat/FloatingCombatText.cs");
        Add("UnitVisualActor.cs", "Scripts/Combat/UnitVisualActor.cs");

        return map;
    }

    // tip: force-compile-thrash-kill — DELETED InitializeOnLoad auto Run (moved/deleted .cs+.meta every reload).
    // Manual menu + Force Sync still call Run().

    [MenuItem("Arthurian/Fix Misplaced Scripts", false, 12)]
    public static void Run()
    {
        string assets = Application.dataPath;
        string editorDir = Path.Combine(assets, "Editor");
        if (!Directory.Exists(editorDir)) return;

        int fixedCount = 0;

        foreach (string path in Directory.GetFiles(editorDir, "*.cs", SearchOption.TopDirectoryOnly))
        {
            string fileName = Path.GetFileName(path);
            if (IsAllowedEditorScript(fileName)) continue;

            // Known gameplay → Scripts/ (delete Editor copy if Scripts already has it)
            if (KnownGameplayTargets.TryGetValue(fileName, out string toRel))
            {
                string to = Path.Combine(assets, toRel.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(to)!);
                if (!File.Exists(to))
                {
                    File.Move(path, to);
                    string meta = path + ".meta";
                    if (File.Exists(meta)) File.Move(meta, to + ".meta");
                    Debug.Log($"[DemonKnight] Moved Editor/{fileName} → {toRel}");
                }
                else
                {
                    DeleteFileAndMeta(path);
                    Debug.Log($"[DemonKnight] Deleted Editor/{fileName} (duplicate of {toRel}) — this was causing CS0029.");
                }
                fixedCount++;
                continue;
            }

            // Anything else unexpected in Editor (NewMonoBehaviourScript, random pastes)
            DeleteFileAndMeta(path);
            Debug.LogWarning($"[DemonKnight] Deleted unexpected Editor script: {fileName}");
            fixedCount++;
        }

        // tip: fix-enter-church-prefer-delete — PreferDelete MainMenuUI / GameLoopManager extras (CS0101).
        fixedCount += RemoveDuplicateGameplayCopies(assets, "MainMenuUI.cs",
            Path.Combine(assets, "Scripts", "UI", "MainMenuUI.cs"));
        fixedCount += RemoveDuplicateGameplayCopies(assets, "GameLoopManager.cs",
            Path.Combine(assets, "Scripts", "Systems", "GameLoopManager.cs"));

        // Also kill duplicate ChurchStageUIController.cs anywhere under Assets except the canonical path.
        fixedCount += RemoveDuplicateGameplayCopies(assets, "ChurchStageUIController.cs",
            Path.Combine(assets, "Scripts", "UI", "ChurchStageUIController.cs"));
        fixedCount += RemoveDuplicateGameplayCopies(assets, "SomersetChurchUI.cs",
            Path.Combine(assets, "Scripts", "UI", "SomersetChurchUI.cs"));
        fixedCount += RemoveDuplicateGameplayCopies(assets, "SomersetRunes.cs",
            Path.Combine(assets, "Scripts", "Data", "SomersetRunes.cs"));

        // CS0436: DemonKnightPackageVersion must NOT exist under Scripts/ (Editor-only type).
        string editorPv = Path.Combine(assets, "Editor", "DemonKnightPackageVersion.cs");
        foreach (string path in Directory.GetFiles(assets, "DemonKnightPackageVersion.cs", SearchOption.AllDirectories))
        {
            if (path.EndsWith(".meta")) continue;
            string full = Path.GetFullPath(path);
            if (string.Equals(full, Path.GetFullPath(editorPv), System.StringComparison.OrdinalIgnoreCase))
                continue;
            DeleteFileAndMeta(full);
            Debug.LogWarning($"[DemonKnight] Deleted duplicate PackageVersion (CS0436): {full}");
            fixedCount++;
        }

        if (fixedCount > 0)
        {
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog(
                "DemonKnight",
                $"Cleaned {fixedCount} file(s) out of Assets/Editor/ (and duplicate gameplay copies).\n\n" +
                "Kept: Arthurian* / Somerset* / DemonKnight* Editor tools (incl. Art Tools).\n" +
                "Gameplay scripts belong under Assets/Scripts/.\n\n" +
                "Wait for compile.",
                "OK");
        }
    }

    /// <summary>
    /// If the same gameplay filename exists in more than one place, keep the canonical
    /// Scripts/ path and delete the extras (common after zip / hand-copy into Downloads).
    /// </summary>
    private static int RemoveDuplicateGameplayCopies(string assetsRoot, string fileName, string canonicalPath)
    {
        int removed = 0;
        string canonicalFull = Path.GetFullPath(canonicalPath);
        foreach (string path in Directory.GetFiles(assetsRoot, fileName, SearchOption.AllDirectories))
        {
            if (path.EndsWith(".meta")) continue;
            string full = Path.GetFullPath(path);
            if (string.Equals(full, canonicalFull, System.StringComparison.OrdinalIgnoreCase))
                continue;
            // Never touch PackageCache / something outside this project tree.
            if (full.IndexOf($"{Path.DirectorySeparatorChar}Editor{Path.DirectorySeparatorChar}", System.StringComparison.OrdinalIgnoreCase) < 0
                && full.IndexOf($"{Path.DirectorySeparatorChar}Scripts{Path.DirectorySeparatorChar}", System.StringComparison.OrdinalIgnoreCase) < 0)
            {
                // Still under Assets but weird folder — delete if canonical exists.
            }
            if (!File.Exists(canonicalFull))
            {
                // Canonical missing: move this copy into place instead of deleting.
                Directory.CreateDirectory(Path.GetDirectoryName(canonicalFull)!);
                File.Move(full, canonicalFull);
                string meta = full + ".meta";
                if (File.Exists(meta)) File.Move(meta, canonicalFull + ".meta");
                Debug.Log($"[DemonKnight] Restored canonical {fileName} from {full}");
                removed++;
                continue;
            }
            DeleteFileAndMeta(full);
            Debug.Log($"[DemonKnight] Deleted duplicate {fileName} at {full} (kept {canonicalFull})");
            removed++;
        }
        return removed;
    }

    private static void DeleteFileAndMeta(string path)
    {
        if (File.Exists(path)) File.Delete(path);
        string meta = path + ".meta";
        if (File.Exists(meta)) File.Delete(meta);
    }
}
#endif
