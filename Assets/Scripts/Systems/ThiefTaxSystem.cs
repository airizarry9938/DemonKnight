// tip: architect-panel-design-sections — Force Sync HardRestores GameDataTypes hire members and WarbandAutosave fear-price fields with GameLoop and Church callers; SoftPromote Persist untouched.
// tip: survivors-promotions-scroll — later-wave Survivors lists stay inside the panel; WARBAND PROMOTIONS scrolls in its own panel; SoftPromote Persist untouched.
// tip: church-panels-fear-price — docked unit info stays off pews/HUD/marks; Awards X and Esc close; pew hire prices move with wait, rivalries, and friends; SoftPromote Persist untouched.
// tip: battle-churchyard-scale — fight units keep a readable churchyard fraction of the video; HP bars stay small above sprites; names on hover; SoftPromote Persist untouched.
// tip: battle-world-bounds — fight camera skips NaN/Inf/extreme renderer bounds; Tab 6 sprites keep a finite churchyard size; SoftPromote Persist untouched.
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal but do not recruit unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; the red flash only signals; scout or a kill clears; each surviving thief recruits one new thief after a gold steal; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — Force Sync companion; SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — tick steal 20s + Scout arrest; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax gold at March; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// tip: thief-infection-cap — every run starts with 3 hidden infectors.
    /// Only those recruiters can convert a new hidden thief after a gold steal.
    /// Recruited thieves steal until dead or Thief Status Removal, but they do not recruit.
    /// Scout or a kill still clears that thief. A scouted pew thief cannot recruit.
    /// A hired unscouted thief keeps stealing until killed.
    /// At 0g, thieves stop recruiting and stop pickpocketing.
    /// If a recruiter is caught or killed and a recruit is still available, a new hidden unit becomes the infector.
    /// Recruiter count stays at three if possible.
    /// The red flash only shows where a thief is.
    /// Tavern Round freezes steal ticks for 60s. Caps are per thief per night.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class ThiefTaxSystem
    {
        public const float StealIntervalSeconds = 20f;
        public const int ScoutArrestBountyGold = 15;
        public const float TavernFreezeSeconds = 60f;
        public const int StartingHiddenThieves = 3;
        public const int MaxRecruitersPerWave = 3;
        // Former 3-thief steal, now the only run rate.
        public const int StealGoldPerTick = 6;
        public const int NightCapGoldPerThief = 40;

        public static GameDifficulty NormalizeDifficulty(GameDifficulty d)
        {
            // Saves keep the old field. Every run now uses the same thief rules.
            if ((int)d < 0) return GameDifficulty.Nightmare;
            return GameDifficulty.Nightmare;
        }

        public static int ThiefCountFor(GameDifficulty d)
        {
            _ = d;
            return StartingHiddenThieves;
        }

        public static int StealPerTickFor(GameDifficulty d)
        {
            _ = d;
            return StealGoldPerTick;
        }

        public static int NightCapPerThiefFor(GameDifficulty d)
        {
            _ = d;
            return NightCapGoldPerThief;
        }

        /// <summary>Force Sync token — previously March tax per taxable unit. Now steal-per-tick.</summary>
        public static int GoldPerTaxableUnitFor(GameDifficulty d) => StealPerTickFor(d);

        public static string Describe(GameDifficulty d)
        {
            _ = d;
            return $"{StartingHiddenThieves} hidden thieves · {StealGoldPerTick}g every 20s · cap {NightCapGoldPerThief}g/night each · {MaxRecruitersPerWave} recruiters";
        }

        /// <summary>
        /// Mark up to <paramref name="count"/> random non-legend pew recruits as hidden infectors.
        /// Idempotent: only seeds the shortfall if some thieves already exist.
        /// </summary>
        public static int SeedHiddenThieves(List<RecruitInstance> townPool, int count)
        {
            if (townPool == null || count <= 0) return 0;
            int have = CountLivingThieves(townPool, party: null);
            int need = Mathf.Max(0, count - have);
            if (need <= 0) return 0;

            var candidates = CollectInfectCandidates(townPool, party: null);
            int seeded = 0;
            while (seeded < need && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                MarkAsThief(candidates[pick], infector: true);
                candidates.RemoveAt(pick);
                seeded++;
            }

            Debug.Log(
                $"[DemonKnight] ThiefTax seeded {seeded} hidden infectors (want {count}, had {have}) tip thief-infection-cap");
            return seeded;
        }

        public static int CountLivingThieves(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var seen = new HashSet<string>();
            int n = 0;
            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                n++;
            }

            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                    Consider(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++)
                    Consider(townPool[i]);
            }
            return n;
        }

        public static int CountLivingRecruiters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            int n = 0;
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                if (CanRecruit(thieves[i])) n++;
            }
            return n;
        }

        /// <summary>Kept for Force Sync ValidateCritical. Tick steal no longer taxes per bought unit.</summary>
        public static int CountTaxableUnits(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            return CountLivingThieves(townPool, party);
        }

        public static void ResetNightStealCounters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            void Reset(RecruitInstance r)
            {
                if (r != null) r.thiefGoldStolenThisNight = 0;
            }
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++) Reset(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Reset(townPool[i]);
            }
        }

        /// <summary>
        /// Keep at most three recruiters this wave.
        /// Old saves with thieves but no infector flag promote up to three living thieves.
        /// Empty slots convert a new hidden unit into the infector when a recruit is available.
        /// </summary>
        public static int EnsureRecruitersForWave(GameLoopManager loop)
        {
            if (loop == null) return 0;
            return EnsureRecruitersForWave(loop.currentTownPool, loop.recruitedParty);
        }

        public static int EnsureRecruitersForWave(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                var t = thieves[i];
                if (t == null) continue;
                // A scouted pew thief cannot recruit.
                if (IsPewThief(t, townPool, party) && t.isScouted)
                    t.isThiefInfector = false;
                if (!t.isHiddenThief)
                    t.isThiefInfector = false;
            }

            var recruiters = CollectLivingRecruiters(townPool, party);
            if (recruiters.Count > MaxRecruitersPerWave)
            {
                for (int i = MaxRecruitersPerWave; i < recruiters.Count; i++)
                    recruiters[i].isThiefInfector = false;
                recruiters = CollectLivingRecruiters(townPool, party);
            }

            int filled = 0;
            while (recruiters.Count + filled < MaxRecruitersPerWave)
            {
                var candidates = CollectInfectCandidates(townPool, party);
                if (candidates.Count == 0) break;
                int pick = Random.Range(0, candidates.Count);
                // A new hidden unit becomes the infector when a recruiter slot is open.
                MarkAsThief(candidates[pick], infector: true);
                filled++;
            }

            recruiters = CollectLivingRecruiters(townPool, party);
            // Old saves may have thieves and no infector flag, and no spare recruit left.
            if (recruiters.Count == 0)
            {
                thieves = CollectLivingThieves(townPool, party);
                int promote = Mathf.Min(MaxRecruitersPerWave, thieves.Count);
                for (int i = 0; i < promote; i++)
                {
                    if (thieves[i] == null) continue;
                    if (IsPewThief(thieves[i], townPool, party) && thieves[i].isScouted) continue;
                    thieves[i].isThiefInfector = true;
                }
            }

            int now = CountLivingRecruiters(townPool, party);
            if (filled > 0)
            {
                Debug.Log(
                    $"[DemonKnight] Recruiter slots filled +{filled} → {now}/{MaxRecruitersPerWave} tip thief-infection-cap");
            }
            return now;
        }

        /// <summary>
        /// One 20s steal tick. Returns gold stolen this tick (0 if frozen / 0g / capped / no thieves).
        /// The flash does not clear thief status. Only infectors recruit after a gold steal.
        /// </summary>
        public static int TickSteal(GameLoopManager loop)
        {
            if (loop == null) return 0;
            if (loop.thiefStealFrozenUntilUnscaled > Time.unscaledTime) return 0;

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town == null) return 0;
            // 0g: thieves stop recruiting and stop pickpocketing.
            if (town.playerGold <= 0) return 0;

            EnsureRecruitersForWave(loop);

            int per = StealPerTickFor(loop.runDifficulty);
            int cap = NightCapPerThiefFor(loop.runDifficulty);
            var stolenSeats = new List<RecruitInstance>();
            int total = 0;

            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                int room = Mathf.Max(0, cap - Mathf.Max(0, r.thiefGoldStolenThisNight));
                if (room <= 0) return;
                int take = Mathf.Min(per, room);
                r.thiefGoldStolenThisNight += take;
                total += take;
                stolenSeats.Add(r);
            }

            var seen = new HashSet<string>();
            if (loop.recruitedParty != null)
            {
                for (int i = 0; i < loop.recruitedParty.Count; i++)
                {
                    var r = loop.recruitedParty[i];
                    if (r == null) continue;
                    if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) continue;
                    Consider(r);
                }
            }
            if (loop.currentTownPool != null)
            {
                for (int i = 0; i < loop.currentTownPool.Count; i++)
                {
                    var r = loop.currentTownPool[i];
                    if (r == null) continue;
                    if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) continue;
                    Consider(r);
                }
            }

            if (total <= 0) return 0;

            int before = town.playerGold;
            town.playerGold = Mathf.Max(0, before - total);
            int stolen = before - town.playerGold;
            try { town.UpdateHUD(); } catch { /* soft */ }

            var church = loop.ResolveChurchUI() ?? Object.FindFirstObjectByType<SomersetChurchUI>();
            // Flash only signals. It does not clear isHiddenThief.
            church?.PlayThiefStealTell(stolenSeats, stolen);

            if (stolen > 0 && town.playerGold > 0)
            {
                int recruiters = CountLivingRecruiters(loop.currentTownPool, loop.recruitedParty);
                int infected = InfectAfterSteal(loop, recruiters);
                Debug.Log(
                    $"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves); infection +{infected} recruiters={CountLivingRecruiters(loop.currentTownPool, loop.recruitedParty)} thieves={CountLivingThieves(loop.currentTownPool, loop.recruitedParty)} tip thief-infection-cap");
            }
            else
            {
                Debug.Log($"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves) tip thief-infection-cap");
            }
            return stolen;
        }

        /// <summary>
        /// After a gold steal, each living recruiter recruits one new hidden thief.
        /// Recruited thieves steal but do not recruit. Killed and scouted units are already gone.
        /// </summary>
        public static int InfectAfterSteal(GameLoopManager loop, int livingRecruiters)
        {
            if (loop == null || livingRecruiters <= 0) return 0;
            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null && town.playerGold <= 0) return 0;

            var candidates = CollectInfectCandidates(loop.currentTownPool, loop.recruitedParty);
            int infected = 0;
            int want = Mathf.Min(livingRecruiters, MaxRecruitersPerWave);
            while (infected < want && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                MarkAsThief(candidates[pick], infector: false);
                candidates.RemoveAt(pick);
                infected++;
            }
            return infected;
        }

        /// <summary>
        /// Victory card: clear thief status on one active thief.
        /// Returns false and clears nobody when no thief is active.
        /// If that thief was a recruiter, a new hidden unit takes the slot when a recruit is available.
        /// </summary>
        public static bool TryClearOneActiveThief(GameLoopManager loop, out string clearedName)
        {
            clearedName = "";
            if (loop == null) return false;
            var thieves = CollectLivingThieves(loop.currentTownPool, loop.recruitedParty);
            if (thieves.Count == 0) return false;
            var pick = thieves[Random.Range(0, thieves.Count)];
            bool wasInfector = pick.isThiefInfector;
            pick.isHiddenThief = false;
            pick.isThiefInfector = false;
            pick.thiefGoldStolenThisNight = 0;
            clearedName = string.IsNullOrEmpty(pick.characterName) ? "a thief" : pick.characterName;
            Debug.Log($"[DemonKnight] Victory card cleared thief status on {clearedName}. tip thief-infection-cap");
            if (wasInfector)
                EnsureRecruitersForWave(loop);
            return true;
        }

        /// <summary>
        /// Scout arrest: remove thief from church/warband and award +15g bounty.
        /// A scouted pew thief cannot recruit. If they held a recruiter slot, a new hidden unit takes it when a recruit is available.
        /// Returns true when a thief was arrested.
        /// </summary>
        public static bool TryArrestScoutedThief(GameLoopManager loop, RecruitInstance target)
        {
            if (loop == null || target == null || !target.isHiddenThief) return false;

            bool wasInfector = target.isThiefInfector;
            target.isThiefInfector = false;

            if (loop.recruitedParty != null)
            {
                loop.recruitedParty.Remove(target);
                if (!string.IsNullOrEmpty(target.unitID))
                    loop.recruitedParty.RemoveAll(m => m != null && m.unitID == target.unitID);
            }
            if (loop.currentTownPool != null)
            {
                loop.currentTownPool.Remove(target);
                if (!string.IsNullOrEmpty(target.unitID))
                    loop.currentTownPool.RemoveAll(m => m != null && m.unitID == target.unitID);
            }

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null)
            {
                town.playerGold += ScoutArrestBountyGold;
                try { town.UpdateHUD(); } catch { /* soft */ }
            }

            target.isHiddenThief = false;
            Debug.Log($"[DemonKnight] Scout arrested {target.characterName} +{ScoutArrestBountyGold}g bounty.");
            if (wasInfector)
                EnsureRecruitersForWave(loop);
            return true;
        }

        /// <summary>
        /// Once-per-wave tax at March confirm. Tick steal replaced March tax — snapshot parish only.
        /// Returns 0 gold (Force Sync token ApplyMarchTax retained).
        /// </summary>
        public static int ApplyMarchTax(GameLoopManager loop, GameDifficulty difficulty)
        {
            if (loop == null) return 0;
            loop.parishSafeAtBattleStart = CountLivingThieves(loop.currentTownPool, loop.recruitedParty) <= 0;
            Debug.Log(
                $"[DemonKnight] Parish snapshot safe={loop.parishSafeAtBattleStart} diff={NormalizeDifficulty(difficulty)} tip thief-infection-cap");
            return 0;
        }

        static bool CanRecruit(RecruitInstance r)
        {
            if (r == null || !r.isHiddenThief || !r.isThiefInfector) return false;
            // Scout or a kill clears. A scouted unit that is still marked cannot recruit.
            if (r.isScouted) return false;
            return true;
        }

        static bool IsPewThief(RecruitInstance r, List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            if (r == null) return false;
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                {
                    var m = party[i];
                    if (m == null) continue;
                    if (ReferenceEquals(m, r)) return false;
                    if (!string.IsNullOrEmpty(r.unitID) && m.unitID == r.unitID) return false;
                }
            }
            if (townPool == null) return true;
            for (int i = 0; i < townPool.Count; i++)
            {
                var m = townPool[i];
                if (m == null) continue;
                if (ReferenceEquals(m, r)) return true;
                if (!string.IsNullOrEmpty(r.unitID) && m.unitID == r.unitID) return true;
            }
            return true;
        }

        static List<RecruitInstance> CollectLivingRecruiters(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var list = new List<RecruitInstance>();
            var thieves = CollectLivingThieves(townPool, party);
            for (int i = 0; i < thieves.Count; i++)
            {
                if (CanRecruit(thieves[i]))
                    list.Add(thieves[i]);
            }
            return list;
        }

        static List<RecruitInstance> CollectLivingThieves(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var list = new List<RecruitInstance>();
            var seen = new HashSet<string>();
            void Consider(RecruitInstance r)
            {
                if (r == null || !r.isHiddenThief) return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                list.Add(r);
            }
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++) Consider(party[i]);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Consider(townPool[i]);
            }
            return list;
        }

        static List<RecruitInstance> CollectInfectCandidates(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var candidates = new List<RecruitInstance>();
            var seen = new HashSet<string>();
            void Consider(RecruitInstance r)
            {
                if (r == null || r.isHiddenThief) return;
                if (RecruitInstance.IsLegendUnit(r.unitType)) return;
                if (r.unitType != UnitType.Peasant
                    && r.unitType != UnitType.Warrior
                    && r.unitType != UnitType.Knight)
                    return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                candidates.Add(r);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++) Consider(townPool[i]);
            }
            if (party != null)
            {
                for (int i = 0; i < party.Count; i++) Consider(party[i]);
            }
            return candidates;
        }

        static void MarkAsThief(RecruitInstance r, bool infector)
        {
            if (r == null) return;
            r.isHiddenThief = true;
            r.isThiefInfector = infector;
            r.thiefGoldStolenThisNight = 0;
            // tip: church-panels-fear-price — hidden thieves can land at the high class hire.
            r.ApplyHiddenThiefHighClassHire();
        }
    }
}
