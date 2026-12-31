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
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArthurianAutobattler
{
    // tip: fix-tipescape-sync-pair — Sync+TipEscape pair companion; SoftPromote Persist untouched.
    // tip: fix-tipescape-chardbpath-cs0128 — TipEscape CS0128 companion; SoftPromote Persist untouched.
    // tip: fix-menuless-cs1525 — MenuLess CS1525 companion; SoftPromote Persist untouched.
    // tip: enter-church-pool-stage — TipLadder TownRNG + bulletproof 48-pew emergency (CharDB stub-safe); SoftPromote Persist untouched.
    // tip: safe-mode-cs0260-escape — GDT Character* Seal after Force Sync (CS0260 belt); SoftPromote Persist untouched.
    // tip: hard-gdt-partial-land — GDT Character* offline partial HardWrite; SoftPromote Persist untouched.
    // tip: force-chardb-partial-gdt — GDT Character* offline partial HardWrite; SoftPromote Persist untouched.
    // tip: fix-chardb-partial — Character* GDT partial + named thin MonoScript; SoftPromote Persist untouched.
    // tip: fix-church-missing-scripts — church Missing Script companion; SoftPromote Persist untouched.
    // tip: fix-church-stage-visuals — CharDB GDT remap companion; SoftPromote Persist untouched.
    // tip: fix-church-blue-chardb — never leave empty town pool when CharacterDatabase Missing Script.
    // tip: trait-rivalry-renames — TraitTag.Crusader rolls (ex-Zealot); SoftPromote Persist untouched.
    public class TownRNGGenerator : MonoBehaviour
    {
        public List<Sprite> knightAvatars;
        public List<Sprite> warriorAvatars;
        public List<Sprite> peasantAvatars;

    // tip: force-fusion-legend-gdt-embed — SoftPromote-safe companion ForceOverwrite GDT embed tip.
        // tip: fix-townrng-object-ambiguity — CS0104 belt: UnityEngine.Object only (System.Object clash from using System).
        // tip: fix-architect-48-seat-preview — CS0104 belt: UnityEngine.Random only (System.Random clash from HashSet usings).
        // tip: fix-townrng-name-pools — 48 first names (exact order).
        private readonly string[] firstNames =
        {
            "Alden", "Bram", "Rowan", "Cedric", "Lucan", "Gideon", "Caleb", "Julian",
            "Cole", "Finn", "Jude", "Owen", "Maren", "Tessa", "Clara", "Ivy",
            "Maeve", "Brenna", "Freya", "Nora", "Corbin", "Darius", "Kieran", "Soren",
            "Torin", "Maddox", "Rory", "Ellis", "Damian", "Alistair", "Toby", "Wren",
            "Marcus", "Roman", "Victor", "Hector", "Garrett", "Grant", "Nolan", "Dean",
            "Brock", "Titus", "Cassian", "Damon", "Vera", "Elena", "Diana", "Claire"
        };

        // tip: fix-townrng-name-pools — 75 surnames & nicknames (exact order).
        private readonly string[] epithets =
        {
            "Stone", "Ward", "Holt", "Cole", "Shaw", "Cross", "Grant", "Hayes",
            "Brooks", "Reid", "Vaughn", "Marsh", "Cairn", "Barrow", "Kerr", "Doyle",
            "Boyd", "Tate", "Penn", "Wells", "Ford", "Ross", "Gale", "Nash",
            "Cain", "Vance", "Thorne", "Sterling", "Mercer", "Flint", "Graves", "Locke",
            "Drake", "Frost", "Slate", "Hale", "Crow", "Rook", "Knox", "Steele",
            "Ashford", "Fox", "Wolf", "Briggs", "Pike", "Noodle", "Biscuit", "Waffles",
            "Crumb", "Puddle", "Pickles", "Buttons", "Mittens", "Pebbles", "Turnip", "Cabbage",
            "Sprout", "Pockets", "Fizz", "Spud", "Butterknife", "Half-Pint", "Two-Coins", "No-Luck",
            "Sidekick", "Meatshield", "Coinflip", "Shortstraw", "Tin-Can", "Sore-Back", "Late-Fee",
            "Overdraft", "Glass-Jaw", "Tripwire", "Wildcard"
        };

        /// <summary>
        /// Full display names of fused Legends / wave bosses / special combat units.
        /// TownRNG must never emit an identical First+" "+Surname copycat.
        /// </summary>
        private static readonly HashSet<string> ReservedFullNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Town Priest", "Vanguard Captain", "King Arthur", "Sir Lancelot", "Morgan le Fay",
            "Lady of the Lake", "Sir Gawain", "Mordred", "Sir Galahad", "Sir Tristan",
            "Sir Percival", "Sir Kay", "Sir Bedivere", "Lady Guinevere", "Arch Priest of Glastonbury",
            "Nimue", "The Green Knight", "Merlin", "Merlin the Archmage",
            "The Black Knight", "Vortigern, Usurper King", "Accolon of Gaul", "The Questing Beast",
            "Nimue, Queen of Thorns", "Feral Dread Lord", "Rabid Hellhound", "Frenzied Imp",
            "Hourglass Dread Lord", "Siren Enchantress"
        };

        // Per-run uniqueness (reset in GenerateNewRunTown).
        private HashSet<string> _usedFirstNames;
        private HashSet<string> _usedSurnames;
        private HashSet<string> _usedFullNames;

        [Header("Paper-Doll Pools (optional / legacy)")]
        public List<Sprite> bodyEager;
        public List<Sprite> bodyUpright;
        public List<Sprite> bodySlouched;
        public List<Sprite> headPool;
        public Sprite moodGrudge;
        public Sprite moodLoyalist;
        public Sprite moodCoward;

        [Header("Modular townsfolk (preferred)")]
        public ModularSpriteLibrary modularLibrary;

        // tip: force-chardb-gdt-embed — CharacterDatabase type lives in GameDataTypes ForceOverwrite host.
        // tip: fix-characterdatabase-cs0246 — CharacterDatabase MustRestore/HardRestore (Force Sync CS0246).
        [Header("Character registry (optional troop portrait overrides)")]
        public CharacterDatabase characterDatabase;

        /// <summary>
        /// tip: fix-townrng-object-ambiguity — CS0104: qualify UnityEngine.Object (System.Object clash from using System).
        /// tip: fix-church-blue-chardb — create TownRNG on GameLoop when scene component Missing Script.
        /// </summary>
        public static TownRNGGenerator EnsureExists()
        {
            var existing = UnityEngine.Object.FindFirstObjectByType<TownRNGGenerator>();
            if (existing != null) return existing;
            var host = GameLoopManager.Instance != null
                ? GameLoopManager.Instance.gameObject
                : new GameObject("TownRNGGenerator");
            if (GameLoopManager.Instance == null)
                UnityEngine.Object.DontDestroyOnLoad(host);
            var rng = host.GetComponent<TownRNGGenerator>();
            if (rng == null) rng = host.AddComponent<TownRNGGenerator>();
            Debug.Log("[DemonKnight] TownRNGGenerator.EnsureExists — created (tip fix-townrng-object-ambiguity)");
            return rng;
        }

        public List<RecruitInstance> GenerateNewRunTown()
        {
            // tip: enter-church-pool-stage — never return empty; SoftPromote/CharDB/Missing Script must not blank pews.
            // tip: fix-townrng-name-pools — reset per-run name uniqueness before pew generation.
            _usedFirstNames = new HashSet<string>(StringComparer.Ordinal);
            _usedSurnames = new HashSet<string>(StringComparer.Ordinal);
            _usedFullNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Persistent unitIDs for grudge memory; pew seats are shuffled each run.
            List<RecruitInstance> townList = new List<RecruitInstance>();
            try
            {
                // tip: fix-townrng-name-pools — 12 knights + 14 warriors + 22 peasants = 48.
                for (int i = 0; i < 12; i++) townList.Add(CreateRandomRecruit($"knight_{i}", UnitType.Knight, knightAvatars, i));
                for (int i = 0; i < 14; i++) townList.Add(CreateRandomRecruit($"warrior_{i}", UnitType.Warrior, warriorAvatars, 12 + i));
                for (int i = 0; i < 22; i++) townList.Add(CreateRandomRecruit($"peasant_{i}", UnitType.Peasant, peasantAvatars, 26 + i));
            }
            catch (System.Exception ex)
            {
                Debug.LogError("[DemonKnight] GenerateNewRunTown soft-fail mid-build: " + ex.Message
                    + " — emergency pew fill (tip enter-church-pool-stage)");
            }

            if (townList == null || townList.Count == 0)
            {
                Debug.LogError(
                    "[DemonKnight] GenerateNewRunTown poolCount=0 — emergency 48 pews without CharacterDatabase (tip enter-church-pool-stage)");
                try { townList = BuildEmergencyTownPool(); }
                catch (System.Exception ex)
                {
                    Debug.LogError("[DemonKnight] BuildEmergencyTownPool threw: " + ex.Message
                        + " — ultra-minimal fill (tip enter-church-pool-stage)");
                    townList = BuildUltraMinimalTownPool();
                }
            }

            if (townList == null || townList.Count == 0)
                townList = BuildUltraMinimalTownPool();

            try
            {
                ShufflePewSeats(townList);
                townList.Sort((a, b) => a.pewSeatIndex.CompareTo(b.pewSeatIndex));
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] GenerateNewRunTown shuffle soft-fail: " + ex.Message);
            }
            try { CardFusionSystem.SanitizeBaseUnitFusionFlags(townList); }
            catch (System.Exception ex)
            {
                Debug.LogWarning("[DemonKnight] GenerateNewRunTown Sanitize soft-fail: " + ex.Message
                    + " (tip enter-church-pool-stage)");
            }
            return townList;
        }

        /// <summary>tip: enter-church-pool-stage / fix-church-blue-chardb — minimal pews when CreateRandomRecruit / CharacterDatabase path explodes.</summary>
        List<RecruitInstance> BuildEmergencyTownPool()
        {
            var list = new List<RecruitInstance>(48);
            void Add(string id, UnitType type, int seat, int hp, int atk, float spd, int hire)
            {
                var r = new RecruitInstance
                {
                    unitID = id,
                    characterName = id.Replace('_', ' '),
                    unitType = type,
                    pewSeatIndex = seat,
                    battleSlotIndex = seat,
                    isDeployed = true,
                    maxHealth = hp,
                    attackDamage = atk,
                    attackSpeed = spd,
                    baseHireCost = hire
                };
                // tip: enter-church-pool-stage — appearance/fusion optional; never throw away the whole pool.
                try { r.appearance = TownsfolkAppearance.Generate(type, id, seat, null); }
                catch { /* SoftPromote / modular lib missing */ }
                try { CardFusionSystem.SanitizeBaseUnitFusionFlags(r); }
                catch { /* fusion host lag */ }
                try { r.SyncModularIdsFromAppearance(); }
                catch { /* appearance null OK */ }
                list.Add(r);
            }
            for (int i = 0; i < 12; i++)
                Add($"knight_{i}", UnitType.Knight, i, 130, 16, 1.8f, 220);
            for (int i = 0; i < 14; i++)
                Add($"warrior_{i}", UnitType.Warrior, 12 + i, 55, 8, 1.4f, 75);
            for (int i = 0; i < 22; i++)
                Add($"peasant_{i}", UnitType.Peasant, 26 + i, 30, 4, 1.2f, 15);
            return list;
        }

        /// <summary>
        /// tip: enter-church-pool-stage — absolute last belt: RecruitInstance fields only (no appearance/fusion/CharDB).
        /// SoftPromote Persist untouched.
        /// </summary>
        public static List<RecruitInstance> BuildUltraMinimalTownPool()
        {
            var list = new List<RecruitInstance>(48);
            void Add(string id, UnitType type, int seat, int hp, int atk, float spd, int hire)
            {
                list.Add(new RecruitInstance
                {
                    unitID = id,
                    characterName = id.Replace('_', ' '),
                    unitType = type,
                    pewSeatIndex = seat,
                    battleSlotIndex = seat,
                    isDeployed = true,
                    maxHealth = hp,
                    attackDamage = atk,
                    attackSpeed = spd,
                    baseHireCost = hire
                });
            }
            for (int i = 0; i < 12; i++)
                Add($"knight_{i}", UnitType.Knight, i, 130, 16, 1.8f, 220);
            for (int i = 0; i < 14; i++)
                Add($"warrior_{i}", UnitType.Warrior, 12 + i, 55, 8, 1.4f, 75);
            for (int i = 0; i < 22; i++)
                Add($"peasant_{i}", UnitType.Peasant, 26 + i, 30, 4, 1.2f, 15);
            Debug.Log("[DemonKnight] BuildUltraMinimalTownPool count=" + list.Count + " tip enter-church-pool-stage");
            return list;
        }

        /// <summary>
        /// tip: fix-townrng-name-pools — FirstName + " " + SurnameOrEpithet with per-run uniqueness:
        /// unique surnames; unique first names until the 48-pool is exhausted; never First==Surname;
        /// never a full-name collision with Legends / wave bosses.
        /// </summary>
        private string AllocateUniqueCharacterName()
        {
            if (_usedFirstNames == null) _usedFirstNames = new HashSet<string>(StringComparer.Ordinal);
            if (_usedSurnames == null) _usedSurnames = new HashSet<string>(StringComparer.Ordinal);
            if (_usedFullNames == null) _usedFullNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            string surname = PickUniqueSurname();
            bool allowFirstReuse = _usedFirstNames.Count >= firstNames.Length;

            // Bound retries: 48 first × remaining surnames is large; still belt against reserved hits.
            for (int attempt = 0; attempt < 256; attempt++)
            {
                string first = PickFirstNameCandidate(allowFirstReuse);
                if (string.Equals(first, surname, StringComparison.Ordinal))
                    continue; // block "Cole Cole", "Grant Grant"
                string full = first + " " + surname;
                if (ReservedFullNames.Contains(full) || _usedFullNames.Contains(full))
                    continue;
                if (!allowFirstReuse && _usedFirstNames.Contains(first))
                    continue;

                _usedFirstNames.Add(first);
                _usedSurnames.Add(surname);
                _usedFullNames.Add(full);
                return full;
            }

            // Extreme fallback: keep unique surname, append a disambiguator if needed.
            for (int i = 0; i < firstNames.Length; i++)
            {
                string first = firstNames[i];
                if (string.Equals(first, surname, StringComparison.Ordinal)) continue;
                if (!allowFirstReuse && _usedFirstNames.Contains(first)) continue;
                string full = first + " " + surname;
                if (ReservedFullNames.Contains(full) || _usedFullNames.Contains(full)) continue;
                _usedFirstNames.Add(first);
                _usedSurnames.Add(surname);
                _usedFullNames.Add(full);
                return full;
            }

            string emergency = firstNames[UnityEngine.Random.Range(0, firstNames.Length)] + " " + surname;
            _usedSurnames.Add(surname);
            _usedFullNames.Add(emergency);
            return emergency;
        }

        private string PickUniqueSurname()
        {
            // Prefer unused epithets; 75 pool covers 48 seats with room to spare.
            for (int attempt = 0; attempt < 128; attempt++)
            {
                string s = epithets[UnityEngine.Random.Range(0, epithets.Length)];
                if (!_usedSurnames.Contains(s)) return s;
            }
            for (int i = 0; i < epithets.Length; i++)
            {
                if (!_usedSurnames.Contains(epithets[i])) return epithets[i];
            }
            // Should never hit with 48 seats / 75 surnames.
            return epithets[UnityEngine.Random.Range(0, epithets.Length)];
        }

        private string PickFirstNameCandidate(bool allowReuse)
        {
            if (!allowReuse)
            {
                for (int attempt = 0; attempt < 64; attempt++)
                {
                    string f = firstNames[UnityEngine.Random.Range(0, firstNames.Length)];
                    if (!_usedFirstNames.Contains(f)) return f;
                }
                for (int i = 0; i < firstNames.Length; i++)
                {
                    if (!_usedFirstNames.Contains(firstNames[i])) return firstNames[i];
                }
            }
            return firstNames[UnityEngine.Random.Range(0, firstNames.Length)];
        }

        /// <summary>Assign seats 0–47 in a fresh random order every run.</summary>
        private static void ShufflePewSeats(List<RecruitInstance> townList)
        {
            int n = townList.Count;
            var seats = new int[n];
            for (int i = 0; i < n; i++) seats[i] = i;

            for (int i = n - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                (seats[i], seats[j]) = (seats[j], seats[i]);
            }

            for (int i = 0; i < n; i++)
                townList[i].pewSeatIndex = seats[i];
        }

        private RecruitInstance CreateRandomRecruit(string persistentID, UnitType type, List<Sprite> pool, int pewSeat)
        {
            float hpMult = MerlinResurrectionManager.Instance != null
                ? MerlinResurrectionManager.Instance.GetBonusHealthMultiplier()
                : 1f;
            // Tier 1 Scout costs 10g and is NOT auto-unlocked — HP/ATK stay ??? until purchased.
            // Royal Scouting Decree still unlocks Tier 1 on current + future townsfolk.
            bool unlockTier1 = PerkDraftManager.Instance != null
                && PerkDraftManager.Instance.unlockedPerks.Contains(RunPerkID.RoyalScoutingDecree);

            bool lustSiren = SomersetRunes.IsSinActive(SinRuneID.Lust) && UnityEngine.Random.value < 0.25f;

            var lib = modularLibrary != null ? modularLibrary : ModularSpriteLibrary.Load();
            if (lib != null) TownsfolkVisualApplier.SetLibrary(lib);

            RecruitInstance r = new RecruitInstance
            {
                unitID = persistentID,
                characterName = AllocateUniqueCharacterName(),
                unitType = type,
                pewSeatIndex = pewSeat,
                battleSlotIndex = pewSeat,
                isDeployed = true,
                isScouted = unlockTier1,
                randomAvatar = (pool != null && pool.Count > 0) ? pool[UnityEngine.Random.Range(0, pool.Count)] : null,
                intelTierUnlocked = unlockTier1 ? 1 : 0,
                isSirenEnchantress = lustSiren,
                appearance = TownsfolkAppearance.Generate(type, persistentID, pewSeat, lib)
            };
            // Master Spec Phase 1: base units never carry fusion memory.
            CardFusionSystem.SanitizeBaseUnitFusionFlags(r);
            r.SyncModularIdsFromAppearance();
            if (unlockTier1)
                IntelGossip.MarkScouted(r);

            // Optional CharacterDefinition portrait when avatar pool is empty.
            if (r.randomAvatar == null)
            {
                try
                {
                    var db = characterDatabase != null ? characterDatabase : CharacterDatabase.Load();
                    var troopDef = db?.GetByUnitType(type);
                    if (troopDef != null)
                        r.randomAvatar = troopDef.portraitSprite != null ? troopDef.portraitSprite : troopDef.battleSprite;
                }
                catch (System.Exception ex)
                {
                    Debug.LogWarning("[DemonKnight] TownRNG CharacterDatabase avatar soft-fail: " + ex.Message
                        + " (tip fix-church-blue-chardb)");
                }
            }

            // Keep scout/dossier reveals across nights/waves until WipeAllSavedMemory.
            if (GrudgeSaveManager.Instance != null)
            {
                int remembered = GrudgeSaveManager.Instance.GetRememberedIntel(persistentID);
                if (remembered > r.intelTierUnlocked)
                    r.intelTierUnlocked = remembered;
            }
            if (r.intelTierUnlocked >= 1)
                IntelGossip.MarkScouted(r);

            switch (type)
            {
                case UnitType.Knight:
                {
                    // Overhaul: hire 160–280.
                    int hpLo = 115, hpHi = 146;
                    int atkLo = 14, atkHi = 20;
                    r.maxHealth = Mathf.RoundToInt(UnityEngine.Random.Range(hpLo, hpHi) * hpMult);
                    r.attackDamage = UnityEngine.Random.Range(atkLo, atkHi);
                    r.attackSpeed = UnityEngine.Random.Range(1.6f, 2.0f);
                    r.baseHireCost = HireCostFromStats(r.maxHealth / Mathf.Max(0.01f, hpMult), r.attackDamage,
                        hpLo, hpHi - 1, atkLo, atkHi - 1,
                        RecruitInstance.KnightHireFloor, RecruitInstance.KnightHireCeil);
                    break;
                }
                case UnitType.Warrior:
                {
                    // Overhaul: hire 50–100.
                    int hpLo = 45, hpHi = 66;
                    int atkLo = 7, atkHi = 11;
                    r.maxHealth = Mathf.RoundToInt(UnityEngine.Random.Range(hpLo, hpHi) * hpMult);
                    r.attackDamage = UnityEngine.Random.Range(atkLo, atkHi);
                    r.attackSpeed = UnityEngine.Random.Range(1.3f, 1.6f);
                    r.baseHireCost = HireCostFromStats(r.maxHealth / Mathf.Max(0.01f, hpMult), r.attackDamage,
                        hpLo, hpHi - 1, atkLo, atkHi - 1,
                        RecruitInstance.WarriorHireFloor, RecruitInstance.WarriorHireCeil);
                    break;
                }
                case UnitType.Peasant:
                {
                    // Overhaul: hire 10–20.
                    int hpLo = 14, hpHi = 23;
                    int atkLo = 2, atkHi = 4;
                    r.maxHealth = Mathf.RoundToInt(UnityEngine.Random.Range(hpLo, hpHi) * hpMult);
                    r.attackDamage = UnityEngine.Random.Range(atkLo, atkHi);
                    r.attackSpeed = UnityEngine.Random.Range(1.1f, 1.3f);
                    r.baseHireCost = HireCostFromStats(r.maxHealth / Mathf.Max(0.01f, hpMult), r.attackDamage,
                        hpLo, hpHi - 1, atkLo, atkHi - 1,
                        RecruitInstance.PeasantHireFloor, RecruitInstance.PeasantHireCeil);
                    break;
                }
            }

            // Hard clamp rolled base into band (defensive).
            r.baseHireCost = Mathf.Max(r.baseHireCost, RecruitInstance.HireFloorFor(type));
            if (type == UnitType.Peasant)
                r.baseHireCost = Mathf.Clamp(r.baseHireCost, RecruitInstance.PeasantHireFloor, RecruitInstance.PeasantHireCeil);
            else if (type == UnitType.Warrior)
                r.baseHireCost = Mathf.Clamp(r.baseHireCost, RecruitInstance.WarriorHireFloor, RecruitInstance.WarriorHireCeil);
            else if (type == UnitType.Knight)
                r.baseHireCost = Mathf.Clamp(r.baseHireCost, RecruitInstance.KnightHireFloor, RecruitInstance.KnightHireCeil);

            r.primaryTrait = RollPrimaryTrait();
            r.hatedTrait = RollSecondaryTrait(r.primaryTrait);
            r.lovedTrait = RollSecondaryTrait(r.primaryTrait);

            // 5-tier Hidden Potential after base traits (Liability may retarget primaryTrait).
            HiddenPotentialSystem.RollOnto(r);

            int grudge = GrudgeSaveManager.Instance != null
                ? GrudgeSaveManager.Instance.GetGrudgeCostPenalty(r.unitID)
                : 0;
            r.RefreshBodyPostureFromTraits(grudge);
            AssignPaperDollLayers(r, grudge);
            return r;
        }

        /// <summary>
        /// Map HP+ATK quality into a hire band (55% HP + 45% ATK).
        /// </summary>
        private static int HireCostFromStats(
            float hp, int atk,
            int hpLo, int hpHi, int atkLo, int atkHi,
            int costLo, int costHi)
        {
            float hpT = Mathf.InverseLerp(hpLo, Mathf.Max(hpLo + 1, hpHi), hp);
            float atkT = Mathf.InverseLerp(atkLo, Mathf.Max(atkLo + 1, atkHi), atk);
            float t = Mathf.Clamp01(0.55f * hpT + 0.45f * atkT);
            return Mathf.Clamp(Mathf.RoundToInt(Mathf.Lerp(costLo, costHi, t)), costLo, costHi);
        }

        private void AssignPaperDollLayers(RecruitInstance r, int grudge)
        {
            // Modular appearance is authoritative when library art exists; keep legacy
            // body/head sprites as fallback for empty ModularSpriteLibrary slots.
            var lib = modularLibrary != null ? modularLibrary : ModularSpriteLibrary.Load();
            if (r.appearance == null)
                r.appearance = TownsfolkAppearance.Generate(r.unitType, r.unitID, r.pewSeatIndex, lib);
            else
                r.appearance.BindSeatSalt(r.pewSeatIndex);

            // BODY = Tab 4 ClassSpritePool only. FACE overlay = Tab 5 (optional headSprite).
            // Never assign face-pool sprites as bodySprite (soft-fail inside ResolvePewVisual).
            Sprite architectBody = LegendPewPortraitApplier.ResolvePewVisual(r);
            if (architectBody != null && TownsfolkVisualApplier.IsUsablePewSprite(architectBody)
                && !LegendPewPortraitApplier.IsFacePoolSprite(architectBody))
            {
                r.bodySprite = architectBody;
                r.randomAvatar = architectBody;
            }
            else if (lib != null)
            {
                var pose = lib.GetPose(r.appearance.poseIndex);
                if (pose != null && !LegendPewPortraitApplier.IsFacePoolSprite(pose))
                {
                    r.bodySprite = pose;
                    if (r.randomAvatar == null) r.randomAvatar = pose;
                }
            }

            if (r.bodySprite == null)
            {
                List<Sprite> bodyPool = bodyUpright;
                if (r.bodyPosture == BodyPosture.EagerForward) bodyPool = bodyEager;
                else if (r.bodyPosture == BodyPosture.SlouchedExit) bodyPool = bodySlouched;
                if (bodyPool != null && bodyPool.Count > 0)
                    r.bodySprite = bodyPool[UnityEngine.Random.Range(0, bodyPool.Count)];
            }

            Sprite face = LegendPewPortraitApplier.ResolvePewFaceOverlay(r);
            r.headSprite = (face != null && !LegendPewPortraitApplier.IsBodyPoolSprite(face)) ? face : null;

            if (grudge > 0) r.moodOverlaySprite = moodGrudge;
            else if (r.primaryTrait == TraitTag.Loyalist) r.moodOverlaySprite = moodLoyalist;
            else if (r.primaryTrait == TraitTag.Coward) r.moodOverlaySprite = moodCoward;
            else r.moodOverlaySprite = null;
        }


        private TraitTag RollPrimaryTrait()
        {
            if (UnityEngine.Random.value < 0.15f) return TraitTag.Loyalist;
            TraitTag[] traits = { TraitTag.Noble, TraitTag.Outlaw, TraitTag.Drunkard, TraitTag.Crusader, TraitTag.Coward };
            return traits[UnityEngine.Random.Range(0, traits.Length)];
        }

        private TraitTag RollSecondaryTrait(TraitTag exclude)
        {
            if (UnityEngine.Random.value < 0.25f) return TraitTag.None;
            TraitTag[] traits = { TraitTag.Noble, TraitTag.Outlaw, TraitTag.Drunkard, TraitTag.Crusader, TraitTag.Coward, TraitTag.Loyalist };
            TraitTag picked = traits[UnityEngine.Random.Range(0, traits.Length)];
            return picked == exclude ? TraitTag.None : picked;
        }
    }
}
