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
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: battle-alt-turns — living good and evil alternate one unit at a time; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — Sync ACCEPT SetSuppressedForTownModals; reject legacy sort-40 assign; SoftPromote Persist untouched.
// tip: battle-bg-fullscreen — companion tip bump; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Visible ★ badge on pew / paper-doll seats for wave-victory experience
    /// (stacks; −5g hire each; one ★ per survived wave, uncapped). Drawn gold star
    /// + count so TMP fonts without a ★ glyph still show experience. Anchored
    /// inside the seat so pew overlap / masks cannot clip it off the top edge.
    /// tip: fix-stars-bleed-panels — never nest overrideSorting Canvas (sort 40/520
    /// bled through dice / Legends / warband / unit-info). Suppress while town
    /// modals are open. SoftPromote Persist untouched.
    /// </summary>
    public static class VictoryStarBadge
    {
        public const string ChildName = "VictoryStars";
        /// <summary>Legacy nested-canvas sort that bled above TownCanvas modals.</summary>
        public const int LegacyBleedSortOrder = 40;

        private static Sprite s_starSprite;
        private static Sprite s_pillSprite;
        private static bool s_suppressedForTownModals;
        private static readonly List<GameObject> s_liveRoots = new List<GameObject>(64);

        /// <summary>
        /// tip: fix-stars-bleed-panels — hide pew ★ while dice / Legends / warband /
        /// unit-info are open so leftover nested Canvases cannot steal clicks.
        /// </summary>
        public static void SetSuppressedForTownModals(bool suppressed)
        {
            s_suppressedForTownModals = suppressed;
            PruneLiveRoots();
            for (int i = 0; i < s_liveRoots.Count; i++)
            {
                var go = s_liveRoots[i];
                if (go == null) continue;
                StripStaleCanvas(go);
                if (suppressed)
                    go.SetActive(false);
            }
        }

        public static bool IsSuppressedForTownModals => s_suppressedForTownModals;

        public static void Apply(Transform seatRoot, RecruitInstance recruit)
        {
            if (seatRoot == null) return;
            int stars = recruit != null ? recruit.EffectiveVeteranRank : 0;
            if (stars <= 0)
            {
                Clear(seatRoot);
                return;
            }

            var root = EnsureRoot(seatRoot);
            if (root == null) return;

            // tip: fix-stars-bleed-panels — keep ★ under pew avatars only; never draw
            // while a town modal is open (even if a stale nested Canvas remained).
            if (s_suppressedForTownModals)
            {
                root.SetActive(false);
                return;
            }

            var starImg = root.transform.Find("StarIcon")?.GetComponent<Image>();
            var label = root.transform.Find("StarCount")?.GetComponent<TextMeshProUGUI>();
            if (starImg != null)
            {
                starImg.sprite = StarSprite();
                starImg.color = new Color(1f, 0.84f, 0.15f, 1f);
                starImg.raycastTarget = false;
                starImg.maskable = true;
                starImg.enabled = true;
                starImg.gameObject.SetActive(true);
            }
            if (label != null)
            {
                // ASCII digits always render; ★ when the TMP font has the glyph.
                // tip: veteran-stars — always print the count so 1-wave and 4+ veterans read clearly.
                label.text = $"★×{stars}";
                label.color = new Color(1f, 0.95f, 0.45f, 1f);
                label.fontSize = stars >= 10 ? 12f : 14f;
                label.fontStyle = FontStyles.Bold;
                label.outlineWidth = 0.25f;
                label.outlineColor = new Color(0.12f, 0.06f, 0f, 1f);
                label.raycastTarget = false;
                label.enabled = true;
                label.gameObject.SetActive(true);
            }

            FitBadgeWidth(root, stars);
            root.SetActive(true);
            root.transform.SetAsLastSibling();
        }

        static void FitBadgeWidth(GameObject root, int stars)
        {
            if (root == null) return;
            var rt = root.GetComponent<RectTransform>();
            if (rt == null) return;
            int digits = stars >= 100 ? 3 : stars >= 10 ? 2 : 1;
            rt.sizeDelta = new Vector2(40f + digits * 16f, 22f);
        }

        public static void Clear(Transform seatRoot)
        {
            if (seatRoot == null) return;
            var existing = seatRoot.Find(ChildName);
            if (existing != null)
                existing.gameObject.SetActive(false);
        }

        private static GameObject EnsureRoot(Transform seatRoot)
        {
            Transform existing = seatRoot.Find(ChildName);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                // tip: scout-sell-battle-pews — NO nested overrideSorting Canvas (stars bled through modals).
                // tip: fix-stars-bleed-panels — stay in pew hierarchy; Sync MustRestore must NOT require sortingOrder=40.
                // Stay in pew hierarchy so RectMask2D / modal canvases correctly occlude ★.
                go = new GameObject(ChildName, typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(seatRoot, false);
                var rt = go.GetComponent<RectTransform>();
                // Top-right INSIDE the seat — front pews / masks used to clip the
                // old above-seat placement, so veterans looked starless.
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-2f, -2f);
                rt.sizeDelta = new Vector2(56f, 22f);

                // Dark pill so the gold star reads on busy paper-doll art.
                var bgGo = new GameObject("StarBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bgGo.transform.SetParent(go.transform, false);
                var bgRt = bgGo.GetComponent<RectTransform>();
                bgRt.anchorMin = Vector2.zero;
                bgRt.anchorMax = Vector2.one;
                bgRt.offsetMin = Vector2.zero;
                bgRt.offsetMax = Vector2.zero;
                var bg = bgGo.GetComponent<Image>();
                bg.sprite = PillSprite();
                bg.color = new Color(0.08f, 0.05f, 0.02f, 0.82f);
                bg.raycastTarget = false;
                bg.maskable = true;
                bg.type = Image.Type.Sliced;

                // Gold star icon (drawn sprite — visible even if TMP lacks ★).
                var iconGo = new GameObject("StarIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0f, 0.5f);
                irt.anchorMax = new Vector2(0f, 0.5f);
                irt.pivot = new Vector2(0f, 0.5f);
                irt.anchoredPosition = new Vector2(3f, 0f);
                irt.sizeDelta = new Vector2(16f, 16f);
                var img = iconGo.GetComponent<Image>();
                img.sprite = StarSprite();
                img.raycastTarget = false;
                img.maskable = true;
                img.preserveAspect = true;

                // Count label
                var txtGo = new GameObject("StarCount", typeof(RectTransform), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(go.transform, false);
                var trt = txtGo.GetComponent<RectTransform>();
                trt.anchorMin = new Vector2(0f, 0f);
                trt.anchorMax = new Vector2(1f, 1f);
                trt.offsetMin = new Vector2(18f, 0f);
                trt.offsetMax = new Vector2(-2f, 0f);
                var tmp = txtGo.GetComponent<TextMeshProUGUI>();
                tmp.alignment = TextAlignmentOptions.MidlineLeft;
                tmp.textWrappingMode = TextWrappingModes.NoWrap;
                tmp.overflowMode = TextOverflowModes.Overflow;
                tmp.raycastTarget = false;
            }

            TrackLiveRoot(go);

            // Migrate legacy above-seat badges (anchor top-center, outside bounds).
            var migrate = go.GetComponent<RectTransform>();
            if (migrate != null)
            {
                migrate.anchorMin = new Vector2(1f, 1f);
                migrate.anchorMax = new Vector2(1f, 1f);
                migrate.pivot = new Vector2(1f, 1f);
                migrate.anchoredPosition = new Vector2(-2f, -2f);
                migrate.sizeDelta = new Vector2(56f, 22f);
            }

            StripStaleCanvas(go);
            // Ensure Image children are maskable so pew / modal masks clip stars.
            foreach (var img in go.GetComponentsInChildren<Image>(true))
            {
                if (img == null) continue;
                img.maskable = true;
                img.raycastTarget = false;
            }
            go.transform.SetAsLastSibling();
            return go;
        }

        static void TrackLiveRoot(GameObject go)
        {
            if (go == null) return;
            PruneLiveRoots();
            if (!s_liveRoots.Contains(go))
                s_liveRoots.Add(go);
        }

        static void PruneLiveRoots()
        {
            for (int i = s_liveRoots.Count - 1; i >= 0; i--)
            {
                if (s_liveRoots[i] == null)
                    s_liveRoots.RemoveAt(i);
            }
        }

        /// <summary>
        /// tip: scout-sell-battle-pews / fix-stars-bleed-panels — strip leftover nested
        /// Canvas overrides from older builds (sortingOrder 40/520 bled through modals).
        /// </summary>
        static void StripStaleCanvas(GameObject go)
        {
            if (go == null) return;
            var stale = go.GetComponent<Canvas>();
            if (stale == null) return;
            stale.overrideSorting = false;
            if (Application.isPlaying)
                Object.Destroy(stale);
            else
                Object.DestroyImmediate(stale);
        }

        private static Sprite StarSprite()
        {
            if (s_starSprite != null) return s_starSprite;
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var clear = new Color(0f, 0f, 0f, 0f);
            var gold = new Color(1f, 0.84f, 0.12f, 1f);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            float cx = (size - 1) * 0.5f;
            float cy = (size - 1) * 0.5f;
            float outer = size * 0.48f;
            float inner = outer * 0.42f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float ang = Mathf.Atan2(dy, dx);
                    float a = Mathf.Repeat(ang + Mathf.PI * 0.5f, Mathf.PI * 2f);
                    float sector = Mathf.PI * 2f / 5f;
                    float local = Mathf.Abs(Mathf.Repeat(a + sector * 0.5f, sector) - sector * 0.5f);
                    float edge = Mathf.Lerp(outer, inner, local / (sector * 0.5f));
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r <= edge)
                        pixels[y * size + x] = gold;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            s_starSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
            s_starSprite.name = "DK_VictoryStar";
            return s_starSprite;
        }

        private static Sprite PillSprite()
        {
            if (s_pillSprite != null) return s_pillSprite;
            const int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[size * size];
            float radius = (size - 1) * 0.5f;
            float cx = radius, cy = radius;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = x - cx;
                    float dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    pixels[y * size + x] = d <= radius
                        ? Color.white
                        : new Color(1f, 1f, 1f, 0f);
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            // 4px border so Image.Type.Sliced can stretch the middle.
            s_pillSprite = Sprite.Create(
                tex,
                new Rect(0, 0, size, size),
                new Vector2(0.5f, 0.5f),
                16f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(4f, 4f, 4f, 4f));
            s_pillSprite.name = "DK_VictoryStarPill";
            return s_pillSprite;
        }
    }
}
