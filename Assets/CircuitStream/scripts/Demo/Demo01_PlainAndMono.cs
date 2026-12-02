using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  DEMO 1 of 3  --  Unit 2, Lecture 7
//
//  HOW TO RUN
//    File > New Scene. GameObject > Create Empty. Drag this script onto
//    it. Press Play. That is the whole setup.
//
//  WHAT YOU SHOULD SEE
//    A panel counting two things: how many plain C# objects are alive,
//    and how many MonoBehaviours are in the scene. The first number
//    climbs. The second one stays at 1, no matter how big the system
//    gets.
//
//  THE ONE IDEA
//    An object-oriented class system is just C#. Interfaces, abstract
//    classes, inheritance, polymorphism -- none of it needs Unity.
//    Unity is a DOOR into that system: something has to sit in the
//    scene, hear about frames, and call the first method. That is what
//    a MonoBehaviour is for, and you need far fewer of them than you
//    think.
//
//  THEN: APPLY IT
//    Open your own project and count. Every class you have written is
//    either a plain C# class or a MonoBehaviour. Make the list. Most
//    of your game is already on the plain side -- Enemy, Weapon,
//    Health, PowerUp, all of it -- and only GameManager, HUD and
//    LevelLoader need the door. That split is tonight's whole map.
// =====================================================================

// ---------------------------------------------------------------------
//  The class system. Not one line of this knows Unity exists, apart
//  from Debug.Log so you can watch it work.
// ---------------------------------------------------------------------

public interface IDemoDamageable
{
    string Name { get; }
    void TakeDamage(int amount);
    bool IsAlive();
}

public abstract class DemoActor : IDemoDamageable
{
    public string actorName;
    protected int health;

    public DemoActor(string actorName, int health)
    {
        this.actorName = actorName;
        this.health = health;
    }

    public string Name { get { return actorName; } }

    public bool IsAlive()
    {
        return health > 0;
    }

    public void TakeDamage(int amount)
    {
        health = health - amount;
        if (health < 0) { health = 0; }
        Debug.Log(actorName + " took " + amount + ", health now " + health);
    }

    // Each kind answers this its own way. This is the polymorphism you
    // already have in Enemy.GetScoreValue().
    public abstract string Describe();
}

public class DemoHero : DemoActor
{
    public DemoHero(string name) : base(name, 100) { }

    public override string Describe()
    {
        return "Hero " + actorName + " (" + health + " hp)";
    }
}

public class DemoGrunt : DemoActor
{
    public DemoGrunt(string name) : base(name, 30) { }

    public override string Describe()
    {
        return "Grunt " + actorName + " (" + health + " hp)";
    }
}

// Implements the contract and nothing else. No parent, no shared code.
// This is CargoPod, in eight lines.
public class DemoCrate : IDemoDamageable
{
    public string crateName;
    private int health = 20;

    public DemoCrate(string crateName) { this.crateName = crateName; }

    public string Name { get { return crateName; } }
    public bool IsAlive() { return health > 0; }

    public void TakeDamage(int amount)
    {
        health = health - amount;
        if (health < 0) { health = 0; }
        Debug.Log(crateName + " splinters, health now " + health);
    }
}

// ---------------------------------------------------------------------
//  The door. One MonoBehaviour. It owns the system and calls into it.
// ---------------------------------------------------------------------

public class Demo01_PlainAndMono : MonoBehaviour
{
    private List<IDemoDamageable> everything = new List<IDemoDamageable>();
    private int cratesMade;
    private GUIStyle box;
    private GUIStyle button;
    private GUIStyle label;

    void Awake()
    {
        Debug.Log("--- Demo 1: plain C# and the one door ---");
    }

    void Start()
    {
        everything.Add(new DemoHero("Ada"));
        everything.Add(new DemoGrunt("Grunt 1"));
        everything.Add(new DemoGrunt("Grunt 2"));
        Debug.Log("Three objects built. None of them is a MonoBehaviour.");
    }

    private void DamageEverything(int amount)
    {
        // One loop. One call. Every type answers it its own way, and this
        // method does not know or care which is which.
        for (int i = 0; i < everything.Count; i++)
        {
            everything[i].TakeDamage(amount);
        }
    }

    private int CountAlive()
    {
        int alive = 0;
        for (int i = 0; i < everything.Count; i++)
        {
            if (everything[i].IsAlive()) { alive++; }
        }
        return alive;
    }

    void OnGUI()
    {
        // GUI.skin is only valid inside OnGUI, so the styles are built here.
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
        }

        GUILayout.BeginArea(new Rect(24, 24, 620, 560));

        GUILayout.Label("DEMO 1  --  a class system, and one door into Unity", box);
        GUILayout.Space(10);

        GUILayout.Label("Plain C# objects alive:  " + CountAlive()
            + "  of  " + everything.Count, label);

        // The number that never moves.
        MonoBehaviour[] inScene = Object.FindObjectsByType<MonoBehaviour>(
            FindObjectsSortMode.None);
        GUILayout.Label("MonoBehaviours in this scene:  " + inScene.Length, label);

        GUILayout.Space(10);

        for (int i = 0; i < everything.Count; i++)
        {
            DemoActor actor = everything[i] as DemoActor;
            if (actor != null)
            {
                GUILayout.Label("   " + actor.Describe(), label);
            }
            else
            {
                GUILayout.Label("   Crate " + everything[i].Name
                    + (everything[i].IsAlive() ? "" : "  (gone)"), label);
            }
        }

        GUILayout.Space(14);

        if (GUILayout.Button("Damage everything (one loop, one call)", button))
        {
            DamageEverything(10);
        }

        if (GUILayout.Button("Add a crate (contract only, no parent)", button))
        {
            cratesMade++;
            everything.Add(new DemoCrate("Crate " + cratesMade));
            Debug.Log("Added a crate. Still one MonoBehaviour in the scene.");
        }

        if (GUILayout.Button("Add a grunt (inherits DemoActor)", button))
        {
            everything.Add(new DemoGrunt("Grunt " + (everything.Count + 1)));
            Debug.Log("Added a grunt. Still one MonoBehaviour in the scene.");
        }

        GUILayout.EndArea();
    }
}
