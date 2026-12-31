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
using UnityEditor;
using UnityEngine;
using ArthurianAutobattler;

/// <summary>
/// Last Knights of Somerset — Asset & Dialogue Studio.
/// Menu: Somerset / Asset & Dialogue Studio
/// </summary>
public class SomersetAssetStudioWindow : EditorWindow
{
    private SomersetVisualDatabase database;
    private Vector2 scroll;

    [MenuItem("Somerset/Asset & Dialogue Studio")]
    public static void Open()
    {
        var win = GetWindow<SomersetAssetStudioWindow>("Somerset Studio");
        win.minSize = new Vector2(480, 420);
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Last Knights of Somerset — Visual Database", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox(
            "UI panels and HUD / menu buttons are designed on Art & Stage Architect tabs 9 and 10.\n"
            + "Tab 9 sections: Unit info, Quest / Legends, Warband, Save slots, Victory, Battle legend.\n"
            + "Preview windows show unsaved changes. Save writes Play Mode.\n"
            + "Somerset / UI Panel Designer · Somerset / HUD & Menu Button Designer · Somerset / UI Panel Preview.\n"
            + "HUD label stays Legends. Visual database fields below are unchanged.",
            MessageType.Info);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Open UI Panel Designer"))
            ArthurianArtArchitectWindow.OpenUiPanels();
        if (GUILayout.Button("Open HUD & Menu Button Designer"))
            ArthurianArtArchitectWindow.OpenHudButtons();
        EditorGUILayout.EndHorizontal();
        database = (SomersetVisualDatabase)EditorGUILayout.ObjectField(
            "Database", database, typeof(SomersetVisualDatabase), false);

        if (database == null)
        {
            EditorGUILayout.HelpBox(
                "Create via Assets → Create → Somerset → Visual Database, then assign it here.",
                MessageType.Info);
            if (GUILayout.Button("Create New Database Asset"))
            {
                string path = EditorUtility.SaveFilePanelInProject(
                    "Create Somerset Visual Database", "SomersetVisualDatabase", "asset", "");
                if (!string.IsNullOrEmpty(path))
                {
                    database = CreateInstance<SomersetVisualDatabase>();
                    AssetDatabase.CreateAsset(database, path);
                    AssetDatabase.SaveAssets();
                }
            }
            return;
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);
        SerializedObject so = new SerializedObject(database);
        so.Update();
        DrawProperties(so);
        so.ApplyModifiedProperties();
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();
        if (GUILayout.Button("Sync Database to Active Scene", GUILayout.Height(36)))
        {
            SyncToActiveScene();
        }
    }

    private void DrawProperties(SerializedObject so)
    {
        EditorGUILayout.PropertyField(so.FindProperty("bodyEager"), true);
        EditorGUILayout.PropertyField(so.FindProperty("bodyUpright"), true);
        EditorGUILayout.PropertyField(so.FindProperty("bodySlouched"), true);
        EditorGUILayout.PropertyField(so.FindProperty("knightHeads"), true);
        EditorGUILayout.PropertyField(so.FindProperty("warriorHeads"), true);
        EditorGUILayout.PropertyField(so.FindProperty("peasantHeads"), true);
        EditorGUILayout.PropertyField(so.FindProperty("moodGrudge"));
        EditorGUILayout.PropertyField(so.FindProperty("moodLoyalist"));
        EditorGUILayout.PropertyField(so.FindProperty("moodCoward"));
        EditorGUILayout.PropertyField(so.FindProperty("legendArt"), true);
        EditorGUILayout.PropertyField(so.FindProperty("bossArt"), true);
        EditorGUILayout.PropertyField(so.FindProperty("pewDialogues"), true);
        EditorGUILayout.PropertyField(so.FindProperty("gossipWhispers"), true);
        EditorGUILayout.PropertyField(so.FindProperty("pewIdleController"));
        EditorGUILayout.PropertyField(so.FindProperty("merlinResurrectionController"));
    }

    private void SyncToActiveScene()
    {
        var gen = Object.FindFirstObjectByType<TownRNGGenerator>();
        if (gen == null)
        {
            EditorUtility.DisplayDialog("Somerset Studio", "No TownRNGGenerator in the active scene.", "OK");
            return;
        }

        Undo.RecordObject(gen, "Sync Somerset Visual Database");
        database.SyncToTownGenerator(gen);
        EditorUtility.SetDirty(gen);

        var fusion = Object.FindFirstObjectByType<CardFusionSystem>();
        if (fusion != null)
        {
            Undo.RecordObject(fusion, "Sync Legend Art");
            foreach (var entry in database.legendArt)
            {
                if (entry.portrait == null) continue;
                switch (entry.unitType)
                {
                    case UnitType.Priest: fusion.priestSprite = entry.portrait; break;
                    case UnitType.Captain: fusion.captainSprite = entry.portrait; break;
                    case UnitType.KingArthur: fusion.kingArthurSprite = entry.portrait; break;
                    case UnitType.Merlin: fusion.merlinSprite = entry.portrait; break;
                    case UnitType.SirLancelot: fusion.lancelotSprite = entry.portrait; break;
                    case UnitType.MorganLeFay: fusion.morganSprite = entry.portrait; break;
                    case UnitType.LadyOfTheLake: fusion.ladyOfLakeSprite = entry.portrait; break;
                    case UnitType.SirGawain: fusion.gawainSprite = entry.portrait; break;
                    case UnitType.Mordred: fusion.mordredSprite = entry.portrait; break;
                    case UnitType.SirGalahad: fusion.galahadSprite = entry.portrait; break;
                }
            }
            EditorUtility.SetDirty(fusion);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Somerset Studio", "Synced visual database to active scene.", "OK");
    }
}
#endif
