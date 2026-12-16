// tip: tab7-vfxduration-cs1061 — CombatTimelineKeyframe.vfxDuration; SoftPromote Persist untouched.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    /// <summary>
    /// Plays Architect Tab 7 combat presentation timelines on a live battle actor.
    /// tip: architect-tab7-combat-timeline — SoftPromote Persist untouched.
    /// </summary>
    public class CombatPresentationPlayer : MonoBehaviour
    {
        static UnitCombatPresentationProfile cachedProfile;
        static int cachedFrame = -1;

        AudioSource audioSource;
        Coroutine playRoutine;

        public static UnitCombatPresentationProfile Profile
        {
            get
            {
                if (cachedProfile == null || cachedProfile.isRuntimeStandIn || cachedFrame != Time.frameCount)
                {
                    cachedProfile = UnitCombatPresentationProfile.Load();
                    cachedFrame = Time.frameCount;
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
            var slot = profile.FindSlot(unitType, slotId);
            if (slot == null || !slot.HasContent) return null;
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
            if (slot == null || !gameObject.activeInHierarchy) return;
            if (playRoutine != null) StopCoroutine(playRoutine);
            playRoutine = StartCoroutine(PlayRoutine(slot, lungeTarget));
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

            // Optional procedural lunge when attacking toward a target and no anim keys drive motion.
            bool hasAnim = false;
            for (int i = 0; i < keys.Count; i++)
            {
                if (keys[i].track == CombatTimelineTrack.Animation) { hasAnim = true; break; }
            }
            if (lungeTarget.HasValue && !hasAnim)
            {
                var actor = GetComponent<UnitVisualActor>();
                if (actor != null)
                    StartCoroutine(actor.PlayProceduralLungeOnly(lungeTarget.Value));
            }

            float t = 0f;
            int next = 0;
            float duration = Mathf.Max(0.05f, slot.durationSec);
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

            playRoutine = null;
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

            if (key.customClip != null && key.customClip.FrameCount > 0)
            {
                // Bind as a one-shot Attack override when frames authored on the key.
                var binding = new SpriteCombatAnimBinding
                {
                    attackClip = key.customClip,
                    defendClip = key.customClip
                };
                anim.BindSpriteCombatAnims(binding);
                anim.Play(MapState(key.animStateName));
                return;
            }

            anim.Play(MapState(key.animStateName));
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
