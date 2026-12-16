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
    /// tip: somerset-gameplay-overhaul — difficulty thieves steal gold every 20s during town.
    /// Scout (10g) reveals the Thief flag and immediately arrests (+15g bounty).
    /// Tavern Round freezes steal ticks for 60s. Caps are per thief per night.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class ThiefTaxSystem
    {
        public const float StealIntervalSeconds = 20f;
        public const int ScoutArrestBountyGold = 15;
        public const float TavernFreezeSeconds = 60f;

        public static GameDifficulty NormalizeDifficulty(GameDifficulty d)
        {
            // Old Easy saves migrate to Normal. Nightmare is new.
            if (d == GameDifficulty.Easy) return GameDifficulty.Normal;
            if ((int)d < 0) return GameDifficulty.Normal;
            if (d == GameDifficulty.Nightmare) return GameDifficulty.Nightmare;
            if (d == GameDifficulty.Hard) return GameDifficulty.Hard;
            return GameDifficulty.Normal;
        }

        public static int ThiefCountFor(GameDifficulty d)
        {
            d = NormalizeDifficulty(d);
            return d switch
            {
                GameDifficulty.Hard => 2,
                GameDifficulty.Nightmare => 3,
                _ => 1
            };
        }

        public static int StealPerTickFor(GameDifficulty d)
        {
            d = NormalizeDifficulty(d);
            return d switch
            {
                GameDifficulty.Hard => 4,
                GameDifficulty.Nightmare => 6,
                _ => 2
            };
        }

        public static int NightCapPerThiefFor(GameDifficulty d)
        {
            d = NormalizeDifficulty(d);
            return d switch
            {
                GameDifficulty.Hard => 30,
                GameDifficulty.Nightmare => 40,
                _ => 20
            };
        }

        /// <summary>Force Sync token — previously March tax per taxable unit. Now steal-per-tick.</summary>
        public static int GoldPerTaxableUnitFor(GameDifficulty d) => StealPerTickFor(d);

        public static string Describe(GameDifficulty d)
        {
            d = NormalizeDifficulty(d);
            int n = ThiefCountFor(d);
            int g = StealPerTickFor(d);
            int cap = NightCapPerThiefFor(d);
            return $"{d}: {n} Thief{(n == 1 ? "" : "ves")} · {g}g every 20s · cap {cap}g/night each";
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

            var candidates = new List<RecruitInstance>();
            for (int i = 0; i < townPool.Count; i++)
            {
                var r = townPool[i];
                if (r == null || r.isHiddenThief) continue;
                if (RecruitInstance.IsLegendUnit(r.unitType)) continue;
                if (r.unitType != UnitType.Peasant
                    && r.unitType != UnitType.Warrior
                    && r.unitType != UnitType.Knight)
                    continue;
                candidates.Add(r);
            }

            int seeded = 0;
            while (seeded < need && candidates.Count > 0)
            {
                int pick = Random.Range(0, candidates.Count);
                candidates[pick].isHiddenThief = true;
                candidates[pick].thiefGoldStolenThisNight = 0;
                candidates.RemoveAt(pick);
                seeded++;
            }

            Debug.Log(
                $"[DemonKnight] ThiefTax seeded {seeded} hidden thieves (want {count}, had {have}) tip somerset-gameplay-overhaul");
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
            church?.PlayThiefStealTell(stolenSeats, stolen);
            Debug.Log($"[DemonKnight] Thief tick −{stolen}g ({stolenSeats.Count} thieves) tip somerset-gameplay-overhaul");
            return stolen;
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
                $"[DemonKnight] Parish snapshot safe={loop.parishSafeAtBattleStart} diff={NormalizeDifficulty(difficulty)} tip somerset-gameplay-overhaul");
            return 0;
        }
    }
}
