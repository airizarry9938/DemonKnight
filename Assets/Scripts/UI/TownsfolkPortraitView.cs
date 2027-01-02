// tip: church-panel-heart-clear — church unit panel portrait stays inside the side column below the secondary bar; SoftPromote Persist untouched.
// tip: church-pew-mainview-layout — church unit panel profile pic stays a card portrait at the top of the side column; SoftPromote Persist untouched.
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
// tip: architect-ui-playmode-apply — Force Delete must never wipe TownsfolkPortraitView; SomersetChurchUI CS0246 if this type file is gone.
using UnityEngine;
using UnityEngine.UI;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Dossier portrait: one Sprite on Body (Outfit/Head/Prop forced off by TownsfolkVisualApplier).
    /// tip: fix-church-recruit-inspect — keep inspect portrait at 100×100 inside Panel_Dossier;
    /// never stretch-fill the church stage (that looked like "bigger sprites only").
    /// SoftPromote Persist untouched.
    /// </summary>
    public class TownsfolkPortraitView : MonoBehaviour
    {
        public const float DossierPortraitSize = 112f;

        public Image bodyLayer;
        public Image outfitLayer;
        public Image headLayer;
        public Image propLayer;

        public void Apply(RecruitInstance recruit)
        {
            var layers = EnsureLayers();
            ClampToDossierCardSize();
            if (recruit != null && recruit.appearance == null)
            {
                recruit.appearance = TownsfolkAppearance.Generate(
                    recruit.unitType, recruit.unitID, recruit.pewSeatIndex,
                    TownsfolkVisualApplier.Library);
            }
            if (recruit?.appearance != null)
                recruit.appearance.BindSeatSalt(recruit.pewSeatIndex);
            TownsfolkVisualApplier.Apply(recruit?.appearance, layers, recruit);
        }

        public void Clear()
        {
            var layers = EnsureLayers();
            if (layers.body != null) { layers.body.sprite = null; layers.body.enabled = false; }
            if (layers.outfit != null) layers.outfit.enabled = false;
            if (layers.head != null) layers.head.enabled = false;
            if (layers.prop != null) layers.prop.enabled = false;
        }

        /// <summary>Force SelectedAvatar / ModularPortrait to card thumbnail size (not stage-filling).</summary>
        public void ClampToDossierCardSize()
        {
            var rt = transform as RectTransform;
            if (rt == null) return;
            // Absolute 100×100 card slot — never stretch anchors across the church canvas.
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            if (rt.sizeDelta.x > DossierPortraitSize + 1f
                || rt.sizeDelta.y > DossierPortraitSize + 1f
                || rt.sizeDelta.x < 8f || rt.sizeDelta.y < 8f)
            {
                rt.sizeDelta = new Vector2(DossierPortraitSize, DossierPortraitSize);
            }
            foreach (var img in GetComponentsInChildren<Image>(true))
            {
                if (img == null) continue;
                img.preserveAspect = true;
                var childRt = img.rectTransform;
                if (childRt == null || childRt == rt) continue;
                // Layer children fill the 100×100 host only.
                childRt.anchorMin = Vector2.zero;
                childRt.anchorMax = Vector2.one;
                childRt.offsetMin = Vector2.zero;
                childRt.offsetMax = Vector2.zero;
            }
        }

        TownsfolkVisualApplier.LayerSet EnsureLayers()
        {
            var set = TownsfolkVisualApplier.EnsureChildLayers(transform, createIfMissing: true);
            bodyLayer = set.body;
            outfitLayer = set.outfit;
            headLayer = set.head;
            propLayer = set.prop;
            return set;
        }

        /// <summary>
        /// Use existing dossier Image as host: wrap into a portrait root if needed.
        /// tip: fix-church-recruit-inspect — preferredParent must be Panel_Dossier (or SelectedAvatar),
        /// never the church stage root.
        /// </summary>
        public static TownsfolkPortraitView EnsureOn(Image hostOrNull, Transform preferredParent)
        {
            if (hostOrNull != null)
            {
                var existing = hostOrNull.GetComponent<TownsfolkPortraitView>();
                if (existing != null)
                {
                    existing.ClampToDossierCardSize();
                    return existing;
                }

                // Convert single Image into layered stack parented to same transform.
                var view = hostOrNull.gameObject.AddComponent<TownsfolkPortraitView>();
                // Hide host fill — children render the modular stack.
                hostOrNull.color = new Color(1f, 1f, 1f, 0f);
                hostOrNull.raycastTarget = false;
                view.EnsureLayers();
                view.ClampToDossierCardSize();
                return view;
            }

            if (preferredParent == null) return null;
            Transform existingTf = preferredParent.Find("ModularPortrait");
            GameObject go;
            if (existingTf != null) go = existingTf.gameObject;
            else
            {
                go = new GameObject("ModularPortrait", typeof(RectTransform), typeof(TownsfolkPortraitView));
                go.transform.SetParent(preferredParent, false);
                var rt = go.GetComponent<RectTransform>();
                // tip: fix-church-recruit-inspect — fixed 100×100 card; NOT stretch 0–0.28 × 0.35–0.95.
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                rt.pivot = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(16f, 420f);
                rt.sizeDelta = new Vector2(DossierPortraitSize, DossierPortraitSize);
            }
            var created = go.GetComponent<TownsfolkPortraitView>();
            created?.ClampToDossierCardSize();
            return created;
        }
    }
}
