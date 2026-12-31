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
// tip: architect-ui-playmode-apply — Force Delete must never wipe DemonHordeGenerator; AutoBattlerEngine CS0246 if this type file is gone.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    public class DemonHordeGenerator : MonoBehaviour
    {
        // Balance V2: 20 + (wave−1)×18 ; mult 1 + (wave−1)×0.12
        public int baseHordePowerBudget = 20;
        public int powerIncreasePerBattle = 18;
        public float statScalePerBattle = 0.12f;

        public List<CombatUnit> GenerateHordeForBattle(int battleNumber)
        {
            List<CombatUnit> horde = new List<CombatUnit>();
            int budget = baseHordePowerBudget + ((battleNumber - 1) * powerIncreasePerBattle);
            var loopHorde = GameLoopManager.Instance;
            budget = DraftCapRewards.ScaleHordeBudget(loopHorde, budget);
            if (loopHorde != null) loopHorde.nextWaveHarderHordeActive = false;
            float mult = 1f + ((battleNumber - 1) * statScalePerBattle);
            int idx = 0;

            while (budget >= 3)
            {
                CombatUnit demon = PickChaoticDemon(budget, battleNumber, mult, idx++);
                horde.Add(demon);
                budget -= demon.powerValue;
            }

            return horde;
        }

        private CombatUnit PickChaoticDemon(int budget, int battleNum, float mult, int idx)
        {
            var db = CharacterDatabase.Load();
            float chaosRoll = Random.value;

            CharacterDefinition dread = db?.GetByUnitType(UnitType.DemonDreadLord);
            CharacterDefinition hound = db?.GetByUnitType(UnitType.DemonHellhound);
            CharacterDefinition imp = db?.GetByUnitType(UnitType.DemonImp);

            int dreadCost = dread != null ? Mathf.Max(1, dread.powerCost) : 18;
            int houndCost = hound != null ? Mathf.Max(1, hound.powerCost) : 7;

            if (budget >= dreadCost && battleNum >= 2 && chaosRoll < 0.40f)
            {
                if (dread != null) return dread.CreateCombatUnit(mult, idx);
                return LegacyDemon("demon_lord_", "Feral Dread Lord", UnitType.DemonDreadLord, 18, 185, 26, mult, idx);
            }

            if (budget >= houndCost && chaosRoll < 0.75f)
            {
                if (hound != null) return hound.CreateCombatUnit(mult, idx);
                return LegacyDemon("demon_hound_", "Rabid Hellhound", UnitType.DemonHellhound, 7, 65, 12, mult, idx);
            }

            if (imp != null) return imp.CreateCombatUnit(mult, idx);
            return MakeImp(idx, mult);
        }

        public static CombatUnit MakeImp(int idx, float mult)
        {
            var db = CharacterDatabase.Load();
            var imp = db?.GetByUnitType(UnitType.DemonImp);
            if (imp != null) return imp.CreateCombatUnit(mult, idx);
            return LegacyDemon("demon_imp_", "Frenzied Imp", UnitType.DemonImp, 3, 22, 6, mult, idx);
        }

        static CombatUnit LegacyDemon(
            string idPrefix, string name, UnitType type, int power, int hp, int atk, float mult, int idx)
        {
            int h = Mathf.RoundToInt(hp * mult);
            int a = Mathf.RoundToInt(atk * mult);
            return new CombatUnit
            {
                unitID = $"{idPrefix}{idx}",
                unitName = name,
                unitType = type,
                isDemon = true,
                isUnorganized = true,
                powerValue = power,
                maxHealth = h,
                currentHealth = h,
                attackDamage = a,
                attacksPerSecond = Random.Range(1.2f, 2.0f)
            };
        }

        /// <summary>
        /// Balance V2 boss roster — no boss on waves 1–2; wave 3+ from CharacterDatabase.
        /// </summary>
        public CombatUnit SpawnCorruptedLegendBoss(int battleNumber, float mult)
        {
            var db = CharacterDatabase.Load();
            var def = db?.GetBossForWave(battleNumber);
            if (def != null)
                return def.CreateCombatUnit(mult);

            // Legacy fallback if CharacterDatabase not seeded yet.
            // Lore order: keep EACH WAVE SLOT's Power/HP/ATK/APS; identity moves.
            switch (battleNumber)
            {
                case 3:
                    return Boss("boss_black_knight", "The Black Knight", UnitType.BossBlackKnight,
                        22, 210, 22, 1.4f, mult);
                case 4:
                    return Boss("boss_meleagant", "Sir Meleagant", UnitType.BossMeleagant,
                        28, 260, 26, 1.3f, mult);
                case 5:
                    return Boss("boss_king_lot", "King Lot of Lothian", UnitType.BossKingLot,
                        34, 320, 32, 1.2f, mult);
                case 6:
                    return Boss("boss_vortigern", "Vortigern, Usurper King", UnitType.BossVortigern,
                        40, 380, 38, 1.7f, mult);
                case 7:
                    return Boss("boss_accolon", "Accolon of Gaul", UnitType.BossAccolon,
                        44, 440, 42, 1.6f, mult);
                case 8:
                    return Boss("boss_questing_beast", "The Questing Beast", UnitType.BossQuestingBeast,
                        48, 510, 46, 1.5f, mult);
                case 9:
                    return Boss("boss_green_knight", "The Green Knight", UnitType.BossGreenKnight,
                        52, 600, 50, 1.9f, mult);
                default:
                    return Boss("boss_nimue", "Nimue, Queen of Thorns", UnitType.BossNimue,
                        55, 720, 55, 1.6f, mult);
            }
        }

        private static CombatUnit Boss(
            string id, string name, UnitType type, int power, int hp, int atk, float aps, float mult)
        {
            int h = Mathf.RoundToInt(hp * mult);
            int a = Mathf.RoundToInt(atk * mult);
            return new CombatUnit
            {
                unitID = id,
                unitName = name,
                unitType = type,
                isDemon = true,
                powerValue = power,
                maxHealth = h,
                currentHealth = h,
                attackDamage = a,
                attacksPerSecond = aps
            };
        }
    }
}
