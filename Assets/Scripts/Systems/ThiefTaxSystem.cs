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
    /// tip: thief-infection — every run starts with 3 hidden thieves.
    /// Steal ticks every 20s. The red flash only shows where a thief is.
    /// Scout arrests that thief. A combat death removes that thief.
    /// After a gold steal, each living thief recruits one new hidden thief.
    /// Tavern Round freezes steal ticks for 60s. Caps are per thief per night.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class ThiefTaxSystem
    {
        public const float StealIntervalSeconds = 20f;
        public const int ScoutArrestBountyGold = 15;
        public const float TavernFreezeSeconds = 60f;
        public const int StartingHiddenThieves = 3;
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
            return $"{StartingHiddenThieves} hidden thieves · {StealGoldPerTick}g every 20s · cap {NightCapGoldPerThief}g/night each";
        }

        /// <summary>
        /// Mark up to <paramref name="count"/> random non-legend pew recruits as hidden thieves.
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
                MarkAsThief(candidates[pick]);
                candidates.RemoveAt(pick);
                seeded++;
            }

            Debug.Log(
                $"[DemonKnight] ThiefTax seeded {seeded} hidden thieves (want {count}, had {have}) tip thief-infection");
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
        /// One 20s steal tick. Returns gold stolen this tick (0 if frozen / capped / no thieves).
        /// The flash does not clear thief status. Infection runs after a gold steal.
        /// </summary>
        public static int TickSteal(GameLoopManager loop)
        {
            if (loop == null) return 0;
            if (loop.thiefStealFrozenUntilUnscaled > Time.unscaledTime) return 0;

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

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town == null) return 0;
            int before = town.playerGold;
            town.playerGold = Mathf.Max(0, before - total);
            int stolen = before - town.playerGold;
            try { town.UpdateHUD(); } catch { /* soft */ }

            var church = loop.ResolveChurchUI() ?? Object.FindFirstObjectByType<SomersetChurchUI>();
            // Flash only signals. It does not clear isHiddenThief.
            church?.PlayThiefStealTell(stolenSeats, stolen);

            if (stolen > 0)
            {
                int living = CountLivingThieves(loop.currentTownPool, loop.recruitedParty);
                int infected = InfectAfterSteal(loop, living);
                Debug.Log(
                    $"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves); infection +{infected} → {CountLivingThieves(loop.currentTownPool, loop.recruitedParty)} tip thief-infection");
            }
            else
            {
                Debug.Log($"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves) tip thief-infection");
            }
            return stolen;
        }

        /// <summary>
        /// After a gold steal, each living thief recruits one new hidden thief.
        /// Killed and scouted units are already gone, so they do not recruit.
        /// </summary>
        public static int InfectAfterSteal(GameLoopManager loop, int livingThieves)
        {
            if (loop == null || livingThieves <= 0) return 0;
            var candidates = CollectInfectCandidates(loop.currentTownPool, loop.recruitedParty);
            int infected = 0;
            while (infected < livingThieves && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                MarkAsThief(candidates[pick]);
                candidates.RemoveAt(pick);
                infected++;
            }
            return infected;
        }

        /// <summary>
        /// Victory card: clear thief status on one active thief.
        /// Returns false and clears nobody when no thief is active.
        /// </summary>
        public static bool TryClearOneActiveThief(GameLoopManager loop, out string clearedName)
        {
            clearedName = "";
            if (loop == null) return false;
            var thieves = CollectLivingThieves(loop.currentTownPool, loop.recruitedParty);
            if (thieves.Count == 0) return false;
            var pick = thieves[Random.Range(0, thieves.Count)];
            pick.isHiddenThief = false;
            pick.thiefGoldStolenThisNight = 0;
            clearedName = string.IsNullOrEmpty(pick.characterName) ? "a thief" : pick.characterName;
            Debug.Log($"[DemonKnight] Victory card cleared thief status on {clearedName}. tip thief-infection");
            return true;
        }

        /// <summary>
        /// Scout arrest: remove thief from church/warband and award +15g bounty.
        /// Returns true when a thief was arrested.
        /// </summary>
        public static bool TryArrestScoutedThief(GameLoopManager loop, RecruitInstance target)
        {
            if (loop == null || target == null || !target.isHiddenThief) return false;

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
                $"[DemonKnight] Parish snapshot safe={loop.parishSafeAtBattleStart} diff={NormalizeDifficulty(difficulty)} tip thief-infection");
            return 0;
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

        static void MarkAsThief(RecruitInstance r)
        {
            if (r == null) return;
            r.isHiddenThief = true;
            r.thiefGoldStolenThisNight = 0;
        }
    }
}
