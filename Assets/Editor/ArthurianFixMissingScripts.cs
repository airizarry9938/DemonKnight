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
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using ArthurianAutobattler;

/// <summary>
/// Clears "The referenced script (Unknown) on this Behaviour is missing!" after
/// zip/overwrite GUID churn, and remaps common church components when possible.
/// tip: fix-tipescape-sync-pair — Sync+TipEscape pair companion; SoftPromote Persist untouched.
/// tip: fix-tipescape-chardbpath-cs0128 — TipEscape CS0128 companion; SoftPromote Persist untouched.
/// tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
/// tip: enter-church-pool-stage — companion TipLadder host; SoftPromote Persist untouched.
/// tip: fixmissing-runquiet-api — public static RunQuiet must land with Ensure TipLadder (CS0117 belt).
/// tip: fix-church-missing-scripts — Quiet Remap / Force Sync call RunQuiet (no dialog).
/// SoftPromote Persist untouched.
/// </summary>
public static class ArthurianFixMissingScripts
{
        // tip: safe-mode-arthurian-menu-restore — SafeMode asmdef HardWrite FULL Editor tip (Arthurian menus without Assembly-CSharp-Editor); SoftPromote Persist untouched.

    [MenuItem("Arthurian/Fix Missing Scripts + Remap Church Stage", false, 11)]
    public static void Run()
    {
        var result = RunQuiet(showDialog: true);
        Debug.Log($"[DemonKnight] Fix Missing Scripts done — removed={result.removed} remapped={result.remapped}");
    }

    /// <summary>
    /// tip: fixmissing-runquiet-api — Force Sync / Quiet Remap / TipLadder durable API (no modal).
    /// tip: fix-church-missing-scripts — Force Sync / Quiet Remap hook (no modal).
    /// SoftPromote Persist untouched.
    /// </summary>
    public static (int removed, int remapped) RunQuiet(bool showDialog = false)
    {
        // 1) Kill gameplay scripts wrongly sitting under Assets/Editor (GUID chaos).
        try { ArthurianFixMisplacedScripts.Run(); }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] FixMisplaced during FixMissing soft-fail: " + ex.Message);
        }

        int removed = 0;
        int remapped = 0;

        // 2) Prefer open scenes; also scan all scene assets under Assets/Scenes.
        var scenes = new List<Scene>();
        for (int i = 0; i < SceneManager.sceneCount; i++)
            scenes.Add(SceneManager.GetSceneAt(i));

        if (scenes.Count == 0 || !scenes[0].IsValid())
        {
            string[] guids = AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes", "Assets" });
            foreach (string g in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                if (string.IsNullOrEmpty(path) || !path.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    continue;
                var opened = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
                scenes.Add(opened);
            }
        }

        var churchType = typeof(ChurchStageUIController);
        var pewType = typeof(ChurchPewLayout);
        var townType = typeof(TownSplitUIController);
        var loopType = typeof(GameLoopManager);
        var merlinType = typeof(MerlinResurrectionManager);
        var codexType = typeof(LegendCodexUI);
        var parallaxType = typeof(StageParallaxController);
        var paperDollType = typeof(PaperDollSeatView);
        var hoverType = typeof(PewSeatHoverHighlight);

        foreach (var scene in scenes)
        {
            if (!scene.IsValid() || !scene.isLoaded) continue;
            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                {
                    removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);

                    string n = t.name;
                    if (n.IndexOf("ChurchStage", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("TownCanvas", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.Equals("ChurchUI", StringComparison.OrdinalIgnoreCase)
                        || n.Equals("SomersetChurch", StringComparison.OrdinalIgnoreCase))
                    {
                        if (t.GetComponent<ChurchStageUIController>() == null
                            && t.GetComponent<SomersetChurchUI>() == null)
                        {
                            if (n.IndexOf("TownCanvas", StringComparison.OrdinalIgnoreCase) >= 0
                                || n.IndexOf("Church", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                t.gameObject.AddComponent(churchType);
                                remapped++;
                                Debug.Log($"[DemonKnight] Remapped ChurchStageUIController onto {GetPath(t)}");
                            }
                        }
                    }

                    if (n.IndexOf("PewLayout", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.Equals("SomersetPewLayout", StringComparison.OrdinalIgnoreCase)
                        || n.Equals("ChurchPewLayout", StringComparison.OrdinalIgnoreCase))
                    {
                        if (t.GetComponent<SomersetPewLayout>() == null)
                        {
                            t.gameObject.AddComponent(pewType);
                            remapped++;
                            Debug.Log($"[DemonKnight] Remapped ChurchPewLayout onto {GetPath(t)}");
                        }
                    }

                    // tip: fix-church-missing-scripts — StageParallax / PaperDoll / Hover after empty stub GUID churn.
                    if (n.IndexOf("ChurchStage", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.Equals("SomersetChurch", StringComparison.OrdinalIgnoreCase)
                        || n.Equals("Churchyard", StringComparison.OrdinalIgnoreCase)
                        || n.Equals("BattlefieldArena", StringComparison.OrdinalIgnoreCase)
                        || n.IndexOf("TownCanvas", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (t.GetComponent<StageParallaxController>() == null)
                        {
                            t.gameObject.AddComponent(parallaxType);
                            remapped++;
                            Debug.Log($"[DemonKnight] Remapped StageParallaxController onto {GetPath(t)}");
                        }
                    }

                    if (n.IndexOf("PaperDoll", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.IndexOf("PewSeat", StringComparison.OrdinalIgnoreCase) >= 0
                        || n.StartsWith("Seat_", StringComparison.OrdinalIgnoreCase))
                    {
                        if (t.GetComponent<PaperDollSeatView>() == null
                            && t.GetComponent<Button>() != null)
                        {
                            t.gameObject.AddComponent(paperDollType);
                            remapped++;
                        }
                        if (t.GetComponent<PewSeatHoverHighlight>() == null
                            && (t.GetComponent<PaperDollSeatView>() != null || t.GetComponent<Button>() != null))
                        {
                            t.gameObject.AddComponent(hoverType);
                            remapped++;
                        }
                    }

                    if (n.Equals("TownSplitUI", StringComparison.OrdinalIgnoreCase)
                        || n.Equals("TownUI", StringComparison.OrdinalIgnoreCase))
                    {
                        if (t.GetComponent<TownSplitUIController>() == null)
                        {
                            t.gameObject.AddComponent(townType);
                            remapped++;
                        }
                    }

                    if (n.Equals("GameLoopManager", StringComparison.OrdinalIgnoreCase))
                    {
                        if (t.GetComponent<GameLoopManager>() == null)
                        {
                            t.gameObject.AddComponent(loopType);
                            remapped++;
                        }
                    }

                    if (n.Equals("MerlinResurrectionManager", StringComparison.OrdinalIgnoreCase)
                        || n.IndexOf("Merlin", StringComparison.OrdinalIgnoreCase) >= 0
                           && n.IndexOf("Manager", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        if (t.GetComponent<MerlinResurrectionManager>() == null
                            && n.IndexOf("MerlinResurrection", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            t.gameObject.AddComponent(merlinType);
                            remapped++;
                        }
                    }

                    if (n.Equals("LegendCodexUI", StringComparison.OrdinalIgnoreCase)
                        || n.IndexOf("Codex", StringComparison.OrdinalIgnoreCase) >= 0
                           && t.GetComponent<Canvas>() != null)
                    {
                        if (n.Equals("LegendCodexUI", StringComparison.OrdinalIgnoreCase)
                            && t.GetComponent<LegendCodexUI>() == null)
                        {
                            t.gameObject.AddComponent(codexType);
                            remapped++;
                        }
                    }
                }

                // TownCanvas from scene builder: ensure church stage component exists.
                if (root.name == "TownCanvas" || root.GetComponent<Canvas>() != null)
                {
                    var canvas = root.name == "TownCanvas" ? root : null;
                    if (canvas == null)
                    {
                        foreach (Transform c in root.GetComponentsInChildren<Transform>(true))
                        {
                            if (c.name == "TownCanvas") { canvas = c.gameObject; break; }
                        }
                    }
                    if (canvas != null
                        && canvas.GetComponent<ChurchStageUIController>() == null
                        && canvas.GetComponent<SomersetChurchUI>() == null)
                    {
                        canvas.AddComponent(churchType);
                        remapped++;
                        Debug.Log($"[DemonKnight] Added ChurchStageUIController on {canvas.name}");
                    }
                    if (canvas != null && canvas.GetComponent<SomersetPewLayout>() == null
                        && canvas.GetComponent<ChurchPewLayout>() == null)
                    {
                        if (canvas.GetComponentInChildren<SomersetPewLayout>(true) == null
                            && canvas.transform.Find("ChurchBackground") != null)
                        {
                            canvas.AddComponent(pewType);
                            remapped++;
                        }
                    }
                    if (canvas != null && canvas.GetComponent<StageParallaxController>() == null)
                    {
                        canvas.AddComponent(parallaxType);
                        remapped++;
                    }
                    if (canvas != null && canvas.GetComponent<TownSplitUIController>() == null)
                    {
                        canvas.AddComponent(townType);
                        remapped++;
                    }
                }
            }

            if (scene.isDirty)
                EditorSceneManager.MarkSceneDirty(scene);
        }

        // Prefabs: PaperDollSeat / RecruitAvatar often carry Missing Script hover after stub GUID churn.
        try
        {
            string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs", "Assets" });
            foreach (string g in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(g);
                if (string.IsNullOrEmpty(path)) continue;
                string file = System.IO.Path.GetFileNameWithoutExtension(path);
                if (file == null) continue;
                if (file.IndexOf("PaperDoll", StringComparison.OrdinalIgnoreCase) < 0
                    && file.IndexOf("Recruit", StringComparison.OrdinalIgnoreCase) < 0
                    && file.IndexOf("Seat", StringComparison.OrdinalIgnoreCase) < 0)
                    continue;
                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    int before = removed;
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    {
                        removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                        if (t.GetComponent<PaperDollSeatView>() != null
                            && t.GetComponent<PewSeatHoverHighlight>() == null)
                        {
                            t.gameObject.AddComponent(hoverType);
                            remapped++;
                        }
                    }
                    if (removed != before || remapped > 0)
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] FixMissing prefab pass soft-fail: " + ex.Message);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (showDialog)
        {
            EditorUtility.DisplayDialog(
                "DemonKnight Missing Scripts",
                $"Removed {removed} missing script slot(s).\n" +
                $"Remapped/added {remapped} church-related component(s).\n\n" +
                "Also ran Fix Misplaced Scripts (Editor folder cleanup).\n\n" +
                "If a component is still Missing: select the GameObject → " +
                "Add Component → Church Stage UI Controller (or Somerset Pew Layout).\n" +
                "Save the scene. Diagnose should show `fix-church-missing-scripts`.",
                "OK");
        }
        else if (removed > 0 || remapped > 0)
        {
            Debug.Log(
                "[DemonKnight] Fix Missing Scripts quiet — removed=" + removed
                + " remapped=" + remapped + " (tip fix-church-missing-scripts)");
        }

        return (removed, remapped);
    }

    private static string GetPath(Transform t)
    {
        string p = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            p = t.name + "/" + p;
        }
        return p;
    }
}
#endif
