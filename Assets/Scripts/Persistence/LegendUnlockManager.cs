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
// tip: grudge-legend-cs0103 — Force Delete must never wipe LegendUnlockManager; callers CS0103 if this type file is gone.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Persistent playable-Legend meta-progression (Merlin is narrative-only, not in pool).
    /// JsonUtility save at Application.persistentDataPath/legend_unlocks.json.
    /// Unlocks never come from Perks / Demonic Pacts / Sin Runes.
    /// </summary>
    public class LegendUnlockManager : MonoBehaviour
    {
        public static LegendUnlockManager Instance;

        public const string SaveFileName = "legend_unlocks.json";

        public static readonly string[] StarterLegendIds =
        {
            "SirKay",
            "SirBedivere",
            "LadyGuinevere",
            "ArchPriestOfGlastonbury",
        };

        public static readonly string[] AllLegendIds =
        {
            "SirKay",
            "SirBedivere",
            "LadyGuinevere",
            "ArchPriestOfGlastonbury",
            "SirGawain",
            "SirTristan",
            "SirLancelot",
            "KingArthur",
            "SirGalahad",
            "SirPercival",
            "Nimue",
            "Mordred",
            "MorganLeFay",
            "TheGreenKnight",
        };

        [Serializable]
        public class LegendUnlockSaveData
        {
            public List<string> unlockedLegendIds = new List<string>();
        }

        readonly HashSet<string> unlocked = new HashSet<string>(StringComparer.Ordinal);

        // —— Per-run counters (reset on New Game / night wipe start) ——
        public int diceWinsThisRun;
        public int priestOrLegendFusionsThisRun;
        public bool survivedRunWithCursedDice;

        string SaveFilePath => Path.Combine(Application.persistentDataPath, SaveFileName);

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                LoadOrCreate();
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        public static LegendUnlockManager Ensure()
        {
            if (Instance != null) return Instance;
            Instance = FindFirstObjectByType<LegendUnlockManager>();
            if (Instance != null) return Instance;
            var go = new GameObject("LegendUnlockManager");
            Instance = go.AddComponent<LegendUnlockManager>();
            return Instance;
        }

        public void ResetRunCounters()
        {
            diceWinsThisRun = 0;
            priestOrLegendFusionsThisRun = 0;
            survivedRunWithCursedDice = false;
        }

        public void LoadOrCreate()
        {
            unlocked.Clear();
            if (File.Exists(SaveFilePath))
            {
                try
                {
                    var data = JsonUtility.FromJson<LegendUnlockSaveData>(File.ReadAllText(SaveFilePath));
                    if (data?.unlockedLegendIds != null)
                    {
                        foreach (var id in data.unlockedLegendIds)
                        {
                            if (!string.IsNullOrEmpty(id))
                                unlocked.Add(id);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[DemonKnight] legend_unlocks.json load failed: " + ex.Message);
                }
            }

            bool addedStarter = false;
            foreach (var id in StarterLegendIds)
            {
                if (unlocked.Add(id)) addedStarter = true;
            }
            if (addedStarter || !File.Exists(SaveFilePath))
                Save();
        }

        public void Save()
        {
            var data = new LegendUnlockSaveData();
            foreach (var id in AllLegendIds)
            {
                if (unlocked.Contains(id))
                    data.unlockedLegendIds.Add(id);
            }
            // Also persist any unexpected ids already unlocked.
            foreach (var id in unlocked)
            {
                if (!data.unlockedLegendIds.Contains(id))
                    data.unlockedLegendIds.Add(id);
            }
            try
            {
                File.WriteAllText(SaveFilePath, JsonUtility.ToJson(data, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] legend_unlocks.json save failed: " + ex.Message);
            }
        }

        public bool IsLegendUnlocked(string legendId)
        {
            if (string.IsNullOrEmpty(legendId)) return false;
            Ensure();
            return unlocked.Contains(legendId);
        }

        public bool IsLegendUnlocked(UnitType type) =>
            IsLegendUnlocked(LegendIdFor(type));

        public bool Unlock(string legendId, string reason = null)
        {
            if (string.IsNullOrEmpty(legendId)) return false;
            Ensure();
            if (!unlocked.Add(legendId)) return false;
            Save();
            Debug.Log(
                $"[DemonKnight] Legend UNLOCKED: {legendId}"
                + (string.IsNullOrEmpty(reason) ? "" : $" ({reason})"));
            return true;
        }

        public static string LegendIdFor(UnitType type) => type switch
        {
            UnitType.SirKay => "SirKay",
            UnitType.SirBedivere => "SirBedivere",
            UnitType.Guinevere => "LadyGuinevere",
            UnitType.LadyGuinevere => "LadyGuinevere",
            UnitType.Priest => "ArchPriestOfGlastonbury",
            UnitType.ArchPriestOfGlastonbury => "ArchPriestOfGlastonbury",
            UnitType.SirGawain => "SirGawain",
            UnitType.SirTristan => "SirTristan",
            UnitType.SirLancelot => "SirLancelot",
            UnitType.KingArthur => "KingArthur",
            UnitType.SirGalahad => "SirGalahad",
            UnitType.SirPercival => "SirPercival",
            UnitType.Merlin => "Merlin",
            UnitType.Nimue => "Nimue",
            UnitType.Mordred => "Mordred",
            UnitType.MorganLeFay => "MorganLeFay",
            UnitType.TheGreenKnight => "TheGreenKnight",
            _ => type.ToString()
        };

        /// <summary>True when this unit type is a gated playable legend (Merlin excluded).</summary>
        public static bool IsGatedLegend(UnitType type)
        {
            switch (type)
            {
                case UnitType.SirKay:
                case UnitType.SirBedivere:
                case UnitType.Guinevere:
                case UnitType.LadyGuinevere:
                case UnitType.Priest:
                case UnitType.ArchPriestOfGlastonbury:
                case UnitType.SirGawain:
                case UnitType.SirTristan:
                case UnitType.SirLancelot:
                case UnitType.KingArthur:
                case UnitType.SirGalahad:
                case UnitType.SirPercival:
                case UnitType.Nimue:
                case UnitType.Mordred:
                case UnitType.MorganLeFay:
                case UnitType.TheGreenKnight:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Playable fusion/codex pool — Merlin stays UnitType but is not summonable.</summary>
        public static bool IsPlayableLegend(UnitType type) =>
            type != UnitType.Merlin && IsGatedLegend(type);

        public static string LoreFor(string legendId) => legendId switch
        {
            "SirKay" =>
                "Arthur's sharp-tongued foster brother and castle steward; he once claimed he pulled the Sword from the Stone himself before admitting the truth.",
            "SirBedivere" =>
                "One of Arthur's first and most loyal knights, famous for fighting with one hand and throwing Excalibur back into the lake when Arthur fell.",
            "LadyGuinevere" =>
                "Queen of Camelot whose grace held the Round Table together, though her secret romance with Lancelot tore the kingdom apart.",
            "ArchPriestOfGlastonbury" =>
                "Head priest of Somerset's ancient church, where local monks claimed the Holy Grail was buried beneath the hill.",
            "SirGawain" =>
                "Arthur's fierce nephew whose strength grows with the morning sun until noon, making him nearly unbeatable in daylight.",
            "SirTristan" =>
                "A master archer, harp player, and champion knight doomed by a love potion he drank with the Irish princess Iseult.",
            "SirLancelot" =>
                "Raised by the Lady of the Lake and undefeated in one-on-one duels, yet haunted by the betrayal that ruined Camelot.",
            "KingArthur" =>
                "The Once and Future King who united Britain with Excalibur and sleeps on the island of Avalon until his people need him again.",
            "SirGalahad" =>
                "Lancelot's pure-hearted son and the only knight worthy to sit in the cursed empty seat at the Round Table and claim the Holy Grail.",
            "SirPercival" =>
                "Raised in the Welsh woods knowing nothing of knights, he walked into Camelot in rough clothes and became a Grail hero.",
            "Merlin" =>
                "Missing from Somerset. A prophet born of a demon father — bound to Arthur's bloodline, yet absent from the pews and the warband roster.",
            "Nimue" =>
                "An enchantress from Avalon who gave Arthur Excalibur and its magic scabbard, which stops its wearer from ever bleeding to death.",
            "Mordred" =>
                "Arthur's traitorous relative who stole Camelot's throne and gave the King his fatal wound in their final battle.",
            "MorganLeFay" =>
                "Arthur's sorceress half-sister and Merlin's bitter rival, who stole Excalibur's protective scabbard out of spite.",
            "TheGreenKnight" =>
                "A towering, axe-wielding stranger who survived having his head chopped off at Camelot's winter feast to test Gawain's courage.",
            _ => ""
        };

        /// <summary>
        /// tip: warband-hero-unlocks — riddles mirror concrete Need: copy (wave-only heroes).
        /// </summary>
        public static string RiddleFor(string legendId) => legendId switch
        {
            "SirKay" => "Need: Coward (wave only).",
            "SirBedivere" => "Need: Loyalist (wave only).",
            "LadyGuinevere" => "Need: Noble (wave only).",
            "ArchPriestOfGlastonbury" => "Need: 2 Peasants (wave only).",
            "SirGawain" => "Need: Loyalist + Warrior (wave only).",
            "SirTristan" => "Need: Outlaw or Noble (wave only).",
            "SirLancelot" => "Need: Noble Knight (wave only).",
            "KingArthur" => "Need: Loyalist + 2 Knights (wave only).",
            "SirGalahad" => "Need: Crusader (wave only).",
            "SirPercival" => "Need: Darkhorse (wave only).",
            "Merlin" => "Missing — Merlin cannot be unlocked or recruited.",
            "Nimue" => "Need: Grail-Touched / Mythic (wave only).",
            "Mordred" => "Need: Outlaw or Coward (wave only).",
            "MorganLeFay" => "Need: Outlaw or Drunkard (wave only).",
            "TheGreenKnight" => "Need: Loyalist Knight (wave only).",
            _ => "Meet warband requirements this wave to unlock."
        };

        // —— Trigger hooks ——

        public void NotifyWaveCleared(int waveNumber, int soulsLostThisRun)
        {
            Ensure();
            // Boss clears (wave N boss defeated by clearing wave N).
            if (waveNumber >= 4) Unlock("SirGawain", $"cleared Wave {waveNumber} boss");
            if (waveNumber >= 6) Unlock("SirTristan", $"cleared Wave {waveNumber} boss");
            if (waveNumber >= 8) Unlock("SirLancelot", $"cleared Wave {waveNumber} boss");

            // Shepherd's Vow: reach Wave 5 with zero combat deaths this run.
            if (waveNumber >= 5 && soulsLostThisRun == 0)
                Unlock("SirGalahad", "Shepherd's Vow — Wave 5 with 0 souls lost");
        }

        public void NotifyFullRunVictory()
        {
            Unlock("KingArthur", "full run victory");
            TryGreenKnightCursedDiceSurvive();
        }

        public void NotifyRunEnded(int stagedGrudgeCount)
        {
            if (stagedGrudgeCount >= 3)
                Unlock("Mordred", $"{stagedGrudgeCount} staged grudges at run end");
            TryGreenKnightCursedDiceSurvive();
        }

        void TryGreenKnightCursedDiceSurvive()
        {
            if (survivedRunWithCursedDice || SomersetRunes.HasRelic(RelicID.CursedDiceOfCaerleon))
                Unlock("TheGreenKnight", "survived a run with Cursed Dice relic");
        }

        public void NotifyWaveWonWithParty(IList<RecruitInstance> marchedOrParty, int stagedGrudgeCount)
        {
            if (stagedGrudgeCount >= 3)
                Unlock("MorganLeFay", $"{stagedGrudgeCount} staged grudges on wave win");

            if (marchedOrParty != null)
            {
                foreach (var r in marchedOrParty)
                {
                    if (r != null && IsLiabilityRecruit(r))
                    {
                        Unlock("MorganLeFay", $"deployed Liability ({r.secretArchetype}/{r.hiddenTraitId}) and won");
                        break;
                    }
                }
            }
        }

        /// <summary>Liability = Coward / Turncoat(Outlaw) / Glutton(Drunkard) or SecretArchetype.Liability.</summary>
        public static bool IsLiability(TraitTag trait) =>
            trait == TraitTag.Coward
            || trait == TraitTag.Outlaw
            || trait == TraitTag.Drunkard;

        public static bool IsLiabilityRecruit(RecruitInstance r) =>
            r != null && (r.secretArchetype == SecretArchetype.Liability
                          || HiddenPotentialSystem.IsLiabilityTrait(r.hiddenTraitId)
                          || IsLiability(r.primaryTrait));

        public void NotifyHiddenPotentialAwakened(RecruitInstance r)
        {
            if (r == null) return;
            HiddenPotentialSystem.MigrateLegacySpark(r);
            if (r.secretArchetype == SecretArchetype.Darkhorse)
                Unlock("SirPercival", $"awakened Darkhorse ({r.hiddenTraitId})");
            // Golden Egg no longer unlocks Merlin (narrative-only / missing).
            // Legacy string-only path.
            NotifyHiddenPotentialAwakened(r.hiddenTraitId);
        }

        public void NotifyHiddenPotentialAwakened(string hiddenTraitId)
        {
            if (string.IsNullOrEmpty(hiddenTraitId)) return;
            if (string.Equals(hiddenTraitId, RecruitInstance.DarkhorseId, StringComparison.Ordinal)
                || string.Equals(hiddenTraitId, RecruitInstance.LegendSparkId, StringComparison.Ordinal))
                Unlock("SirPercival", $"awakened {hiddenTraitId}");
            // Golden Egg does not unlock Merlin (removed from playable pool).
        }

        public void NotifyHiddenPotentialAscended(RecruitInstance r)
        {
            if (r == null) return;
            if (r.secretArchetype == SecretArchetype.Darkhorse)
                Unlock("SirPercival", "ascended Darkhorse recruit");
            // Golden Egg ascent no longer unlocks Merlin.
            if (r.hiddenTraitId == HiddenPotentialSystem.TraitGrailTouched
                || string.Equals(r.hiddenTraitId, RecruitInstance.GrailTouchedId, StringComparison.Ordinal))
                Unlock("Nimue", "ascended Grail-Touched soul");
        }

        public void NotifyFusionWithIngredients(UnitType productType, IList<RecruitInstance> ingredients)
        {
            Ensure();
            if (IsGatedLegend(productType) || productType == UnitType.Captain || productType == UnitType.Priest
                || productType == UnitType.ArchPriestOfGlastonbury || productType == UnitType.LadyOfTheLake)
            {
                priestOrLegendFusionsThisRun++;
                if (priestOrLegendFusionsThisRun >= 5)
                    Unlock("Nimue", $"{priestOrLegendFusionsThisRun} Priest/Legend fusions this run");
            }

            if (ingredients == null) return;
            bool hadDarkhorse = false;
            bool hadGrail = false;
            foreach (var ing in ingredients)
            {
                if (ing == null) continue;
                HiddenPotentialSystem.MigrateLegacySpark(ing);
                if (ing.secretArchetype == SecretArchetype.Darkhorse
                    || string.Equals(ing.hiddenTraitId, RecruitInstance.DarkhorseId, StringComparison.Ordinal)
                    || string.Equals(ing.hiddenTraitId, RecruitInstance.LegendSparkId, StringComparison.Ordinal))
                    hadDarkhorse = true;
                // GoldenEgg / Merlin unlock removed from playable pool — intentionally no hadGolden.
                if (ing.hiddenTraitId == HiddenPotentialSystem.TraitGrailTouched
                    || string.Equals(ing.hiddenTraitId, RecruitInstance.GrailTouchedId, StringComparison.Ordinal))
                    hadGrail = true;
            }

            if (hadDarkhorse)
                Unlock("SirPercival", "ascended/fused Darkhorse recruit");
            if (hadGrail)
                Unlock("Nimue", "fused Grail-Touched soul");
        }

        public void NotifyDiceWin()
        {
            Ensure();
            diceWinsThisRun++;
            if (diceWinsThisRun >= 3)
                Unlock("TheGreenKnight", $"{diceWinsThisRun} dice wins this run");
        }

        public void MarkCursedDiceOwnedThisRun()
        {
            if (SomersetRunes.HasRelic(RelicID.CursedDiceOfCaerleon))
                survivedRunWithCursedDice = true;
        }
    }
}
