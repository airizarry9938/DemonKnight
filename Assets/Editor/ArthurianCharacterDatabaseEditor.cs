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
// tip: character-db-editor-cs0246 — CharacterDatabase editor helper stays compilable (Register, InvalidateCache, CharacterDefinition); SoftPromote Persist untouched.
#if UNITY_EDITOR
// tip: warband-details-info — warband list stays; selecting a unit opens details / FRONT / BACK / Info; SoftPromote Persist untouched.
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using ArthurianAutobattler;

[CustomEditor(typeof(CharacterDatabase))]
public class ArthurianCharacterDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.Space(12);
        if (GUILayout.Button("Auto-Collect All Character Definitions", GUILayout.Height(36)))
        {
            AutoCollect((CharacterDatabase)target);
        }
        EditorGUILayout.HelpBox(
            "Scans Assets/Data/Characters/ (and Resources) for CharacterDefinition assets and registers them by category.",
            MessageType.Info);
    }

    public static void AutoCollect(CharacterDatabase db)
    {
        if (db == null) return;
        string[] guids = AssetDatabase.FindAssets("t:CharacterDefinition", new[]
        {
            "Assets/Data/Characters",
            "Assets/Resources/Data/Characters",
            "Assets/Resources"
        });

        var found = new List<CharacterDefinition>();
        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var def = AssetDatabase.LoadAssetAtPath<CharacterDefinition>(path);
            if (def != null) found.Add(def);
        }

        Undo.RecordObject(db, "Auto-Collect Character Definitions");
        db.legends = new List<CharacterDefinition>();
        db.bosses = new List<CharacterDefinition>();
        db.demons = new List<CharacterDefinition>();
        foreach (var def in found)
            db.Register(def);

        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        CharacterDatabase.InvalidateCache();
        Debug.Log($"[DemonKnight] CharacterDatabase collected {found.Count} definitions " +
                  $"(L={db.legends.Count} B={db.bosses.Count} D={db.demons.Count}).");
        EditorUtility.DisplayDialog(
            "Character Database",
            $"Collected {found.Count} CharacterDefinition assets.\n" +
            $"Legends {db.legends.Count} · Bosses {db.bosses.Count} · Demons {db.demons.Count}",
            "OK");
    }

    [MenuItem("Arthurian/Art Tools/Auto-Collect Character Database", false, 44)]
    [MenuItem("DemonKnight/Characters/Auto-Collect Character Database", false, 44)]
    public static void MenuAutoCollect()
    {
        var db = EnsureDatabaseAsset();
        AutoCollect(db);
        Selection.activeObject = db;
    }

    public static CharacterDatabase EnsureDatabaseAsset()
    {
        const string resourcesDir = "Assets/Resources/Data";
        const string path = "Assets/Resources/Data/CharacterDatabase.asset";
        EnsureFolder(resourcesDir);
        var db = AssetDatabase.LoadAssetAtPath<CharacterDatabase>(path);
        if (db != null) return db;
        db = ScriptableObject.CreateInstance<CharacterDatabase>();
        AssetDatabase.CreateAsset(db, path);
        AssetDatabase.SaveAssets();
        return db;
    }

    static void EnsureFolder(string path)
    {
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
