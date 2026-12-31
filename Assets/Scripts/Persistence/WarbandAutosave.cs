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
// tip: architect-ui-playmode-apply — Force Sync HardRestores GameDataTypes hire members and WarbandAutosave fear-price fields with GameLoop and Church callers; SoftPromote Persist untouched.
// tip: survivors-promotions-scroll — later-wave Survivors lists stay inside the panel; WARBAND PROMOTIONS scrolls in its own panel; SoftPromote Persist untouched.
// tip: church-panels-fear-price — docked unit info stays off pews/HUD/marks; Awards X and Esc close; pew hire prices move with wait, rivalries, and friends; SoftPromote Persist untouched.
// tip: battle-churchyard-scale — fight units keep a readable churchyard fraction of the video; HP bars stay small above sprites; names on hover; SoftPromote Persist untouched.
// tip: battle-world-bounds — fight camera skips NaN/Inf/extreme renderer bounds; Tab 6 sprites keep a finite churchyard size; SoftPromote Persist untouched.
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: battle-unit-scale — fight sprites scale with the churchyard video plane so units stay readable like the Tab 2 layout; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; flash only signals; scout or kill clears; steal recruits new thieves; victory card clears one active thief; SoftPromote Persist untouched.
// tip: fight-layout-on-video — formation slots land on the churchyard video; player ranks stay west and the front row stays east of the back rows; SoftPromote Persist untouched.
// tip: fight-video-screen-fit — battle video and still cover-scale and center on the battle camera so the churchyard fills the screen; SoftPromote Persist untouched.
// tip: fight-video-after-march — March binds or creates BattlefieldArena before the fight video; a missing arena no longer skips Play with no log; SoftPromote Persist untouched.
// tip: enemy-stun — enemy d6 face 6 is Stun; a landed stun skips the targeted player unit's next dice roll turn; SoftPromote Persist untouched.
// tip: pew-change-exclamation — ! above a changed pew sprite until LMB select; SoftPromote Persist untouched.
// tip: fight-video-start-order — March waits for the first copied battle video frame before combat; SoftPromote Persist untouched.
// tip: battle-visualizer-cs0136 — BattlefieldVisualizer FitStillBackgroundToVideoPlane uses distinct videoNativeW/H locals so CS0136 does not block compile; fight video still copies onto a SpriteRenderer; SoftPromote Persist untouched.
// tip: fight-background-video — battle video draws on a SpriteRenderer above the still and behind units; Play starts immediately; SoftPromote Persist untouched.
// tip: pew-bookmark — unit panel Negotiate becomes Bookmark; green pew circle marks important recruits; SoftPromote Persist untouched.
// tip: battle-video-display — battle RenderTexture draws on a world RawImage above the still and behind units; Prepare then Play; SoftPromote Persist untouched.
// tip: fast-force-delete — Force Delete and Diagnose download each script once from the current main SHA, with a short timeout; Diagnose reports first and downloads only when disk is stale; SoftPromote Persist untouched.
// tip: victory-card-text — victory reward cards use readable wrapped copy; long text scrolls inside the card; End Run and Next Night stay clear; SoftPromote Persist untouched.
// tip: safe-mode-ignore — Unity 6.5 GetInstanceID CS0619 uses GetEntityId; pew outline cache and Architect SoftPromote keep the same identity; SoftPromote Persist untouched.
// tip: unity-slow-open — SafeMode OnLoad no longer re-downloads Editor hosts on a healthy later package; SoftPromote Persist untouched.
// tip: panel-cutoff-slowdown — unit panels and news scroll fully; church extras list is not rebuilt every frame; SoftPromote Persist untouched.
// tip: victory-battle-layout — smaller victory buttons and cards, scrolling info panels, extra warband pew list, smaller battle scene and units, HP bars above heads, names on hover; SoftPromote Persist untouched.
// tip: victory-two-cards — each wave victory shows two distinct cards, RNG-shuffled from the full 12-type reward pool; SoftPromote Persist untouched.
// tip: peasant-hit-victory — enemy hits on peasants play Tab 7 Get Hit; won waves show the victory screen; experienced survivors clear settled rivalries; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — persist companion for playlist tip; SoftPromote Persist untouched.
// tip: upgrade-hud-stack — persist stacked dice awards and jackpot free hires; SoftPromote Persist untouched.
// tip: thieves-tip-compile-pin — Force Sync MustRestore + HardTip FIRST GameLoop+ThiefTax (CS1061/CS0103); SoftPromote Persist untouched.
// tip: upgrade-hud — persist stacked dice awards and jackpot free hires; SoftPromote Persist untouched.
// tip: difficulty-thieves — persist runDifficulty + isHiddenThief; SoftPromote Persist untouched.
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ArthurianAutobattler
{
    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
    /// <summary>
    /// Automatic warband + pew-pool persistence. No Save menu — writes JSON whenever
    /// the party changes, a wave ends, or Merlin advances the timeline.
    /// tip: pew-return-stars-night — after wave, survivors live in veterans/pews with ★ (party empty).
    /// tip: warband-pew-persist — full unhired pew pool
    /// persists until purchased or (if hired) dead. Heroes stay wave-only.
    /// </summary>
    [Serializable]
    public class WarbandMemberSave
    {
        public string unitID;
        public string characterName;
        public UnitType unitType;
        public CombatRole assignedRole;
        public int maxHealth;
        /// <summary>tip: warband-hp-persist — remaining HP. 0 with hasPersistedHp false means full.</summary>
        public int currentHealth;
        public bool hasPersistedHp;
        public int persistedHpMax;
        public int attackDamage;
        public float attackSpeed;
        public int baseHireCost;
        public TraitTag primaryTrait;
        public TraitTag hatedTrait;
        public TraitTag lovedTrait;
        /// <summary>tip: peasant-hit-victory — settled rival unitIDs after an experienced wave win.</summary>
        public List<string> resolvedRivalUnitIds;
        /// <summary>tip: peasant-hit-victory — former rival earned respect with the current party.</summary>
        public bool earnedPartyRespect;
        public List<string> respectedUnitIds;
        public int intelTierUnlocked;
        public int pewSeatIndex;
        public BodyPosture bodyPosture;
        public bool isSirenEnchantress;
        /// <summary>Train Ranged crossbow — can attack from BACK.</summary>
        public bool canAttackFromBack;
        /// <summary>Legacy ★ count — kept so old autosaves still load.</summary>
        public int victoryStars;
        /// <summary>Master Spec veteran rank (synced with victoryStars on load/save).</summary>
        public int veteranRank;
        public int battleSlotIndex;
        /// <summary>True when this row was written by schema 2+ (distinguishes missing isDeployed).</summary>
        public bool hasDeployFlag;
        public bool isDeployed = true;
        public bool isScouted;
        /// <summary>tip: scout-sell-battle-pews — gold paid on Hire (Sell = half).</summary>
        public int lastHirePaidGold;
        /// <summary>tip: difficulty-thieves — hidden pew Thief flag.</summary>
        public bool isHiddenThief;
        /// <summary>tip: thief-infection-cap — recruiter flag. Only three infectors per wave if possible.</summary>
        public bool isThiefInfector;
        /// <summary>tip: thief-intel-stop — wave-victory returnee cannot become a thief.</summary>
        public bool joinedFromWaveVictory;
        public int thiefGoldStolenThisNight;
        public bool sponsorsEdgeOffered;
        public bool hasSponsorsEdge;
        public int mediateCostReduction;
        /// <summary>tip: negotiate-bribe — per-unit bribe this wave.</summary>
        public bool isBribedThisWave;
        public int waveHireMarkupPaid;
        /// <summary>tip: church-panels-fear-price — waves this soul stayed unrecruited on a pew.</summary>
        public int pewUnrecruitedWaves;
        /// <summary>tip: victory-hearts — player favorite heart.</summary>
        public bool isFavorite;
        /// <summary>tip: pew-bookmark — player bookmark for an important pew recruit.</summary>
        public bool isBookmarked;
        /// <summary>tip: pew-change-exclamation — unacked pew change mark.</summary>
        public bool pewChangeUnacked;
        public bool isDraftHero;
        public bool persistsUntilKilled;
        public string hiddenTraitId;
        public int secretArchetype;
        public float potentialMultiplier = 1f;
        public bool traitAwakened;
        public bool hasAscended;
        public int wavesSurvived;
        public int trainedHP;
        public int trainedATK;
        public int trainedSPD;
        public int lastTrainWaveNumber = -1;
        /// <summary>tip: upgrade-hud — Dice Jackpot free hire survives wave reload.</summary>
        public bool hireCostForcedZero;
        public string modularPoseId;
        public string modularOutfitId;
        public string modularHeadId;
        public string modularWeaponId;
        public float skinTintR, skinTintG, skinTintB, skinTintA;
        public float hairTintR, hairTintG, hairTintB, hairTintA;
        public float armorTintR, armorTintG, armorTintB, armorTintA;
        // NOTE: Do NOT add List<WarbandMemberSave> here — Unity JsonUtility serialization
        // depth cycle (limit 10). Fusion trees use flat fusionParts + ownerUnitId.
    }

    /// <summary>
    /// One flat fusion-ingredient row. ownerUnitId = product unitID that consumed this part.
    /// Nested fusions: a part that is itself a product also appears as owner of deeper parts.
    /// </summary>
    [Serializable]
    public class WarbandFusionPartSave
    {
        public string ownerUnitId;
        public WarbandMemberSave member;
    }

    [Serializable]
    public class WarbandAutosaveData
    {
        /// <summary>2+ = Phase 1–2 fields (veteranRank, deploy, modular ids). Missing → treat as 1.</summary>
        public int schemaVersion = 2;
        public int night = 1;
        public int battleNumber = 1;
        public int playerGold = 250;
        /// <summary>tip: difficulty-thieves — Easy=0 / Normal=1 / Hard=2 for the run.</summary>
        public int runDifficulty = (int)GameDifficulty.Normal;
        /// <summary>tip: upgrade-hud — 1 when dice award fields were written. Old saves stay 0.</summary>
        public int diceAwardsSchema;
        public int trainingVouchers;
        public int freeRollsRemaining;
        public int freeRollGrantedNight;
        public bool diceWin20Plus;
        /// <summary>tip: negotiate-bribe — Free Bribe charges (consumed on use). Migrates from diceWin20Plus.</summary>
        public int freeBribeCharges;
        /// <summary>tip: draft-cap-rewards — 1 when draft-cap / reward fields were written.</summary>
        public int draftCapSchema;
        /// <summary>tip: church-panels-fear-price — 1 when wavesWonThisRun was written.</summary>
        public int fearPriceSchema;
        /// <summary>tip: warband-hp-persist — 1 when remaining HP fields were written.</summary>
        public int hpPersistSchema;
        public int wavesWonThisRun;
        /// <summary>tip: thief-intel-stop — infection-stopped notice already shown this run.</summary>
        public bool thiefInfectionStoppedNotified;
        public int unlockedDraftCap = 10;
        public int bonusFrontlineSlots;
        public int freeDiceRollsRemaining;
        public int giftJackpotSpinsRemaining;
        public bool nextWaveRecruitDiscountActive;
        public bool nextWavePeaceTreatyActive;
        public bool peaceTreatyLive;
        public int nextWaveBonusTownSeconds;
        public bool nextWaveHarderHordeActive;
        public int bountyTargetSeatIndex = -1;
        public string bountyTargetUnitId = "";
        public bool nextWaveFrontlineShieldActive;
        /// <summary>Currently hired warband (usually empty after wave — survivors live in veterans/pews).</summary>
        public List<WarbandMemberSave> survivors = new List<WarbandMemberSave>();
        /// <summary>Full unhired pew pool (persists until hired or dead). Also holds sold/returned troops.</summary>
        public List<WarbandMemberSave> veterans = new List<WarbandMemberSave>();
        /// <summary>Flat fusion ingredient snapshots (no nested List self-ref).</summary>
        public List<WarbandFusionPartSave> fusionParts = new List<WarbandFusionPartSave>();
    }

    public static class WarbandAutosave
    {
        private static string FilePath => Path.Combine(Application.persistentDataPath, "warband_autosave.json");
        private const string PrefsNight = "SomersetNight";
        private const string PrefsHasWarband = "SomersetHasWarbandAutosave";
        private const int MaxFusionDepth = 8;

        /// <summary>
        /// tip: hardcore-profile-story — player Continue is disabled. In-session wave
        /// continuity still uses Load(); leftover files are abandoned on boot.
        /// </summary>
        public static bool HasAutosave()
        {
            return false;
        }

        public static bool HasLegacyRunFiles()
        {
            if (File.Exists(FilePath) && PlayerPrefs.GetInt(PrefsHasWarband, 0) == 1)
                return true;
            for (int slot = 1; slot <= 3; slot++)
            {
                if (File.Exists(SlotPath(slot)) && PlayerPrefs.GetInt(SlotPrefsKey(slot), 0) == 1)
                    return true;
            }
            return false;
        }

        public static void ClearAllRunFiles()
        {
            Clear();
            for (int slot = 1; slot <= 3; slot++)
            {
                try
                {
                    if (File.Exists(SlotPath(slot))) File.Delete(SlotPath(slot));
                }
                catch { /* ignore */ }
                PlayerPrefs.SetInt(SlotPrefsKey(slot), 0);
            }
            PlayerPrefs.Save();
        }

        public static void SaveFromLoop(GameLoopManager loop, int playerGold)
        {
            if (loop == null) return;

            var data = new WarbandAutosaveData
            {
                schemaVersion = 2,
                night = Mathf.Max(1, loop.currentNight),
                battleNumber = loop.battleEngine != null ? Mathf.Max(1, loop.battleEngine.currentBattleNumber) : 1,
                playerGold = Mathf.Max(0, playerGold),
                runDifficulty = (int)loop.runDifficulty,
                diceAwardsSchema = 1,
                trainingVouchers = Mathf.Max(0, loop.trainingVouchers),
                freeRollsRemaining = Mathf.Max(0, DiceManager.Ensure().freeRollsRemaining),
                freeRollGrantedNight = Mathf.Max(0, DiceManager.Ensure().freeRollGrantedNight),
                freeBribeCharges = Mathf.Max(0, loop.freeBribeCharges),
                diceWin20Plus = loop.freeBribeCharges > 0,
                draftCapSchema = 1,
                fearPriceSchema = 1,
                hpPersistSchema = 1,
                wavesWonThisRun = Mathf.Max(0, loop.wavesWonThisRun),
                thiefInfectionStoppedNotified = loop.thiefInfectionStoppedNotified,
                unlockedDraftCap = Mathf.Clamp(loop.unlockedDraftCap, 10, 48),
                bonusFrontlineSlots = Mathf.Max(0, loop.bonusFrontlineSlots),
                freeDiceRollsRemaining = Mathf.Max(0, loop.freeDiceRollsRemaining),
                giftJackpotSpinsRemaining = Mathf.Max(0, DiceManager.Ensure().giftJackpotSpinsRemaining),
                nextWaveRecruitDiscountActive = loop.nextWaveRecruitDiscountActive,
                nextWavePeaceTreatyActive = loop.nextWavePeaceTreatyActive,
                peaceTreatyLive = loop.peaceTreatyLive,
                nextWaveBonusTownSeconds = Mathf.Max(0, loop.nextWaveBonusTownSeconds),
                nextWaveHarderHordeActive = loop.nextWaveHarderHordeActive,
                bountyTargetSeatIndex = loop.bountyTargetSeatIndex,
                bountyTargetUnitId = loop.bountyTargetUnitId ?? "",
                nextWaveFrontlineShieldActive = loop.nextWaveFrontlineShieldActive,
                survivors = new List<WarbandMemberSave>(),
                veterans = new List<WarbandMemberSave>(),
                fusionParts = new List<WarbandFusionPartSave>()
            };

            var seen = new HashSet<string>();

            if (loop.recruitedParty != null)
            {
                foreach (var r in loop.recruitedParty)
                {
                    if (r == null || string.IsNullOrEmpty(r.unitID)) continue;
                    data.survivors.Add(ToSaveFlat(r, data.fusionParts));
                    seen.Add(r.unitID);
                    // tip: scout-sell-battle-pews — persist only actual purchased intel (no free inflate).
                    if (r.intelTierUnlocked > 0)
                        GrudgeSaveManager.Instance?.RememberIntel(r.unitID, r.intelTierUnlocked);
                }
            }

            // tip: warband-pew-persist — persist EVERY unhired pew soul (not only veterans).
            if (loop.currentTownPool != null)
            {
                foreach (var r in loop.currentTownPool)
                {
                    if (r == null || string.IsNullOrEmpty(r.unitID) || seen.Contains(r.unitID)) continue;
                    if (RecruitInstance.IsLegendUnit(r.unitType)) continue;
                    data.veterans.Add(ToSaveFlat(r, data.fusionParts));
                    seen.Add(r.unitID);
                    if (r.intelTierUnlocked > 0)
                        GrudgeSaveManager.Instance?.RememberIntel(r.unitID, r.intelTierUnlocked);
                }
            }

            try
            {
                File.WriteAllText(FilePath, JsonUtility.ToJson(data, true));
                PlayerPrefs.SetInt(PrefsNight, data.night);
                PlayerPrefs.SetInt(PrefsHasWarband, 1);
                PlayerPrefs.Save();
                PlayerProfileStore.NotePurse(data.playerGold);
                PlayerProfileStore.NoteWaveWon(data.wavesWonThisRun);
                Debug.Log(
                    $"[DemonKnight] Autosaved night {data.night}: party {data.survivors.Count}, veterans {data.veterans.Count}, fusionParts {data.fusionParts.Count} → {FilePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[DemonKnight] Warband autosave failed: {e.Message}");
            }
        }

        /// <summary>
        /// Hired, trained, starred, fused, or fully scouted townsfolk keep progress across nights.
        /// tip: fix-survivor-stats-victory-morale — trained* / ★ must never drop on wave continue.
        /// </summary>
        public static bool IsVeteran(RecruitInstance r)
        {
            if (r == null) return false;
            // tip: scout-sell-battle-pews — scouted/hired/trained/starred keep progress; not free Full Report.
            if (r.lastHirePaidGold > 0) return true;
            if (r.assignedRole != CombatRole.Unassigned) return true;
            if (RecruitInstance.IsLegendUnit(r.unitType)) return true;
            if (r.trainedHP + r.trainedATK + r.trainedSPD > 0) return true;
            if (r.EffectiveVeteranRank > 0) return true;
            if (r.wavesSurvived > 0) return true;
            if (r.isScouted || r.intelTierUnlocked > 0) return true;
            return false;
        }

        public static WarbandAutosaveData Load()
        {
            if (!File.Exists(FilePath)) return null;
            try
            {
                var data = JsonUtility.FromJson<WarbandAutosaveData>(File.ReadAllText(FilePath));
                if (data == null) return null;
                if (data.survivors == null) data.survivors = new List<WarbandMemberSave>();
                if (data.veterans == null) data.veterans = new List<WarbandMemberSave>();
                if (data.fusionParts == null) data.fusionParts = new List<WarbandFusionPartSave>();
                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"[DemonKnight] Warband autoload failed: {e.Message}");
                return null;
            }
        }

        public static List<RecruitInstance> ToRecruitList(WarbandAutosaveData data)
        {
            var list = new List<RecruitInstance>();
            if (data?.survivors == null) return list;
            foreach (var s in data.survivors)
            {
                if (s == null || string.IsNullOrEmpty(s.unitID)) continue;
                list.Add(FromSaveFlat(s, data.fusionParts));
            }
            return list;
        }

        public static List<RecruitInstance> ToVeteranList(WarbandAutosaveData data)
        {
            var list = new List<RecruitInstance>();
            if (data?.veterans == null) return list;
            foreach (var s in data.veterans)
            {
                if (s == null || string.IsNullOrEmpty(s.unitID)) continue;
                list.Add(FromSaveFlat(s, data.fusionParts));
            }
            return list;
        }

        /// <summary>Overlay / insert saved veterans into the generated town pool (stats kept for rehire).</summary>
        public static void MergeVeteransIntoTown(List<RecruitInstance> townPool, List<RecruitInstance> veterans)
        {
            if (townPool == null || veterans == null || veterans.Count == 0) return;
            foreach (var v in veterans)
            {
                if (v == null || string.IsNullOrEmpty(v.unitID)) continue;
                int idx = townPool.FindIndex(t => t != null && t.unitID == v.unitID);
                if (idx >= 0)
                {
                    var dest = townPool[idx];
                    ApplyVeteranStats(v, dest);
                }
                else
                {
                    // Fused legends / unique IDs not in the RNG pew list — seat them in town.
                    townPool.Add(v);
                }
            }
        }

        public static void ApplyVeteranStats(RecruitInstance src, RecruitInstance dest)
        {
            if (src == null || dest == null) return;
            dest.characterName = src.characterName;
            dest.unitType = src.unitType;
            dest.assignedRole = src.assignedRole;
            dest.maxHealth = src.maxHealth;
            dest.currentHealth = src.currentHealth;
            dest.hasPersistedHp = src.hasPersistedHp;
            dest.persistedHpMax = src.persistedHpMax;
            dest.attackDamage = src.attackDamage;
            dest.attackSpeed = src.attackSpeed;
            dest.baseHireCost = src.baseHireCost;
            dest.primaryTrait = src.primaryTrait;
            dest.hatedTrait = src.hatedTrait;
            dest.lovedTrait = src.lovedTrait;
            dest.resolvedRivalUnitIds = src.resolvedRivalUnitIds != null
                ? new List<string>(src.resolvedRivalUnitIds)
                : dest.resolvedRivalUnitIds;
            dest.earnedPartyRespect = dest.earnedPartyRespect || src.earnedPartyRespect;
            dest.respectedUnitIds = src.respectedUnitIds != null
                ? new List<string>(src.respectedUnitIds)
                : dest.respectedUnitIds;
            // tip: scout-sell-battle-pews — merge purchased intel only (never force Full Report).
            dest.intelTierUnlocked = Mathf.Max(dest.intelTierUnlocked, src.intelTierUnlocked);
            dest.bodyPosture = src.bodyPosture;
            dest.isSirenEnchantress = src.isSirenEnchantress;
            dest.canAttackFromBack = src.canAttackFromBack || dest.canAttackFromBack;
            dest.veteranRank = Mathf.Max(dest.EffectiveVeteranRank, src.EffectiveVeteranRank);
            dest.victoryStars = dest.veteranRank;
            dest.battleSlotIndex = src.battleSlotIndex;
            dest.isDeployed = src.isDeployed;
            dest.isScouted = dest.isScouted || src.isScouted;
            dest.lastHirePaidGold = Mathf.Max(dest.lastHirePaidGold, src.lastHirePaidGold);
            dest.isHiddenThief = dest.isHiddenThief || src.isHiddenThief;
            dest.isThiefInfector = dest.isThiefInfector || src.isThiefInfector;
            dest.joinedFromWaveVictory = dest.joinedFromWaveVictory || src.joinedFromWaveVictory;
            dest.thiefGoldStolenThisNight = Mathf.Max(dest.thiefGoldStolenThisNight, src.thiefGoldStolenThisNight);
            dest.sponsorsEdgeOffered = dest.sponsorsEdgeOffered || src.sponsorsEdgeOffered;
            dest.hasSponsorsEdge = dest.hasSponsorsEdge || src.hasSponsorsEdge;
            dest.mediateCostReduction = Mathf.Max(dest.mediateCostReduction, src.mediateCostReduction);
            dest.isBribedThisWave = dest.isBribedThisWave || src.isBribedThisWave;
            dest.waveHireMarkupPaid = Mathf.Max(dest.waveHireMarkupPaid, src.waveHireMarkupPaid);
            dest.pewUnrecruitedWaves = Mathf.Max(dest.pewUnrecruitedWaves, src.pewUnrecruitedWaves);
            dest.isFavorite = dest.isFavorite || src.isFavorite;
            dest.isBookmarked = dest.isBookmarked || src.isBookmarked;
            dest.pewChangeUnacked = dest.pewChangeUnacked || src.pewChangeUnacked;
            dest.isDraftHero = dest.isDraftHero || src.isDraftHero;
            dest.persistsUntilKilled = dest.persistsUntilKilled || src.persistsUntilKilled;
            if (!string.IsNullOrEmpty(src.hiddenTraitId)) dest.hiddenTraitId = src.hiddenTraitId;
            if (src.potentialMultiplier > dest.potentialMultiplier)
                dest.potentialMultiplier = src.potentialMultiplier;
            if ((int)src.secretArchetype > (int)dest.secretArchetype)
                dest.secretArchetype = src.secretArchetype;
            dest.traitAwakened = dest.traitAwakened || src.traitAwakened;
            dest.hasAscended = dest.hasAscended || src.hasAscended;
            dest.wavesSurvived = Mathf.Max(dest.wavesSurvived, src.wavesSurvived);
            dest.trainedHP = Mathf.Max(dest.trainedHP, src.trainedHP);
            dest.trainedATK = Mathf.Max(dest.trainedATK, src.trainedATK);
            dest.trainedSPD = Mathf.Max(dest.trainedSPD, src.trainedSPD);
            dest.lastTrainWaveNumber = Mathf.Max(dest.lastTrainWaveNumber, src.lastTrainWaveNumber);
            dest.hireCostForcedZero = dest.hireCostForcedZero || src.hireCostForcedZero;
            if (dest.hireCostForcedZero) dest.baseHireCost = 0;
            if (!string.IsNullOrEmpty(src.modularPoseId)) dest.modularPoseId = src.modularPoseId;
            if (!string.IsNullOrEmpty(src.modularOutfitId)) dest.modularOutfitId = src.modularOutfitId;
            if (!string.IsNullOrEmpty(src.modularHeadId)) dest.modularHeadId = src.modularHeadId;
            if (!string.IsNullOrEmpty(src.modularWeaponId)) dest.modularWeaponId = src.modularWeaponId;
            if (src.skinTint.a > 0.01f) dest.skinTint = src.skinTint;
            if (src.hairTint.a > 0.01f) dest.hairTint = src.hairTint;
            if (src.armorTint.a > 0.01f) dest.armorTint = src.armorTint;
            if (src.pewSeatIndex > 0) dest.pewSeatIndex = src.pewSeatIndex;
            if (src.randomAvatar != null) dest.randomAvatar = src.randomAvatar;
            if (src.headSprite != null) dest.headSprite = src.headSprite;
            if (src.IsFusedLegend)
                dest.fusionIngredients = CardFusionSystem.CloneForFusionMemory(src)?.fusionIngredients;
            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(dest.unitID) : 0;
            dest.RefreshBodyPostureFromTraits(grudge);
        }

        public static void Clear()
        {
            try
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
            }
            catch { /* ignore */ }
            PlayerPrefs.SetInt(PrefsHasWarband, 0);
            PlayerPrefs.Save();
        }

        private static string SlotPath(int slot) =>
            Path.Combine(Application.persistentDataPath, $"warband_slot_{Mathf.Clamp(slot, 1, 3)}.json");

        private static string SlotPrefsKey(int slot) => $"SomersetSlot{Mathf.Clamp(slot, 1, 3)}";

        public static bool HasSlot(int slot)
        {
            _ = slot;
            return false;
        }

        public static string DescribeSlot(int slot)
        {
            slot = Mathf.Clamp(slot, 1, 3);
            if (!HasSlot(slot)) return $"Slot {slot}: empty";
            try
            {
                var data = JsonUtility.FromJson<WarbandAutosaveData>(File.ReadAllText(SlotPath(slot)));
                if (data == null) return $"Slot {slot}: empty";
                int vets = data.veterans != null ? data.veterans.Count : 0;
                int party = data.survivors != null ? data.survivors.Count : 0;
                return $"Slot {slot}: Night {data.night} | {data.playerGold}g | vets {vets} party {party}";
            }
            catch
            {
                return $"Slot {slot}: (unreadable)";
            }
        }

        public static bool CopyAutosaveToSlot(int slot)
        {
            _ = slot;
            Debug.LogWarning("[DemonKnight] Hardcore run — save slots cannot store a replayable wave.");
            return false;
        }

        public static bool LoadSlotIntoAutosave(int slot)
        {
            _ = slot;
            Debug.LogWarning("[DemonKnight] Hardcore run — load slots cannot resume a wave or reclaim rewards.");
            return false;
        }

        /// <summary>Scalar snapshot only — never nests List&lt;WarbandMemberSave&gt;.</summary>
        private static WarbandMemberSave ToMemberScalars(RecruitInstance r)
        {
            r.SyncVeteranRankFields();
            r.SyncModularIdsFromAppearance();
            var skin = r.skinTint.a > 0.01f ? r.skinTint : Color.clear;
            var hair = r.hairTint.a > 0.01f ? r.hairTint : Color.clear;
            var armor = r.armorTint.a > 0.01f ? r.armorTint : Color.clear;
            return new WarbandMemberSave
            {
                unitID = r.unitID,
                characterName = r.characterName,
                unitType = r.unitType,
                assignedRole = r.assignedRole,
                maxHealth = r.maxHealth,
                currentHealth = r.currentHealth,
                hasPersistedHp = r.hasPersistedHp,
                persistedHpMax = r.persistedHpMax,
                attackDamage = r.attackDamage,
                attackSpeed = r.attackSpeed,
                baseHireCost = r.baseHireCost,
                primaryTrait = r.primaryTrait,
                hatedTrait = r.hatedTrait,
                lovedTrait = r.lovedTrait,
                resolvedRivalUnitIds = r.resolvedRivalUnitIds != null
                    ? new List<string>(r.resolvedRivalUnitIds)
                    : new List<string>(),
                earnedPartyRespect = r.earnedPartyRespect,
                respectedUnitIds = r.respectedUnitIds != null
                    ? new List<string>(r.respectedUnitIds)
                    : new List<string>(),
                intelTierUnlocked = Mathf.Clamp(r.intelTierUnlocked, 0, 3),
                pewSeatIndex = r.pewSeatIndex,
                bodyPosture = r.bodyPosture,
                isSirenEnchantress = r.isSirenEnchantress,
                canAttackFromBack = r.canAttackFromBack,
                victoryStars = r.EffectiveVeteranRank,
                veteranRank = r.EffectiveVeteranRank,
                battleSlotIndex = r.battleSlotIndex,
                hasDeployFlag = true,
                isDeployed = r.isDeployed,
                isScouted = r.isScouted,
                lastHirePaidGold = r.lastHirePaidGold,
                isHiddenThief = r.isHiddenThief,
                isThiefInfector = r.isThiefInfector,
                joinedFromWaveVictory = r.joinedFromWaveVictory,
                thiefGoldStolenThisNight = r.thiefGoldStolenThisNight,
                sponsorsEdgeOffered = r.sponsorsEdgeOffered,
                hasSponsorsEdge = r.hasSponsorsEdge,
                mediateCostReduction = r.mediateCostReduction,
                isBribedThisWave = r.isBribedThisWave,
                waveHireMarkupPaid = r.waveHireMarkupPaid,
                pewUnrecruitedWaves = r.pewUnrecruitedWaves,
                isFavorite = r.isFavorite,
                isBookmarked = r.isBookmarked,
                pewChangeUnacked = r.pewChangeUnacked,
                isDraftHero = r.isDraftHero,
                persistsUntilKilled = r.persistsUntilKilled,
                hiddenTraitId = r.hiddenTraitId ?? "",
                secretArchetype = (int)r.secretArchetype,
                potentialMultiplier = r.potentialMultiplier,
                traitAwakened = r.traitAwakened,
                hasAscended = r.hasAscended,
                wavesSurvived = r.wavesSurvived,
                trainedHP = r.trainedHP,
                trainedATK = r.trainedATK,
                trainedSPD = r.trainedSPD,
                lastTrainWaveNumber = r.lastTrainWaveNumber,
                hireCostForcedZero = r.hireCostForcedZero,
                modularPoseId = r.modularPoseId ?? "",
                modularOutfitId = r.modularOutfitId ?? "",
                modularHeadId = r.modularHeadId ?? "",
                modularWeaponId = r.modularWeaponId ?? "",
                skinTintR = skin.r, skinTintG = skin.g, skinTintB = skin.b, skinTintA = skin.a,
                hairTintR = hair.r, hairTintG = hair.g, hairTintB = hair.b, hairTintA = hair.a,
                armorTintR = armor.r, armorTintG = armor.g, armorTintB = armor.b, armorTintA = armor.a
            };
        }

        private static WarbandMemberSave ToSaveFlat(RecruitInstance r, List<WarbandFusionPartSave> parts)
        {
            var s = ToMemberScalars(r);
            AppendFusionParts(r, parts, depth: 0, visited: new HashSet<string>());
            return s;
        }

        private static void AppendFusionParts(
            RecruitInstance owner,
            List<WarbandFusionPartSave> parts,
            int depth,
            HashSet<string> visited)
        {
            if (owner == null || parts == null) return;
            if (depth >= MaxFusionDepth) return;
            if (owner.fusionIngredients == null || owner.fusionIngredients.Count == 0) return;
            if (!string.IsNullOrEmpty(owner.unitID) && !visited.Add(owner.unitID))
                return; // cycle guard

            foreach (var ing in owner.fusionIngredients)
            {
                if (ing == null) continue;
                parts.Add(new WarbandFusionPartSave
                {
                    ownerUnitId = owner.unitID,
                    member = ToMemberScalars(ing)
                });
                AppendFusionParts(ing, parts, depth + 1, visited);
            }
        }

        private static RecruitInstance FromMemberScalars(WarbandMemberSave s)
        {
            int rank = Mathf.Max(0, Mathf.Max(s.veteranRank, s.victoryStars));
            var r = new RecruitInstance
            {
                unitID = s.unitID,
                characterName = s.characterName,
                unitType = s.unitType,
                assignedRole = s.assignedRole,
                maxHealth = s.maxHealth,
                currentHealth = s.currentHealth,
                hasPersistedHp = s.hasPersistedHp,
                persistedHpMax = s.persistedHpMax,
                attackDamage = s.attackDamage,
                attackSpeed = s.attackSpeed,
                baseHireCost = s.baseHireCost,
                primaryTrait = s.primaryTrait,
                hatedTrait = s.hatedTrait,
                lovedTrait = s.lovedTrait,
                resolvedRivalUnitIds = s.resolvedRivalUnitIds != null
                    ? new List<string>(s.resolvedRivalUnitIds)
                    : new List<string>(),
                earnedPartyRespect = s.earnedPartyRespect,
                respectedUnitIds = s.respectedUnitIds != null
                    ? new List<string>(s.respectedUnitIds)
                    : new List<string>(),
                // tip: scout-sell-battle-pews — load saved intel as-is (no free Full Report).
                intelTierUnlocked = Mathf.Clamp(s.intelTierUnlocked, 0, 3),
                pewSeatIndex = s.pewSeatIndex,
                bodyPosture = s.bodyPosture,
                isSirenEnchantress = s.isSirenEnchantress,
                canAttackFromBack = s.canAttackFromBack,
                victoryStars = rank,
                veteranRank = rank,
                battleSlotIndex = s.battleSlotIndex,
                isDeployed = !s.hasDeployFlag || s.isDeployed,
                isScouted = s.isScouted || s.intelTierUnlocked >= 1,
                lastHirePaidGold = s.lastHirePaidGold,
                isHiddenThief = s.isHiddenThief,
                isThiefInfector = s.isThiefInfector,
                joinedFromWaveVictory = s.joinedFromWaveVictory,
                thiefGoldStolenThisNight = s.thiefGoldStolenThisNight,
                sponsorsEdgeOffered = s.sponsorsEdgeOffered,
                hasSponsorsEdge = s.hasSponsorsEdge,
                mediateCostReduction = s.mediateCostReduction,
                isBribedThisWave = s.isBribedThisWave,
                waveHireMarkupPaid = s.waveHireMarkupPaid,
                pewUnrecruitedWaves = s.pewUnrecruitedWaves,
                isFavorite = s.isFavorite,
                isBookmarked = s.isBookmarked,
                pewChangeUnacked = s.pewChangeUnacked,
                isDraftHero = s.isDraftHero,
                persistsUntilKilled = s.persistsUntilKilled,
                hiddenTraitId = s.hiddenTraitId,
                secretArchetype = (SecretArchetype)s.secretArchetype,
                potentialMultiplier = s.potentialMultiplier > 0.01f ? s.potentialMultiplier : 1f,
                traitAwakened = s.traitAwakened,
                hasAscended = s.hasAscended,
                wavesSurvived = s.wavesSurvived,
                trainedHP = s.trainedHP,
                trainedATK = s.trainedATK,
                trainedSPD = s.trainedSPD,
                lastTrainWaveNumber = s.lastTrainWaveNumber,
                hireCostForcedZero = s.hireCostForcedZero,
                modularPoseId = s.modularPoseId,
                modularOutfitId = s.modularOutfitId,
                modularHeadId = s.modularHeadId,
                modularWeaponId = s.modularWeaponId,
                skinTint = new Color(s.skinTintR, s.skinTintG, s.skinTintB, s.skinTintA),
                hairTint = new Color(s.hairTintR, s.hairTintG, s.hairTintB, s.hairTintA),
                armorTint = new Color(s.armorTintR, s.armorTintG, s.armorTintB, s.armorTintA)
            };
            CardFusionSystem.SanitizeBaseUnitFusionFlags(r);
            r.SyncVeteranRankFields();
            HiddenPotentialSystem.MigrateLegacySpark(r);
            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(r.unitID) : 0;
            r.RefreshBodyPostureFromTraits(grudge);
            return r;
        }

        private static RecruitInstance FromSaveFlat(
            WarbandMemberSave s,
            List<WarbandFusionPartSave> parts,
            int depth = 0,
            HashSet<string> assembling = null)
        {
            if (s == null) return null;
            assembling ??= new HashSet<string>();
            var r = FromMemberScalars(s);
            if (depth >= MaxFusionDepth || parts == null || parts.Count == 0)
                return r;
            if (!string.IsNullOrEmpty(s.unitID) && !assembling.Add(s.unitID))
                return r; // cycle guard

            List<RecruitInstance> ings = null;
            for (int i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                if (part == null || part.member == null) continue;
                if (!string.Equals(part.ownerUnitId, s.unitID, StringComparison.Ordinal)) continue;
                ings ??= new List<RecruitInstance>();
                ings.Add(FromSaveFlat(part.member, parts, depth + 1, assembling));
            }
            if (ings != null && ings.Count > 0)
                r.fusionIngredients = ings;
            // Phase 1 invariant: base troops must never stay classified as fused legends.
            CardFusionSystem.SanitizeBaseUnitFusionFlags(r);
            return r;
        }
    }
}
