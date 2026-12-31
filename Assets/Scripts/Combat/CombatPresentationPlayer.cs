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
// tip: veteran-stars — each survived wave adds one ★, uncapped; SoftPromote Persist untouched.
// tip: battle-zoom-out — churchyard camera frames every FRONT/BACK unit and the full background; SoftPromote Persist untouched.
// tip: thief-hud-march — parish thief readout sits under the HUD so March to War stays clickable; SoftPromote Persist untouched.
// tip: tab8-playlist-object — qualify UnityEngine.Object in GameDataTypes playlist runtime (CS0104); SoftPromote Persist untouched.
// tip: tab8-playlist-land — GameDataTypes carries SomersetAudioSettings and MusicPlaylistPlayer so stale Force Sync still compiles; SoftPromote Persist untouched.
// tip: tab8-playlist — Tab 7 SFX respects the Sound toggle; SoftPromote Persist untouched.
// tip: tab7-battle-custom-frames — battle plays Tab 7 only when the resolved slot has custom frames; SoftPromote Persist untouched.
// tip: tab7-stringcomparison-land — Force Sync must land CombatPresentationPlayer using System / System.StringComparison; SoftPromote Persist untouched.
// tip: tab7-stringcomparison-cs0103 — CombatPresentationPlayer using System for StringComparison; SoftPromote Persist untouched.
// tip: tab7-action1-battle — Action 1 aliases + Tab 7 custom frames beat Tab 6 Attack clips; SoftPromote Persist untouched.
// tip: fix-gamedatatypes-else — GameDataTypes recruit-card else CS8641; SoftPromote Persist untouched.
// tip: row-attack-defense — Force Sync companion; SoftPromote Persist untouched.
// tip: tab7-play-basic-attack — play Peasant basic_attack_1 custom frames through hold duration; SoftPromote Persist untouched.
// tip: rivalry-highlight — CombatPresentationPlayer companion; SoftPromote Persist untouched.
// tip: battle-attack-leap — UnitVisualActor owns the short attack leap; this player does not add a second lunge; SoftPromote Persist untouched.
// tip: tab7-fps-time-grid — slot animator FPS + per-frame hold seconds; SoftPromote Persist untouched.
// tip: tab7-vfxduration-cs1061 — CombatTimelineKeyframe.vfxDuration; SoftPromote Persist untouched.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Plays Architect Tab 7 combat presentation timelines on a live battle actor.
    /// tip: architect-tab7-combat-timeline — SoftPromote Persist untouched.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class CombatPresentationPlayer : MonoBehaviour
    {
        static UnitCombatPresentationProfile cachedProfile;
        static int cachedFrame = -1;
        static bool warnedStandIn;

        AudioSource audioSource;
        Coroutine playRoutine;
        // tip: tab7-fps-time-grid — drive custom frames from slot animator FPS / per-frame holds.
        bool holdDrive;
        CombatTimelineKeyframe holdKey;
        float holdStart;
        float holdFps = 8f;
        bool holdLoop;

        public static UnitCombatPresentationProfile Profile
        {
            get
            {
                if (cachedProfile == null || cachedProfile.isRuntimeStandIn || cachedFrame != Time.frameCount)
                {
                    cachedProfile = UnitCombatPresentationProfile.Load();
                    cachedFrame = Time.frameCount;
                    if (cachedProfile != null && cachedProfile.isRuntimeStandIn && !warnedStandIn)
                    {
                        warnedStandIn = true;
                        Debug.LogWarning(
                            "[DemonKnight] Tab 7 UnitCombatPresentationProfile missing or untyped — battle is using an empty stand-in. Open Architect Tab 7 and Save.");
                    }
                }
                return cachedProfile;
            }
        }

        public static void InvalidateCache()
        {
            cachedProfile = null;
            cachedFrame = -1;
        }

        public static CombatPresentationPlayer EnsureOn(GameObject go)
        {
            if (go == null) return null;
            var p = go.GetComponent<CombatPresentationPlayer>();
            if (p == null) p = go.AddComponent<CombatPresentationPlayer>();
            return p;
        }

        /// <summary>
        /// Resolve slot for unit + id. Returns null when empty / missing (caller falls back).
        /// </summary>
        public static CombatPresentationSlot ResolveSlot(UnitType unitType, string slotId)
        {
            var profile = Profile;
            if (profile == null) return null;
            CombatPresentationSlot slot;
            if (string.Equals(slotId, CombatPresentationSlots.BasicAttack1, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(slotId, CombatPresentationSlots.Action1, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(slotId, "action1", System.StringComparison.OrdinalIgnoreCase))
                slot = profile.FindAttackSlot(unitType);
            else if (string.Equals(slotId, CombatPresentationSlots.GetHit, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(slotId, "gethit", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(slotId, "Get Hit", System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(slotId, "hit", System.StringComparison.OrdinalIgnoreCase))
                // tip: peasant-hit-victory — Peasant Get Hit frames under get_hit / Get Hit / Hit still play.
                slot = profile.FindGetHitSlot(unitType);
            else
                slot = profile.FindSlot(unitType, slotId);
            if (slot == null || !slot.HasContent) return null;
            slot.RematerializeFromPaths();
            // tip: tab7-battle-custom-frames — keys without sprites are not a Tab 7 battle clip.
            // Returning them locked the body and skipped Tab 6 Attack, so battle looked frozen.
            if (!slot.HasCustomAnimFrames) return null;
            return slot;
        }

        /// <summary>
        /// Try play authored slot. Returns false when no authored content — caller should fall back.
        /// </summary>
        public bool TryPlaySlot(UnitType unitType, string slotId, Vector3? lungeTarget = null)
        {
            var slot = ResolveSlot(unitType, slotId);
            if (slot == null) return false;
            PlaySlot(slot, lungeTarget);
            return true;
        }

        public void PlaySlot(CombatPresentationSlot slot, Vector3? lungeTarget = null)
        {
            if (slot == null) return;
            if (!gameObject.activeSelf)
                gameObject.SetActive(true);
            if (!gameObject.activeInHierarchy) return;
            StopPlaybackAndUnlock();
            playRoutine = StartCoroutine(PlayRoutine(slot, lungeTarget));
        }

        /// <summary>
        /// Stop a Tab 7 hold and unlock the body so the next wave / next slot can paint.
        /// tip: battle-moves-after-wave1
        /// </summary>
        public void StopPlaybackAndUnlock()
        {
            if (playRoutine != null)
            {
                StopCoroutine(playRoutine);
                playRoutine = null;
            }
            holdDrive = false;
            holdKey = null;
            activePlaySlot = null;
            var anim = GetComponent<ModularSpriteAnimator>();
            anim?.LockBodySprite(false);
        }

        IEnumerator PlayRoutine(CombatPresentationSlot slot, Vector3? lungeTarget)
        {
            slot.EnsureLists();
            slot.RematerializeFromPaths();

            var keys = new List<CombatTimelineKeyframe>(slot.keyframes.Count);
            for (int i = 0; i < slot.keyframes.Count; i++)
            {
                if (slot.keyframes[i] != null)
                    keys.Add(slot.keyframes[i]);
            }
            keys.Sort((a, b) => a.timeSec.CompareTo(b.timeSec));

            // tip: battle-attack-leap — UnitVisualActor.PlayAttackLunge already leaps. Do not start a second lunge here.
            // lungeTarget stays on the API so older callers still compile.

            float t = 0f;
            int next = 0;
            // Keep the timeline alive through custom frame holds, not only Duration.
            float duration = slot.ResolvePlayDurationSec();
            activePlaySlot = slot;
            var animLock = GetComponent<ModularSpriteAnimator>();
            // Tab 7 owns the body for this slot so Tab 6 Attack / idle clips cannot overwrite frames.
            animLock?.LockBodySprite(true);
            while (t < duration || next < keys.Count)
            {
                while (next < keys.Count && keys[next].timeSec <= t + 0.0001f)
                {
                    FireKey(keys[next]);
                    next++;
                }
                if (next >= keys.Count && t >= duration)
                    break;
                t += Time.deltaTime;
                yield return null;
            }

            holdDrive = false;
            playRoutine = null;
            if (animLock != null)
            {
                animLock.LockBodySprite(false);
                // Restore Tab 6 idle first, then rebind Tab 6 Attack/Defend from that body sprite.
                animLock.Play(ModularSpriteAnimator.AnimState.Idle);
                var actor = GetComponent<UnitVisualActor>();
                if (actor != null && actor.spriteRenderer != null)
                    animLock.TryBindCombatAnimsFromSprite(actor.spriteRenderer.sprite);
            }
        }

        CombatPresentationSlot activePlaySlot;

        void LateUpdate()
        {
            if (!holdDrive || holdKey == null) return;
            holdKey.EnsureLists();
            int idx = holdKey.ResolveFrameIndex(Time.time - holdStart, holdFps, holdLoop);
            Sprite sp = holdKey.customClip != null ? holdKey.customClip.FrameAt(idx) : null;
            if (sp == null) return;
            var actor = GetComponent<UnitVisualActor>();
            if (actor != null && actor.spriteRenderer != null)
            {
                actor.spriteRenderer.sprite = sp;
                actor.spriteRenderer.enabled = true;
            }
        }

        void FireKey(CombatTimelineKeyframe key)
        {
            if (key == null) return;
            key.EnsureLists();
            key.RematerializeFromPaths();

            switch (key.track)
            {
                case CombatTimelineTrack.Animation:
                    FireAnim(key);
                    break;
                case CombatTimelineTrack.Sound:
                    FireSound(key);
                    break;
                case CombatTimelineTrack.Effect:
                    FireVfx(key);
                    break;
            }
        }

        void FireAnim(CombatTimelineKeyframe key)
        {
            var anim = GetComponent<ModularSpriteAnimator>()
                       ?? ModularSpriteAnimator.EnsureOn(gameObject);
            if (anim == null) return;

            bool hasSprite = false;
            if (key.customClip != null && key.customClip.frames != null)
            {
                for (int i = 0; i < key.customClip.frames.Count; i++)
                    if (key.customClip.frames[i] != null) { hasSprite = true; break; }
            }
            if (hasSprite)
            {
                float fps = activePlaySlot != null ? activePlaySlot.animatorFps : 8f;
                key.customClip.framesPerSecond = Mathf.Max(1f, fps);
                // Do not BindSpriteCombatAnims — that would replace Tab 6 clips.
                // CombatPresentationPlayer LateUpdate paints Tab 7 frames while the body is locked.
                anim.LockBodySprite(true);
                holdKey = key;
                holdStart = Time.time;
                holdFps = Mathf.Max(1f, fps);
                holdLoop = key.customClip.loop;
                holdDrive = true;
                int idx = key.ResolveFrameIndex(0f, holdFps, holdLoop);
                Sprite first = key.customClip.FrameAt(idx);
                var actor = GetComponent<UnitVisualActor>();
                if (first != null && actor != null && actor.spriteRenderer != null)
                {
                    actor.spriteRenderer.sprite = first;
                    actor.spriteRenderer.enabled = true;
                }
                return;
            }

            // Slot has keys but this anim key has no custom sprites — keep Tab 7 lock.
            // Tab 6 Attack is fallback only when the whole slot is empty (TryPlaySlot false).
            holdDrive = false;
            anim.LockBodySprite(true);
        }

        static ModularSpriteAnimator.AnimState MapState(string name)
        {
            if (string.IsNullOrEmpty(name)) return ModularSpriteAnimator.AnimState.Attack;
            if (string.Equals(name, SpriteAnimClip.Idle, System.StringComparison.OrdinalIgnoreCase))
                return ModularSpriteAnimator.AnimState.Idle;
            if (string.Equals(name, SpriteAnimClip.Hit, System.StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, SpriteAnimClip.Defend, System.StringComparison.OrdinalIgnoreCase))
                return ModularSpriteAnimator.AnimState.Hit;
            if (string.Equals(name, SpriteAnimClip.Death, System.StringComparison.OrdinalIgnoreCase))
                return ModularSpriteAnimator.AnimState.Death;
            return ModularSpriteAnimator.AnimState.Attack;
        }

        void FireSound(CombatTimelineKeyframe key)
        {
            if (key.audioClip == null) return;
            SomersetAudioSettings.EnsureLoaded();
            if (!SomersetAudioSettings.SoundEnabled) return;
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }
            audioSource.PlayOneShot(key.audioClip, Mathf.Clamp01(key.audioVolume));
        }

        void FireVfx(CombatTimelineKeyframe key)
        {
            if (key.vfxPrefab == null) return;
            var go = Instantiate(key.vfxPrefab, transform.position + key.vfxLocalOffset, Quaternion.identity);
            go.transform.SetParent(transform, true);
            float life = Mathf.Max(0.05f, key.vfxDuration);
            Destroy(go, life);
        }
    }
}
