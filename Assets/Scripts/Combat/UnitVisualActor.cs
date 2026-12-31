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
// tip: draft-cap-hire — pews stay accessible; warband hire cap starts at 10; SoftPromote Persist untouched.
// tip: draft-cap-seat — PaperDollSeatView declares boundRecruit for lock chrome; Bound stays; SoftPromote Persist untouched.
// tip: draft-cap-land — Force Sync HardRestores GameLoop draft-cap fields with callers; PaperDoll lock uses boundRecruit; SoftPromote Persist untouched.
// tip: draft-cap-rewards — draft cap 10/48, Units n/cap HUD, post-wave victory rewards; SoftPromote Persist untouched.
// tip: victory-four-panels — gold ledger is a fourth scroll panel beside TOP UNITS / Deaths / Survivors; SoftPromote Persist untouched.
// tip: hearts-inline-lists — victory ♥ in each name row (one UnitRosterList); SoftPromote Persist untouched.
// tip: battle-alt-turns — living good and evil alternate one unit at a time; SoftPromote Persist untouched.
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: tab7-battle-custom-frames — PlayAttackLunge needs Tab 7 custom frames on Basic Attack 1 or Action 1; SoftPromote Persist untouched.
// tip: tab7-action1-battle — PlayAttackLunge resolves Action 1 aliases; Tab 7 beats Tab 6; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: tab7-play-basic-attack — PlayAttackLunge plays Tab 7 basic_attack_1 and warns on empty fallback; SoftPromote Persist untouched.
// tip: rivalry-highlight — battle actor companion; SoftPromote Persist untouched.
// tip: battle-attack-leap — attacker leaps toward the directed unit while the attack clip plays, then returns; SoftPromote Persist untouched.
// tip: battle-dice-turns — PlayHealBeat / PlayMissBeat for sequential dice faces; SoftPromote Persist untouched.
// tip: row-attack-defense — PlayDefendStance uses Tab 7 defend for FRONT-row guard; SoftPromote Persist untouched.
// tip: tab7-vfxduration-cs1061 — CombatTimelineKeyframe.vfxDuration; SoftPromote Persist untouched.
// tip: architect-tab7-combat-timeline — PlayAttackLunge/HitFlash consume Tab 7 timelines; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil → battle tokens via profile+prefs; SoftPromote Persist untouched.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — Sync ACCEPT SyncFacingFromProfile/FlipGoodFacing/FlipEvilFacing/isGoodSide; SoftPromote Persist untouched.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArthurianAutobattler
{
    /// <summary>
    /// World-space battle token: colored block (fallback art) + HP bar + name.
    /// Builds missing UI at runtime so a stale prefab still shows health.
    /// </summary>
    public class UnitVisualActor : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer;
        public SpriteRenderer blockRenderer;
        public Slider healthBar;
        public TextMeshProUGUI nameLabel;
        public TextMeshProUGUI hpLabel;
        public CombatUnit boundUnit;

        private Vector3 homePosition;
        private Image healthFill;
        private bool deathAnimPlayed;
        /// <summary>
        /// Independent good-side facing sign. Art authored facing RIGHT (east) → +1 = face east.
        /// Designer Flip Good toggles this without touching <see cref="EvilFacingScaleX"/>.
        // tip: stable-tab6-battle-sprites — static Tab 6 class sprite per unit token; SoftPromote Persist untouched.
        // tip: battle-class-sprite-slots — battle class sprites via Tab 6; SoftPromote Persist untouched.
        /// tip: fix-manual-facing-buttons
        /// </summary>
        public static float GoodFacingScaleX = 1f;
        /// <summary>
        /// Independent evil-side facing sign. Art authored facing RIGHT → −1 mirrors to face west.
        /// Designer Flip Evil toggles this without touching <see cref="GoodFacingScaleX"/>.
        /// tip: fix-manual-facing-buttons
        /// </summary>
        public static float EvilFacingScaleX = -1f;
        /// <summary>
        /// Per-actor facing sign from independent good/evil statics (+east / −west).
        /// tip: fix-manual-facing-buttons — not a shared flipX polarity.
        /// </summary>
        float facingScaleXSign = 1f;
        float visualScaleAbs = 1f;
        bool goodSide = true;

        public bool IsGoodSide => goodSide;
        public static bool GoodFacesEast => GoodFacingScaleX >= 0f;
        public static bool EvilFacesEast => EvilFacingScaleX >= 0f;

        /// <param name="isGoodSide">
        /// true = good (left field) → <see cref="GoodFacingScaleX"/>;
        /// false = evil (right field) → <see cref="EvilFacingScaleX"/>.
        /// Sides are independent — flipping good never flips evil.
        /// tip: fix-manual-facing-buttons
        /// </param>
        /// <summary>
        /// Move this token onto its formation slot after the fight video is fitted.
        /// A leap in progress keeps its offset and returns to the new home.
        /// tip: fight-layout-on-video
        /// </summary>
        public void PlaceAtFormationSlot(Vector3 world)
        {
            if (!IsFiniteWorld(world))
                world = homePosition;
            if (!IsFiniteWorld(world))
                world = Vector3.zero;
            Vector3 delta = world - homePosition;
            homePosition = world;
            if (attackLeapRoutine == null)
                transform.position = world;
            else
                transform.position += delta;
            if (!IsFiniteWorld(transform.position))
                transform.position = homePosition;
        }

        /// <summary>
        /// Resize this token to the fitted churchyard plane. Facing sign stays.
        /// tip: battle-unit-scale
        /// </summary>
        public void SetBattleVisualScale(float visualScale)
        {
            visualScaleAbs = SanitizeVisualScale(visualScale);
            ApplyFacingScale();
            PlaceHpChromeAboveHead();
            SetNameVisible(false);
            var anim = GetComponent<ModularSpriteAnimator>();
            anim?.RecaptureBaseScale();
        }

        public void Initialize(CombatUnit unit, Sprite artwork, Vector3 spawnPos, bool isGoodSide, float visualScale = 1f)
        {
            // tip: battle-moves-after-wave1 — each wave spawn starts from a clean pose.
            ResetBattlePoseState();
            boundUnit = unit;
            if (!IsFiniteWorld(spawnPos))
                spawnPos = Vector3.zero;
            homePosition = spawnPos;
            transform.position = spawnPos;
            // tip: fix-manual-facing-buttons — battle sprites authored facing RIGHT (east).
            // Independent statics: automatic good/evil facing from profile; SoftPromote Persist untouched.
            // tip: battle-flip-removal — no player Flip Good / Flip Evil HUD; Initialize still uses isGoodSide.
            // Do NOT use SpriteRenderer.flipX — scale.x is the reliable SoftQuad signal.
            goodSide = isGoodSide;
            facingScaleXSign = isGoodSide ? GoodFacingScaleX : EvilFacingScaleX;
            visualScaleAbs = SanitizeVisualScale(visualScale);
            ApplyFacingScale();

            EnsureVisualChrome(unit, flipX: false);

            if (spriteRenderer != null)
            {
                spriteRenderer.sprite = artwork;
                spriteRenderer.flipX = false;
                spriteRenderer.enabled = artwork != null;
            }

            if (blockRenderer != null)
            {
                // Solid color block when no portrait sprite (heroes/demons/bosses still readable).
                blockRenderer.enabled = artwork == null;
                blockRenderer.color = ColorForUnit(unit);
                blockRenderer.flipX = false;
            }

            ApplyYSorting();
            PlaceHpChromeAboveHead();
            EnsureBattleHoverCollider();
            SetNameVisible(false);

            if (healthBar != null && unit != null)
            {
                healthBar.minValue = 0;
                healthBar.maxValue = Mathf.Max(1, unit.maxHealth);
                healthBar.value = Mathf.Max(0, unit.currentHealth);
            }

            RefreshHpText();
            if (nameLabel != null && unit != null)
            {
                string nm = string.IsNullOrEmpty(unit.unitName) ? unit.unitType.ToString() : unit.unitName;
                if (unit.hasSponsorsEdge) nm += " ★";
                nameLabel.text = nm;
                nameLabel.color = unit.hasSponsorsEdge
                    ? new Color(1f, 0.84f, 0.25f)
                    : new Color(0.95f, 0.9f, 0.8f);
                SetNameVisible(false);
            }

            // Phase 4 — battle token Idle/Attack/Hit/Death juice.
            // tip: tab6-battle-token-lock — ConfigureBattleActor locks Tab 6 artwork (no ModularSpriteLibrary Idle cycle).
            // tip: architect-sprite-combat-anims — Attack/Defend bind inside ConfigureBattleActor from artwork.
            var anim = ModularSpriteAnimator.EnsureOn(gameObject);
            anim?.ConfigureBattleActor(this);
            // Re-assert facing after animator CaptureBase so breath bob keeps sign(scale.x).
            ApplyFacingScale();
            PlaceHpChromeAboveHead();
            SetNameVisible(false);
            anim?.RecaptureBaseScale();
        }

        /// <summary>
        /// Apply independent per-side facing. Good uses <see cref="GoodFacingScaleX"/>;
        /// evil uses <see cref="EvilFacingScaleX"/>. Art faces RIGHT by default.
        /// tip: fix-manual-facing-buttons
        /// </summary>
        public void ApplyFacingScale()
        {
            float sign = facingScaleXSign >= 0f ? 1f : -1f;
            visualScaleAbs = SanitizeVisualScale(visualScaleAbs);
            float sx = sign * visualScaleAbs;
            transform.localScale = new Vector3(sx, visualScaleAbs, 1f);
            UnflipHpChrome();
        }

        static float SanitizeVisualScale(float visualScale)
        {
            float abs = Mathf.Abs(visualScale);
            if (float.IsNaN(abs) || float.IsInfinity(abs) || abs < 0.005f)
                return 0.005f;
            // Huge native Tab 6 sprites normalize below the old 0.1 floor.
            return Mathf.Min(abs, 32f);
        }

        static bool IsFiniteWorld(Vector3 v)
        {
            return !(float.IsNaN(v.x) || float.IsNaN(v.y) || float.IsNaN(v.z)
                || float.IsInfinity(v.x) || float.IsInfinity(v.y) || float.IsInfinity(v.z))
                && Mathf.Abs(v.x) <= 2000f && Mathf.Abs(v.y) <= 2000f && Mathf.Abs(v.z) <= 2000f;
        }

        /// <summary>
        /// Keep HP / name chrome readable when parent scale.x is negative (west mirror).
        /// tip: fix-manual-facing-buttons
        /// </summary>
        void UnflipHpChrome()
        {
            var canvasTf = transform.Find("HPCanvas");
            if (canvasTf == null) return;
            float parentSign = Mathf.Sign(transform.localScale.x);
            if (Mathf.Approximately(parentSign, 0f) || float.IsNaN(parentSign)) parentSign = 1f;
            float parentAbs = Mathf.Abs(transform.localScale.y);
            if (float.IsNaN(parentAbs) || float.IsInfinity(parentAbs) || parentAbs < 0.005f)
                parentAbs = 0.005f;
            // tip: battle-churchyard-scale — chrome world size follows the displayed sprite,
            // not the native texture PPU. Bars stay small above the head.
            float displayedH = ResolveDisplayedSpriteHeight(parentAbs);
            float worldAbs = 0.012f * Mathf.Clamp(displayedH, 0.35f, 3.2f);
            float abs = worldAbs / parentAbs;
            if (float.IsNaN(abs) || float.IsInfinity(abs) || abs < 0.0005f) abs = 0.012f;
            abs = Mathf.Min(abs, 4f);
            // world.x = parent.x * local.x → keep world.x positive for UI.
            canvasTf.localScale = new Vector3(parentSign * abs, abs, abs);
        }

        float ResolveDisplayedSpriteHeight(float parentAbs)
        {
            float nativeH = 1f;
            if (spriteRenderer != null && spriteRenderer.sprite != null && spriteRenderer.enabled)
            {
                float h = spriteRenderer.sprite.bounds.size.y;
                if (!(float.IsNaN(h) || float.IsInfinity(h)) && h > 0.0001f) nativeH = h;
            }
            else if (blockRenderer != null && blockRenderer.enabled)
            {
                nativeH = 1.1f;
            }
            float displayed = nativeH * parentAbs;
            if (float.IsNaN(displayed) || float.IsInfinity(displayed) || displayed < 0.05f)
                return 0.75f;
            return displayed;
        }

        public bool FacesLeft => facingScaleXSign < 0f;

        /// <summary>
        /// Load designer facing from Stage Layout (defaults: good east, evil west).
        /// tip: fix-battle-facing-apply — profile SO first; EditorPrefs/PlayerPrefs belt when stand-in/Missing Script.
        /// tip: fix-manual-facing-buttons
        /// </summary>
        public static void SyncFacingFromProfile(StageLayoutProfile profile = null)
        {
            bool fromProfile = false;
            try
            {
                profile ??= StageLayoutProfile.Load();
                if (profile != null && !profile.isRuntimeStandIn)
                {
                    profile.EnsureBattleFacingPrefs();
                    GoodFacingScaleX = profile.battleGoodFaceEast ? 1f : -1f;
                    EvilFacingScaleX = profile.battleEvilFaceEast ? 1f : -1f;
                    fromProfile = true;
                    WriteFacingPrefsBelt();
                }
            }
            catch { /* soft-fail stand-in / Missing Script */ }

            if (!fromProfile)
                ReadFacingPrefsBelt();
        }

        /// <summary>Flip good only. tip: fix-manual-facing-buttons</summary>
        public static void FlipGoodFacing()
        {
            GoodFacingScaleX = GoodFacingScaleX >= 0f ? -1f : 1f;
            PersistFacingToProfile();
            ApplyFacingToAllLiveActors();
        }

        /// <summary>Flip evil only. tip: fix-manual-facing-buttons</summary>
        public static void FlipEvilFacing()
        {
            EvilFacingScaleX = EvilFacingScaleX >= 0f ? -1f : 1f;
            PersistFacingToProfile();
            ApplyFacingToAllLiveActors();
        }

        /// <summary>Set good Face East/West without touching evil. tip: fix-manual-facing-buttons</summary>
        public static void SetGoodFaceEast(bool faceEast)
        {
            GoodFacingScaleX = faceEast ? 1f : -1f;
            PersistFacingToProfile();
            ApplyFacingToAllLiveActors();
        }

        /// <summary>Set evil Face East/West without touching good. tip: fix-manual-facing-buttons</summary>
        public static void SetEvilFaceEast(bool faceEast)
        {
            EvilFacingScaleX = faceEast ? 1f : -1f;
            PersistFacingToProfile();
            ApplyFacingToAllLiveActors();
        }

        static void PersistFacingToProfile()
        {
            // tip: fix-battle-facing-apply — always write prefs belt so March survives domain reload / stand-in.
            WriteFacingPrefsBelt();
            try
            {
                var p = StageLayoutProfile.Load();
                if (p == null || p.isRuntimeStandIn) return;
                p.EnsureBattleFacingPrefs();
                p.battleGoodFaceEast = GoodFacingScaleX >= 0f;
                p.battleEvilFaceEast = EvilFacingScaleX >= 0f;
#if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(p);
                UnityEditor.AssetDatabase.SaveAssets();
#endif
            }
            catch { /* soft */ }
        }

        const string PrefGoodFaceEast = "DemonKnight.BattleGoodFaceEast";
        const string PrefEvilFaceEast = "DemonKnight.BattleEvilFaceEast";

        /// <summary>
        /// tip: fix-battle-facing-apply — Architect Flip / HUD Flip belt when StageLayoutProfile is stand-in.
        /// SoftPromote Persist untouched.
        /// </summary>
        public static void WriteFacingPrefsBelt()
        {
            try
            {
                PlayerPrefs.SetInt(PrefGoodFaceEast, GoodFacingScaleX >= 0f ? 1 : 0);
                PlayerPrefs.SetInt(PrefEvilFaceEast, EvilFacingScaleX >= 0f ? 1 : 0);
                PlayerPrefs.Save();
            }
            catch { /* soft */ }
#if UNITY_EDITOR
            try
            {
                UnityEditor.EditorPrefs.SetBool(PrefGoodFaceEast, GoodFacingScaleX >= 0f);
                UnityEditor.EditorPrefs.SetBool(PrefEvilFaceEast, EvilFacingScaleX >= 0f);
            }
            catch { /* soft */ }
#endif
        }

        static void ReadFacingPrefsBelt()
        {
#if UNITY_EDITOR
            try
            {
                if (UnityEditor.EditorPrefs.HasKey(PrefGoodFaceEast)
                    || UnityEditor.EditorPrefs.HasKey(PrefEvilFaceEast))
                {
                    GoodFacingScaleX = UnityEditor.EditorPrefs.GetBool(PrefGoodFaceEast, true) ? 1f : -1f;
                    EvilFacingScaleX = UnityEditor.EditorPrefs.GetBool(PrefEvilFaceEast, false) ? 1f : -1f;
                    return;
                }
            }
            catch { /* soft */ }
#endif
            try
            {
                if (!PlayerPrefs.HasKey(PrefGoodFaceEast) && !PlayerPrefs.HasKey(PrefEvilFaceEast))
                    return; // keep static defaults (good east / evil west)
                GoodFacingScaleX = PlayerPrefs.GetInt(PrefGoodFaceEast, 1) != 0 ? 1f : -1f;
                EvilFacingScaleX = PlayerPrefs.GetInt(PrefEvilFaceEast, 0) != 0 ? 1f : -1f;
            }
            catch { /* soft */ }
        }

        /// <summary>
        /// Re-apply current good/evil statics to every live battle token (Play Mode Flip).
        /// tip: fix-manual-facing-buttons
        /// </summary>
        public static void ApplyFacingToAllLiveActors()
        {
            UnitVisualActor[] actors;
            try
            {
                actors = FindObjectsByType<UnitVisualActor>(FindObjectsSortMode.None);
            }
            catch
            {
                return;
            }
            for (int i = 0; i < actors.Length; i++)
            {
                var a = actors[i];
                if (a == null) continue;
                a.facingScaleXSign = a.goodSide ? GoodFacingScaleX : EvilFacingScaleX;
                a.ApplyFacingScale();
                var anim = a.GetComponent<ModularSpriteAnimator>();
                anim?.RecaptureBaseScale();
            }
        }

        private void Update()
        {
            if (boundUnit == null) return;
            ApplyYSorting();
            if (healthBar != null)
            {
                healthBar.maxValue = Mathf.Max(1, boundUnit.maxHealth);
                healthBar.value = Mathf.Max(0, boundUnit.currentHealth);
                if (healthFill != null)
                {
                    float pct = boundUnit.maxHealth > 0
                        ? (float)boundUnit.currentHealth / boundUnit.maxHealth
                        : 0f;
                    healthFill.color = Color.Lerp(new Color(0.75f, 0.15f, 0.12f), new Color(0.25f, 0.75f, 0.3f), pct);
                }
            }
            RefreshHpText();
            if (!boundUnit.IsAlive)
            {
                if (!deathAnimPlayed)
                {
                    deathAnimPlayed = true;
                    var anim = GetComponent<ModularSpriteAnimator>();
                    anim?.Play(ModularSpriteAnimator.AnimState.Death);
                    Destroy(gameObject, 0.4f);
                }
            }
        }

        /// <summary>
        /// Front units (lower Y) draw above back units so isometric rows overlap naturally.
        /// </summary>
        public void ApplyYSorting()
        {
            int order = Mathf.RoundToInt(-transform.position.y * 100f);
            if (spriteRenderer != null) spriteRenderer.sortingOrder = order;
            if (blockRenderer != null) blockRenderer.sortingOrder = order - 1;
        }

        private void RefreshHpText()
        {
            if (hpLabel == null || boundUnit == null) return;
            hpLabel.text = $"{Mathf.Max(0, boundUnit.currentHealth)}/{Mathf.Max(1, boundUnit.maxHealth)}";
        }

        /// <summary>
        /// tip: battle-attack-leap — unscaled out+back. Combat never waits on this or on a Tab 7 hold.
        /// 0.08s toward the target + 0.08s home = 0.16s, inside the 0.22s watched-beat cap.
        /// </summary>
        public const float AttackLeapOutSec = 0.08f;
        public const float AttackLeapBackSec = 0.08f;
        public const float AttackLeapTravel = 0.72f;
        public const float AttackLeapHop = 0.28f;

        Coroutine attackLeapRoutine;

        /// <summary>
        /// Clear leftover death / lock / leap state so the next wave can play Tab 7 and Tab 6 moves.
        /// tip: battle-moves-after-wave1
        /// </summary>
        public void ResetBattlePoseState()
        {
            deathAnimPlayed = false;
            if (attackLeapRoutine != null)
            {
                StopCoroutine(attackLeapRoutine);
                attackLeapRoutine = null;
            }
            var presenter = GetComponent<CombatPresentationPlayer>();
            presenter?.StopPlaybackAndUnlock();
            var anim = GetComponent<ModularSpriteAnimator>();
            anim?.ResetBattlePlayback();
            if (spriteRenderer != null)
                spriteRenderer.color = Color.white;
            if (blockRenderer != null)
                blockRenderer.color = boundUnit != null ? ColorForUnit(boundUnit) : Color.white;
        }

        public void PlayAttackLunge(Vector3 targetPos)
        {
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            if (!gameObject.activeInHierarchy) return;
            // tip: battle-attack-leap — always leap toward the directed unit. Tab 7 / Tab 6 attack frames play during the leap.
            BeginAttackLeap(targetPos);
            // tip: architect-tab7-combat-timeline — prefer Tab 7 authored basic_attack_1 timeline.
            UnitType type = boundUnit != null ? boundUnit.unitType : UnitType.Peasant;
            var presenter = CombatPresentationPlayer.EnsureOn(gameObject);
            // Do not pass the leap target: this actor owns the short leap so Tab 7 holds cannot stretch it.
            if (presenter != null
                && presenter.TryPlaySlot(type, CombatPresentationSlots.BasicAttack1, null))
                return;

            Debug.LogWarning(
                "[DemonKnight] Tab 7 attack slot has no custom frames for " + type
                + " — falling back to Tab 6 ModularSpriteAnimator Attack. Author Peasant → Basic Attack 1 or Action 1, assign frames, and Save.");

            var anim = GetComponent<ModularSpriteAnimator>();
            if (anim != null)
                anim.Play(ModularSpriteAnimator.AnimState.Attack);
        }

        void BeginAttackLeap(Vector3 targetPos)
        {
            if (attackLeapRoutine != null)
                StopCoroutine(attackLeapRoutine);
            attackLeapRoutine = StartCoroutine(AttackLeapRoutine(targetPos));
        }

        /// <summary>
        /// Incoming damage. Tab 7 Get Hit when that slot has custom frames.
        /// Empty Get Hit falls back to Defend so old profiles still play.
        /// </summary>
        public void PlayHitFlash()
        {
            // tip: peasant-hit-victory — a connecting enemy hit on a Peasant still plays Get Hit
            // even if the actor GO was inactive. Empty Get Hit falls back to Defend.
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            if (!gameObject.activeInHierarchy) return;
            // tip: get-hit-slot — PlayHitFlash plays Tab 7 get_hit. Empty Get Hit falls back to defend.
            UnitType type = boundUnit != null ? boundUnit.unitType : UnitType.Peasant;
            var presenter = CombatPresentationPlayer.EnsureOn(gameObject);
            if (presenter != null
                && presenter.TryPlaySlot(type, CombatPresentationSlots.GetHit, null))
                return;
            PlayDefendStance();
        }

        /// <summary>Miss face: brief flash. Dice turns do not wait on this clip.</summary>
        public void PlayMissBeat()
        {
            if (!gameObject.activeInHierarchy) return;
            StartCoroutine(FlashMissRoutine());
        }

        /// <summary>Heal face: Tab 7 heal slot when authored, else a short green flash. Popup also shows +N.</summary>
        public void PlayHealBeat()
        {
            if (!gameObject.activeInHierarchy) return;
            UnitType type = boundUnit != null ? boundUnit.unitType : UnitType.Peasant;
            var presenter = CombatPresentationPlayer.EnsureOn(gameObject);
            if (presenter != null
                && presenter.TryPlaySlot(type, CombatPresentationSlots.Heal, null))
                return;
            StartCoroutine(FlashHealRoutine());
        }

        IEnumerator FlashMissRoutine()
        {
            var targets = new[] { spriteRenderer, blockRenderer };
            foreach (var sr in targets)
            {
                if (sr != null) sr.color = new Color(0.75f, 0.75f, 0.78f);
            }
            yield return new WaitForSeconds(0.1f);
            foreach (var sr in targets)
            {
                if (sr == null) continue;
                sr.color = sr == blockRenderer && boundUnit != null ? ColorForUnit(boundUnit) : Color.white;
            }
        }

        IEnumerator FlashHealRoutine()
        {
            var targets = new[] { spriteRenderer, blockRenderer };
            foreach (var sr in targets)
            {
                if (sr != null) sr.color = new Color(0.45f, 0.95f, 0.5f);
            }
            yield return new WaitForSeconds(0.12f);
            foreach (var sr in targets)
            {
                if (sr == null) continue;
                sr.color = sr == blockRenderer && boundUnit != null ? ColorForUnit(boundUnit) : Color.white;
            }
        }

        /// <summary>Dice Block stance. Tab 7 defend slot, else Tab 6 Hit clip.</summary>
        public void PlayDefendStance()
        {
            if (!gameObject.activeInHierarchy) return;
            // tip: get-hit-slot — dice Block keeps Tab 7 defend. Incoming hits use PlayHitFlash / Get Hit.
            UnitType type = boundUnit != null ? boundUnit.unitType : UnitType.Peasant;
            var presenter = CombatPresentationPlayer.EnsureOn(gameObject);
            if (presenter != null
                && presenter.TryPlaySlot(type, CombatPresentationSlots.Defend, null))
                return;

            var anim = GetComponent<ModularSpriteAnimator>();
            if (anim != null)
            {
                anim.Play(ModularSpriteAnimator.AnimState.Hit);
                return;
            }
            StartCoroutine(FlashRedRoutine());
        }

        /// <summary>
        /// tip: architect-tab7-combat-timeline — procedural leap when a caller still asks for motion-only playback.
        /// tip: battle-attack-leap — same short hop used on every attack.
        /// </summary>
        public IEnumerator PlayProceduralLungeOnly(Vector3 targetPos)
        {
            yield return AttackLeapRoutine(targetPos);
        }

        IEnumerator AttackLeapRoutine(Vector3 targetPos)
        {
            Vector3 strike = Vector3.Lerp(homePosition, targetPos, AttackLeapTravel);
            float t = 0f;
            while (t < AttackLeapOutSec)
            {
                float u = AttackLeapOutSec <= 0f ? 1f : Mathf.Clamp01(t / AttackLeapOutSec);
                Vector3 p = Vector3.Lerp(homePosition, strike, u);
                p.y += Mathf.Sin(u * Mathf.PI) * AttackLeapHop;
                transform.position = p;
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            t = 0f;
            while (t < AttackLeapBackSec)
            {
                float u = AttackLeapBackSec <= 0f ? 1f : Mathf.Clamp01(t / AttackLeapBackSec);
                Vector3 p = Vector3.Lerp(strike, homePosition, u);
                p.y += Mathf.Sin((1f - u) * Mathf.PI) * AttackLeapHop * 0.45f;
                transform.position = p;
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            transform.position = homePosition;
            attackLeapRoutine = null;
        }

        private IEnumerator FlashRedRoutine()
        {
            var targets = new[] { spriteRenderer, blockRenderer };
            foreach (var sr in targets)
            {
                if (sr != null) sr.color = Color.red;
            }
            yield return new WaitForSeconds(0.1f);
            foreach (var sr in targets)
            {
                if (sr == null) continue;
                sr.color = sr == blockRenderer && boundUnit != null ? ColorForUnit(boundUnit) : Color.white;
            }
        }

        private void EnsureVisualChrome(CombatUnit unit, bool flipX)
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            }

            if (blockRenderer == null)
            {
                var blockGo = transform.Find("ColorBlock");
                if (blockGo == null)
                {
                    blockGo = new GameObject("ColorBlock").transform;
                    blockGo.SetParent(transform, false);
                    blockGo.localPosition = Vector3.zero;
                    blockGo.localScale = new Vector3(0.85f, 1.1f, 1f);
                }
                blockRenderer = blockGo.GetComponent<SpriteRenderer>();
                if (blockRenderer == null) blockRenderer = blockGo.gameObject.AddComponent<SpriteRenderer>();
                if (blockRenderer.sprite == null)
                    blockRenderer.sprite = SoftQuadSprite();
            }

            Transform canvasTf = transform.Find("HPCanvas");
            Canvas canvas;
            if (canvasTf == null)
            {
                var canvasGo = new GameObject("HPCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
                canvasGo.transform.SetParent(transform, false);
                canvasGo.transform.localPosition = new Vector3(0f, 0.72f, 0f);
                canvasGo.transform.localScale = Vector3.one * 0.012f;
                canvas = canvasGo.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.WorldSpace;
                canvas.sortingOrder = 20;
                canvasTf = canvasGo.transform;
            }
            else canvas = canvasTf.GetComponent<Canvas>();

            if (healthBar == null)
            {
                var barTf = canvasTf.Find("HealthBar");
                if (barTf == null)
                {
                    var barGo = new GameObject("HealthBar", typeof(RectTransform), typeof(Slider));
                    barGo.transform.SetParent(canvasTf, false);
                    var brt = barGo.GetComponent<RectTransform>();
                    brt.sizeDelta = new Vector2(62f, 6f);
                    brt.anchoredPosition = new Vector2(0f, 2f);

                    var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
                    bg.transform.SetParent(barGo.transform, false);
                    Stretch(bg.GetComponent<RectTransform>());
                    bg.GetComponent<Image>().color = new Color(0.1f, 0.1f, 0.1f, 0.85f);

                    var fillArea = new GameObject("Fill Area", typeof(RectTransform));
                    fillArea.transform.SetParent(barGo.transform, false);
                    Stretch(fillArea.GetComponent<RectTransform>(), 2f, 2f);

                    var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
                    fill.transform.SetParent(fillArea.transform, false);
                    Stretch(fill.GetComponent<RectTransform>());
                    healthFill = fill.GetComponent<Image>();
                    healthFill.color = new Color(0.25f, 0.75f, 0.3f);

                    var slider = barGo.GetComponent<Slider>();
                    slider.fillRect = fill.GetComponent<RectTransform>();
                    slider.targetGraphic = healthFill;
                    slider.direction = Slider.Direction.LeftToRight;
                    slider.minValue = 0f;
                    slider.maxValue = 100f;
                    healthBar = slider;
                }
                else
                {
                    healthBar = barTf.GetComponent<Slider>();
                    if (healthBar != null && healthBar.fillRect != null)
                        healthFill = healthBar.fillRect.GetComponent<Image>();
                }
            }

            if (hpLabel == null)
            {
                var hpTf = canvasTf.Find("HpText");
                if (hpTf == null)
                {
                    var hpGo = new GameObject("HpText", typeof(RectTransform), typeof(TextMeshProUGUI));
                    hpGo.transform.SetParent(canvasTf, false);
                    var hrt = hpGo.GetComponent<RectTransform>();
                    hrt.sizeDelta = new Vector2(72f, 14f);
                    hrt.anchoredPosition = new Vector2(0f, -10f);
                    hpLabel = hpGo.GetComponent<TextMeshProUGUI>();
                    hpLabel.fontSize = 11f;
                    hpLabel.alignment = TextAlignmentOptions.Center;
                    hpLabel.color = Color.white;
                }
                else hpLabel = hpTf.GetComponent<TextMeshProUGUI>();
            }

            if (nameLabel == null)
            {
                var nTf = canvasTf.Find("NameText");
                if (nTf == null)
                {
                    var nGo = new GameObject("NameText", typeof(RectTransform), typeof(TextMeshProUGUI));
                    nGo.transform.SetParent(canvasTf, false);
                    var nrt = nGo.GetComponent<RectTransform>();
                    nrt.sizeDelta = new Vector2(110f, 16f);
                    nrt.anchoredPosition = new Vector2(0f, 16f);
                    nameLabel = nGo.GetComponent<TextMeshProUGUI>();
                    nameLabel.fontSize = 12f;
                    nameLabel.alignment = TextAlignmentOptions.Center;
                    nameLabel.color = new Color(0.95f, 0.9f, 0.8f);
                }
                else nameLabel = nTf.GetComponent<TextMeshProUGUI>();
            }

            ShrinkExistingHpChrome(canvasTf);
            SetNameVisible(false);
        }

        /// <summary>tip: victory-battle-layout — smaller HP bar sits above the sprite head.</summary>
        void PlaceHpChromeAboveHead()
        {
            var canvasTf = transform.Find("HPCanvas");
            if (canvasTf == null) return;
            float top = 0.55f;
            if (spriteRenderer != null && spriteRenderer.sprite != null && spriteRenderer.enabled)
                top = Mathf.Max(top, spriteRenderer.sprite.bounds.max.y);
            else if (blockRenderer != null && blockRenderer.enabled)
                top = Mathf.Max(top, 0.62f);
            float parentAbs = Mathf.Abs(transform.localScale.y);
            if (float.IsNaN(parentAbs) || float.IsInfinity(parentAbs) || parentAbs < 0.005f)
                parentAbs = 0.005f;
            float gapLocal = 0.06f / parentAbs;
            canvasTf.localPosition = new Vector3(0f, top + gapLocal, 0f);
            ShrinkExistingHpChrome(canvasTf);
            UnflipHpChrome();
        }

        static void ShrinkExistingHpChrome(Transform canvasTf)
        {
            if (canvasTf == null) return;
            var barTf = canvasTf.Find("HealthBar") as RectTransform;
            if (barTf != null)
            {
                barTf.sizeDelta = new Vector2(62f, 6f);
                barTf.anchoredPosition = new Vector2(0f, 2f);
            }
            var hpTf = canvasTf.Find("HpText") as RectTransform;
            if (hpTf != null)
            {
                hpTf.sizeDelta = new Vector2(72f, 14f);
                var hpTmp = hpTf.GetComponent<TextMeshProUGUI>();
                if (hpTmp != null) hpTmp.fontSize = 11f;
            }
            var nTf = canvasTf.Find("NameText") as RectTransform;
            if (nTf != null)
            {
                nTf.sizeDelta = new Vector2(110f, 16f);
                nTf.anchoredPosition = new Vector2(0f, 16f);
                var nTmp = nTf.GetComponent<TextMeshProUGUI>();
                if (nTmp != null) nTmp.fontSize = 12f;
            }
        }

        void EnsureBattleHoverCollider()
        {
            var box = GetComponent<BoxCollider2D>();
            if (box == null) box = gameObject.AddComponent<BoxCollider2D>();
            Vector2 size = new Vector2(0.85f, 1.05f);
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                Vector3 b = spriteRenderer.sprite.bounds.size;
                size = new Vector2(Mathf.Max(0.35f, b.x), Mathf.Max(0.45f, b.y));
            }
            box.size = size;
            box.offset = Vector2.zero;
            box.isTrigger = true;
        }

        void SetNameVisible(bool visible)
        {
            if (nameLabel != null)
                nameLabel.gameObject.SetActive(visible);
        }

        void OnMouseEnter()
        {
            SetNameVisible(true);
        }

        void OnMouseExit()
        {
            SetNameVisible(false);
        }

        private static void Stretch(RectTransform rt, float padX = 0f, float padY = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);
        }

        private static Sprite _softQuad;
        private static Sprite SoftQuadSprite()
        {
            if (_softQuad != null) return _softQuad;
            var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            var c = Color.white;
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    tex.SetPixel(x, y, c);
            tex.Apply();
            _softQuad = Sprite.Create(tex, new Rect(0, 0, 8, 8), new Vector2(0.5f, 0.5f), 8f);
            return _softQuad;
        }

        public static Color ColorForUnit(CombatUnit u)
        {
            if (u == null) return Color.gray;
            if (u.isDemon)
            {
                string n = u.unitType.ToString();
                if (n.StartsWith("Boss")) return new Color(0.55f, 0.12f, 0.55f);
                if (u.unitType == UnitType.DemonDreadLord) return new Color(0.45f, 0.08f, 0.1f);
                if (u.unitType == UnitType.DemonHellhound) return new Color(0.7f, 0.35f, 0.1f);
                if (u.isSirenEnchantress) return new Color(0.85f, 0.35f, 0.65f);
                return new Color(0.55f, 0.15f, 0.15f);
            }

            if (RecruitInstance.IsLegendUnit(u.unitType))
                return new Color(0.85f, 0.7f, 0.25f);
            return u.unitType switch
            {
                UnitType.Knight => new Color(0.35f, 0.45f, 0.7f),
                UnitType.Warrior => new Color(0.55f, 0.35f, 0.25f),
                UnitType.Peasant => new Color(0.35f, 0.5f, 0.3f),
                _ => new Color(0.4f, 0.45f, 0.5f)
            };
        }
    }
}
