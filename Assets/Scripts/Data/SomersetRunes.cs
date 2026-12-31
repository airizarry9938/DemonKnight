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
// tip: architect-ui-playmode-apply — Force Delete must never wipe this type file; callers CS0103/CS0246 if it is gone.
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Soft bridge to optional managers (Merlin runes, Sin, Pacts, Relics) so the project
    /// compiles even when those scripts were never copied into the Unity folder.
    /// Missing managers → safe defaults (no rune, no sin, no pact, no relic).
    /// </summary>
    public static class SomersetRunes
    {
        /// <summary>Profile bank purchases apply during a run. Church loop has no rune menus.</summary>
        public static bool RunesEnabled => true;

        public static int GetRank(BankRuneID id)
        {
            int profileRank = PlayerProfileStore.GetRuneRank(id);
            if (profileRank > 0) return profileRank;
            if (!RunesEnabled) return 0;
            var merlin = MerlinResurrectionManager.Instance;
            if (merlin == null) return 0;

            MethodInfo method = merlin.GetType().GetMethod("GetRuneRank", new[] { typeof(BankRuneID) });
            if (method != null)
            {
                try { return (int)method.Invoke(merlin, new object[] { id }); }
                catch { return 0; }
            }

            string fieldName = id switch
            {
                BankRuneID.Gossip => "gossipRuneRank",
                BankRuneID.Gambler => "gamblerRuneRank",
                BankRuneID.BloodOath => "bloodOathRuneRank",
                BankRuneID.PeasantsCrown => "peasantsCrownRuneRank",
                _ => null
            };
            if (fieldName == null) return 0;
            FieldInfo field = merlin.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.Public);
            if (field == null) return 0;
            try { return (int)field.GetValue(merlin); }
            catch { return 0; }
        }

        public static bool IsSinActive(SinRuneID id)
        {
            if (id == SinRuneID.Jealousy && PlayerProfileStore.Current.jealousyOwned) return true;
            if (id == SinRuneID.Lust && PlayerProfileStore.Current.lustOwned) return true;
            if (!RunesEnabled) return false;
            object instance = GetManagerInstance("ArthurianAutobattler.SinRuneManager");
            if (instance == null) return false;
            MethodInfo isActive = instance.GetType().GetMethod("IsActive", new[] { typeof(SinRuneID) });
            if (isActive == null) return false;
            try { return (bool)isActive.Invoke(instance, new object[] { id }); }
            catch { return false; }
        }

        public static bool IsTownTimerDisabled()
        {
            var loop = GameLoopManager.Instance;
            if (loop == null) return false;
            FieldInfo field = loop.GetType().GetField("disableTownTimer", BindingFlags.Instance | BindingFlags.Public);
            if (field == null) return false;
            try { return (bool)field.GetValue(loop); }
            catch { return false; }
        }

        public static float GetSinLegacyPointMultiplier()
        {
            object instance = GetManagerInstance("ArthurianAutobattler.SinRuneManager");
            if (instance == null) return 1f;
            MethodInfo method = instance.GetType().GetMethod("GetLegacyPointMultiplier", Type.EmptyTypes);
            if (method == null) return 1f;
            try { return (float)method.Invoke(instance, null); }
            catch { return 1f; }
        }

        public static void NotifyLegendFused()
        {
            object instance = GetManagerInstance("ArthurianAutobattler.SinRuneManager");
            instance?.GetType().GetMethod("OnLegendFused", Type.EmptyTypes)?.Invoke(instance, null);
        }

        public static DemonicPactID GetActivePact()
        {
            object instance = GetManagerInstance("ArthurianAutobattler.DemonicPactManager");
            if (instance == null) return DemonicPactID.None;
            object active = instance.GetType().GetProperty("ActivePact")?.GetValue(instance)
                ?? instance.GetType().GetField("ActivePact")?.GetValue(instance);
            if (active is DemonicPactID pact) return pact;
            if (active != null && Enum.TryParse(active.ToString(), out DemonicPactID parsed)) return parsed;
            return DemonicPactID.None;
        }

        public static bool IsPact(DemonicPactID id) => GetActivePact() == id;

        public static void ClearPact()
        {
            // Prefer live Instance; also clear every DemonicPactManager in the scene.
            object instance = GetManagerInstance("ArthurianAutobattler.DemonicPactManager");
            instance?.GetType().GetMethod("ClearPact", Type.EmptyTypes)?.Invoke(instance, null);
            try
            {
                var found = UnityEngine.Object.FindObjectsByType<DemonicPactManager>(
                    FindObjectsSortMode.None);
                if (found == null) return;
                foreach (var d in found)
                    d?.ClearPact();
            }
            catch { /* type missing in partial Sync */ }
        }

        public static void SetGrudgeDeltaMultiplier(float value)
        {
            var grudge = GrudgeSaveManager.Instance;
            if (grudge == null) return;
            FieldInfo field = grudge.GetType().GetField("grudgeDeltaMultiplier", BindingFlags.Instance | BindingFlags.Public);
            if (field != null) field.SetValue(grudge, value);
        }

        public static int GetEndlessHourglassExtraDreadLords(float townSecondsSpent)
        {
            object instance = GetManagerInstance("ArthurianAutobattler.DemonicPactManager");
            if (instance == null) return 0;
            MethodInfo method = instance.GetType().GetMethod("GetEndlessHourglassExtraDreadLords", new[] { typeof(float) });
            if (method == null) return 0;
            try { return (int)method.Invoke(instance, new object[] { townSecondsSpent }); }
            catch { return 0; }
        }

        public static bool HasRelic(RelicID id)
        {
            object instance = GetManagerInstance("ArthurianAutobattler.RelicManager");
            if (instance == null) return false;
            MethodInfo method = instance.GetType().GetMethod("Has", new[] { typeof(RelicID) });
            if (method == null) return false;
            try { return (bool)method.Invoke(instance, new object[] { id }); }
            catch { return false; }
        }

        public static void ApplyMorganasMirrorClone(List<RecruitInstance> roster)
        {
            object instance = GetManagerInstance("ArthurianAutobattler.RelicManager");
            if (instance == null || roster == null) return;
            instance.GetType().GetMethod("ApplyMorganasMirrorClone", new[] { typeof(List<RecruitInstance>) })
                ?.Invoke(instance, new object[] { roster });
        }

        public static void TryAwardRelicForWave(int wave)
        {
            object instance = GetManagerInstance("ArthurianAutobattler.RelicManager");
            instance?.GetType().GetMethod("TryAwardRelicForWave", new[] { typeof(int) })
                ?.Invoke(instance, new object[] { wave });
        }

        private static object GetManagerInstance(string fullTypeName)
        {
            Type t = FindType(fullTypeName);
            if (t == null) return null;
            return t.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null)
                ?? t.GetField("Instance", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        }

        private static Type FindType(string fullName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    Type t = asm.GetType(fullName, false);
                    if (t != null) return t;
                }
                catch { /* ignore */ }
            }
            return null;
        }
    }
}
