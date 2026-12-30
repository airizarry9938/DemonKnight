// tip: profile-compile-errors — restore missing profile types through Force Sync; RelicManager keeps the readonly relic set; units extrasScroll locals stay unique; ResolveMainSha keeps a live main SHA; SoftPromote Persist untouched.
// tip: diagnose-stale-compile — Diagnose waits for compile when disk already matches GitHub main; Sync AutoRepairGate probes stay split; SoftPromote Persist untouched.
// tip: warband-grade-ceiling — size and strength set the wave-10 letter ceiling; SoftPromote Persist untouched.
// tip: warband-gallery-grades — menu gallery of saved warbands; view, sort, delete only; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Career gallery. Viewing or deleting a saved warband never resumes a run,
    /// replays a wave, or grants gold or rewards.
    /// </summary>
    public class WarbandGalleryUI : MonoBehaviour
    {
        public static WarbandGalleryUI Instance;

        GameObject root;
        TextMeshProUGUI bodyText;
        Transform listHost;
        string sortMode = "newest";
        string selectedId;

        public static WarbandGalleryUI EnsureExists()
        {
            if (Instance != null) return Instance;
            var existing = FindFirstObjectByType<WarbandGalleryUI>();
            if (existing != null)
            {
                Instance = existing;
                return existing;
            }
            var go = new GameObject("WarbandGalleryUI");
            DontDestroyOnLoad(go);
            return go.AddComponent<WarbandGalleryUI>();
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
            selectedId = null;
            Refresh();
        }

        public void Hide()
        {
            if (root != null) root.SetActive(false);
        }

        void Refresh()
        {
            PlayerProfileStore.Load();
            var list = SortedCopy();
            bodyText.text =
                "<b>WARBAND GALLERY</b>\n"
                + list.Count + " / " + PlayerProfileStore.WarbandCollectionCap
                + " saved  ·  sort: " + SortLabel(sortMode) + "\n"
                + "View and delete only. This gallery cannot continue a run or grant gold.";
            RebuildList(list);
        }

        List<SavedWarbandRecord> SortedCopy()
        {
            var src = PlayerProfileStore.Current.savedWarbands;
            var list = new List<SavedWarbandRecord>();
            if (src != null)
            {
                for (int i = 0; i < src.Count; i++)
                    if (src[i] != null) list.Add(src[i]);
            }
            list.Sort(CompareRecords);
            return list;
        }

        int CompareRecords(SavedWarbandRecord a, SavedWarbandRecord b)
        {
            switch (sortMode)
            {
                case "oldest":
                    return string.CompareOrdinal(a.savedAtUtc ?? "", b.savedAtUtc ?? "");
                case "grade-high":
                    int gh = WarbandGrade.LetterRank(b.gradeLetter).CompareTo(WarbandGrade.LetterRank(a.gradeLetter));
                    return gh != 0 ? gh : b.gradeScore.CompareTo(a.gradeScore);
                case "grade-low":
                    int gl = WarbandGrade.LetterRank(a.gradeLetter).CompareTo(WarbandGrade.LetterRank(b.gradeLetter));
                    return gl != 0 ? gl : a.gradeScore.CompareTo(b.gradeScore);
                case "gold":
                    return b.goldEarned.CompareTo(a.goldEarned);
                case "name":
                    return string.Compare(a.rosterSummary ?? "", b.rosterSummary ?? "", System.StringComparison.OrdinalIgnoreCase);
                default:
                    return string.CompareOrdinal(b.savedAtUtc ?? "", a.savedAtUtc ?? "");
            }
        }

        static string SortLabel(string mode)
        {
            switch (mode)
            {
                case "oldest": return "Oldest";
                case "grade-high": return "Grade high";
                case "grade-low": return "Grade low";
                case "gold": return "Gold earned";
                case "name": return "Roster name";
                default: return "Newest";
            }
        }

        void RebuildList(List<SavedWarbandRecord> list)
        {
            if (listHost == null) return;
            for (int i = listHost.childCount - 1; i >= 0; i--)
                Destroy(listHost.GetChild(i).gameObject);

            float y = 0f;
            if (list.Count == 0)
            {
                AddRow("No saved warbands yet.", null, ref y);
            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var rec = list[i];
                    string grade = string.IsNullOrEmpty(rec.gradeLetter) ? "—" : rec.gradeLetter;
                    string label = grade + "  ·  " + rec.unitCount + " units  ·  "
                                   + rec.goldEarned + "g  ·  " + ShortDate(rec.savedAtUtc)
                                   + "\n" + (rec.rosterSummary ?? "");
                    AddRow(label, rec.warbandId, ref y);
                }
            }
            var hostRt = listHost.GetComponent<RectTransform>();
            if (hostRt != null)
                hostRt.sizeDelta = new Vector2(hostRt.sizeDelta.x, Mathf.Max(400f, -y + 20f));
        }

        static string ShortDate(string utc)
        {
            if (string.IsNullOrEmpty(utc) || utc.Length < 10) return utc ?? "";
            return utc.Substring(0, 10);
        }

        void AddRow(string label, string id, ref float y)
        {
            var go = new GameObject(string.IsNullOrEmpty(id) ? "Empty" : id, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(listHost, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.sizeDelta = new Vector2(-12f, 64f);
            rt.anchoredPosition = new Vector2(0f, y);
            bool selected = !string.IsNullOrEmpty(id) && id == selectedId;
            go.GetComponent<Image>().color = selected
                ? new Color(0.28f, 0.34f, 0.22f, 1f)
                : new Color(0.18f, 0.2f, 0.26f, 1f);
            var tmpGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            tmpGo.transform.SetParent(go.transform, false);
            var trt = tmpGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = new Vector2(8f, 4f);
            trt.offsetMax = new Vector2(-8f, -4f);
            var tmp = tmpGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 18f;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            if (!string.IsNullOrEmpty(id))
            {
                string captured = id;
                go.GetComponent<Button>().onClick.AddListener(() =>
                {
                    selectedId = captured;
                    ShowSelected(captured);
                    Refresh();
                });
            }
            y -= 70f;
        }

        void ShowSelected(string id)
        {
            var rec = PlayerProfileStore.FindSavedWarband(id);
            if (rec == null) return;
            bodyText.text =
                "<b>WARBAND GALLERY</b>\n"
                + "Grade " + (string.IsNullOrEmpty(rec.gradeLetter) ? "—" : rec.gradeLetter)
                + "  (" + rec.gradeScore + "/100)\n"
                + rec.unitCount + " units  ·  " + rec.goldEarned + "g earned  ·  wave " + rec.wavesWon + "\n"
                + (rec.rosterSummary ?? "") + "\n"
                + (rec.gradeBreakdown ?? "") + "\n"
                + "Delete removes this saved warband. It does not replay the run.";
        }

        void CycleSort()
        {
            switch (sortMode)
            {
                case "newest": sortMode = "oldest"; break;
                case "oldest": sortMode = "grade-high"; break;
                case "grade-high": sortMode = "grade-low"; break;
                case "grade-low": sortMode = "gold"; break;
                case "gold": sortMode = "name"; break;
                default: sortMode = "newest"; break;
            }
            Refresh();
        }

        void DeleteSelected()
        {
            if (string.IsNullOrEmpty(selectedId))
            {
                bodyText.text = "<b>WARBAND GALLERY</b>\nSelect a saved warband, then Delete.";
                return;
            }
            PlayerProfileStore.DeleteSavedWarband(selectedId);
            selectedId = null;
            Refresh();
        }

        void EnsureUi()
        {
            if (root != null) return;
            root = new GameObject("WarbandGalleryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            DontDestroyOnLoad(root);
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 30010;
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
            trt.anchorMin = new Vector2(0.08f, 0.68f);
            trt.anchorMax = new Vector2(0.92f, 0.96f);
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            bodyText = textGo.GetComponent<TextMeshProUGUI>();
            bodyText.fontSize = 22f;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.color = new Color(0.92f, 0.86f, 0.7f);
            bodyText.textWrappingMode = TextWrappingModes.Normal;
            bodyText.raycastTarget = false;

            var scrollGo = new GameObject("GalleryScroll", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollGo.transform.SetParent(root.transform, false);
            var srt = scrollGo.GetComponent<RectTransform>();
            srt.anchorMin = new Vector2(0.12f, 0.16f);
            srt.anchorMax = new Vector2(0.88f, 0.66f);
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
            listHost = content.transform;
            var scroll = scrollGo.GetComponent<ScrollRect>();
            scroll.viewport = viewport.GetComponent<RectTransform>();
            scroll.content = crt;
            scroll.horizontal = false;
            scroll.vertical = true;

            var sort = MakeButton(root.transform, "SortGallery", "Sort", new Vector2(-280f, 36f));
            sort.onClick.AddListener(CycleSort);
            var del = MakeButton(root.transform, "DeleteGallery", "Delete", new Vector2(0f, 36f));
            del.onClick.AddListener(DeleteSelected);
            var close = MakeButton(root.transform, "CloseGallery", "Back to Menu", new Vector2(280f, 36f));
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
            rt.sizeDelta = new Vector2(220f, 48f);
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
