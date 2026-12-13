// tip: safe-mode-cs0260-escape — asmdef-isolated Safe Mode CS0260 escape.
// Compiles WITHOUT Assembly-CSharp (no ArthurianAutobattler types). Uses System.IO only
// so it can load while GameDataTypes + thin Character* partials are CS0260-broken.
// SoftPromote Persist tip strings untouched.
using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Safe Mode / broken-compile escape for CS0260 CharacterDefinition / CharacterDatabase.
/// Runs from DemonKnight.SafeModeEscape asmdef (no Assembly-CSharp reference).
/// </summary>
[InitializeOnLoad]
public static class DemonKnightSafeModeCs0260Escape
{
    public const string TipId = "safe-mode-cs0260-escape";
    const string SessionGate = "DemonKnight.SafeModeCs0260Escape.Done." + TipId;

    static DemonKnightSafeModeCs0260Escape()
    {
        EditorApplication.delayCall += RunOnce;
    }

    [MenuItem("DemonKnight Safe Mode/Escape CS0260 (Character* / GDT)", false, 0)]
    public static void MenuEscape()
    {
        SessionState.EraseBool(SessionGate);
        int n = EscapeNow(force: true);
        EditorUtility.DisplayDialog(
            "Safe Mode CS0260 Escape",
            n > 0
                ? ("Wrote " + n + " file(s). Wait for compile / exit Safe Mode, then Arthurian → Force Delete+Sync ALL Scripts.\nDiagnose tip: " + TipId)
                : ("No writes needed (GDT already partial Character* / named stubs safe).\nDiagnose tip: " + TipId),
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
            int n = EscapeNow(force: false);
            if (n > 0)
            {
                Debug.LogWarning(
                    "[DemonKnight] SafeModeCs0260Escape HardWrote " + n
                    + " file(s) (tip " + TipId + "). Exit Safe Mode → Force Delete+Sync.");
                AssetDatabase.Refresh();
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[DemonKnight] SafeModeCs0260Escape: " + ex.Message);
        }
    }

    /// <summary>
    /// 1) If GDT missing partial Character* AND named Character* declare types → strip named decls.
    /// 2) Inject `partial` into GDT via regex (offline, no CDN).
    /// 3) If GDT now partial AND named files lack thin partials → restore thin partial MonoScripts.
    /// </summary>
    public static int EscapeNow(bool force)
    {
        string root = Directory.GetParent(Application.dataPath)!.FullName;
        int touched = 0;
        string gdtPath = Path.Combine(root, "Assets", "Scripts", "Data", "GameDataTypes.cs");
        string namedDb = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDatabase.cs");
        string namedDef = Path.Combine(root, "Assets", "Scripts", "Data", "CharacterDefinition.cs");

        bool gdtPartial = GdtHasPartials(gdtPath);
        bool namedRisk = DeclaresType(namedDb, "CharacterDatabase") || DeclaresType(namedDef, "CharacterDefinition");

        // Nuclear Safe Mode escape: strip named class decls so non-partial GDT alone compiles.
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

        // Offline inject partial into GDT (enter-church 3888/4031 belt).
        if (File.Exists(gdtPath) && !GdtHasPartials(gdtPath))
        {
            if (InjectGdtPartials(gdtPath)) touched++;
        }

        gdtPartial = GdtHasPartials(gdtPath);

        // After GDT is partial, restore thin named MonoScripts for classic m_Script binding.
        if (gdtPartial)
        {
            if (WriteThinPartial(namedDb, "CharacterDatabase")) touched++;
            if (WriteThinPartial(namedDef, "CharacterDefinition")) touched++;
        }

        return touched;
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
            && next.IndexOf("hard-gdt-partial-seal", StringComparison.Ordinal) < 0)
        {
            const string mark =
                "    // tip: safe-mode-cs0260-escape — GDT Character* embeds MUST stay partial (CS0260 belt).\n";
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
            Debug.LogWarning("[DemonKnight] SafeModeCs0260Escape write fail " + path + ": " + ex.Message);
            return false;
        }
    }
}
