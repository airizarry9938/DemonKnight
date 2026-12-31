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
using UnityEngine;

namespace ArthurianAutobattler
{
    public class SinRuneManager : MonoBehaviour
    {
        public static SinRuneManager Instance;

        public bool jealousyActive;
        public bool lustActive;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        public bool IsActive(SinRuneID id)
        {
            switch (id)
            {
                case SinRuneID.Jealousy: return jealousyActive;
                case SinRuneID.Lust: return lustActive;
                default: return false;
            }
        }

        public void SetSinRune(SinRuneID id, bool active)
        {
            switch (id)
            {
                case SinRuneID.Jealousy: jealousyActive = active; break;
                case SinRuneID.Lust: lustActive = active; break;
            }
        }

        /// <summary>New Game — clear Jealousy / Lust.</summary>
        public void ClearAllSins()
        {
            jealousyActive = false;
            lustActive = false;
        }

        public float GetLegacyPointMultiplier()
        {
            float m = 1f;
            if (jealousyActive) m += 0.75f;
            if (lustActive) m += 1.0f;
            return m;
        }

        /// <summary>Jealousy flips Loyalists into Outlaws when a legend is fused into the party.</summary>
        public void OnLegendFused()
        {
            if (!jealousyActive || GameLoopManager.Instance == null) return;
            foreach (var m in GameLoopManager.Instance.recruitedParty)
            {
                if (m.primaryTrait == TraitTag.Loyalist && !RecruitInstance.IsLegendUnit(m.unitType))
                    m.primaryTrait = TraitTag.Outlaw;
            }
        }
    }
}
