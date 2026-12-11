#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

/// <summary>
/// tip: force-compile-thrash-kill — central kill-switch for TipEscape / HardWrite / Remap / Ensure
/// auto-repair. Never writes .cs / .meta / .asset from EditorUpdate.
/// Auto-repair stays OFF until scripts finish compiling AND
/// (Arthurian → Diagnose one-shot OR first idle 10s post-compile).
/// SoftPromote Persist lifecycle paths also consult TipMismatch.
/// </summary>
public static class DemonKnightAutoRepairGate
{
    public const string TipId = "force-compile-thrash-kill";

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
