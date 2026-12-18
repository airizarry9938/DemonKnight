// tip: victory-hearts — heart favorite toggle on unit rows + pew seat badge; SoftPromote Persist untouched.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Fast favorite ♥ marker. Pew seats show a filled heart when <see cref="RecruitInstance.isFavorite"/>.
    /// Unit info rows (victory / dossier / warband) get a clickable toggle — no slow animation.
    /// SoftPromote Persist untouched.
    /// </summary>
    public static class FavoriteHeartBadge
    {
        public const string ChildName = "FavoriteHeart";
        public const string ToggleChildName = "FavoriteHeartToggle";

        private static Sprite s_heartSprite;
        private static readonly List<GameObject> s_livePewRoots = new List<GameObject>(64);
        private static readonly Color Filled = new Color(0.92f, 0.22f, 0.32f, 1f);
        private static readonly Color Empty = new Color(0.55f, 0.50f, 0.48f, 0.85f);

        /// <summary>Pew / paper-doll seat: show heart only when favorited (top-left, opposite ★).</summary>
        public static void Apply(Transform seatRoot, RecruitInstance recruit)
        {
            if (seatRoot == null) return;
            bool fav = recruit != null && recruit.isFavorite;
            if (!fav)
            {
                Clear(seatRoot);
                return;
            }

            var root = EnsurePewRoot(seatRoot);
            if (root == null) return;
            var icon = root.transform.Find("HeartIcon")?.GetComponent<Image>();
            if (icon != null)
            {
                icon.sprite = HeartSprite();
                icon.color = Filled;
                icon.raycastTarget = false;
                icon.maskable = true;
                icon.enabled = true;
            }
            root.SetActive(true);
            root.transform.SetAsLastSibling();
        }

        public static void Clear(Transform seatRoot)
        {
            if (seatRoot == null) return;
            var existing = seatRoot.Find(ChildName);
            if (existing != null)
                existing.gameObject.SetActive(false);
        }

        /// <summary>
        /// Interactive ♥ button for victory / dossier / warband rows. Instant toggle.
        /// </summary>
        public static Button BindToggle(Transform parent, RecruitInstance recruit, Action onChanged = null)
        {
            if (parent == null || recruit == null) return null;
            Transform existing = parent.Find(ToggleChildName);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = new GameObject(ToggleChildName, typeof(RectTransform), typeof(Image), typeof(Button));
                go.transform.SetParent(parent, false);
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(4f, -4f);
                rt.sizeDelta = new Vector2(28f, 28f);
                var bg = go.GetComponent<Image>();
                bg.color = new Color(0.08f, 0.06f, 0.07f, 0.55f);
                bg.raycastTarget = true;

                var iconGo = new GameObject("HeartIcon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = new Vector2(0.5f, 0.5f);
                irt.anchorMax = new Vector2(0.5f, 0.5f);
                irt.pivot = new Vector2(0.5f, 0.5f);
                irt.anchoredPosition = Vector2.zero;
                irt.sizeDelta = new Vector2(20f, 20f);
                var img = iconGo.GetComponent<Image>();
                img.sprite = HeartSprite();
                img.preserveAspect = true;
                img.raycastTarget = false;
            }

            var btn = go.GetComponent<Button>();
            btn.transition = Selectable.Transition.None;
            RefreshToggleVisual(go, recruit.isFavorite);
            var captured = recruit;
            btn.onClick = new Button.ButtonClickedEvent();
            btn.onClick.AddListener(() =>
            {
                ToggleFavorite(captured);
                RefreshToggleVisual(go, captured.isFavorite);
                onChanged?.Invoke();
            });
            go.SetActive(true);
            return btn;
        }

        public static void ToggleFavorite(RecruitInstance recruit)
        {
            if (recruit == null) return;
            recruit.isFavorite = !recruit.isFavorite;
            PersistFavorite(recruit);
            RefreshChurchPewHearts();
        }

        public static void SetFavorite(RecruitInstance recruit, bool favorite)
        {
            if (recruit == null) return;
            if (recruit.isFavorite == favorite) return;
            recruit.isFavorite = favorite;
            PersistFavorite(recruit);
            RefreshChurchPewHearts();
        }

        static void PersistFavorite(RecruitInstance recruit)
        {
            var loop = GameLoopManager.Instance ?? UnityEngine.Object.FindFirstObjectByType<GameLoopManager>();
            if (loop == null) return;
            int gold = 0;
            var town = UnityEngine.Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null) gold = town.playerGold;
            try
            {
                WarbandAutosave.SaveFromLoop(loop, gold);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[DemonKnight] Favorite heart autosave skipped: " + ex.Message);
            }
        }

        public static void RefreshChurchPewHearts()
        {
            var church = UnityEngine.Object.FindFirstObjectByType<SomersetChurchUI>()
                         ?? (SomersetChurchUI)UnityEngine.Object.FindFirstObjectByType<ChurchStageUIController>();
            if (church == null) return;
            // Prefer live pew seats already bound.
            foreach (var view in UnityEngine.Object.FindObjectsByType<PaperDollSeatView>(
                         FindObjectsInactive.Exclude, FindObjectsSortMode.None))
            {
                if (view == null) continue;
                // Bound recruit is private — re-apply from hover highlight if present.
                var hover = view.GetComponent<PewSeatHoverHighlight>();
                RecruitInstance r = hover != null ? hover.BoundRecruit : null;
                Apply(view.transform, r);
            }
            // Town split pew buttons (non-PaperDoll).
            var town = UnityEngine.Object.FindFirstObjectByType<TownSplitUIController>();
            if (town != null)
            {
                // TownSplit re-applies on next populate; live heart roots update via tracked pews.
            }
            PruneLiveRoots();
        }

        static void RefreshToggleVisual(GameObject go, bool favorite)
        {
            if (go == null) return;
            var icon = go.transform.Find("HeartIcon")?.GetComponent<Image>();
            if (icon != null)
            {
                icon.sprite = HeartSprite();
                icon.color = favorite ? Filled : Empty;
            }
        }

        static GameObject EnsurePewRoot(Transform seatRoot)
        {
            Transform existing = seatRoot.Find(ChildName);
            GameObject go;
            if (existing != null)
            {
                go = existing.gameObject;
            }
            else
            {
                go = new GameObject(ChildName, typeof(RectTransform), typeof(CanvasRenderer));
                go.transform.SetParent(seatRoot, false);
                var rt = go.GetComponent<RectTransform>();
                // Top-left INSIDE the seat (★ is top-right).
                rt.anchorMin = new Vector2(0f, 1f);
                rt.anchorMax = new Vector2(0f, 1f);
                rt.pivot = new Vector2(0f, 1f);
                rt.anchoredPosition = new Vector2(2f, -2f);
                rt.sizeDelta = new Vector2(20f, 20f);

                var iconGo = new GameObject("HeartIcon", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                iconGo.transform.SetParent(go.transform, false);
                var irt = iconGo.GetComponent<RectTransform>();
                irt.anchorMin = Vector2.zero;
                irt.anchorMax = Vector2.one;
                irt.offsetMin = Vector2.zero;
                irt.offsetMax = Vector2.zero;
                var img = iconGo.GetComponent<Image>();
                img.sprite = HeartSprite();
                img.raycastTarget = false;
                img.maskable = true;
                img.preserveAspect = true;
            }

            TrackLiveRoot(go);
            go.transform.SetAsLastSibling();
            return go;
        }

        static void TrackLiveRoot(GameObject go)
        {
            if (go == null) return;
            PruneLiveRoots();
            if (!s_livePewRoots.Contains(go))
                s_livePewRoots.Add(go);
        }

        static void PruneLiveRoots()
        {
            for (int i = s_livePewRoots.Count - 1; i >= 0; i--)
            {
                if (s_livePewRoots[i] == null)
                    s_livePewRoots.RemoveAt(i);
            }
        }

        static Sprite HeartSprite()
        {
            if (s_heartSprite != null) return s_heartSprite;
            const int size = 32;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            var clear = new Color(0f, 0f, 0f, 0f);
            var pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            float cx = (size - 1) * 0.5f;
            float cy = (size - 1) * 0.42f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - cx) / (size * 0.42f);
                    float ny = (cy - y) / (size * 0.42f);
                    // Classic heart implicit curve.
                    float a = nx * nx + ny * ny - 1f;
                    float val = a * a * a - nx * nx * ny * ny * ny;
                    if (val <= 0f)
                        pixels[y * size + x] = Color.white;
                }
            }
            tex.SetPixels(pixels);
            tex.Apply(false, false);
            s_heartSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
            s_heartSprite.name = "DK_FavoriteHeart";
            return s_heartSprite;
        }
    }
}
