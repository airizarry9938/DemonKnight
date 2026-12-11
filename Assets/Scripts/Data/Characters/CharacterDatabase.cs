using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    // tip: fix-characterdatabase-cs0246 — Force Sync MustRestore + tip marker (ValidateCritical hole).
    // tip: horde-timer-5min
    // tip: tab6-battle-combat-legend — warband req check (no fuse consume); SoftPromote-safe registry.

    /// <summary>
    /// Central registry of CharacterDefinition assets.
    /// Stored at Resources/Data/CharacterDatabase (auto-created by editor seed/collect).
    /// </summary>
    [CreateAssetMenu(fileName = "CharacterDatabase", menuName = "DemonKnight/Character Database", order = 11)]
    public class CharacterDatabase : ScriptableObject
    {
        public const string ResourcesPath = "Data/CharacterDatabase";

        public List<CharacterDefinition> legends = new List<CharacterDefinition>();
        public List<CharacterDefinition> bosses = new List<CharacterDefinition>();
        public List<CharacterDefinition> demons = new List<CharacterDefinition>();

        static CharacterDatabase _cached;

        public static CharacterDatabase Load()
        {
            if (_cached != null) return _cached;
            _cached = Resources.Load<CharacterDatabase>(ResourcesPath);
            return _cached;
        }

        public static void InvalidateCache() => _cached = null;

        public IEnumerable<CharacterDefinition> All()
        {
            if (legends != null) foreach (var c in legends) if (c != null) yield return c;
            if (bosses != null) foreach (var c in bosses) if (c != null) yield return c;
            if (demons != null) foreach (var c in demons) if (c != null) yield return c;
        }

        public CharacterDefinition GetById(string characterId)
        {
            if (string.IsNullOrEmpty(characterId)) return null;
            foreach (var c in All())
            {
                if (c != null && string.Equals(c.characterId, characterId, StringComparison.OrdinalIgnoreCase))
                    return c;
            }
            return null;
        }

        public CharacterDefinition GetByUnitType(UnitType type)
        {
            foreach (var c in All())
            {
                if (c != null && c.unitType == type) return c;
            }
            return null;
        }

        public CharacterDefinition GetBossForWave(int waveNumber)
        {
            waveNumber = Mathf.Max(1, waveNumber);
            CharacterDefinition best = null;
            int bestWave = -1;
            // Exact match first; for wave 10+ prefer highest bossWaveNumber ≤ wave (Nimue=10).
            foreach (var b in bosses)
            {
                if (b == null || b.bossWaveNumber <= 0) continue;
                if (b.bossWaveNumber == waveNumber) return b;
                if (b.bossWaveNumber <= waveNumber && b.bossWaveNumber > bestWave)
                {
                    bestWave = b.bossWaveNumber;
                    best = b;
                }
            }
            // Waves 1–2: no boss scheduled (bossWaveNumber starts at 3).
            if (waveNumber < 3) return null;
            return best;
        }

        public Sprite GetPortrait(UnitType type)
        {
            // Architect Tab 5 legend face assignment wins when present.
            try
            {
                Sprite assigned = LegendPewPortraitApplier.GetLegendFace(type);
                if (assigned != null) return assigned;
            }
            catch { /* soft-fail to catalog */ }
            var def = GetByUnitType(type);
            if (def == null) return null;
            return def.portraitSprite != null ? def.portraitSprite : def.battleSprite;
        }

        public Sprite GetBattleSprite(UnitType type)
        {
            var def = GetByUnitType(type);
            if (def == null) return null;
            return def.battleSprite != null ? def.battleSprite : def.portraitSprite;
        }

        public float GetVisualScale(UnitType type)
        {
            var def = GetByUnitType(type);
            return def != null ? Mathf.Max(0.1f, def.visualScale) : 1f;
        }

        public bool PersistsAcrossWaves(UnitType type)
        {
            // tip: fix-intel-selected-only — heroes are wave-only; never persist across nights.
            if (RecruitInstance.IsLegendUnit(type)) return false;
            var def = GetByUnitType(type);
            if (def != null) return def.persistsAcrossWaves;
            return false;
        }

        public string DescribeWave(int wave)
        {
            wave = Mathf.Max(1, wave);
            var boss = GetBossForWave(wave);
            if (wave < 3 || boss == null)
                return $"Wave {wave} (Horde)";
            string name = string.IsNullOrEmpty(boss.displayName) ? boss.unitType.ToString() : boss.displayName;
            return $"Wave {wave}: {name}";
        }

        /// <summary>
        /// tip: fix-intel-selected-only — warband requirement check (no consume).
        /// Keeps CanFuse / LogFuseBlocked names for Force Sync validators.
        /// </summary>
        public bool CanFuse(CharacterDefinition def, List<RecruitInstance> party)
        {
            if (def == null || !def.HasFusionRecipe || party == null) return false;
            CardFusionSystem.SanitizeBaseUnitFusionFlags(party);
            bool ok = TryPickIngredients(party, def.fusionRecipe, out _);
            if (!ok)
                LogFuseBlocked(def, party);
            return ok;
        }

        public bool MeetsWarbandRequirements(CharacterDefinition def, List<RecruitInstance> party) =>
            CanFuse(def, party);

        /// <summary>
        /// Retired fuse consume path — redirects to CardFusionSystem wave recruit (no consume).
        /// Hero factory remains CharacterDefinition.CreateLegendRecruit (Force Sync marker).
        /// </summary>
        public bool TryFuse(CharacterDefinition def, List<RecruitInstance> party, out RecruitInstance product)
        {
            product = null;
            if (def == null || party == null) return false;
            var sys = CardFusionSystem.Ensure();
            if (sys == null) return false;
            return sys.TryRecruitHero(def.unitType, party, out product, out _);
        }

        static void LogFuseBlocked(CharacterDefinition def, List<RecruitInstance> party)
        {
            if (def == null) return;
            int peasants = 0, warriors = 0, knights = 0, priests = 0;
            if (party != null)
            {
                foreach (var r in party)
                {
                    if (r == null) continue;
                    if (r.unitType == UnitType.Peasant) peasants++;
                    else if (r.unitType == UnitType.Warrior) warriors++;
                    else if (r.unitType == UnitType.Knight) knights++;
                    else if (r.unitType == UnitType.Priest || r.unitType == UnitType.ArchPriestOfGlastonbury) priests++;
                }
            }
            string recipe = def.FormatRecipeLine();
            Debug.LogWarning(
                $"[DemonKnight] Warband req BLOCKED for {def.displayName}/{def.unitType}: need=[{recipe}] " +
                $"partyCounts peasant={peasants} warrior={warriors} knight={knights} priest={priests} " +
                $"partySize={party?.Count ?? 0}. Requirements check hired warband (recruitedParty).");
        }

        public List<CharacterDefinition> GetReadyFusions(List<RecruitInstance> party)
        {
            var ready = new List<CharacterDefinition>();
            if (legends == null) return ready;
            var sys = CardFusionSystem.Ensure();
            foreach (var def in legends)
            {
                if (def == null) continue;
                if (sys != null)
                {
                    if (sys.CanRecruitHero(def.unitType, party))
                        ready.Add(def);
                }
                else if (CanFuse(def, party))
                {
                    ready.Add(def);
                }
            }
            return ready;
        }

        public static bool TryPickIngredients(
            List<RecruitInstance> party,
            List<FusionIngredientRule> rules,
            out List<RecruitInstance> chosen)
        {
            chosen = new List<RecruitInstance>();
            if (party == null || rules == null || rules.Count == 0) return false;

            var used = new HashSet<RecruitInstance>();
            foreach (var rule in rules)
            {
                if (rule == null || rule.count <= 0) continue;
                int got = 0;
                for (int i = party.Count - 1; i >= 0 && got < rule.count; i--)
                {
                    var r = party[i];
                    if (r == null || used.Contains(r)) continue;
                    // Matches() already requires unitType — a Priest never fills a Peasant slot.
                    // Do NOT skip base units via IsFusedLegend (bogus fusionIngredients caused that).
                    if (rule.matchUnitType
                        && (rule.unitType == UnitType.Peasant
                            || rule.unitType == UnitType.Warrior
                            || rule.unitType == UnitType.Knight)
                        && RecruitInstance.IsLegendUnit(r.unitType))
                        continue;
                    if (!rule.Matches(r)) continue;
                    chosen.Add(r);
                    used.Add(r);
                    got++;
                }
                if (got < rule.count)
                {
                    chosen.Clear();
                    return false;
                }
            }
            return chosen.Count > 0;
        }

        /// <summary>Register a definition into the correct category list (no duplicates).</summary>
        public void Register(CharacterDefinition def)
        {
            if (def == null) return;
            Remove(def);
            switch (def.category)
            {
                case CharacterCategory.Boss:
                    if (bosses == null) bosses = new List<CharacterDefinition>();
                    bosses.Add(def);
                    break;
                case CharacterCategory.Demon:
                    if (demons == null) demons = new List<CharacterDefinition>();
                    demons.Add(def);
                    break;
                default:
                    if (legends == null) legends = new List<CharacterDefinition>();
                    legends.Add(def);
                    break;
            }
        }

        public void Remove(CharacterDefinition def)
        {
            legends?.RemoveAll(c => c == null || c == def);
            bosses?.RemoveAll(c => c == null || c == def);
            demons?.RemoveAll(c => c == null || c == def);
        }

        public void ClearNulls()
        {
            legends?.RemoveAll(c => c == null);
            bosses?.RemoveAll(c => c == null);
            demons?.RemoveAll(c => c == null);
        }
    }
}
