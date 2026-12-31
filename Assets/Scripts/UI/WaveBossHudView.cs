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
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Top HUD boss portrait next to the Night/Wave label + hover tooltip
    /// (scaled HP/ATK + signature trait from CharacterDefinition).
    /// </summary>
    public class WaveBossHudView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Image bossPortrait;
        public TextMeshProUGUI tooltipLabel;
        public GameObject tooltipRoot;

        CharacterDefinition _bound;
        float _mult = 1f;

        public static WaveBossHudView EnsureNearNightText(TextMeshProUGUI nightText)
        {
            if (nightText == null) return null;
            Transform hud = nightText.transform.parent;
            if (hud == null) return null;

            var existing = hud.GetComponentInChildren<WaveBossHudView>(true);
            if (existing != null) return existing;

            var go = new GameObject("WaveBossPortrait", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(WaveBossHudView));
            go.transform.SetParent(hud, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(48f, 48f);

            // Sit just to the left of NightText when possible.
            var nightRt = nightText.rectTransform;
            rt.anchoredPosition = nightRt.anchoredPosition + new Vector2(-nightRt.sizeDelta.x * 0.5f - 32f, 0f);

            var view = go.GetComponent<WaveBossHudView>();
            view.bossPortrait = go.GetComponent<Image>();
            view.bossPortrait.preserveAspect = true;
            view.bossPortrait.raycastTarget = true;
            view.BuildTooltip(go.transform);
            return view;
        }

        void BuildTooltip(Transform parent)
        {
            var tipGo = new GameObject("BossTooltip", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            tipGo.transform.SetParent(parent, false);
            var tipRt = tipGo.GetComponent<RectTransform>();
            tipRt.anchorMin = new Vector2(0.5f, 0f);
            tipRt.anchorMax = new Vector2(0.5f, 0f);
            tipRt.pivot = new Vector2(0.5f, 1f);
            tipRt.anchoredPosition = new Vector2(0f, -8f);
            tipRt.sizeDelta = new Vector2(260f, 90f);
            tipGo.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.12f, 0.96f);

            var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(tipGo.transform, false);
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(8f, 6f);
            trt.offsetMax = new Vector2(-8f, -6f);
            tooltipLabel = textGo.GetComponent<TextMeshProUGUI>();
            tooltipLabel.fontSize = 15f;
            tooltipLabel.color = new Color(0.95f, 0.9f, 0.8f);
            tooltipLabel.textWrappingMode = TextWrappingModes.Normal;
            tooltipRoot = tipGo;
            tipGo.SetActive(false);
        }

        public void Refresh(int wave)
        {
            _bound = GameLoopManager.GetWaveBossDefinition(wave);
            float mult = 1f + (Mathf.Max(1, wave) - 1) * 0.12f;
            _mult = mult;

            if (bossPortrait == null) bossPortrait = GetComponent<Image>();
            if (_bound == null)
            {
                if (bossPortrait != null)
                {
                    bossPortrait.enabled = false;
                    bossPortrait.sprite = null;
                }
                HideTooltip();
                return;
            }

            Sprite sp = _bound.portraitSprite != null ? _bound.portraitSprite : _bound.battleSprite;
            if (bossPortrait != null)
            {
                bossPortrait.sprite = sp;
                bossPortrait.enabled = sp != null;
                bossPortrait.color = Color.white;
            }
            if (tooltipLabel != null)
                tooltipLabel.text = _bound.FormatBossTooltip(_mult);
        }

        public void OnPointerEnter(PointerEventData eventData) => ShowTooltip();
        public void OnPointerExit(PointerEventData eventData) => HideTooltip();

        void ShowTooltip()
        {
            if (_bound == null || tooltipRoot == null) return;
            if (tooltipLabel != null)
                tooltipLabel.text = _bound.FormatBossTooltip(_mult);
            tooltipRoot.SetActive(true);
        }

        void HideTooltip()
        {
            if (tooltipRoot != null) tooltipRoot.SetActive(false);
        }
    }
}
