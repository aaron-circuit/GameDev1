using System.Collections.Generic;
using UnityEngine;

// =====================================================================
//  DEMO 3 of 3  --  Unit 2, Lecture 8
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  WHAT YOU SHOULD SEE
//    One player dot drifting around, and four enemies chasing it in
//    four completely different ways. One loop drives all four.
//
//  THE ONE IDEA
//    A MOVEMENT METHOD is just an override of Move. The loop that
//    calls it does not change, does not ask what kind of enemy it has,
//    and does not grow an if-statement when you add a fifth one.
//
//        foreach (DemoMover m in movers) m.Move(playerPosition, dt);
//
//    That is Lecture 4's polymorphism carrying tonight's maths.
//
//  THEN: APPLY IT
//    Your project already has MeleeEnemy, ShooterEnemy, ExploderEnemy
//    and MachineGunEnemy, and they already override things. Give each
//    one a Move body and they stop being four names for the same
//    behaviour.
// =====================================================================

// ---------------------------------------------------------------- base
public abstract class DemoMover
{
    public string label;
    public Vector2 position;
    public float speed;

    protected DemoMover(string label, Vector2 start, float speed)
    {
        this.label = label;
        this.position = start;
        this.speed = speed;
    }

    // The movement method. Every subclass answers this differently, and
    // every one of them is two or three lines of maths.
    public abstract void Move(Vector2 playerPosition, float dt);

    public abstract string Explain();
}

// 1. CHASER -- walks straight at you and does not stop.
public class DemoChaser : DemoMover
{
    public DemoChaser(Vector2 start) : base("Chaser", start, 2.2f) { }

    public override void Move(Vector2 player, float dt)
    {
        position = Vector2.MoveTowards(position, player, speed * dt);
    }

    public override string Explain()
    {
        return "MoveTowards(position, player, speed * dt)";
    }
}

// 2. KEEPS ITS DISTANCE -- closes to firing range, then holds.
public class DemoSniper : DemoMover
{
    public float range = 4f;

    public DemoSniper(Vector2 start) : base("Sniper", start, 1.8f) { }

    public override void Move(Vector2 player, float dt)
    {
        float distance = Vector2.Distance(position, player);

        // Too far: close in. Too near: back off. Just right: stand still.
        if (distance > range + 0.3f)
        {
            position = Vector2.MoveTowards(position, player, speed * dt);
        }
        else if (distance < range - 0.3f)
        {
            position = Vector2.MoveTowards(position, player, -speed * dt);
        }
    }

    public override string Explain()
    {
        return "Distance(), then MoveTowards forwards or backwards";
    }
}

// 3. ORBITER -- circles the player with Cos and Sin.
public class DemoOrbiter : DemoMover
{
    private float angle;
    public float radius = 3f;

    public DemoOrbiter(Vector2 start) : base("Orbiter", start, 1.6f) { }

    public override void Move(Vector2 player, float dt)
    {
        angle += speed * dt;

        // Cos across, Sin up. That pair is a circle, every time.
        Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        position = player + offset;
    }

    public override string Explain()
    {
        return "player + (Cos(a), Sin(a)) * radius";
    }
}

// 4. BOBBER -- drifts in, bobbing as it comes.
public class DemoBobber : DemoMover
{
    private float t;
    public float bobHeight = 0.8f;
    public float bobSpeed = 4f;

    public DemoBobber(Vector2 start) : base("Bobber", start, 1.2f) { }

    public override void Move(Vector2 player, float dt)
    {
        t += dt;

        Vector2 flat = Vector2.MoveTowards(
            new Vector2(position.x, player.y), player, speed * dt);

        position = new Vector2(flat.x, flat.y + Mathf.Sin(t * bobSpeed) * bobHeight);
    }

    public override string Explain()
    {
        return "MoveTowards, then + Sin(t) on the y";
    }
}

// ---------------------------------------------------------------- driver
public class Demo03_MoveMethods : MonoBehaviour
{
    private List<DemoMover> movers = new List<DemoMover>();
    private List<Transform> dots = new List<Transform>();

    [Header("Change these while it is playing")]
    [Range(0.5f, 6f)] public float chaserSpeed = 2.2f;
    [Range(0.5f, 6f)] public float sniperSpeed = 1.8f;
    [Range(1f, 8f)] public float sniperRange = 4f;
    [Range(0.2f, 5f)] public float orbiterSpeed = 1.6f;
    [Range(1f, 6f)] public float orbiterRadius = 3f;
    [Range(0.2f, 4f)] public float bobHeight = 0.8f;

    private Transform player;
    private float playerT;
    private bool playing = true;

    private GUIStyle box, button, label, small;

    void Awake()
    {
        Debug.Log("--- Demo 3: four movement methods, one loop ---");

        DemoScene.SetUpCamera(6f);

        player = DemoScene.MakeDot("Player", new Color(1f, 1f, 1f), 0.9f).transform;

        Add(new DemoChaser(new Vector2(-7f, 3f)),  new Color(1.00f, 0.45f, 0.25f));
        Add(new DemoSniper(new Vector2(7f, 3f)),   new Color(0.45f, 0.70f, 1.00f));
        Add(new DemoOrbiter(new Vector2(-7f, -3f)), new Color(0.55f, 0.85f, 0.45f));
        Add(new DemoBobber(new Vector2(7f, -3f)),  new Color(0.85f, 0.60f, 1.00f));
    }

    private void Add(DemoMover m, Color c)
    {
        movers.Add(m);
        dots.Add(DemoScene.MakeDot(m.label, c, 0.75f).transform);
    }

    void Update()
    {
        if (!playing)
        {
            return;
        }

        // The player wanders on a slow figure of eight, so there is always
        // something to chase.
        playerT += Time.deltaTime * 0.5f;
        player.position = new Vector2(Mathf.Sin(playerT) * 4.5f,
                                      Mathf.Sin(playerT * 2f) * 2.2f);

        // Push the Inspector values into the movers every frame, so the
        // sliders change behaviour live.
        ((DemoChaser)movers[0]).speed = chaserSpeed;
        ((DemoSniper)movers[1]).speed = sniperSpeed;
        ((DemoSniper)movers[1]).range = sniperRange;
        ((DemoOrbiter)movers[2]).speed = orbiterSpeed;
        ((DemoOrbiter)movers[2]).radius = orbiterRadius;
        ((DemoBobber)movers[3]).bobHeight = bobHeight;

        Vector2 target = player.position;
        float dt = Time.deltaTime;

        // THE WHOLE POINT. One loop. No if. No switch. No type checks.
        for (int i = 0; i < movers.Count; i++)
        {
            movers[i].Move(target, dt);
            dots[i].position = movers[i].position;
        }
    }

    void OnGUI()
    {
        if (box == null)
        {
            box = new GUIStyle(GUI.skin.box);
            box.fontSize = 18; box.alignment = TextAnchor.UpperLeft;
            box.padding = new RectOffset(14, 14, 12, 12);
            button = new GUIStyle(GUI.skin.button);
            button.fontSize = 17; button.padding = new RectOffset(12, 12, 9, 9);
            label = new GUIStyle(GUI.skin.label); label.fontSize = 16;
            small = new GUIStyle(GUI.skin.label); small.fontSize = 15; small.wordWrap = true;
        }

        GUILayout.BeginArea(new Rect(20, 20, 560, 680));

        GUILayout.Label("FOUR MOVEMENT METHODS, ONE LOOP", box);
        GUILayout.Space(8);

        for (int i = 0; i < movers.Count; i++)
        {
            GUILayout.Label(movers[i].label.PadRight(9) + movers[i].Explain(), label);
        }

        GUILayout.Space(12);
        GUILayout.Label("The loop that drives all four:", label);
        GUILayout.Label("    foreach (DemoMover m in movers)\n"
                      + "        m.Move(playerPosition, dt);", label);

        GUILayout.Space(14);

        if (GUILayout.Button(playing ? "PAUSE" : "PLAY", button))
        {
            playing = !playing;
        }

        GUILayout.Space(10);
        GUILayout.Label(
            "Add a fifth enemy and that loop does not change. It never asks "
            + "what kind of mover it is holding -- which is why a new enemy "
            + "costs one class and nothing else.", small);

        GUILayout.EndArea();
    }
}
