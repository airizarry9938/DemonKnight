#if UNITY_EDITOR
using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Menu-less tip recovery when Arthurian menus vanish (Editor compile broken / TipEscape missing).
/// Zero deps on TipEscape / Sync types so THIS file can still compile and HardWrite the 4 critical hosts
/// from raw@main. SoftPromote Persist tip strings untouched.
/// tip: arthurian-menu-recovery
/// </summary>
public static class DemonKnightMenuLessBootstrap
{
    public const string TipPackageId = "arthurian-menu-recovery";
    const string Repo = "airizarry9938/DemonKnight";
    const string RawBase = "https://raw.githubusercontent.com/" + Repo + "/";
    const string SessionGate = "DemonKnight.MenuLess.OnLoadDone." + TipPackageId;
    const string PrefsOkKey = "DemonKnight.MenuLess.LastOk." + TipPackageId;
    /// <summary>Updated to feature SHA after first push (HardTip pin). SoftPromote Persist untouched.</summary>
    public const string HardTipSha = "140d9b6af47c6082b736cc2c66c6a7024530991d";

    /// <summary>Critical hosts restored without needing Arthurian menu already present.</summary>
    public static readonly string[] MenuRecoveryCorePaths =
    {
        "Assets/Scripts/UI/MainMenuUI.cs",
        "Assets/Scripts/Systems/GameLoopManager.cs",
        "Assets/Editor/ArthurianSyncFromGitHub.cs",
        "Assets/Editor/DemonKnightTipEscape.cs",
        "Assets/Editor/DemonKnightMenuLessBootstrap.cs",
    };

    /// <summary>
    /// Always available under Arthurian even when TipEscape.cs fails to compile.
    /// SoftPromote Persist untouched.
    /// </summary>
    [MenuItem("Arthurian/!!! Menu-less Tip Recovery (arthurian-menu-recovery)", false, 1)]
    public static void MenuRecoveryMenu()
    {
        SessionState.EraseBool(SessionGate);
        string report = HardWriteMenuRecoveryCoreFromMain(force: true);
        EditorUtility.DisplayDialog(
            "Menu-less Tip Recovery",
            report + "\n\nWait for compile spinner → Arthurian menu should return.\n"
            + "Then: Force Delete+Sync ALL Scripts once.\n"
            + "Diagnose must show: " + TipPackageId,
            "OK");
    }

    /// <summary>
    /// tip: arthurian-menu-recovery — InitializeOnLoad ONLY when menu recovery is needed.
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

        if (!File.Exists(tipEsc) || !File.Exists(sync) || !File.Exists(mm) || !File.Exists(gl) || !File.Exists(boot))
            return true;

        string tipBody = File.ReadAllText(tipEsc);
        string syncBody = File.ReadAllText(sync);
        string mmBody = File.ReadAllText(mm);
        string glBody = File.ReadAllText(gl);
        string bootBody = File.ReadAllText(boot);

        if (tipBody.Length < 20000
            || tipBody.IndexOf("EscapeNow", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("HardWriteEnsureTipEscapePairFromMainLocal", StringComparison.Ordinal) < 0
            || tipBody.IndexOf("HardWriteMenuRecoveryCoreFromMainLocal", StringComparison.Ordinal) < 0
            || tipBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            return true;

        if (syncBody.Length < 20000
            || syncBody.IndexOf("StripHostsHardWriteAllowed", StringComparison.Ordinal) < 0
            || syncBody.IndexOf("ForceOverwriteTipLadderFromMain", StringComparison.Ordinal) < 0
            || syncBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            return true;

        if (!MainMenuFullOk(mmBody) || !GameLoopFullOk(glBody))
            return true;

        if (bootBody.IndexOf(TipPackageId, StringComparison.Ordinal) < 0
            || bootBody.IndexOf("HardWriteMenuRecoveryCoreFromMain", StringComparison.Ordinal) < 0)
            return true;

        return false;
    }

    /// <summary>
    /// HardWrite TipEscape + Sync + MainMenuUI + GameLoop (+ self) from tip/main.
    /// SoftPromote Persist tip strings untouched.
    /// </summary>
    public static string HardWriteMenuRecoveryCoreFromMain(bool force)
    {
        var log = new StringBuilder();
        log.AppendLine("MenuLess Tip Recovery → " + TipPackageId + " (raw tip/main)");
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
                why = "GameLoop not FULL (EnsureExists/StageParallax)";
                return false;
            }
            return true;
        }
        if (rel.EndsWith("ArthurianSyncFromGitHub.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("StripHostsHardWriteAllowed", StringComparison.Ordinal) < 0
                || body.IndexOf("ForceOverwriteTipLadderFromMain", StringComparison.Ordinal) < 0)
            {
                why = "Sync missing TipLadder / StripHosts APIs";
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
        if (rel.EndsWith("DemonKnightMenuLessBootstrap.cs", StringComparison.OrdinalIgnoreCase))
        {
            if (body.IndexOf("HardWriteMenuRecoveryCoreFromMain", StringComparison.Ordinal) < 0
                || body.IndexOf(TipPackageId, StringComparison.Ordinal) < 0)
            {
                why = "MenuLessBootstrap not tip-shaped";
                return false;
            }
            return true;
        }
        return true;
    }

    static bool MainMenuFullOk(string body)
    {
        return !string.IsNullOrEmpty(body) && body.Length >= 20000
            && body.IndexOf("public static void EnsureEventSystem", StringComparison.Ordinal) >= 0
            && body.IndexOf("public void HandleEscapeKey", StringComparison.Ordinal) >= 0
            && body.IndexOf("public void ToggleMenu", StringComparison.Ordinal) >= 0
            && body.IndexOf("BeginFreshCampaign", StringComparison.Ordinal) >= 0
            && body.IndexOf("GameLoopManager.EnsureExists", StringComparison.Ordinal) >= 0;
    }

    static bool GameLoopFullOk(string body)
    {
        return !string.IsNullOrEmpty(body) && body.Length >= 50000
            && body.IndexOf("public static GameLoopManager EnsureExists", StringComparison.Ordinal) >= 0
            && body.IndexOf("class StageParallaxController", StringComparison.Ordinal) >= 0
            && body.IndexOf("DA-59 EMBEDDED StageParallaxController", StringComparison.Ordinal) >= 0;
    }

    static string TryResolveTipSha()
    {
        try
        {
            using (var wc = new WebClient())
            {
                wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                wc.Headers.Add("User-Agent", "DemonKnight-MenuLess/" + TipPackageId);
                wc.Headers.Add("Accept", "application/vnd.github.v3.sha");
                string sha = wc.DownloadString("https://api.github.com/repos/" + Repo + "/commits/main");
                if (!string.IsNullOrEmpty(sha))
                {
                    sha = sha.Trim().Trim('"');
                    if (sha.Length >= 7 && sha.Length <= 40) return sha;
                }
            }
        }
        catch { /* fall through */ }
        return null;
    }

    static string DownloadRaw(string rel, string tipOrMain)
    {
        Exception last = null;
        var refs = new System.Collections.Generic.List<string>();
        if (!string.IsNullOrEmpty(tipOrMain)) refs.Add(tipOrMain);
        if (!string.IsNullOrEmpty(HardTipSha) && HardTipSha.Length >= 7
            && !refs.Exists(s => string.Equals(s, HardTipSha, StringComparison.OrdinalIgnoreCase)))
            refs.Add(HardTipSha);
        refs.Add("main");
        foreach (string r in refs)
        {
            if (string.IsNullOrEmpty(r)) continue;
            string[] urls =
            {
                "https://cdn.jsdelivr.net/gh/" + Repo + "@" + r + "/" + rel.Replace('\\', '/'),
                RawBase + r + "/" + rel.Replace('\\', '/'),
            };
            foreach (string url in urls)
            {
                try
                {
                    using (var wc = new WebClient())
                    {
                        wc.CachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                        wc.Headers.Add("User-Agent", "DemonKnight-MenuLess/" + TipPackageId);
                        string body = wc.DownloadString(url);
                        if (!string.IsNullOrEmpty(body) && !LooksTiny404(body)
                            && CoreBodyOk(rel, body, out _))
                            return body;
                    }
                }
                catch (Exception ex) { last = ex; }
            }
        }
        throw last ?? new Exception("download failed " + rel);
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
}
#endif
