// tip: boss-heavy-hit-priest-heal — Town Priest catalog copy is +3 HP on one wounded ally; SoftPromote Persist untouched.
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
#if UNITY_EDITOR
// tip: warband-details-info — warband list stays; selecting a unit opens details / FRONT / BACK / Info; SoftPromote Persist untouched.
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using ArthurianAutobattler;

/// <summary>
/// Seeds CharacterDefinition assets for every current Legend / Boss / Demon so
/// CardFusion / Horde / HUD can run data-driven without code edits for new entries.
/// Menu: DemonKnight → Characters → Seed Default Character Definitions
/// </summary>
public static class ArthurianCharacterCatalogSeeder
{
    const string Root = "Assets/Data/Characters";

    [MenuItem("Arthurian/Art Tools/Seed Default Character Definitions", false, 43)]
    [MenuItem("DemonKnight/Characters/Seed Default Character Definitions", false, 43)]
    public static void SeedAll()
    {
        EnsureFolder(Root + "/Legends");
        EnsureFolder(Root + "/Bosses");
        EnsureFolder(Root + "/Demons");

        // —— Legends / fusions ——
        SeedLegend("Priest", "unit_priest", "Town Priest", UnitType.Priest,
            CharacterCombatRole.Backline, TraitTag.Crusader, 40, 9, 1.4f, true, false,
            CharacterPassiveType.None, 0f, "Heals one wounded ally for 3 HP, else weak attack.",
            Rule(UnitType.Peasant, 2));

        SeedLegend("Captain", "unit_captain", "Vanguard Captain", UnitType.Captain,
            CharacterCombatRole.Tank, TraitTag.Noble, 110, 16, 1.6f, false, false,
            CharacterPassiveType.None, 0f, "Frontline captain forged from warriors.",
            Rule(UnitType.Warrior, 2));

        SeedLegend("KingArthur", "hero_arthur", "King Arthur", UnitType.KingArthur,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 290, 34, 1.9f, false, false,
            CharacterPassiveType.AuraAtkBuff, 0f, "High King of Camelot — anchors the front.",
            Rule(UnitType.Knight, 2), Rule(UnitType.Captain, 1));

        // Merlin kept as UnitType / catalog entry for narrative + combat refs, but NOT playable.
        // Empty fusion recipe → HasFusionRecipe false → never appears in fuseable Codex pool.
        SeedLegend("Merlin", "hero_merlin", "Merlin the Archmage", UnitType.Merlin,
            CharacterCombatRole.Backline, TraitTag.Crusader, 195, 30, 1.5f, true, false,
            CharacterPassiveType.None, 0f,
            "Missing from Somerset — narrative NPC only. Cannot be fused or summoned.");

        SeedLegend("Lancelot", "hero_lancelot", "Sir Lancelot", UnitType.SirLancelot,
            CharacterCombatRole.Tank, TraitTag.Noble, 240, 29, 2.0f, false, false,
            CharacterPassiveType.ExtraDamageVsFront, 0f, "Peerless knight — strikes the front hard.",
            Rule(UnitType.Knight, 1, TraitTag.Noble),
            Rule(UnitType.Knight, 1),
            Rule(UnitType.Warrior, 1));

        SeedLegend("Morgan", "hero_morgan", "Morgan le Fay", UnitType.MorganLeFay,
            CharacterCombatRole.Backline, TraitTag.Outlaw, 175, 24, 1.5f, true, false,
            CharacterPassiveType.Custom, 0f, "Dark sorceress — hexes and withers foes.",
            Rule(UnitType.Priest, 2),
            TraitOnly(TraitTag.Outlaw, 1));

        SeedLegend("LadyOfTheLake", "hero_lady_lake", "Lady of the Lake", UnitType.LadyOfTheLake,
            CharacterCombatRole.Backline, TraitTag.Crusader, 210, 18, 1.4f, true, false,
            CharacterPassiveType.HealAlliesOnHit, 0f, "Blesses allies; backline mystic.",
            Rule(UnitType.Priest, 2), Rule(UnitType.Captain, 1));

        SeedLegend("Gawain", "hero_gawain", "Sir Gawain", UnitType.SirGawain,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 245, 26, 1.6f, false, false,
            CharacterPassiveType.None, 0f, "Sun-knight of the Round Table.",
            Rule(UnitType.Warrior, 2), Rule(UnitType.Knight, 1));

        SeedLegend("Mordred", "hero_mordred", "Mordred", UnitType.Mordred,
            CharacterCombatRole.Tank, TraitTag.Outlaw, 260, 36, 1.8f, false, true,
            CharacterPassiveType.PersistAcrossWaves, 0f,
            "Usurper — persists across waves until slain (never returns to a pew).",
            Rule(UnitType.Knight, 2), TraitOnly(TraitTag.Outlaw, 1));

        SeedLegend("Galahad", "hero_galahad", "Sir Galahad", UnitType.SirGalahad,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 270, 27, 1.7f, false, false,
            CharacterPassiveType.None, 0f, "Grail knight — pure of purpose.",
            Rule(UnitType.Knight, 1, TraitTag.Crusader, TraitTag.Loyalist),
            Rule(UnitType.Priest, 1),
            Rule(UnitType.Warrior, 1));

        SeedLegend("Tristan", "hero_tristan", "Sir Tristan", UnitType.SirTristan,
            CharacterCombatRole.Backline, TraitTag.Noble, 185, 23, 1.8f, true, false,
            CharacterPassiveType.None, 0f, "Marksman knight — can attack from back.",
            Rule(UnitType.Knight, 1),
            Rule(UnitType.Peasant, 1, TraitTag.Outlaw, TraitTag.Noble));

        SeedLegend("Percival", "hero_percival", "Sir Percival", UnitType.SirPercival,
            CharacterCombatRole.Tank, TraitTag.Crusader, 200, 22, 1.6f, false, false,
            CharacterPassiveType.None, 0f, "Questing knight of the Grail road.",
            Rule(UnitType.Knight, 1, TraitTag.Crusader),
            Rule(UnitType.Peasant, 1));

        SeedLegend("Kay", "hero_kay", "Sir Kay", UnitType.SirKay,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 135, 17, 1.5f, false, false,
            CharacterPassiveType.None, 0f, "Seneschal — sturdy early legend.",
            Rule(UnitType.Warrior, 1), Rule(UnitType.Peasant, 2));

        SeedLegend("Bedivere", "hero_bedivere", "Sir Bedivere", UnitType.SirBedivere,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 190, 21, 1.7f, false, false,
            CharacterPassiveType.None, 0f, "One-handed knight — loyal to the end.",
            Rule(UnitType.Knight, 1), Rule(UnitType.Warrior, 1));

        SeedLegend("Guinevere", "hero_guinevere", "Lady Guinevere", UnitType.Guinevere,
            CharacterCombatRole.Backline, TraitTag.Noble, 140, 12, 1.4f, true, false,
            CharacterPassiveType.AuraHpBuff, 0f, "Heal allies in her row 10% max HP at battle start.",
            TraitOnly(TraitTag.Noble, 1), Rule(UnitType.Priest, 1));

        SeedLegend("Nimue", "hero_nimue", "Nimue", UnitType.Nimue,
            CharacterCombatRole.Backline, TraitTag.Crusader, 200, 20, 1.5f, true, false,
            CharacterPassiveType.SurviveFirstLethalAt1Hp, 1f,
            "MartyrsWard — nearest frontline ally survives first lethal at 1 HP.",
            Rule(UnitType.Priest, 2), Rule(UnitType.Captain, 1));

        SeedLegend("TheGreenKnight", "hero_green_knight", "The Green Knight", UnitType.TheGreenKnight,
            CharacterCombatRole.Tank, TraitTag.Loyalist, 280, 28, 1.5f, false, false,
            CharacterPassiveType.Custom, 0f,
            "Regen 8% max HP per turn; cannot be one-shot above 50% HP.",
            Rule(UnitType.Warrior, 2), Rule(UnitType.Knight, 1, TraitTag.Loyalist));

        // —— Bosses (wave 3–10) — lore order; EACH WAVE SLOT keeps Power/HP/ATK/APS/Scale ——
        SeedBoss("BlackKnight", "boss_black_knight", "The Black Knight", UnitType.BossBlackKnight,
            3, 210, 22, 1.4f, 22, 2.0f,
            CharacterPassiveType.SurviveFirstLethalAt1Hp, 1f,
            "First lethal → 1 HP; ½ damage from Peasant/Warrior.");

        SeedBoss("Meleagant", "boss_meleagant", "Sir Meleagant", UnitType.BossMeleagant,
            4, 260, 26, 1.3f, 28, 2.0f,
            CharacterPassiveType.Custom, 0f, "Prefers backline / Meleagant targeting.");

        SeedBoss("KingLot", "boss_king_lot", "King Lot of Lothian", UnitType.BossKingLot,
            5, 320, 32, 1.2f, 34, 2.0f,
            CharacterPassiveType.AuraAtkBuff, 0f, "Spawns 2 Frenzied Imps on battle start.");

        SeedBoss("Vortigern", "boss_vortigern", "Vortigern, Usurper King", UnitType.BossVortigern,
            6, 380, 38, 1.7f, 40, 2.0f,
            CharacterPassiveType.Custom, 0f, "Start: Coward/Drunkard allies −0.3 APS.");

        SeedBoss("Accolon", "boss_accolon", "Accolon of Gaul", UnitType.BossAccolon,
            7, 440, 42, 1.6f, 44, 2.0f,
            CharacterPassiveType.ExtraDamageVsFront, 0f, "Lifesteal 30% of damage dealt (if not hexed).");

        SeedBoss("QuestingBeast", "boss_questing_beast", "The Questing Beast", UnitType.BossQuestingBeast,
            8, 510, 46, 1.5f, 48, 2.0f,
            CharacterPassiveType.Custom, 0f, "On hit: +5 staged grudge (FEAR).");

        SeedBoss("GreenKnight", "boss_green_knight", "The Green Knight", UnitType.BossGreenKnight,
            9, 600, 50, 1.9f, 52, 2.1f,
            CharacterPassiveType.ReviveOnce, 1f, "Revive once at 40% HP, +10 ATK.");

        SeedBoss("Nimue", "boss_nimue", "Nimue, Queen of Thorns", UnitType.BossNimue,
            10, 720, 55, 1.6f, 55, 2.2f,
            CharacterPassiveType.CharmChance, 0.2f, "35% petrify 2.5s; 20% seduce Coward/Outlaw.");

        // —— Demons ——
        SeedDemon("Imp", "demon_imp", "Frenzied Imp", UnitType.DemonImp,
            22, 6, 1.7f, 3, 1.0f, CharacterPassiveType.None, 0f, "Cheap chaotic fodder.");
        SeedDemon("Hellhound", "demon_hound", "Rabid Hellhound", UnitType.DemonHellhound,
            65, 12, 1.6f, 7, 1.0f, CharacterPassiveType.None, 0f, "Fast mid-cost demon.");
        SeedDemon("DreadLord", "demon_lord", "Feral Dread Lord", UnitType.DemonDreadLord,
            185, 26, 1.2f, 18, 1.4f, CharacterPassiveType.None, 0f, "Elite demon bruiser.");

        var db = EnsureCatalogDatabase();
        CollectCatalogDatabase(db);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog(
            "Character Catalog",
            "Seeded default Legend / Boss / Demon definitions and refreshed CharacterDatabase.",
            "OK");
    }

    // tip: character-db-editor-cs0246 — resolve the editor helper by name so a missing file does not CS0246.
    static CharacterDatabase EnsureCatalogDatabase()
    {
        var mi = FindCharacterDatabaseEditorMethod("EnsureDatabaseAsset");
        if (mi != null)
        {
            var db = mi.Invoke(null, null) as CharacterDatabase;
            if (db != null) return db;
        }
        const string path = "Assets/Resources/Data/CharacterDatabase.asset";
        var existing = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(path);
        if (existing != null) return existing;
        var created = ScriptableObject.CreateInstance<CharacterDatabase>();
        AssetDatabase.CreateAsset(created, path);
        AssetDatabase.SaveAssets();
        return created;
    }

    static void CollectCatalogDatabase(CharacterDatabase db)
    {
        var mi = FindCharacterDatabaseEditorMethod("AutoCollect");
        if (mi != null)
        {
            mi.Invoke(null, new object[] { db });
            return;
        }
        Debug.LogWarning("[DemonKnight] Catalog seed skipped Auto-Collect; ArthurianCharacterDatabaseEditor was not loaded.");
    }

    static MethodInfo FindCharacterDatabaseEditorMethod(string name)
    {
        System.Type helperType = System.Type.GetType("ArthurianCharacterDatabaseEditor")
            ?? System.Type.GetType("ArthurianCharacterDatabaseEditor, Assembly-CSharp-Editor");
        if (helperType == null)
        {
            var asms = System.AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < asms.Length && helperType == null; i++)
            {
                try { helperType = asms[i].GetType("ArthurianCharacterDatabaseEditor"); }
                catch { /* ignore */ }
            }
        }
        if (helperType == null) return null;
        return helperType.GetMethod(name, BindingFlags.Public | BindingFlags.Static);
    }

    static void SeedLegend(
        string file, string id, string name, UnitType type,
        CharacterCombatRole role, TraitTag trait,
        int hp, int atk, float aps, bool fromBack, bool persist,
        CharacterPassiveType passive, float pVal, string pDesc,
        params FusionIngredientRule[] recipe)
    {
        var def = LoadOrCreate(Root + "/Legends/" + file + ".asset");
        def.characterId = id;
        def.displayName = name;
        def.category = CharacterCategory.Legend;
        def.unitType = type;
        def.role = role;
        def.trait = trait;
        def.baseHP = hp;
        def.baseATK = atk;
        def.baseAPS = aps;
        def.canAttackFromBack = fromBack;
        def.powerCost = 0;
        def.visualScale = 1f;
        def.persistsAcrossWaves = persist;
        def.bossWaveNumber = 0;
        def.passiveType = passive;
        def.passiveValue = pVal;
        def.passiveDescription = pDesc;
        def.fusionRecipe = new List<FusionIngredientRule>(recipe);
        EditorUtility.SetDirty(def);
    }

    static void SeedBoss(
        string file, string id, string name, UnitType type,
        int wave, int hp, int atk, float aps, int power, float scale,
        CharacterPassiveType passive, float pVal, string pDesc)
    {
        var def = LoadOrCreate(Root + "/Bosses/" + file + ".asset");
        def.characterId = id;
        def.displayName = name;
        def.category = CharacterCategory.Boss;
        def.unitType = type;
        def.role = CharacterCombatRole.Tank;
        def.trait = TraitTag.None;
        def.baseHP = hp;
        def.baseATK = atk;
        def.baseAPS = aps;
        def.canAttackFromBack = false;
        def.powerCost = power;
        def.visualScale = scale;
        def.persistsAcrossWaves = false;
        def.bossWaveNumber = wave;
        def.passiveType = passive;
        def.passiveValue = pVal;
        def.passiveDescription = pDesc;
        def.fusionRecipe = new List<FusionIngredientRule>();
        EditorUtility.SetDirty(def);
    }

    static void SeedDemon(
        string file, string id, string name, UnitType type,
        int hp, int atk, float aps, int power, float scale,
        CharacterPassiveType passive, float pVal, string pDesc)
    {
        var def = LoadOrCreate(Root + "/Demons/" + file + ".asset");
        def.characterId = id;
        def.displayName = name;
        def.category = CharacterCategory.Demon;
        def.unitType = type;
        def.role = CharacterCombatRole.Hybrid;
        def.trait = TraitTag.None;
        def.baseHP = hp;
        def.baseATK = atk;
        def.baseAPS = aps;
        def.canAttackFromBack = false;
        def.powerCost = power;
        def.visualScale = scale;
        def.persistsAcrossWaves = false;
        def.bossWaveNumber = 0;
        def.passiveType = passive;
        def.passiveValue = pVal;
        def.passiveDescription = pDesc;
        def.fusionRecipe = new List<FusionIngredientRule>();
        EditorUtility.SetDirty(def);
    }

    static FusionIngredientRule Rule(UnitType type, int count, TraitTag trait = TraitTag.None, TraitTag alt = TraitTag.None)
    {
        return new FusionIngredientRule
        {
            matchUnitType = true,
            unitType = type,
            requiredTrait = trait,
            alternateTrait = alt,
            count = count
        };
    }

    static FusionIngredientRule TraitOnly(TraitTag trait, int count)
    {
        return new FusionIngredientRule
        {
            matchUnitType = false,
            unitType = UnitType.Peasant,
            requiredTrait = trait,
            alternateTrait = TraitTag.None,
            count = count
        };
    }

    static CharacterDefinition LoadOrCreate(string path)
    {
        EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
        var existing = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(path);
        if (existing != null) return existing;
        var def = ScriptableObject.CreateInstance<CharacterDefinition>();
        AssetDatabase.CreateAsset(def, path);
        return def;
    }

    static void EnsureFolder(string path)
    {
        if (string.IsNullOrEmpty(path)) return;
        path = path.Replace('\\', '/');
        if (AssetDatabase.IsValidFolder(path)) return;
        string[] parts = path.Split('/');
        string cur = parts[0];
        for (int i = 1; i < parts.Length; i++)
        {
            string next = cur + "/" + parts[i];
            if (!AssetDatabase.IsValidFolder(next))
                AssetDatabase.CreateFolder(cur, parts[i]);
            cur = next;
        }
    }
}
#endif
