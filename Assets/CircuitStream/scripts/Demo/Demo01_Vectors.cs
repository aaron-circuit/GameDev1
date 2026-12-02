using UnityEngine;

// =====================================================================
//  DEMO 1 of 3  --  Unit 2, Lecture 8
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  WHAT YOU SHOULD SEE
//    Two dots. The blue one is you, the orange one is where you are
//    going. The panel shows the four numbers that get you from one to
//    the other, and the STEP button takes exactly one step.
//
//  THE ONE IDEA
//    target - position = the direction from here to there.
//
//    That subtraction is the most useful line of maths in games. It
//    answers "which way do I go" for chasing, fleeing, aiming, shooting
//    and following, and it is the same line every time.
//
//  THEN: APPLY IT
//    Your PlayableObject.Move(float x, float y) takes two floats and
//    logs them. Those two floats are a Vector2. Tonight it gets a body.
// =====================================================================

public class Demo01_Vectors : MonoBehaviour
{
    [Header("Change these while it is playing")]
    [Range(0.5f, 12f)] public float speed = 3f;
    public Vector2 targetPosition = new Vector2(3f, 2f);
    public bool chaseContinuously;

    private Transform me;
    private Transform target;
    private int stepsTaken;

    private GUIStyle box, button, label, mono;

    void Awake()
    {
        Debug.Log("--- Demo 1: a vector is two numbers you can do arithmetic on ---");

        DemoScene.SetUpCamera(6f);
        me = DemoScene.MakeDot("Me", new Color(0.45f, 0.70f, 1f), 0.9f).transform;
        target = DemoScene.MakeDot("Target", new Color(1f, 0.45f, 0.25f), 0.9f).transform;

        me.position = new Vector3(-4f, -2f, 0f);
        target.position = targetPosition;
    }

    void Update()
    {
        // The Inspector drives the target, so dragging the values while
        // the game runs moves it live.
        //target.position = targetPosition;

        if (chaseContinuously)
        {
            Vector2 dir = (targetPosition - (Vector2)me.position).normalized;
            me.position = (Vector2)me.position + dir * speed * Time.deltaTime;
            target.position = (Vector2)target.position + dir * speed * 0.2f * Time.deltaTime;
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

            label = new GUIStyle(GUI.skin.label); label.fontSize = 17;
            mono = new GUIStyle(GUI.skin.label); mono.fontSize = 16; mono.wordWrap = true;
        }

        // ---- the four numbers, recomputed every frame ----
        Vector2 position = me.position;
        Vector2 goal = target.position;

        Vector2 toTarget = goal - position;              // 1. direction
        float distance = toTarget.magnitude;             // 2. how far
        Vector2 direction = toTarget.normalized;         // 3. direction only
        Vector2 step = direction * speed * Time.deltaTime; // 4. one frame of travel

        GUILayout.BeginArea(new Rect(20, 20, 470, 640));

        GUILayout.Label("THE FOUR NUMBERS", box);
        GUILayout.Space(8);

        GUILayout.Label("position           " + Fmt(position), label);
        GUILayout.Label("target             " + Fmt(goal), label);
        GUILayout.Space(6);
        GUILayout.Label("target - position  " + Fmt(toTarget), label);
        GUILayout.Label("   .magnitude      " + distance.ToString("0.00")
            + "   (how far)", label);
        GUILayout.Label("   .normalized     " + Fmt(direction)
            + "   (length " + direction.magnitude.ToString("0.0") + ")", label);
        GUILayout.Space(6);
        GUILayout.Label("step this frame    " + Fmt(step), label);
        GUILayout.Label("speed              " + speed.ToString("0.0"), label);

        GUILayout.Space(12);
        speed = GUILayout.HorizontalSlider(speed, 0.5f, 10f);

        GUILayout.Space(14);

        if (GUILayout.Button("STEP once  (one frame of movement)", button))
        {
            me.position = (Vector2)me.position + direction * speed * Time.deltaTime;
            stepsTaken++;
        }

        if (GUILayout.Button("Move the target somewhere new", button))
        {
            targetPosition = new Vector2(Random.Range(-6f, 6f), Random.Range(-3.5f, 3.5f));
        }

        chaseContinuously = GUILayout.Toggle(chaseContinuously, "  chase continuously", label);

        if (GUILayout.Button("Put me back", button))
        {
            me.position = new Vector3(-4f, -2f, 0f);
            stepsTaken = 0;
        }

        GUILayout.Space(10);
        GUILayout.Label("steps taken: " + stepsTaken, label);

        GUILayout.EndArea();

        // ---- the line that matters, drawn where they can see it ----
        GUILayout.BeginArea(new Rect(Screen.width - 430, 20, 410, 200));
        GUILayout.Label("THE LINE", box);
        GUILayout.Space(8);
        GUILayout.Label("Vector2 toTarget = target - position;\n"
            + "Vector2 direction = toTarget.normalized;\n"
            + "position += direction * speed * Time.deltaTime;", mono);
        GUILayout.Space(8);
        GUILayout.Label(distance < 0.15f
            ? "ARRIVED."
            : "still " + distance.ToString("0.0") + " away", label);
        GUILayout.EndArea();
    }

    private static string Fmt(Vector2 v)
    {
        return "(" + v.x.ToString("0.00") + ", " + v.y.ToString("0.00") + ")";
    }
}
