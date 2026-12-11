#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>Bump when shipping package updates so Diagnose can prove Unity loaded the new build.</summary>
public static class DemonKnightPackageVersion
{
    public const string Id = "force-autorepair-gate-embed";
    public const string GitHint = "force-autorepair-gate-embed";
    // tip: force-autorepair-gate-embed — AutoRepairGate embedded here (ForceOverwrite MustRestore); standalone stub.
    // tip: force-compile-thrash-kill — DELETE TipEscape/HardWrite/Ensure OnLoad auto-repair; Diagnose or idle 10s gate.
    // tip: force-compile-loop-halt — halt Force Sync compile loop (write-only-when-broken; typed-Load idle short-circuit).
    // tip: force-profile-monoscript-remap — named Profile/ModularSpriteLibrary MonoScripts (thin partial) + GDT partial bodies.
    // tip: battleground-yellow-boxes — hide Play Mode battleground yellow SoftQuad candle boxes (debug flag off).
    // tip: force-fusion-legend-gdt-embed — CardFusionSystem + BattleCombatLegendHUD embed in GameDataTypes ForceOverwrite (CS0103).
    // tip: force-chardb-gdt-embed — CharacterDatabase embed in GameDataTypes ForceOverwrite (TownRNG CS0246).
    // tip: fix-characterdatabase-cs0246 — Force Sync CharacterDatabase MustRestore/HardRestore (TownRNG CS0246).
    // tip: tab6-battle-combat-legend — SoftPromote Persist → Play; Tab 6 recovery; battle combat legend HUD.
    // tip: horde-timer-5min — Horde Arrives countdown fixed at exactly 5:00 every night.
    // tip: fix-architect-layout-editor-gone — SoftPromote Persist Promote*(profile,bool) + Error Pause demote regress.
    // tip: fix-architect-layout-editor-gone — Stage Placer typed Load via MD4 GameDataTypes MonoScript fileID.
    // tip: fix-battlefield-visualizer-cs0103 — restore BattlefieldVisualizer MustRestore/HardRestore (CS0103).
    // tip: fix-assets-wipe-each-play — demote Play Mode milestone logs (Console Error Pause freeze).
    // tip: fix-error-pause-lognoise — keep March/victory/New Game/disband as Log (not LogError).
    public const string BuiltUtc = "2026-12-11T06:10:00Z";

    /// <summary>Fallback only — OnLoad prefers API tip + raw@main (never re-land breakglass).</summary>
    public const string HardTipSha = "a800f4ec11a6903a9f30e2ff12c11b645f2020d9";

    const string Repo = "airizarry9938/DemonKnight";
    const string RawBase = "https://raw.githubusercontent.com/" + Repo + "/";
    const string ArtLibPath = "Assets/Art/Modular/ModularSpriteLibrary.asset";
    const string ResLibPath = "Assets/Resources/Art/Modular/ModularSpriteLibrary.asset";
    const string SplicedFolder = "Assets/Art/Spliced/Sprite";
    const string OnLoadSessionGate = "DemonKnight.PackageVersion.OnLoadDone." + Id;

    public static string LastWipeReport { get; private set; } = "(wipe not run this session)";

    // tip: force-compile-thrash-kill — DELETED PackageVersion OnLoad HardWrite / tip-host download / Refresh.
    // ContainsStaleMarker bare tip-comment matches kept need=true forever → download → Refresh → compile thrash.
    // NukeNamedProfileFiles + WipeModularPaperdollAssets + host pull now only via Diagnose / Force Sync / Escape.
    [InitializeOnLoadMethod]
    static void DkForceTipHostsAndWipeLibrary()
    {
        // Intentionally empty — tip force-compile-thrash-kill.
        // Keep method + attribute so stale compiled hosts still bind; body must never write .cs/.meta/.asset.
        if (SessionState.GetBool(OnLoadSessionGate, false)) return;
        SessionState.SetBool(OnLoadSessionGate, true);
        LastWipeReport = "(OnLoad auto-wipe DISABLED — tip force-compile-thrash-kill; use Diagnose / Force Sync)";
        Debug.Log(
            "[DemonKnight] PackageVersion OnLoad auto-repair DISABLED (tip force-compile-thrash-kill). "
            + "Wait compile → Diagnose or idle 10s.");
    }

    /// <summary>
    /// CS0436: type in both Assembly-CSharp and Assembly-CSharp-Editor when a copy
    /// lands under Assets/Scripts (or elsewhere). Keep only Assets/Editor/.
    /// </summary>
    public static int NukeDuplicatePackageVersionOutsideEditor(bool refreshIfChanged = true)
    {
        int n = 0;
        try
        {
            string assets = Application.dataPath;
            string canonical = Path.GetFullPath(Path.Combine(assets, "Editor", "DemonKnightPackageVersion.cs"));
            foreach (string path in Directory.GetFiles(assets, "DemonKnightPackageVersion.cs", SearchOption.AllDirectories))
            {
                if (path.EndsWith(".meta", StringComparison.OrdinalIgnoreCase)) continue;
                string full = Path.GetFullPath(path);
                if (string.Equals(full, canonical, StringComparison.OrdinalIgnoreCase)) continue;
                try
                {
                    File.SetAttributes(full, FileAttributes.Normal);
                    File.Delete(full);
                    string meta = full + ".meta";
                    if (File.Exists(meta)) File.Delete(meta);
                    n++;
                    Debug.LogWarning("[DemonKnight] Deleted duplicate PackageVersion (CS0436): " + full);
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[DemonKnight] Could not delete duplicate PackageVersion " + full + ": " + ex.Message);
                }
            }
            if (refreshIfChanged && n > 0) AssetDatabase.Refresh();
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] NukeDuplicatePackageVersionOutsideEditor: " + ex.Message);
        }
        return n;
    }

    /// <summary>
    /// True when any named MonoScript Profile SO (or its shared types) is missing/corrupt on disk.
    /// tip: fix-architect-pool-load-list — Force Sync CS0246; TipEscape embeds rewrite missing Profiles.
    /// </summary>
    public static bool NamedProfileScriptsNeedRestore(string root = null)
    {
        // tip: force-profile-monoscript-remap — GDT partial bodies + named thin partial MonoScripts required.
        if (string.IsNullOrEmpty(root))
            root = System.IO.Directory.GetParent(UnityEngine.Application.dataPath)!.FullName;
        string gdt = System.IO.Path.Combine(root, "Assets", "Scripts", "Data", "GameDataTypes.cs");
        if (!System.IO.File.Exists(gdt)) return true;
        string g = System.IO.File.ReadAllText(gdt);
        string[] need =
        {
            "partial class StageLayoutProfile",
            "partial class SceneBackgroundProfile",
            "partial class ClassSpritePoolProfile",
            "partial class LegendPewPortraitProfile",
            "partial class BattleGoodEvilSpritePoolProfile",
            "partial class ModularSpriteLibrary",
            "class SlotTransformConfig",
            "class StageParallaxLayer",
            "enum SceneBackgroundSlot",
            "class SceneBackgroundEntry",
            "class BattleSpriteSlotEntry",
            Id,
        };
        foreach (string marker in need)
            if (g.IndexOf(marker, System.StringComparison.Ordinal) < 0) return true;

        string[] named =
        {
            "StageLayoutProfile.cs",
            "SceneBackgroundProfile.cs",
            "ClassSpritePoolProfile.cs",
            "LegendPewPortraitProfile.cs",
            "BattleGoodEvilSpritePoolProfile.cs",
            "ModularSpriteLibrary.cs",
        };
        foreach (string file in named)
        {
            string path = System.IO.Path.Combine(root, "Assets", "Scripts", "Data", file);
            if (!System.IO.File.Exists(path)) return true; // missing MonoScript → No script asset
            string body = System.IO.File.ReadAllText(path);
            string cn = System.IO.Path.GetFileNameWithoutExtension(file);
            if (body.IndexOf("partial class " + cn, System.StringComparison.Ordinal) < 0)
                return true;
            // leftover full non-partial class body (not thin) → CS0260/CS0101 risk
            if (body.IndexOf("public class " + cn, System.StringComparison.Ordinal) >= 0
                && body.IndexOf("partial class " + cn, System.StringComparison.Ordinal) < 0)
                return true;
        }
        return false;
    }

    /// <summary>
    /// tip: force-compile-thrash-kill — ONLY Id / UiBuildId / ExpectedPackageId assignments.
    /// Bare IndexOf on tip-comment history (force-profile-monoscript-remap etc.) was always true
    /// after those tips were marked stale → OnLoad download forever.
    /// </summary>
    static bool ContainsStaleMarker(string body)
    {
        if (string.IsNullOrEmpty(body)) return true;
        string[] stale =
        {
            "force-compile-thrash-kill",
            "force-compile-loop-halt",
            "force-profile-monoscript-remap",
            "battleground-yellow-boxes",
            "force-fusion-legend-gdt-embed",
            "fix-intel-selected-only",
            "fix-townrng-name-pools",
            "fix-48-pew-seats",
            "architect-breakglass-hosts",
            "architect-disk-tip-proof",
            "architect-force-tip-ui",
            "runtime-single-sprite",
            "single-sprite-play-wipe",
            "single-sprite-auto-wipe",
            "spliced-sprite-pews",
            "spliced-sprite-escape",
            "architect-no-bootstrap-clear",
            "breakglass-local-wipe",
            "pew-3rows-chroma-scale",
            "church-bg-pew-preview",
            "fix-seatshow-cs0436",
            "assign-only-pew-drag",
            "legend-unlocks-meta",
            "hidden-potential-bloodline",
            "architect-persist-scene-bg",
            "fix-scene-bg-applier-cs0103",
            "class-sprite-pools",
            "force-sync-appliers-hardfix",
            "sheet-splicer-chroma-despill",
            "fix-wave-advance-stuck",
            "legends-fullwidth-column",
            "fix-hud-wave-match",
            "merlin-lore-narrative",
            "lore-boss-wave-order",
            "legends-lore-portrait",
            "architect-legend-pew-portraits",
            "fix-architect-pool-apply",
            "sprite-outline-highlight",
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
            "fix-architect-layout-editor-gone",
            "architect-sprite-combat-anims",
            "horde-timer-5min",
            "tab6-battle-combat-legend",
            "fix-characterdatabase-cs0246",
            "force-fusion-legend-gdt-embed",
        };
        foreach (string s in stale)
        {
            // tip: fix-architect-pool-load-list — NEVER match bare "stale-id" (StalePackageIds lists
            // those strings in tip Sync/Bootstrap → false-positive → endless OnLoad rewrite).
            // Also avoid wantId / FooId substring traps (char before key must be non-identifier).
            if (HasPackageIdAssign(body, "Id", s)) return true;
            if (HasPackageIdAssign(body, "UiBuildId", s)) return true;
            if (HasPackageIdAssign(body, "ExpectedPackageId", s)) return true;
            if (HasPackageIdAssign(body, "TipPackageId", s)) return true;
        }
        return false;
    }

    static bool HasPackageIdAssign(string body, string key, string value)
    {
        if (string.IsNullOrEmpty(body) || string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
            return false;
        string needle = key + " = \"" + value + "\"";
        int i = 0;
        while ((i = body.IndexOf(needle, i, StringComparison.Ordinal)) >= 0)
        {
            if (i == 0 || !(char.IsLetterOrDigit(body[i - 1]) || body[i - 1] == '_'))
                return true;
            i += needle.Length;
        }
        return false;
    }

    /// <summary>
    /// Parameterless overload for reflection Invoke(null, null) callers
    /// (Ensure RebuildPewLibraryFromSplices). tip: fix-assets-wipe-each-play
    /// </summary>
    public static string WipeModularPaperdollAssets() => WipeModularPaperdollAssets(refresh: true);

    public static string WipeModularPaperdollAssets(bool refresh)
    {
        var log = new StringBuilder();
        log.AppendLine("Package=" + Id);
        int libs = 0, clearedSlots = 0, deletedTex = 0;

        try
        {
            EnsureFolderPath("Assets/Art/Modular");
            EnsureFolderPath("Assets/Resources/Art/Modular");
            EnsureFolderPath(SplicedFolder);

            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (AssetDatabase.LoadMainAssetAtPath(ArtLibPath) != null) paths.Add(ArtLibPath);
            if (AssetDatabase.LoadMainAssetAtPath(ResLibPath) != null) paths.Add(ResLibPath);
            foreach (string g in AssetDatabase.FindAssets("t:ScriptableObject"))
            {
                string p = AssetDatabase.GUIDToAssetPath(g);
                if (p.IndexOf("ModularSpriteLibrary", StringComparison.OrdinalIgnoreCase) >= 0)
                    paths.Add(p);
            }

            var spliced = LoadSplicedSprites();
            log.AppendLine("Spliced/Sprite count=" + spliced.Count);

            foreach (string path in paths)
            {
                var obj = AssetDatabase.LoadMainAssetAtPath(path);
                if (obj == null) continue;
                libs++;
                clearedSlots += WipeLibraryObject(obj, spliced);
                EditorUtility.SetDirty(obj);
                log.AppendLine("Wiped " + path);
            }

            deletedTex += DeleteMatchingTextures("Assets/Art/Modular/Placeholders", "Outfit_");
            deletedTex += DeleteMatchingTextures("Assets/Art/Modular/Placeholders", "Head_");
            deletedTex += DeleteMatchingTextures("Assets/Art/Modular/Placeholders", "Prop_");
            deletedTex += DeleteMatchingTextures("Assets/Art/Modular/Placeholders", "Pose_");
            deletedTex += DeleteMatchingTextures("Assets/Art/Modular/Placeholders", "Sprite_");
            deletedTex += DeleteMatchingTextures("Assets/Resources/Art/Modular/Placeholders", "Outfit_");
            deletedTex += DeleteMatchingTextures("Assets/Resources/Art/Modular/Placeholders", "Head_");
            deletedTex += DeleteMatchingTextures("Assets/Resources/Art/Modular/Placeholders", "Prop_");
            deletedTex += DeleteMatchingTextures("Assets/Resources/Art/Modular/Placeholders", "Pose_");
            deletedTex += DeleteMatchingTextures("Assets/Resources/Art/Modular/Placeholders", "Sprite_");

            AssetDatabase.SaveAssets();

            if (AssetDatabase.LoadMainAssetAtPath(ArtLibPath) != null)
            {
                if (AssetDatabase.LoadMainAssetAtPath(ResLibPath) != null)
                    AssetDatabase.DeleteAsset(ResLibPath);
                AssetDatabase.CopyAsset(ArtLibPath, ResLibPath);
                var res = AssetDatabase.LoadMainAssetAtPath(ResLibPath);
                if (res != null)
                {
                    WipeLibraryObject(res, spliced);
                    EditorUtility.SetDirty(res);
                }
                AssetDatabase.SaveAssets();
                log.AppendLine("Copied Art → Resources " + ResLibPath);
            }

            // tip: fix-architect-pool-load-list — OnLoad passes refresh:false (Refresh before SessionState gate = loop).
            if (refresh) AssetDatabase.Refresh();
            log.AppendLine("libs=" + libs + " clearedSlots≈" + clearedSlots + " deletedPlaceholderTex=" + deletedTex);
            if (spliced.Count == 0)
                log.AppendLine("Library empty of splices — pews use solid color (NOT Pose_/Outfit_ shapes). Save Splices Tab 1.");
            else
                log.AppendLine("Pew library uses Spliced/Sprite only. New Game → body=<spliced> outfit=NULL.");
        }
        catch (Exception ex)
        {
            log.AppendLine("WIPE ERROR: " + ex.Message);
            Debug.LogWarning("[DemonKnight] WipeModularPaperdollAssets: " + ex.Message);
        }

        LastWipeReport = log.ToString().TrimEnd();
        return LastWipeReport;
    }

    public static string WipeStatusForDiagnose()
    {
        int outfits = 0, heads = 0, poses = 0, legacyClips = 0, placeholders = 0;
        try
        {
            var res = AssetDatabase.LoadMainAssetAtPath(ResLibPath);
            if (res == null)
                return "Modular wipe status: Resources library MISSING\nLast wipe: " + LastWipeReport;
            var so = new SerializedObject(res);
            poses = CountFilledArray(so.FindProperty("basePoses"));
            outfits = CountFilledArray(so.FindProperty("outfits"));
            heads = CountFilledHeads(so.FindProperty("heads"));
            legacyClips = CountLegacyAnimClips(so.FindProperty("animClips"));
            placeholders = CountPlaceholderBasePoses(so.FindProperty("basePoses"));
        }
        catch (Exception ex)
        {
            return "Modular wipe status: ERROR " + ex.Message + "\nLast wipe: " + LastWipeReport;
        }

        string ok = (outfits == 0 && heads == 0 && legacyClips == 0 && placeholders == 0)
            ? "CLEAN"
            : "DIRTY (Pose_/Outfit_/Head_ residue)";
        return "Modular wipe status: " + ok + " — splicedSprites=" + poses + " outfits=" + outfits
               + " heads=" + heads + " legacyClips=" + legacyClips + " placeholderPoses=" + placeholders + "\n"
               + "Last wipe: " + LastWipeReport;
    }

    static List<Sprite> LoadSplicedSprites()
    {
        var list = new List<Sprite>();
        if (!AssetDatabase.IsValidFolder(SplicedFolder)) return list;
        string[] guids = AssetDatabase.FindAssets("t:Sprite", new[] { SplicedFolder });
        var seen = new HashSet<string>();
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            if (!seen.Add(path)) continue;
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sp == null) continue;
            if (IsPlaceholderName(sp.name)) continue;
            list.Add(sp);
        }
        list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        return list;
    }

    public static bool IsPlaceholderName(string name)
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

    static int WipeLibraryObject(UnityEngine.Object obj, List<Sprite> spliced)
    {
        int n = 0;
        var so = new SerializedObject(obj);
        n += ClearSpriteArray(so.FindProperty("outfits"));
        n += ClearHeadArray(so.FindProperty("heads"));
        n += ClearSpriteArray(so.FindProperty("props"));
        n += StripLegacyAnimClips(so.FindProperty("animClips"));

        var poses = so.FindProperty("basePoses");
        if (poses != null && poses.isArray)
        {
            if (spliced != null && spliced.Count > 0)
            {
                poses.arraySize = spliced.Count;
                for (int i = 0; i < spliced.Count; i++)
                    poses.GetArrayElementAtIndex(i).objectReferenceValue = spliced[i];
                n += spliced.Count;
            }
            else
            {
                for (int i = 0; i < poses.arraySize; i++)
                {
                    var sp = poses.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
                    if (sp != null && IsPlaceholderName(sp.name))
                    {
                        poses.GetArrayElementAtIndex(i).objectReferenceValue = null;
                        n++;
                    }
                }
                bool any = false;
                for (int i = 0; i < poses.arraySize; i++)
                    if (poses.GetArrayElementAtIndex(i).objectReferenceValue != null) { any = true; break; }
                if (!any) poses.arraySize = 0;
            }
        }

        so.ApplyModifiedPropertiesWithoutUndo();
        return n;
    }

    static int ClearSpriteArray(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int had = 0;
        for (int i = 0; i < prop.arraySize; i++)
            if (prop.GetArrayElementAtIndex(i).objectReferenceValue != null) had++;
        prop.arraySize = 0;
        return had;
    }

    static int ClearHeadArray(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int had = 0;
        for (int i = 0; i < prop.arraySize; i++)
        {
            var sp = prop.GetArrayElementAtIndex(i)?.FindPropertyRelative("sprite");
            if (sp != null && sp.objectReferenceValue != null) had++;
        }
        prop.arraySize = 0;
        return had;
    }

    static int StripLegacyAnimClips(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int removed = 0;
        for (int i = prop.arraySize - 1; i >= 0; i--)
        {
            var cat = prop.GetArrayElementAtIndex(i)?.FindPropertyRelative("category");
            string c = cat != null ? cat.stringValue : "";
            if (string.Equals(c, "Sprite", StringComparison.OrdinalIgnoreCase)) continue;
            prop.DeleteArrayElementAtIndex(i);
            removed++;
        }
        return removed;
    }

    static int CountFilledArray(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int n = 0;
        for (int i = 0; i < prop.arraySize; i++)
            if (prop.GetArrayElementAtIndex(i).objectReferenceValue != null) n++;
        return n;
    }

    static int CountFilledHeads(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int n = 0;
        for (int i = 0; i < prop.arraySize; i++)
        {
            var sp = prop.GetArrayElementAtIndex(i)?.FindPropertyRelative("sprite");
            if (sp != null && sp.objectReferenceValue != null) n++;
        }
        return n;
    }

    static int CountLegacyAnimClips(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int n = 0;
        for (int i = 0; i < prop.arraySize; i++)
        {
            var cat = prop.GetArrayElementAtIndex(i)?.FindPropertyRelative("category");
            string c = cat != null ? cat.stringValue : "";
            if (!string.Equals(c, "Sprite", StringComparison.OrdinalIgnoreCase)) n++;
        }
        return n;
    }

    static int CountPlaceholderBasePoses(SerializedProperty prop)
    {
        if (prop == null || !prop.isArray) return 0;
        int n = 0;
        for (int i = 0; i < prop.arraySize; i++)
        {
            var sp = prop.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
            if (sp != null && IsPlaceholderName(sp.name)) n++;
        }
        return n;
    }

    static int DeleteMatchingTextures(string folder, string namePrefix)
    {
        if (!AssetDatabase.IsValidFolder(folder)) return 0;
        int n = 0;
        string[] guids = AssetDatabase.FindAssets(namePrefix, new[] { folder });
        foreach (string g in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(g);
            string file = Path.GetFileName(path);
            if (file == null || !file.StartsWith(namePrefix, StringComparison.OrdinalIgnoreCase)) continue;
            if (AssetDatabase.DeleteAsset(path)) n++;
        }
        return n;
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

    static bool IsTiny404(string body)
    {
        if (string.IsNullOrEmpty(body)) return true;
        if (body.Length >= 512) return false;
        string t = body.TrimStart();
        return t.StartsWith("404", StringComparison.Ordinal)
               || t.IndexOf("404: Not Found", StringComparison.OrdinalIgnoreCase) >= 0
               || t.StartsWith("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
               || t.StartsWith("<html", StringComparison.OrdinalIgnoreCase);
    }

    static string TryResolveTipSha()
    {
        try
        {
            using var wc = new WebClient();
            wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
            wc.Headers.Add("User-Agent", "DemonKnight-PackageVersion-OnLoad/" + Id);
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

    static string DownloadTip(string rel, string tip)
    {
        string bust = "t=" + DateTime.UtcNow.Ticks;
        string[] shas = { tip, "main", HardTipSha };
        Exception last = null;
        foreach (string sha in shas)
        {
            if (string.IsNullOrEmpty(sha)) continue;
            string[] urls =
            {
                RawBase + sha + "/" + rel + "?" + bust,
                RawBase + sha + "/" + rel,
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + sha + "/" + rel + "?" + bust,
            };
            foreach (string url in urls)
            {
                try
                {
                    using var wc = new WebClient();
                    wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                    wc.Headers.Add("User-Agent", "DemonKnight-PackageVersion-OnLoad/" + Id);
                    wc.Headers.Add("Cache-Control", "no-cache, no-store");
                    string body = wc.DownloadString(url);
                    if (IsTiny404(body) || body.Length <= 80) { last = new Exception("tiny"); continue; }
                    if (rel.EndsWith("DemonKnightPackageVersion.cs", StringComparison.OrdinalIgnoreCase)
                        && body.IndexOf("Id = \"architect-breakglass-hosts\"", StringComparison.Ordinal) >= 0)
                    {
                        last = new Exception("skip breakglass PackageVersion");
                        continue;
                    }
                    return body;
                }
                catch (Exception ex) { last = ex; }
            }
        }
        throw last ?? new Exception("download failed " + rel);
    }
}

// ===== DemonKnightAutoRepairGate LIVE HERE (MustRestore / ForceOverwrite host) =====
// tip: force-autorepair-gate-embed — embed in PackageVersion so stale Sync Force Delete
// cannot wipe the type before MustRestore (standalone → stub; callers stay CS0103-free).
/// <summary>
/// tip: force-autorepair-gate-embed — central kill-switch for TipEscape / HardWrite / Remap / Ensure
/// auto-repair. Never writes .cs / .meta / .asset from EditorUpdate.
/// Auto-repair stays OFF until scripts finish compiling AND
/// (Arthurian → Diagnose one-shot OR first idle 10s post-compile).
/// SoftPromote Persist lifecycle paths also consult TipMismatch.
/// </summary>
public static class DemonKnightAutoRepairGate
{
    public const string TipId = "force-autorepair-gate-embed";

    const string ArmedKey = "DemonKnight.AutoRepair.Armed." + TipId;
    const string IdleArmedKey = "DemonKnight.AutoRepair.IdleArmed." + TipId;
    const string WatchingKey = "DemonKnight.AutoRepair.Watching." + TipId;
    const string CompileEndTicksKey = "DemonKnight.AutoRepair.CompileEndTicks." + TipId;

    const double IdleSeconds = 10.0;

    static bool s_updateHooked;
    static bool s_wasBusy = true;

    /// <summary>True while Unity is compiling or importing — never auto-repair.</summary>
    public static bool ScriptsBusy =>
        EditorApplication.isCompiling || EditorApplication.isUpdating;

    /// <summary>
    /// Armed by Diagnose menu, or by first uninterrupted 10s idle after compile finishes.
    /// </summary>
    public static bool IsArmed =>
        SessionState.GetBool(ArmedKey, false) || SessionState.GetBool(IdleArmedKey, false);

    /// <summary>
    /// Auto TipEscape / HardWrite / Remap / Ensure may run only when idle AND armed.
    /// Manual menus may still call repair helpers when !ScriptsBusy (they arm first).
    /// </summary>
    public static bool AutoRepairAllowed => !ScriptsBusy && IsArmed;

    /// <summary>Compiled vs disk tip Id mismatch — SoftPromote lifecycle must no-op.</summary>
    public static bool TipMismatch()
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

    /// <summary>Arthurian → Diagnose one-shot unlock (also clears TipEscape session gates).</summary>
    public static void ArmFromDiagnose()
    {
        SessionState.SetBool(ArmedKey, true);
        SessionState.SetBool(IdleArmedKey, true);
        Debug.Log(
            "[DemonKnight] AutoRepair ARMED by Diagnose (tip " + TipId
            + ") — TipEscape/HardWrite/Remap/Ensure may run once idle.");
    }

    /// <summary>Manual Escape / Remap / Ensure menus arm the gate (user intent).</summary>
    public static void ArmFromManualMenu(string reason)
    {
        SessionState.SetBool(ArmedKey, true);
        SessionState.SetBool(IdleArmedKey, true);
        Debug.Log("[DemonKnight] AutoRepair ARMED by menu (" + reason + ") — tip " + TipId);
    }

    [InitializeOnLoadMethod]
    static void HookIdleWatcher()
    {
        // NEVER write files from this hook — only SessionState timestamps / arm flags.
        if (s_updateHooked) return;
        s_updateHooked = true;
        s_wasBusy = true;
        EditorApplication.update += TickIdleWatcher;
        if (!SessionState.GetBool(WatchingKey, false))
        {
            SessionState.SetBool(WatchingKey, true);
            // Fresh domain: treat as busy until we observe a clear idle stretch.
            SessionState.SetString(CompileEndTicksKey, "0");
        }
    }

    static void TickIdleWatcher()
    {
        bool busy = ScriptsBusy;
        if (busy)
        {
            if (!s_wasBusy)
                SessionState.SetString(CompileEndTicksKey, "0");
            s_wasBusy = true;
            return;
        }

        if (s_wasBusy)
        {
            // Transition compile/import → idle.
            s_wasBusy = false;
            SessionState.SetString(
                CompileEndTicksKey,
                DateTime.UtcNow.Ticks.ToString(System.Globalization.CultureInfo.InvariantCulture));
            return;
        }

        if (IsArmed) return;

        string ticksStr = SessionState.GetString(CompileEndTicksKey, "0");
        if (!long.TryParse(ticksStr, System.Globalization.NumberStyles.Integer,
                System.Globalization.CultureInfo.InvariantCulture, out long ticks)
            || ticks <= 0)
            return;

        double elapsed = (DateTime.UtcNow - new DateTime(ticks, DateTimeKind.Utc)).TotalSeconds;
        if (elapsed < IdleSeconds) return;

        SessionState.SetBool(IdleArmedKey, true);
        Debug.Log(
            "[DemonKnight] AutoRepair ARMED after " + IdleSeconds
            + "s idle post-compile (tip " + TipId + ").");
    }
}

#endif
