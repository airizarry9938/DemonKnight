// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — write a conquest-import warband JSON after a saved 10th-wave win; SoftPromote Persist untouched.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace ArthurianAutobattler
{
    [Serializable]
    public class ConquestWarbandUnit
    {
        public string unitID;
        public string characterName;
        public string unitType;
        public int unitTypeId;
        public string assignedRole;
        public int maxHealth;
        public int currentHealth;
        public int attackDamage;
        public float attackSpeed;
        public int veteranRank;
        public int wavesSurvived;
        public int trainedHP;
        public int trainedATK;
        public int trainedSPD;
        public string primaryTrait;
        public string hatedTrait;
        public string lovedTrait;
        public string hiddenTraitId;
        public int secretArchetype;
        public float potentialMultiplier;
        public bool traitAwakened;
        public bool hasAscended;
        public bool isDraftHero;
        public bool persistsUntilKilled;
        public bool hasSponsorsEdge;
        public bool canAttackFromBack;
        public bool isSirenEnchantress;
        public int pewSeatIndex;
        public int battleSlotIndex;
        public string modularPoseId;
        public string modularOutfitId;
        public string modularHeadId;
        public string modularWeaponId;
        public float skinTintR, skinTintG, skinTintB, skinTintA;
        public float hairTintR, hairTintG, hairTintB, hairTintA;
        public float armorTintR, armorTintG, armorTintB, armorTintA;
    }

    [Serializable]
    public class ConquestWarbandFile
    {
        public string format = ConquestWarbandExport.FormatId;
        public int schemaVersion = 1;
        public string exportedAtUtc;
        public string sourceGame = "Last Knights of Somerset";
        public int wavesWon;
        public int goldEarnedThisRun;
        public int unitCount;
        public string gradeLetter;
        public int gradeScore;
        public List<ConquestWarbandUnit> units = new List<ConquestWarbandUnit>();
    }

    /// <summary>
    /// Conquest-game import file. Canonical latest copy plus a timestamped archive.
    /// </summary>
    public static class ConquestWarbandExport
    {
        public const string FormatId = "somerset-conquest-warband";
        public const string LatestFileName = "somerset_conquest_warband.json";

        public static string LatestPath =>
            Path.Combine(Application.persistentDataPath, LatestFileName);

        public static string ArchiveFolder =>
            Path.Combine(Application.persistentDataPath, "somerset_conquest_warbands");

        public static bool IsRunWarbandMember(RecruitInstance r)
        {
            if (r == null || string.IsNullOrEmpty(r.unitID)) return false;
            if (r.currentHealth <= 0 && r.hasPersistedHp) return false;
            if (r.lastHirePaidGold > 0) return true;
            if (r.wavesSurvived > 0) return true;
            if (r.isDraftHero || r.persistsUntilKilled) return true;
            if (RecruitInstance.IsLegendUnit(r.unitType)) return true;
            return false;
        }

        public static List<RecruitInstance> CollectLivingWarband(GameLoopManager loop)
        {
            var list = new List<RecruitInstance>();
            var seen = new HashSet<string>();
            void Take(RecruitInstance r)
            {
                if (!IsRunWarbandMember(r)) return;
                if (!seen.Add(r.unitID)) return;
                list.Add(r);
            }
            if (loop?.recruitedParty != null)
            {
                foreach (var r in loop.recruitedParty) Take(r);
            }
            if (loop?.currentTownPool != null)
            {
                foreach (var r in loop.currentTownPool) Take(r);
            }
            return list;
        }

        public static ConquestWarbandUnit ToUnit(RecruitInstance r)
        {
            r.SyncModularIdsFromAppearance();
            var skin = r.skinTint.a > 0.01f ? r.skinTint : Color.clear;
            var hair = r.hairTint.a > 0.01f ? r.hairTint : Color.clear;
            var armor = r.armorTint.a > 0.01f ? r.armorTint : Color.clear;
            int hp = r.hasPersistedHp ? r.currentHealth : r.maxHealth;
            return new ConquestWarbandUnit
            {
                unitID = r.unitID,
                characterName = r.characterName,
                unitType = r.unitType.ToString(),
                unitTypeId = (int)r.unitType,
                assignedRole = r.assignedRole.ToString(),
                maxHealth = r.maxHealth,
                currentHealth = Mathf.Max(0, hp),
                attackDamage = r.attackDamage,
                attackSpeed = r.attackSpeed,
                veteranRank = r.EffectiveVeteranRank,
                wavesSurvived = r.wavesSurvived,
                trainedHP = r.trainedHP,
                trainedATK = r.trainedATK,
                trainedSPD = r.trainedSPD,
                primaryTrait = r.primaryTrait.ToString(),
                hatedTrait = r.hatedTrait.ToString(),
                lovedTrait = r.lovedTrait.ToString(),
                hiddenTraitId = r.hiddenTraitId ?? "",
                secretArchetype = (int)r.secretArchetype,
                potentialMultiplier = r.potentialMultiplier,
                traitAwakened = r.traitAwakened,
                hasAscended = r.hasAscended,
                isDraftHero = r.isDraftHero,
                persistsUntilKilled = r.persistsUntilKilled,
                hasSponsorsEdge = r.hasSponsorsEdge,
                canAttackFromBack = r.canAttackFromBack,
                isSirenEnchantress = r.isSirenEnchantress,
                pewSeatIndex = r.pewSeatIndex,
                battleSlotIndex = r.battleSlotIndex,
                modularPoseId = r.modularPoseId ?? "",
                modularOutfitId = r.modularOutfitId ?? "",
                modularHeadId = r.modularHeadId ?? "",
                modularWeaponId = r.modularWeaponId ?? "",
                skinTintR = skin.r, skinTintG = skin.g, skinTintB = skin.b, skinTintA = skin.a,
                hairTintR = hair.r, hairTintG = hair.g, hairTintB = hair.b, hairTintA = hair.a,
                armorTintR = armor.r, armorTintG = armor.g, armorTintB = armor.b, armorTintA = armor.a
            };
        }

        public static bool TrySaveWarband(GameLoopManager loop, out string writtenPath, out int unitCount)
        {
            return TrySaveWarband(loop, null, replaceOldestIfFull: false, out writtenPath, out unitCount);
        }

        public static bool TrySaveWarband(
            GameLoopManager loop,
            WarbandGradeResult grade,
            bool replaceOldestIfFull,
            out string writtenPath,
            out int unitCount)
        {
            writtenPath = LatestPath;
            unitCount = 0;
            if (PlayerProfileStore.CollectionIsFull && !replaceOldestIfFull)
            {
                Debug.LogWarning("[DemonKnight] Warband collection full — save refused until a slot is freed or replaced.");
                return false;
            }
            var members = CollectLivingWarband(loop);
            var file = new ConquestWarbandFile
            {
                format = FormatId,
                schemaVersion = 1,
                exportedAtUtc = DateTime.UtcNow.ToString("o"),
                sourceGame = "Last Knights of Somerset",
                wavesWon = loop != null ? Mathf.Max(0, loop.wavesWonThisRun) : 10,
                goldEarnedThisRun = PlayerProfileStore.GoldEarnedThisRun,
                gradeLetter = grade != null ? grade.letter : "",
                gradeScore = grade != null ? grade.score : 0,
                units = new List<ConquestWarbandUnit>()
            };
            var names = new StringBuilder();
            foreach (var m in members)
            {
                file.units.Add(ToUnit(m));
                if (names.Length > 0) names.Append(", ");
                names.Append(m.characterName);
            }
            file.unitCount = file.units.Count;
            unitCount = file.unitCount;
            try
            {
                Directory.CreateDirectory(ArchiveFolder);
                string json = JsonUtility.ToJson(file, true);
                File.WriteAllText(LatestPath, json);
                string stamp = DateTime.UtcNow.ToString("yyyyMMdd-HHmmss");
                string archive = Path.Combine(ArchiveFolder, "warband_" + stamp + ".json");
                File.WriteAllText(archive, json);
                writtenPath = LatestPath;
                if (!PlayerProfileStore.RememberSavedWarband(new SavedWarbandRecord
                {
                    warbandId = stamp,
                    savedAtUtc = file.exportedAtUtc,
                    exportPath = LatestPath,
                    archivePath = archive,
                    unitCount = unitCount,
                    rosterSummary = names.ToString(),
                    wavesWon = file.wavesWon,
                    gradeLetter = file.gradeLetter,
                    gradeScore = file.gradeScore,
                    goldEarned = file.goldEarnedThisRun,
                    gradeBreakdown = WarbandGrade.FormatBreakdown(grade)
                }, replaceOldestIfFull))
                {
                    Debug.LogWarning("[DemonKnight] Profile collection refused this warband save.");
                    return false;
                }
                Debug.Log("[DemonKnight] Conquest warband saved (" + unitCount + ") → " + LatestPath
                          + " archive=" + archive);
                return true;
            }
            catch (Exception ex)
            {
                Debug.LogError("[DemonKnight] Conquest warband export failed: " + ex.Message);
                return false;
            }
        }
    }
}
