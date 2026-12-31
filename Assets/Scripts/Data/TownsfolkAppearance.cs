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
// tip: architect-ui-playmode-apply — Force Delete must never wipe TownsfolkAppearance; GameDataTypes and TownsfolkVisualApplier CS0246 if this type file is gone.
using System;
using UnityEngine;

namespace ArthurianAutobattler
{
    public enum TownsfolkPose : byte
    {
        ArmsCrossed = 0,
        HandsOnKnees = 1,
        LeaningForward = 2,
        HoldingProp = 3
    }

    /// <summary>
    /// Deterministic modular look for a pew townsfolk. Indices resolve through
    /// <see cref="ModularSpriteLibrary"/> so pew seats and dossier portraits match.
    /// </summary>
    [Serializable]
    public class TownsfolkAppearance
    {
        public const int SkinToneCount = 6;
        public const int HairColorCount = 5;
        public const int PoseCount = 4;
        public const int OutfitSlotCount = 6; // 0–1 Peasant, 2–3 Warrior, 4–5 Knight

        public UnitType tier;
        public int seed;
        public int skinToneIndex;
        public int hairColorIndex;
        public int poseIndex;
        public int outfitIndex;
        public int headIndex;
        public int propIndex;

        public TownsfolkPose Pose => (TownsfolkPose)Mathf.Clamp(poseIndex, 0, PoseCount - 1);
        public bool HoldsProp => Pose == TownsfolkPose.HoldingProp && propIndex > 0;

        /// <summary>Fair, Warm Tan, Olive/Bronze, Rich Brown, Deep Umber, Ashen/Pale.</summary>
        public static readonly Color[] SkinTones =
        {
            new Color(0.96f, 0.82f, 0.70f, 1f), // Fair
            new Color(0.88f, 0.68f, 0.48f, 1f), // Warm Tan
            new Color(0.72f, 0.55f, 0.38f, 1f), // Olive/Bronze
            new Color(0.48f, 0.32f, 0.22f, 1f), // Rich Brown
            new Color(0.30f, 0.20f, 0.14f, 1f), // Deep Umber
            new Color(0.86f, 0.86f, 0.90f, 1f), // Ashen/Pale
        };

        /// <summary>Raven Black, Chestnut Brown, Auburn, Flaxen Gold, Weathered Gray.</summary>
        public static readonly Color[] HairColors =
        {
            new Color(0.10f, 0.09f, 0.10f, 1f), // Raven Black
            new Color(0.42f, 0.26f, 0.14f, 1f), // Chestnut Brown
            new Color(0.62f, 0.28f, 0.16f, 1f), // Auburn
            new Color(0.86f, 0.72f, 0.38f, 1f), // Flaxen Gold
            new Color(0.62f, 0.62f, 0.64f, 1f), // Weathered Gray
        };

        public Color SkinColor => SkinTones[Mathf.Clamp(skinToneIndex, 0, SkinToneCount - 1)];
        public Color HairColor => HairColors[Mathf.Clamp(hairColorIndex, 0, HairColorCount - 1)];

        /// <summary>±2px horizontal jitter for natural pew crowding (deterministic).</summary>
        public float PewJitterX
        {
            get
            {
                // Map seed into [-2, +2] pixels.
                int h = seed ^ (pewSeatSalt * 73856093);
                float t = ((h & 0xFFFF) / 65535f) * 2f - 1f;
                return t * 2f;
            }
        }

        [NonSerialized] int pewSeatSalt;

        public void BindSeatSalt(int pewSeatIndex) => pewSeatSalt = pewSeatIndex;

        public static int HashSeed(string unitId, int pewSeat)
        {
            unchecked
            {
                int h = 17;
                if (!string.IsNullOrEmpty(unitId))
                {
                    for (int i = 0; i < unitId.Length; i++)
                        h = h * 31 + unitId[i];
                }
                h = h * 397 + pewSeat;
                return h == 0 ? 1 : h;
            }
        }

        /// <summary>
        /// Build a unique-but-stable look for this unit id / seat / tier.
        /// Cross-tier outfits ~20%. Helmets weighted for Warrior/Knight.
        /// </summary>
        public static TownsfolkAppearance Generate(
            UnitType tier,
            string unitId,
            int pewSeat,
            ModularSpriteLibrary library = null)
        {
            int seed = HashSeed(unitId, pewSeat);
            var rng = new System.Random(seed);
            var a = new TownsfolkAppearance
            {
                tier = tier,
                seed = seed,
                skinToneIndex = rng.Next(0, SkinToneCount),
                hairColorIndex = rng.Next(0, HairColorCount),
                poseIndex = rng.Next(0, PoseCount)
            };
            a.BindSeatSalt(pewSeat);

            // Single-sprite runtime — Outfit/Head/Prop indices unused (kept 0 for save compat).
            a.outfitIndex = 0;
            a.headIndex = 0;
            a.propIndex = 0;

            return a;
        }

        static int RollOutfitIndex(UnitType tier, System.Random rng)
        {
            int bandStart = tier switch
            {
                UnitType.Warrior => 2,
                UnitType.Knight => 4,
                _ => 0
            };

            // ~20% cross-tier mix for town variety.
            if (rng.NextDouble() < 0.20)
                return rng.Next(0, OutfitSlotCount);

            return bandStart + rng.Next(0, 2);
        }

        static int RollHeadIndex(UnitType tier, System.Random rng, ModularSpriteLibrary library)
        {
            int count = library != null ? library.HeadCount : 6;
            if (count <= 0) return 0;

            // Prefer helmets (non-hair) for Warrior/Knight.
            bool preferHelm = tier == UnitType.Warrior || tier == UnitType.Knight;
            if (library != null && preferHelm && rng.NextDouble() < 0.65)
            {
                // Collect helm indices; fall back to any.
                int picks = 0;
                int chosen = rng.Next(0, count);
                for (int attempt = 0; attempt < count; attempt++)
                {
                    int i = (chosen + attempt) % count;
                    if (!library.HeadIsHair(i))
                    {
                        picks++;
                        if (rng.Next(0, picks) == 0) chosen = i;
                    }
                }
                return chosen;
            }

            return rng.Next(0, count);
        }

        static int RollPropIndex(System.Random rng, ModularSpriteLibrary library)
        {
            int count = library != null ? library.PropCount : 4;
            if (count <= 1) return count == 1 ? 0 : 0;
            // Index 0 reserved as None in some sheets; prefer 1..count-1 when available.
            if (count > 1) return rng.Next(1, count);
            return 0;
        }
    }
}
