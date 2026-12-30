// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — player profile persists stats, banked gold, runes, and saved warbands; runs stay hardcore; SoftPromote Persist untouched.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArthurianAutobattler
{
    [Serializable]
    public class SavedWarbandRecord
    {
        public string warbandId;
        public string savedAtUtc;
        public string exportPath;
        public int unitCount;
        public string rosterSummary;
        public int wavesWon;
        public string gradeLetter;
        public int gradeScore;
        public int goldEarned;
        public string gradeBreakdown;
        public string archivePath;
    }

    /// <summary>
    /// Persistent player profile. This is career data, not a way to continue a run.
    /// JsonUtility-safe lists only.
    /// </summary>
    [Serializable]
    public class PlayerProfileData
    {
        public int schemaVersion = 1;
        public int goldBank;
        public int runsStarted;
        public int runsWon;
        public int runsAbandoned;
        public int wavesWonLifetime;
        public int goldEarnedLifetime;
        public int warbandsSaved;
        public int gossipRuneRank;
        public int gamblerRuneRank;
        public int bloodOathRuneRank;
        public int peasantsCrownRuneRank;
        public bool jealousyOwned;
        public bool lustOwned;
        public int treasuryLevel;
        public int writLevel;
        public int rationsLevel;
        public bool perkPitchforkMilitia;
        public bool perkArthursTaxation;
        public bool perkRoyalScoutingDecree;
        public bool perkHasteOfCamelot;
        public bool perkTavernRiggedDice;
        public bool relicScabbard;
        public bool relicChalice;
        public bool relicBlackMirror;
        public bool relicHorn;
        public bool relicCursedDice;
        public List<SavedWarbandRecord> savedWarbands = new List<SavedWarbandRecord>();
    }

    /// <summary>
    /// Profile + hardcore run ledger. Autosave / slots / Merlin cannot resume a run.
    /// </summary>
    public static class PlayerProfileStore
    {
        public const string ProfileFileName = "somerset_player_profile.json";
        public const int WarbandCollectionCap = 25;
        const string PrefsRunActive = "SomersetHardcoreRunActive";
        const string PrefsGoldEarned = "SomersetHardcoreGoldEarned";
        const string PrefsPurse = "SomersetHardcorePurse";
        const string PrefsWavesWon = "SomersetHardcoreWavesWon";

        static PlayerProfileData cached;

        public static string ProfilePath =>
            Path.Combine(Application.persistentDataPath, ProfileFileName);

        public static PlayerProfileData Current
        {
            get
            {
                if (cached == null) Load();
                return cached;
            }
        }

        public static PlayerProfileData Load()
        {
            cached = new PlayerProfileData();
            try
            {
                if (File.Exists(ProfilePath))
                {
                    var data = JsonUtility.FromJson<PlayerProfileData>(File.ReadAllText(ProfilePath));
                    if (data != null) cached = data;
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Profile load failed: " + ex.Message);
            }
            if (cached.savedWarbands == null)
                cached.savedWarbands = new List<SavedWarbandRecord>();
            cached.goldBank = Mathf.Max(0, cached.goldBank);
            return cached;
        }

        public static void Save()
        {
            var data = Current;
            try
            {
                File.WriteAllText(ProfilePath, JsonUtility.ToJson(data, true));
                Debug.Log("[DemonKnight] Profile saved → " + ProfilePath
                          + " bank=" + data.goldBank + "g warbands=" + data.savedWarbands.Count);
            }
            catch (Exception ex)
            {
                Debug.LogError("[DemonKnight] Profile save failed: " + ex.Message);
            }
        }

        public static bool IsRunActive => PlayerPrefs.GetInt(PrefsRunActive, 0) == 1;

        public static int GoldEarnedThisRun => Mathf.Max(0, PlayerPrefs.GetInt(PrefsGoldEarned, 0));

        public static void BeginRun()
        {
            Load();
            cached.runsStarted = Mathf.Max(0, cached.runsStarted) + 1;
            Save();
            PlayerPrefs.SetInt(PrefsRunActive, 1);
            PlayerPrefs.SetInt(PrefsGoldEarned, 0);
            PlayerPrefs.SetInt(PrefsPurse, GameLoopManager.StartingGold);
            PlayerPrefs.SetInt(PrefsWavesWon, 0);
            PlayerPrefs.Save();
        }

        public static void NoteGoldEarned(int amount)
        {
            if (amount <= 0) return;
            if (!IsRunActive) return;
            int next = GoldEarnedThisRun + amount;
            PlayerPrefs.SetInt(PrefsGoldEarned, next);
            PlayerPrefs.Save();
            var loop = GameLoopManager.Instance;
            if (loop != null) loop.goldEarnedThisRun = next;
        }

        public static void NotePurse(int purse)
        {
            if (!IsRunActive) return;
            PlayerPrefs.SetInt(PrefsPurse, Mathf.Max(0, purse));
            PlayerPrefs.Save();
        }

        public static void NoteWaveWon(int wavesWonThisRun)
        {
            if (!IsRunActive) return;
            PlayerPrefs.SetInt(PrefsWavesWon, Mathf.Max(0, wavesWonThisRun));
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Bank only gold that was earned this run and is still in the purse.
        /// Starting 240g is not career gold.
        /// </summary>
        public static int SettleRunGold(int leftoverPurse, bool won)
        {
            Load();
            int earned = GoldEarnedThisRun;
            int banked = Mathf.Min(Mathf.Max(0, leftoverPurse), earned);
            cached.goldBank += banked;
            cached.goldEarnedLifetime += earned;
            cached.wavesWonLifetime += Mathf.Max(0, PlayerPrefs.GetInt(PrefsWavesWon, 0));
            if (won) cached.runsWon++;
            else cached.runsAbandoned++;
            Save();
            ClearRunLedger();
            Debug.Log("[DemonKnight] Hardcore settle banked " + banked + "g (earned "
                      + earned + "g, leftover " + leftoverPurse + "g) won=" + won
                      + " profileBank=" + cached.goldBank + "g");
            return banked;
        }

        /// <summary>Boot / quit leftover run: bank earned leftover, wipe run, lose warband.</summary>
        public static void SettleAbandonedLeftoverRun()
        {
            if (!IsRunActive && !WarbandAutosave.HasLegacyRunFiles())
            {
                WarbandAutosave.ClearAllRunFiles();
                return;
            }

            int purse = PlayerPrefs.GetInt(PrefsPurse, 0);
            var data = WarbandAutosave.Load();
            if (data != null) purse = Mathf.Max(purse, data.playerGold);
            SettleRunGold(purse, won: false);
            WarbandAutosave.ClearAllRunFiles();
            GrudgeSaveManager.Instance?.CommitStagedGrudgesToDisk();
            Debug.Log("[DemonKnight] Abandoned leftover hardcore run — profile kept, warband lost.");
        }

        public static void ClearRunLedger()
        {
            PlayerPrefs.SetInt(PrefsRunActive, 0);
            PlayerPrefs.SetInt(PrefsGoldEarned, 0);
            PlayerPrefs.SetInt(PrefsPurse, 0);
            PlayerPrefs.SetInt(PrefsWavesWon, 0);
            PlayerPrefs.Save();
        }

        public static int GetRuneRank(BankRuneID id)
        {
            var p = Current;
            switch (id)
            {
                case BankRuneID.Gossip: return Mathf.Clamp(p.gossipRuneRank, 0, 3);
                case BankRuneID.Gambler: return Mathf.Clamp(p.gamblerRuneRank, 0, 3);
                case BankRuneID.BloodOath: return Mathf.Clamp(p.bloodOathRuneRank, 0, 3);
                case BankRuneID.PeasantsCrown: return Mathf.Clamp(p.peasantsCrownRuneRank, 0, 3);
                default: return 0;
            }
        }

        public static bool HasAnyPurchasedModifier()
        {
            var p = Current;
            return p.gossipRuneRank + p.gamblerRuneRank + p.bloodOathRuneRank + p.peasantsCrownRuneRank > 0
                   || p.jealousyOwned || p.lustOwned
                   || p.treasuryLevel + p.writLevel + p.rationsLevel > 0
                   || p.perkPitchforkMilitia || p.perkArthursTaxation || p.perkRoyalScoutingDecree
                   || p.perkHasteOfCamelot || p.perkTavernRiggedDice
                   || p.relicScabbard || p.relicChalice || p.relicBlackMirror || p.relicHorn || p.relicCursedDice;
        }

        public static bool TrySpend(int cost)
        {
            if (cost <= 0) return true;
            var p = Current;
            if (p.goldBank < cost) return false;
            p.goldBank -= cost;
            Save();
            return true;
        }

        public static int NextRuneCost(int currentRank)
        {
            if (currentRank >= 3) return 0;
            return 80 + currentRank * 80;
        }

        public static bool TryBuyRune(BankRuneID id)
        {
            var p = Current;
            int rank = GetRuneRank(id);
            if (rank >= 3) return false;
            if (!TrySpend(NextRuneCost(rank))) return false;
            switch (id)
            {
                case BankRuneID.Gossip: p.gossipRuneRank = rank + 1; break;
                case BankRuneID.Gambler: p.gamblerRuneRank = rank + 1; break;
                case BankRuneID.BloodOath: p.bloodOathRuneRank = rank + 1; break;
                case BankRuneID.PeasantsCrown: p.peasantsCrownRuneRank = rank + 1; break;
            }
            Save();
            return true;
        }

        public static bool TryBuySin(SinRuneID id)
        {
            var p = Current;
            if (id == SinRuneID.Jealousy)
            {
                if (p.jealousyOwned) return false;
                if (!TrySpend(200)) return false;
                p.jealousyOwned = true;
            }
            else if (id == SinRuneID.Lust)
            {
                if (p.lustOwned) return false;
                if (!TrySpend(250)) return false;
                p.lustOwned = true;
            }
            else return false;
            Save();
            return true;
        }

        public static bool TryBuyBankUpgrade(string which)
        {
            var p = Current;
            int level;
            if (which == "treasury") level = p.treasuryLevel;
            else if (which == "writ") level = p.writLevel;
            else if (which == "rations") level = p.rationsLevel;
            else return false;
            int cost = 50 + level * 25;
            if (!TrySpend(cost)) return false;
            if (which == "treasury") p.treasuryLevel = level + 1;
            else if (which == "writ") p.writLevel = level + 1;
            else p.rationsLevel = level + 1;
            Save();
            return true;
        }

        public static bool TryBuyPerk(RunPerkID id)
        {
            var p = Current;
            if (HasPerk(id)) return false;
            if (!TrySpend(100)) return false;
            switch (id)
            {
                case RunPerkID.PitchforkMilitia: p.perkPitchforkMilitia = true; break;
                case RunPerkID.ArthursTaxation: p.perkArthursTaxation = true; break;
                case RunPerkID.RoyalScoutingDecree: p.perkRoyalScoutingDecree = true; break;
                case RunPerkID.HasteOfCamelot: p.perkHasteOfCamelot = true; break;
                case RunPerkID.TavernRiggedDice: p.perkTavernRiggedDice = true; break;
            }
            Save();
            return true;
        }

        public static bool HasPerk(RunPerkID id)
        {
            var p = Current;
            switch (id)
            {
                case RunPerkID.PitchforkMilitia: return p.perkPitchforkMilitia;
                case RunPerkID.ArthursTaxation: return p.perkArthursTaxation;
                case RunPerkID.RoyalScoutingDecree: return p.perkRoyalScoutingDecree;
                case RunPerkID.HasteOfCamelot: return p.perkHasteOfCamelot;
                case RunPerkID.TavernRiggedDice: return p.perkTavernRiggedDice;
                default: return false;
            }
        }

        public static bool TryBuyRelic(RelicID id)
        {
            var p = Current;
            if (HasRelic(id)) return false;
            if (!TrySpend(120)) return false;
            switch (id)
            {
                case RelicID.ScabbardOfExcalibur: p.relicScabbard = true; break;
                case RelicID.ChaliceOfTheGrail: p.relicChalice = true; break;
                case RelicID.MorganasBlackMirror: p.relicBlackMirror = true; break;
                case RelicID.HornOfCamelot: p.relicHorn = true; break;
                case RelicID.CursedDiceOfCaerleon: p.relicCursedDice = true; break;
                default: return false;
            }
            Save();
            return true;
        }

        public static bool HasRelic(RelicID id)
        {
            var p = Current;
            switch (id)
            {
                case RelicID.ScabbardOfExcalibur: return p.relicScabbard;
                case RelicID.ChaliceOfTheGrail: return p.relicChalice;
                case RelicID.MorganasBlackMirror: return p.relicBlackMirror;
                case RelicID.HornOfCamelot: return p.relicHorn;
                case RelicID.CursedDiceOfCaerleon: return p.relicCursedDice;
                default: return false;
            }
        }

        public static int SavedWarbandCount
        {
            get
            {
                var p = Current;
                return p.savedWarbands != null ? p.savedWarbands.Count : 0;
            }
        }

        public static bool CollectionIsFull => SavedWarbandCount >= WarbandCollectionCap;

        public static SavedWarbandRecord FindSavedWarband(string warbandId)
        {
            if (string.IsNullOrEmpty(warbandId)) return null;
            var list = Current.savedWarbands;
            if (list == null) return null;
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i] != null && list[i].warbandId == warbandId)
                    return list[i];
            }
            return null;
        }

        public static SavedWarbandRecord OldestSavedWarband()
        {
            var list = Current.savedWarbands;
            if (list == null || list.Count == 0) return null;
            SavedWarbandRecord oldest = null;
            for (int i = 0; i < list.Count; i++)
            {
                var rec = list[i];
                if (rec == null) continue;
                if (oldest == null
                    || string.CompareOrdinal(rec.savedAtUtc ?? "", oldest.savedAtUtc ?? "") < 0)
                    oldest = rec;
            }
            return oldest;
        }

        public static bool RememberSavedWarband(SavedWarbandRecord rec, bool replaceOldestIfFull)
        {
            if (rec == null) return false;
            var p = Current;
            if (p.savedWarbands.Count >= WarbandCollectionCap)
            {
                if (!replaceOldestIfFull) return false;
                var oldest = OldestSavedWarband();
                if (oldest != null) DeleteSavedWarband(oldest.warbandId);
            }
            if (p.savedWarbands.Count >= WarbandCollectionCap) return false;
            p.savedWarbands.Add(rec);
            p.warbandsSaved = p.savedWarbands.Count;
            Save();
            return true;
        }

        /// <summary>Gallery delete only. Does not resume a run or grant gold.</summary>
        public static bool DeleteSavedWarband(string warbandId)
        {
            if (string.IsNullOrEmpty(warbandId)) return false;
            var p = Current;
            int idx = -1;
            SavedWarbandRecord rec = null;
            for (int i = 0; i < p.savedWarbands.Count; i++)
            {
                if (p.savedWarbands[i] != null && p.savedWarbands[i].warbandId == warbandId)
                {
                    idx = i;
                    rec = p.savedWarbands[i];
                    break;
                }
            }
            if (idx < 0) return false;
            p.savedWarbands.RemoveAt(idx);
            p.warbandsSaved = p.savedWarbands.Count;
            Save();
            TryDeleteArchive(rec);
            return true;
        }

        static void TryDeleteArchive(SavedWarbandRecord rec)
        {
            if (rec == null) return;
            string path = !string.IsNullOrEmpty(rec.archivePath) ? rec.archivePath : rec.exportPath;
            if (string.IsNullOrEmpty(path)) return;
            try
            {
                if (System.IO.File.Exists(path)
                    && path.IndexOf("somerset_conquest_warbands", System.StringComparison.OrdinalIgnoreCase) >= 0)
                    System.IO.File.Delete(path);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Gallery archive delete: " + ex.Message);
            }
        }

        /// <summary>Copy purchased profile modifiers onto the fresh run. Church loop stays perk/rune menu free.</summary>
        public static void ApplyPurchasesToNewRun()
        {
            Load();
            var merlin = MerlinResurrectionManager.Instance
                         ?? UnityEngine.Object.FindFirstObjectByType<MerlinResurrectionManager>();
            merlin?.ApplyProfileBankToRun();

            var sins = UnityEngine.Object.FindObjectsByType<SinRuneManager>(FindObjectsSortMode.None);
            if (sins != null)
            {
                foreach (var s in sins)
                {
                    if (s == null) continue;
                    s.SetSinRune(SinRuneID.Jealousy, Current.jealousyOwned);
                    s.SetSinRune(SinRuneID.Lust, Current.lustOwned);
                }
            }

            var perks = PerkDraftManager.Instance
                        ?? UnityEngine.Object.FindFirstObjectByType<PerkDraftManager>();
            if (perks != null)
            {
                perks.unlockedPerks ??= new HashSet<RunPerkID>();
                perks.unlockedPerks.Clear();
                foreach (RunPerkID id in Enum.GetValues(typeof(RunPerkID)))
                {
                    if (HasPerk(id)) perks.unlockedPerks.Add(id);
                }
                PerkDraftManager.SuppressAllPerkUi();
            }

            var relics = RelicManager.Instance
                         ?? UnityEngine.Object.FindFirstObjectByType<RelicManager>();
            relics?.ApplyProfileRelics();
        }
    }
}
