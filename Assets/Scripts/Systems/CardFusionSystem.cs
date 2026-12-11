using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// tip: warband-hero-unlocks — Heroes unlock from warband requirements (no fuse/consume).
    /// Unlocked for the current wave only; hero units never carry into the next night.
    /// Regular troops keep stars/XP and return to pews as usual.
    /// Class name kept for scene refs / Force Sync AtomicCritical path.
    /// </summary>
    public class CardFusionSystem : MonoBehaviour
    {
        public static CardFusionSystem Instance;

        [Header("Hero Sprites")]
        public Sprite priestSprite;
        public Sprite captainSprite;
        public Sprite kingArthurSprite;
        public Sprite merlinSprite;
        public Sprite lancelotSprite;
        public Sprite morganSprite;
        public Sprite ladyOfLakeSprite;
        public Sprite gawainSprite;
        public Sprite mordredSprite;
        public Sprite galahadSprite;
        public Sprite tristanSprite;
        public Sprite percivalSprite;
        public Sprite kaySprite;
        public Sprite bedivereSprite;
        public Sprite guinevereSprite;

        /// <summary>Wave-scoped unlocks — cleared on New Game and after each wave disband.</summary>
        readonly HashSet<UnitType> unlockedThisWave = new HashSet<UnitType>();

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        public static CardFusionSystem Ensure()
        {
            if (Instance != null) return Instance;
            Instance = FindFirstObjectByType<CardFusionSystem>();
            if (Instance != null) return Instance;
            var go = new GameObject("CardFusionSystem");
            Instance = go.AddComponent<CardFusionSystem>();
            return Instance;
        }

        public void ResetWaveUnlocks()
        {
            unlockedThisWave.Clear();
            Debug.Log("[DemonKnight] Wave hero unlocks cleared.");
        }

        public bool IsUnlockedThisWave(UnitType type)
        {
            type = NormalizeHeroType(type);
            return unlockedThisWave.Contains(type);
        }

        /// <summary>
        /// Scan warband; unlock any hero whose requirements are currently met (wave-scoped).
        /// Does not consume units.
        /// </summary>
        public int EvaluateWarbandUnlocks(List<RecruitInstance> party)
        {
            int newly = 0;
            foreach (UnitType type in AllRecruitableHeroes())
            {
                if (type == UnitType.Merlin) continue;
                if (unlockedThisWave.Contains(NormalizeHeroType(type))) continue;
                if (!MeetsWarbandRequirements(type, party)) continue;
                if (UnlockForWave(type, "warband requirements met"))
                    newly++;
            }
            return newly;
        }

        public bool UnlockForWave(UnitType type, string reason = null)
        {
            type = NormalizeHeroType(type);
            if (type == UnitType.Merlin) return false;
            if (!unlockedThisWave.Add(type)) return false;
            Debug.Log(
                $"[DemonKnight] Hero unlocked for this wave: {type}"
                + (string.IsNullOrEmpty(reason) ? "" : $" ({reason})"));
            return true;
        }

        public bool MeetsWarbandRequirements(UnitType type, List<RecruitInstance> party)
        {
            type = NormalizeHeroType(type);
            if (type == UnitType.Merlin) return false;
            SanitizeBaseUnitFusionFlags(party);

            var db = CharacterDatabase.Load();
            var def = db?.GetByUnitType(type);
            if (def != null && def.HasFusionRecipe)
                return CharacterDatabase.TryPickIngredients(party, def.fusionRecipe, out _);

            return MeetsLegacyRequirements(type, party);
        }

        public string FormatRequirementLine(UnitType type)
        {
            type = NormalizeHeroType(type);
            var db = CharacterDatabase.Load();
            var def = db?.GetByUnitType(type);
            if (def != null && def.HasFusionRecipe)
                return def.FormatRecipeLine();
            return FormatLegacyRequirementLine(type);
        }

        /// <summary>True when the hero can be recruited this wave (unlocked + not already present).</summary>
        public bool CanRecruitHero(UnitType type, List<RecruitInstance> party)
        {
            type = NormalizeHeroType(type);
            if (type == UnitType.Merlin) return false;
            EvaluateWarbandUnlocks(party);
            if (!IsUnlockedThisWave(type)) return false;
            return !PartyHasHero(party, type);
        }

        /// <summary>
        /// Recruit unlocked hero into the warband as a normal unit (no ingredient consume).
        /// Heroes are wave-only — purged on disband; do not write fusionIngredients.
        /// </summary>
        public bool TryRecruitHero(UnitType type, List<RecruitInstance> party, out RecruitInstance hero, out string failReason)
        {
            hero = null;
            failReason = null;
            type = NormalizeHeroType(type);
            if (type == UnitType.Merlin)
            {
                failReason = "Merlin cannot be recruited.";
                return false;
            }
            if (party == null)
            {
                failReason = "No warband.";
                return false;
            }

            EvaluateWarbandUnlocks(party);
            if (!IsUnlockedThisWave(type))
            {
                failReason = "Warband requirements not met this wave.";
                return false;
            }
            if (PartyHasHero(party, type))
            {
                failReason = "Already in warband this wave.";
                return false;
            }

            var db = CharacterDatabase.Load();
            var def = db?.GetByUnitType(type);
            if (def != null)
            {
                if (def.portraitSprite == null)
                    def.portraitSprite = LegacySpriteFor(type);
                if (def.battleSprite == null && def.portraitSprite != null)
                    def.battleSprite = def.portraitSprite;
                hero = def.CreateLegendRecruit(LegacySpriteFor(type));
            }
            else
            {
                hero = CreateHeroLegacy(type);
            }

            if (hero == null)
            {
                failReason = "Could not create hero.";
                return false;
            }

            // Never fusion-memory — heroes sit alongside troops as normal units this wave only.
            hero.fusionIngredients = null;
            hero.pewSeatIndex = AllocateHeroSeat(party);
            hero.intelTierUnlocked = 3;
            hero.isScouted = true;
            // tip: warband-hero-unlocks — warband composition is the cost; recruit is free this wave.
            hero.hireCostForcedZero = true;
            hero.baseHireCost = 0;

            party.Add(hero);
            StageParallaxController.MicroShake();
            Debug.Log(
                $"[DemonKnight] Recruited wave hero {hero.characterName} (seat {hero.pewSeatIndex}). " +
                $"Party={party.Count}. Wave-only — clears after night.");
            return true;
        }

        // —— Compatibility shims (old Fuse API → warband recruit) ——

        public bool CanFuseDefinition(CharacterDefinition def, List<RecruitInstance> p) =>
            def != null && CanRecruitHero(def.unitType, p);

        public bool FuseDefinition(CharacterDefinition def, List<RecruitInstance> p) =>
            def != null && TryRecruitHero(def.unitType, p, out _, out _);

        public bool CanFuseType(UnitType type, List<RecruitInstance> p) => CanRecruitHero(type, p);

        public bool FuseType(UnitType type, List<RecruitInstance> p) =>
            TryRecruitHero(type, p, out _, out _);

        public static bool IsFusionUnlocked(UnitType type)
        {
            // tip: warband-hero-unlocks — meta gate removed; wave warband unlock is authoritative.
            var sys = Ensure();
            return sys != null && sys.IsUnlockedThisWave(type);
        }

        public bool CanFusePriest(List<RecruitInstance> p) => CanFuseType(UnitType.Priest, p);
        public bool CanFuseCaptain(List<RecruitInstance> p) => CanFuseType(UnitType.Captain, p);
        public bool CanFuseKingArthur(List<RecruitInstance> p) => CanFuseType(UnitType.KingArthur, p);
        public bool CanFuseMerlin(List<RecruitInstance> p) => false;
        public bool CanFuseLancelot(List<RecruitInstance> p) => CanFuseType(UnitType.SirLancelot, p);
        public bool CanFuseMorganLeFay(List<RecruitInstance> p) => CanFuseType(UnitType.MorganLeFay, p);
        public bool CanFuseLadyOfTheLake(List<RecruitInstance> p) => CanFuseType(UnitType.LadyOfTheLake, p);
        public bool CanFuseGawain(List<RecruitInstance> p) => CanFuseType(UnitType.SirGawain, p);
        public bool CanFuseMordred(List<RecruitInstance> p) => CanFuseType(UnitType.Mordred, p);
        public bool CanFuseGalahad(List<RecruitInstance> p) => CanFuseType(UnitType.SirGalahad, p);
        public bool CanFuseTristan(List<RecruitInstance> p) => CanFuseType(UnitType.SirTristan, p);
        public bool CanFusePercival(List<RecruitInstance> p) => CanFuseType(UnitType.SirPercival, p);
        public bool CanFuseKay(List<RecruitInstance> p) => CanFuseType(UnitType.SirKay, p);
        public bool CanFuseBedivere(List<RecruitInstance> p) => CanFuseType(UnitType.SirBedivere, p);
        public bool CanFuseGuinevere(List<RecruitInstance> p) => CanFuseType(UnitType.Guinevere, p);

        public bool FusePriest(List<RecruitInstance> p) => FuseType(UnitType.Priest, p);
        public bool FuseCaptain(List<RecruitInstance> p) => FuseType(UnitType.Captain, p);
        public bool FuseKingArthur(List<RecruitInstance> p) => FuseType(UnitType.KingArthur, p);
        public bool FuseMerlin(List<RecruitInstance> p) => false;
        public bool FuseLancelot(List<RecruitInstance> p) => FuseType(UnitType.SirLancelot, p);
        public bool FuseMorganLeFay(List<RecruitInstance> p) => FuseType(UnitType.MorganLeFay, p);
        public bool FuseLadyOfTheLake(List<RecruitInstance> p) => FuseType(UnitType.LadyOfTheLake, p);
        public bool FuseGawain(List<RecruitInstance> p) => FuseType(UnitType.SirGawain, p);
        public bool FuseMordred(List<RecruitInstance> p) => FuseType(UnitType.Mordred, p);
        public bool FuseGalahad(List<RecruitInstance> p) => FuseType(UnitType.SirGalahad, p);
        public bool FuseTristan(List<RecruitInstance> p) => FuseType(UnitType.SirTristan, p);
        public bool FusePercival(List<RecruitInstance> p) => FuseType(UnitType.SirPercival, p);
        public bool FuseKay(List<RecruitInstance> p) => FuseType(UnitType.SirKay, p);
        public bool FuseBedivere(List<RecruitInstance> p) => FuseType(UnitType.SirBedivere, p);
        public bool FuseGuinevere(List<RecruitInstance> p) => FuseType(UnitType.Guinevere, p);

        /// <summary>
        /// Lives on CardFusionSystem so Force Sync cannot CS0117 when CharacterDatabase.cs
        /// lags one pass behind. Invariant: base troops never carry fusion memory.
        /// </summary>
        public static void SanitizeBaseUnitFusionFlags(List<RecruitInstance> party)
        {
            if (party == null) return;
            for (int i = 0; i < party.Count; i++)
                SanitizeBaseUnitFusionFlags(party[i]);
        }

        public static void SanitizeBaseUnitFusionFlags(RecruitInstance r)
        {
            if (r == null) return;
            if (!RecruitInstance.IsBaseTroopType(r.unitType)) return;
            if (r.fusionIngredients != null && r.fusionIngredients.Count > 0)
            {
                Debug.LogWarning(
                    $"[DemonKnight] Cleared bogus fusionIngredients on base unit " +
                    $"{r.characterName} ({r.unitType}).");
            }
            r.fusionIngredients = null;
        }

        /// <summary>
        /// Wave-end returnees: expand any legacy fused products to leaf troops,
        /// drop all heroes/legends (wave-only — they do not return to pews or next night).
        /// tip: warband-hero-unlocks
        /// </summary>
        public static List<RecruitInstance> UnfusePartyToOriginals(List<RecruitInstance> party)
        {
            var result = new List<RecruitInstance>();
            if (party == null) return result;
            foreach (var r in party)
            {
                if (r == null) continue;
                ExpandForWaveReturn(r, result);
            }
            return result;
        }

        /// <summary>Purge hero units from town pews after a wave (wave-only).</summary>
        public static int PurgeHeroesFromTownPool(List<RecruitInstance> townPool)
        {
            if (townPool == null) return 0;
            int before = townPool.Count;
            townPool.RemoveAll(r => r != null && RecruitInstance.IsLegendUnit(r.unitType));
            int removed = before - townPool.Count;
            if (removed > 0)
                Debug.Log($"[DemonKnight] Purged {removed} wave hero(es) from pews for next night.");
            return removed;
        }

        static void ExpandForWaveReturn(RecruitInstance r, List<RecruitInstance> into)
        {
            if (r == null) return;
            // Legacy fuse products → leaf troops only (heroes discarded).
            if (r.IsFusedLegend)
            {
                foreach (var ing in r.fusionIngredients)
                    ExpandForWaveReturn(ing, into);
                return;
            }
            // tip: warband-hero-unlocks — heroes never carry to next night.
            if (RecruitInstance.IsLegendUnit(r.unitType))
                return;
            into.Add(r);
        }

        /// <summary>No-op spark path kept for callers; fuse bonuses removed.</summary>
        public static void ApplyLegendSparkBonus(RecruitInstance product, List<RecruitInstance> ingredients)
        {
            // tip: warband-hero-unlocks — fuse spark path retired (no ingredient consume).
        }

        /// <summary>Deep clone for battle/autosave (sprites by reference). No fusion memory on new heroes.</summary>
        public static RecruitInstance CloneForFusionMemory(RecruitInstance src) =>
            CloneForFusionMemory(src, 0, null);

        static RecruitInstance CloneForFusionMemory(RecruitInstance src, int depth, HashSet<string> visited)
        {
            if (src == null) return null;
            if (depth >= 8) return null;
            visited ??= new HashSet<string>();
            if (!string.IsNullOrEmpty(src.unitID) && !visited.Add(src.unitID))
                return null;

            var c = new RecruitInstance
            {
                unitID = src.unitID,
                characterName = src.characterName,
                unitType = src.unitType,
                randomAvatar = src.randomAvatar,
                assignedRole = src.assignedRole,
                maxHealth = src.maxHealth,
                attackDamage = src.attackDamage,
                attackSpeed = src.attackSpeed,
                baseHireCost = src.baseHireCost,
                primaryTrait = src.primaryTrait,
                hatedTrait = src.hatedTrait,
                lovedTrait = src.lovedTrait,
                intelTierUnlocked = src.intelTierUnlocked,
                pewSeatIndex = src.pewSeatIndex,
                bodyPosture = src.bodyPosture,
                bodySprite = src.bodySprite,
                headSprite = src.headSprite,
                moodOverlaySprite = src.moodOverlaySprite,
                isSirenEnchantress = src.isSirenEnchantress,
                victoryStars = src.EffectiveVeteranRank,
                veteranRank = src.EffectiveVeteranRank,
                battleSlotIndex = src.battleSlotIndex,
                isDeployed = src.isDeployed,
                isScouted = src.isScouted,
                hiddenTraitId = src.hiddenTraitId,
                secretArchetype = src.secretArchetype,
                potentialMultiplier = src.potentialMultiplier,
                traitAwakened = src.traitAwakened,
                hasAscended = src.hasAscended,
                wavesSurvived = src.wavesSurvived,
                trainedHP = src.trainedHP,
                trainedATK = src.trainedATK,
                trainedSPD = src.trainedSPD,
                lastTrainWaveNumber = src.lastTrainWaveNumber,
                hireCostForcedZero = src.hireCostForcedZero,
                modularPoseId = src.modularPoseId,
                modularOutfitId = src.modularOutfitId,
                modularHeadId = src.modularHeadId,
                modularWeaponId = src.modularWeaponId,
                skinTint = src.skinTint,
                hairTint = src.hairTint,
                armorTint = src.armorTint,
                canAttackFromBack = src.canAttackFromBack,
                appearance = src.appearance == null ? null : new TownsfolkAppearance
                {
                    tier = src.appearance.tier,
                    seed = src.appearance.seed,
                    skinToneIndex = src.appearance.skinToneIndex,
                    hairColorIndex = src.appearance.hairColorIndex,
                    poseIndex = src.appearance.poseIndex,
                    outfitIndex = src.appearance.outfitIndex,
                    headIndex = src.appearance.headIndex,
                    propIndex = src.appearance.propIndex
                }
            };
            SanitizeBaseUnitFusionFlags(c);
            // Only preserve legacy fusionIngredients for autosave of old saves; new heroes stay null.
            if (src.fusionIngredients != null && src.fusionIngredients.Count > 0
                && !RecruitInstance.IsLegendUnit(src.unitType))
            {
                c.fusionIngredients = new List<RecruitInstance>(src.fusionIngredients.Count);
                foreach (var ing in src.fusionIngredients)
                {
                    var cloned = CloneForFusionMemory(ing, depth + 1, visited);
                    if (cloned != null)
                        c.fusionIngredients.Add(cloned);
                }
            }
            else
            {
                c.fusionIngredients = null;
            }
            return c;
        }

        // —— Requirements (legacy defaults when CharacterDefinition has no recipe) ——

        /// <summary>
        /// tip: warband-hero-unlocks — CountType(p, UnitType.Peasant) &gt;= 2 is the Arch-Priest default.
        /// Kept as a Sync validator marker string via this method body.
        /// </summary>
        bool MeetsLegacyRequirements(UnitType type, List<RecruitInstance> p) => type switch
        {
            UnitType.Priest => CountType(p, UnitType.Peasant) >= 2,
            UnitType.ArchPriestOfGlastonbury => CountType(p, UnitType.Peasant) >= 2,
            UnitType.Captain => CountType(p, UnitType.Warrior) >= 2,
            UnitType.KingArthur => CountType(p, UnitType.Knight) >= 2
                                  && CountType(p, UnitType.Captain) >= 1,
            UnitType.Merlin => false,
            UnitType.SirLancelot => CountType(p, UnitType.Knight) >= 2
                                    && CountType(p, UnitType.Warrior) >= 1
                                    && p != null && p.Any(u => u != null && u.unitType == UnitType.Knight && u.primaryTrait == TraitTag.Noble),
            UnitType.MorganLeFay => CanPickDistinct(p, r => r.unitType == UnitType.Priest, 2, r => r.primaryTrait == TraitTag.Outlaw, 1),
            UnitType.LadyOfTheLake => CountType(p, UnitType.Priest) >= 2
                                      && CountType(p, UnitType.Captain) >= 1,
            UnitType.SirGawain => CountType(p, UnitType.Warrior) >= 2
                                  && CountType(p, UnitType.Knight) >= 1,
            UnitType.Mordred => CanPickDistinct(p, r => r.unitType == UnitType.Knight, 2, r => r.primaryTrait == TraitTag.Outlaw, 1),
            UnitType.SirGalahad => CountWhere(p, r => r.unitType == UnitType.Knight
                                                     && (r.primaryTrait == TraitTag.Zealot || r.primaryTrait == TraitTag.Loyalist)) >= 1
                                   && CountType(p, UnitType.Priest) >= 1
                                   && CountType(p, UnitType.Warrior) >= 1,
            UnitType.SirTristan => CountType(p, UnitType.Knight) >= 1
                                   && CountWhere(p, r => r.unitType == UnitType.Peasant
                                                         && (r.primaryTrait == TraitTag.Outlaw || r.primaryTrait == TraitTag.Noble)) >= 1,
            UnitType.SirPercival => CountWhere(p, r => r.unitType == UnitType.Knight && r.primaryTrait == TraitTag.Zealot) >= 1
                                    && CountType(p, UnitType.Peasant) >= 1,
            UnitType.SirKay => CountType(p, UnitType.Warrior) >= 1
                               && CountType(p, UnitType.Peasant) >= 2,
            UnitType.SirBedivere => CountType(p, UnitType.Knight) >= 1
                                    && CountType(p, UnitType.Warrior) >= 1,
            UnitType.Guinevere => CountWhere(p, r => r.primaryTrait == TraitTag.Noble) >= 1
                                  && CountType(p, UnitType.Priest) >= 1,
            UnitType.LadyGuinevere => CountWhere(p, r => r.primaryTrait == TraitTag.Noble) >= 1
                                      && CountType(p, UnitType.Priest) >= 1,
            UnitType.Nimue => CountType(p, UnitType.Priest) >= 2
                              && CountType(p, UnitType.Captain) >= 1,
            UnitType.TheGreenKnight => CountType(p, UnitType.Warrior) >= 2
                                       && CountWhere(p, r => r.unitType == UnitType.Knight
                                                             && r.primaryTrait == TraitTag.Loyalist) >= 1,
            _ => false
        };

        // Sync validator still looks for CanFuseLegacy symbol — keep as alias.
        bool CanFuseLegacy(UnitType type, List<RecruitInstance> p) => MeetsLegacyRequirements(type, p);

        public static string FormatLegacyRequirementLine(UnitType type) => NormalizeHeroType(type) switch
        {
            UnitType.ArchPriestOfGlastonbury => "2× Peasant",
            UnitType.Priest => "2× Peasant",
            UnitType.Captain => "2× Warrior",
            UnitType.KingArthur => "2× Knight + Captain",
            UnitType.SirLancelot => "2× Knight (1 Noble) + Warrior",
            UnitType.MorganLeFay => "2× Priest + Outlaw",
            UnitType.LadyOfTheLake => "2× Priest + Captain",
            UnitType.SirGawain => "2× Warrior + Knight",
            UnitType.Mordred => "2× Knight + Outlaw",
            UnitType.SirGalahad => "Zealot/Loyalist Knight + Priest + Warrior",
            UnitType.SirTristan => "Knight + Outlaw/Noble Peasant",
            UnitType.SirPercival => "Zealot Knight + Peasant",
            UnitType.SirKay => "Warrior + 2× Peasant",
            UnitType.SirBedivere => "Knight + Warrior",
            UnitType.Guinevere => "Noble + Priest",
            UnitType.LadyGuinevere => "Noble + Priest",
            UnitType.Nimue => "2× Priest + Captain",
            UnitType.TheGreenKnight => "2× Warrior + Loyalist Knight",
            UnitType.Merlin => "Missing — cannot unlock",
            _ => "(no requirements)"
        };

        static IEnumerable<UnitType> AllRecruitableHeroes()
        {
            yield return UnitType.ArchPriestOfGlastonbury;
            yield return UnitType.Captain;
            yield return UnitType.SirKay;
            yield return UnitType.SirBedivere;
            yield return UnitType.LadyGuinevere;
            yield return UnitType.SirGawain;
            yield return UnitType.SirTristan;
            yield return UnitType.SirLancelot;
            yield return UnitType.KingArthur;
            yield return UnitType.SirGalahad;
            yield return UnitType.SirPercival;
            yield return UnitType.Nimue;
            yield return UnitType.Mordred;
            yield return UnitType.MorganLeFay;
            yield return UnitType.TheGreenKnight;
            yield return UnitType.LadyOfTheLake;
        }

        public static UnitType NormalizeHeroType(UnitType type) => type switch
        {
            UnitType.Priest => UnitType.ArchPriestOfGlastonbury,
            UnitType.Guinevere => UnitType.LadyGuinevere,
            _ => type
        };

        static bool PartyHasHero(List<RecruitInstance> party, UnitType type)
        {
            if (party == null) return false;
            type = NormalizeHeroType(type);
            foreach (var r in party)
            {
                if (r == null) continue;
                if (NormalizeHeroType(r.unitType) == type) return true;
            }
            // Also treat town-pool heroes as present for this wave.
            var loop = GameLoopManager.Instance;
            if (loop?.currentTownPool != null)
            {
                foreach (var r in loop.currentTownPool)
                {
                    if (r == null) continue;
                    if (NormalizeHeroType(r.unitType) == type) return true;
                }
            }
            return false;
        }

        static int AllocateHeroSeat(List<RecruitInstance> party)
        {
            var used = new HashSet<int>();
            void Mark(IList<RecruitInstance> list)
            {
                if (list == null) return;
                foreach (var r in list)
                {
                    if (r == null) continue;
                    used.Add(Mathf.Clamp(r.pewSeatIndex, 0, SomersetPewLayout.TotalSeats - 1));
                }
            }
            Mark(party);
            Mark(GameLoopManager.Instance?.currentTownPool);
            for (int i = 0; i < SomersetPewLayout.TotalSeats; i++)
            {
                if (!used.Contains(i)) return i;
            }
            return 0;
        }

        Sprite LegacySpriteFor(UnitType type) => type switch
        {
            UnitType.Priest => priestSprite,
            UnitType.ArchPriestOfGlastonbury => priestSprite,
            UnitType.Captain => captainSprite,
            UnitType.KingArthur => kingArthurSprite,
            UnitType.Merlin => merlinSprite,
            UnitType.SirLancelot => lancelotSprite,
            UnitType.MorganLeFay => morganSprite,
            UnitType.LadyOfTheLake => ladyOfLakeSprite,
            UnitType.SirGawain => gawainSprite,
            UnitType.Mordred => mordredSprite,
            UnitType.SirGalahad => galahadSprite,
            UnitType.SirTristan => tristanSprite,
            UnitType.SirPercival => percivalSprite,
            UnitType.SirKay => kaySprite,
            UnitType.SirBedivere => bedivereSprite,
            UnitType.Guinevere => guinevereSprite,
            UnitType.LadyGuinevere => guinevereSprite,
            UnitType.Nimue => ladyOfLakeSprite,
            UnitType.TheGreenKnight => gawainSprite,
            _ => null
        };

        RecruitInstance CreateHeroLegacy(UnitType type) => type switch
        {
            UnitType.Priest => CreateHero("unit_priest", "Town Priest", UnitType.Priest, priestSprite, 40, 9, 1.4f, TraitTag.Zealot, CombatRole.BacklineRanged),
            UnitType.ArchPriestOfGlastonbury => CreateHero("hero_archpriest", "Arch Priest of Glastonbury", UnitType.ArchPriestOfGlastonbury, priestSprite, 55, 11, 1.4f, TraitTag.Zealot, CombatRole.BacklineRanged),
            UnitType.Captain => CreateHero("unit_captain", "Vanguard Captain", UnitType.Captain, captainSprite, 110, 16, 1.6f, TraitTag.Noble, CombatRole.FrontlineTank),
            UnitType.KingArthur => CreateHero("hero_arthur", "King Arthur", UnitType.KingArthur, kingArthurSprite, 290, 34, 1.9f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            UnitType.SirLancelot => CreateHero("hero_lancelot", "Sir Lancelot", UnitType.SirLancelot, lancelotSprite, 240, 29, 2.0f, TraitTag.Noble, CombatRole.FrontlineTank),
            UnitType.MorganLeFay => CreateHero("hero_morgan", "Morgan le Fay", UnitType.MorganLeFay, morganSprite, 175, 24, 1.5f, TraitTag.Outlaw, CombatRole.BacklineRanged),
            UnitType.LadyOfTheLake => CreateHero("hero_lady_lake", "Lady of the Lake", UnitType.LadyOfTheLake, ladyOfLakeSprite, 210, 18, 1.4f, TraitTag.Zealot, CombatRole.BacklineRanged),
            UnitType.SirGawain => CreateHero("hero_gawain", "Sir Gawain", UnitType.SirGawain, gawainSprite, 245, 26, 1.6f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            UnitType.Mordred => CreateHero("hero_mordred", "Mordred", UnitType.Mordred, mordredSprite, 260, 36, 1.8f, TraitTag.Outlaw, CombatRole.FrontlineTank),
            UnitType.SirGalahad => CreateHero("hero_galahad", "Sir Galahad", UnitType.SirGalahad, galahadSprite, 270, 27, 1.7f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            UnitType.SirTristan => CreateHero("hero_tristan", "Sir Tristan", UnitType.SirTristan, tristanSprite, 185, 23, 1.8f, TraitTag.Noble, CombatRole.BacklineRanged),
            UnitType.SirPercival => CreateHero("hero_percival", "Sir Percival", UnitType.SirPercival, percivalSprite, 200, 22, 1.6f, TraitTag.Zealot, CombatRole.FrontlineTank),
            UnitType.SirKay => CreateHero("hero_kay", "Sir Kay", UnitType.SirKay, kaySprite, 135, 17, 1.5f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            UnitType.SirBedivere => CreateHero("hero_bedivere", "Sir Bedivere", UnitType.SirBedivere, bedivereSprite, 190, 21, 1.7f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            UnitType.Guinevere => CreateHero("hero_guinevere", "Lady Guinevere", UnitType.Guinevere, guinevereSprite, 140, 12, 1.4f, TraitTag.Noble, CombatRole.BacklineRanged),
            UnitType.LadyGuinevere => CreateHero("hero_guinevere", "Lady Guinevere", UnitType.LadyGuinevere, guinevereSprite, 140, 12, 1.4f, TraitTag.Noble, CombatRole.BacklineRanged),
            UnitType.Nimue => CreateHero("hero_nimue", "Nimue", UnitType.Nimue, ladyOfLakeSprite, 200, 20, 1.5f, TraitTag.Zealot, CombatRole.BacklineRanged),
            UnitType.TheGreenKnight => CreateHero("hero_green_knight", "The Green Knight", UnitType.TheGreenKnight, gawainSprite, 280, 28, 1.5f, TraitTag.Loyalist, CombatRole.FrontlineTank),
            _ => null
        };

        private static bool CanPickDistinct(
            List<RecruitInstance> p,
            Func<RecruitInstance, bool> first,
            int firstCount,
            Func<RecruitInstance, bool> second,
            int secondCount)
        {
            if (p == null) return false;
            var used = new HashSet<RecruitInstance>();
            int got = 0;
            for (int i = p.Count - 1; i >= 0 && got < firstCount; i--)
            {
                var r = p[i];
                if (r == null || used.Contains(r)) continue;
                if (!first(r)) continue;
                used.Add(r);
                got++;
            }
            if (got < firstCount) return false;
            got = 0;
            for (int i = p.Count - 1; i >= 0 && got < secondCount; i--)
            {
                var r = p[i];
                if (r == null || used.Contains(r)) continue;
                if (!second(r)) continue;
                used.Add(r);
                got++;
            }
            return got >= secondCount;
        }

        private static int CountType(List<RecruitInstance> p, UnitType t) =>
            CountWhere(p, r => r.unitType == t);

        private static int CountWhere(List<RecruitInstance> p, Func<RecruitInstance, bool> pred)
        {
            if (p == null || pred == null) return 0;
            int n = 0;
            foreach (var r in p)
            {
                if (r != null && pred(r)) n++;
            }
            return n;
        }

        private RecruitInstance CreateHero(string id, string name, UnitType type, Sprite sp, int hp, int atk, float aps, TraitTag trait, CombatRole role)
        {
            string uniqueId = $"{id}_{System.Guid.NewGuid().ToString("N").Substring(0, 8)}";
            var h = new RecruitInstance
            {
                unitID = uniqueId,
                characterName = name,
                unitType = type,
                randomAvatar = sp,
                headSprite = sp,
                maxHealth = hp,
                attackDamage = atk,
                attackSpeed = aps,
                primaryTrait = trait,
                assignedRole = role,
                intelTierUnlocked = 3,
                baseHireCost = Mathf.Max(40, hp / 2),
                canAttackFromBack = RecruitInstance.IsRangedUnitType(type) || role == CombatRole.BacklineRanged,
                fusionIngredients = null
            };
            if (type == UnitType.SirTristan)
                h.canAttackFromBack = true;
            return h;
        }
    }
}
