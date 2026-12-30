// tip: warband-gallery-grades — letter grade after wave 10; weights live here so they can be changed; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Wave-10 warband grade. Score is 0–100. Letter bands and weights are named
    /// constants so a later pass can retune them without rewriting the gallery.
    /// </summary>
    public static class WarbandGrade
    {
        public const int WeightMythic = 10;
        public const int CapMythic = 20;
        public const int GoldPerPoint = 80;
        public const int CapGold = 15;
        public const int WeightValor = 5;
        public const int CapValor = 10;
        public const int LoyaltyDivisor = 4;
        public const int CapLoyalty = 12;
        public const int WeightNoThievery = 10;
        public const int ThiefUnitPenalty = 4;
        public const int StolenGoldPerPenalty = 20;
        public const float WeightKill = 0.4f;
        public const int CapKills = 12;
        public const float WeightDefend = 0.25f;
        public const int CapDefends = 8;
        public const float WeightMiss = 0.2f;
        public const int CapMissPenalty = 8;
        public const float WeightAttack = 0.08f;
        public const int CapAttacks = 8;
        public const int WeightRivalry = 3;
        public const int CapRivalryPenalty = 10;

        public const int BandS = 90;
        public const int BandA = 82;
        public const int BandAMinus = 75;
        public const int BandB = 68;
        public const int BandBMinus = 60;
        public const int BandC = 52;
        public const int BandCMinus = 44;
        public const int BandD = 30;

        public static WarbandGradeResult GradeRun(GameLoopManager loop)
        {
            var members = ConquestWarbandExport.CollectLivingWarband(loop);
            int mythic = 0;
            int valor = 0;
            int loyalty = 0;
            int thieves = 0;
            for (int i = 0; i < members.Count; i++)
            {
                var r = members[i];
                if (r == null) continue;
                if (r.secretArchetype == SecretArchetype.MythicVessel && r.hasAscended)
                    mythic++;
                if (r.hasSponsorsEdge) valor++;
                loyalty += Mathf.Max(0, r.wavesSurvived);
                if (r.earnedPartyRespect) loyalty += 2;
                if (r.respectedUnitIds != null) loyalty += r.respectedUnitIds.Count;
                if (r.isHiddenThief) thieves++;
            }

            int rivalries = CountUnresolvedRivalries(members);
            int gold = PlayerProfileStore.GoldEarnedThisRun;
            int stolen = loop != null ? Mathf.Max(0, loop.runThiefGoldStolen) : 0;
            int kills = loop != null ? Mathf.Max(0, loop.runKillCount) : 0;
            int defends = loop != null ? Mathf.Max(0, loop.runDefendCount) : 0;
            int misses = loop != null ? Mathf.Max(0, loop.runMissCount) : 0;
            int attacks = loop != null ? Mathf.Max(0, loop.runAttackCount) : 0;

            float score = 0f;
            score += Mathf.Min(CapMythic, mythic * WeightMythic);
            score += Mathf.Min(CapGold, gold / (float)GoldPerPoint);
            score += Mathf.Min(CapValor, valor * WeightValor);
            score += Mathf.Min(CapLoyalty, loyalty / (float)LoyaltyDivisor);
            bool clean = thieves == 0 && stolen == 0;
            if (clean) score += WeightNoThievery;
            else score += Mathf.Max(0f, WeightNoThievery - thieves * ThiefUnitPenalty - stolen / (float)StolenGoldPerPenalty);
            score += Mathf.Min(CapKills, kills * WeightKill);
            score += Mathf.Min(CapDefends, defends * WeightDefend);
            score -= Mathf.Min(CapMissPenalty, misses * WeightMiss);
            score += Mathf.Min(CapAttacks, attacks * WeightAttack);
            score -= Mathf.Min(CapRivalryPenalty, rivalries * WeightRivalry);

            int rounded = Mathf.Clamp(Mathf.RoundToInt(score), 0, 100);
            return new WarbandGradeResult
            {
                letter = LetterFor(rounded),
                score = rounded,
                mythicUnits = mythic,
                goldEarned = gold,
                knightsValor = valor,
                loyalty = loyalty,
                thiefUnits = thieves,
                thiefGoldStolen = stolen,
                kills = kills,
                defends = defends,
                misses = misses,
                attacks = attacks,
                rivalries = rivalries,
                unitCount = members.Count
            };
        }

        public static string LetterFor(int score)
        {
            if (score >= BandS) return "S";
            if (score >= BandA) return "A";
            if (score >= BandAMinus) return "A-";
            if (score >= BandB) return "B";
            if (score >= BandBMinus) return "B-";
            if (score >= BandC) return "C";
            if (score >= BandCMinus) return "C-";
            if (score >= BandD) return "D";
            return "F";
        }

        public static int LetterRank(string letter)
        {
            switch (letter)
            {
                case "S": return 9;
                case "A": return 8;
                case "A-": return 7;
                case "B": return 6;
                case "B-": return 5;
                case "C": return 4;
                case "C-": return 3;
                case "D": return 2;
                case "F": return 1;
                default: return 0;
            }
        }

        public static string FormatBreakdown(WarbandGradeResult g)
        {
            if (g == null) return "";
            return "Grade " + g.letter + "  (" + g.score + "/100)\n"
                   + "Mythic " + g.mythicUnits
                   + "  ·  Gold " + g.goldEarned + "g"
                   + "  ·  Knight's Valor " + g.knightsValor + "\n"
                   + "Loyalty " + g.loyalty
                   + "  ·  Thieves " + g.thiefUnits
                   + "  ·  Stolen " + g.thiefGoldStolen + "g\n"
                   + "Kills " + g.kills
                   + "  ·  Defends " + g.defends
                   + "  ·  Misses " + g.misses
                   + "  ·  Attacks " + g.attacks
                   + "  ·  Rivalries " + g.rivalries;
        }

        static int CountUnresolvedRivalries(List<RecruitInstance> members)
        {
            int n = 0;
            if (members == null) return 0;
            for (int i = 0; i < members.Count; i++)
            {
                var a = members[i];
                if (a == null) continue;
                for (int j = i + 1; j < members.Count; j++)
                {
                    var b = members[j];
                    if (b == null) continue;
                    if (RecruitInstance.AreLiveRivals(a, b)) n++;
                }
            }
            return n;
        }
    }

    public class WarbandGradeResult
    {
        public string letter = "F";
        public int score;
        public int mythicUnits;
        public int goldEarned;
        public int knightsValor;
        public int loyalty;
        public int thiefUnits;
        public int thiefGoldStolen;
        public int kills;
        public int defends;
        public int misses;
        public int attacks;
        public int rivalries;
        public int unitCount;
    }
}
