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
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — WaveLossGold is 0; SoftPromote Persist untouched.
using System;
using System.Collections.Generic;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Downloads-safe bridge so callers compile even when Sync only partially
    /// refreshed GameLoopManager / SomersetChurchUI / BattlefieldVisualizer.
    /// Prefer real members via reflection; fall back where possible.
    /// </summary>
    public static class DemonKnightCompatApi
    {
        public const int WaveVictoryGold = 200;
        /// <summary>tip: no-gold-on-wipe — a lost or wiped wave pays no consolation gold.</summary>
        public const int WaveLossGold = 0;
        /// <summary>tip: survive-wave-gold — +20g per living marcher at wave end on a won wave.</summary>
        public const int SurvivorBountyGold = 20;

        const BindingFlags InstancePublic =
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        const BindingFlags StaticPublic =
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        public static GameLoopManager ResolveLoop()
        {
            if (GameLoopManager.Instance != null) return GameLoopManager.Instance;
            // Prefer GameLoopManager.Resolve when present (current package).
            try
            {
                var m = typeof(GameLoopManager).GetMethod("Resolve", StaticPublic, null, Type.EmptyTypes, null);
                if (m != null && m.ReturnType == typeof(GameLoopManager))
                {
                    var resolved = m.Invoke(null, null) as GameLoopManager;
                    if (resolved != null) return resolved;
                }
            }
            catch { /* fall through */ }
            return UnityEngine.Object.FindFirstObjectByType<GameLoopManager>();
        }

        public static void AutosaveWarband(GameLoopManager loop = null, int playerGold = -1)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            // GameLoopManager only declares AutosaveWarband(int) — never a 0-arg overload.
            // Always invoke with int so reflection matches (default -1 resolves gold inside).
            if (TryInvoke(loop, "AutosaveWarband", playerGold)) return;
            try
            {
                WarbandAutosave.SaveFromLoop(loop, playerGold);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] AutosaveWarband fallback failed: " + ex.Message
                    + " — Sync GameLoopManager.cs / WarbandAutosave.cs.");
            }
        }

        public static void EnsureDisbandedAfterWave(
            GameLoopManager loop = null,
            HashSet<string> deadUnitIds = null,
            bool? waveWon = null)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            if (TryInvokeOverload(loop, "EnsureDisbandedAfterWave", deadUnitIds, waveWon)) return;
            if (TryInvoke(loop, "EnsureDisbandedAfterWave")) return;
            Debug.LogWarning("[DemonKnight] EnsureDisbandedAfterWave missing — Sync GameLoopManager.cs.");
        }

        /// <summary>Repopulate pews after nuclear disband (private RefreshTownAfterDisband).</summary>
        public static void RefreshTownAfterDisband(GameLoopManager loop = null)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            if (TryInvoke(loop, "RefreshTownAfterDisband")) return;
            try
            {
                var church = loop.ResolveChurchUI()
                             ?? UnityEngine.Object.FindFirstObjectByType<SomersetChurchUI>();
                if (church != null && loop.currentTownPool != null)
                    church.PopulatePews(loop.currentTownPool);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] RefreshTownAfterDisband fallback failed: " + ex.Message);
            }
        }

        /// <summary>WaveVictory: map surviving combat unitIDs → canonical veteranRank.</summary>
        public static void AwardWaveVictoryVeteranRanks(
            GameLoopManager loop,
            HashSet<string> survivingUnitIds)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            if (TryInvoke(loop, "AwardWaveVictoryVeteranRanks", survivingUnitIds)) return;
            Debug.LogWarning("[DemonKnight] AwardWaveVictoryVeteranRanks missing — Sync GameLoopManager.cs.");
        }

        public static void RedrawVeteranStarIcons(GameLoopManager loop = null)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            if (TryInvoke(loop, "RedrawVeteranStarIcons")) return;
            RefreshTownAfterDisband(loop);
        }

        public static void SetMustDisband(GameLoopManager loop, bool value)
        {
            loop ??= ResolveLoop();
            if (loop == null) return;
            var f = typeof(GameLoopManager).GetField("mustDisbandPartyAfterCurrentWave", InstancePublic);
            if (f != null) f.SetValue(loop, value);
        }

        public static void ChurchEnsureDiceHudAndHidden(Component church = null)
        {
            church ??= FindChurch();
            TryInvoke(church, "EnsureDiceHudAndHidden");
            TryInvoke(church, "ForceNamedTavernDicePanelsInactive");
        }

        public static void ChurchForceNamedTavernDicePanelsInactive(Component church = null)
        {
            church ??= FindChurch();
            TryInvoke(church, "ForceNamedTavernDicePanelsInactive");
        }

        public static void ChurchRewireMarch(Component church = null)
        {
            church ??= FindChurch();
            if (!TryInvoke(church, "RewireMarchButton"))
                Debug.LogWarning("[DemonKnight] RewireMarchButton missing — Sync SomersetChurchUI.cs.");
        }

        public static void ChurchRewireDossierActions(Component church = null)
        {
            church ??= FindChurch();
            if (!TryInvoke(church, "RewireDossierActionButtons"))
                Debug.LogWarning("[DemonKnight] RewireDossierActionButtons missing — Sync SomersetChurchUI.cs.");
        }

        public static void ChurchInvokeMediate(Component church = null)
        {
            church ??= FindChurch();
            if (!TryInvoke(church, "Mediate"))
                Debug.LogWarning("[DemonKnight] Mediate missing — Sync SomersetChurchUI.cs.");
        }

        public static void EnsureCodexScrollViewport(Transform codexRoot)
        {
            if (codexRoot == null) return;
            if (TryInvokeStatic(typeof(SomersetChurchUI), "EnsureCodexScrollViewport", codexRoot)) return;
            Debug.LogWarning("[DemonKnight] EnsureCodexScrollViewport missing — Sync SomersetChurchUI.cs.");
        }

        public static void ApplyFullWidthColumnCodexLayout(Transform recipeList)
        {
            if (recipeList == null) return;
            if (TryInvokeStatic(typeof(SomersetChurchUI), "ApplyFullWidthColumnCodexLayout", recipeList)) return;
            // Older church builds only had the two-column name (now an alias).
            if (TryInvokeStatic(typeof(SomersetChurchUI), "ApplyTwoColumnCodexLayout", recipeList)) return;
            Debug.LogWarning("[DemonKnight] ApplyFullWidthColumnCodexLayout missing — Sync SomersetChurchUI.cs.");
        }

        /// <summary>Compat alias — older callers / Sync hosts.</summary>
        public static void ApplyTwoColumnCodexLayout(Transform recipeList)
            => ApplyFullWidthColumnCodexLayout(recipeList);

        public static void UpdateWarbandHudLabel(Component church = null)
        {
            church ??= FindChurch();
            if (TryInvoke(church, "UpdateWarbandHudLabel")) return;
            ApplyWarbandHudLabelFallback();
        }

        public static void RefreshWarbandPanel(Component church = null)
        {
            church ??= FindChurch();
            TryInvoke(church, "RefreshWarbandPanel");
        }

        public static void FlashMarchBlocked(Component church, string reason)
        {
            if (church == null) church = FindChurch();
            if (TryInvoke(church, "FlashMarchBlocked", reason)) return;
            ApplyFlashMarchBlockedFallback(church, reason);
        }

        public static void PrepareBattlefield()
        {
            var viz = BattlefieldVisualizer.Instance
                      ?? UnityEngine.Object.FindFirstObjectByType<BattlefieldVisualizer>();
            if (viz == null)
            {
                Debug.LogWarning("[DemonKnight] BattlefieldVisualizer missing — March continues without arena bind.");
                return;
            }
            // tip: fight-video-after-march — bind or create the arena before ApplyVideoBackground.
            BattlefieldVisualizer.EnsureBattlefieldArena();
            if (!TryInvoke(viz, "ResolveArenaBindings"))
                Debug.LogWarning("[DemonKnight] ResolveArenaBindings missing — Sync BattlefieldVisualizer.cs.");
            if (!TryInvoke(viz, "ApplyBackgroundArt"))
                Debug.LogWarning("[DemonKnight] ApplyBackgroundArt missing — Sync BattlefieldVisualizer.cs.");
            if (!TryInvoke(viz, "ApplyVideoBackground"))
                Debug.LogWarning("[DemonKnight] ApplyVideoBackground missing — Sync BattlefieldVisualizer.cs.");
        }

        /// <summary>
        /// Soft-bind the wave boss portrait next to NightText. Compiles even when
        /// WaveBossHudView.cs has not landed yet (Force Sync ScriptPaths is compiled in-memory).
        /// </summary>
        public static void RefreshWaveBossHud(TextMeshProUGUI nightText, int wave)
        {
            if (nightText == null) return;
            try
            {
                Type t = Type.GetType("ArthurianAutobattler.WaveBossHudView, Assembly-CSharp")
                         ?? Type.GetType("ArthurianAutobattler.WaveBossHudView");
                if (t == null) return;
                MethodInfo ensure = t.GetMethod("EnsureNearNightText", StaticPublic, null,
                    new[] { typeof(TextMeshProUGUI) }, null);
                if (ensure == null) return;
                object hud = ensure.Invoke(null, new object[] { nightText });
                if (hud == null) return;
                MethodInfo refresh = hud.GetType().GetMethod("Refresh", InstancePublic, null,
                    new[] { typeof(int) }, null);
                refresh?.Invoke(hud, new object[] { Mathf.Max(1, wave) });
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] RefreshWaveBossHud soft-call failed: " + ex.Message
                    + " — Force Sync again after compile so WaveBossHudView.cs lands.");
            }
        }

        static Component FindChurch()
        {
            return (Component)UnityEngine.Object.FindFirstObjectByType<SomersetChurchUI>()
                   ?? UnityEngine.Object.FindFirstObjectByType<ChurchStageUIController>();
        }

        static bool TryInvokeStatic(Type type, string methodName, params object[] args)
        {
            if (type == null) return false;
            try
            {
                MethodInfo method = args == null || args.Length == 0
                    ? type.GetMethod(methodName, StaticPublic, null, Type.EmptyTypes, null)
                    : type.GetMethod(methodName, StaticPublic, null, ArgTypes(args), null);
                if (method == null) return false;
                method.Invoke(null, args == null || args.Length == 0 ? null : args);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DemonKnight] Compat static invoke {methodName} failed: {ex.Message}");
                return false;
            }
        }

        static bool TryInvokeOverload(object target, string methodName, HashSet<string> deadIds, bool? waveWon)
        {
            if (target == null) return false;
            try
            {
                foreach (var method in target.GetType().GetMethods(InstancePublic))
                {
                    if (method.Name != methodName) continue;
                    var ps = method.GetParameters();
                    if (ps.Length == 2
                        && typeof(HashSet<string>).IsAssignableFrom(ps[0].ParameterType)
                        && (ps[1].ParameterType == typeof(bool?) || ps[1].ParameterType == typeof(Nullable<bool>)))
                    {
                        method.Invoke(target, new object[] { deadIds, waveWon });
                        return true;
                    }
                    if (ps.Length == 0)
                    {
                        method.Invoke(target, null);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DemonKnight] Compat overload {methodName} failed: {ex.Message}");
            }
            return false;
        }

        static bool TryInvoke(object target, string methodName, params object[] args)
        {
            if (target == null) return false;
            try
            {
                Type t = target.GetType();
                MethodInfo method = null;
                while (t != null && method == null)
                {
                    method = args == null || args.Length == 0
                        ? t.GetMethod(methodName, InstancePublic, null, Type.EmptyTypes, null)
                        : t.GetMethod(methodName, InstancePublic, null, ArgTypes(args), null);
                    t = t.BaseType;
                }
                if (method == null) return false;
                method.Invoke(target, args == null || args.Length == 0 ? null : args);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DemonKnight] Compat invoke {methodName} failed: {ex.Message}");
                return false;
            }
        }

        static Type[] ArgTypes(object[] args)
        {
            var types = new Type[args.Length];
            for (int i = 0; i < args.Length; i++)
                types[i] = args[i] != null ? args[i].GetType() : typeof(object);
            return types;
        }

        static void ApplyWarbandHudLabelFallback()
        {
            int count = GameLoopManager.Instance != null
                ? GameLoopManager.Instance.recruitedParty.Count
                : 0;
            string label = $"Warband ({count})";
            foreach (var tmp in UnityEngine.Object.FindObjectsByType<TextMeshProUGUI>(FindObjectsSortMode.None))
            {
                if (tmp == null) continue;
                var btn = tmp.GetComponentInParent<Button>();
                if (btn == null) continue;
                string n = btn.gameObject.name;
                if (n.IndexOf("Warband", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Party", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    tmp.text = label;
                    return;
                }
            }
        }

        static void ApplyFlashMarchBlockedFallback(Component church, string reason)
        {
            Debug.LogWarning($"[DemonKnight] {reason}");
            if (church == null) return;
            foreach (var tmp in church.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (tmp == null) continue;
                string n = tmp.gameObject.name;
                if (n.IndexOf("Dialogue", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Dossier", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    tmp.text = $"<color=#FF6666>{reason}</color>";
                    return;
                }
            }
        }
    }
}
