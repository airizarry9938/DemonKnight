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
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Full-width bottom dialog strip shown when AutoBattle starts against a boss.
    /// Built at runtime (no scene wiring required). Call <see cref="ShowForBoss"/>.
    /// </summary>
    public class BattleBossDialogUI : MonoBehaviour
    {
        public static BattleBossDialogUI Instance { get; private set; }

        [Tooltip("Seconds the bar stays up before auto-dismiss (click also dismisses).")]
        public float autoDismissSeconds = 4.5f;

        private Canvas canvas;
        private GameObject root;
        private TextMeshProUGUI speakerText;
        private TextMeshProUGUI bodyText;
        private Coroutine dismissRoutine;
        private bool isShowing;

        /// <summary>True while the intro bar is visible — AutoBattlerEngine holds combat.</summary>
        public static bool IsBlockingCombat =>
            Instance != null && Instance.isShowing;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public static BattleBossDialogUI Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("BattleBossDialogUI");
            return go.AddComponent<BattleBossDialogUI>();
        }

        public static void ShowForBoss(CombatUnit boss)
        {
            if (boss == null || !IsBossType(boss.unitType)) return;
            Ensure().Present(boss.unitName, PickLine(boss.unitType));
        }

        public static void Hide()
        {
            if (Instance != null) Instance.Dismiss();
        }

        public static bool IsBossType(UnitType t) =>
            t.ToString().StartsWith("Boss");

        private void Present(string speaker, string line)
        {
            EnsureUi();
            if (root != null) root.SetActive(true);
            if (speakerText != null) speakerText.text = speaker;
            if (bodyText != null) bodyText.text = line;
            isShowing = true;

            if (dismissRoutine != null) StopCoroutine(dismissRoutine);
            dismissRoutine = StartCoroutine(AutoDismiss());
        }

        private IEnumerator AutoDismiss()
        {
            float t = Mathf.Max(1.5f, autoDismissSeconds);
            yield return new WaitForSecondsRealtime(t);
            Dismiss();
        }

        private void Dismiss()
        {
            if (dismissRoutine != null)
            {
                StopCoroutine(dismissRoutine);
                dismissRoutine = null;
            }
            isShowing = false;
            if (root != null) root.SetActive(false);
        }

        private void EnsureUi()
        {
            if (canvas != null) return;

            var canvasGo = new GameObject("BossDialogCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 320;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            root = new GameObject("BossDialogBar", typeof(RectTransform), typeof(Image), typeof(Button));
            root.transform.SetParent(canvasGo.transform, false);
            var rt = root.GetComponent<RectTransform>();
            // Full width across the bottom of the frame.
            rt.anchorMin = new Vector2(0f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(0f, 168f);
            rt.anchoredPosition = Vector2.zero;

            var img = root.GetComponent<Image>();
            img.color = new Color(0.06f, 0.05f, 0.08f, 0.92f);
            img.raycastTarget = true;

            var btn = root.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            btn.onClick.AddListener(Dismiss);

            // Top accent rule
            var rule = new GameObject("Accent", typeof(RectTransform), typeof(Image));
            rule.transform.SetParent(root.transform, false);
            var ruleRt = rule.GetComponent<RectTransform>();
            ruleRt.anchorMin = new Vector2(0f, 1f);
            ruleRt.anchorMax = new Vector2(1f, 1f);
            ruleRt.pivot = new Vector2(0.5f, 1f);
            ruleRt.sizeDelta = new Vector2(0f, 3f);
            ruleRt.anchoredPosition = Vector2.zero;
            rule.GetComponent<Image>().color = new Color(0.72f, 0.22f, 0.28f, 1f);
            rule.GetComponent<Image>().raycastTarget = false;

            speakerText = MakeLabel(root.transform, "Speaker",
                new Vector2(0.04f, 0.58f), new Vector2(0.96f, 0.92f), 28f, FontStyles.Bold,
                new Color(0.95f, 0.78f, 0.45f));
            bodyText = MakeLabel(root.transform, "Body",
                new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.58f), 22f, FontStyles.Normal,
                new Color(0.90f, 0.88f, 0.84f));

            var hint = MakeLabel(root.transform, "Hint",
                new Vector2(0.70f, 0.02f), new Vector2(0.98f, 0.18f), 14f, FontStyles.Italic,
                new Color(0.55f, 0.55f, 0.52f));
            hint.alignment = TextAlignmentOptions.Right;
            hint.text = "Click to continue";
        }

        private static TextMeshProUGUI MakeLabel(
            Transform parent, string name, Vector2 aMin, Vector2 aMax, float size, FontStyles style, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = aMin;
            rt.anchorMax = aMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.fontStyle = style;
            tmp.color = color;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.raycastTarget = false;
            return tmp;
        }

        private static string PickLine(UnitType boss)
        {
            switch (boss)
            {
                case UnitType.BossBlackKnight:
                    return "\"None shall pass the churchyard while I stand. Draw steel — or kneel.\"";
                case UnitType.BossVortigern:
                    return "\"Arthur's crown was never his. Watch your warband burn for a usurper's throne.\"";
                case UnitType.BossGreenKnight:
                    return "\"Strike true, Camelot. My head returns — does yours?\"";
                case UnitType.BossAccolon:
                    return "\"Excalibur's twin thirsts. Bleed for Morgan's favor.\"";
                case UnitType.BossMeleagant:
                    return "\"Your backline belongs to me. Guinevere waits — and so do your archers.\"";
                case UnitType.BossKingLot:
                    return "\"Lothian answers with steel and swarm. Imps! To the churchyard!\"";
                case UnitType.BossQuestingBeast:
                    return "\"*A howl that curdles hire-ledgers.* The Beast remembers every wound.\"";
                case UnitType.BossNimue:
                    return "\"Thorns for the faithful. Come closer, little knights — the lake remembers.\"";
                default:
                    return "\"The horde parts. A legend corrupted bars your path.\"";
            }
        }
    }
}
