using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  DEMO 2 of 3  --  Unit 2, Lecture 7
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  WHAT YOU SHOULD SEE
//    An object on the left and the JSON text it turns into on the
//    right. Change the object, press Save, and watch the text change.
//    Wreck the object, press Load, and watch it come back.
//
//  THE ONE IDEA
//    Serializing is turning an object into text you can store, and
//    deserializing is turning that text back into an object.
//    JsonUtility does both in one line each:
//
//        string json = JsonUtility.ToJson(data);
//        DemoSaveData back = JsonUtility.FromJson<DemoSaveData>(json);
//
//    The catch is what it will and will not look at, and the panel
//    shows you that directly: the public fields are in the text, the
//    PROPERTY is not, and the private field is not either.
//
//  THEN: APPLY IT
//    Your GameStats has score, enemiesAlive and enemiesKilled sitting
//    in it as static fields. Write the small class that holds a copy of
//    those three numbers, and you have the beginning of a save file.
// =====================================================================

// [System.Serializable] is what gives JsonUtility permission to look
// inside one of your classes when it is used as a FIELD of another one,
// the way DemoLoadout is used below. Leave it off and that nested object
// is simply absent from the text -- no error, no warning. (At the top
// level, ToJson reads public fields with or without it; the attribute is
// the habit that stops the nested case biting you later.)
[System.Serializable]
public class DemoLoadout
{
    public string weaponName;
    public int damage;
}

[System.Serializable]
public class DemoSaveData
{
    // These three are public fields. They serialize.
    public string playerName;
    public int score;
    public List<string> inventory = new List<string>();

    // A nested serializable class also serializes.
    public DemoLoadout loadout = new DemoLoadout();

    // Generic list of additional classes to future proof save files
    

    // A PROPERTY does not serialize. JsonUtility only looks at fields.
    // This is the single most common surprise of the night.
    public int ScoreTimesTen { get { return score * 10; } }

    // A private field does not serialize either -- unless you ask, with
    // [SerializeField]. Watch which of these two shows up in the text.
    private int secretCounter = 7;

    [SerializeField]
    private int askedForCounter = 42;

    public void BumpPrivates()
    {
        secretCounter++;
        askedForCounter++;
    }

    public string PrivateReport()
    {
        return "secretCounter=" + secretCounter
            + "   askedForCounter=" + askedForCounter;
    }
}

public class Demo02_JsonRoundTrip : MonoBehaviour
{
    private DemoSaveData data;
    private string json = "(nothing saved yet)";
    private int nextItem = 1;

    private GUIStyle box;
    private GUIStyle button;
    private GUIStyle label;
    private GUIStyle mono;

    void Awake()
    {
        Debug.Log("--- Demo 2: an object, and the text it turns into ---");
        MakeFreshData();
    }

    private void MakeFreshData()
    {
        data = new DemoSaveData();
        data.playerName = "Ada";
        data.score = 120;
        data.inventory.Add("Pistol");
        data.loadout.weaponName = "Pistol";
        data.loadout.damage = 10;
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
            button.fontSize = 17;
            button.padding = new RectOffset(12, 12, 9, 9);

            label = new GUIStyle(GUI.skin.label);
            label.fontSize = 17;

            mono = new GUIStyle(GUI.skin.label);
            mono.fontSize = 16;
            mono.wordWrap = true;
        }

        GUILayout.BeginArea(new Rect(24, 24, 480, 640));

        GUILayout.Label("THE OBJECT, right now", box);
        GUILayout.Space(8);
        GUILayout.Label("playerName:  " + data.playerName, label);
        GUILayout.Label("score:       " + data.score, label);
        GUILayout.Label("inventory:   " + data.inventory.Count + " items", label);
        for (int i = 0; i < data.inventory.Count; i++)
        {
            GUILayout.Label("    - " + data.inventory[i], label);
        }
        GUILayout.Label("loadout:     " + data.loadout.weaponName
            + " / " + data.loadout.damage, label);
        GUILayout.Space(6);
        GUILayout.Label("ScoreTimesTen (property):  " + data.ScoreTimesTen, label);
        GUILayout.Label(data.PrivateReport(), label);

        GUILayout.Space(14);

        if (GUILayout.Button("Change the object (+10 score, +1 item)", button))
        {
            data.score = data.score + 10;
            data.inventory.Add("Item " + nextItem);
            nextItem++;
            data.BumpPrivates();
        }

        if (GUILayout.Button("1. SAVE  -- object to text", button))
        {
            // Pretty-printed so the room can read it from the back.
            json = JsonUtility.ToJson(data, true);
            Debug.Log("Saved:\n" + json);
        }

        if (GUILayout.Button("2. WRECK the object", button))
        {
            data.playerName = "???";
            data.score = 0;
            data.inventory.Clear();
            data.loadout.weaponName = "nothing";
            data.loadout.damage = 0;
            Debug.Log("Object wrecked. The TEXT is untouched.");
        }

        if (GUILayout.Button("3. LOAD  -- text back to object", button))
        {
            if (json == "(nothing saved yet)")
            {
                Debug.Log("Press SAVE first -- there is no text to load.");
            }
            else
            {
                data = JsonUtility.FromJson<DemoSaveData>(json);
                Debug.Log("Loaded. Score is " + data.score + " again.");
            }
        }

        GUILayout.EndArea();

        GUILayout.BeginArea(new Rect(528, 24, 470, 640));
        GUILayout.Label("THE TEXT", box);
        GUILayout.Space(8);
        GUILayout.Label(json, mono);
        GUILayout.EndArea();
    }
}
