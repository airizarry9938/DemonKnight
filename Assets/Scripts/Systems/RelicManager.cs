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
// tip: architect-ui-playmode-apply — Force Delete must never wipe this type file; callers CS0103/CS0246 if it is gone.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
    public class RelicManager : MonoBehaviour
    {
        public static RelicManager Instance;

        public readonly HashSet<RelicID> ownedRelics = new HashSet<RelicID>();

        private static readonly RelicID[] DropTable =
        {
            RelicID.ScabbardOfExcalibur,
            RelicID.ChaliceOfTheGrail,
            RelicID.MorganasBlackMirror,
            RelicID.HornOfCamelot,
            RelicID.CursedDiceOfCaerleon
        };

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        public bool Has(RelicID id) => ownedRelics.Contains(id) || PlayerProfileStore.HasRelic(id);

        /// <summary>Copy profile-bank relics onto this run. Wave drops still apply.</summary>
        public void ApplyProfileRelics()
        {
            foreach (RelicID id in System.Enum.GetValues(typeof(RelicID)))
            {
                if (id == RelicID.None) continue;
                if (PlayerProfileStore.HasRelic(id))
                    ownedRelics.Add(id);
            }
        }

        /// <summary>New Game — drop all run relics.</summary>
        public void ClearAllRelics()
        {
            ownedRelics.Clear();
            Debug.Log("[DemonKnight] Relics cleared for New Game.");
        }

        public void TryAwardRelicForWave(int battleNumberJustCleared)
        {
            if (battleNumberJustCleared != 2 && battleNumberJustCleared != 4) return;

            List<RelicID> pool = new List<RelicID>();
            foreach (var id in DropTable)
            {
                if (!ownedRelics.Contains(id)) pool.Add(id);
            }

            if (pool.Count == 0) return;
            RelicID pick = pool[Random.Range(0, pool.Count)];
            ownedRelics.Add(pick);
            ApplyImmediateRelicEffects(pick);
            Debug.Log($"[Relic] Awarded {pick}");
        }

        private void ApplyImmediateRelicEffects(RelicID id)
        {
            if (id == RelicID.HornOfCamelot && GameLoopManager.Instance != null)
            {
                // tip: horde-timer-5min — Horde Arrives is fixed at 300s every night;
                // Horn keeps the trait reroll, not a town-timer extension.
                RerollThreeRandomTraits();
            }
        }

        private void RerollThreeRandomTraits()
        {
            if (GameLoopManager.Instance == null) return;
            var pool = GameLoopManager.Instance.currentTownPool;
            if (pool == null || pool.Count == 0) return;

            TraitTag[] traits = { TraitTag.Noble, TraitTag.Outlaw, TraitTag.Drunkard, TraitTag.Crusader, TraitTag.Coward, TraitTag.Loyalist };
            for (int n = 0; n < 3 && pool.Count > 0; n++)
            {
                var r = pool[Random.Range(0, pool.Count)];
                r.primaryTrait = traits[Random.Range(0, traits.Length)];
            }
        }

        public void ApplyMorganasMirrorClone(List<RecruitInstance> combatRoster)
        {
            if (!Has(RelicID.MorganasBlackMirror) || combatRoster == null || combatRoster.Count == 0) return;

            RecruitInstance best = null;
            int bestScore = int.MinValue;
            foreach (var r in combatRoster)
            {
                if (r.unitType != UnitType.Peasant) continue;
                int score = r.maxHealth + r.attackDamage * 3;
                if (score > bestScore)
                {
                    bestScore = score;
                    best = r;
                }
            }

            if (best == null) return;
            combatRoster.Add(new RecruitInstance
            {
                unitID = best.unitID + "_mirror",
                characterName = best.characterName + " (Mirror)",
                unitType = best.unitType,
                assignedRole = best.assignedRole,
                maxHealth = best.maxHealth,
                attackDamage = best.attackDamage,
                attackSpeed = best.attackSpeed,
                primaryTrait = best.primaryTrait,
                pewSeatIndex = best.pewSeatIndex,
                intelTierUnlocked = 3,
                canAttackFromBack = best.canAttackFromBack
            });
            // tip: tab6-battle-combat-legend — relic indicator when Mirror fires at battle start.
            try { BattleCombatLegendHUD.Ensure()?.NotifyMirrorClone(best.characterName); }
            catch { /* soft */ }
        }
    }
}
