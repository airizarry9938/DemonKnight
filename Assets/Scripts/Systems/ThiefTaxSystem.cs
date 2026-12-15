// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax gold at March; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// tip: difficulty-thieves — New Game difficulty seeds hidden pew Thieves.
    /// Tax applies once per wave at March confirm (BeginConfirmedBattle), not on night tick.
    /// Full Report reveals identity; Sell / combat death removes the thief and stops their share.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class ThiefTaxSystem
    {
        public static int ThiefCountFor(GameDifficulty d) => d switch
        {
            GameDifficulty.Easy => 1,
            GameDifficulty.Hard => 6,
            _ => 3
        };

        public static int GoldPerTaxableUnitFor(GameDifficulty d) => d switch
        {
            GameDifficulty.Easy => 2,
            GameDifficulty.Hard => 10,
            _ => 5
        };

        public static string Describe(GameDifficulty d)
        {
            int n = ThiefCountFor(d);
            int g = GoldPerTaxableUnitFor(d);
            return $"{d}: {n} Thief{(n == 1 ? "" : "ves")} · {g}g each per experienced/bought unit at March";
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
                candidates.RemoveAt(pick);
                seeded++;
            }

            Debug.Log(
                $"[DemonKnight] ThiefTax seeded {seeded} hidden thieves (want {count}, had {have}) tip difficulty-thieves");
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

        /// <summary>
        /// Experienced (★) or bought (hired / lastHirePaidGold / in warband) non-thief pew units.
        /// </summary>
        public static int CountTaxableUnits(List<RecruitInstance> townPool, List<RecruitInstance> party)
        {
            var seen = new HashSet<string>();
            int n = 0;
            void Consider(RecruitInstance r, bool inParty)
            {
                if (r == null || r.isHiddenThief) return;
                if (RecruitInstance.IsLegendUnit(r.unitType)) return;
                if (!string.IsNullOrEmpty(r.unitID) && !seen.Add(r.unitID)) return;
                bool bought = inParty || r.lastHirePaidGold > 0 || r.assignedRole != CombatRole.Unassigned;
                bool experienced = r.EffectiveVeteranRank > 0;
                if (bought || experienced) n++;
            }

            if (party != null)
            {
                for (int i = 0; i < party.Count; i++)
                    Consider(party[i], inParty: true);
            }
            if (townPool != null)
            {
                for (int i = 0; i < townPool.Count; i++)
                    Consider(townPool[i], inParty: false);
            }
            return n;
        }

        /// <summary>
        /// Once-per-wave tax at March confirm. Returns gold stolen (0 if no living thieves / no taxable).
        /// </summary>
        public static int ApplyMarchTax(GameLoopManager loop, GameDifficulty difficulty)
        {
            if (loop == null) return 0;
            int thieves = CountLivingThieves(loop.currentTownPool, loop.recruitedParty);
            if (thieves <= 0) return 0;

            int taxable = CountTaxableUnits(loop.currentTownPool, loop.recruitedParty);
            if (taxable <= 0) return 0;

            int rate = GoldPerTaxableUnitFor(difficulty);
            int total = thieves * rate * taxable;
            if (total <= 0) return 0;

            var town = loop.townUI ?? Object.FindFirstObjectByType<TownSplitUIController>();
            if (town == null)
            {
                Debug.LogWarning("[DemonKnight] ThiefTax skipped — no TownSplitUIController for gold.");
                return 0;
            }

            int before = town.playerGold;
            town.playerGold = Mathf.Max(0, before - total);
            int stolen = before - town.playerGold;
            Debug.Log(
                $"[DemonKnight] ThiefTax March −{stolen}g ({thieves} thieves × {rate}g × {taxable} taxable, "
                + $"diff={difficulty}) tip difficulty-thieves");
            try { town.UpdateHUD(); } catch { /* soft */ }
            try
            {
                var church = Object.FindFirstObjectByType<SomersetChurchUI>();
                church?.FlashMarchBlocked(
                    $"Thieves stole {stolen}g ({thieves}×{rate}g×{taxable}). "
                    + "Full Report exposes them — Sell or kill to stop the tax.");
            }
            catch { /* soft */ }
            return stolen;
        }
    }
}
