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
    public class DemonicPactManager : MonoBehaviour
    {
        public static DemonicPactManager Instance;

        public DemonicPactID ActivePact { get; private set; } = DemonicPactID.None;
        public bool chapelCrimsonTintActive;

        [Header("Optional Visual")]
        public UnityEngine.UI.Image chapelTintOverlay;

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        public void ClearPact()
        {
            ActivePact = DemonicPactID.None;
            chapelCrimsonTintActive = false;
            if (chapelTintOverlay != null)
            {
                var c = chapelTintOverlay.color;
                c.a = 0f;
                chapelTintOverlay.color = c;
            }
            // Endless Hourglass / Silver Tongue side effects must not survive New Game.
            if (GrudgeSaveManager.Instance != null)
                GrudgeSaveManager.Instance.grudgeDeltaMultiplier = 1f;
            if (GameLoopManager.Instance != null)
                GameLoopManager.Instance.disableTownTimer = false;
        }

        public bool TryAcceptPact(DemonicPactID pact, TownSplitUIController townUI)
        {
            if (ActivePact != DemonicPactID.None) return false;
            ActivePact = pact;
            chapelCrimsonTintActive = true;
            if (chapelTintOverlay != null)
            {
                chapelTintOverlay.color = new Color(0.55f, 0.05f, 0.08f, 0.28f);
            }

            switch (pact)
            {
                case DemonicPactID.SilverTongue:
                    if (townUI != null) townUI.playerGold += 120;
                    GameLoopManager.Instance?.NoteGoldEarned(120);
                    if (GameLoopManager.Instance != null)
                    {
                        foreach (var c in GameLoopManager.Instance.currentTownPool)
                            c.intelTierUnlocked = 3;
                    }
                    break;
                case DemonicPactID.Usurpation:
                    // Mordred & Morgan spawn into warband at wave 1 start (handled in AutoBattlerEngine).
                    break;
                case DemonicPactID.EndlessHourglass:
                    if (GameLoopManager.Instance != null)
                        GameLoopManager.Instance.disableTownTimer = true;
                    break;
            }

            // Pacts double cross-run grudge staging via GrudgeSaveManager multiplier.
            if (GrudgeSaveManager.Instance != null)
                GrudgeSaveManager.Instance.grudgeDeltaMultiplier = 2f;

            Debug.Log($"[Pact] Accepted {pact}");
            return true;
        }

        public float GetEndlessHourglassExtraBudget(float townSecondsSpent)
        {
            if (ActivePact != DemonicPactID.EndlessHourglass) return 0f;
            return 15f * (townSecondsSpent / 60f);
        }

        public int GetEndlessHourglassExtraDreadLords(float townSecondsSpent)
        {
            if (ActivePact != DemonicPactID.EndlessHourglass) return 0;
            return Mathf.FloorToInt(townSecondsSpent / 60f);
        }
    }
}
