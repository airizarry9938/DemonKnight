// tip: boss-heavy-hit-priest-heal — bosses roll Heavy 1/6 for 3× ATK SMASH; Priest / Arch-Priest heal exactly +3 HP on one wounded ally; SoftPromote Persist untouched.
// tip: legend-unlock-scout-gates — Priest / Arch-Priest successful Heal rolls add +3 HP on top of heal ATK; SoftPromote Persist untouched.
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
// tip: get-hit-slot — incoming hits play Tab 7 Get Hit; dice Block plays Defend; empty Get Hit falls back to Defend; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — companion tip bump; SoftPromote Persist untouched.
// tip: battle-bg-fullscreen — battle BG cover fullscreen; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ArthurianAutobattler
{
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: timer-auto-march-countdown — Horde timer 0 → 10s auto-march companion; SoftPromote Persist untouched.
    // tip: trait-rivalry-renames — Volunteer/Crusader companion; SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — battle tokens static Tab 6 Peasant/Warrior/Knight (evil) slots; SoftPromote Persist untouched.
    // tip: overhaul-autobattler-cs0246 — FlockEconomy token kept so a stale Downloads Sync accepts this body; victory gold is GameLoop.BuildVictoryLedger. SoftPromote Persist untouched.
    // tip: survive-wave-gold — wave survivors +20g each (was +10); SoftPromote Persist untouched.
    // tip: pew-return-stars-night — survivors return to pews with ★; loss continues mid-run; SoftPromote Persist untouched.
    // tip: warband-pew-persist — pew pool persists / loss continue screen; SoftPromote Persist untouched.
    // tip: battle-class-sprite-slots — battle tokens use Tab 6 class sprites, not church pew art; SoftPromote Persist untouched.
    // tip: pause-dice-mediate-warband-priests — Priests heal full warband; SoftPromote Persist untouched.
    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
    // tip: fix-error-pause-lognoise — demote Play Mode milestone logs (Console Error Pause was freezing Editor).
    // tip: rivalry-highlight — AutoBattler companion; SoftPromote Persist untouched.
    // tip: battle-attack-leap — every attack leaps the sprite toward the directed unit; SoftPromote Persist untouched.
    // tip: battle-dice-turns — every living unit rolls a hidden d6, including FRONT; FRONT/BACK only choose who enemies hit first; SoftPromote Persist untouched.
    // tip: battle-alt-turns — living good and evil alternate one unit at a time (not all-good then all-evil); SoftPromote Persist untouched.
    // tip: row-attack-defense — any number of deployed attackers; BACK volleys, FRONT defends; SoftPromote Persist untouched.
    // tip: negotiate-bribe — per-unit rivalry/friend combat tags at battle start; SoftPromote Persist untouched.
    // tip: march-sprite-highlight — EnsureExists creates the engine when Downloads scenes never built one; SoftPromote Persist untouched.
    // tip: no-gold-on-wipe — wave loss or warband wipe pays no wave gold and does not advance the night as a victory; SoftPromote Persist untouched.
    public class AutoBattlerEngine : MonoBehaviour
    {
        public DemonHordeGenerator hordeGenerator;
        public int currentBattleNumber = 1;
        public int finalBossWave = 10;
        public bool isBattling = false;
        /// <summary>Blocks re-entrant EndBattle (double victory wire / double Next Night).</summary>
        private bool endingBattle;
        /// <summary>Line-pierce column width. Acting and targeting are no longer capped at 6.</summary>
        public int frontlineSize = 6;
        [Tooltip("Seconds of paced combat time kept for old serialized scenes. Dice turns use the watched-beat cap instead.")]
        [Range(0.25f, 2.5f)]
        public float volleyInterval = 1.0f;
        /// <summary>tip: battle-dice-turns — max unscaled seconds before the next unit may act. Tab 7 holds never stretch this.</summary>
        public const float WatchedBeatCapSec = 0.22f;
        /// <summary>Floor so a 48-unit warband still shows which unit acted.</summary>
        public const float WatchedBeatFloorSec = 0.08f;
        /// <summary>Large sides shrink the beat so one side stays near this many unscaled seconds.</summary>
        public const float WatchedSideBudgetSec = 2.6f;

        /// <summary>
        /// tip: march-sprite-highlight — find the scene engine, or create one with horde + visualizer
        /// so March is never blocked just because the Downloads scene skipped Arthurian scene build.
        /// </summary>
        public static AutoBattlerEngine EnsureExists()
        {
            var existing = FindFirstObjectByType<AutoBattlerEngine>();
            if (existing != null)
            {
                existing.EnsureBattleHosts();
                return existing;
            }

            GameObject host = GameLoopManager.Instance != null
                ? GameLoopManager.Instance.gameObject
                : new GameObject("AutoBattlerEngine");
            var engine = host.GetComponent<AutoBattlerEngine>();
            if (engine == null) engine = host.AddComponent<AutoBattlerEngine>();
            engine.EnsureBattleHosts();
            Debug.Log("[DemonKnight] AutoBattlerEngine.EnsureExists — created (tip march-sprite-highlight)");
            return engine;
        }

        /// <summary>Wire horde generator and battlefield visualizer when the scene never placed them.</summary>
        public void EnsureBattleHosts()
        {
            if (hordeGenerator == null)
                hordeGenerator = FindFirstObjectByType<DemonHordeGenerator>();
            if (hordeGenerator == null)
            {
                var hordeGo = new GameObject("DemonHordeGenerator");
                hordeGenerator = hordeGo.AddComponent<DemonHordeGenerator>();
            }

            if (BattlefieldVisualizer.Instance == null
                && FindFirstObjectByType<BattlefieldVisualizer>() == null)
            {
                var vizGo = new GameObject("BattlefieldVisualizer");
                vizGo.AddComponent<BattlefieldVisualizer>();
            }
        }

        [Header("Pacing")]
        [Tooltip("Combat time scale. 1 = full speed; lower = slower/more tense. Default 0.38.")]
        [Range(0.15f, 1.25f)]
        public float combatPace = 0.38f;
        [Tooltip("Extra pause (seconds, unscaled by combatPace) after each attack resolves.")]
        [Range(0f, 0.75f)]
        public float attackResolvePause = 0.12f;

        private List<CombatUnit> playerArmy = new List<CombatUnit>();
        private List<CombatUnit> demonArmy = new List<CombatUnit>();
        private Dictionary<string, Sprite> spriteLookup = new Dictionary<string, Sprite>();

        public void StartAutoBattle(List<RecruitInstance> recruitedParty)
        {
            EnsureBattleHosts();
            BattlefieldVisualizer.Instance?.ClearAllActors();

            List<RecruitInstance> combatRoster = new List<RecruitInstance>();
            spriteLookup.Clear();
            var layout = StageLayoutProfile.Load();
            layout?.EnsureSlotCounts();
            int nextSlot = 0;

            foreach (var r in recruitedParty)
            {
                if (r == null) continue;
                // tip: row-attack-defense — every deployed unit marches (cap 48 good LEFT slots). No 6-attacker cap.
                if (!r.isDeployed) continue;
                if (nextSlot >= StageLayoutProfile.PlayerBattleCount) break;

                // Sequential formation slots 0..47 (front aisle-outward; columns of 6 for line-pierce).
                int slot = nextSlot;
                nextSlot++;

                int bonusHp = 0, bonusAtk = 0, bonusSpd = 0;
                if (layout != null && slot >= 0 && slot < layout.playerBattleSlots.Count
                    && layout.playerBattleSlots[slot] != null)
                {
                    var cfg = layout.playerBattleSlots[slot];
                    bonusHp = cfg.bonusHP;
                    bonusAtk = cfg.bonusATK;
                    bonusSpd = cfg.bonusSPD;
                }

                // tip: fix-survivor-stats-victory-morale — full clone (trained/★/morale) so
                // permanent buffs never double-stack and never mutate the pew/warband instance.
                RecruitInstance copy = RecruitInstance.CloneForBattle(r, bonusHp, bonusAtk, bonusSpd);
                if (copy == null) continue;
                copy.battleSlotIndex = slot;
                // Keep canonical slot for upkeep / next wave.
                r.battleSlotIndex = slot;
                combatRoster.Add(copy);
                // tip: stable-tab6-battle-sprites / battle-class-sprite-slots — do NOT feed church pew
                // randomAvatar/bodySprite into battle. Unit stats stay on RecruitInstance/CombatUnit;
                // battleground art resolves via Architect Tab 6 class slots only (static per class).
                // Same unit data, different visual slots (Tab 4/pew vs Tab 6/battle).
            }

            SomersetRunes.ApplyMorganasMirrorClone(combatRoster);
            var loopFront = GameLoopManager.Instance ?? FindFirstObjectByType<GameLoopManager>();
            DraftCapRewards.ApplyBattleStartMods(loopFront, this, combatRoster);
            PartySynergyEvaluator.ApplyBattleModifiers(combatRoster);
            PerkDraftManager.Instance?.ApplyCombatPerksToParty(combatRoster);
            ApplyLegendRivalries(combatRoster);
            ApplyUsurpationStarterLegends(combatRoster);

            // Re-stamp unique slots 0..47 after pact clones / mirror so line-pierce columns stay valid.
            // tip: row-attack-defense — pact extras may push past the old 6, still within 48 slots.
            for (int i = 0; i < combatRoster.Count && i < StageLayoutProfile.PlayerBattleCount; i++)
            {
                if (combatRoster[i] == null) continue;
                combatRoster[i].battleSlotIndex = i;
            }

            playerArmy.Clear();
            bool hellfire = SomersetRunes.IsPact(DemonicPactID.HellfireSteel);

            foreach (var r in combatRoster)
            {
                if (r == null) continue;
                int atk = r.attackDamage;
                float aps = Mathf.Clamp(r.attackSpeed, 1.0f, 2.0f);
                if (hellfire && (r.unitType == UnitType.Warrior || r.unitType == UnitType.Knight))
                {
                    atk *= 2;
                    aps = 2.0f;
                }

                // Sir Percival: +15% ATK per wave survived (victory stars).
                if (r.unitType == UnitType.SirPercival && r.victoryStars > 0)
                    atk = Mathf.Max(1, Mathf.RoundToInt(atk * (1f + 0.15f * r.victoryStars)));

                // Sir Tristan: canAttackFromBack + 25% SPD.
                if (r.unitType == UnitType.SirTristan)
                {
                    r.canAttackFromBack = true;
                    aps = Mathf.Min(3.0f, aps * 1.25f);
                }

                // Mordred: +15% ATK per positive staged grudge.
                if (r.unitType == UnitType.Mordred)
                {
                    int grudges = GrudgeSaveManager.Instance != null
                        ? GrudgeSaveManager.Instance.CountPositiveStagedGrudges()
                        : 0;
                    if (grudges > 0)
                        atk = Mathf.Max(1, Mathf.RoundToInt(atk * (1f + 0.15f * grudges)));
                }

                // IronLung: +20% max HP before combat.
                int hp = r.maxHealth;
                if (r.hiddenTraitId == HiddenPotentialSystem.TraitIronLung)
                    hp = Mathf.Max(1, Mathf.RoundToInt(hp * 1.20f));
                // Glutton: −10% ATK.
                if (r.hiddenTraitId == HiddenPotentialSystem.TraitGlutton)
                    atk = Mathf.Max(1, Mathf.RoundToInt(atk * 0.90f));

                CombatUnit cu = new CombatUnit
                {
                    unitID = r.unitID,
                    unitName = r.characterName,
                    unitType = r.unitType,
                    assignedRole = r.assignedRole,
                    isDemon = false,
                    isSirenEnchantress = r.isSirenEnchantress,
                    primaryTrait = r.primaryTrait,
                    maxHealth = hp,
                    currentHealth = r.GetBattleStartCurrentHealth(hp),
                    attackDamage = atk,
                    attacksPerSecond = aps,
                    battleSlotIndex = r.battleSlotIndex,
                    canAttackFromBack = (r.canAttackFromBack && r.unitType != UnitType.Warrior)
                                       || r.unitType == UnitType.SirTristan,
                    cannotBeHealed = hellfire && (r.unitType == UnitType.Warrior || r.unitType == UnitType.Knight),
                    maxHpDrainPerSecond = hellfire && (r.unitType == UnitType.Warrior || r.unitType == UnitType.Knight)
                        ? hp * 0.05f : 0f,
                    hiddenTraitId = r.hiddenTraitId,
                    secretArchetype = r.secretArchetype,
                    traitAwakened = r.traitAwakened,
                    martyrsWard = r.hiddenTraitId == HiddenPotentialSystem.TraitMartyrsWard,
                    sleeperSpikeArmed = r.hiddenTraitId == HiddenPotentialSystem.TraitSleeperSpike,
                    veteranRank = r.EffectiveVeteranRank,
                    hasSponsorsEdge = r.hasSponsorsEdge,
                    critChance = r.StarCritBlockBonus(),
                    blockChance = r.StarCritBlockBonus(),
                    folkHeroAura = r.unitType == UnitType.Peasant && r.EffectiveVeteranRank >= 3,
                    vanguardCleave = r.unitType == UnitType.Warrior && r.EffectiveVeteranRank >= 3,
                    bulwarkKnight = r.unitType == UnitType.Knight && r.EffectiveVeteranRank >= 3
                };
                cu.ResetAttackCooldown();
                playerArmy.Add(cu);
            }

            _combatTurnIndex = 0;

            demonArmy = hordeGenerator.GenerateHordeForBattle(currentBattleNumber);
            ApplyEndlessHourglassPressure(demonArmy);
            SpawnLustSirensIntoHorde(demonArmy);

            // Balance V2: bosses start wave 3+.
            bool spawnedBoss = false;
            if (currentBattleNumber >= 3)
            {
                float mult = 1f + ((currentBattleNumber - 1) * hordeGenerator.statScalePerBattle);
                var waveBoss = hordeGenerator.SpawnCorruptedLegendBoss(currentBattleNumber, mult);
                demonArmy.Insert(0, waveBoss);
                spawnedBoss = waveBoss != null;
                // King Lot (lore wave 5): summons 2 Frenzied Imps on spawn — keyed by UnitType, not wave#.
                if (waveBoss != null && waveBoss.unitType == UnitType.BossKingLot)
                {
                    demonArmy.Insert(1, DemonHordeGenerator.MakeImp(9001, mult));
                    demonArmy.Insert(2, DemonHordeGenerator.MakeImp(9002, mult));
                }
            }

            // tip: row-attack-defense — every living demon can act; visual slots wrap at EnemyBattleCount.
            for (int i = 0; i < demonArmy.Count; i++)
            {
                if (demonArmy[i] == null) continue;
                demonArmy[i].battleSlotIndex = i < StageLayoutProfile.EnemyBattleCount
                    ? i
                    : (i % StageLayoutProfile.EnemyBattleCount);
                demonArmy[i].ResetAttackCooldown();
            }
            ApplyFolkHeroAuras();
            TriggerBattleStartPassives();
            _phaseQueue = null;
            _phaseIndex = 0;
            _watchedBeatTimer = 0f;
            _postAttackPauseTimer = 0f;
            isBattling = true;
            // tip: battle-moves-after-wave1 — legend must come back after the video wait,
            // and Tab 7 profiles must reload for the new wave's actors.
            try { CombatPresentationPlayer.InvalidateCache(); }
            catch { /* soft */ }
            try { BattleCombatLegendHUD.Ensure()?.ShowForBattle(); }
            catch { /* soft */ }
            // tip: negotiate-bribe — defer tags until visualizer has spawned actors.
            _pendingNegotiateLinkRoster = combatRoster;
            BattlefieldVisualizer.Instance?.EnsureParallaxHost();
            // Phase 4 — boss wave micro-shake.
            if (spawnedBoss)
                StageParallaxController.MicroShake();

            // Boss waves: bottom-of-frame dialog before steel flies.
            // Requires Assets/Scripts/Combat/BattleBossDialogUI.cs (on Sync ScriptPaths).
            var dialogBoss = demonArmy.FirstOrDefault(d => d != null && BattleBossDialogUI.IsBossType(d.unitType));
            if (dialogBoss != null)
                BattleBossDialogUI.ShowForBoss(dialogBoss);
            else
                BattleBossDialogUI.Hide();
        }

        List<RecruitInstance> _pendingNegotiateLinkRoster;

        /// <summary>
        /// tip: negotiate-bribe — floating −ATK RIVALRY (purple) / +ATK FRIEND (gold) at battle start.
        /// </summary>
        void TryFlushNegotiateLinkTags()
        {
            if (_pendingNegotiateLinkRoster == null) return;
            var viz = BattlefieldVisualizer.Instance;
            if (viz == null) return;
            Color rivalCol = new Color(0.70f, 0.28f, 0.85f, 1f);
            Color friendCol = new Color(0.90f, 0.72f, 0.18f, 1f);
            var roster = _pendingNegotiateLinkRoster;
            _pendingNegotiateLinkRoster = null;
            for (int i = 0; i < roster.Count && i < playerArmy.Count; i++)
            {
                var copy = roster[i];
                var cu = playerArmy[i];
                if (copy == null || cu == null) continue;
                var links = RivalryEvaluator.EvaluateUnitLinks(copy, roster);
                if (links.penaltyATK > 0)
                    viz.SpawnPopup(cu, $"-{links.penaltyATK} ATK RIVALRY", rivalCol);
                else if (links.bonusATK > 0)
                    viz.SpawnPopup(cu, $"+{links.bonusATK} ATK FRIEND", friendCol);
            }
        }

        private void ApplyUsurpationStarterLegends(List<RecruitInstance> roster)
        {
            if (!SomersetRunes.IsPact(DemonicPactID.Usurpation)) return;
            // Scale 70% at wave 1 → 100% by wave 4 (Balance V2).
            float scale = Mathf.Lerp(0.70f, 1f, Mathf.Clamp01((currentBattleNumber - 1) / 3f));

            if (currentBattleNumber == 1 && !roster.Any(u => u.unitType == UnitType.Mordred))
            {
                roster.Add(new RecruitInstance
                {
                    unitID = "pact_mordred", characterName = "Mordred (Pact)", unitType = UnitType.Mordred,
                    maxHealth = Mathf.RoundToInt(260 * scale), attackDamage = Mathf.RoundToInt(36 * scale),
                    attackSpeed = 1.8f, primaryTrait = TraitTag.Outlaw,
                    assignedRole = CombatRole.FrontlineTank, intelTierUnlocked = 3
                });
            }
            if (currentBattleNumber == 1 && !roster.Any(u => u.unitType == UnitType.MorganLeFay && u.unitID == "pact_morgan"))
            {
                roster.Add(new RecruitInstance
                {
                    unitID = "pact_morgan", characterName = "Morgan le Fay (Pact)", unitType = UnitType.MorganLeFay,
                    maxHealth = Mathf.RoundToInt(175 * scale), attackDamage = Mathf.RoundToInt(24 * scale),
                    attackSpeed = 1.5f, primaryTrait = TraitTag.Outlaw,
                    assignedRole = CombatRole.BacklineRanged, intelTierUnlocked = 3,
                    canAttackFromBack = true
                });
            }

            // Persist pact Mordred into hired party so he survives wave disband.
            var loop = GameLoopManager.Instance;
            if (loop?.recruitedParty != null
                && currentBattleNumber == 1
                && !loop.recruitedParty.Any(u => u != null && u.unitType == UnitType.Mordred))
            {
                var m = roster.FirstOrDefault(u => u.unitType == UnitType.Mordred);
                if (m != null)
                    loop.recruitedParty.Add(CardFusionSystem.CloneForFusionMemory(m));
            }
        }

        private void ApplyEndlessHourglassPressure(List<CombatUnit> horde)
        {
            if (GameLoopManager.Instance == null) return;
            float spent = GameLoopManager.Instance.townSecondsSpentThisPhase;
            int extraLords = SomersetRunes.GetEndlessHourglassExtraDreadLords(spent);
            float mult = 1f + ((currentBattleNumber - 1) * hordeGenerator.statScalePerBattle);
            for (int i = 0; i < extraLords; i++)
            {
                horde.Add(new CombatUnit
                {
                    unitID = $"hourglass_lord_{i}", unitName = "Hourglass Dread Lord",
                    unitType = UnitType.DemonDreadLord, isDemon = true, isUnorganized = true, powerValue = 18,
                    maxHealth = Mathf.RoundToInt(185 * mult), currentHealth = Mathf.RoundToInt(185 * mult),
                    attackDamage = Mathf.RoundToInt(26 * mult), attacksPerSecond = Random.Range(0.9f, 1.8f)
                });
            }
        }

        private void SpawnLustSirensIntoHorde(List<CombatUnit> horde)
        {
            if (!SomersetRunes.IsSinActive(SinRuneID.Lust)) return;
            int count = Mathf.Max(1, Mathf.RoundToInt(horde.Count * 0.25f));
            float mult = 1f + ((currentBattleNumber - 1) * hordeGenerator.statScalePerBattle);
            for (int i = 0; i < count; i++)
            {
                horde.Add(new CombatUnit
                {
                    unitID = $"siren_{i}", unitName = "Siren Enchantress",
                    unitType = UnitType.SirenEnchantress, isDemon = true, isSirenEnchantress = true,
                    isUnorganized = true, powerValue = 8,
                    maxHealth = Mathf.RoundToInt(70 * mult), currentHealth = Mathf.RoundToInt(70 * mult),
                    attackDamage = Mathf.RoundToInt(10 * mult), attacksPerSecond = Random.Range(1.2f, 1.8f)
                });
            }
        }

        private void ApplyLegendRivalries(List<RecruitInstance> party)
        {
            bool hasArthur = party.Any(u => u.unitType == UnitType.KingArthur);
            bool hasLancelot = party.Any(u => u.unitType == UnitType.SirLancelot);
            bool hasMorgan = party.Any(u => u.unitType == UnitType.MorganLeFay);
            bool hasMordred = party.Any(u => u.unitType == UnitType.Mordred);

            foreach (var u in party)
            {
                if (hasArthur && hasLancelot)
                {
                    if (hasMorgan && (u.unitType == UnitType.KingArthur || u.unitType == UnitType.SirLancelot))
                        u.attackDamage = Mathf.Max(1, u.attackDamage - 4);
                    else if (u.unitType == UnitType.SirLancelot)
                        u.attackSpeed = Mathf.Min(2.0f, u.attackSpeed + 0.2f);
                }

                if (hasMordred && (u.primaryTrait == TraitTag.Loyalist || u.primaryTrait == TraitTag.Noble))
                    u.attackDamage = Mathf.Max(1, u.attackDamage - 3);
            }
        }

        private void TriggerBattleStartPassives()
        {
            if (playerArmy.Any(u => u.unitType == UnitType.LadyOfTheLake))
            {
                foreach (var ally in playerArmy.OrderBy(u => u.maxHealth).Take(3))
                    ally.shieldHealth += 45;
            }

            if (playerArmy.Any(u => u.unitType == UnitType.Captain))
            {
                foreach (var ally in playerArmy)
                    ally.attacksPerSecond = Mathf.Min(2.0f, ally.attacksPerSecond + 0.25f);
            }

            if (demonArmy.Any(d => d.unitType == UnitType.BossVortigern))
            {
                foreach (var ally in playerArmy.Where(u =>
                             u.primaryTrait == TraitTag.Coward || u.primaryTrait == TraitTag.Drunkard))
                    ally.attacksPerSecond = Mathf.Max(0.7f, ally.attacksPerSecond - 0.3f);
            }

            ApplyFifteenLegendPassives();
        }

        /// <summary>Playable-legend combat passives (Merlin narrative-only; UnitType kept).</summary>
        void ApplyFifteenLegendPassives()
        {
            bool anyOtherLegend(CombatUnit self) =>
                playerArmy.Any(u => u != null && u != self && u.IsAlive && RecruitInstance.IsLegendUnit(u.unitType));

            // Sir Kay: +20% ATK when no other Legend deployed.
            foreach (var kay in playerArmy.Where(u => u.unitType == UnitType.SirKay && u.IsAlive))
            {
                if (!anyOtherLegend(kay))
                    kay.attackDamage = Mathf.Max(1, Mathf.RoundToInt(kay.attackDamage * 1.20f));
            }

            // Lady Guinevere: heal all allies in her row 10% max HP at battle start.
            foreach (var g in playerArmy.Where(u =>
                         (u.unitType == UnitType.Guinevere || u.unitType == UnitType.LadyGuinevere) && u.IsAlive))
            {
                bool front = g.IsFrontRow;
                foreach (var ally in playerArmy.Where(a => a.IsAlive && a.IsFrontRow == front))
                {
                    int heal = Mathf.Max(1, Mathf.RoundToInt(ally.maxHealth * 0.10f));
                    ally.currentHealth = Mathf.Min(ally.maxHealth, ally.currentHealth + heal);
                    BattlefieldVisualizer.Instance?.SpawnPopup(ally, $"+{heal}", Color.green);
                }
            }

            // Arch Priest: +15% max HP to adjacent allies (battleSlotIndex ± 1).
            foreach (var priest in playerArmy.Where(u =>
                         (u.unitType == UnitType.Priest || u.unitType == UnitType.ArchPriestOfGlastonbury)
                         && u.IsAlive))
            {
                foreach (var ally in playerArmy.Where(a =>
                             a.IsAlive && a != priest
                             && Mathf.Abs(a.battleSlotIndex - priest.battleSlotIndex) == 1))
                {
                    int bonus = Mathf.Max(1, Mathf.RoundToInt(ally.maxHealth * 0.15f));
                    ally.maxHealth += bonus;
                    ally.currentHealth += bonus;
                }
            }

            // King Arthur: +15% ATK and +15% HP to all deployed allies (Round Table).
            if (playerArmy.Any(u => u.unitType == UnitType.KingArthur && u.IsAlive))
            {
                foreach (var ally in playerArmy.Where(a => a.IsAlive))
                {
                    ally.attackDamage = Mathf.Max(1, Mathf.RoundToInt(ally.attackDamage * 1.15f));
                    int hpBonus = Mathf.Max(1, Mathf.RoundToInt(ally.maxHealth * 0.15f));
                    ally.maxHealth += hpBonus;
                    ally.currentHealth += hpBonus;
                }
            }

            // Nimue: MartyrsWard to nearest frontline ally.
            foreach (var nimue in playerArmy.Where(u => u.unitType == UnitType.Nimue && u.IsAlive))
            {
                var nearest = playerArmy
                    .Where(a => a.IsAlive && a.IsFrontRow && a != nimue)
                    .OrderBy(a => Mathf.Abs(a.battleSlotIndex - nimue.battleSlotIndex))
                    .FirstOrDefault();
                if (nearest != null)
                {
                    nearest.martyrsWard = true;
                    BattlefieldVisualizer.Instance?.SpawnPopup(nearest, "WARD!", new Color(0.6f, 0.9f, 1f));
                }
            }

            // Morgan le Fay: −15% enemy frontline ATK at combat start.
            if (playerArmy.Any(u => u.unitType == UnitType.MorganLeFay && u.IsAlive))
            {
                foreach (var foe in demonArmy.Where(d => d != null && d.IsAlive))
                {
                    // Horde has no formation; every living demon is a legal target.
                    foe.attackDamage = Mathf.Max(1, Mathf.RoundToInt(foe.attackDamage * 0.85f));
                }
            }

            ApplyHiddenPotentialBattleStart();
        }

        /// <summary>Baptism by Fire + MythicVessel auras + MartyrsWard self-flag.</summary>
        void ApplyHiddenPotentialBattleStart()
        {
            var loop = DemonKnightCompatApi.ResolveLoop() ?? GameLoopManager.Instance;
            var party = loop?.recruitedParty;

            foreach (var u in playerArmy)
            {
                if (u == null || !u.IsAlive || u.isDemon) continue;

                if (!u.traitAwakened && !string.IsNullOrEmpty(u.hiddenTraitId))
                {
                    bool scouted = false;
                    if (party != null)
                    {
                        foreach (var r in party)
                        {
                            if (r == null || r.unitID != u.unitID) continue;
                            scouted = r.isScouted;
                            if (!r.traitAwakened)
                            {
                                r.traitAwakened = true;
                                LegendUnlockManager.Ensure()?.NotifyHiddenPotentialAwakened(r);
                            }
                            break;
                        }
                    }
                    if (scouted || u.secretArchetype != SecretArchetype.Volunteer)
                    {
                        u.traitAwakened = true;
                        BattlefieldVisualizer.Instance?.SpawnPopup(
                            u, "AWAKENED!", new Color(1f, 0.85f, 0.2f));
                    }
                }

                if (u.hiddenTraitId == HiddenPotentialSystem.TraitMartyrsWard)
                    u.martyrsWard = true;
            }

            bool pendragon = playerArmy.Any(u =>
                u != null && u.IsAlive && u.hiddenTraitId == HiddenPotentialSystem.TraitPendragonBlood);
            bool grail = playerArmy.Any(u =>
                u != null && u.IsAlive && u.hiddenTraitId == HiddenPotentialSystem.TraitGrailTouched);
            bool fae = playerArmy.Any(u =>
                u != null && u.IsAlive && u.hiddenTraitId == HiddenPotentialSystem.TraitFaeKissed);
            if (!pendragon && !grail && !fae) return;

            foreach (var ally in playerArmy.Where(a => a != null && a.IsAlive && !a.isDemon))
            {
                if (pendragon)
                {
                    ally.attackDamage = Mathf.Max(1, Mathf.RoundToInt(ally.attackDamage * 1.10f));
                    BattlefieldVisualizer.Instance?.SpawnPopup(ally, "PENDRAGON!", new Color(1f, 0.75f, 0.2f));
                }
                if (grail)
                {
                    ally.shieldHealth += 15;
                    BattlefieldVisualizer.Instance?.SpawnPopup(ally, "GRAIL!", new Color(0.6f, 0.9f, 1f));
                }
                if (fae)
                {
                    ally.attacksPerSecond = Mathf.Min(3f, ally.attacksPerSecond * 1.10f);
                    BattlefieldVisualizer.Instance?.SpawnPopup(ally, "FAE!", new Color(0.85f, 0.6f, 1f));
                }
            }
        }

        int _combatTurnIndex;
        private float _postAttackPauseTimer;
        /// <summary>tip: battle-alt-turns — interleaved good/evil living units for the current round.</summary>
        private List<CombatUnit> _phaseQueue;
        private int _phaseIndex;
        private float _watchedBeatTimer;

        enum BattleDiceFace { Attack, Block, Miss, Heal, Betray, Stun, Heavy }

        static readonly BattleDiceFace[] NormalDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Miss,
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Miss
        };
        /// <summary>
        /// tip: enemy-stun — enemy d6. Face 6 was Miss, the weakest enemy face, and is now Stun.
        /// Attack 2/6, Block 2/6, Miss 1/6, Stun 1/6. Player Normal and job tables stay.
        /// </summary>
        static readonly BattleDiceFace[] EnemyDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Miss,
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Stun
        };
        /// <summary>
        /// tip: boss-heavy-hit-priest-heal — UnitType names that start with Boss use this d6.
        /// Attack, Block, Miss, Heavy, Block, Stun. Heavy is 1 in 6 and strikes one legal target
        /// for 3× the boss’s current attack damage. Regular demons keep EnemyDiceTable.
        /// </summary>
        static readonly BattleDiceFace[] BossDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Miss,
            BattleDiceFace.Heavy, BattleDiceFace.Block, BattleDiceFace.Stun
        };
        static readonly BattleDiceFace[] HealerDiceTable =
        {
            BattleDiceFace.Heal, BattleDiceFace.Heal, BattleDiceFace.Heal,
            BattleDiceFace.Heal, BattleDiceFace.Heal, BattleDiceFace.Heal
        };
        static readonly BattleDiceFace[] CowardDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Miss, BattleDiceFace.Miss,
            BattleDiceFace.Attack, BattleDiceFace.Miss, BattleDiceFace.Block
        };
        static readonly BattleDiceFace[] TurncoatDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Miss,
            BattleDiceFace.Attack, BattleDiceFace.Block, BattleDiceFace.Betray
        };
        static readonly BattleDiceFace[] GoldenEggDiceTable =
        {
            BattleDiceFace.Attack, BattleDiceFace.Attack, BattleDiceFace.Block,
            BattleDiceFace.Attack, BattleDiceFace.Attack, BattleDiceFace.Block
        };

        private void Update()
        {
            if (!isBattling) return;

            // tip: fight-video-start-order — do not take the first action before the battle video frame.
            var vizWait = BattlefieldVisualizer.Instance;
            if (vizWait != null && vizWait.BattleVideoWaitingForFirstFrame)
            {
                vizWait.SyncFrontlineVisuals(
                    playerArmy.Where(u => u.IsAlive).ToList(),
                    demonArmy.Where(u => u.IsAlive).ToList(),
                    spriteLookup);
                return;
            }

            // Hold combat while the boss intro dialog is across the bottom of the frame.
            if (BattleBossDialogUI.IsBlockingCombat)
            {
                BattlefieldVisualizer.Instance?.SyncFrontlineVisuals(
                    playerArmy.Where(u => u.IsAlive).ToList(),
                    demonArmy.Where(u => u.IsAlive).ToList(),
                    spriteLookup);
                TryFlushNegotiateLinkTags();
                return;
            }

            if (_pendingNegotiateLinkRoster != null)
            {
                BattlefieldVisualizer.Instance?.SyncFrontlineVisuals(
                    playerArmy.Where(u => u.IsAlive).ToList(),
                    demonArmy.Where(u => u.IsAlive).ToList(),
                    spriteLookup);
                TryFlushNegotiateLinkTags();
            }

            float pace = Mathf.Clamp(combatPace, 0.15f, 1.25f);
            float dt = Time.deltaTime * pace;

            // Watched beat is unscaled and capped. Never wait out a Tab 7 hold (up to 5s).
            if (_watchedBeatTimer > 0f)
            {
                _watchedBeatTimer -= Time.deltaTime;
                BattlefieldVisualizer.Instance?.SyncFrontlineVisuals(
                    playerArmy.Where(u => u.IsAlive).ToList(),
                    demonArmy.Where(u => u.IsAlive).ToList(),
                    spriteLookup);
                return;
            }

            // Brief beat after an attack for readability / tension.
            if (_postAttackPauseTimer > 0f)
            {
                _postAttackPauseTimer -= Time.deltaTime;
                BattlefieldVisualizer.Instance?.SyncFrontlineVisuals(
                    playerArmy.Where(u => u.IsAlive).ToList(),
                    demonArmy.Where(u => u.IsAlive).ToList(),
                    spriteLookup);
                return;
            }

            foreach (var u in playerArmy.Where(u => u.IsAlive))
            {
                if (u.petrifiedTimer > 0f) u.petrifiedTimer -= dt;
                if (u.charmedTimer > 0f) u.charmedTimer -= dt;
                if (u.maxHpDrainPerSecond > 0f)
                {
                    int drain = Mathf.RoundToInt(u.maxHpDrainPerSecond * dt);
                    NoteHpLoss(u, drain);
                    u.currentHealth -= drain;
                    if (u.currentHealth <= 0) HandleUnitDeath(u);
                }
            }

            TrySirenCharmTicks(dt);

            var allHumans = playerArmy.Where(u => u.IsAlive).ToList();
            var allDemons = demonArmy.Where(u => u.IsAlive).ToList();
            // Visuals: every living party member / hero / demon / boss (HP bars + color blocks).
            BattlefieldVisualizer.Instance?.SyncFrontlineVisuals(allHumans, allDemons, spriteLookup);

            if (allHumans.Count == 0 || allDemons.Count == 0)
            {
                EndBattle(allHumans.Count > 0);
                return;
            }

            if (_phaseQueue == null)
                BeginDicePhase();

            while (_phaseQueue != null && _phaseIndex < _phaseQueue.Count)
            {
                var actor = _phaseQueue[_phaseIndex++];
                if (actor == null || !actor.IsAlive) continue;
                if (actor.skipNextDiceRoll)
                {
                    actor.skipNextDiceRoll = false;
                    BattlefieldVisualizer.Instance?.SpawnPopup(actor, "STUNNED!", new Color(1f, 0.78f, 0.22f));
                    int skipLiving = actor.isDemon
                        ? demonArmy.Count(u => u != null && u.IsAlive)
                        : playerArmy.Count(u => u != null && u.IsAlive);
                    _watchedBeatTimer = WatchedBeatSeconds(skipLiving);
                    return;
                }
                if (actor.petrifiedTimer > 0f || actor.charmedTimer > 0f) continue;

                bool struck;
                // tip: battle-alt-turns — resolve by actor side, not by whole-side phases.
                if (actor.isDemon)
                    struck = ResolveEnemyVolley(
                        playerArmy.Where(u => u != null && u.IsAlive).ToList(),
                        demonArmy.Where(u => u != null && u.IsAlive).ToList(),
                        actor);
                else
                    struck = ResolvePlayerVolley(
                        playerArmy.Where(u => u != null && u.IsAlive).ToList(),
                        demonArmy.Where(u => u != null && u.IsAlive).ToList(),
                        actor);

                // Pace from living count on the actor's side so large warbands stay readable.
                int sideLiving = actor.isDemon
                    ? demonArmy.Count(u => u != null && u.IsAlive)
                    : playerArmy.Count(u => u != null && u.IsAlive);
                _watchedBeatTimer = WatchedBeatSeconds(sideLiving);
                if (struck && attackResolvePause > 0f)
                    _postAttackPauseTimer = 0f;
                return;
            }

            // Full interleaved round finished — advance combat turn + Green Knight regen.
            _combatTurnIndex++;
            ApplyGreenKnightTurnRegen();
            _phaseQueue = null;
            _phaseIndex = 0;
        }

        void BeginDicePhase()
        {
            // tip: battle-alt-turns — round-robin living units with side alternating:
            // good, evil, good, evil… When one side runs out, remaining living units of
            // the other side finish the round. FRONT/BACK still only gate who enemies hit.
            var goods = playerArmy.Where(u => u != null && u.IsAlive).ToList();
            var evils = demonArmy.Where(u => u != null && u.IsAlive).ToList();
            _phaseQueue = new List<CombatUnit>(goods.Count + evils.Count);
            int gi = 0, ei = 0;
            while (gi < goods.Count || ei < evils.Count)
            {
                if (gi < goods.Count) _phaseQueue.Add(goods[gi++]);
                if (ei < evils.Count) _phaseQueue.Add(evils[ei++]);
            }
            _phaseIndex = 0;
        }

        static float WatchedBeatSeconds(int livingOnSide)
        {
            int n = Mathf.Max(1, livingOnSide);
            float beat = Mathf.Min(WatchedBeatCapSec, WatchedSideBudgetSec / n);
            return Mathf.Max(WatchedBeatFloorSec, beat);
        }

        /// <summary>One living player unit rolls and acts. FRONT and BACK both swing.</summary>
        bool ResolvePlayerVolley(List<CombatUnit> allHumans, List<CombatUnit> allDemons, CombatUnit actor)
        {
            if (actor == null || !actor.IsAlive || allDemons == null || allDemons.Count == 0)
                return false;
            actor.battleElapsed += WatchedBeatCapSec;
            // tip: boss-heavy-hit-priest-heal — pass the full warband so a Priest can pick one wounded ally.
            ResolveDiceTurn(actor, allHumans, allDemons);
            actor.ResetAttackCooldown();
            return true;
        }

        /// <summary>One living enemy rolls. Legal targets stay FRONT until that row is empty, then BACK.</summary>
        bool ResolveEnemyVolley(List<CombatUnit> allHumans, List<CombatUnit> allDemons, CombatUnit actor)
        {
            if (actor == null || !actor.IsAlive) return false;
            var targets = GetFrontRowTargets(allHumans);
            if (targets.Count == 0) return false;
            actor.battleElapsed += WatchedBeatCapSec;
            ResolveDiceTurn(actor, allDemons, targets);
            actor.ResetAttackCooldown();
            return true;
        }

        BattleDiceFace[] DiceTableFor(CombatUnit unit)
        {
            if (unit == null) return NormalDiceTable;
            // tip: enemy-stun — enemies no longer share the player Normal table.
            // tip: boss-heavy-hit-priest-heal — only UnitType names that start with Boss use Heavy.
            if (unit.isDemon)
                return BattleBossDialogUI.IsBossType(unit.unitType) ? BossDiceTable : EnemyDiceTable;
            if (!unit.isDemon && (unit.unitType == UnitType.Priest
                                  || unit.unitType == UnitType.ArchPriestOfGlastonbury))
                return HealerDiceTable;
            if (!unit.isDemon && IsGoldenEggUnit(unit))
                return GoldenEggDiceTable;
            if (!unit.isDemon && unit.hiddenTraitId == HiddenPotentialSystem.TraitCoward)
                return CowardDiceTable;
            if (!unit.isDemon && unit.hiddenTraitId == HiddenPotentialSystem.TraitTurncoat)
                return TurncoatDiceTable;
            // Drunkard, Darkhorse, Mythic, and every other unit use Normal unless a table above matched.
            return NormalDiceTable;
        }

        static bool IsGoldenEggUnit(CombatUnit unit)
        {
            if (unit == null) return false;
            if (unit.secretArchetype == SecretArchetype.GoldenEgg) return true;
            return unit.hiddenTraitId == HiddenPotentialSystem.TraitMartyrsWard
                   || unit.hiddenTraitId == HiddenPotentialSystem.TraitGiantSlayer
                   || unit.hiddenTraitId == HiddenPotentialSystem.TraitTitheBearer;
        }

        BattleDiceFace RollActionDie(CombatUnit unit)
        {
            var table = DiceTableFor(unit);
            return table[Random.Range(0, table.Length)];
        }

        void ResolveDiceTurn(CombatUnit actor, List<CombatUnit> allies, List<CombatUnit> enemies)
        {
            BattleDiceFace face = RollActionDie(actor);
            if (actor != null && !actor.isDemon)
            {
                if (face == BattleDiceFace.Block) actor.waveDefendCount++;
                else if (face == BattleDiceFace.Miss) actor.waveMissCount++;
                else if (face == BattleDiceFace.Attack) actor.waveAttackCount++;
            }
            switch (face)
            {
                case BattleDiceFace.Block:
                    BattlefieldVisualizer.Instance?.TriggerDefendVisual(actor);
                    BattlefieldVisualizer.Instance?.SpawnPopup(actor, "BLOCK!", new Color(0.6f, 0.8f, 1f));
                    return;
                case BattleDiceFace.Miss:
                    BattlefieldVisualizer.Instance?.TriggerMissVisual(actor);
                    BattlefieldVisualizer.Instance?.SpawnPopup(actor, "MISS!", new Color(0.7f, 0.7f, 0.7f));
                    return;
                case BattleDiceFace.Betray:
                    ResolveTurncoatBetrayal(actor);
                    return;
                case BattleDiceFace.Heal:
                    BattlefieldVisualizer.Instance?.TriggerHealVisual(actor);
                    ExecuteUnitAction(actor, allies, enemies);
                    return;
                case BattleDiceFace.Stun:
                    ResolveEnemyStun(actor, enemies);
                    return;
                case BattleDiceFace.Heavy:
                    ResolveBossHeavyHit(actor, allies, enemies);
                    return;
                default:
                    ExecuteUnitAction(actor, allies, enemies);
                    return;
            }
        }

        /// <summary>
        /// tip: boss-heavy-hit-priest-heal — Heavy uses the same legal target pool as a boss attack.
        /// FRONT until empty, Meleagant still prefers BACK. One unit, 3× current ATK, SMASH popup.
        /// Existing boss specials still run because this is ExecuteUnitAction with a 3× damage scale.
        /// </summary>
        void ResolveBossHeavyHit(CombatUnit actor, List<CombatUnit> allies, List<CombatUnit> enemies)
        {
            if (actor == null || !actor.isDemon) return;
            if (!BattleBossDialogUI.IsBossType(actor.unitType))
            {
                ExecuteUnitAction(actor, allies, enemies);
                return;
            }
            ExecuteUnitAction(actor, allies, enemies, 3);
        }

        /// <summary>
        /// tip: enemy-stun — pick a player unit the same way enemy attacks do (FRONT, then BACK).
        /// Meleagant still prefers BACK. A landed stun skips that unit's next dice roll turn.
        /// </summary>
        void ResolveEnemyStun(CombatUnit actor, List<CombatUnit> legalTargets)
        {
            if (actor == null || !actor.isDemon) return;
            BattlefieldVisualizer.Instance?.SpawnPopup(actor, "STUN!", new Color(1f, 0.82f, 0.28f));
            CombatUnit target = actor.unitType == UnitType.BossMeleagant
                ? PickMeleagantTarget(legalTargets)
                : PickRandomTarget(legalTargets);
            if (target == null || target.isDemon) return;
            target.skipNextDiceRoll = true;
            BattlefieldVisualizer.Instance?.SpawnPopup(target, "STUNNED!", new Color(1f, 0.78f, 0.22f));
        }

        void ResolveTurncoatBetrayal(CombatUnit attacker)
        {
            var allyHit = playerArmy.Where(a => a != null && a.IsAlive && a != attacker).ToList();
            if (allyHit.Count == 0)
            {
                var foes = demonArmy.Where(d => d != null && d.IsAlive).ToList();
                var fallback = PickRandomTarget(foes);
                if (fallback != null)
                    DealDamage(attacker, fallback, attacker.attackDamage);
                return;
            }
            var target = allyHit[Random.Range(0, allyHit.Count)];
            BattlefieldVisualizer.Instance?.SpawnPopup(attacker, "TURNCOAT!", new Color(1f, 0.3f, 0.3f));
            DealDamage(attacker, target, attacker.attackDamage);
        }

        void ApplyFolkHeroAuras()
        {
            foreach (var hero in playerArmy)
            {
                if (hero == null || !hero.folkHeroAura || !hero.IsAlive) continue;
                foreach (var ally in playerArmy)
                {
                    if (ally == null || ally == hero || !ally.IsAlive) continue;
                    if (Mathf.Abs(ally.battleSlotIndex - hero.battleSlotIndex) != 1) continue;
                    if (ally.IsFrontRow != hero.IsFrontRow) continue;
                    ally.attackDamage = Mathf.Max(1, Mathf.RoundToInt(ally.attackDamage * 1.15f));
                    BattlefieldVisualizer.Instance?.SpawnPopup(ally, "FOLK HERO", new Color(1f, 0.85f, 0.3f));
                }
            }
        }

        void ApplyGreenKnightTurnRegen()
        {
            foreach (var gk in playerArmy.Where(u => u != null && u.IsAlive && u.unitType == UnitType.TheGreenKnight))
            {
                int regen = Mathf.Max(1, Mathf.RoundToInt(gk.maxHealth * 0.08f));
                if (gk.currentHealth >= gk.maxHealth) continue;
                gk.currentHealth = Mathf.Min(gk.maxHealth, gk.currentHealth + regen);
                BattlefieldVisualizer.Instance?.SpawnPopup(gk, $"+{regen}", new Color(0.4f, 0.9f, 0.4f));
            }
        }

        private void TrySirenCharmTicks(float dt)
        {
            bool anySiren = demonArmy.Any(d => d.IsAlive && d.isSirenEnchantress)
                            || playerArmy.Any(u => u.IsAlive && u.isSirenEnchantress);
            if (!anySiren) return;

            // Sirens charm the FRONT row first (same formation gate as attacks).
            foreach (var u in playerArmy.Where(u =>
                         u.IsAlive && u.IsFrontRow && CombatUnit.IsMaleFrontlineCharmable(u.unitType)))
            {
                if (CombatUnit.IsImmuneToSirenCharm(u.unitType)) continue;
                if (u.charmedTimer > 0f) continue;
                if (Random.value < 0.25f * dt) // ~chance per second scaled by combatPace
                {
                    u.charmedTimer = 1.0f;
                    BattlefieldVisualizer.Instance?.SpawnPopup(u, "CHARMED!", new Color(1f, 0.4f, 0.7f));
                }
            }
        }

        /// <summary>
        /// FRONT-row first (Tank + Unassigned). BACK (Ranged) is only legal once every
        /// front-row ally is down — so formation actually tanks hits in AutoBattle.
        /// </summary>
        private static List<CombatUnit> GetFrontRowTargets(List<CombatUnit> aliveHumans)
        {
            if (aliveHumans == null || aliveHumans.Count == 0)
                return new List<CombatUnit>();

            var living = aliveHumans.Where(u => u != null && u.IsAlive).ToList();
            var front = living.Where(u => u.IsFrontRow).ToList();
            if (front.Count > 0) return front;
            // Front wiped — backline can finally be hit.
            return living.Where(u => u.IsBackRow).ToList();
        }

        /// <summary>Prefer FRONT actors, then fill remaining slots with BACK (Ranged).</summary>
        private static List<CombatUnit> SelectActingUnitsByFormation(List<CombatUnit> alive, int cap)
        {
            var result = new List<CombatUnit>();
            if (alive == null || cap <= 0) return result;
            foreach (var u in alive)
            {
                if (u == null || !u.IsAlive || !u.IsFrontRow) continue;
                result.Add(u);
                if (result.Count >= cap) return result;
            }
            foreach (var u in alive)
            {
                if (u == null || !u.IsAlive || !u.IsBackRow) continue;
                result.Add(u);
                if (result.Count >= cap) return result;
            }
            return result;
        }

        /// <summary>Pick one living target from a list that is already front-preferred (or any pool).</summary>
        private static CombatUnit PickRandomTarget(List<CombatUnit> enemies)
        {
            if (enemies == null || enemies.Count == 0) return null;
            var living = enemies.Where(e => e != null && e.IsAlive).ToList();
            if (living.Count == 0) return null;
            return living[Random.Range(0, living.Count)];
        }

        /// <summary>Meleagant prioritizes BACK-row (ranged) targets when any remain.</summary>
        private static CombatUnit PickMeleagantTarget(List<CombatUnit> enemies)
        {
            if (enemies == null || enemies.Count == 0) return null;
            var living = enemies.Where(e => e != null && e.IsAlive).ToList();
            if (living.Count == 0) return null;
            var back = living.Where(e => e.IsBackRow).ToList();
            if (back.Count > 0) return back[Random.Range(0, back.Count)];
            return living[Random.Range(0, living.Count)];
        }

        private bool ProcessSideActions(
            List<CombatUnit> attackers,
            List<CombatUnit> defenders,
            float dt,
            List<CombatUnit> allyPoolForSupport = null)
        {
            bool anyStrike = false;
            // Heal/support looks at the full living warband, not only acting frontline slots.
            var supportAllies = allyPoolForSupport != null && allyPoolForSupport.Count > 0
                ? allyPoolForSupport
                : attackers;
            foreach (var attacker in attackers)
            {
                if (!attacker.IsAlive || attacker.petrifiedTimer > 0f || attacker.charmedTimer > 0f || defenders.Count == 0)
                    continue;

                attacker.battleElapsed += dt;
                attacker.attackTimer -= dt;
                if (attacker.attackTimer <= 0f)
                {
                    // tip: battle-dice-turns — every living unit rolls, including FRONT. NO REACH skip removed.
                    ExecuteUnitAction(attacker, supportAllies, defenders);
                    attacker.ResetAttackCooldown();
                    anyStrike = true;
                }
            }
            return anyStrike;
        }

        private void ExecuteUnitAction(CombatUnit attacker, List<CombatUnit> allies, List<CombatUnit> enemies, int damageScale = 1)
        {
            // Coward miss faces live on the Coward d6. The old 20% pre-swing skip is gone.

            int dmg = attacker.attackDamage;
            // tip: boss-heavy-hit-priest-heal — Heavy is 3× the boss’s current attack damage.
            if (damageScale > 1)
            {
                dmg = Mathf.Max(1, dmg * damageScale);
                BattlefieldVisualizer.Instance?.SpawnPopup(attacker, "SMASH!", new Color(1f, 0.35f, 0.12f));
            }
            if (!attacker.isDemon && attacker.critChance > 0f && Random.value < attacker.critChance)
            {
                dmg = Mathf.Max(1, Mathf.RoundToInt(dmg * 2f));
                BattlefieldVisualizer.Instance?.SpawnPopup(attacker, "CRIT!", new Color(1f, 0.85f, 0.2f));
            }
            // Sir Gawain Morning Sun: +35% ATK first 3 combat turns (replaces old 8s double).
            if (attacker.unitType == UnitType.SirGawain && _combatTurnIndex < 3)
                dmg = Mathf.Max(1, Mathf.RoundToInt(dmg * 1.35f));

            // SleeperSpike: first 3 hits at 50%, then +40%.
            if (!attacker.isDemon && attacker.hiddenTraitId == HiddenPotentialSystem.TraitSleeperSpike)
            {
                attacker.sleeperSpikeHits++;
                if (attacker.sleeperSpikeHits <= 3)
                    dmg = Mathf.Max(1, Mathf.RoundToInt(dmg * 0.50f));
                else
                    dmg = Mathf.Max(1, Mathf.RoundToInt(dmg * 1.40f));
            }

            // When demons strike, `enemies` is already FRONT-only (until front is wiped).
            // When humans strike demons, pick among the living demon pool as given.
            switch (attacker.unitType)
            {
                case UnitType.Priest:
                case UnitType.ArchPriestOfGlastonbury:
                {
                    // tip: boss-heavy-hit-priest-heal — one wounded ally, exactly +3 HP. Chalice does not add a second Priest target.
                    const int healTargets = 1;
                    const int healAmt = 3;
                    var healPool = (allies != null && allies.Count > 0)
                        ? allies
                        : playerArmy;
                    var injuredList = healPool
                        .Where(a => a != null && a.IsAlive && !a.isDemon
                                    && !a.cannotBeHealed && a.currentHealth < a.maxHealth)
                        .OrderBy(a => (float)a.currentHealth / a.maxHealth)
                        .Take(healTargets)
                        .ToList();

                    if (injuredList.Count > 0)
                    {
                        BattlefieldVisualizer.Instance?.TriggerHealVisual(attacker);
                        foreach (var injured in injuredList)
                        {
                            injured.currentHealth = Mathf.Min(injured.maxHealth, injured.currentHealth + healAmt);
                            BattlefieldVisualizer.Instance?.SpawnPopup(injured, $"+{healAmt}", Color.green);
                        }
                    }
                    else
                    {
                        // Nobody wounded: live half-ATK fallback, not a wasted heal.
                        var t = PickRandomTarget(enemies);
                        if (t != null) DealDamage(attacker, t, Mathf.Max(1, dmg / 2));
                    }
                    break;
                }
                case UnitType.LadyOfTheLake:
                {
                    // Chalice of the Grail: Lady also heals 2 allies per tick; otherwise default attack.
                    if (SomersetRunes.HasRelic(RelicID.ChaliceOfTheGrail))
                    {
                        BattlefieldVisualizer.Instance?.TriggerHealVisual(attacker);
                        foreach (var injured in allies
                                     .Where(a => a.IsAlive && !a.cannotBeHealed && a.currentHealth < a.maxHealth)
                                     .OrderBy(a => (float)a.currentHealth / a.maxHealth)
                                     .Take(2))
                        {
                            injured.currentHealth = Mathf.Min(injured.maxHealth, injured.currentHealth + dmg);
                            BattlefieldVisualizer.Instance?.SpawnPopup(injured, $"+{dmg}", Color.green);
                        }
                    }
                    else
                    {
                        var t = PickRandomTarget(enemies);
                        if (t != null) DealDamage(attacker, t, dmg);
                    }
                    break;
                }
                case UnitType.KingArthur:
                    foreach (var t in enemies.Where(e => e != null && e.IsAlive).OrderBy(_ => Random.value).Take(2))
                        DealDamage(attacker, t, dmg);
                    break;
                case UnitType.Merlin:
                {
                    // Merlin: hit 3 random enemies at 65% ATK each.
                    int bolt = Mathf.Max(1, Mathf.RoundToInt(dmg * 0.65f));
                    foreach (var t in enemies.Where(e => e != null && e.IsAlive).OrderBy(_ => Random.value).Take(3))
                        DealDamage(attacker, t, bolt);
                    break;
                }
                case UnitType.MorganLeFay:
                {
                    var hexTarget = PickRandomTarget(enemies);
                    if (hexTarget == null) break;
                    hexTarget.isHexed = true;
                    BattlefieldVisualizer.Instance?.SpawnPopup(hexTarget, "HEXED!", new Color(0.75f, 0.2f, 1f));
                    DealDamage(attacker, hexTarget, dmg);
                    break;
                }
                case UnitType.SirGalahad:
                {
                    var galTarget = PickRandomTarget(enemies);
                    if (galTarget == null) break;
                    int dealt = DealDamage(attacker, galTarget, dmg);
                    int heal = Mathf.Max(1, Mathf.RoundToInt(dealt * 0.25f));
                    BattlefieldVisualizer.Instance?.TriggerHealVisual(attacker);
                    foreach (var ally in allies.Where(a => a != attacker && a.IsAlive))
                        ally.currentHealth = Mathf.Min(ally.maxHealth, ally.currentHealth + heal);
                    break;
                }
                case UnitType.Mordred:
                {
                    var morTarget = PickRandomTarget(enemies);
                    if (morTarget == null) break;
                    bool isBoss = morTarget.unitType.ToString().StartsWith("Boss");
                    DealDamage(attacker, morTarget, isBoss ? dmg + 15 : dmg);
                    break;
                }
                case UnitType.BossMeleagant:
                {
                    var melTarget = PickMeleagantTarget(enemies);
                    if (melTarget != null) DealDamage(attacker, melTarget, dmg);
                    break;
                }
                case UnitType.BossAccolon:
                {
                    var accTarget = PickRandomTarget(enemies);
                    if (accTarget == null) break;
                    int accDealt = DealDamage(attacker, accTarget, dmg);
                    if (!attacker.isHexed)
                        attacker.currentHealth = Mathf.Min(attacker.maxHealth, attacker.currentHealth + Mathf.RoundToInt(accDealt * 0.30f));
                    break;
                }
                case UnitType.BossNimue:
                {
                    var nimTarget = PickRandomTarget(enemies);
                    if (nimTarget != null) DealDamage(attacker, nimTarget, dmg);

                    if (Random.value < 0.35f)
                    {
                        var strongest = enemies
                            .Where(e => e != null && e.IsAlive && e.petrifiedTimer <= 0f)
                            .OrderByDescending(e => e.attackDamage)
                            .FirstOrDefault();
                        if (strongest != null)
                        {
                            strongest.petrifiedTimer = 2.5f;
                            BattlefieldVisualizer.Instance?.SpawnPopup(strongest, "PETRIFIED!", Color.gray);
                        }
                    }

                    bool immune = allies.Any(a =>
                        a.unitType == UnitType.KingArthur || a.unitType == UnitType.SirGalahad);
                    if (!immune && Random.value < 0.20f)
                    {
                        // Seduction can pull from the full living player army (not only front targets).
                        var traitor = playerArmy.FirstOrDefault(e =>
                            e != null && e.IsAlive && !e.isDemon
                            && (e.primaryTrait == TraitTag.Coward || e.primaryTrait == TraitTag.Outlaw));
                        if (traitor != null)
                        {
                            traitor.isDemon = true;
                            playerArmy.Remove(traitor);
                            demonArmy.Add(traitor);
                            BattlefieldVisualizer.Instance?.SpawnPopup(traitor, "SEDUCED!", Color.magenta);
                        }
                    }
                    break;
                }
                case UnitType.SirLancelot:
                {
                    var lanTarget = PickRandomTarget(enemies);
                    if (lanTarget == null) break;
                    int lanDmg = dmg;
                    // +30% ATK +20% SPD vs enemy with higher max HP.
                    if (lanTarget.maxHealth > attacker.maxHealth)
                    {
                        lanDmg = Mathf.Max(1, Mathf.RoundToInt(dmg * 1.30f));
                        attacker.attacksPerSecond = Mathf.Min(3.0f, attacker.attacksPerSecond * 1.20f);
                    }
                    DealDamage(attacker, lanTarget, lanDmg);
                    break;
                }
                default:
                {
                    // Backline Ranged / crossbow: snipe weakest among legal targets.
                    CombatUnit target;
                    if (attacker.unitType == UnitType.BossMeleagant)
                        target = PickMeleagantTarget(enemies);
                    else if (!attacker.isDemon && attacker.assignedRole == CombatRole.BacklineRanged)
                    {
                        target = enemies.Where(e => e != null && e.IsAlive)
                            .OrderBy(e => e.currentHealth).FirstOrDefault();
                    }
                    else
                    {
                        target = PickRandomTarget(enemies);
                    }
                    if (target != null)
                    {
                        DealDamage(attacker, target, dmg);
                        if (attacker.vanguardCleave && target != null)
                        {
                            foreach (var splash in enemies)
                            {
                                if (splash == null || splash == target || !splash.IsAlive) continue;
                                if (Mathf.Abs(splash.battleSlotIndex - target.battleSlotIndex) != 1) continue;
                                DealDamage(attacker, splash, Mathf.Max(1, Mathf.RoundToInt(dmg * 0.35f)));
                            }
                        }
                    }
                    break;
                }
            }
        }

        CombatUnit TryGuardIntercept(CombatUnit intended)
        {
            if (intended == null || intended.isDemon || !intended.IsFrontRow) return intended;
            CombatUnit guard = null;
            foreach (var u in playerArmy)
            {
                // BACK melee still intercept FRONT hits even though they now also attack in the player volley.
                if (u == null || !u.IsAlive || !u.IsBackRow) continue;
                if (RecruitInstance.IsRangedUnitType(u.unitType)) continue;
                guard = u;
                break;
            }
            if (guard != null && Random.value < 0.25f)
            {
                BattlefieldVisualizer.Instance?.SpawnPopup(guard, "INTERCEPT!", new Color(0.95f, 0.7f, 0.25f));
                return guard;
            }
            return intended;
        }

        static void NoteHpLoss(CombatUnit unit, int amount)
        {
            if (unit == null || amount <= 0) return;
            unit.waveDamageTaken += amount;
        }

        private int DealDamage(CombatUnit attacker, CombatUnit target, int rawDamage)
        {
            if (target == null) return 0;
            if (attacker != null && attacker.isDemon)
                target = TryGuardIntercept(target);
            if (target == null) return 0;
            // tip: battle-attack-leap — the attacker leapt because this is a real swing (including ★ block).
            BattlefieldVisualizer.Instance?.TriggerAttackLeap(attacker, target);
            int finalDamage = rawDamage;
            if (target != null && !target.isDemon && target.blockChance > 0f && Random.value < target.blockChance)
            {
                BattlefieldVisualizer.Instance?.SpawnPopup(target, "BLOCK!", new Color(0.6f, 0.8f, 1f));
                // tip: peasant-hit-victory — Block stays Defend; a connecting hit is Get Hit.
                BattlefieldVisualizer.Instance?.TriggerDefendVisual(target);
                return 0;
            }
            if (target != null && target.bulwarkKnight)
                finalDamage = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.75f));

            // Turncoat betrayal is the Betray face on the Turncoat d6, not a hidden 12% retarget.

            // GiantSlayer: +50% vs bosses / elites.
            if (attacker != null && !attacker.isDemon
                && attacker.hiddenTraitId == HiddenPotentialSystem.TraitGiantSlayer
                && target != null && IsEliteDemon(target))
            {
                finalDamage = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 1.50f));
            }

            if (target.unitType == UnitType.BossBlackKnight
                && (attacker.unitType == UnitType.Peasant || attacker.unitType == UnitType.Warrior))
            {
                finalDamage = Mathf.Max(1, finalDamage / 2);
            }

            // Sir Bedivere: +25% damage reduction when solo in his row.
            if (target.unitType == UnitType.SirBedivere && target.IsAlive)
            {
                bool solo = !playerArmy.Any(a =>
                    a != null && a.IsAlive && a != target && a.IsFrontRow == target.IsFrontRow);
                if (solo)
                    finalDamage = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.75f));
            }

            // The Green Knight: cannot be one-shot above 50% HP.
            if (target.unitType == UnitType.TheGreenKnight
                && target.currentHealth > target.maxHealth / 2
                && finalDamage >= target.currentHealth)
            {
                finalDamage = Mathf.Max(1, target.currentHealth - 1);
                BattlefieldVisualizer.Instance?.SpawnPopup(target, "ENDURE!", new Color(0.3f, 0.8f, 0.3f));
            }

            int absorbedShield = 0;
            if (target.shieldHealth > 0)
            {
                absorbedShield = Mathf.Min(target.shieldHealth, finalDamage);
                target.shieldHealth -= absorbedShield;
                finalDamage -= absorbedShield;
                BattlefieldVisualizer.Instance?.SpawnPopup(target, $"SHIELD -{absorbedShield}", Color.cyan);
            }
            if (absorbedShield > 0)
                NoteHpLoss(target, absorbedShield);
            if (attacker != null && target != null && target.isDemon && !attacker.isDemon && absorbedShield > 0)
                attacker.waveDamageDealt += absorbedShield;

            // Sir Galahad: redirect 25% lethal damage from adjacent allies to self, then halve it.
            if (!target.isDemon
                && target.currentHealth - finalDamage <= 0
                && target.unitType != UnitType.SirGalahad)
            {
                var galahad = playerArmy.FirstOrDefault(a =>
                    a != null && a.IsAlive && a.unitType == UnitType.SirGalahad
                    && Mathf.Abs(a.battleSlotIndex - target.battleSlotIndex) == 1);
                if (galahad != null)
                {
                    int redirected = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.25f));
                    int halved = Mathf.Max(1, redirected / 2);
                    finalDamage -= redirected;
                    NoteHpLoss(galahad, halved);
                    galahad.currentHealth -= halved;
                    BattlefieldVisualizer.Instance?.SpawnPopup(galahad, $"WARD -{halved}", new Color(1f, 0.85f, 0.4f));
                    if (galahad.currentHealth <= 0) HandleUnitDeath(galahad);
                }
            }

            NoteHpLoss(target, finalDamage);
            if (attacker != null && target != null && target.isDemon && !attacker.isDemon)
                attacker.waveDamageDealt += Mathf.Max(0, finalDamage);
            target.currentHealth -= finalDamage;
            // tip: peasant-hit-victory — enemy attack that connects on a Peasant plays Get Hit.
            if (finalDamage > 0)
                BattlefieldVisualizer.Instance?.TriggerHitVisual(target);
            if (finalDamage > 0)
                BattlefieldVisualizer.Instance?.SpawnPopup(target, $"-{finalDamage}", Color.red);
            if (target.bulwarkKnight && attacker != null && attacker.IsAlive && attacker.isDemon && finalDamage > 0)
            {
                int refl = Mathf.Max(1, Mathf.RoundToInt(finalDamage * 0.20f));
                NoteHpLoss(attacker, refl);
                if (target != null && attacker.isDemon && !target.isDemon)
                    target.waveDamageDealt += refl;
                attacker.currentHealth -= refl;
                BattlefieldVisualizer.Instance?.SpawnPopup(attacker, $"REFLECT -{refl}", new Color(0.8f, 0.8f, 1f));
                if (attacker.currentHealth <= 0) HandleUnitDeath(attacker);
            }

            // Questing Beast: fear / grudge on hit (living humans only).
            if (attacker.unitType == UnitType.BossQuestingBeast
                && target != null && !target.isDemon && !string.IsNullOrEmpty(target.unitID)
                && finalDamage > 0)
            {
                GrudgeSaveManager.Instance?.ModifyGrudgeStaging(target.unitID, 5);
                BattlefieldVisualizer.Instance?.SpawnPopup(target, "FEAR!", new Color(0.7f, 0.45f, 0.9f));
            }

            // Phase 5: Wave 3+ elite line-pierce — 35% splash to unit behind (same column, slot+6).
            if (finalDamage > 0
                && attacker != null && attacker.isDemon
                && currentBattleNumber >= 3
                && IsEliteDemon(attacker)
                && target != null && !target.isDemon)
            {
                ApplyLinePierceSplash(target, finalDamage);
            }

            // Glutton: heal 5% max HP when dealing damage.
            if (attacker != null && !attacker.isDemon && attacker.IsAlive
                && attacker.hiddenTraitId == HiddenPotentialSystem.TraitGlutton
                && finalDamage > 0)
            {
                int heal = Mathf.Max(1, Mathf.RoundToInt(attacker.maxHealth * 0.05f));
                attacker.currentHealth = Mathf.Min(attacker.maxHealth, attacker.currentHealth + heal);
                BattlefieldVisualizer.Instance?.SpawnPopup(attacker, $"+{heal}", new Color(0.9f, 0.6f, 0.2f));
            }

            bool killed = target.currentHealth <= 0;
            if (killed && attacker != null && !attacker.isDemon && target != null && target.isDemon)
                attacker.waveKillCount++;
            if (killed) HandleUnitDeath(target);

            // TitheBearer: +5g on demon kill.
            if (killed && attacker != null && !attacker.isDemon
                && attacker.hiddenTraitId == HiddenPotentialSystem.TraitTitheBearer
                && target != null && target.isDemon)
            {
                var town = Object.FindFirstObjectByType<TownSplitUIController>();
                if (town != null)
                {
                    town.playerGold += 5;
                    GameLoopManager.Instance?.NoteGoldEarned(5);
                    BattlefieldVisualizer.Instance?.SpawnPopup(attacker, "+5g TITHE", new Color(1f, 0.85f, 0.3f));
                }
            }

            return finalDamage;
        }

        static bool IsEliteDemon(CombatUnit u)
        {
            if (u == null || !u.isDemon) return false;
            string n = u.unitType.ToString();
            if (n.StartsWith("Boss")) return true;
            if (u.unitType == UnitType.DemonDreadLord) return true;
            return u.powerValue >= 12;
        }

        void ApplyLinePierceSplash(CombatUnit primary, int primaryDamage)
        {
            if (primary == null) return;
            // Columns of frontlineSize (6): unit behind shares slotIndex % 6, index + 6.
            int behindSlot = primary.battleSlotIndex + frontlineSize;
            if (behindSlot % frontlineSize != primary.battleSlotIndex % frontlineSize) return;
            var behind = playerArmy.FirstOrDefault(u =>
                u != null && u.IsAlive && !u.isDemon && u.battleSlotIndex == behindSlot);
            if (behind == null) return;

            int splash = Mathf.Max(1, Mathf.RoundToInt(primaryDamage * 0.35f));
            NoteHpLoss(behind, splash);
            behind.currentHealth -= splash;
            BattlefieldVisualizer.Instance?.TriggerHitVisual(behind);
            BattlefieldVisualizer.Instance?.SpawnPopup(
                behind, $"PIERCE -{splash}", new Color(1f, 0.55f, 0.2f));
            if (behind.currentHealth <= 0)
                HandleUnitDeath(behind);
        }

        private void HandleUnitDeath(CombatUnit fallen)
        {
            if (fallen.unitType == UnitType.BossGreenKnight && !fallen.hasRevived)
            {
                fallen.hasRevived = true;
                fallen.currentHealth = Mathf.RoundToInt(fallen.maxHealth * 0.40f);
                fallen.attackDamage += 10;
                BattlefieldVisualizer.Instance?.SpawnPopup(fallen, "REVIVED!", Color.yellow);
                return;
            }

            // Nimue MartyrsWard: survive first lethal at 1 HP.
            if (!fallen.isDemon && fallen.martyrsWard && !fallen.martyrsWardUsed)
            {
                fallen.martyrsWardUsed = true;
                fallen.currentHealth = 1;
                BattlefieldVisualizer.Instance?.SpawnPopup(fallen, "MARTYR!", new Color(0.6f, 0.9f, 1f));
                return;
            }

            // Scabbard of Excalibur: Arthur/Knights survive fatal hit once per battle at 1 HP.
            if (!fallen.isDemon
                && SomersetRunes.HasRelic(RelicID.ScabbardOfExcalibur)
                && !fallen.scabbardUsed
                && (fallen.unitType == UnitType.KingArthur || fallen.unitType == UnitType.Knight))
            {
                fallen.scabbardUsed = true;
                fallen.currentHealth = 1;
                BattlefieldVisualizer.Instance?.SpawnPopup(fallen, "SCABBARD!", Color.yellow);
                return;
            }

            // Phase 4 — true fatal blow micro-shake.
            StageParallaxController.MicroShake();
            // tip: scout-sell-battle-pews — fallen status on battle display.
            BattlefieldVisualizer.Instance?.SpawnPopup(fallen, "FALLEN!", new Color(1f, 0.3f, 0.25f));

            // Phase 5 Shepherd's Vow — combat deaths only (fusions never call here).
            if (!fallen.isDemon)
            {
                var loop = DemonKnightCompatApi.ResolveLoop() ?? GameLoopManager.Instance;
                if (loop != null)
                {
                    loop.soulsLostThisRun++;
                    loop.ResolveChurchUI()?.RefreshHUD();
                }

                foreach (var lancelot in playerArmy.Where(u => u.IsAlive && u.unitType == UnitType.SirLancelot))
                    lancelot.attackDamage += 5;
            }
        }

        private void EndBattle(bool playerWon)
        {
            if (endingBattle)
            {
                Debug.LogWarning("[DemonKnight] EndBattle ignored — already ending (stops double victory wire).");
                return;
            }
            endingBattle = true;
            isBattling = false;
            try
            {
            EndBattleBody(playerWon);
            }
            finally
            {
                endingBattle = false;
            }
        }

        private void EndBattleBody(bool playerWon)
        {
            BattleBossDialogUI.Hide();
            try { BattleCombatLegendHUD.Ensure()?.HideAfterBattle(); }
            catch { /* soft */ }
            BattlefieldVisualizer.Instance?.ClearAllActors();
            BattlefieldVisualizer.Instance?.StopBattleVideo();

            int marched = playerArmy.Count(u => u != null && !u.isDemon);
            int survivors = playerArmy.Count(u => u != null && !u.isDemon && u.IsAlive);
            int survivorStars = 0;
            foreach (var u in playerArmy)
            {
                if (u != null && !u.isDemon && u.IsAlive)
                    survivorStars += Mathf.Max(0, u.veteranRank);
            }
            int deaths = playerArmy.Count(u => u != null && !u.isDemon && !u.IsAlive);
            bool flawless = playerWon && deaths == 0;
            var loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
            bool parishSafe = loop != null && loop.parishSafeAtBattleStart;
            int deployed = marched;
            int goldEarned = 0;
            string flockBreakdown = "";
            int flockUpkeep = 0;
            int netBase = 0;
            int bounty = survivors * DemonKnightCompatApi.SurvivorBountyGold;
            if (playerWon && loop != null)
            {
                goldEarned = loop.ComputeVictoryGoldTotal(survivors, survivorStars, flawless, parishSafe, deployed);
                flockBreakdown = loop.BuildVictoryLedger(survivors, survivorStars, flawless, parishSafe, deployed);
                netBase = GameLoopManager.WaveVictoryGold;
            }
            else
            {
                // tip: no-gold-on-wipe — wipe or wave loss pays no victory, survivor, star, or consolation gold.
                goldEarned = loop != null ? loop.ComputeLossGoldTotal() : 0;
                netBase = 0;
                bounty = 0;
            }
            if (loop != null) loop.lastFlockUpkeepBreakdown = flockBreakdown;

            var survivingForBounty = new HashSet<string>();
            foreach (var u in playerArmy)
            {
                if (u != null && !u.isDemon && u.IsAlive && !string.IsNullOrEmpty(u.unitID))
                    survivingForBounty.Add(u.unitID);
            }

            // Hire-price memory: Balance V2 death penalty is +0 (call kept for compatibility).
            // Always collect deadIds (morale + panel) even if GrudgeSaveManager is missing.
            var deadIds = new HashSet<string>();
            foreach (var u in playerArmy)
            {
                if (u != null && !u.isDemon && !u.IsAlive && !string.IsNullOrEmpty(u.unitID))
                    deadIds.Add(u.unitID);
            }
            if (GrudgeSaveManager.Instance != null)
            {
                foreach (var id in deadIds)
                    GrudgeSaveManager.Instance.RecordArmyDeath(id);
            }

            // Silver Tongue: sacrifice highest-ATK living marcher before disband (+40g grudge).
            if (playerWon
                && SomersetRunes.IsPact(DemonicPactID.SilverTongue))
            {
                var victim = playerArmy.Where(u => u.IsAlive).OrderByDescending(u => u.attackDamage).FirstOrDefault();
                if (victim != null && !string.IsNullOrEmpty(victim.unitID))
                {
                    victim.currentHealth = 0;
                    deadIds.Add(victim.unitID);
                    GrudgeSaveManager.Instance?.RecordArmyDeath(victim.unitID);
                    GrudgeSaveManager.Instance?.ModifyGrudgeStaging(victim.unitID, 40);
                }
            }

            int sirensMarched = playerArmy.Count(u => u != null && !u.isDemon && u.isSirenEnchantress);

            // tip: fix-survivor-stats-victory-morale — capture deaths/survivors + apply morale
            // BEFORE disband so the victory/defeat panel can list the marched roster.
            if (loop != null)
            {
                loop.CaptureWaveCasualties(playerArmy, deadIds, playerWon);
                loop.ApplyDeathMoraleFromWave(deadIds.Count);
                loop.PersistWarbandHpFromBattle(playerArmy, deadIds);
            }

            // Master Spec Phase 1: surviving battle clones → canonical veteranRank before disband.
            if (playerWon)
            {
                var surviving = new HashSet<string>();
                foreach (var u in playerArmy)
                {
                    if (u != null && !u.isDemon && u.IsAlive && !string.IsNullOrEmpty(u.unitID))
                        surviving.Add(u.unitID);
                }
                if (loop != null)
                    loop.ApplyWaveVictoryProgression(surviving, flawless);
                else
                    DemonKnightCompatApi.AwardWaveVictoryVeteranRanks(loop, surviving);

                int staged = GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.CountPositiveStagedGrudges()
                    : 0;
                var unlockMgr = LegendUnlockManager.Ensure();
                unlockMgr?.NotifyWaveCleared(
                    currentBattleNumber,
                    loop != null ? loop.soulsLostThisRun : 0);
                // Liability / grudge Morgan unlock — use marched roster before disband.
                var marchedRoster = new List<RecruitInstance>();
                if (loop?.recruitedParty != null)
                    marchedRoster.AddRange(loop.recruitedParty);
                unlockMgr?.NotifyWaveWonWithParty(marchedRoster, staged);
                unlockMgr?.MarkCursedDiceOwnedThisRun();
            }

            // tip: pew-return-stars-night — EVERY EndBattle returns living base troops to pews with ★.
            Debug.Log(
                $"[DemonKnight] === END BATTLE PEW RETURN START won={playerWon} wave={currentBattleNumber} tip pew-return-stars-night ===");
            ForceWaveDisband(loop, deadIds, playerWon);
            loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
            int partyNow = loop?.recruitedParty?.Count ?? -1;
            int nonPersist = loop?.recruitedParty?.Count(r => r != null && !GameLoopManager.UnitPersistsAcrossWaves(r.unitType)) ?? 0;
            Debug.Log(
                $"[DemonKnight] === END BATTLE PEW RETURN DONE party={partyNow} (nonPersist={nonPersist}) tip pew-return-stars-night ===");
            if (nonPersist > 0)
                Debug.LogError("[DemonKnight] !!! PEW RETURN FAILED — non-persist still hired after ForceWaveDisband !!!");

            // Award gold only on a won wave. Loss / wipe pays 0.
            var uiGold = FindFirstObjectByType<TownSplitUIController>()
                         ?? loop?.townUI;
            if (!playerWon)
            {
                goldEarned = 0;
                netBase = 0;
                bounty = 0;
                loop?.ReclaimEarlyStartBonusIfWaveLost();
                uiGold = FindFirstObjectByType<TownSplitUIController>()
                         ?? loop?.townUI;
                Debug.Log(
                    $"[DemonKnight] Wave lost — no wave gold (survivors={survivors}). purse={(uiGold != null ? uiGold.playerGold : -1)}g.");
            }
            else if (uiGold != null)
            {
                uiGold.playerGold += goldEarned;
                loop?.NoteGoldEarned(goldEarned);
                Debug.Log(
                    $"[DemonKnight] Wave gold +{goldEarned}g (won={playerWon}, base={netBase}, upkeep={flockUpkeep}, survivors={survivors}, bounty={bounty}) → purse {uiGold.playerGold}g."
                    + (string.IsNullOrEmpty(flockBreakdown) ? "" : " " + flockBreakdown));
                uiGold.UpdateHUD();
            }
            else
            {
                Debug.LogError(
                    $"[DemonKnight] Wave gold +{goldEarned}g FAILED — no TownSplitUIController to credit.");
            }

            var churchGold = loop?.ResolveChurchUI()
                             ?? FindFirstObjectByType<SomersetChurchUI>()
                             ?? (SomersetChurchUI)FindFirstObjectByType<ChurchStageUIController>();
            churchGold?.SyncGoldFromTownUI();
            churchGold?.RefreshHUD();

            // Lust: hired Sirens drain 15g per wave (count from the march, before disband).
            if (playerWon && SomersetRunes.IsSinActive(SinRuneID.Lust) && sirensMarched > 0)
            {
                if (uiGold != null) uiGold.playerGold = Mathf.Max(0, uiGold.playerGold - sirensMarched * 15);
                churchGold?.SyncGoldFromTownUI();
                churchGold?.RefreshHUD();
                uiGold?.UpdateHUD();
            }

            // Idempotent resolve again so win/loss → town cannot skip hero purge.
            ForceWaveDisband(loop, deadIds, playerWon);
            loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
            DraftCapRewards.OnWaveEnded(loop, playerWon, survivingForBounty);

            if (playerWon && currentBattleNumber >= finalBossWave)
            {
                LegendUnlockManager.Ensure()?.NotifyFullRunVictory();
                int endGrudges = GrudgeSaveManager.Instance != null
                    ? GrudgeSaveManager.Instance.CountPositiveStagedGrudges()
                    : 0;
                LegendUnlockManager.Ensure()?.NotifyRunEnded(endGrudges);
                GrudgeSaveManager.Instance?.CommitStagedGrudgesToDisk();
                HardcoreRunDirector.EnsureExists().BeginWaveTenVictory(currentBattleNumber, goldEarned);
            }
            else if (!playerWon)
            {
                // tip: warband-pew-persist / pew-return-stars-night — wave loss is NOT run end.
                // Survivors already on pews with ★; continue until win or cannot purchase.
                loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
                if (loop != null)
                {
                    if (loop.townCanvasObj != null) loop.townCanvasObj.SetActive(true);
                    if (loop.battlefieldArenaObj != null) loop.battlefieldArenaObj.SetActive(false);
                }

                Debug.Log(
                    $"[DemonKnight] Wave {currentBattleNumber} lost (no gold). Survivors on pews with ★ → defeat continue tip no-gold-on-wipe.");
                PerkDraftManager.SuppressAllPerkUi();
                var merlinLoss = MerlinResurrectionManager.EnsureExists();
                if (merlinLoss != null)
                    merlinLoss.TriggerWaveDefeatContinueScreen(currentBattleNumber, 0);
                else
                {
                    // Loss is not a victory. Do not bump Night as a wave win.
                    loop?.StartTownPhase();
                    loop?.TryEndRunIfCannotPurchaseAnySoldiers();
                }
            }
            else
            {
                // Perks/runes removed pending redesign — skip perk draft, return to church.
                SomersetRunes.TryAwardRelicForWave(currentBattleNumber);
                int clearedWave = currentBattleNumber;
                currentBattleNumber++;

                loop = DemonKnightCompatApi.ResolveLoop() ?? FindFirstObjectByType<GameLoopManager>();
                if (loop != null)
                {
                    // tip: peasant-hit-victory — show victory before hiding the arena so a
                    // canvas parented under the fight cannot vanish with the battlefield.
                    if (loop.currentPhase != GamePhase.Resurrection)
                        loop.currentPhase = GamePhase.Resurrection;
                    if (loop.recruitedParty != null
                        && loop.recruitedParty.Any(r => r != null
                                                        && !GameLoopManager.UnitPersistsAcrossWaves(r.unitType)))
                    {
                        ForceWaveDisband(loop, deadIds, true);
                        DemonKnightCompatApi.SetMustDisband(loop, true);
                    }
                    DemonKnightCompatApi.SetMustDisband(loop, false);
                }

                Debug.Log(
                    $"[DemonKnight] Wave {clearedWave} cleared (+{goldEarned}g). Showing victory → Next Night tip pew-return-stars-night.");
                PerkDraftManager.SuppressAllPerkUi();
                // Victory screen with Next Night (advances night). Do not silent-return to town.
                var merlin = MerlinResurrectionManager.EnsureExists();
                if (loop != null) loop.RollKingsDraft();
                if (loop != null)
                {
                    DraftCapRewards.ApplyMilestoneCap(loop, clearedWave);
                    DraftCapRewards.OfferTwo(loop, clearedWave);
                }
                bool showedVictory = false;
                if (merlin != null)
                {
                    try
                    {
                        merlin.TriggerWaveVictoryScreen(clearedWave, goldEarned, flockBreakdown);
                        showedVictory = true;
                    }
                    catch (System.Exception ex)
                    {
                        Debug.LogError("[DemonKnight] Victory screen failed, retrying overlay: " + ex);
                        try
                        {
                            merlin.TriggerWaveVictoryScreen(clearedWave, goldEarned, flockBreakdown);
                            showedVictory = true;
                        }
                        catch (System.Exception retryEx)
                        {
                            Debug.LogError("[DemonKnight] Victory screen retry failed: " + retryEx);
                        }
                    }
                }
                if (loop != null)
                {
                    if (loop.townCanvasObj != null) loop.townCanvasObj.SetActive(true);
                    if (loop.battlefieldArenaObj != null) loop.battlefieldArenaObj.SetActive(false);
                }
                if (!showedVictory)
                {
                    // Fallback if the overlay still cannot show: bump night and open town.
                    loop?.AdvanceNightCounterAfterWaveWin();
                    loop?.StartTownPhase();
                }
            }
        }

        /// <summary>
        /// tip: pew-return-stars-night — EnsureDisbanded + nuclear pew reseat if non-persist leftovers remain.
        /// </summary>
        private static void ForceWaveDisband(GameLoopManager loop, HashSet<string> deadIds, bool waveWon)
        {
            loop = loop ?? DemonKnightCompatApi.ResolveLoop() ?? Object.FindFirstObjectByType<GameLoopManager>();
            if (loop == null)
            {
                Debug.LogError("[DemonKnight] ForceWaveDisband: NO GameLoopManager — cannot return survivors to pews!");
                return;
            }

            int before = loop.recruitedParty != null ? loop.recruitedParty.Count : 0;
            Debug.Log($"[DemonKnight] ForceWaveDisband before={before} won={waveWon} tip pew-return-stars-night");
            DemonKnightCompatApi.EnsureDisbandedAfterWave(loop, deadIds, waveWon);

            if (loop.recruitedParty == null)
                loop.recruitedParty = new List<RecruitInstance>();

            // Nuclear: Mordred may remain hired — dump any other leftovers onto pews with ★.
            if (loop.recruitedParty.Count > 0
                && loop.recruitedParty.Any(r => r != null && !GameLoopManager.UnitPersistsAcrossWaves(r.unitType)))
            {
                Debug.LogWarning(
                    "[DemonKnight] NUCLEAR PEW RETURN — non-persist leftovers still hired tip pew-return-stars-night.");
                DemonKnightCompatApi.EnsureDisbandedAfterWave(loop, deadIds, waveWon);
                if (loop.recruitedParty != null
                    && loop.recruitedParty.Any(r => r != null && !GameLoopManager.UnitPersistsAcrossWaves(r.unitType)))
                {
                    var leaves = CardFusionSystem.UnfusePartyToOriginals(loop.recruitedParty);
                    loop.recruitedParty.Clear();
                    if (loop.currentTownPool == null)
                        loop.currentTownPool = new List<RecruitInstance>();
                    foreach (var r in leaves)
                    {
                        if (r == null || RecruitInstance.IsLegendUnit(r.unitType)) continue;
                        if (GameLoopManager.UnitPersistsAcrossWaves(r.unitType))
                        {
                            loop.recruitedParty.Add(r);
                            continue;
                        }
                        IntelGossip.ApplyRememberedIntelOnly(r);
                        r.fusionIngredients = null;
                        r.SyncVeteranRankFields();
                        if (!string.IsNullOrEmpty(r.unitID))
                            loop.currentTownPool.RemoveAll(t => t != null && t.unitID == r.unitID && t != r);
                        if (!loop.currentTownPool.Contains(r))
                            loop.currentTownPool.Add(r);
                    }
                    CardFusionSystem.PurgeHeroesFromTownPool(loop.currentTownPool);
                    CardFusionSystem.Ensure()?.ResetWaveUnlocks();
                    DemonKnightCompatApi.RefreshTownAfterDisband(loop);
                }
            }

            DemonKnightCompatApi.SetMustDisband(loop, false);
            DemonKnightCompatApi.AutosaveWarband(loop);
            Debug.Log($"[DemonKnight] ForceWaveDisband after={loop.recruitedParty.Count} tip pew-return-stars-night");
        }

    }
}
