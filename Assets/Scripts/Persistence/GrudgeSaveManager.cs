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
// tip: grudge-legend-cs0103 — Force Delete must never wipe GrudgeSaveManager; callers CS0103 if this type file is gone.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArthurianAutobattler
{
    [Serializable]
    public class GrudgeRecord
    {
        public string unitID;
        public int goldPenalty;
    }

    [Serializable]
    public class GrudgeSaveData
    {
        public List<GrudgeRecord> records = new List<GrudgeRecord>();
        /// <summary>Revealed intel tiers by unitID — kept across nights/waves until Wipe.</summary>
        public List<GrudgeRecord> intelRecords = new List<GrudgeRecord>();
    }

    public class GrudgeSaveManager : MonoBehaviour
    {
        public static GrudgeSaveManager Instance;

        private Dictionary<string, int> committedGrudges = new Dictionary<string, int>();
        private Dictionary<string, int> stagedGrudges = new Dictionary<string, int>();
        /// <summary>Scout/dossier tiers remembered by persistent unitID until full wipe.</summary>
        private Dictionary<string, int> revealedIntel = new Dictionary<string, int>();

        /// <summary>Demonic Pacts set this to 2 to double staged grudge deltas.</summary>
        public float grudgeDeltaMultiplier = 1f;

        /// <summary>Balance V2: death no longer inflates hire (+0).</summary>
        public const int ArmyDeathHirePenalty = 0;

        /// <summary>Balance V2: wave loss no longer inflates hire (+0). Win still −10.</summary>
        public const int MarchDisbandHirePenalty = 0;

        /// <summary>Alias — wave loss living returnee hire bump (disabled in Balance V2).</summary>
        public const int MarchLossHirePenalty = MarchDisbandHirePenalty;

        /// <summary>Living marcher after a WAVE WIN — hire discount when returned to pews (negative staging).</summary>
        public const int MarchWinHireDiscount = -10;

        private string SaveFilePath => Path.Combine(Application.persistentDataPath, "grudge_memory.json");

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadGrudgesFromDisk();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>Hire modifier (can be negative after a wave win discount).</summary>
        public int GetGrudgeCostPenalty(string unitID)
        {
            return stagedGrudges.TryGetValue(unitID, out int penalty) ? penalty : 0;
        }

        /// <summary>Count distinct souls with a positive (bitter) staged grudge.</summary>
        public int CountPositiveStagedGrudges()
        {
            int n = 0;
            foreach (var kvp in stagedGrudges)
            {
                if (kvp.Value > 0) n++;
            }
            return n;
        }

        /// <summary>
        /// Hire-price memory: ONLY army members who died raise cost.
        /// partyLostWar no longer taxes survivors (Andrew design).
        /// </summary>
        public void RecordBattleOutcome(string unitID, bool unitDied, bool partyLostWar)
        {
            if (unitDied)
                RecordArmyDeath(unitID);
            // Living recruits: no hire-price change from win/loss alone.
        }

        /// <summary>Army recruit died — Balance V2 applies no hire inflation (kept for call sites).</summary>
        public void RecordArmyDeath(string unitID)
        {
            if (string.IsNullOrEmpty(unitID) || ArmyDeathHirePenalty == 0) return;
            ModifyGrudgeStaging(unitID, ArmyDeathHirePenalty);
        }

        public void ModifyGrudgeStaging(string unitID, int delta)
        {
            if (string.IsNullOrEmpty(unitID)) return;
            if (!stagedGrudges.ContainsKey(unitID))
                stagedGrudges[unitID] = 0;
            // Win discounts are negative; do not scale discounts by pact multiplier.
            int scaled = delta < 0
                ? delta
                : Mathf.RoundToInt(delta * Mathf.Max(0.1f, grudgeDeltaMultiplier));
            stagedGrudges[unitID] = Mathf.Clamp(stagedGrudges[unitID] + scaled, -50, 9999);
        }

        /// <summary>Persist scout/dossier unlocks across waves and nights (not cleared on AdvanceNight).</summary>
        public void RememberIntel(string unitID, int tier)
        {
            if (string.IsNullOrEmpty(unitID) || tier <= 0) return;
            int prev = revealedIntel.TryGetValue(unitID, out int t) ? t : 0;
            int next = Mathf.Clamp(Mathf.Max(prev, tier), 0, 3);
            if (next == prev) return;
            revealedIntel[unitID] = next;
            // Soft-save so night/wave reveals survive editor restart (cleared only by Wipe).
            WriteSaveFile();
        }

        public int GetRememberedIntel(string unitID)
        {
            if (string.IsNullOrEmpty(unitID)) return 0;
            return revealedIntel.TryGetValue(unitID, out int t) ? Mathf.Clamp(t, 0, 3) : 0;
        }

        /// <summary>
        /// Called ONLY when a full run finishes (Victory over Nimue or Priced-Out Game Over).
        /// Commits hire grudges; intel memory is also written so nights keep reveals.
        /// </summary>
        public void CommitStagedGrudgesToDisk()
        {
            committedGrudges = new Dictionary<string, int>(stagedGrudges);
            WriteSaveFile();
        }

        private void WriteSaveFile()
        {
            // Use staged (live) hire penalties so intel soft-saves never wipe uncommitted grudges.
            GrudgeSaveData data = new GrudgeSaveData();
            foreach (var kvp in stagedGrudges)
            {
                if (kvp.Value != 0)
                    data.records.Add(new GrudgeRecord { unitID = kvp.Key, goldPenalty = kvp.Value });
            }
            foreach (var kvp in revealedIntel)
            {
                if (kvp.Value > 0)
                    data.intelRecords.Add(new GrudgeRecord { unitID = kvp.Key, goldPenalty = kvp.Value });
            }
            File.WriteAllText(SaveFilePath, JsonUtility.ToJson(data, true));
        }

        public void LoadGrudgesFromDisk()
        {
            committedGrudges.Clear();
            stagedGrudges.Clear();
            revealedIntel.Clear();
            if (!File.Exists(SaveFilePath)) return;

            GrudgeSaveData data = JsonUtility.FromJson<GrudgeSaveData>(File.ReadAllText(SaveFilePath));
            if (data == null) return;
            if (data.records != null)
            {
                foreach (var rec in data.records)
                {
                    if (string.IsNullOrEmpty(rec.unitID)) continue;
                    committedGrudges[rec.unitID] = rec.goldPenalty;
                    stagedGrudges[rec.unitID] = rec.goldPenalty;
                }
            }
            if (data.intelRecords != null)
            {
                foreach (var rec in data.intelRecords)
                {
                    if (string.IsNullOrEmpty(rec.unitID)) continue;
                    revealedIntel[rec.unitID] = Mathf.Clamp(rec.goldPenalty, 0, 3);
                }
            }
        }

        /// <summary>Full game over / memory wipe — clears hire grudges, intel, AND warband autosave.</summary>
        public void WipeAllSavedMemory()
        {
            committedGrudges.Clear();
            stagedGrudges.Clear();
            revealedIntel.Clear();
            if (File.Exists(SaveFilePath)) File.Delete(SaveFilePath);
            WarbandAutosave.Clear();
        }
    }
}
