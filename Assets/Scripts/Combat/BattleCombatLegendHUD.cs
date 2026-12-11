using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// In-battle compact legend: combat verbs (Attack / Defend / Heal / Hex / Shield / Drain)
    /// plus relic availability and recent superpower / relic triggers.
    /// tip: fix-characterdatabase-cs0246 — SoftPromote-safe companion tip for Force Sync package bump.
    /// tip: tab6-battle-combat-legend — mirrors live AutoBattlerEngine / UnitVisualActor verbs only.
    /// </summary>
    public class BattleCombatLegendHUD : MonoBehaviour
    {
        public static BattleCombatLegendHUD Instance { get; private set; }

        const int MaxFeed = 5;
        const float FlashSeconds = 1.35f;

        Canvas rootCanvas;
        RectTransform panelRt;
        TextMeshProUGUI verbBody;
        TextMeshProUGUI relicBody;
        TextMeshProUGUI feedBody;
        TextMeshProUGUI toggleLabel;
        Button toggleButton;
        bool expanded = true;
        bool visible;

        readonly List<string> feed = new List<string>(MaxFeed);
        readonly HashSet<RelicID> ownedAtBattleStart = new HashSet<RelicID>();
        readonly HashSet<RelicID> usedThisBattle = new HashSet<RelicID>();
        readonly Dictionary<RelicID, float> relicFlashUntil = new Dictionary<RelicID, float>();
        float powerFlashUntil;
        string lastPowerLabel = "";
        bool hellfireDrainLive;
        bool mirrorAppliedThisBattle;

        /// <summary>Create or reuse screen overlay; call on March / battle start.</summary>
        public static BattleCombatLegendHUD Ensure()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<BattleCombatLegendHUD>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }

            var go = new GameObject("BattleCombatLegendHUD", typeof(RectTransform));
            var hud = go.AddComponent<BattleCombatLegendHUD>();
            Instance = hud;
            hud.BuildUi();
            return hud;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (rootCanvas == null) BuildUi();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            var engine = FindFirstObjectByType<AutoBattlerEngine>();
            bool battling = engine != null && engine.isBattling;
            if (battling != visible)
            {
                visible = battling;
                if (rootCanvas != null) rootCanvas.gameObject.SetActive(visible);
                if (visible) BeginBattle();
            }
            if (!visible) return;
            RefreshTexts();
        }

        public void ShowForBattle()
        {
            Ensure();
            BeginBattle();
            visible = true;
            if (rootCanvas != null) rootCanvas.gameObject.SetActive(true);
            RefreshTexts();
        }

        public void HideAfterBattle()
        {
            visible = false;
            if (rootCanvas != null) rootCanvas.gameObject.SetActive(false);
            feed.Clear();
            usedThisBattle.Clear();
            relicFlashUntil.Clear();
            lastPowerLabel = "";
        }

        void BeginBattle()
        {
            feed.Clear();
            usedThisBattle.Clear();
            relicFlashUntil.Clear();
            ownedAtBattleStart.Clear();
            lastPowerLabel = "";
            powerFlashUntil = 0f;
            mirrorAppliedThisBattle = false;
            hellfireDrainLive = SomersetRunes.IsPact(DemonicPactID.HellfireSteel);

            foreach (RelicID id in System.Enum.GetValues(typeof(RelicID)))
            {
                if (id == RelicID.None) continue;
                if (SomersetRunes.HasRelic(id)) ownedAtBattleStart.Add(id);
            }

            if (ownedAtBattleStart.Contains(RelicID.MorganasBlackMirror))
            {
                // Mirror clones at battle start via RelicManager — mark available + note.
                PushFeed("Mirror ready (clone best Peasant)", new Color(0.75f, 0.55f, 1f));
            }
            if (ownedAtBattleStart.Contains(RelicID.ScabbardOfExcalibur))
                PushFeed("Scabbard ready (Arthur/Knights)", new Color(1f, 0.9f, 0.35f));
            if (ownedAtBattleStart.Contains(RelicID.ChaliceOfTheGrail))
                PushFeed("Chalice ready (extra heals)", new Color(0.55f, 0.9f, 1f));
        }

        /// <summary>Called from BattlefieldVisualizer.SpawnPopup — classifies live combat verbs.</summary>
        public void NotifyPopup(string text, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;
            string t = text.Trim();
            string upper = t.ToUpperInvariant();

            if (upper.Contains("SCABBARD"))
                MarkRelicUsed(RelicID.ScabbardOfExcalibur, "Scabbard saved a knight!");
            else if (upper.Contains("HEXED"))
                FlashPower("Hex — APS halved", color);
            else if (upper.Contains("WARD") || upper.Contains("MARTYR"))
                FlashPower(upper.Contains("MARTYR") ? "Martyr Ward — survive lethal" : "Ward applied", color);
            else if (upper.StartsWith("+") && (color.g > color.r && color.g > color.b || upper.Contains("HEAL")))
                FlashPower("Heal " + t, color);
            else if (upper.Contains("SHIELD"))
                FlashPower("Shield absorb " + t, color);
            else if (upper.Contains("PENDRAGON") || upper.Contains("GRAIL!") || upper.Contains("FAE!")
                     || upper.Contains("AWAKENED") || upper.Contains("REVIVED") || upper.Contains("CHARMED")
                     || upper.Contains("PETRIFIED") || upper.Contains("SEDUCED") || upper.Contains("TURNCOAT")
                     || upper.Contains("ENDURE") || upper.Contains("FEAR") || upper.Contains("FLINCH")
                     || upper.Contains("PIERCE") || upper.Contains("TITHE"))
                FlashPower(t, color);
            else if (t.StartsWith("-") || t.StartsWith("+"))
                PushFeed(t, color); // damage / heal numbers
            else
                PushFeed(t, color);

            // Chalice: extra green heal popups while relic owned — light the chip.
            if (ownedAtBattleStart.Contains(RelicID.ChaliceOfTheGrail)
                && t.StartsWith("+") && color.g >= 0.7f)
                MarkRelicUsed(RelicID.ChaliceOfTheGrail, null);
        }

        /// <summary>Black Mirror clone applied at battle start.</summary>
        public void NotifyMirrorClone(string peasantName)
        {
            mirrorAppliedThisBattle = true;
            MarkRelicUsed(RelicID.MorganasBlackMirror,
                "Mirror cloned " + (string.IsNullOrEmpty(peasantName) ? "Peasant" : peasantName));
        }

        void MarkRelicUsed(RelicID id, string feedLine)
        {
            usedThisBattle.Add(id);
            relicFlashUntil[id] = Time.unscaledTime + FlashSeconds;
            if (!string.IsNullOrEmpty(feedLine))
                PushFeed(feedLine, RelicColor(id));
        }

        void FlashPower(string label, Color color)
        {
            lastPowerLabel = label;
            powerFlashUntil = Time.unscaledTime + FlashSeconds;
            PushFeed(label, color);
        }

        void PushFeed(string line, Color color)
        {
            string tinted = $"<color=#{ColorUtility.ToHtmlStringRGB(color)}>{line}</color>";
            feed.Insert(0, tinted);
            while (feed.Count > MaxFeed) feed.RemoveAt(feed.Count - 1);
        }

        void RefreshTexts()
        {
            if (verbBody != null)
            {
                hellfireDrainLive = SomersetRunes.IsPact(DemonicPactID.HellfireSteel);
                verbBody.text =
                    "<b>Your army · Enemy</b>\n"
                    + "<color=#E85A4F>● Attack</color>  strike / damage (red −N)\n"
                    + "<color=#F0C040>● Defend</color>  hit flash · Tab 6 Defend clip\n"
                    + "<color=#4FD67A>● Heal</color>  Priest / Guinevere / Chalice / lifesteal\n"
                    + "<color=#B84DFF>● Hex</color>  Morgan — target APS ×0.5\n"
                    + "<color=#4EC8E8>● Shield</color>  absorbs damage before HP\n"
                    + (hellfireDrainLive
                        ? "<color=#C45A2A>● Drain</color>  Hellfire Steel — Warrior/Knight HP/s\n"
                        : "<color=#888888>● Drain</color>  (Hellfire pact only)\n")
                    + "<size=85%><color=#AAAAAA>No poison verb in engine — Hex / Drain are the DoT-likes.</color></size>";
            }

            if (relicBody != null)
                relicBody.text = BuildRelicLine();

            if (feedBody != null)
            {
                if (feed.Count == 0)
                    feedBody.text = "<color=#888888>Powers / relics fire here…</color>";
                else
                    feedBody.text = string.Join("\n", feed);
            }

            if (panelRt != null)
                panelRt.gameObject.SetActive(expanded);
            if (toggleLabel != null)
                toggleLabel.text = expanded ? "Legend ▾" : "Legend ▸";
        }

        string BuildRelicLine()
        {
            var parts = new List<string>(5);
            parts.Add(FormatRelicChip(RelicID.ScabbardOfExcalibur, "Scabbard", "once-fatal Arthur/Knight"));
            parts.Add(FormatRelicChip(RelicID.ChaliceOfTheGrail, "Chalice", "extra heals"));
            parts.Add(FormatRelicChip(RelicID.MorganasBlackMirror, "Mirror",
                mirrorAppliedThisBattle ? "cloned" : "clone best Peasant"));
            // Horn + Cursed Dice are not battle-cast — show as meta if owned.
            if (ownedAtBattleStart.Contains(RelicID.HornOfCamelot) || SomersetRunes.HasRelic(RelicID.HornOfCamelot))
                parts.Add("<color=#888888>Horn</color><size=80%> town</size>");
            if (ownedAtBattleStart.Contains(RelicID.CursedDiceOfCaerleon) || SomersetRunes.HasRelic(RelicID.CursedDiceOfCaerleon))
                parts.Add("<color=#888888>Dice</color><size=80%> tavern</size>");
            return "<b>Relics</b>  " + string.Join("   ", parts);
        }

        string FormatRelicChip(RelicID id, string shortName, string hint)
        {
            bool owned = ownedAtBattleStart.Contains(id) || SomersetRunes.HasRelic(id);
            if (!owned)
                return $"<color=#555555>{shortName}</color>";

            bool flashing = relicFlashUntil.TryGetValue(id, out float until) && Time.unscaledTime < until;
            bool used = usedThisBattle.Contains(id);
            string col = flashing ? "#FFE566" : (used ? "#9BE89A" : "#E8E0C8");
            string mark = used ? "✓ " : "○ ";
            return $"<color={col}>{mark}{shortName}</color><size=80%> {hint}</size>";
        }

        static Color RelicColor(RelicID id) => id switch
        {
            RelicID.ScabbardOfExcalibur => new Color(1f, 0.9f, 0.35f),
            RelicID.ChaliceOfTheGrail => new Color(0.55f, 0.9f, 1f),
            RelicID.MorganasBlackMirror => new Color(0.75f, 0.55f, 1f),
            _ => Color.white
        };

        void BuildUi()
        {
            var canvasGo = new GameObject("BattleCombatLegendCanvas",
                typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(canvasGo);
            rootCanvas = canvasGo.GetComponent<Canvas>();
            rootCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            rootCanvas.sortingOrder = 320;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            transform.SetParent(canvasGo.transform, false);

            // Toggle chip — bottom-left, always visible while battling.
            var toggleGo = new GameObject("LegendToggle", typeof(RectTransform), typeof(Image), typeof(Button));
            toggleGo.transform.SetParent(canvasGo.transform, false);
            var toggleRt = toggleGo.GetComponent<RectTransform>();
            toggleRt.anchorMin = new Vector2(0f, 0f);
            toggleRt.anchorMax = new Vector2(0f, 0f);
            toggleRt.pivot = new Vector2(0f, 0f);
            toggleRt.anchoredPosition = new Vector2(16f, 16f);
            toggleRt.sizeDelta = new Vector2(120f, 36f);
            var toggleImg = toggleGo.GetComponent<Image>();
            toggleImg.color = new Color(0.08f, 0.07f, 0.06f, 0.82f);
            toggleButton = toggleGo.GetComponent<Button>();
            toggleButton.onClick.AddListener(() => { expanded = !expanded; RefreshTexts(); });
            toggleLabel = CreateTmp(toggleGo.transform, "Label", 16, TextAlignmentOptions.Center,
                new Color(0.92f, 0.88f, 0.78f));
            StretchFull((RectTransform)toggleLabel.transform);

            // Panel
            var panelGo = new GameObject("LegendPanel", typeof(RectTransform), typeof(Image));
            panelGo.transform.SetParent(canvasGo.transform, false);
            panelRt = panelGo.GetComponent<RectTransform>();
            panelRt.anchorMin = new Vector2(0f, 0f);
            panelRt.anchorMax = new Vector2(0f, 0f);
            panelRt.pivot = new Vector2(0f, 0f);
            panelRt.anchoredPosition = new Vector2(16f, 58f);
            panelRt.sizeDelta = new Vector2(420f, 268f);
            panelGo.GetComponent<Image>().color = new Color(0.06f, 0.05f, 0.05f, 0.78f);

            verbBody = CreateTmp(panelGo.transform, "Verbs", 15, TextAlignmentOptions.TopLeft,
                new Color(0.92f, 0.9f, 0.85f));
            var verbRt = (RectTransform)verbBody.transform;
            verbRt.anchorMin = new Vector2(0f, 0.42f);
            verbRt.anchorMax = new Vector2(1f, 1f);
            verbRt.offsetMin = new Vector2(12f, 4f);
            verbRt.offsetMax = new Vector2(-12f, -10f);

            relicBody = CreateTmp(panelGo.transform, "Relics", 14, TextAlignmentOptions.TopLeft,
                new Color(0.9f, 0.88f, 0.8f));
            var relicRt = (RectTransform)relicBody.transform;
            relicRt.anchorMin = new Vector2(0f, 0.22f);
            relicRt.anchorMax = new Vector2(1f, 0.42f);
            relicRt.offsetMin = new Vector2(12f, 2f);
            relicRt.offsetMax = new Vector2(-12f, -2f);

            feedBody = CreateTmp(panelGo.transform, "Feed", 13, TextAlignmentOptions.TopLeft,
                new Color(0.85f, 0.85f, 0.8f));
            var feedRt = (RectTransform)feedBody.transform;
            feedRt.anchorMin = new Vector2(0f, 0f);
            feedRt.anchorMax = new Vector2(1f, 0.22f);
            feedRt.offsetMin = new Vector2(12f, 8f);
            feedRt.offsetMax = new Vector2(-12f, -2f);

            rootCanvas.gameObject.SetActive(false);
            RefreshTexts();
        }

        static TextMeshProUGUI CreateTmp(Transform parent, string name, float size,
            TextAlignmentOptions align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = color;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            tmp.richText = true;
            tmp.raycastTarget = false;
            return tmp;
        }

        static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
