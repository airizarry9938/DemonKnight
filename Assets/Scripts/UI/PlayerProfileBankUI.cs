// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — warband gallery, 25-save cap, wave-10 letter grade; SoftPromote Persist untouched.
// tip: hardcore-profile-story — profile bank buys runes, perks, relics, and bank upgrades; church loop stays purchase-free; SoftPromote Persist untouched.
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>Profile bank screen. Purchases live here, not in the church wave loop.</summary>
    public class PlayerProfileBankUI : MonoBehaviour
    {
        public static PlayerProfileBankUI Instance;

        GameObject root;
        TextMeshProUGUI bodyText;
        Transform buttonHost;

        public static PlayerProfileBankUI EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<PlayerProfileBankUI>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }
            var go = new GameObject("PlayerProfileBankUI");
            DontDestroyOnLoad(go);
            return go.AddComponent<PlayerProfileBankUI>();
        }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else if (Instance != this) Destroy(gameObject);
        }

        public void Show()
        {
            EnsureUi();
            root.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
        }

        public bool IsOpen => root != null && root.activeSelf;

        void Refresh()
        {
            PlayerProfileStore.Load();
            var p = PlayerProfileStore.Current;
            bodyText.text =
                "<b>PROFILE BANK</b>\n"
                + "Gold: " + p.goldBank + "g\n"
                + "Runs started " + p.runsStarted + "  ·  won " + p.runsWon
                + "  ·  abandoned " + p.runsAbandoned + "\n"
                + "Waves won " + p.wavesWonLifetime + "  ·  gold earned " + p.goldEarnedLifetime + "g\n"
                + "Saved warbands: " + p.savedWarbands.Count + "\n"
                + "Runes G" + p.gossipRuneRank + "/Gm" + p.gamblerRuneRank
                + "/B" + p.bloodOathRuneRank + "/C" + p.peasantsCrownRuneRank
                + "  Treasury " + p.treasuryLevel + "  Writ " + p.writLevel
                + "  Rations " + p.rationsLevel + "\n"
                + "Buy here. Church waves do not sell runes or perks.";
            RebuildButtons();
        }

        void RebuildButtons()
        {
            if (buttonHost == null) return;
            for (int i = buttonHost.childCount - 1; i >= 0; i--)
                Destroy(buttonHost.GetChild(i).gameObject);

            float y = 0f;
            AddBuy("Gossip R" + (PlayerProfileStore.GetRuneRank(BankRuneID.Gossip) + 1),
                () => Buy(() => PlayerProfileStore.TryBuyRune(BankRuneID.Gossip)), ref y);
            AddBuy("Gambler R" + (PlayerProfileStore.GetRuneRank(BankRuneID.Gambler) + 1),
                () => Buy(() => PlayerProfileStore.TryBuyRune(BankRuneID.Gambler)), ref y);
            AddBuy("Blood-Oath R" + (PlayerProfileStore.GetRuneRank(BankRuneID.BloodOath) + 1),
                () => Buy(() => PlayerProfileStore.TryBuyRune(BankRuneID.BloodOath)), ref y);
            AddBuy("Peasant's Crown R" + (PlayerProfileStore.GetRuneRank(BankRuneID.PeasantsCrown) + 1),
                () => Buy(() => PlayerProfileStore.TryBuyRune(BankRuneID.PeasantsCrown)), ref y);
            AddBuy("Jealousy (200g)", () => Buy(() => PlayerProfileStore.TryBuySin(SinRuneID.Jealousy)), ref y);
            AddBuy("Lust (250g)", () => Buy(() => PlayerProfileStore.TryBuySin(SinRuneID.Lust)), ref y);
            AddBuy("Treasury +15g start", () => Buy(() => PlayerProfileStore.TryBuyBankUpgrade("treasury")), ref y);
            AddBuy("Writ hire discount", () => Buy(() => PlayerProfileStore.TryBuyBankUpgrade("writ")), ref y);
            AddBuy("Rations +HP", () => Buy(() => PlayerProfileStore.TryBuyBankUpgrade("rations")), ref y);
            AddBuy("Pitchfork Militia (100g)", () => Buy(() => PlayerProfileStore.TryBuyPerk(RunPerkID.PitchforkMilitia)), ref y);
            AddBuy("Arthur's Taxation (100g)", () => Buy(() => PlayerProfileStore.TryBuyPerk(RunPerkID.ArthursTaxation)), ref y);
            AddBuy("Royal Scouting (100g)", () => Buy(() => PlayerProfileStore.TryBuyPerk(RunPerkID.RoyalScoutingDecree)), ref y);
            AddBuy("Haste of Camelot (100g)", () => Buy(() => PlayerProfileStore.TryBuyPerk(RunPerkID.HasteOfCamelot)), ref y);
            AddBuy("Loaded Tavern Dice (100g)", () => Buy(() => PlayerProfileStore.TryBuyPerk(RunPerkID.TavernRiggedDice)), ref y);
            AddBuy("Scabbard (120g)", () => Buy(() => PlayerProfileStore.TryBuyRelic(RelicID.ScabbardOfExcalibur)), ref y);
            AddBuy("Chalice (120g)", () => Buy(() => PlayerProfileStore.TryBuyRelic(RelicID.ChaliceOfTheGrail)), ref y);
            AddBuy("Black Mirror (120g)", () => Buy(() => PlayerProfileStore.TryBuyRelic(RelicID.MorganasBlackMirror)), ref y);
            AddBuy("Horn (120g)", () => Buy(() => PlayerProfileStore.TryBuyRelic(RelicID.HornOfCamelot)), ref y);
            AddBuy("Cursed Dice (120g)", () => Buy(() => PlayerProfileStore.TryBuyRelic(RelicID.CursedDiceOfCaerleon)), ref y);
        }

        void Buy(System.Func<bool> purchase)
        {
            if (purchase != null && purchase())
                Refresh();
            else
                Refresh();
        }

        void AddBuy(string label, UnityEngine.Events.UnityAction click, ref float y)
        {
            var go = new GameObject(label, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(buttonHost, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-12f, 36f);
            rt.anchoredPosition = new Vector2(0f, y);
            go.GetComponent<Image>().color = new Color(0.2f, 0.24f, 0.3f, 1f);
            var tmpGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            tmpGo.transform.SetParent(go.transform, false);
            var trt = tmpGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            var tmp = tmpGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 18f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.raycastTarget = false;
            go.GetComponent<Button>().onClick.AddListener(click);
            y -= 40f;
            var hostRt = buttonHost.GetComponent<RectTransform>();
            if (hostRt != null)
                hostRt.sizeDelta = new Vector2(hostRt.sizeDelta.x, Mathf.Max(400f, -y + 20f));
        }

        void EnsureUi()
        {
            if (root != null) return;
            root = new GameObject("ProfileBankCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30000;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);

            var dim = new GameObject("Dim", typeof(RectTransform), typeof(Image));
            dim.transform.SetParent(root.transform, false);
            Stretch(dim.GetComponent<RectTransform>());
            dim.GetComponent<Image>().color = new Color(0.04f, 0.05f, 0.07f, 0.96f);

            var textGo = new GameObject("Body", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(root.transform, false);
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = new Vector2(0.06f, 0.62f);
            trt.anchorMax = new Vector2(0.94f, 0.94f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            bodyText = textGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = 24f;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.color = new Color(0.92f, 0.86f, 0.7f);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            bodyText.raycastTarget = false;

            var scrollGo = new GameObject("BuyScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollGo.transform.SetParent(root.transform, false);
            var srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.18f, 0.12f);
            srt.anchorMax = new Vector2(0.82f, 0.60f);
            srt.offsetMin = Vector2.zero;
            srt.offsetMax = Vector2.zero;
            scrollGo.GetComponent<Image>().color = new Color(0.08f, 0.09f, 0.11f, 0.95f);
            var viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewport.transform.SetParent(scrollGo.transform, false);
            Stretch(viewport.GetComponent<RectTransform>());
            viewport.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.02f);
            viewport.GetComponent<Mask>().showMaskGraphic = false;
            var content = new GameObject("Content", typeof(RectTransform));
            content.transform.SetParent(viewport.transform, false);
            var crt = content.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0f, 1f);
            crt.anchorMax = new Vector2(1f, 1f);
            crt.pivot = new Vector2(0.5f, 1f);
            crt.sizeDelta = new Vector2(0f, 800f);
            buttonHost = content.transform;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = crt;
            scroll.horizontal = false;
            scroll.vertical = true;

            var close = MakeButton(root.transform, "CloseBank", "Back to Menu", new Vector2(0f, 36f));
            close.onClick.AddListener(Hide);
            root.SetActive(false);
        }

        static Button MakeButton(Transform parent, string name, string label, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.sizeDelta = new Vector2(240f, 48f);
            rt.anchoredPosition = pos;
            go.GetComponent<Image>().color = new Color(0.22f, 0.28f, 0.36f, 1f);
            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelGo.transform.SetParent(go.transform, false);
            Stretch(labelGo.GetComponent<RectTransform>());
            var tmp = labelGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.fontSize = 22f;
            tmp.raycastTarget = false;
            return go.GetComponent<Button>();
        }

        static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
