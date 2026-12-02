using System.IO;
using UnityEngine;

// =====================================================================
//  DEMO 3 of 3  --  Unit 2, Lecture 7
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  WHAT YOU SHOULD SEE
//    A run counter and a save file path. Press SAVE, press STOP, press
//    PLAY again, press LOAD -- and the number you saved is still there.
//    That is the first time anything in your game has outlived a Play
//    session.
//
//  THE ONE IDEA
//    Text goes in a file, and the file lives somewhere Unity can
//    actually write:
//
//        string path = Path.Combine(Application.persistentDataPath,
//                                   "save.json");
//        File.WriteAllText(path, json);
//        string json = File.ReadAllText(path);
//
//    Application.persistentDataPath is the one folder that is writable
//    on every platform you will ever build to. Do NOT save into
//    Assets/ -- that folder does not exist in a built game.
//
//  THEN: APPLY IT
//    One Save() and one Load() on your GameManager, called from two
//    keys. Round number and score to start with. Everything after that
//    is adding fields to one class.
// =====================================================================

[System.Serializable]
public class DemoDiskSave
{
    public int timesSaved;
    public int score;
    public string savedAtRealTime;
    
}

public class Demo03_SaveToDisk : MonoBehaviour
{
    private DemoDiskSave save = new DemoDiskSave();
    private string path;
    private string lastAction = "nothing yet this run";
    private bool fileExistsNow;

    private GUIStyle box;
    private GUIStyle button;
    private GUIStyle label;
    private GUIStyle small;

    void Awake()
    {
        Debug.Log("--- Demo 3: a file that outlives Play mode ---");

        // Built once, here, because it never changes while the game runs.
        path = Path.Combine(Application.persistentDataPath, "demo_save.json");

        Debug.Log("Save file path: " + path);

        RefreshFileState();
    }

    private void RefreshFileState()
    {
        fileExistsNow = File.Exists(path);
    }

    private void Save()
    {
        save.timesSaved = save.timesSaved + 1;
        save.savedAtRealTime = Time.realtimeSinceStartup.ToString("0.0") + "s into this run";

        string json = JsonUtility.ToJson(save, true);
        //File.WriteAllText(path, json);

        PlayerPrefs.SetString("player_save", json);
        PlayerPrefs.Save();


        lastAction = "SAVED  (score " + save.score + ")";
        Debug.Log("Wrote " + json.Length + " characters to disk:\n" + json);
        RefreshFileState();
    }

    private void Load()
    {
        // Always check. A first run has no file, and that is normal, not
        // an error -- it is a new player.
        // if (!File.Exists(path))
        // {
        //     lastAction = "NO FILE YET  (this is a new player)";
        //     Debug.Log("No save file. Starting fresh.");
        //     return;
        // }

        string json = PlayerPrefs.GetString("player_save", "{}");
        save = JsonUtility.FromJson<DemoDiskSave>(json);

        lastAction = "LOADED  (score " + save.score + ")";
        Debug.Log("Read from disk:\n" + json);
        RefreshFileState();
    }

    private void DeleteSave()
    {
        if (File.Exists(path))
        {
            File.Delete(path);
            lastAction = "DELETED the file";
            Debug.Log("Save file deleted.");
        }
        else
        {
            lastAction = "nothing to delete";
        }
        RefreshFileState();
    }

    void OnGUI()
    {
        if (box == null)
        {
            box = new GUIStyle(GUI.skin.box);
            box.fontSize = 18;
            box.alignment = TextAnchor.UpperLeft;
            box.padding = new RectOffset(14, 14, 12, 12);

            button = new GUIStyle(GUI.skin.button);
            button.fontSize = 18;
            button.padding = new RectOffset(14, 14, 10, 10);

            label = new GUIStyle(GUI.skin.label);
            label.fontSize = 18;

            small = new GUIStyle(GUI.skin.label);
            small.fontSize = 14;
            small.wordWrap = true;
        }

        GUILayout.BeginArea(new Rect(24, 24, 720, 560));

        GUILayout.Label("DEMO 3  --  a file that outlives Play mode", box);
        GUILayout.Space(10);

        GUILayout.Label("score in memory:   " + save.score, label);
        GUILayout.Label("times saved:       " + save.timesSaved, label);
        GUILayout.Label("stamped:           " + (string.IsNullOrEmpty(save.savedAtRealTime)
            ? "-" : save.savedAtRealTime), label);
        GUILayout.Space(6);
        GUILayout.Label("file on disk:      " + (fileExistsNow ? "YES" : "no"), label);
        GUILayout.Label("last action:       " + lastAction, label);

        GUILayout.Space(14);

        if (GUILayout.Button("Score +25", button))
        {
            save.score = save.score + 25;
        }

        if (GUILayout.Button("SAVE to disk", button))
        {
            Save();
        }

        if (GUILayout.Button("LOAD from disk", button))
        {
            Load();
        }

        if (GUILayout.Button("Delete the save file", button))
        {
            DeleteSave();
        }

        GUILayout.Space(12);
        GUILayout.Label("Application.persistentDataPath:", label);
        GUILayout.Label(path, small);

        GUILayout.Space(8);
        GUILayout.Label("Try it: SAVE, then STOP, then PLAY, then LOAD. "
            + "The number comes back, because it was never in memory -- "
            + "it was in a file.", small);

        GUILayout.EndArea();
    }
}
