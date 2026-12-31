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
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: fix-battle-facing-apply — Church body MUST keep () => CloseFloatingModals() wraps (CS1503); TipLadder HardTip-pin Church FIRST; SoftPromote Persist never edit. TryBlock retained.
// tip: fix-battle-facing-apply — Architect Flip Good/Evil facing applies in battle; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: tipladder-church-lambda-pin — Church UnityAction wrap CloseFloatingModals (CS1503); SoftPromote Persist untouched.
// tip: tipescape-hardtip-first — HardTip-pin FIRST via TipEscape TipLadder; SoftPromote Persist untouched.
// tip: sync-pin-hardtip-actors — TipLadder MustRestore HardTip-pin UVA/VSB/Church; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: sync-accept-tip-actors — companion tip bump; SoftPromote Persist untouched.
// tip: battle-bg-fullscreen — still+video cover full battleground stage (14×8 plane, no letterbox inset); SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: fix-stars-bleed-panels — pew ★ never bleed through town modals; SoftPromote Persist untouched. TryBlockPausedTownAction retained.
// tip: force-write-tip-actors-menu — embed Arthurian/!!! Force Write Tip Actors Only (HardTip-pin GameLoop+UVA+VSB+Church; no TipLadder Force Sync); SoftPromote Persist never edit.
// tip: rivalry-highlight — battle visualizer companion; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: battle-attack-leap — attacker leaps toward the directed unit on every attack; SoftPromote Persist untouched.
// tip: battle-dice-turns — heal and miss beats for sequential dice faces; SoftPromote Persist untouched.
// tip: row-attack-defense — FRONT defend stance uses Tab 7 defend; SoftPromote Persist untouched.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ArthurianAutobattler
{
    /// <summary>
    /// World-space battle presentation under Managers (NOT parented under BattlefieldArena
    /// so toggling the arena cannot destroy this singleton).
    ///
    /// Andrew — where to put art:
    /// 1) Still background: assign <see cref="battleBackgroundSprite"/> OR place a SpriteRenderer
    ///    named "BattleBackground" under BattlefieldArena.
    ///    Path: Assets/Art/Backgrounds/Battlefield.jpg (Texture Type = Sprite).
    /// 2) Video loop (preferred for fight scene): assign <see cref="battleBackgroundVideo"/> OR
    ///    drop a clip at Assets/Art/Backgrounds/BattlefieldLoop.mp4 and leave the field empty —
    ///    runtime tries Resources/Art/Backgrounds/BattlefieldLoop then StreamingAssets.
    ///    See Assets/Art/Backgrounds/README-BATTLE-VIDEO.txt.
    /// 3) Player slots: child Transforms under "PlayerSlots" (Slot_0, Slot_1, …) on the arena
    ///    OR leave empty and positions use <see cref="humanOrigin"/> grid math.
    /// 4) Enemy slots: same under "EnemySlots".
    /// Hierarchy expected (scene builder creates this):
    ///   BattlefieldArena (toggled on March)
    ///     BattleBackground      ← SpriteRenderer (still art / tint fallback)
    ///     BattleVideoBackground ← SpriteRenderer + VideoPlayer → RenderTexture copied each frame
    ///     PlayerSlots/Slot_0..N
    ///     EnemySlots/Slot_0..N
    ///   Managers/BattlefieldVisualizer  ← this component (prefabs + sprite / video refs)
    /// </summary>
    // tip: tab6-battle-token-lock — lock battle tokens to Tab 6 class slots (no ModularSpriteLibrary Idle cycle); SoftPromote Persist untouched.
    // tip: stable-tab6-battle-sprites — Tab 6 Peasant/Warrior/Knight (evil) static class slots; SoftPromote Persist untouched.
    // tip: pew-return-stars-night — wave→town survivors reappear on pews with ★; SoftPromote Persist untouched.
    // tip: timer-auto-march-countdown — Horde timer 0 → 10s auto-march companion; SoftPromote Persist untouched.
    // tip: fix-tipescape-sync-pair — Sync+TipEscape pair companion; SoftPromote Persist untouched.
    // tip: fix-tipescape-chardbpath-cs0128 — TipEscape CS0128 companion; SoftPromote Persist untouched.
    // tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
        // tip: battleground-yellow-boxes — SoftPromote Persist companion (yellow SoftQuad candle boxes gated off).
        // tip: warband-pew-persist — companion tip bump; SoftPromote Persist untouched.
        // tip: battle-class-sprite-slots — Tab 6 battle class sprites only (not church pew); SoftPromote Persist untouched.
        // tip: battleground-architect-bg-slot — still BG scales to BattleVideoBackground plane; SoftPromote Persist untouched.
        // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
        // tip: fix-characterdatabase-cs0246 — SoftPromote-safe; CharacterDatabase HardRestore companion tip.
        // tip: tab6-battle-combat-legend — SoftPromote Persist Play landing + combat legend HUD.
        // tip: architect-sprite-combat-anims — Tab 6 per-sprite Attack/Defend played via UnitVisualActor.
        // tip: fix-architect-layout-editor-gone — MustRestore + HardRestore (Force Delete ValidateCritical rejected tip-less main → CS0103).
        public class BattlefieldVisualizer : MonoBehaviour
        {
            /// <summary>
            /// tip: battleground-architect-bg-slot / battle-bg-fullscreen — design aspect for
            /// BattleVideoBackground + still (14×8). Runtime cover-scales this plane to fill
            /// the orthographic camera (no letterbox / cropped inset). SoftPromote Persist untouched.
            /// </summary>
            public const float BattleVideoPlaneWidth = 14f;
            public const float BattleVideoPlaneHeight = 8f;
            /// <summary>
            /// tip: battle-zoom-out — never keep the old size-5 crop. Runtime fit may go larger
            /// so FRONT/BACK rows, unit sprites, HP chrome, and the churchyard BG stay on screen.
            /// </summary>
            public const float BattleCameraMinOrthoSize = 5.15f;
            /// <summary>tip: battle-world-bounds — stop a runaway cover/scale loop from exploding the camera.</summary>
            public const float BattleCameraMaxOrthoSize = 24f;
            const float BattleWorldNearOrigin = 2000f;
            const float BattleRendererMaxExtent = 400f;
            const float BattlePlaneMaxMul = 8f;
            /// <summary>tip: victory-battle-layout — shrink the churchyard formation so the whole scene fits.</summary>
            public const float BattleSceneScale = 0.70f;
            /// <summary>tip: victory-battle-layout — shrink battle sprites so FRONT/BACK rows stay readable.</summary>
            public const float BattleSpriteScaleMul = 0.58f;
            /// <summary>
            /// tip: battle-churchyard-scale — Tab 2 draws readable unit previews on the churchyard
            /// plane. Fight sprites keep that fraction of the fitted video so they are neither
            /// min-sized nor huge. Native texture PPU is normalized out.
            /// </summary>
            public const float BattleChurchyardUnitHeightFrac = 0.135f;
            public const float BattleChurchyardUnitHeightMinFrac = 0.10f;
            public const float BattleChurchyardUnitHeightMaxFrac = 0.18f;
            const float BattleUnitHalfWidth = 0.78f;
            const float BattleUnitAbove = 1.15f;
            const float BattleUnitBelow = 0.72f;
            const float BattleEdgePad = 0.70f;
            const float BattleLeapHopPad = 0.35f;
        private static BattlefieldVisualizer _instance;

        /// <summary>
        /// Unity-safe singleton accessor. Destroyed objects are treated as null
        /// (unlike C# ?. which does not use Unity's overloaded ==).
        /// </summary>
        public static BattlefieldVisualizer Instance
        {
            get
            {
                // Unity's overloaded == treats destroyed objects as null; clear the stale ref.
                if (_instance == null)
                {
                    _instance = null;
                    return null;
                }

                return _instance;
            }
            private set => _instance = value;
        }

        [Header("Prefabs")]
        public UnitVisualActor unitActorPrefab;
        public FloatingCombatText combatTextPrefab;

        [Header("Demon sprites (fallback if no slot art)")]
        public Sprite impSprite;
        public Sprite hellhoundSprite;
        public Sprite dreadLordSprite;
        public Sprite bossSprite;

        [Header("Battlefield background (Andrew)")]
        [Tooltip("Optional. If set, applied to BattleBackground under BattlefieldArena on battle start.")]
        public Sprite battleBackgroundSprite;
        [Tooltip("Tint used when no sprite is assigned (avoids pure black).")]
        public Color fallbackGroundColor = new Color(0.22f, 0.16f, 0.12f, 1f);

        [Header("Video background (fight scene)")]
        [Tooltip("Drop BattlefieldLoop.mp4 here, or leave empty and use the documented asset path.")]
        public VideoClip battleBackgroundVideo;
        [Tooltip("Resources path without extension (optional). Default: Art/Backgrounds/BattlefieldLoop")]
        public string videoResourcesPath = "Art/Backgrounds/BattlefieldLoop";
        [Tooltip("Created at runtime if null — VideoPlayer renders into this.")]
        public RenderTexture battleVideoRT;
        public int videoRTWidth = 1280;
        public int videoRTHeight = 720;

        [Header("Formation origins (used when no PlayerSlots/EnemySlots)")]
        public Vector2 humanOrigin = new Vector2(-3.5f, 2.0f);
        public Vector2 demonOrigin = new Vector2(3.5f, 2.0f);
        public float rowSpacing = 1.1f;
        public float colOffset = 1.2f;

        [Header("Optional explicit slots (drag arena children here)")]
        public Transform[] playerSlots;
        public Transform[] enemySlots;
        public SpriteRenderer battleBackground;

        private readonly Dictionary<string, UnitVisualActor> activeActors = new Dictionary<string, UnitVisualActor>();
        private Transform[] resolvedPlayerSlots;
        private Transform[] resolvedEnemySlots;
        private VideoPlayer videoPlayer;
        private SpriteRenderer battleVideoRenderer;
        private Texture2D battleVideoFrame;
        private Sprite battleVideoSprite;
        private Transform arenaRoot;
        private string playingVideoKey;
        private bool battleVideoEventsHooked;
        private bool battleVideoLoggedPlay;
        private bool battleVideoLoggedFirstFrame;
        private bool battleVideoFrameReady;
        private bool battleVideoPlayRequested;
        /// <summary>
        /// After March releases the first-frame gate, combat must not freeze again
        /// if ResolveArenaBindings restarts the video between waves.
        /// tip: battle-moves-after-wave1
        /// </summary>
        bool battleVideoCombatUnlocked;
        bool battleCameraHeld;
        bool townCameraCaptured;
        float townOrthoSize = 5f;
        Vector3 townCameraPos = new Vector3(0f, 0f, -10f);
        bool townCameraOrtho = true;
        float lastFitAspect = -1f;
        int lastFitActorCount = -1;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            ResolveArenaBindings();
        }

        private void OnDestroy()
        {
            UnhookBattleVideoEvents();
            ReleaseBattleVideoSprite();
            if (_instance == this)
                _instance = null;
            activeActors.Clear();
        }

        private void OnDisable()
        {
            // Arena is toggled off between town/battle — clear actors so we don't keep stale refs.
            ClearAllActors();
            StopBattleVideo();
            RestoreTownCamera();
        }

        private void OnEnable()
        {
            ResolveArenaBindings();
            ApplyBackgroundArt();
            ApplyVideoBackground();
            TickBattleCamera();
        }

        private void LateUpdate()
        {
            TickBattleCamera();
            CopyBattleVideoFrame();
        }

        /// <summary>Find BattlefieldArena children and apply background sprite/tint + video.</summary>
        public void ResolveArenaBindings()
        {
            var loop = GameLoopManager.Instance;
            Transform arena = null;
            if (loop != null && loop.battlefieldArenaObj != null)
                arena = loop.battlefieldArenaObj.transform;
            if (arena == null)
            {
                GameObject found = EnsureBattlefieldArena();
                if (found != null) arena = found.transform;
            }
            if (arena == null)
            {
                Debug.LogWarning("[DemonKnight] Battle video skipped — BattlefieldArena missing.");
                return;
            }
            arenaRoot = arena;
            if (loop != null && loop.battlefieldArenaObj == null)
                loop.battlefieldArenaObj = arena.gameObject;
            EnsureParallaxHost();

            if (battleBackground == null)
            {
                var bg = arena.Find("BattleBackground");
                if (bg != null) battleBackground = bg.GetComponent<SpriteRenderer>();
            }

            if (playerSlots == null || playerSlots.Length == 0)
                playerSlots = CollectSlots(arena.Find("PlayerSlots"));
            if (enemySlots == null || enemySlots.Length == 0)
                enemySlots = CollectSlots(arena.Find("EnemySlots"));

            resolvedPlayerSlots = playerSlots;
            resolvedEnemySlots = enemySlots;
            ApplyBackgroundArt();
            ApplyVideoBackground();
            if (IsBattleArenaActive())
                FitBattleCamera();
        }

        /// <summary>
        /// GameObject.Find skips inactive objects. The arena starts inactive, so March must
        /// still be able to find and activate it before combat.
        /// tip: fight-video-start-order
        /// </summary>
        public static GameObject FindBattlefieldArenaIncludingInactive()
        {
            var found = GameObject.Find("BattlefieldArena");
            if (found != null) return found;
            Transform[] all = Resources.FindObjectsOfTypeAll<Transform>();
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                if (t == null || t.name != "BattlefieldArena") continue;
                if (!t.gameObject.scene.IsValid()) continue;
                return t.gameObject;
            }
            return null;
        }

        /// <summary>
        /// Downloads scenes often never ran the Arthurian scene build, so BattlefieldArena
        /// is absent. March still starts combat on the slot grid, and ApplyVideoBackground
        /// used to return before any battle-video log. Create the arena host when missing.
        /// Leave a newly created arena inactive until March activates it.
        /// tip: fight-video-after-march
        /// </summary>
        public static GameObject EnsureBattlefieldArena()
        {
            GameObject found = FindBattlefieldArenaIncludingInactive();
            if (found != null) return found;

            var arena = new GameObject("BattlefieldArena");
            var bgGo = new GameObject("BattleBackground", typeof(SpriteRenderer));
            bgGo.transform.SetParent(arena.transform, false);
            bgGo.transform.localPosition = new Vector3(0f, 0f, 1.6f);
            bgGo.transform.localScale = new Vector3(BattleVideoPlaneWidth, BattleVideoPlaneHeight, 1f);
            var bgSr = bgGo.GetComponent<SpriteRenderer>();
            bgSr.color = new Color(0.22f, 0.16f, 0.12f, 1f);
            bgSr.sortingOrder = -20;

            var playerSlotsRoot = new GameObject("PlayerSlots");
            playerSlotsRoot.transform.SetParent(arena.transform, false);
            var enemySlotsRoot = new GameObject("EnemySlots");
            enemySlotsRoot.transform.SetParent(arena.transform, false);

            arena.SetActive(false);
            var loop = GameLoopManager.Instance;
            if (loop != null && loop.battlefieldArenaObj == null)
                loop.battlefieldArenaObj = arena;
            Debug.Log("[DemonKnight] BattlefieldArena missing — created a runtime arena for the fight video.");
            return arena;
        }

        /// <summary>True while a clip was asked to play and no video frame has been copied yet.</summary>
        public bool BattleVideoWaitingForFirstFrame =>
            !battleVideoCombatUnlocked && battleVideoPlayRequested && !battleVideoFrameReady;

        private static Transform[] CollectSlots(Transform parent)
        {
            if (parent == null || parent.childCount == 0) return null;
            var list = new List<Transform>(parent.childCount);
            for (int i = 0; i < parent.childCount; i++)
                list.Add(parent.GetChild(i));
            return list.ToArray();
        }

        public void ApplyBackgroundArt()
        {
            if (battleBackground == null) return;
            // Architect Tab 3 SceneBackgroundProfile wins when assigned (assign-only).
            // tip: fix-architect-apply-persist-facing — scene-enter rematerialize + apply.
            bool fromArchitect = false;
            try
            {
                fromArchitect = SceneBackgroundApplier.ApplyOnSceneEnterWorld(
                    SceneBackgroundSlot.ChurchyardBattle, battleBackground);
            }
            catch { /* ignore */ }

            if (!fromArchitect && battleBackgroundSprite != null)
            {
                battleBackground.sprite = battleBackgroundSprite;
                battleBackground.color = Color.white;
            }
            else if (!fromArchitect && battleBackground.sprite == null)
            {
                battleBackground.color = fallbackGroundColor;
            }
            // Ensure it draws behind unit actors (sorting).
            battleBackground.sortingOrder = -20;
            // tip: battle-bg-fullscreen — still + video cover the full stage (14×8 aspect).
            FitStillBackgroundToVideoPlane();
            SortBattleBackgroundPlanes();
        }

        /// <summary>
        /// tip: battle-bg-fullscreen — cover-scale the 14×8 design plane to fill the orthographic
        /// camera (no letterbox bars / cropped inset). Resizes BattleVideoBackground plane and
        /// BattleBackground SpriteRenderer (sprite-bounds aware) to the same world size.
        /// SoftPromote Persist untouched.
        /// </summary>
        public void FitStillBackgroundToVideoPlane()
        {
            // tip: fight-video-screen-fit — cover the camera. No blank left or bottom.
            // tip: fight-layout-on-video — keep the plane center on the layout origin so
            // formation slots stay on the same west/east point of the video after the
            // camera recenters on the formation. Scale up until that offset camera is covered.
            ResolveBattleCoverNeed(out float needW, out float needH);

            Transform video = null;
            if (arenaRoot != null)
                video = arenaRoot.Find("BattleVideoBackground");
            if (video != null)
            {
                float videoNativeW = 1f;
                float videoNativeH = 1f;
                SpriteRenderer videoSr = video.GetComponent<SpriteRenderer>();
                if (videoSr != null && videoSr.sprite != null)
                {
                    Vector3 vb = videoSr.sprite.bounds.size;
                    if (IsFinite(vb.x) && vb.x > 0.0001f) videoNativeW = vb.x;
                    if (IsFinite(vb.y) && vb.y > 0.0001f) videoNativeH = vb.y;
                }
                float videoCover = Mathf.Max(needW / videoNativeW, needH / videoNativeH);
                videoCover = ClampFiniteScale(videoCover, 0.01f, 64f);
                video.localScale = new Vector3(videoCover, videoCover, 1f);
                video.localRotation = Quaternion.identity;
                CenterBattlePlaneOnLayoutOrigin(video, videoSr, video.position.z);
                if (battleBackground != null)
                {
                    Vector3 stillPos = battleBackground.transform.position;
                    float behind = video.position.z + 0.1f;
                    if (stillPos.z < behind)
                        battleBackground.transform.position = new Vector3(stillPos.x, stillPos.y, behind);
                }
            }

            if (battleBackground == null) return;

            float nativeW = 1f;
            float nativeH = 1f;
            if (battleBackground.sprite != null)
            {
                Vector3 b = battleBackground.sprite.bounds.size;
                if (IsFinite(b.x) && b.x > 0.0001f) nativeW = b.x;
                if (IsFinite(b.y) && b.y > 0.0001f) nativeH = b.y;
            }
            float stillCover = Mathf.Max(needW / nativeW, needH / nativeH);
            stillCover = ClampFiniteScale(stillCover, 0.01f, 64f);
            battleBackground.transform.localScale = new Vector3(stillCover, stillCover, 1f);
            battleBackground.transform.localRotation = Quaternion.identity;
            CenterBattlePlaneOnLayoutOrigin(
                battleBackground.transform, battleBackground, battleBackground.transform.position.z);
            SortBattleBackgroundPlanes();
        }

        /// <summary>
        /// World size the plane must reach so the camera stays covered after it
        /// recenters on the formation. Layout origin stays the plane center.
        /// tip: fight-layout-on-video
        /// </summary>
        void ResolveBattleCoverNeed(out float needW, out float needH)
        {
            ResolveBattleViewSize(out float viewW, out float viewH);
            Camera cam = Camera.main;
            Vector3 origin = BattleLayoutOrigin();
            // Before the battle camera is held, the town camera can sit far from the
            // layout origin. Covering that pose inflates the video plane, and mapped
            // formation slots then spread across the wrong plane.
            // tip: battle-unit-scale
            if (cam == null || !cam.orthographic || !battleCameraHeld)
            {
                needW = viewW;
                needH = viewH;
                return;
            }

            float halfW = viewW * 0.5f;
            float halfH = viewH * 0.5f;
            float camX = cam.transform.position.x;
            float camY = cam.transform.position.y;
            if (!IsFinite(camX) || !IsFinite(camY) || !IsFiniteNearOrigin(origin))
            {
                needW = viewW;
                needH = viewH;
                return;
            }
            needW = 2f * Mathf.Max(Mathf.Abs(camX - halfW - origin.x), Mathf.Abs(camX + halfW - origin.x));
            needH = 2f * Mathf.Max(Mathf.Abs(camY - halfH - origin.y), Mathf.Abs(camY + halfH - origin.y));
            needW = Mathf.Max(needW, viewW);
            needH = Mathf.Max(needH, viewH);
            if (!IsFinite(needW) || needW < 0.01f) needW = BattleVideoPlaneWidth;
            if (!IsFinite(needH) || needH < 0.01f) needH = BattleVideoPlaneHeight;
            needW = Mathf.Min(needW, BattleVideoPlaneWidth * BattlePlaneMaxMul);
            needH = Mathf.Min(needH, BattleVideoPlaneHeight * BattlePlaneMaxMul);
        }

        Vector3 BattleLayoutOrigin()
        {
            if (arenaRoot != null)
            {
                Vector3 origin = new Vector3(arenaRoot.position.x, arenaRoot.position.y, 0f);
                if (IsFiniteNearOrigin(origin)) return origin;
            }
            return Vector3.zero;
        }

        /// <summary>
        /// Keep the 14×8 layout center on the arena origin. Formation slots map onto this plane.
        /// tip: fight-layout-on-video
        /// </summary>
        void CenterBattlePlaneOnLayoutOrigin(Transform plane, SpriteRenderer sr, float z)
        {
            if (plane == null) return;

            Vector3 origin = BattleLayoutOrigin();
            Vector3 pos = plane.position;
            pos.z = z;
            plane.position = pos;

            Vector3 center = plane.position;
            if (sr != null && sr.sprite != null && TryGetFiniteRendererBounds(sr, out Bounds planeBounds))
                center = planeBounds.center;

            pos = plane.position;
            pos.x += origin.x - center.x;
            pos.y += origin.y - center.y;
            if (!IsFiniteNearOrigin(pos))
                pos = new Vector3(origin.x, origin.y, z);
            plane.position = pos;
        }

        /// <summary>
        /// Churchyard video plane in world space. Falls back to the 14×8 design plane
        /// at the layout origin before the video sprite exists.
        /// tip: fight-layout-on-video
        /// </summary>
        void ResolveBattleLayoutPlane(out Vector3 center, out Vector2 size)
        {
            center = BattleLayoutOrigin();
            size = new Vector2(BattleVideoPlaneWidth, BattleVideoPlaneHeight);

            SpriteRenderer sr = null;
            if (arenaRoot != null)
            {
                Transform video = arenaRoot.Find("BattleVideoBackground");
                if (video != null)
                    sr = video.GetComponent<SpriteRenderer>();
            }
            if ((sr == null || sr.sprite == null) && battleBackground != null)
                sr = battleBackground;
            if (sr == null || sr.sprite == null) return;
            if (!TryGetFiniteRendererBounds(sr, out Bounds b)) return;
            if (b.size.x < 0.01f || b.size.y < 0.01f) return;
            center = b.center;
            if (!IsFiniteNearOrigin(center))
                center = BattleLayoutOrigin();
            size = new Vector2(
                Mathf.Min(b.size.x, BattleVideoPlaneWidth * BattlePlaneMaxMul),
                Mathf.Min(b.size.y, BattleVideoPlaneHeight * BattlePlaneMaxMul));
        }

        /// <summary>
        /// Map an authored formation-slot point on the 14×8 layout onto the fight video.
        /// Negative x stays west/left. The player front row stays east of the back rows.
        /// Church pew seats are not read here.
        /// tip: fight-layout-on-video
        /// </summary>
        Vector3 MapFormationLayoutToVideo(float layoutX, float layoutY)
        {
            ResolveBattleLayoutPlane(out Vector3 center, out Vector2 size);
            float x = center.x + (layoutX / BattleVideoPlaneWidth) * size.x;
            float y = center.y + (layoutY / BattleVideoPlaneHeight) * size.y;
            Vector3 mapped = new Vector3(x, y, 0f);
            if (!IsFiniteNearOrigin(mapped))
                return BattleLayoutOrigin();
            return mapped;
        }

        Vector2 ReadFormationLayoutPosition(bool isPlayer, int index)
        {
            // Formation slots only. Pew seats stay on the church canvas.
            var profile = StageLayoutProfile.Load();
            if (profile != null)
            {
                profile.EnsureSlotCounts();
                var list = isPlayer ? profile.playerBattleSlots : profile.enemyBattleSlots;
                if (list != null && index >= 0 && index < list.Count && list[index] != null)
                    return list[index].position;
            }

            var slots = isPlayer ? resolvedPlayerSlots : resolvedEnemySlots;
            if (slots != null && index >= 0 && index < slots.Length && slots[index] != null)
                return new Vector2(slots[index].position.x, slots[index].position.y);

            return StageLayoutProfile.BattleWorldPos(
                index, isPlayer, aisleGap: 1.15f, seatGap: rowSpacing > 0.2f ? rowSpacing : 1.05f,
                depthGap: colOffset > 0.2f ? colOffset * 0.7f : 0.85f);
        }

        void PlaceFormationActorsOnVideo()
        {
            foreach (var kvp in activeActors)
            {
                UnitVisualActor actor = kvp.Value;
                if (actor == null || actor.boundUnit == null) continue;
                int slot = actor.boundUnit.battleSlotIndex;
                if (slot < 0) continue;
                bool player = actor.IsGoodSide;
                if (!player && slot >= StageLayoutProfile.EnemyBattleCount)
                    slot %= StageLayoutProfile.EnemyBattleCount;
                actor.PlaceAtFormationSlot(CalculateSlotPosition(player, slot));
                Sprite art = actor.spriteRenderer != null ? actor.spriteRenderer.sprite : null;
                actor.SetBattleVisualScale(ResolveBattleSpriteScale(player, slot, actor.boundUnit.unitType, art));
            }
        }

        /// <summary>
        /// Sprite scale relative to the fitted video plane. Tab 2 draws readable
        /// previews on the churchyard. Fight sprites keep that fraction of the
        /// fitted video, including formation slot scale. Native texture height
        /// is divided out so a large PPU sprite cannot explode world AABB.
        /// tip: battle-churchyard-scale
        /// </summary>
        float ResolveBattleSpriteScale(bool isPlayer, int index, UnitType type, Sprite art = null)
        {
            ResolveBattleLayoutPlane(out _, out Vector2 size);
            float planeH = size.y;
            if (!IsFinite(planeH) || planeH < 0.01f) planeH = BattleVideoPlaneHeight;
            planeH = Mathf.Min(planeH, BattleVideoPlaneHeight * BattlePlaneMaxMul);
            float slotScale = ReadFormationSlotScale(isPlayer, index);
            float vis = ResolveVisualScale(type);
            if (!IsFinite(vis) || vis < 0.01f) vis = 1f;
            vis = Mathf.Clamp(vis, 0.75f, 1.35f);
            float frac = BattleChurchyardUnitHeightFrac * vis * slotScale;
            if (!IsFinite(frac) || frac < 0.01f) frac = BattleChurchyardUnitHeightFrac;
            frac = Mathf.Clamp(frac, BattleChurchyardUnitHeightMinFrac, BattleChurchyardUnitHeightMaxFrac);
            float targetH = planeH * frac;
            if (!IsFinite(targetH) || targetH < 0.05f)
                targetH = BattleVideoPlaneHeight * BattleChurchyardUnitHeightFrac;

            float nativeH = 1f;
            if (art != null)
            {
                float h = art.bounds.size.y;
                if (IsFinite(h) && h > 0.0001f) nativeH = h;
            }

            float scale = targetH / nativeH;
            return ClampFiniteScale(scale, 0.005f, 32f);
        }

        float ReadFormationSlotScale(bool isPlayer, int index)
        {
            var profile = StageLayoutProfile.Load();
            if (profile == null) return 1f;
            profile.EnsureSlotCounts();
            var list = isPlayer ? profile.playerBattleSlots : profile.enemyBattleSlots;
            if (list == null || index < 0 || index >= list.Count || list[index] == null)
                return 1f;
            float scale = list[index].scale.x;
            if (scale < 0.01f) return 1f;
            return Mathf.Clamp(scale, 0.45f, 1.8f);
        }

        float BattlePlaneScaleMul()
        {
            ResolveBattleLayoutPlane(out _, out Vector2 size);
            float planeH = size.y;
            if (!IsFinite(planeH) || planeH < 0.01f) planeH = BattleVideoPlaneHeight;
            planeH = Mathf.Min(planeH, BattleVideoPlaneHeight * BattlePlaneMaxMul);
            return Mathf.Max(0.01f, planeH / BattleVideoPlaneHeight);
        }

        /// <summary>
        /// Camera view size, slightly oversized so cover scaling fills every edge.
        /// tip: fight-video-screen-fit
        /// </summary>
        static void ResolveBattleViewSize(out float width, out float height)
        {
            Camera cam = Camera.main;
            if (cam != null && cam.orthographic)
            {
                float ortho = cam.orthographicSize;
                if (!IsFinite(ortho) || ortho < 0.01f) ortho = BattleCameraMinOrthoSize;
                ortho = Mathf.Clamp(ortho, 0.01f, BattleCameraMaxOrthoSize);
                float aspect = cam.aspect;
                if (!IsFinite(aspect) || aspect < 0.01f) aspect = 1f;
                height = Mathf.Max(0.01f, 2f * ortho);
                width = Mathf.Max(0.01f, height * aspect);
            }
            else
            {
                ResolveCoverPlaneSize(out width, out height);
            }

            // Overscan crops a sliver instead of leaving a blank hairline.
            width *= 1.02f;
            height *= 1.02f;
        }

        /// <summary>
        /// Put the sprite bounds center on the camera. A non-center pivot is corrected too.
        /// tip: fight-video-screen-fit
        /// </summary>
        static void CenterBattlePlaneOnCamera(Transform plane, SpriteRenderer sr, float z)
        {
            Camera cam = Camera.main;
            if (plane == null || cam == null) return;

            Vector3 pos = plane.position;
            pos.z = z;
            plane.position = pos;

            Vector3 center = plane.position;
            if (sr != null && sr.sprite != null && TryGetFiniteRendererBounds(sr, out Bounds camBounds))
                center = camBounds.center;

            pos = plane.position;
            pos.x += cam.transform.position.x - center.x;
            pos.y += cam.transform.position.y - center.y;
            if (IsFiniteNearOrigin(pos))
                plane.position = pos;
        }

        /// <summary>
        /// tip: battle-video-display — video draws above the still and behind unit sprites.
        /// Default still -20 / video -19. If living units Y-sort below that, drop both planes under the lowest unit.
        /// </summary>
        void SortBattleBackgroundPlanes()
        {
            int stillOrder = -20;
            int videoOrder = -19;
            int minUnitOrder = int.MaxValue;
            bool anyUnit = false;
            foreach (var kvp in activeActors)
            {
                UnitVisualActor actor = kvp.Value;
                if (actor == null) continue;
                SpriteRenderer body = actor.spriteRenderer != null ? actor.spriteRenderer : actor.blockRenderer;
                if (body == null) continue;
                minUnitOrder = anyUnit ? Mathf.Min(minUnitOrder, body.sortingOrder) : body.sortingOrder;
                anyUnit = true;
            }

            if (anyUnit && videoOrder >= minUnitOrder)
            {
                videoOrder = minUnitOrder - 1;
                stillOrder = minUnitOrder - 2;
            }

            if (battleBackground != null)
                battleBackground.sortingOrder = stillOrder;

            if (battleVideoRenderer != null)
                battleVideoRenderer.sortingOrder = videoOrder;
        }

        /// <summary>
        /// tip: battle-bg-fullscreen — world size of the 14×8 plane after camera cover.
        /// Keeps design aspect; grows until both camera axes are covered.
        /// </summary>
        public static void ResolveCoverPlaneSize(out float width, out float height)
        {
            float designAspect = BattleVideoPlaneWidth / Mathf.Max(0.01f, BattleVideoPlaneHeight);
            Camera cam = Camera.main;
            if (cam != null && cam.orthographic)
            {
                float camH = Mathf.Max(0.01f, 2f * cam.orthographicSize);
                float camW = Mathf.Max(0.01f, camH * Mathf.Max(0.01f, cam.aspect));
                if ((camW / camH) >= designAspect)
                {
                    // Camera wider/taller relative → match width; overflow height.
                    width = camW;
                    height = camW / designAspect;
                }
                else
                {
                    height = camH;
                    width = camH * designAspect;
                }
                return;
            }

            // No camera yet — keep design 14×8 (EnsureVideoSurface / scene build defaults).
            width = BattleVideoPlaneWidth;
            height = BattleVideoPlaneHeight;
        }

        /// <summary>
        /// Start looping fight-scene video into a RenderTexture, then copy each frame onto a SpriteRenderer.
        /// Play immediately, same as menu/church. No clip? Hide the plane and log the drop path.
        /// tip: fight-background-video — Unity 6000.0 2D URP does not draw MeshRenderer quads.
        /// World RawImage + RenderTexture can stay black. SpriteRenderer _MainTex overrides are ignored
        /// from 6000.0.36. CameraFarPlane is a Built-in GL path and does not draw under URP.
        /// </summary>
        public void ApplyVideoBackground()
        {
            if (arenaRoot == null)
            {
                ResolveArenaBindings();
                if (arenaRoot == null)
                {
                    Debug.LogWarning("[DemonKnight] Battle video skipped — BattlefieldArena missing.");
                    return;
                }
            }

            EnsureVideoSurface(arenaRoot);

            VideoClip clip = ResolveVideoClip();
            string streamingUrl = ResolveStreamingVideoUrl();
            string videoKey = clip != null
                ? "clip:" + clip.name
                : (string.IsNullOrEmpty(streamingUrl) ? null : "url:" + streamingUrl);

            if (string.IsNullOrEmpty(videoKey))
            {
                Debug.Log(
                    "[DemonKnight] No battle video clip yet. Drop a loop at "
                    + "Assets/Art/Backgrounds/BattlefieldLoop.mp4 (also copy to "
                    + "Assets/Resources/Art/Backgrounds/BattlefieldLoop.mp4 for auto-load), "
                    + "or assign BattlefieldVisualizer.battleBackgroundVideo. "
                    + "Still background / tint remains active.");
                HideBattleVideoSurface();
                playingVideoKey = null;
                battleVideoPlayRequested = false;
                battleVideoFrameReady = false;
                battleVideoCombatUnlocked = true;
                return;
            }

            EnsureBattleVideoRenderTexture();

            if (videoPlayer == null)
            {
                videoPlayer = gameObject.GetComponent<VideoPlayer>();
                if (videoPlayer == null) videoPlayer = gameObject.AddComponent<VideoPlayer>();
            }

            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = true;
            videoPlayer.audioOutputMode = VideoAudioOutputMode.None;
            videoPlayer.renderMode = VideoRenderMode.RenderTexture;
            videoPlayer.targetTexture = battleVideoRT;
            videoPlayer.skipOnDrop = true;
            videoPlayer.waitForFirstFrame = true;
            HookBattleVideoEvents();

            bool sameClip = clip != null && videoPlayer.clip == clip;
            bool sameUrl = clip == null && videoPlayer.source == VideoSource.Url && videoPlayer.url == streamingUrl;
            if ((sameClip || sameUrl) && playingVideoKey == videoKey && videoPlayer.isPlaying)
            {
                BindBattleVideoTexture();
                if (battleVideoFrameReady)
                {
                    DimStillBehindVideo();
                    battleVideoCombatUnlocked = true;
                }
                SortBattleBackgroundPlanes();
                return;
            }

            // tip: battle-moves-after-wave1 — after EndBattle Stop(), Play() alone can stay
            // paused. Prepare then Play so wave 2+ copies a first frame again.
            bool needsPrepare = !videoPlayer.isPrepared
                                || !(sameClip || sameUrl)
                                || playingVideoKey != videoKey;
            if (clip != null)
            {
                videoPlayer.source = VideoSource.VideoClip;
                videoPlayer.clip = clip;
                videoPlayer.url = string.Empty;
            }
            else
            {
                videoPlayer.source = VideoSource.Url;
                videoPlayer.clip = null;
                videoPlayer.url = streamingUrl;
            }

            BindBattleVideoTexture();
            playingVideoKey = videoKey;
            battleVideoPlayRequested = true;
            battleVideoFrameReady = false;
            battleVideoLoggedFirstFrame = false;
            if (needsPrepare)
                videoPlayer.Prepare();
            else if (!videoPlayer.isPlaying)
                videoPlayer.Play();
            // Keep the still fully visible until the first copied frame. Combat waits on that frame.
            SortBattleBackgroundPlanes();
            if (!battleVideoLoggedPlay)
            {
                battleVideoLoggedPlay = true;
                Debug.Log("[DemonKnight] Battle video playing: " + videoKey);
            }
        }

        public void StopBattleVideo()
        {
            playingVideoKey = null;
            battleVideoLoggedPlay = false;
            battleVideoLoggedFirstFrame = false;
            battleVideoFrameReady = false;
            battleVideoPlayRequested = false;
            battleVideoCombatUnlocked = false;
            if (videoPlayer != null && (videoPlayer.isPlaying || videoPlayer.isPrepared))
                videoPlayer.Stop();
            HideBattleVideoSurface();
        }

        void HookBattleVideoEvents()
        {
            if (videoPlayer == null || battleVideoEventsHooked) return;
            videoPlayer.prepareCompleted += OnBattleVideoPrepared;
            videoPlayer.errorReceived += OnBattleVideoError;
            battleVideoEventsHooked = true;
        }

        void UnhookBattleVideoEvents()
        {
            if (videoPlayer == null || !battleVideoEventsHooked) return;
            videoPlayer.prepareCompleted -= OnBattleVideoPrepared;
            videoPlayer.errorReceived -= OnBattleVideoError;
            battleVideoEventsHooked = false;
        }

        void OnBattleVideoPrepared(VideoPlayer vp)
        {
            if (vp == null || vp != videoPlayer) return;
            playingVideoKey = vp.clip != null ? "clip:" + vp.clip.name : "url:" + vp.url;
            BindBattleVideoTexture();
            if (battleVideoFrameReady) DimStillBehindVideo();
            SortBattleBackgroundPlanes();
            if (!vp.isPlaying)
                vp.Play();
        }

        void OnBattleVideoError(VideoPlayer vp, string message)
        {
            playingVideoKey = null;
            battleVideoPlayRequested = false;
            battleVideoFrameReady = false;
            battleVideoCombatUnlocked = true;
            Debug.LogWarning("[DemonKnight] Battle video error: " + message);
            HideBattleVideoSurface();
            ApplyBackgroundArt();
        }

        void EnsureBattleVideoRenderTexture()
        {
            int w = Mathf.Max(640, videoRTWidth);
            int h = Mathf.Max(360, videoRTHeight);
            if (battleVideoRT != null && battleVideoRT.width == w && battleVideoRT.height == h)
            {
                if (!battleVideoRT.IsCreated())
                    battleVideoRT.Create();
                EnsureBattleVideoSprite(w, h);
                return;
            }

            if (battleVideoRT != null)
            {
                battleVideoRT.Release();
                Destroy(battleVideoRT);
            }

            battleVideoRT = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32)
            {
                name = "BattleVideoRT",
                antiAliasing = 1,
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            battleVideoRT.Create();
            EnsureBattleVideoSprite(w, h);
        }

        void EnsureBattleVideoSprite(int w, int h)
        {
            if (battleVideoFrame != null && battleVideoFrame.width == w && battleVideoFrame.height == h
                && battleVideoSprite != null)
            {
                if (battleVideoRenderer != null)
                    battleVideoRenderer.sprite = battleVideoSprite;
                return;
            }

            ReleaseBattleVideoSprite();
            battleVideoFrame = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = "BattleVideoFrame",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            Color32[] fill = new Color32[w * h];
            battleVideoFrame.SetPixels32(fill);
            battleVideoFrame.Apply(false, false);
            // Height 1 world unit so FitStillBackgroundToVideoPlane can cover-scale like the still.
            battleVideoSprite = Sprite.Create(
                battleVideoFrame,
                new Rect(0f, 0f, w, h),
                new Vector2(0.5f, 0.5f),
                h);
            battleVideoSprite.name = "BattleVideoSprite";
            if (battleVideoRenderer != null)
                battleVideoRenderer.sprite = battleVideoSprite;
        }

        void ReleaseBattleVideoSprite()
        {
            if (battleVideoSprite != null)
            {
                Destroy(battleVideoSprite);
                battleVideoSprite = null;
            }
            if (battleVideoFrame != null)
            {
                Destroy(battleVideoFrame);
                battleVideoFrame = null;
            }
        }

        void CopyBattleVideoFrame()
        {
            if (videoPlayer == null || battleVideoRT == null || battleVideoFrame == null) return;
            // Copy only while playing. isPrepared can be true before the first decoded frame,
            // and an empty RenderTexture would paint over the still.
            // tip: battle-moves-after-wave1 — a prepared player that stayed paused after Stop/Play
            // still needs Play() before the next wave can copy a frame.
            if (!videoPlayer.isPlaying)
            {
                if (battleVideoPlayRequested && videoPlayer.isPrepared)
                    videoPlayer.Play();
                return;
            }
            if (!battleVideoRT.IsCreated()) return;
            if (battleVideoFrame.width != battleVideoRT.width || battleVideoFrame.height != battleVideoRT.height)
                return;

            // ReadPixels is the reliable path: Graphics.CopyTexture from a video RT
            // is not supported on every GPU, and SpriteRenderer ignores _MainTex overrides
            // on Unity 6000.0.36+.
            RenderTexture prev = RenderTexture.active;
            RenderTexture.active = battleVideoRT;
            battleVideoFrame.ReadPixels(new Rect(0f, 0f, battleVideoRT.width, battleVideoRT.height), 0, 0, false);
            RenderTexture.active = prev;
            battleVideoFrame.Apply(false, false);

            // Reassign so SpriteRenderer picks up the copied pixels.
            if (battleVideoRenderer != null && battleVideoSprite != null)
                battleVideoRenderer.sprite = battleVideoSprite;

            // A copy while the player is actually playing is the first shown frame,
            // including a dark churchyard shot. The sprite starts fully transparent.
            if (!battleVideoFrameReady && videoPlayer.isPlaying)
            {
                battleVideoFrameReady = true;
                battleVideoCombatUnlocked = true;
                DimStillBehindVideo();
                if (!battleVideoLoggedFirstFrame)
                {
                    battleVideoLoggedFirstFrame = true;
                    Debug.Log("[DemonKnight] Battle video first frame");
                }
            }
        }

        /// <summary>Called if March waited and the first frame never arrived, so combat is not stuck.</summary>
        public void ReleaseBattleVideoStartGate()
        {
            battleVideoPlayRequested = false;
            battleVideoCombatUnlocked = true;
        }

        /// <summary>
        /// Next March must wait for a fresh first frame. Combat stays unlocked only after
        /// that wait finishes or times out.
        /// tip: battle-moves-after-wave1
        /// </summary>
        public void ArmBattleVideoStartGate()
        {
            battleVideoCombatUnlocked = false;
        }

        void BindBattleVideoTexture()
        {
            if (battleVideoRenderer == null) return;
            battleVideoRenderer.gameObject.SetActive(true);
            battleVideoRenderer.enabled = true;
            if (battleVideoSprite != null)
                battleVideoRenderer.sprite = battleVideoSprite;
            battleVideoRenderer.color = Color.white;
        }

        void HideBattleVideoSurface()
        {
            if (battleVideoRenderer != null)
                battleVideoRenderer.gameObject.SetActive(false);
        }

        void DimStillBehindVideo()
        {
            if (battleBackground != null)
                battleBackground.color = new Color(0.15f, 0.12f, 0.10f, 0.35f);
        }

        private VideoClip ResolveVideoClip()
        {
            // Architect Tab 3 assignment first (assign-only).
            try
            {
                var entry = SceneBackgroundApplier.Get(SceneBackgroundSlot.ChurchyardBattle);
                var arch = SceneBackgroundApplier.ResolveVideo(entry);
                if (arch != null) return arch;
            }
            catch { /* ignore */ }

            if (battleBackgroundVideo != null) return battleBackgroundVideo;

            if (!string.IsNullOrEmpty(videoResourcesPath))
            {
                var fromRes = Resources.Load<VideoClip>(videoResourcesPath);
                if (fromRes != null) return fromRes;
            }

            return null;
        }

        private static string ResolveStreamingVideoUrl()
        {
            string streaming = System.IO.Path.Combine(Application.streamingAssetsPath, "BattlefieldLoop.mp4");
            if (!System.IO.File.Exists(streaming)) return null;
            return "file://" + streaming.Replace("\\", "/");
        }

        private void EnsureVideoSurface(Transform arena)
        {
            Transform existing = arena.Find("BattleVideoBackground");
            GameObject surfaceGo;
            if (existing != null
                && existing.GetComponent<SpriteRenderer>() != null
                && existing.GetComponent<Canvas>() == null
                && existing.GetComponent<RawImage>() == null
                && existing.GetComponent<MeshRenderer>() == null)
            {
                surfaceGo = existing.gameObject;
            }
            else
            {
                if (existing != null)
                {
                    existing.gameObject.name = "BattleVideoBackground_retired";
                    existing.gameObject.SetActive(false);
                    Destroy(existing.gameObject);
                }

                // tip: fight-background-video — SpriteRenderer is what this 2D URP battle view already draws.
                surfaceGo = new GameObject("BattleVideoBackground", typeof(SpriteRenderer));
                surfaceGo.transform.SetParent(arena, false);
                surfaceGo.transform.localPosition = new Vector3(0f, 0.2f, 1.5f);
                surfaceGo.SetActive(false);
            }

            surfaceGo.transform.localRotation = Quaternion.identity;

            battleVideoRenderer = surfaceGo.GetComponent<SpriteRenderer>();
            battleVideoRenderer.sortingOrder = -19;
            battleVideoRenderer.color = Color.white;
            if (battleVideoSprite != null)
                battleVideoRenderer.sprite = battleVideoSprite;

            // tip: battle-bg-fullscreen — seed design 14×8; FitStillBackgroundToVideoPlane cover-scales to camera.
            // tip: fight-layout-on-video — remap formation slots once the video plane has real bounds.
            if (IsBattleArenaActive())
                FitBattleCamera();
            else
                FitStillBackgroundToVideoPlane();
        }

        public void ClearAllActors()
        {
            foreach (var kvp in activeActors)
            {
                if (kvp.Value != null)
                    Destroy(kvp.Value.gameObject);
            }
            activeActors.Clear();
        }

        /// <summary>
        /// Spawn/refresh visual tokens for ALL living units (not only the 6 combat frontliners).
        /// Each gets an HP bar + color block (portrait sprite when available).
        /// </summary>
        public void SyncFrontlineVisuals(
            List<CombatUnit> aliveHumans,
            List<CombatUnit> aliveDemons,
            Dictionary<string, Sprite> humanSprites)
        {
            if (this == null || !isActiveAndEnabled) return;

            ResolveArenaBindings();
            CleanupDeadActors();
            // tip: fix-battle-facing-apply — load Architect Flip prefs (SO + prefs belt) before spawn.
            // tip: fix-manual-facing-buttons — load designer Flip Good / Flip Evil prefs before spawn.
            UnitVisualActor.SyncFacingFromProfile();
            UnitVisualActor.ApplyFacingToAllLiveActors();

            // Prefab optional — runtime UnitVisualActor still builds HP bar + block.
            for (int i = 0; i < (aliveHumans?.Count ?? 0); i++)
            {
                CombatUnit u = aliveHumans[i];
                if (u == null || string.IsNullOrEmpty(u.unitID)) continue;
                if (activeActors.ContainsKey(u.unitID)) continue;

                UnitVisualActor actor = SpawnActor();
                // tip: stable-tab6-battle-sprites — Tab 6 class slot (static per Peasant/Warrior/Knight).
                // tip: battle-class-sprite-slots — never prefer church pew randomAvatar/bodySprite.
                Sprite art = ResolveBattleSprite(u.unitType, u.unitID);
                if (art == null && humanSprites != null
                    && humanSprites.TryGetValue(u.unitID, out Sprite fromLookup)
                    && fromLookup != null
                    && BattleGoodEvilSpritePoolApplier.IsBattlePoolSprite(fromLookup)
                    && !BattleGoodEvilSpritePoolApplier.IsForbiddenForBattle(fromLookup))
                {
                    art = fromLookup;
                }
                int slot = u.battleSlotIndex >= 0 ? u.battleSlotIndex : i;
                float scale = ResolveBattleSpriteScale(true, slot, u.unitType, art);
                // tip: fix-manual-facing-buttons — good LEFT slots; uses GoodFacingScaleX (Flip Good).
                actor.Initialize(u, art, CalculateSlotPosition(true, slot), isGoodSide: true, scale);
                activeActors[u.unitID] = actor;
            }

            for (int i = 0; i < (aliveDemons?.Count ?? 0); i++)
            {
                CombatUnit d = aliveDemons[i];
                if (d == null || string.IsNullOrEmpty(d.unitID)) continue;
                if (activeActors.ContainsKey(d.unitID)) continue;

                UnitVisualActor actor = SpawnActor();
                Sprite art = ResolveBattleSprite(d.unitType, d.unitID) ?? GetDemonSprite(d.unitType);
                // tip: fix-manual-facing-buttons — evil RIGHT slots; uses EvilFacingScaleX (Flip Evil).
                // Changing good facing never touches this path.
                int slot = d.battleSlotIndex >= 0 ? d.battleSlotIndex : i;
                if (slot >= StageLayoutProfile.EnemyBattleCount)
                    slot = i % StageLayoutProfile.EnemyBattleCount;
                float scale = ResolveBattleSpriteScale(false, slot, d.unitType, art);
                actor.Initialize(d, art, CalculateSlotPosition(false, slot), isGoodSide: false, scale);
                activeActors[d.unitID] = actor;
            }

            // tip: battle-zoom-out — refit after tokens spawn so large Tab 6 sprites stay uncropped.
            FitBattleCamera();
            SortBattleBackgroundPlanes();
        }

        /// <summary>
        /// Architect Tab 6 Good/Evil battle pools win when assigned; else CharacterDatabase.
        /// Soft-fails empty — demons still use GetDemonSprite fallback.
        /// tip: battle-class-sprite-slots — never returns church pew BODY/FACE art.
        /// </summary>
        static Sprite ResolveBattleSprite(UnitType type, string unitId = null)
        {
            try
            {
                Sprite fromArchitect = BattleGoodEvilSpritePoolApplier.ResolveBattleSprite(type, unitId);
                if (fromArchitect != null
                    && !BattleGoodEvilSpritePoolApplier.IsForbiddenForBattle(fromArchitect))
                    return fromArchitect;
            }
            catch { /* soft-fail */ }

            var db = CharacterDatabase.Load();
            Sprite fromDb = db != null ? db.GetBattleSprite(type) : null;
            if (fromDb != null && BattleGoodEvilSpritePoolApplier.IsForbiddenForBattle(fromDb))
                return null;
            return fromDb;
        }

        static float ResolveVisualScale(UnitType type)
        {
            var db = CharacterDatabase.Load();
            return db != null ? db.GetVisualScale(type) : 1f;
        }

        private UnitVisualActor SpawnActor()
        {
            if (unitActorPrefab != null)
                return Instantiate(unitActorPrefab, transform);
            var go = new GameObject("UnitVisualActor");
            go.transform.SetParent(transform, false);
            return go.AddComponent<UnitVisualActor>();
        }

        public void TriggerAttackVisual(CombatUnit attacker, CombatUnit target)
        {
            TriggerAttackLeap(attacker, target);
            TriggerHitVisual(target);
        }

        /// <summary>
        /// tip: battle-attack-leap — attacker sprite leaps toward the directed unit. Miss / block / heal do not call this.
        /// Combat does not wait for the leap or for a Tab 7 hold.
        /// </summary>
        public void TriggerAttackLeap(CombatUnit attacker, CombatUnit target)
        {
            if (this == null || attacker == null || target == null) return;
            // tip: battle-moves-after-wave1 — later waves still leap even if a stale
            // visualizer enable flag lagged behind the reactivated arena.
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
            var atk = ResolveActor(attacker);
            var def = ResolveActor(target);
            if (atk != null && def != null)
                atk.PlayAttackLunge(def.transform.position);
        }

        /// <summary>Hit flash / Tab 7 Get Hit on the unit that was struck. Empty Get Hit falls back to Defend.</summary>
        public void TriggerHitVisual(CombatUnit target)
        {
            if (this == null || target == null) return;
            // tip: peasant-hit-victory — enemy connecting hits still reach Peasant actors.
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
            var def = ResolveActor(target);
            if (def != null)
                def.PlayHitFlash();
        }

        /// <summary>Dice Block stance: Tab 7 defend slot, no attack lunge.</summary>
        public void TriggerDefendVisual(CombatUnit defender)
        {
            if (this == null || defender == null) return;
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
            var actor = ResolveActor(defender);
            if (actor != null)
                actor.PlayDefendStance();
        }

        /// <summary>
        /// tip: peasant-hit-victory — unitID lookup first; if a Peasant id miss occurs,
        /// scan live actors by bound CombatUnit so the enemy hit still plays Get Hit.
        /// </summary>
        UnitVisualActor ResolveActor(CombatUnit unit)
        {
            if (unit == null) return null;
            if (!string.IsNullOrEmpty(unit.unitID)
                && activeActors.TryGetValue(unit.unitID, out var byId)
                && byId != null)
                return byId;
            foreach (var kvp in activeActors)
            {
                var actor = kvp.Value;
                if (actor == null || actor.boundUnit == null) continue;
                if (ReferenceEquals(actor.boundUnit, unit))
                    return actor;
                if (!string.IsNullOrEmpty(unit.unitID)
                    && string.Equals(actor.boundUnit.unitID, unit.unitID, System.StringComparison.Ordinal))
                    return actor;
            }
            return null;
        }

        /// <summary>Miss face beat. Combat does not wait on this flash.</summary>
        public void TriggerMissVisual(CombatUnit actorUnit)
        {
            if (this == null || actorUnit == null) return;
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
            var actor = ResolveActor(actorUnit);
            if (actor != null)
                actor.PlayMissBeat();
        }

        /// <summary>Heal face beat. Tab 7 heal slot if authored; popup still shows +N.</summary>
        public void TriggerHealVisual(CombatUnit healer)
        {
            if (this == null || healer == null) return;
            if (!isActiveAndEnabled)
                gameObject.SetActive(true);
            var actor = ResolveActor(healer);
            if (actor != null)
                actor.PlayHealBeat();
        }

        /// <summary>Phase 4 — ensure Churchyard arena has a parallax controller.</summary>
        public void EnsureParallaxHost()
        {
            StageParallaxController.EnsureOnStageRoots();
            if (arenaRoot != null)
            {
                if (arenaRoot.GetComponent<StageParallaxController>() == null)
                    arenaRoot.gameObject.AddComponent<StageParallaxController>();
            }
        }

        public void SpawnPopup(CombatUnit targetUnit, string text, Color color)
        {
            if (this == null || !isActiveAndEnabled) return;
            // tip: scout-sell-battle-pews — unit status (fallen / attack / dodged) on battle display.
            try { BattleCombatLegendHUD.Ensure()?.NotifyUnitStatus(targetUnit, text, color); }
            catch { /* soft */ }
            if (combatTextPrefab == null || targetUnit == null) return;
            if (activeActors.TryGetValue(targetUnit.unitID, out var actor) && actor != null)
            {
                FloatingCombatText popup = Instantiate(combatTextPrefab, actor.transform.position, Quaternion.identity);
                popup.Setup(text, color);
            }
        }

        bool IsBattleArenaActive()
        {
            var loop = GameLoopManager.Instance;
            if (loop != null && loop.battlefieldArenaObj != null)
                return loop.battlefieldArenaObj.activeInHierarchy;
            return arenaRoot != null && arenaRoot.gameObject.activeInHierarchy;
        }

        void TickBattleCamera()
        {
            if (IsBattleArenaActive())
            {
                Camera cam = Camera.main;
                float aspect = cam != null ? cam.aspect : 0f;
                if (!battleCameraHeld
                    || lastFitActorCount != activeActors.Count
                    || Mathf.Abs(aspect - lastFitAspect) > 0.01f)
                {
                    FitBattleCamera();
                }
            }
            else if (battleCameraHeld)
            {
                RestoreTownCamera();
            }
        }

        /// <summary>
        /// tip: battle-zoom-out — zoom the rainy churchyard camera out so every living
        /// player and enemy token, both FRONT and BACK rows, and the full background
        /// stay on screen. Attack leap distance is unchanged.
        /// </summary>
        public void FitBattleCamera()
        {
            Camera cam = Camera.main;
            if (cam == null) return;

            CaptureTownCamera(cam);

            cam.orthographic = true;
            if (!IsFinite(cam.orthographicSize) || cam.orthographicSize > BattleCameraMaxOrthoSize
                || cam.orthographicSize < 0.01f)
                cam.orthographicSize = BattleCameraMinOrthoSize;
            if (!IsFiniteNearOrigin(cam.transform.position))
                cam.transform.position = new Vector3(0f, 0f, -10f);
            // Two passes: camera recenters on the formation, the video covers that camera
            // while staying on the layout origin, then slots remap onto the resized video.
            for (int pass = 0; pass < 2; pass++)
            {
                Bounds world = ComputeBattleWorldBounds();
                if (!BoundsAreFiniteNearOrigin(world))
                    world = new Bounds(BattleLayoutOrigin(), new Vector3(BattleVideoPlaneWidth, BattleVideoPlaneHeight, 0.1f));
                float aspect = cam.aspect;
                if (!IsFinite(aspect) || aspect < 0.01f) aspect = 1f;
                aspect = Mathf.Max(0.01f, aspect);
                float halfW = world.extents.x + BattleEdgePad;
                float halfH = world.extents.y + BattleEdgePad + BattleLeapHopPad;
                if (!IsFinite(halfW) || halfW < 0.01f) halfW = BattleVideoPlaneWidth * 0.5f;
                if (!IsFinite(halfH) || halfH < 0.01f) halfH = BattleVideoPlaneHeight * 0.5f;
                float sizeFromH = halfH;
                float sizeFromW = halfW / aspect;
                float fitted = Mathf.Max(sizeFromH, sizeFromW);
                // Always zoom out from the classic 5 crop; never zoom in during battle.
                float size = Mathf.Max(fitted, BattleCameraMinOrthoSize);
                if (battleCameraHeld && IsFinite(cam.orthographicSize))
                    size = Mathf.Max(size, cam.orthographicSize);
                size = Mathf.Clamp(size, BattleCameraMinOrthoSize, BattleCameraMaxOrthoSize);

                Vector3 pos = cam.transform.position;
                pos.x = world.center.x;
                pos.y = world.center.y;
                if (Mathf.Abs(pos.z) < 0.01f) pos.z = -10f;
                if (!IsFiniteNearOrigin(pos))
                    pos = new Vector3(0f, 0f, -10f);
                cam.transform.position = pos;
                cam.orthographicSize = size;
                battleCameraHeld = true;
                lastFitAspect = aspect;
                lastFitActorCount = activeActors.Count;

                // Cover-scale still + video so the churchyard BG fills the recentered camera.
                // Layout origin stays the plane center, then formation slots remap onto the video.
                FitStillBackgroundToVideoPlane();
                PlaceFormationActorsOnVideo();
            }
        }

        void CaptureTownCamera(Camera cam)
        {
            if (townCameraCaptured || cam == null) return;
            townOrthoSize = cam.orthographicSize;
            townCameraPos = cam.transform.position;
            townCameraOrtho = cam.orthographic;
            townCameraCaptured = true;
        }

        void RestoreTownCamera()
        {
            if (!battleCameraHeld && !townCameraCaptured) return;
            Camera cam = Camera.main;
            if (cam != null && townCameraCaptured)
            {
                cam.orthographic = townCameraOrtho;
                cam.orthographicSize = townOrthoSize;
                cam.transform.position = townCameraPos;
            }
            battleCameraHeld = false;
            lastFitAspect = -1f;
            lastFitActorCount = -1;
        }

        Bounds ComputeBattleWorldBounds()
        {
            bool any = false;
            Bounds bounds = new Bounds(Vector3.zero, Vector3.zero);

            void EncapsulatePoint(Vector3 p, float halfW, float above, float below)
            {
                var b = new Bounds(p, Vector3.zero);
                b.Encapsulate(p + new Vector3(-halfW, -below, 0f));
                b.Encapsulate(p + new Vector3(halfW, above, 0f));
                if (!any)
                {
                    bounds = b;
                    any = true;
                }
                else bounds.Encapsulate(b);
            }

            // Full formation: 48 good LEFT + 20 evil RIGHT, FRONT and BACK rows.
            // Pads follow the video plane so scaled sprites stay inside the camera.
            float padMul = BattlePlaneScaleMul();
            for (int i = 0; i < StageLayoutProfile.PlayerBattleCount; i++)
            {
                Vector3 p = CalculateSlotPosition(true, i);
                if (!IsFiniteNearOrigin(p)) continue;
                EncapsulatePoint(p, BattleUnitHalfWidth * padMul, BattleUnitAbove * padMul, BattleUnitBelow * padMul);
            }
            for (int i = 0; i < StageLayoutProfile.EnemyBattleCount; i++)
            {
                Vector3 p = CalculateSlotPosition(false, i);
                if (!IsFiniteNearOrigin(p)) continue;
                EncapsulatePoint(p, BattleUnitHalfWidth * padMul, BattleUnitAbove * padMul, BattleUnitBelow * padMul);
            }

            foreach (var kvp in activeActors)
            {
                UnitVisualActor actor = kvp.Value;
                if (actor == null) continue;
                var renderers = actor.GetComponentsInChildren<SpriteRenderer>(true);
                bool drew = false;
                for (int r = 0; r < renderers.Length; r++)
                {
                    SpriteRenderer sr = renderers[r];
                    if (sr == null || !sr.enabled) continue;
                    // tip: battle-world-bounds — never read bounds on a NaN/Inf/extreme renderer.
                    if (!TryGetFiniteRendererBounds(sr, out Bounds rb)) continue;
                    if (!drew)
                    {
                        if (!any)
                        {
                            bounds = rb;
                            any = true;
                        }
                        else bounds.Encapsulate(rb);
                        drew = true;
                    }
                    else bounds.Encapsulate(rb);
                }
                Vector3 actorPos = actor.transform.position;
                if (!IsFiniteNearOrigin(actorPos)) continue;
                Vector3 hp = actorPos + new Vector3(0f, BattleUnitAbove, 0f);
                if (!IsFiniteNearOrigin(hp)) continue;
                if (!any)
                {
                    bounds = new Bounds(hp, Vector3.zero);
                    any = true;
                }
                else bounds.Encapsulate(hp);
            }

            if (!any || !BoundsAreFiniteNearOrigin(bounds))
            {
                bounds = new Bounds(BattleLayoutOrigin(), new Vector3(BattleVideoPlaneWidth, BattleVideoPlaneHeight, 0.1f));
            }

            return bounds;
        }

        static bool IsFinite(float v) => !float.IsNaN(v) && !float.IsInfinity(v);

        static bool IsFiniteNearOrigin(Vector3 v)
        {
            return IsFinite(v.x) && IsFinite(v.y) && IsFinite(v.z)
                && Mathf.Abs(v.x) <= BattleWorldNearOrigin
                && Mathf.Abs(v.y) <= BattleWorldNearOrigin
                && Mathf.Abs(v.z) <= BattleWorldNearOrigin;
        }

        static bool BoundsAreFiniteNearOrigin(Bounds b)
        {
            if (!IsFiniteNearOrigin(b.center) || !IsFiniteNearOrigin(b.min) || !IsFiniteNearOrigin(b.max))
                return false;
            Vector3 size = b.size;
            return IsFinite(size.x) && IsFinite(size.y) && IsFinite(size.z)
                && size.x <= BattleRendererMaxExtent * 2f
                && size.y <= BattleRendererMaxExtent * 2f;
        }

        static bool TransformLooksFinite(Transform t)
        {
            if (t == null) return false;
            if (!IsFiniteNearOrigin(t.position)) return false;
            Vector3 s = t.lossyScale;
            if (!IsFinite(s.x) || !IsFinite(s.y) || !IsFinite(s.z)) return false;
            // Zero scale also trips Invalid worldAABB.
            if (Mathf.Abs(s.x) < 1e-5f || Mathf.Abs(s.y) < 1e-5f) return false;
            if (Mathf.Abs(s.x) > BattleRendererMaxExtent
                || Mathf.Abs(s.y) > BattleRendererMaxExtent
                || Mathf.Abs(s.z) > BattleRendererMaxExtent)
                return false;
            return true;
        }

        /// <summary>
        /// Read renderer world bounds only when the transform is finite and near the origin.
        /// tip: battle-world-bounds
        /// </summary>
        static bool TryGetFiniteRendererBounds(Renderer r, out Bounds bounds)
        {
            bounds = default;
            if (r == null || !TransformLooksFinite(r.transform)) return false;
            // Parent chain can still throw the renderer far from origin.
            Transform walk = r.transform.parent;
            int hops = 0;
            while (walk != null && hops++ < 8)
            {
                if (!IsFiniteNearOrigin(walk.position)) return false;
                Vector3 ps = walk.lossyScale;
                if (!IsFinite(ps.x) || !IsFinite(ps.y) || !IsFinite(ps.z)) return false;
                walk = walk.parent;
            }

            bounds = r.bounds;
            return BoundsAreFiniteNearOrigin(bounds);
        }

        static float ClampFiniteScale(float value, float min, float max)
        {
            if (!IsFinite(value) || value <= 0f) return Mathf.Max(min, 1f);
            return Mathf.Clamp(value, min, max);
        }

        private Vector3 CalculateSlotPosition(bool isPlayer, int index)
        {
            // tip: fix-battle-ground-layout — StageLayoutProfile 48 good LEFT / 20 evil RIGHT (aisle-outward).
            // tip: fight-layout-on-video — the unit's formation slot is a point on the 14×8
            // background. Map that point onto the fight video. Do not use church pew seats.
            // Player slots stay west. Front row stays east of the back rows, toward the enemy.
            Vector2 layout = ReadFormationLayoutPosition(isPlayer, index);
            if (!IsFinite(layout.x) || !IsFinite(layout.y))
            {
                layout = StageLayoutProfile.BattleWorldPos(
                    index, isPlayer, aisleGap: 1.15f, seatGap: rowSpacing > 0.2f ? rowSpacing : 1.05f,
                    depthGap: colOffset > 0.2f ? colOffset * 0.7f : 0.85f);
            }
            return MapFormationLayoutToVideo(layout.x, layout.y);
        }

        static Vector3 ScaleBattlePoint(float x, float y)
        {
            // Kept so older tip markers still resolve. Fight placement maps layout onto the video.
            return new Vector3(x * BattleSceneScale, y * BattleSceneScale, 0f);
        }

        private Sprite GetDemonSprite(UnitType type)
        {
            if (type.ToString().StartsWith("Boss")) return bossSprite != null ? bossSprite : dreadLordSprite;
            if (type == UnitType.DemonDreadLord) return dreadLordSprite;
            if (type == UnitType.DemonHellhound) return hellhoundSprite;
            return impSprite;
        }

        private void CleanupDeadActors()
        {
            List<string> toRemove = new List<string>();
            foreach (var kvp in activeActors)
            {
                if (kvp.Value == null)
                {
                    toRemove.Add(kvp.Key);
                    continue;
                }

                if (kvp.Value.boundUnit == null || !kvp.Value.boundUnit.IsAlive)
                    toRemove.Add(kvp.Key);
            }

            foreach (string k in toRemove)
                activeActors.Remove(k);
        }
    }
}
