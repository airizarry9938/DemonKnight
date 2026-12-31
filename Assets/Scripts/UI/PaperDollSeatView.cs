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
// tip: units-panel-close — LMB unit select closes the units popup so pew unit rows stay exclusive with that window; SoftPromote Persist untouched.
// tip: thief-intel-stop — scouted units and wave-victory returnees cannot become thieves; infection-stopped notice once; Free Intel only on waves 1–3; SoftPromote Persist untouched.
// tip: architect-ui-playmode-apply — Force Sync HardRestores GameDataTypes hire members and WarbandAutosave fear-price fields with GameLoop and Church callers; SoftPromote Persist untouched.
// tip: survivors-promotions-scroll — later-wave Survivors lists stay inside the panel; WARBAND PROMOTIONS scrolls in its own panel; SoftPromote Persist untouched.
// tip: church-panels-fear-price — docked unit info stays off pews/HUD/marks; Awards X and Esc close; pew hire prices move with wait, rivalries, and friends; SoftPromote Persist untouched.
// tip: battle-churchyard-scale — fight units keep a readable churchyard fraction of the video; HP bars stay small above sprites; names on hover; SoftPromote Persist untouched.
// tip: battle-world-bounds — fight camera skips NaN/Inf/extreme renderer bounds; Tab 6 sprites keep a finite churchyard size; SoftPromote Persist untouched.
// tip: thief-infection-cap — only three recruiters per wave; later thieves steal unless a recruiter slot is passed; 0g stops steal and recruit; SoftPromote Persist untouched.
// tip: battle-unit-scale — fight sprites scale with the churchyard video plane so units stay readable like the Tab 2 layout; SoftPromote Persist untouched.
// tip: thief-infection — no difficulty pick; every run starts with 3 hidden thieves; flash only signals; scout or kill clears; steal recruits new thieves; victory card clears one active thief; SoftPromote Persist untouched.
// tip: fight-layout-on-video — formation slots land on the churchyard video; player ranks stay west and the front row stays east of the back rows; SoftPromote Persist untouched.
// tip: fight-video-screen-fit — battle video and still cover-scale and center on the battle camera so the churchyard fills the screen; SoftPromote Persist untouched.
// tip: fight-video-after-march — March binds or creates BattlefieldArena before the fight video; a missing arena no longer skips Play with no log; SoftPromote Persist untouched.
// tip: enemy-stun — enemy d6 face 6 is Stun; a landed stun skips the targeted player unit's next dice roll turn; SoftPromote Persist untouched.
// tip: pew-change-exclamation — ! above a changed pew sprite until LMB select; SoftPromote Persist untouched.
// tip: fight-video-start-order — March waits for the first copied battle video frame before combat; SoftPromote Persist untouched.
// tip: battle-visualizer-cs0136 — BattlefieldVisualizer FitStillBackgroundToVideoPlane uses distinct videoNativeW/H locals so CS0136 does not block compile; fight video still copies onto a SpriteRenderer; SoftPromote Persist untouched.
// tip: fight-background-video — battle video draws on a SpriteRenderer above the still and behind units; Play starts immediately; SoftPromote Persist untouched.
// tip: pew-bookmark — unit panel Negotiate becomes Bookmark; green pew circle marks important recruits; SoftPromote Persist untouched.
// tip: battle-video-display — battle RenderTexture draws on a world RawImage above the still and behind units; Prepare then Play; SoftPromote Persist untouched.
// tip: fast-force-delete — Force Delete and Diagnose download each script once from the current main SHA, with a short timeout; Diagnose reports first and downloads only when disk is stale; SoftPromote Persist untouched.
// tip: victory-card-text — victory reward cards use readable wrapped copy; long text scrolls inside the card; End Run and Next Night stay clear; SoftPromote Persist untouched.
// tip: safe-mode-ignore — Unity 6.5 GetInstanceID CS0619 uses GetEntityId; pew outline cache and Architect SoftPromote keep the same identity; SoftPromote Persist untouched.
// tip: unity-slow-open — SafeMode OnLoad no longer re-downloads Editor hosts on a healthy later package; SoftPromote Persist untouched.
// tip: panel-cutoff-slowdown — unit panels and news scroll fully; church extras list is not rebuilt every frame; SoftPromote Persist untouched.
// tip: victory-battle-layout — smaller victory buttons and cards, scrolling info panels, extra warband pew list, smaller battle scene and units, HP bars above heads, names on hover; SoftPromote Persist untouched.
// tip: victory-two-cards — each wave victory shows two distinct cards, RNG-shuffled from the full 12-type reward pool; SoftPromote Persist untouched.
// tip: peasant-hit-victory — enemy hits on peasants play Tab 7 Get Hit; won waves show the victory screen; experienced survivors clear settled rivalries; SoftPromote Persist untouched.
// tip: get-hit-slot — incoming hits play Tab 7 Get Hit; dice Block plays Defend; empty Get Hit falls back to Defend; SoftPromote Persist untouched.
// tip: knights-valor — player-facing Full Report hire bonus is Knight's Valor; effect unchanged; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g-clean-orange — no gold on wipe, Pay Bribe +2g, and a cleaner dear-friend orange rim; SoftPromote Persist untouched.
// tip: no-gold-bribe-plus-2g — lost or wiped waves pay no gold; Pay Bribe still charges discounted BribeFee plus 2g; SoftPromote Persist untouched.
// tip: bribe-plus-2g — Pay Bribe charges discounted BribeFee plus 2g extra; SoftPromote Persist untouched.
// tip: no-gold-on-wipe — pews stay put; lost waves pay no gold; SoftPromote Persist untouched.
// tip: clean-orange-highlight — dear-friend orange is a cleaner sprite rim, not a filled box; SoftPromote Persist untouched.
// tip: church-alliances-dice — subtler purple/orange sprite rims; quicker one-thief red flash; SoftPromote Persist untouched.
// tip: legends-panel — pews stay put while HUD Legends opens the panel; SoftPromote Persist untouched.
// tip: hud-purse-legends — pews stay put while Royal Gold and Legends return to the HUD; SoftPromote Persist untouched.
// tip: hud-horizontal — pews stay put while the church HUD stretches; SoftPromote Persist untouched.
// tip: sprite-hug-highlight — purple/orange marks follow body sprite alpha, not the pew rectangle; SoftPromote Persist untouched.
// tip: march-sprite-highlight — purple rivalry and orange friend marks are sprite outlines, not filled boxes; SoftPromote Persist untouched.
// tip: church-select-dock — LMB selects, RMB deselects; seat index survives dock reflow; SoftPromote Persist untouched.
// tip: church-hud-dock — skip PewSeatHoverHighlight sibling changes while the seat is disabling; SoftPromote Persist untouched.
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: rivalry-highlight — SetRivalryCover paints a purple partly transparent wash on live rivals; SoftPromote Persist untouched.
// tip: seatview-sync-land — Force Sync must keep FlashThiefGlint inside PaperDollSeatView; SoftPromote Persist untouched.
// tip: seatview-compile-scope — FlashThiefGlint lives inside PaperDollSeatView, before ModularSpriteAnimator; SoftPromote Persist untouched.
// tip: seatview-flashthief-cs0103 — EnsureModularLayers + FlashThiefGlint stay on the seat view; SoftPromote Persist untouched.
// tip: keyboard-selector — SetKeyboardFocused for WASD/arrow pew focus; SoftPromote Persist untouched.
// tip: warband-intel-thief — hire reveal VFX only (no free Scout unlock); SoftPromote Persist untouched.
// tip: favorite-heart-land — FavoriteHeartBadge compiles from GameDataTypes + HardRestore; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — companion tip bump; SoftPromote Persist untouched.
// tip: battle-bg-fullscreen — battle BG cover fullscreen; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Pew seat: single Sprite on Body (no paperdoll Outfit/Head/Prop stack).
    /// Driven by <see cref="TownsfolkAppearance"/>.poseIndex → ModularSpriteLibrary.basePoses.
    /// </summary>
    public class PaperDollSeatView : MonoBehaviour
    {
        public Image bodyLayer;
        public Image outfitLayer;
        public Image headLayer;
        public Image propLayer;
        public Image moodLayer;
        public Button seatButton;
        public TextMeshProUGUI seatLabel;
        public RecruitInstance Bound { get; private set; }
        // tip: draft-cap-hire — boundRecruit stays declared on PaperDollSeatView. PewSeatHoverHighlight.boundRecruit is a different class. Seats are never locked by draft cap.
        RecruitInstance boundRecruit;
        System.Action boundSelectClick;
        System.Action boundDeselectClick;
        /// <summary>tip: church-select-dock — pew index kept so dock reflow never rebuilds seats.</summary>
        public int SeatIndex { get; private set; } = -1;

        /// <summary>Mouse click on this pew uses saved select / deselect bindings.</summary>
        public void HandleSeatPointer(int mouseButton)
        {
            SomersetControlSettings.EnsureLoaded();
            if (SomersetControlSettings.MatchesMouse(SomersetHotkeyAction.SelectClick, mouseButton))
            {
                boundSelectClick?.Invoke();
                return;
            }
            if (SomersetControlSettings.MatchesMouse(SomersetHotkeyAction.DeselectMouse, mouseButton)
                || SomersetControlSettings.MatchesMouse(SomersetHotkeyAction.Deselect, mouseButton))
                boundDeselectClick?.Invoke();
        }

        static bool _loggedFirstBind;

        public void RememberSeatIndex(int seatIndex)
        {
            SeatIndex = seatIndex;
        }

        /// <summary>Legacy: left-click = select. Prefer the hover/RMB overload.</summary>
        public void Bind(RecruitInstance recruit, System.Action<RecruitInstance> onClick) =>
            Bind(
                recruit,
                onLeftClick: () => onClick?.Invoke(recruit),
                onHover: null,
                onRightClick: () => onClick?.Invoke(recruit));

        /// <summary>
        /// Hover → unit info (no lock). LMB → select. RMB → deselect.
        /// </summary>
        public void Bind(
            RecruitInstance recruit,
            Action onLeftClick,
            Action onHover,
            Action onRightClick)
            => Bind(recruit, onLeftClick, onHover, onRightClick, useLibraryArt: true);

        /// <param name="useLibraryArt">
        /// False = church pews: caller paints BODY via ClassSpritePool / StageLayout assign-guide
        /// then optional FACE overlay via ApplyFaceOverlay (Tab 5). Never face-as-body.
        /// </param>
        public void Bind(
            RecruitInstance recruit,
            Action onLeftClick,
            Action onHover,
            Action onRightClick,
            bool useLibraryArt)
        {
            Bound = recruit;
            boundRecruit = recruit;
            var layers = EnsureModularLayers();
            HideNonModularImages(layers);

            if (recruit != null)
            {
                if (recruit.appearance == null && useLibraryArt)
                {
                    var lib = TownsfolkVisualApplier.Library;
                    recruit.appearance = TownsfolkAppearance.Generate(
                        recruit.unitType, recruit.unitID, recruit.pewSeatIndex, lib);
                }
                recruit.appearance?.BindSeatSalt(recruit.pewSeatIndex);
            }

            if (useLibraryArt)
            {
                TownsfolkVisualApplier.Apply(recruit?.appearance, layers, recruit);
            }
            else
            {
                if (layers.body != null)
                {
                    layers.body.sprite = null;
                    layers.body.color = new Color(0.12f, 0.10f, 0.09f, 0.40f);
                    layers.body.enabled = true;
                }
                if (layers.outfit != null) { layers.outfit.sprite = null; layers.outfit.enabled = false; }
                if (layers.head != null) { layers.head.sprite = null; layers.head.enabled = false; }
                if (layers.prop != null) { layers.prop.sprite = null; layers.prop.enabled = false; }
            }

            if (!_loggedFirstBind && recruit != null)
            {
                _loggedFirstBind = true;
                string bodyName = layers.body != null && layers.body.sprite != null
                    ? layers.body.sprite.name : "NULL";
                Debug.Log(
                    $"[DemonKnight] First pew Bind '{recruit.characterName}' useLibraryArt={useLibraryArt} body={bodyName}");
            }

            if (moodLayer != null)
            {
                moodLayer.sprite = recruit != null ? recruit.moodOverlaySprite : null;
                moodLayer.enabled = recruit != null && recruit.moodOverlaySprite != null;
                moodLayer.transform.SetAsLastSibling();
            }

            if (seatLabel != null)
            {
                bool hasArt = layers.body != null && layers.body.sprite != null;
                if (recruit != null && recruit.isSirenEnchantress) seatLabel.text = "♪";
                else if (!hasArt && recruit != null) seatLabel.text = recruit.unitType.ToString()[..1];
                else seatLabel.text = "";
                if (recruit != null && recruit.hasSponsorsEdge)
                    seatLabel.text = string.IsNullOrEmpty(seatLabel.text) ? "★ VALOR" : seatLabel.text + " ★";
                if (recruit != null && DraftCapRewards.IsBountySeat(recruit))
                    seatLabel.text = string.IsNullOrEmpty(seatLabel.text) ? "+100g" : seatLabel.text + " +100g";
            }

            if (recruit != null && recruit.IsMeleeStuckInBackRow && seatLabel != null)
            {
                seatLabel.color = new Color(1f, 0.72f, 0.2f);
                if (string.IsNullOrEmpty(seatLabel.text)) seatLabel.text = "!";
            }
            else if (seatLabel != null)
            {
                if (boundRecruit != null && DraftCapRewards.IsBountySeat(boundRecruit))
                    seatLabel.color = new Color(1f, 0.84f, 0.22f);
                else
                    seatLabel.color = new Color(0.95f, 0.9f, 0.8f);
            }

            if (seatButton == null) seatButton = GetComponent<Button>() ?? gameObject.AddComponent<Button>();
            seatButton.interactable = true;
            if (seatButton.targetGraphic == null && layers.body != null)
                seatButton.targetGraphic = layers.body;
            // No ColorTint wash — PewSeatHoverHighlight draws an outline so art stays readable.
            seatButton.transition = Selectable.Transition.None;
            boundSelectClick = onLeftClick;
            boundDeselectClick = onRightClick;
            seatButton.onClick.RemoveAllListeners();
            seatButton.onClick.AddListener(() => HandleSeatPointer(0));

            PewSeatHoverHighlight.Ensure(
                gameObject,
                recruit != null,
                onHoverInfo: onHover,
                onRightClick: () => HandleSeatPointer(1));
            GetComponent<PewSeatHoverHighlight>()?.BindRecruit(recruit);
            VictoryStarBadge.Apply(transform, recruit);
            FavoriteHeartBadge.Apply(transform, recruit);
            BookmarkPewBadge.Apply(transform, recruit);
            PewChangeExclamationBadge.Apply(transform, recruit);
            PewHireCostBadge.Apply(transform, recruit);

            var anim = ModularSpriteAnimator.EnsureOn(gameObject);
            if (useLibraryArt)
                anim?.ConfigurePaperDoll(this, recruit);
            else
                anim?.ConfigureAssignedOnlyPaperDoll(this, recruit);
        }

        /// <summary>Force body to Stage Placer / Tab 4 class-pool sprite (never a Tab 5 face).</summary>
        public void ApplyAssignedBodySprite(Sprite sp)
        {
            var layers = EnsureModularLayers();
            HideNonModularImages(layers);
            if (layers.body == null) return;
            // Soft-fail: refuse face-pool sprites as body.
            if (sp != null && LegendPewPortraitApplier.IsFacePoolSprite(sp))
            {
                Debug.LogWarning("[DemonKnight] Soft-fail ApplyAssignedBodySprite: refusing face-pool sprite " + sp.name);
                sp = null;
            }
            layers.body.sprite = sp;
            layers.body.color = Color.white;
            layers.body.enabled = sp != null;
            layers.body.preserveAspect = true;
            if (layers.outfit != null) { layers.outfit.sprite = null; layers.outfit.enabled = false; }
            if (layers.prop != null) { layers.prop.sprite = null; layers.prop.enabled = false; }
            // Keep existing face overlay if any — ApplyFaceOverlay sets Head separately.
            var anim = GetComponent<ModularSpriteAnimator>();
            if (anim != null) anim.LockBodySprite(true);
            GetComponent<PewSeatHoverHighlight>()?.RefreshLinkHighlight();
        }

        /// <summary>
        /// Optional Tab 5 face-only overlay on Head. Never writes bodySprite.
        /// Soft-fails body-pool sprites assigned as faces.
        /// </summary>
        public void ApplyFaceOverlay(Sprite face)
        {
            var layers = EnsureModularLayers();
            if (layers.head == null) return;
            if (face != null && LegendPewPortraitApplier.IsBodyPoolSprite(face))
            {
                Debug.LogWarning("[DemonKnight] Soft-fail ApplyFaceOverlay: refusing body-pool sprite " + face.name);
                face = null;
            }
            layers.head.sprite = face;
            layers.head.color = Color.white;
            layers.head.preserveAspect = true;
            layers.head.enabled = face != null;
            if (Bound != null)
                Bound.headSprite = face;
            GetComponent<PewSeatHoverHighlight>()?.RefreshLinkHighlight();
        }

        /// <summary>Solid / empty seat — no library copy.</summary>
        public void ClearBodyToSolid()
        {
            var layers = EnsureModularLayers();
            HideNonModularImages(layers);
            if (layers.body == null) return;
            layers.body.sprite = null;
            layers.body.color = new Color(0.12f, 0.10f, 0.09f, 0.40f);
            layers.body.enabled = true;
            if (layers.outfit != null) { layers.outfit.sprite = null; layers.outfit.enabled = false; }
            if (layers.head != null) { layers.head.sprite = null; layers.head.enabled = false; }
            if (layers.prop != null) { layers.prop.sprite = null; layers.prop.enabled = false; }
            var anim = GetComponent<ModularSpriteAnimator>();
            if (anim != null) anim.LockBodySprite(true);
        }

        public void BindEmpty()
        {
            Bound = null;
            boundRecruit = null;
            var layers = EnsureModularLayers();
            if (layers.body != null)
            {
                layers.body.sprite = null;
                layers.body.color = new Color(0.12f, 0.10f, 0.09f, 0.40f);
                layers.body.enabled = true;
            }
            if (layers.outfit != null) layers.outfit.enabled = false;
            if (layers.head != null) layers.head.enabled = false;
            if (layers.prop != null) layers.prop.enabled = false;
            if (moodLayer != null) moodLayer.enabled = false;
            if (seatLabel != null) seatLabel.text = "";
            VictoryStarBadge.Clear(transform);
            FavoriteHeartBadge.Clear(transform);
            BookmarkPewBadge.Clear(transform);
            PewChangeExclamationBadge.Clear(transform);
            var anim = GetComponent<ModularSpriteAnimator>();
            if (anim != null) anim.enabled = false;
            if (seatButton != null)
            {
                seatButton.onClick.RemoveAllListeners();
                seatButton.interactable = false;
            }
            PewSeatHoverHighlight.Ensure(gameObject, false, null, null);
        }

        public TownsfolkVisualApplier.LayerSet EnsureModularLayers()
        {
            // Migrate legacy single Image on root → Body child when needed.
            if (bodyLayer != null && bodyLayer.transform == transform)
            {
                // Keep reference; EnsureChildLayers will create named children.
                bodyLayer = null;
            }

            var set = TownsfolkVisualApplier.EnsureChildLayers(transform, createIfMissing: true);
            bodyLayer = set.body;
            outfitLayer = set.outfit;
            headLayer = set.head;
            propLayer = set.prop;

            // Root Image (if any) should not fight with layered children.
            var rootImg = GetComponent<Image>();
            if (rootImg != null && rootImg != bodyLayer)
            {
                rootImg.sprite = null;
                rootImg.color = new Color(1f, 1f, 1f, 0f);
                rootImg.raycastTarget = false;
                rootImg.enabled = false;
            }

            if (seatButton == null) seatButton = GetComponent<Button>();
            return set;
        }

        /// <summary>
        /// Prefab avatar buttons often keep a solid-color Image that reads as the old
        /// "box" even after modular Body/Outfit/Head are applied — hide those.
        /// Never strip victory-star / hover-rim chrome (Bind can refresh twice).
        /// </summary>
        void HideNonModularImages(TownsfolkVisualApplier.LayerSet layers)
        {
            foreach (var img in GetComponentsInChildren<Image>(true))
            {
                if (img == null) continue;
                if (img == layers.body || img == layers.outfit || img == layers.head
                    || img == layers.prop || img == moodLayer)
                {
                    img.type = Image.Type.Simple;
                    img.preserveAspect = true;
                    continue;
                }
                // Victory ★ badge + pew hover rim must stay visible across Bind refreshes.
                if (IsProtectedSeatChrome(img))
                    continue;
                img.sprite = null;
                img.enabled = false;
                img.raycastTarget = false;
            }
        }

        static bool IsProtectedSeatChrome(Image img)
        {
            if (img == null) return false;
            Transform t = img.transform;
            while (t != null)
            {
                string n = t.name;
                if (n == VictoryStarBadge.ChildName
                    || n == "StarIcon"
                    || n == "StarBg"
                    || n == FavoriteHeartBadge.ChildName
                    || n == "HeartIcon"
                    || n == BookmarkPewBadge.ChildName
                    || n == "BookmarkIcon"
                    || n == PewChangeExclamationBadge.ChildName
                    || n == "ExclamationIcon"
                    || n == "PewHoverRim"
                    || n == "RivalryCover"
                    || n == "FriendCover"
                    || n == "SpriteLinkOutline")
                    return true;
                t = t.parent;
            }
            return false;
        }

        /// <summary>tip: thief-infection — brief red pew glint shows a thief. The flash does not clear thief status.</summary>
        /// <summary>tip: somerset-gameplay-overhaul — brief red pew glint when a thief steals.</summary>
        /// <summary>tip: seatview-compile-scope — FlashThiefGlint must stay inside PaperDollSeatView, not ModularSpriteAnimator.</summary>
        /// <summary>tip: church-alliances-dice — quicker red thief flash; church plays one random thief at a time.</summary>
        public const float ThiefGlintSeconds = 0.10f;

        public void FlashThiefGlint()
        {
            StopCoroutine(nameof(ThiefGlintRoutine));
            StartCoroutine(ThiefGlintRoutine());
        }

        System.Collections.IEnumerator ThiefGlintRoutine()
        {
            // LayerSet is a struct; do not compare it to null.
            var layers = EnsureModularLayers();
            Image target = layers.body != null ? layers.body : GetComponent<Image>();
            if (target == null) yield break;
            Color orig = target.color;
            target.color = new Color(1f, 0.15f, 0.12f, 1f);
            yield return new WaitForSecondsRealtime(ThiefGlintSeconds);
            if (target != null) target.color = orig;
        }
    }

    /// <summary>
    /// Embedded in PaperDollSeatView.cs so Force Sync always lands the type with an
    /// AtomicCritical UI file. Named thin MonoScript at PewSeatHoverHighlight.cs binds scene/prefab m_Script.
    /// tip: fix-church-recruit-inspect — SoftPromote Persist untouched.
    // tip: fix-gameloop-exception-cs0246 — TipLadder companion (GameLoop CS0246); SoftPromote Persist untouched.
    /// tip: fix-church-backdrop-seats — TipLadder PaperDollSeatView host ForceOverwrite; SoftPromote Persist untouched.
    /// tip: fix-tipescape-sync-pair — Sync+TipEscape pair companion; SoftPromote Persist untouched.
    /// tip: fix-tipescape-chardbpath-cs0128 — TipEscape CS0128 companion; SoftPromote Persist untouched.
    /// tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
    /// tip: fix-church-missing-scripts — empty stub previously → "referenced script (Unknown) on this Behaviour is missing!".
    /// Hover/select = thin gold outline frame (not an opaque fill) so the avatar stays visible.
    /// </summary>
    [DisallowMultipleComponent]
    public partial class PewSeatHoverHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        const string RimName = "PewHoverRim";
        const string RivalryCoverName = "RivalryCover";
        const int OutlineTexSize = 32;
        const int OutlineThickness = 3;
        static readonly Vector3 HoverScale = new Vector3(1.06f, 1.06f, 1f);
        static readonly Color RimIdle = new Color(1f, 0.92f, 0.40f, 0f);
        static readonly Color RimHover = new Color(1f, 0.92f, 0.35f, 1f);
        static readonly Color RimSelected = new Color(1f, 0.82f, 0.20f, 1f);
        // tip: sprite-hug-highlight — purple alpha outline that follows the body sprite.
        // tip: church-alliances-dice — same purple rivalry / orange friend rims, quieter alpha.
        static readonly Color RivalryCoverColor = new Color(0.55f, 0.16f, 0.78f, 0.48f);
        // tip: sprite-hug-highlight — orange alpha outline that follows the body sprite.
        // tip: clean-orange-highlight — cleaner amber-orange friend rim; less neon than the prior mark.
        static readonly Color FriendCoverColor = new Color(0.78f, 0.52f, 0.28f, 0.40f);
        const string FriendCoverName = "FriendCover";
        const string SpriteLinkOutlineName = "SpriteLinkOutline";
        const int AlphaOutlineRadius = 1;
        const float AlphaOpaque = 0.12f;

        static Sprite s_outlineSprite;
        static readonly Dictionary<string, Sprite> s_alphaOutlines = new Dictionary<string, Sprite>();

        Image rim;
        Image rivalryCover;
        Image friendCover;
        int lastLinkSourceHash;
        Vector3 baseScale = Vector3.one;
        bool hovering;
        bool menuLocked;
        bool keyboardFocused;
        bool occupied = true;
        bool rivalryCovered;
        bool friendCovered;
        RecruitInstance boundRecruit;
        Action onHoverInfo;
        Action onRightClick;
        bool hoverScales = true;

        public static PewSeatHoverHighlight Ensure(
            GameObject go,
            bool isOccupied,
            Action onHoverInfo = null,
            Action onRightClick = null,
            bool scaleOnHover = true)
        {
            if (go == null) return null;
            var h = go.GetComponent<PewSeatHoverHighlight>();
            if (h == null) h = go.AddComponent<PewSeatHoverHighlight>();
            h.Configure(isOccupied, onHoverInfo, onRightClick, scaleOnHover);
            return h;
        }

        public void Configure(bool isOccupied, Action onHoverInfo = null, Action onRightClick = null, bool scaleOnHover = true)
        {
            occupied = isOccupied;
            this.onHoverInfo = onHoverInfo;
            this.onRightClick = onRightClick;
            hoverScales = scaleOnHover;
            if (!hovering && !menuLocked && !keyboardFocused) baseScale = transform.localScale;
            EnsureRim();
            ApplyVisual();
            if (!occupied)
            {
                hovering = false;
                menuLocked = false;
                keyboardFocused = false;
                rivalryCovered = false;
                friendCovered = false;
                boundRecruit = null;
                transform.localScale = baseScale;
                ApplyRivalryCover();
                ApplyFriendCover();
            }
        }

        /// <summary>tip: rivalry-highlight — church/warband views remember who this chrome belongs to.</summary>
        public void BindRecruit(RecruitInstance recruit)
        {
            boundRecruit = recruit;
            RefreshLinkHighlight();
        }

        public RecruitInstance BoundRecruit => boundRecruit;

        /// <summary>
        /// tip: sprite-hug-highlight — purple alpha outline that hugs the body sprite while
        /// this unit is a live rival of the selected church or warband unit. No pew-rectangle box.
        /// SoftPromote Persist untouched.
        /// </summary>
        public void SetRivalryCover(bool covered)
        {
            rivalryCovered = covered && occupied;
            if (rivalryCovered) friendCovered = false;
            ApplyRivalryCover();
            ApplyFriendCover();
        }

        public bool IsRivalryCovered => rivalryCovered;

        /// <summary>
        /// tip: negotiate-bribe / sprite-hug-highlight — orange alpha outline that hugs the body sprite.
        /// tip: clean-orange-highlight — quieter cleaner orange rim around the sprite, not a filled box.
        /// Rival purple wins if both would apply. No pew-rectangle box.
        /// </summary>
        public void SetFriendCover(bool covered)
        {
            friendCovered = covered && occupied && !rivalryCovered;
            ApplyFriendCover();
        }

        public bool IsFriendCovered => friendCovered;

        /// <summary>Rebuild rivalry/friend art after the body or face sprite changes.</summary>
        public void RefreshLinkHighlight()
        {
            lastLinkSourceHash = 0;
            ApplyRivalryCover();
            ApplyFriendCover();
        }

        /// <summary>Keep pew/avatar highlight while the LMB unit stats menu is open.</summary>
        public void SetMenuLocked(bool locked)
        {
            menuLocked = locked && occupied;
            ApplyVisual();
        }

        public bool IsMenuLocked => menuLocked;

        /// <summary>
        /// tip: keyboard-selector — WASD/arrows move pew focus (mouse hover still works).
        /// SoftPromote Persist untouched.
        /// </summary>
        public void SetKeyboardFocused(bool focused)
        {
            keyboardFocused = focused && occupied;
            ApplyVisual();
        }

        public bool IsKeyboardFocused => keyboardFocused;

        public bool IsHovering => hovering;

        bool CanReorderSeatSiblings()
        {
            if (!isActiveAndEnabled) return false;
            if (!gameObject.activeInHierarchy) return false;
            Transform p = transform.parent;
            if (p != null && !p.gameObject.activeInHierarchy) return false;
            return true;
        }

        void EnsureRim()
        {
            if (rim == null)
            {
                var existing = transform.Find(RimName);
                if (existing != null)
                    rim = existing.GetComponent<Image>();
            }
            if (rim == null)
            {
                var go = new GameObject(RimName, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(transform, false);
                // Behind body art: border sits in the 6px halo outside the sprite rect.
                go.transform.SetAsFirstSibling();
                var rt = go.GetComponent<RectTransform>();
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = new Vector2(-6f, -6f);
                rt.offsetMax = new Vector2(6f, 6f);
                rim = go.GetComponent<Image>();
            }

            // Upgrade legacy solid-fill rims → sliced outline (transparent center).
            ApplyOutlineStyle(rim);
            rim.enabled = occupied;
            rim.raycastTarget = false;
            if (rim.color.a > 0.01f && !hovering && !menuLocked && !keyboardFocused)
                rim.color = RimIdle;
        }

        static void ApplyOutlineStyle(Image img)
        {
            if (img == null) return;
            img.sprite = GetOutlineSprite();
            img.type = Image.Type.Sliced;
            img.preserveAspect = false;
            img.fillCenter = false; // belt-and-suspenders: never paint opaque center
            img.pixelsPerUnitMultiplier = 1f;
        }

        /// <summary>Runtime 9-slice white border; tinted via Image.color. Center stays clear.</summary>
        static Sprite GetOutlineSprite()
        {
            if (s_outlineSprite != null) return s_outlineSprite;

            var tex = new Texture2D(OutlineTexSize, OutlineTexSize, TextureFormat.RGBA32, false)
            {
                name = "PewHoverOutlineTex",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };

            var clear = new Color(1f, 1f, 1f, 0f);
            var solid = Color.white;
            int t = OutlineThickness;
            for (int y = 0; y < OutlineTexSize; y++)
            {
                for (int x = 0; x < OutlineTexSize; x++)
                {
                    bool edge = x < t || y < t || x >= OutlineTexSize - t || y >= OutlineTexSize - t;
                    tex.SetPixel(x, y, edge ? solid : clear);
                }
            }
            tex.Apply(false, false); // keep readable for Sprite.Create

            // border = L/B/R/T in pixels for Image.Type.Sliced
            s_outlineSprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, OutlineTexSize, OutlineTexSize),
                new Vector2(0.5f, 0.5f),
                100f,
                0,
                SpriteMeshType.FullRect,
                new Vector4(t, t, t, t));
            s_outlineSprite.name = "PewHoverOutline";
            return s_outlineSprite;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!occupied) return;
            hovering = true;
            ApplyVisual();
            // Bottom dialogue only — never opens selection menu / never locks hire select.
            onHoverInfo?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            hovering = false;
            // Menu lock keeps rim/scale while stats panel is open (LMB select).
            ApplyVisual();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!occupied || eventData == null) return;
            int button = 1;
            if (eventData.button == PointerEventData.InputButton.Left) button = 0;
            else if (eventData.button == PointerEventData.InputButton.Middle) button = 2;
            else if (eventData.button != PointerEventData.InputButton.Right) return;
            // Left mouse is owned by the seat Button so LMB does not fire twice.
            if (button == 0) return;
            var seat = GetComponent<PaperDollSeatView>();
            if (seat != null) seat.HandleSeatPointer(button);
            else onRightClick?.Invoke();
        }

        void OnDisable()
        {
            hovering = false;
            // Keep menuLocked so re-enable after brief disable still shows selection.
            // Skip ApplyVisual sibling changes — RivalryCover / PewHoverRim SetAsLastSibling
            // throws while the seat (or parent) is deactivating on quit.
            if (!CanReorderSeatSiblings())
                return;
            ApplyVisual();
        }

        void ApplyVisual()
        {
            EnsureRim();
            bool lit = occupied && (hovering || menuLocked || keyboardFocused);
            if (rim != null)
            {
                rim.enabled = occupied;
                if (!lit) rim.color = RimIdle;
                else rim.color = menuLocked ? RimSelected : RimHover;
                if (boundRecruit != null && DraftCapRewards.IsBountySeat(boundRecruit))
                    rim.color = new Color(1f, 0.82f, 0.18f, 0.95f);
            }
            transform.localScale = (hoverScales && lit) ? HoverScale : baseScale;
            ApplyRivalryCover();
            ApplyFriendCover();
        }

        void HideLegacySeatBoxes()
        {
            HideNamedCover(RivalryCoverName, ref rivalryCover);
            HideNamedCover(FriendCoverName, ref friendCover);
        }

        void HideNamedCover(string childName, ref Image cover)
        {
            if (cover == null)
            {
                var existing = transform.Find(childName);
                if (existing != null) cover = existing.GetComponent<Image>();
            }
            if (cover == null) return;
            cover.enabled = false;
            cover.gameObject.SetActive(false);
        }

        void ApplyRivalryCover()
        {
            HideLegacySeatBoxes();
            ApplySpriteHugHighlight();
        }

        void ApplyFriendCover()
        {
            HideLegacySeatBoxes();
            ApplySpriteHugHighlight();
        }

        void LateUpdate()
        {
            if (!occupied || (!rivalryCovered && !friendCovered)) return;
            int hash = ComputeLinkSourceHash();
            if (hash != lastLinkSourceHash)
                ApplySpriteHugHighlight();
        }

        /// <summary>
        /// tip: sprite-hug-highlight — paint purple/orange from body (and visible layer) alpha.
        /// Missing sprite falls back to a tight outline of the drawn body rect.
        /// </summary>
        void ApplySpriteHugHighlight()
        {
            HideLegacySeatBoxes();
            bool showRival = occupied && rivalryCovered;
            bool showFriend = occupied && friendCovered && !rivalryCovered;
            Color color = showRival ? RivalryCoverColor : FriendCoverColor;
            var sources = CollectVisibleBodyImages();
            var used = new HashSet<Image>();

            if (showRival || showFriend)
            {
                for (int i = 0; i < sources.Count; i++)
                {
                    Image src = sources[i];
                    if (src == null) continue;
                    Image outline = EnsureSpriteLinkOutline(src);
                    if (outline == null) continue;
                    used.Add(outline);
                    PaintSpriteHug(src, outline, color);
                }
            }

            HideUnusedSpriteLinkOutlines(used);
            lastLinkSourceHash = ComputeLinkSourceHash();
            if (CanReorderSeatSiblings())
            {
                var rimTf = transform.Find(RimName);
                if (rimTf != null) rimTf.SetAsLastSibling();
            }
        }

        List<Image> CollectVisibleBodyImages()
        {
            var list = new List<Image>(4);
            var seat = GetComponent<PaperDollSeatView>();
            if (seat != null)
            {
                AddVisibleBodyImage(list, seat.bodyLayer);
                AddVisibleBodyImage(list, seat.outfitLayer);
                AddVisibleBodyImage(list, seat.headLayer);
                AddVisibleBodyImage(list, seat.propLayer);
                AddVisibleBodyImage(list, seat.moodLayer);
                // Missing sprite still hugs the body layer rect, never the pew root.
                if (list.Count == 0 && seat.bodyLayer != null && !IsLinkChromeImage(seat.bodyLayer))
                    list.Add(seat.bodyLayer);
                return list;
            }

            AddVisibleBodyImage(list, GetComponent<Image>());
            var children = GetComponentsInChildren<Image>(true);
            if (children != null)
            {
                for (int i = 0; i < children.Length; i++)
                    AddVisibleBodyImage(list, children[i]);
            }
            if (list.Count == 0)
            {
                var host = GetComponent<Image>();
                if (host != null && !IsLinkChromeImage(host))
                    list.Add(host);
            }
            return list;
        }

        static void AddVisibleBodyImage(List<Image> list, Image img)
        {
            if (img == null || !img.enabled || img.sprite == null) return;
            if (IsLinkChromeImage(img)) return;
            if (list.Contains(img)) return;
            list.Add(img);
        }

        static bool IsLinkChromeImage(Image img)
        {
            if (img == null) return true;
            Transform t = img.transform;
            while (t != null)
            {
                string n = t.name;
                if (n == RimName || n == RivalryCoverName || n == FriendCoverName
                    || n == SpriteLinkOutlineName
                    || n == VictoryStarBadge.ChildName || n == "StarIcon" || n == "StarBg"
                    || n == FavoriteHeartBadge.ChildName || n == "HeartIcon"
                    || n == BookmarkPewBadge.ChildName || n == "BookmarkIcon"
                    || n == PewChangeExclamationBadge.ChildName || n == "ExclamationIcon")
                    return true;
                t = t.parent;
            }
            return false;
        }

        Image EnsureSpriteLinkOutline(Image src)
        {
            if (src == null) return null;
            Transform existing = src.transform.Find(SpriteLinkOutlineName);
            Image outline = existing != null ? existing.GetComponent<Image>() : null;
            if (outline == null)
            {
                var go = new GameObject(SpriteLinkOutlineName, typeof(RectTransform), typeof(Image));
                go.transform.SetParent(src.transform, false);
                outline = go.GetComponent<Image>();
            }
            outline.raycastTarget = false;
            outline.transform.SetAsLastSibling();
            return outline;
        }

        void PaintSpriteHug(Image src, Image outline, Color color)
        {
            Sprite alpha = src.sprite != null ? GetAlphaOutlineSprite(src.sprite, color) : null;
            var rt = outline.rectTransform;
            Rect drawn = DrawnSpriteRect(src);
            Rect local = src.rectTransform.rect;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = drawn.center - local.center;
            if (alpha != null)
            {
                float sw = Mathf.Max(1f, src.sprite.rect.width);
                float sh = Mathf.Max(1f, src.sprite.rect.height);
                float padX = drawn.width * AlphaOutlineRadius / sw;
                float padY = drawn.height * AlphaOutlineRadius / sh;
                rt.sizeDelta = new Vector2(drawn.width + padX * 2f, drawn.height + padY * 2f);
                outline.sprite = alpha;
                outline.type = Image.Type.Simple;
                outline.preserveAspect = false;
                outline.fillCenter = true;
                outline.color = Color.white;
            }
            else
            {
                rt.sizeDelta = new Vector2(drawn.width + 4f, drawn.height + 4f);
                ApplyOutlineStyle(outline);
                outline.preserveAspect = false;
                outline.color = color;
            }
            outline.enabled = true;
            outline.gameObject.SetActive(true);
        }

        static Rect DrawnSpriteRect(Image img)
        {
            Rect r = img.rectTransform.rect;
            if (img.sprite == null || !img.preserveAspect) return r;
            float sw = img.sprite.rect.width;
            float sh = img.sprite.rect.height;
            if (sw < 1f || sh < 1f || r.width < 1f || r.height < 1f) return r;
            float spriteAspect = sw / sh;
            float rectAspect = r.width / r.height;
            if (rectAspect > spriteAspect)
            {
                float w = r.height * spriteAspect;
                return new Rect(r.x + (r.width - w) * 0.5f, r.y, w, r.height);
            }
            float h = r.width / spriteAspect;
            return new Rect(r.x, r.y + (r.height - h) * 0.5f, r.width, h);
        }

        void HideUnusedSpriteLinkOutlines(HashSet<Image> used)
        {
            var images = GetComponentsInChildren<Image>(true);
            if (images == null) return;
            for (int i = 0; i < images.Length; i++)
            {
                var img = images[i];
                if (img == null || img.transform.name != SpriteLinkOutlineName) continue;
                if (used != null && used.Contains(img)) continue;
                img.enabled = false;
                img.gameObject.SetActive(false);
            }
        }

        int ComputeLinkSourceHash()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + (rivalryCovered ? 1 : 0);
                hash = hash * 31 + (friendCovered ? 1 : 0);
                var sources = CollectVisibleBodyImages();
                for (int i = 0; i < sources.Count; i++)
                {
                    var src = sources[i];
                    hash = hash * 31 + SpriteIdentityHash(src.sprite);
                    Rect r = src.rectTransform.rect;
                    hash = hash * 31 + r.width.GetHashCode();
                    hash = hash * 31 + r.height.GetHashCode();
                }
                return hash;
            }
        }

        // Unity 6.5 marks GetInstanceID obsolete-as-error (CS0619). EntityId is the session identity.
        // The dirty hash mixes both 32-bit halves so a sprite change still invalidates the outline.
        static int SpriteIdentityHash(Sprite sprite)
        {
            if (sprite == null) return 0;
#if UNITY_6000_5_OR_NEWER
            ulong raw = EntityId.ToULong(sprite.GetEntityId());
            unchecked
            {
                return (int)(raw ^ (raw >> 32));
            }
#else
            return sprite.GetInstanceID();
#endif
        }

        static string SpriteIdentityKey(Sprite sprite)
        {
            if (sprite == null) return "0";
#if UNITY_6000_5_OR_NEWER
            return EntityId.ToULong(sprite.GetEntityId()).ToString();
#else
            return sprite.GetInstanceID().ToString();
#endif
        }

        static Sprite GetAlphaOutlineSprite(Sprite src, Color color)
        {
            if (src == null || src.texture == null) return null;
            string key = SpriteIdentityKey(src) + "|" + ColorUtility.ToHtmlStringRGBA(color);
            if (s_alphaOutlines.TryGetValue(key, out Sprite cached) && cached != null)
                return cached;

            Texture2D region = null;
            try
            {
                region = CopySpriteRegion(src);
                if (region == null) return null;
                int w = region.width;
                int h = region.height;
                int radius = AlphaOutlineRadius;
                int pw = w + radius * 2;
                int ph = h + radius * 2;
                Color[] px = region.GetPixels();
                var padded = new Color[pw * ph];
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                        padded[(y + radius) * pw + (x + radius)] = px[y * w + x];
                }

                var outlined = new Color[padded.Length];
                for (int y = 0; y < ph; y++)
                {
                    for (int x = 0; x < pw; x++)
                    {
                        int i = y * pw + x;
                        if (padded[i].a > AlphaOpaque)
                        {
                            outlined[i] = Color.clear;
                            continue;
                        }
                        // tip: clean-orange-highlight — orthogonal neighbors keep a clean stroke;
                        // diagonal-only corners stay softer so the rim is not a chunky neon halo.
                        bool ortho = false;
                        bool diag = false;
                        for (int dy = -radius; dy <= radius; dy++)
                        {
                            int ny = y + dy;
                            if (ny < 0 || ny >= ph) continue;
                            for (int dx = -radius; dx <= radius; dx++)
                            {
                                if (dx == 0 && dy == 0) continue;
                                int nx = x + dx;
                                if (nx < 0 || nx >= pw) continue;
                                if (padded[ny * pw + nx].a <= AlphaOpaque) continue;
                                if (dx == 0 || dy == 0) ortho = true;
                                else diag = true;
                            }
                        }
                        if (!ortho && !diag)
                        {
                            outlined[i] = Color.clear;
                            continue;
                        }
                        Color stroke = color;
                        if (!ortho) stroke.a *= 0.55f;
                        outlined[i] = stroke;
                    }
                }

                var tex = new Texture2D(pw, ph, TextureFormat.RGBA32, false)
                {
                    name = "SpriteLinkOutlineTex",
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    hideFlags = HideFlags.HideAndDontSave
                };
                tex.SetPixels(outlined);
                tex.Apply(false, false);
                float rw = src.rect.width > 0.01f ? src.rect.width : w;
                float rh = src.rect.height > 0.01f ? src.rect.height : h;
                float padX = radius * (rw / Mathf.Max(1, w));
                float padY = radius * (rh / Mathf.Max(1, h));
                Vector2 pivot = new Vector2(
                    (src.pivot.x + padX) / (rw + padX * 2f),
                    (src.pivot.y + padY) / (rh + padY * 2f));
                var sprite = Sprite.Create(
                    tex,
                    new Rect(0f, 0f, pw, ph),
                    pivot,
                    src.pixelsPerUnit > 0.01f ? src.pixelsPerUnit : 100f,
                    0,
                    SpriteMeshType.FullRect);
                sprite.name = "SpriteLinkOutline";
                s_alphaOutlines[key] = sprite;
                return sprite;
            }
            catch
            {
                return null;
            }
            finally
            {
                DestroyTemp(region);
            }
        }

        static void DestroyTemp(UnityEngine.Object obj)
        {
            if (obj == null) return;
            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }

        static Texture2D CopySpriteRegion(Sprite src)
        {
            Texture tex = src.texture;
            if (tex == null) return null;
            Rect tr = src.textureRect;
            int tw = Mathf.Max(1, tex.width);
            int th = Mathf.Max(1, tex.height);
            int w = Mathf.Clamp(Mathf.RoundToInt(tr.width), 1, tw);
            int h = Mathf.Clamp(Mathf.RoundToInt(tr.height), 1, th);
            int x = Mathf.Clamp(Mathf.RoundToInt(tr.x), 0, tw - 1);
            int y = Mathf.Clamp(Mathf.RoundToInt(tr.y), 0, th - 1);
            if (x + w > tw) w = tw - x;
            if (y + h > th) h = th - y;

            RenderTexture rt = RenderTexture.GetTemporary(tw, th, 0, RenderTextureFormat.ARGB32);
            Graphics.Blit(tex, rt);
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = rt;
            var full = new Texture2D(tw, th, TextureFormat.RGBA32, false);
            full.ReadPixels(new Rect(0f, 0f, tw, th), 0, 0);
            full.Apply(false, false);
            RenderTexture.active = prev;
            RenderTexture.ReleaseTemporary(rt);

            Color[] regionPx = full.GetPixels(x, y, w, h);
            DestroyTemp(full);
            var cropped = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };
            cropped.SetPixels(regionPx);
            cropped.Apply(false, false);
            return cropped;
        }
    }

    // ===== DA-59 EMBEDDED ModularSpriteAnimator (Force Sync nuclear — do not remove) =====
    /// <summary>
    /// Master Spec Phase 4 — synchronized modular clip playback + procedural fallbacks.
    /// Attach to <see cref="PaperDollSeatView"/> (UI Images) and <see cref="UnitVisualActor"/> (SpriteRenderer).
    /// </summary>
    [DisallowMultipleComponent]
    public class ModularSpriteAnimator : MonoBehaviour
    {
        public enum AnimState { Idle, Attack, Hit, Death }

        static readonly Color UnscoutedTint = new Color(0xA8 / 255f, 0xB0 / 255f, 0xC0 / 255f, 1f);

        Image bodyImg, outfitImg, headImg, propImg;
        SpriteRenderer bodySr, outfitSr, headSr, propSr;
        ModularSpriteLibrary library;
        RecruitInstance boundRecruit;
        bool uiMode;

        AnimState state = AnimState.Idle;
        float stateTime;
        float startOffset;
        Vector3 baseScale = Vector3.one;
        Vector3 baseLocalPos;
        bool baseCaptured;
        Color[] layerBaseColors = new Color[4];
        bool playingReveal;
        Coroutine proceduralRoutine;

        SpriteAnimClip poseClip;
        bool poseMulti;
        /// <summary>When true, never overwrite body Image from library clips (StageLayout assign-only).</summary>
        bool lockBodySprite;
        // tip: architect-sprite-combat-anims — per-sprite Attack/Defend from Tab 6 bindings.
        SpriteAnimClip boundAttackClip;
        SpriteAnimClip boundDefendClip;
        SpriteAnimClip boundIdleClip;
        Sprite homeBodySprite;

        public static ModularSpriteAnimator EnsureOn(GameObject go)
        {
            if (go == null) return null;
            var a = go.GetComponent<ModularSpriteAnimator>();
            if (a == null) a = go.AddComponent<ModularSpriteAnimator>();
            return a;
        }

        public void LockBodySprite(bool locked) => lockBodySprite = locked;

        /// <summary>
        /// Battle spawn / next wave: drop Tab 7 lock, restore idle pose, keep facing scale.
        /// tip: battle-moves-after-wave1
        /// </summary>
        public void ResetBattlePlayback()
        {
            lockBodySprite = false;
            playingReveal = false;
            if (proceduralRoutine != null)
            {
                StopCoroutine(proceduralRoutine);
                proceduralRoutine = null;
            }
            state = AnimState.Idle;
            stateTime = 0f;
            if (homeBodySprite != null && !poseMulti)
                SetLayerSprite(0, homeBodySprite);
            if (baseCaptured)
            {
                transform.localScale = baseScale;
                transform.localPosition = baseLocalPos;
                transform.localRotation = Quaternion.identity;
            }
            enabled = true;
        }

        /// <summary>Pew assign-only: breath bob OK, no library clip frames on body.</summary>
        public void ConfigureAssignedOnlyPaperDoll(PaperDollSeatView seat, RecruitInstance recruit)
        {
            if (seat == null) return;
            uiMode = true;
            boundRecruit = recruit;
            library = null;
            lockBodySprite = true;
            bodyImg = seat.bodyLayer;
            outfitImg = null;
            headImg = null;
            propImg = null;
            if (seat.outfitLayer != null) { seat.outfitLayer.sprite = null; seat.outfitLayer.enabled = false; }
            if (seat.headLayer != null) { seat.headLayer.sprite = null; seat.headLayer.enabled = false; }
            if (seat.propLayer != null) { seat.propLayer.sprite = null; seat.propLayer.enabled = false; }
            poseClip = null;
            poseMulti = false;
            CaptureBase();
            startOffset = UnityEngine.Random.Range(0f, 1.5f);
            state = AnimState.Idle;
            stateTime = 0f;
            enabled = true;
        }

        public void ConfigurePaperDoll(PaperDollSeatView seat, RecruitInstance recruit)
        {
            if (seat == null) return;
            uiMode = true;
            boundRecruit = recruit;
            lockBodySprite = false;
            library = TownsfolkVisualApplier.Library ?? ModularSpriteLibrary.Load();
            bodyImg = seat.bodyLayer;
            // Single-sprite runtime — never drive Outfit/Head/Prop layers.
            outfitImg = null;
            headImg = null;
            propImg = null;
            if (seat.outfitLayer != null) { seat.outfitLayer.sprite = null; seat.outfitLayer.enabled = false; }
            if (seat.headLayer != null) { seat.headLayer.sprite = null; seat.headLayer.enabled = false; }
            if (seat.propLayer != null) { seat.propLayer.sprite = null; seat.propLayer.enabled = false; }
            CaptureBase();
            ResolveClips();
            startOffset = UnityEngine.Random.Range(0f, 1.5f);
            state = AnimState.Idle;
            stateTime = 0f;
            ApplyUnscoutedTint(immediate: true);
            enabled = true;
        }

        public void ConfigureBattleActor(UnitVisualActor actor)
        {
            if (actor == null) return;
            ResetBattlePlayback();
            uiMode = false;
            boundRecruit = null;
            // tip: tab6-battle-token-lock — NEVER load ModularSpriteLibrary for battle tokens.
            // Library Idle/Pose multi-frame clips overwrote Tab 6 class slots every tick
            // (looked like church/spliced character cycling after ResolveBattleSprite was static).
            // Attack/Defend still bind from exact-sprite Tab 6 combat anims only.
            library = null;
            bodySr = actor.spriteRenderer;
            // Single-sprite battle — ignore Outfit/Head/Prop children.
            outfitSr = null;
            headSr = null;
            propSr = null;
            homeBodySprite = bodySr != null ? bodySr.sprite : null;
            // tip: architect-sprite-combat-anims — resolve exact-sprite Attack/Defend after artwork assigned.
            TryBindCombatAnimsFromSprite(homeBodySprite);
            // tip: tab6-battle-token-lock — Tab 6 static class sprites stay on body; SoftPromote Persist untouched.
            // tip: stable-tab6-battle-sprites — Tab 6 static class sprites companion; SoftPromote Persist untouched.
            // tip: battle-class-sprite-slots — companion tip bump; SoftPromote Persist untouched.
            // tip: fix-manual-facing-buttons — capture after UnitVisualActor.ApplyFacingScale
            // tip: fix-separate-good-evil-facing — capture after UnitVisualActor.ApplyFacingScale
            // so breath bob / death lerp keep independent facing (good +x east / evil −x west).
            CaptureBase();
            // Idle multi-frame ONLY from exact-sprite Tab 6 binding — never ModularSpriteLibrary.
            poseClip = boundIdleClip != null && boundIdleClip.FrameCount > 1 ? boundIdleClip : null;
            poseMulti = poseClip != null;
            startOffset = UnityEngine.Random.Range(0f, 1.5f);
            state = AnimState.Idle;
            stateTime = 0f;
            // Re-assert Tab 6 designated artwork (library cycle path removed).
            if (homeBodySprite != null)
                SetLayerSprite(0, homeBodySprite);
            enabled = true;
        }

        /// <summary>
        /// Attach Architect Tab 6 Attack/Defend flipbooks for this exact battle sprite.
        /// tip: architect-sprite-combat-anims
        /// </summary>
        public void BindSpriteCombatAnims(SpriteCombatAnimBinding binding)
        {
            boundAttackClip = null;
            boundDefendClip = null;
            boundIdleClip = null;
            if (binding == null) return;
            binding.EnsureLists();
            if (binding.HasAttack) boundAttackClip = binding.attackClip;
            if (binding.HasDefend) boundDefendClip = binding.defendClip;
            if (binding.anchorSprite != null)
                homeBodySprite = binding.anchorSprite;
        }

        public void TryBindCombatAnimsFromSprite(Sprite sp)
        {
            boundAttackClip = null;
            boundDefendClip = null;
            boundIdleClip = null;
            if (sp != null) homeBodySprite = sp;
            if (sp == null) return;
            try
            {
                var binding = BattleGoodEvilSpritePoolApplier.FindCombatAnimBinding(sp);
                BindSpriteCombatAnims(binding);
            }
            catch { /* soft-fail → library / procedural */ }
        }

        /// <summary>Re-read localScale after UnitVisualActor re-asserts facing (art-left rule).</summary>
        public void RecaptureBaseScale()
        {
            CaptureBase();
        }

        public void Play(AnimState next)
        {
            if (next == state && next == AnimState.Idle) return;
            state = next;
            stateTime = 0f;
            if (proceduralRoutine != null)
            {
                StopCoroutine(proceduralRoutine);
                proceduralRoutine = null;
            }
            // tip: architect-sprite-combat-anims — restore idle/body sprite when Attack/Defend ends.
            if (next == AnimState.Idle && homeBodySprite != null && !poseMulti)
                SetLayerSprite(0, homeBodySprite);
            if (!HasMultiFrameFor(next))
                proceduralRoutine = StartCoroutine(ProceduralRoutine(next));
        }

        /// <summary>
        /// Hire reveal VFX only (tint → white, 1.08× pop, gold coin burst).
        /// tip: warband-intel-thief — must NOT free-unlock Scout / intel tiers (hire ≠ Scout 10g).
        /// </summary>
        public void PlayRecruitReveal()
        {
            if (!isActiveAndEnabled) return;
            // tip: warband-intel-thief — hire reveal does NOT free-unlock Scout / intel (gates match church).
            if (proceduralRoutine != null) StopCoroutine(proceduralRoutine);
            proceduralRoutine = StartCoroutine(RecruitRevealRoutine());
        }

        void Update()
        {
            if (!baseCaptured) CaptureBase();
            if (playingReveal) return;
            stateTime += Time.unscaledDeltaTime;
            if (state == AnimState.Idle)
                TickIdle(stateTime + startOffset);
            else if (HasMultiFrameFor(state))
                TickClipState(state, stateTime);
        }

        void TickIdle(float t)
        {
            if (poseMulti)
            {
                // Single Sprite category clip on body only.
                ApplyClipFrame(poseClip, poseMulti, 0, t);
            }
            else
            {
                // Procedural breath bob 1.0 ↔ 1.03
                float bob = 1f + 0.03f * Mathf.Sin(t * 2.2f);
                transform.localScale = new Vector3(baseScale.x, baseScale.y * bob, baseScale.z);
            }
        }

        void TickClipState(AnimState s, float t)
        {
            string name = ClipName(s);
            var p = FindSpriteClip(name) ?? poseClip;
            // tip: architect-sprite-combat-anims — allow 1-frame Attack/Defend holds.
            ApplyClipFrame(p, p != null && p.FrameCount > 0, 0, t);
            float dur = EstimateClipDuration(p);
            if (!IsLooping(s) && t >= dur)
                Play(AnimState.Idle);
        }

        IEnumerator ProceduralRoutine(AnimState s)
        {
            switch (s)
            {
                case AnimState.Attack:
                {
                    // Lunge toward opponent: good (+scale.x east) → +X; evil (−scale.x) → −X.
                    // tip: fix-separate-good-evil-facing
                    float facing = Mathf.Sign(baseScale.x);
                    if (Mathf.Approximately(facing, 0f)) facing = 1f;
                    float lunged = uiMode ? 18f : 0.35f;
                    Vector3 peak = baseLocalPos + new Vector3(facing * lunged, 0f, 0f);
                    float t = 0f;
                    while (t < 0.1f)
                    {
                        transform.localPosition = Vector3.Lerp(baseLocalPos, peak, t / 0.1f);
                        t += Time.deltaTime;
                        yield return null;
                    }
                    t = 0f;
                    while (t < 0.12f)
                    {
                        transform.localPosition = Vector3.Lerp(peak, baseLocalPos, t / 0.12f);
                        t += Time.deltaTime;
                        yield return null;
                    }
                    transform.localPosition = baseLocalPos;
                    Play(AnimState.Idle);
                    break;
                }
                case AnimState.Hit:
                {
                    FlashLayers(Color.white);
                    float facingHit = Mathf.Sign(baseScale.x);
                    if (Mathf.Approximately(facingHit, 0f)) facingHit = 1f;
                    Vector3 knock = baseLocalPos + new Vector3(facingHit * (uiMode ? -10f : -0.2f), 0f, 0f);
                    transform.localPosition = knock;
                    yield return new WaitForSeconds(0.07f);
                    RestoreLayerColors();
                    float t = 0f;
                    while (t < 0.12f)
                    {
                        transform.localPosition = Vector3.Lerp(knock, baseLocalPos, t / 0.12f);
                        t += Time.deltaTime;
                        yield return null;
                    }
                    transform.localPosition = baseLocalPos;
                    Play(AnimState.Idle);
                    break;
                }
                case AnimState.Death:
                {
                    SpawnBurst(new Color(0.7f, 0.75f, 0.85f, 1f), 10);
                    float t = 0f;
                    Quaternion start = transform.localRotation;
                    Quaternion tilt = Quaternion.Euler(0f, 0f, uiMode ? -28f : -40f);
                    while (t < 0.35f)
                    {
                        float u = t / 0.35f;
                        transform.localRotation = Quaternion.Slerp(start, tilt, u);
                        SetLayersAlpha(1f - u);
                        transform.localScale = Vector3.Lerp(baseScale, baseScale * 0.85f, u);
                        t += Time.deltaTime;
                        yield return null;
                    }
                    SetLayersAlpha(0f);
                    break;
                }
                default:
                    Play(AnimState.Idle);
                    break;
            }
            proceduralRoutine = null;
        }

        IEnumerator RecruitRevealRoutine()
        {
            playingReveal = true;
            SpawnGoldCoinBurst();
            float t = 0f;
            Color from = UnscoutedTint;
            Color to = Color.white;
            Vector3 pop = baseScale * 1.08f;
            while (t < 0.28f)
            {
                float u = t / 0.28f;
                MultiplyLayerTints(Color.Lerp(from, to, u));
                transform.localScale = Vector3.Lerp(baseScale, pop, Mathf.Sin(u * Mathf.PI));
                t += Time.unscaledDeltaTime;
                yield return null;
            }
            MultiplyLayerTints(Color.white);
            transform.localScale = baseScale;
            playingReveal = false;
            proceduralRoutine = null;
            Play(AnimState.Idle);
        }

        void ResolveClips()
        {
            // tip: architect-sprite-combat-anims — prefer per-sprite idle when bound; else library.
            // tip: tab6-battle-token-lock — battle actors set library=null; pews may still use library Idle.
            poseClip = boundIdleClip != null && boundIdleClip.FrameCount > 0
                ? boundIdleClip
                : FindSpriteClip(SpriteAnimClip.Idle);
            poseMulti = poseClip != null && poseClip.FrameCount > 1;
        }

        SpriteAnimClip FindSpriteClip(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return null;
            // tip: architect-sprite-combat-anims — exact-sprite overrides beat global library clips.
            if (string.Equals(clipName, SpriteAnimClip.Attack, StringComparison.OrdinalIgnoreCase)
                && boundAttackClip != null && boundAttackClip.FrameCount > 0)
                return boundAttackClip;
            if ((string.Equals(clipName, SpriteAnimClip.Hit, StringComparison.OrdinalIgnoreCase)
                 || string.Equals(clipName, SpriteAnimClip.Defend, StringComparison.OrdinalIgnoreCase))
                && boundDefendClip != null && boundDefendClip.FrameCount > 0)
                return boundDefendClip;
            if (string.Equals(clipName, SpriteAnimClip.Idle, StringComparison.OrdinalIgnoreCase)
                && boundIdleClip != null && boundIdleClip.FrameCount > 0)
                return boundIdleClip;
            if (library == null) return null;
            var fromLib = library.FindAnimClip("Sprite", clipName)
                          ?? library.FindAnimClip("Pose", clipName);
            // Defend bindings also answer Hit lookups when library only has Hit.
            if (fromLib == null
                && string.Equals(clipName, SpriteAnimClip.Hit, StringComparison.OrdinalIgnoreCase))
            {
                fromLib = library.FindAnimClip("Sprite", SpriteAnimClip.Defend)
                          ?? library.FindAnimClip("Pose", SpriteAnimClip.Defend);
            }
            return fromLib;
        }

        bool HasMultiFrameFor(AnimState s)
        {
            var p = FindSpriteClip(ClipName(s));
            // Single-frame Attack/Defend still counts — procedural lunge only when unbound.
            if (s == AnimState.Attack || s == AnimState.Hit)
                return p != null && p.FrameCount > 0;
            return p != null && p.FrameCount > 1;
        }

        static string ClipName(AnimState s) => s switch
        {
            AnimState.Attack => SpriteAnimClip.Attack,
            AnimState.Hit => SpriteAnimClip.Hit,
            AnimState.Death => SpriteAnimClip.Death,
            _ => SpriteAnimClip.Idle
        };

        static bool IsLooping(AnimState s) => s == AnimState.Idle;

        static float EstimateClipDuration(params SpriteAnimClip[] clips)
        {
            float best = 0.25f;
            foreach (var c in clips)
            {
                if (c == null || c.FrameCount <= 0) continue;
                float d = c.FrameCount / Mathf.Max(0.1f, c.framesPerSecond);
                if (d > best) best = d;
            }
            return best;
        }

        void ApplyClipFrame(SpriteAnimClip clip, bool multi, int layer, float t)
        {
            if (!multi || clip == null || clip.FrameCount == 0) return;
            int frame = Mathf.FloorToInt(t * Mathf.Max(0.1f, clip.framesPerSecond));
            if (clip.loop) frame %= clip.FrameCount;
            else frame = Mathf.Min(frame, clip.FrameCount - 1);
            Sprite sp = clip.FrameAt(frame);
            SetLayerSprite(layer, sp);
        }

        void SetLayerSprite(int layer, Sprite sp)
        {
            if (sp == null) return;
            // StageLayout assign-only pews: never re-paint body from library clips.
            if (lockBodySprite && layer == 0) return;
            if (uiMode)
            {
                Image img = LayerImage(layer);
                if (img != null) { img.sprite = sp; img.enabled = true; }
            }
            else
            {
                SpriteRenderer sr = LayerSr(layer);
                if (sr != null) { sr.sprite = sp; sr.enabled = true; }
            }
        }

        Image LayerImage(int i) => i switch { 0 => bodyImg, 1 => outfitImg, 2 => headImg, 3 => propImg, _ => null };
        SpriteRenderer LayerSr(int i) => i switch { 0 => bodySr, 1 => outfitSr, 2 => headSr, 3 => propSr, _ => null };

        void CaptureBase()
        {
            baseScale = transform.localScale;
            if (baseScale == Vector3.zero) baseScale = Vector3.one;
            baseLocalPos = transform.localPosition;
            for (int i = 0; i < 4; i++)
                layerBaseColors[i] = ReadLayerColor(i);
            baseCaptured = true;
        }

        Color ReadLayerColor(int i)
        {
            if (uiMode)
            {
                var img = LayerImage(i);
                return img != null ? img.color : Color.white;
            }
            var sr = LayerSr(i);
            return sr != null ? sr.color : Color.white;
        }

        void WriteLayerColor(int i, Color c)
        {
            if (uiMode)
            {
                var img = LayerImage(i);
                if (img != null) img.color = c;
            }
            else
            {
                var sr = LayerSr(i);
                if (sr != null) sr.color = c;
            }
        }

        void ApplyUnscoutedTint(bool immediate)
        {
            bool scouted = boundRecruit == null
                           || boundRecruit.isScouted
                           || boundRecruit.intelTierUnlocked >= 1;
            Color tint = scouted ? Color.white : UnscoutedTint;
            if (immediate) MultiplyLayerTints(tint);
        }

        void MultiplyLayerTints(Color tint)
        {
            for (int i = 0; i < 4; i++)
            {
                Color baseC = layerBaseColors[i];
                if (baseC.a <= 0.01f && uiMode)
                {
                    // Keep disabled layers untouched.
                    var img = LayerImage(i);
                    if (img == null || !img.enabled) continue;
                }
                Color c = baseC;
                c.r = baseC.r * tint.r;
                c.g = baseC.g * tint.g;
                c.b = baseC.b * tint.b;
                WriteLayerColor(i, c);
            }
        }

        void FlashLayers(Color flash)
        {
            for (int i = 0; i < 4; i++) WriteLayerColor(i, flash);
        }

        void RestoreLayerColors()
        {
            for (int i = 0; i < 4; i++) WriteLayerColor(i, layerBaseColors[i]);
            ApplyUnscoutedTint(immediate: true);
        }

        void SetLayersAlpha(float a)
        {
            for (int i = 0; i < 4; i++)
            {
                Color c = ReadLayerColor(i);
                c.a = a * layerBaseColors[i].a;
                WriteLayerColor(i, c);
            }
        }

        void SpawnGoldCoinBurst()
        {
            SpawnBurst(new Color(1f, 0.84f, 0.2f, 1f), 14);
        }

        void SpawnBurst(Color color, int count)
        {
            var root = new GameObject("DK_FX_Burst");
            root.transform.SetParent(transform.parent != null ? transform.parent : transform, false);
            if (uiMode)
            {
                var rt = root.AddComponent<RectTransform>();
                var selfRt = transform as RectTransform;
                if (selfRt != null)
                {
                    rt.anchorMin = selfRt.anchorMin;
                    rt.anchorMax = selfRt.anchorMax;
                    rt.pivot = selfRt.pivot;
                    rt.anchoredPosition = selfRt.anchoredPosition;
                    rt.sizeDelta = selfRt.sizeDelta;
                }
            }
            else
            {
                root.transform.position = transform.position;
            }

            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("p", typeof(RectTransform));
                go.transform.SetParent(root.transform, false);
                if (uiMode)
                {
                    var img = go.AddComponent<Image>();
                    img.color = color;
                    img.raycastTarget = false;
                    var rt = go.GetComponent<RectTransform>();
                    rt.sizeDelta = new Vector2(6f, 6f);
                    rt.anchoredPosition = Vector2.zero;
                    StartCoroutine(BurstParticleUI(rt, UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(24f, 70f)));
                }
                else
                {
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.color = color;
                    sr.sprite = SoftQuad();
                    sr.sortingOrder = 200;
                    go.transform.localScale = Vector3.one * 0.12f;
                    StartCoroutine(BurstParticleWorld(go.transform, UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(0.4f, 1.2f)));
                }
            }
            Destroy(root, 0.85f);
        }

        IEnumerator BurstParticleUI(RectTransform rt, Vector2 vel)
        {
            float t = 0f;
            var img = rt.GetComponent<Image>();
            while (t < 0.55f && rt != null)
            {
                rt.anchoredPosition += vel * Time.unscaledDeltaTime;
                vel *= 0.92f;
                if (img != null)
                {
                    var c = img.color;
                    c.a = 1f - t / 0.55f;
                    img.color = c;
                }
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        IEnumerator BurstParticleWorld(Transform tr, Vector2 vel)
        {
            float t = 0f;
            var sr = tr.GetComponent<SpriteRenderer>();
            Vector3 v = new Vector3(vel.x, vel.y, 0f);
            while (t < 0.55f && tr != null)
            {
                tr.position += v * Time.deltaTime;
                v *= 0.92f;
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = 1f - t / 0.55f;
                    sr.color = c;
                }
                t += Time.deltaTime;
                yield return null;
            }
        }

        static Sprite s_quad;
        static Sprite SoftQuad()
        {
            if (s_quad != null) return s_quad;
            var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            var pixels = new Color[64];
            for (int i = 0; i < 64; i++) pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            s_quad = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
            return s_quad;
        }
    }

}

#if UNITY_EDITOR
/// <summary>
/// tip: force-church-enter-hardwrite — TipEscape TipLadder / Quiet Remap sync companion; SoftPromote Persist untouched.
        /// tip: force-sync-tip-latch — TipLadder companion; SoftPromote Persist untouched.
/// tip: fix-church-enter-remap-reload — domain-reload Quiet Remap companion; SoftPromote Persist untouched.
/// tip: fix-church-stagelayout-remap — Quiet Remap WaitGate companion; SoftPromote Persist untouched.
/// tip: force-ensure-waitgate-quiet — PaperDoll TipEscape OnLoad DISABLED (ForceOverwrite FIRST on Sync).
/// Prior OnLoad delayCall EscapeNow / raw@main WriteAllText + Refresh caused compile thrash
/// after #94 emptied Editor TipEscape OnLoad. SoftPromote Persist untouched. Menu Force Sync only.
/// </summary>
static class DemonKnightPaperDollTipEscapeHook
{
    [UnityEditor.InitializeOnLoadMethod]
    static void Hook()
    {
        // Intentionally empty — tip fix-enter-church-full-hosts.
        // Keep method + attribute so stale compiled hosts still bind; body must never write .cs/.meta/.asset.
        // NEVER EscapeNow / DownloadString / WriteAllText / AssetDatabase.Refresh from OnLoad / delayCall.
        UnityEngine.Debug.Log(
            "[DemonKnight] PaperDoll TipEscape OnLoad DISABLED (tip fix-enter-church-full-hosts). "
            + "Use Force Sync / Tip Escape / Diagnose only.");
    }
}
#endif
