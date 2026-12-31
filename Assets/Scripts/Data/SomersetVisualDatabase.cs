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
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    [CreateAssetMenu(fileName = "SomersetVisualDatabase", menuName = "Somerset/Visual Database")]
    public class SomersetVisualDatabase : ScriptableObject
    {
        [Header("Paper-Doll Bodies")]
        public List<Sprite> bodyEager;
        public List<Sprite> bodyUpright;
        public List<Sprite> bodySlouched;

        [Header("Heads by Class")]
        public List<Sprite> knightHeads;
        public List<Sprite> warriorHeads;
        public List<Sprite> peasantHeads;

        [Header("Mood Overlays")]
        public Sprite moodGrudge;
        public Sprite moodLoyalist;
        public Sprite moodCoward;

        [Header("Hero / Boss Art")]
        public List<CodexArtEntry> legendArt = new List<CodexArtEntry>();
        public List<CodexArtEntry> bossArt = new List<CodexArtEntry>();

        [Header("Dialogue & Gossip")]
        public List<string> pewDialogues = new List<string>
        {
            "Demons claw the churchyard. Show gold — or a plan.",
            "I remember dying in this pew. Pay more.",
            "For King Arthur — half price.",
            "I'm no hero... unless you steel my nerves."
        };

        public List<string> gossipWhispers = new List<string>
        {
            "He watches the exit.",
            "She mutters prayers under her breath.",
            "That one drinks the offering wine.",
            "Loyal to the crown, or so they claim."
        };

        [Header("Animators (optional)")]
        public RuntimeAnimatorController pewIdleController;
        public RuntimeAnimatorController merlinResurrectionController;

        public void SyncToTownGenerator(TownRNGGenerator gen)
        {
            if (gen == null) return;
            gen.bodyEager = new List<Sprite>(bodyEager);
            gen.bodyUpright = new List<Sprite>(bodyUpright);
            gen.bodySlouched = new List<Sprite>(bodySlouched);
            gen.headPool = new List<Sprite>();
            gen.headPool.AddRange(knightHeads);
            gen.headPool.AddRange(warriorHeads);
            gen.headPool.AddRange(peasantHeads);
            gen.knightAvatars = new List<Sprite>(knightHeads);
            gen.warriorAvatars = new List<Sprite>(warriorHeads);
            gen.peasantAvatars = new List<Sprite>(peasantHeads);
            gen.moodGrudge = moodGrudge;
            gen.moodLoyalist = moodLoyalist;
            gen.moodCoward = moodCoward;
        }
    }

    [Serializable]
    public class CodexArtEntry
    {
        public string displayName;
        public UnitType unitType;
        public Sprite portrait;
        public string blurb;
    }
}
