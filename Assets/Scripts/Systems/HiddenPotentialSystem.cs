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
// tip: seatview-sync-land — no r.isScouted self-assignment (CS1717); SoftPromote Persist untouched.
// tip: somerset-gameplay-overhaul — Potential Tier + wave % growth; SoftPromote Persist untouched.
// tip: difficulty-thieves — Easy/Normal/Hard hidden Thieves tax at March; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// 5-tier Hidden Potential / Secret Archetypes / Bloodline Fusion helpers.
    /// Rolls, growth math, combat trait hooks, and fusion inheritance.
    /// </summary>
    public static class HiddenPotentialSystem
    {
        // tip: trait-rivalry-renames — Parishioner→Volunteer archetype rename; SoftPromote Persist untouched.
        public const string TraitCoward = "Coward";
        public const string TraitTurncoat = "Turncoat";
        public const string TraitGlutton = "Glutton";
        public const string TraitSleeperSpike = "SleeperSpike";
        public const string TraitIronLung = "IronLung";
        public const string TraitMartyrsWard = "MartyrsWard";
        public const string TraitGiantSlayer = "GiantSlayer";
        public const string TraitTitheBearer = "TitheBearer";
        public const string TraitPendragonBlood = "PendragonBlood";
        public const string TraitGrailTouched = "GrailTouched";
        public const string TraitFaeKissed = "FaeKissed";

        static readonly string[] LiabilityTraits = { TraitCoward, TraitTurncoat, TraitGlutton };
        static readonly string[] DarkhorseTraits = { TraitSleeperSpike, TraitIronLung };
        static readonly string[] GoldenEggTraits =
            { TraitMartyrsWard, TraitGiantSlayer, TraitTitheBearer };
        static readonly string[] MythicVesselTraits =
            { TraitPendragonBlood, TraitGrailTouched, TraitFaeKissed };

        /// <summary>Weighted pew roll: Volunteer 62 / Liability 16 / Darkhorse 12 / GoldenEgg 7 / MythicVessel 3.</summary>
        public static void RollOnto(RecruitInstance r)
        {
            if (r == null) return;
            float roll = Random.value;
            if (roll < 0.62f)
            {
                ApplyTier(r, SecretArchetype.Volunteer, Random.Range(0.95f, 1.10f), "");
            }
            else if (roll < 0.78f)
            {
                ApplyTier(r, SecretArchetype.Liability, Random.Range(0.80f, 0.95f),
                    LiabilityTraits[Random.Range(0, LiabilityTraits.Length)]);
            }
            else if (roll < 0.90f)
            {
                ApplyTier(r, SecretArchetype.Darkhorse, Random.Range(1.35f, 1.60f),
                    DarkhorseTraits[Random.Range(0, DarkhorseTraits.Length)]);
            }
            else if (roll < 0.97f)
            {
                ApplyTier(r, SecretArchetype.GoldenEgg, Random.Range(1.80f, 2.00f),
                    GoldenEggTraits[Random.Range(0, GoldenEggTraits.Length)]);
            }
            else
            {
                ApplyTier(r, SecretArchetype.MythicVessel, Random.Range(2.15f, 2.50f),
                    MythicVesselTraits[Random.Range(0, MythicVesselTraits.Length)]);
            }
        }

        static void ApplyTier(RecruitInstance r, SecretArchetype arch, float mult, string trait)
        {
            r.secretArchetype = arch;
            r.potentialMultiplier = mult;
            r.hiddenTraitId = trait ?? "";
            // Liability combat tags also mirror onto primaryTrait for Morgan unlock / rivalry.
            if (arch == SecretArchetype.Liability)
            {
                if (trait == TraitCoward) r.primaryTrait = TraitTag.Coward;
                else if (trait == TraitTurncoat) r.primaryTrait = TraitTag.Outlaw;
                else if (trait == TraitGlutton) r.primaryTrait = TraitTag.Drunkard;
            }
        }

        /// <summary>
        /// Migrate legacy saves where hiddenTraitId held archetype names
        /// (Darkhorse / Golden Egg / GrailTouched / Legend Spark).
        /// </summary>
        public static void MigrateLegacySpark(RecruitInstance r)
        {
            if (r == null) return;
            if (r.secretArchetype != SecretArchetype.Volunteer || r.potentialMultiplier > 1.01f)
                return;
            if (string.IsNullOrEmpty(r.hiddenTraitId)) return;

            string id = r.hiddenTraitId;
            if (string.Equals(id, RecruitInstance.DarkhorseId, System.StringComparison.Ordinal)
                || string.Equals(id, RecruitInstance.LegendSparkId, System.StringComparison.Ordinal))
            {
                r.secretArchetype = SecretArchetype.Darkhorse;
                r.potentialMultiplier = Random.Range(1.35f, 1.60f);
                r.hiddenTraitId = DarkhorseTraits[Random.Range(0, DarkhorseTraits.Length)];
            }
            else if (string.Equals(id, RecruitInstance.GoldenEggId, System.StringComparison.Ordinal))
            {
                r.secretArchetype = SecretArchetype.GoldenEgg;
                r.potentialMultiplier = Random.Range(1.80f, 2.00f);
                r.hiddenTraitId = GoldenEggTraits[Random.Range(0, GoldenEggTraits.Length)];
            }
            else if (string.Equals(id, RecruitInstance.GrailTouchedId, System.StringComparison.Ordinal)
                     || string.Equals(id, TraitGrailTouched, System.StringComparison.Ordinal))
            {
                r.secretArchetype = SecretArchetype.MythicVessel;
                r.potentialMultiplier = Random.Range(2.15f, 2.50f);
                r.hiddenTraitId = TraitGrailTouched;
            }
        }

        public static int EffectiveGrowth(int trainedStat, int veteranStarBonus, float potentialMultiplier)
        {
            float mult = Mathf.Max(0.01f, potentialMultiplier);
            return Mathf.RoundToInt((trainedStat + Mathf.Max(0, veteranStarBonus)) * mult);
        }

        /// <summary>
        /// Investigate Potential band: archetype class ceiling as a growth band (not the exact roll).
        /// tip: warband-intel-thief — dossier + warband share Potential band / Full Potential gates.
        /// tip: investigate-potential-band — Potential band at Investigate (20g); exact Full Potential at Full Report (30g).
        /// Matches <see cref="RollOnto"/> ranges so players see the bucket without the precise ×mult.
        /// </summary>
        public static void GetArchetypeBand(SecretArchetype arch, out float minMult, out float maxMult)
        {
            switch (arch)
            {
                case SecretArchetype.Liability:
                    minMult = 0.80f;
                    maxMult = 0.95f;
                    break;
                case SecretArchetype.Darkhorse:
                    minMult = 1.35f;
                    maxMult = 1.60f;
                    break;
                case SecretArchetype.GoldenEgg:
                    minMult = 1.80f;
                    maxMult = 2.00f;
                    break;
                case SecretArchetype.MythicVessel:
                    minMult = 2.15f;
                    maxMult = 2.50f;
                    break;
                default:
                    minMult = 0.95f;
                    maxMult = 1.10f;
                    break;
            }
        }

        /// <summary>Player-facing Potential line (Investigate): Low / Avg / High tier.</summary>
        public static string FormatPotentialBand(SecretArchetype arch)
        {
            return FormatPotentialTier(arch, 0f);
        }

        public static string FormatPotentialTier(SecretArchetype arch, float potentialMultiplier)
        {
            if (potentialMultiplier > 0.01f)
            {
                if (potentialMultiplier < 1.0f) return "Low";
                if (potentialMultiplier < 1.35f) return "Avg";
                return "High";
            }
            return arch switch
            {
                SecretArchetype.Liability => "Low",
                SecretArchetype.Volunteer => "Avg",
                _ => "High"
            };
        }

        /// <summary>Exact Potential % for Full Report (multiplier 1.35 → 135%).</summary>
        public static int ExactPotentialPercent(RecruitInstance r)
        {
            float mult = r != null && r.potentialMultiplier > 0.01f ? r.potentialMultiplier : 1f;
            return Mathf.RoundToInt(mult * 100f);
        }

        /// <summary>
        /// Spec UnitPotentialPercent for wave survivor growth.
        /// Potential is stored as potentialMultiplier, not a 0–1 fraction and not a band.
        /// Convert the multiplier to the fractional percent the formula adds to 1:
        /// 1.35 displays as 135% and UnitPotentialPercent = 1.35.
        /// </summary>
        public static float UnitPotentialPercent(RecruitInstance r)
        {
            return r != null && r.potentialMultiplier > 0.01f ? r.potentialMultiplier : 1f;
        }

        /// <summary>
        /// Player-facing Full Potential line (Full Report only): exact rolled ×mult + projected combat sheet.
        /// </summary>
        public static string FormatFullPotentialLine(RecruitInstance r)
        {
            if (r == null) return "Full Potential: —";
            float mult = r.potentialMultiplier > 0.01f ? r.potentialMultiplier : 1f;
            string hidden = string.IsNullOrEmpty(r.hiddenTraitId) ? "—" : r.hiddenTraitId;
            string synergy = $"Synergy: {r.lovedTrait} bond / {r.hatedTrait} clash";
            string line =
                $"<color=#55FF55>Exact Potential: {ExactPotentialPercent(r)}% → "
                + $"HP {r.GetEffectiveMaxHealth()} · ATK {r.GetEffectiveAttackDamage()} · "
                + $"SPD {r.GetEffectiveAttackSpeed():F1}/s</color>\n"
                + $"Hidden Trait: {hidden}\n{synergy}";
            if (r.trainedHP + r.trainedATK + r.trainedSPD > 0 || r.EffectiveVeteranRank > 0)
            {
                line += $"\n<color=#B8E986>(base {r.maxHealth}/{r.attackDamage}/{r.attackSpeed:F1}"
                        + $" + growth×{mult:F2}"
                        + (r.EffectiveVeteranRank > 0 ? $" +{r.EffectiveVeteranRank}★" : "")
                        + ")</color>";
            }

            if (r.trainedHP + r.trainedATK + r.trainedSPD > 0)
                line += $"\nTrained: HP+{r.trainedHP} ATK+{r.trainedATK} SPD+{r.trainedSPD}";

            if (IsAscensionEligible(r.secretArchetype))
            {
                line += r.hasAscended
                    ? "\n<color=#FFAA66>Ascended (+25% sheet)</color>"
                    : $"\nAscends after 3 waves (+25% sheet) — survived {Mathf.Max(0, r.wavesSurvived)}/3";
            }

            return line;
        }

        /// <summary>Apply trained + star growth onto a battle clone (base stats already copied).</summary>
        public static void ApplyGrowthToClone(RecruitInstance clone, RecruitInstance canonical)
        {
            if (clone == null || canonical == null) return;
            canonical.SyncVeteranRankFields();
            float mult = canonical.potentialMultiplier > 0f ? canonical.potentialMultiplier : 1f;
            clone.potentialMultiplier = mult;
            clone.secretArchetype = canonical.secretArchetype;
            clone.hiddenTraitId = canonical.hiddenTraitId;
            clone.trainedHP = canonical.trainedHP;
            clone.trainedATK = canonical.trainedATK;
            clone.trainedSPD = canonical.trainedSPD;
            clone.lastTrainWaveNumber = canonical.lastTrainWaveNumber;
            clone.wavesSurvived = canonical.wavesSurvived;
            clone.hasAscended = canonical.hasAscended;
            clone.traitAwakened = canonical.traitAwakened;
            clone.isScouted = canonical.isScouted;
            clone.joinedFromWaveVictory = canonical.joinedFromWaveVictory;
            clone.hasSponsorsEdge = canonical.hasSponsorsEdge;
            clone.veteranRank = canonical.EffectiveVeteranRank;
            clone.victoryStars = canonical.EffectiveVeteranRank;

            clone.maxHealth = Mathf.Max(1, clone.maxHealth + EffectiveGrowth(canonical.trainedHP, 0, 1f));
            clone.attackDamage = Mathf.Max(1, clone.attackDamage + EffectiveGrowth(canonical.trainedATK, 0, 1f));
            clone.maxHealth = Mathf.Max(1, Mathf.RoundToInt(clone.maxHealth * canonical.StarHpAtkMultiplier()));
            clone.attackDamage = Mathf.Max(1, Mathf.RoundToInt(clone.attackDamage * canonical.StarHpAtkMultiplier()));
            float spdGrowth = EffectiveGrowth(canonical.trainedSPD, 0, 1f) * 0.1f;
            clone.attackSpeed = Mathf.Clamp((clone.attackSpeed + spdGrowth) * canonical.StarSpdMultiplier(), 0.4f, 3.0f);
        }

        /// <summary>
        /// Wave victory: survivors permanently gain 10% * (1 + UnitPotentialPercent) of current Max HP and ATK.
        /// UnitPotentialPercent is potentialMultiplier (1.35 → 1.35). Knight's Valor multiplies that wave's HP/ATK gain by 1.5x.
        /// </summary>
        public static void ApplyWaveSurvivorGrowth(RecruitInstance r, out int beforeHp, out int beforeAtk, out int afterHp, out int afterAtk)
        {
            beforeHp = r != null ? r.maxHealth : 0;
            beforeAtk = r != null ? r.attackDamage : 0;
            afterHp = beforeHp;
            afterAtk = beforeAtk;
            if (r == null) return;
            float unitPotentialPercent = UnitPotentialPercent(r);
            float gain = 0.10f * (1f + unitPotentialPercent);
            if (r.hasSponsorsEdge) gain *= 1.5f;
            r.maxHealth = Mathf.Max(1, Mathf.RoundToInt(r.maxHealth * (1f + gain)));
            r.attackDamage = Mathf.Max(1, Mathf.RoundToInt(r.attackDamage * (1f + gain)));
            afterHp = r.maxHealth;
            afterAtk = r.attackDamage;
        }

        public static bool IsAscensionEligible(SecretArchetype arch) =>
            arch == SecretArchetype.Darkhorse
            || arch == SecretArchetype.GoldenEgg
            || arch == SecretArchetype.MythicVessel;

        public static bool IsPositiveCombatTrait(string traitId)
        {
            if (string.IsNullOrEmpty(traitId)) return false;
            return traitId == TraitSleeperSpike || traitId == TraitIronLung
                   || traitId == TraitMartyrsWard || traitId == TraitGiantSlayer
                   || traitId == TraitTitheBearer || traitId == TraitPendragonBlood
                   || traitId == TraitGrailTouched || traitId == TraitFaeKissed;
        }

        public static bool IsLiabilityTrait(string traitId) =>
            traitId == TraitCoward || traitId == TraitTurncoat || traitId == TraitGlutton;

        public static int TraitTierRank(SecretArchetype arch) => arch switch
        {
            SecretArchetype.MythicVessel => 3,
            SecretArchetype.GoldenEgg => 2,
            SecretArchetype.Darkhorse => 1,
            _ => 0
        };

        /// <summary>
        /// Bloodline inherit: max potentialMultiplier among ingredients (Liability stripped),
        /// one positive trait with Mythic &gt; Golden &gt; Darkhorse priority.
        /// </summary>
        public static void InheritBloodline(RecruitInstance product, List<RecruitInstance> ingredients)
        {
            if (product == null || ingredients == null || ingredients.Count == 0) return;

            float maxMult = 1f;
            SecretArchetype bestArch = SecretArchetype.Volunteer;
            string bestTrait = "";
            int bestRank = 0;

            foreach (var ing in ingredients)
            {
                if (ing == null) continue;
                MigrateLegacySpark(ing);
                if (ing.secretArchetype == SecretArchetype.Liability)
                    continue; // strip Liability from bloodline

                if (ing.potentialMultiplier > maxMult)
                    maxMult = ing.potentialMultiplier;

                int rank = TraitTierRank(ing.secretArchetype);
                if (rank > bestRank && IsPositiveCombatTrait(ing.hiddenTraitId))
                {
                    bestRank = rank;
                    bestArch = ing.secretArchetype;
                    bestTrait = ing.hiddenTraitId;
                }
                else if (rank == bestRank && rank > 0 && IsPositiveCombatTrait(ing.hiddenTraitId)
                         && string.IsNullOrEmpty(bestTrait))
                {
                    bestArch = ing.secretArchetype;
                    bestTrait = ing.hiddenTraitId;
                }
            }

            product.potentialMultiplier = maxMult;
            if (bestRank > 0)
            {
                product.secretArchetype = bestArch;
                product.hiddenTraitId = bestTrait;
            }
            else
            {
                product.secretArchetype = SecretArchetype.Volunteer;
                product.hiddenTraitId = "";
            }

            // Sum trained pools (bloodline memory of work).
            int tHp = 0, tAtk = 0, tSpd = 0, waves = 0;
            foreach (var ing in ingredients)
            {
                if (ing == null) continue;
                tHp += Mathf.Max(0, ing.trainedHP);
                tAtk += Mathf.Max(0, ing.trainedATK);
                tSpd += Mathf.Max(0, ing.trainedSPD);
                waves = Mathf.Max(waves, ing.wavesSurvived);
            }
            product.trainedHP = tHp;
            product.trainedATK = tAtk;
            product.trainedSPD = tSpd;
            product.wavesSurvived = waves;
            product.hasAscended = false;
            product.traitAwakened = false;
            product.isScouted = true;
            product.intelTierUnlocked = Mathf.Max(product.intelTierUnlocked, 1);
        }

        /// <summary>
        /// Wave victory: ++wavesSurvived; at 3 waves ascend Darkhorse/GoldenEgg/MythicVessel once.
        /// Returns true when a MythicVessel just ascended (victory banner).
        /// </summary>
        public static bool TryAscendSurvivor(RecruitInstance r)
        {
            if (r == null) return false;
            r.wavesSurvived = Mathf.Max(0, r.wavesSurvived) + 1;
            if (r.hasAscended) return false;
            if (!IsAscensionEligible(r.secretArchetype)) return false;
            if (r.wavesSurvived < 3) return false;

            r.hasAscended = true;
            // Star breakthroughs own HP/ATK growth — keep trait awaken, skip the old +25% sheet bump.
            if (!r.traitAwakened && !string.IsNullOrEmpty(r.hiddenTraitId))
            {
                r.traitAwakened = true;
                LegendUnlockManager.Ensure()?.NotifyHiddenPotentialAwakened(r);
            }
            LegendUnlockManager.Ensure()?.NotifyHiddenPotentialAscended(r);
            return r.secretArchetype == SecretArchetype.MythicVessel;
        }

        public static void CopyFields(RecruitInstance dest, RecruitInstance src)
        {
            if (dest == null || src == null) return;
            dest.secretArchetype = src.secretArchetype;
            dest.potentialMultiplier = src.potentialMultiplier;
            dest.hiddenTraitId = src.hiddenTraitId;
            dest.isScouted = src.isScouted;
            dest.traitAwakened = src.traitAwakened;
            dest.hasAscended = src.hasAscended;
            dest.wavesSurvived = src.wavesSurvived;
            dest.trainedHP = src.trainedHP;
            dest.trainedATK = src.trainedATK;
            dest.trainedSPD = src.trainedSPD;
        }
    }
}
