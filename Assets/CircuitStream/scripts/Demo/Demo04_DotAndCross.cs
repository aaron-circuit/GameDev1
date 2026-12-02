using UnityEngine;

// =====================================================================
//  DEMO 4 of 4  --  Unit 2, Lecture 8    DOT AND CROSS
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  HANDS ON -- change these IN THE INSPECTOR while it is playing:
//    Facing Degrees     which way the guard is looking
//    Cone Degrees       how wide its vision cone is
//    Target Distance    how far away the player is
//    Target Degrees     where the player is standing
//
//  THE TWO IDEAS
//    DOT  answers "is it in front of me?"   -> one number, -1 to 1
//    CROSS answers "is it left or right?"   -> sign of the z
//
//  WHY A GUARD
//    Every stealth game, every turret, every "enemy noticed you" is
//    these two lines. Nothing else is needed.
// =====================================================================

public class Demo04_DotAndCross : MonoBehaviour
{
    [Header("The guard")]
    [Range(0f, 360f)] public float facingDegrees = 0f;
    [Range(5f, 180f)] public float coneDegrees = 60f;

    [Header("The player")]
    [Range(0.5f, 8f)] public float targetDistance = 4f;
    [Range(0f, 360f)] public float targetDegrees = 35f;

    private Transform guard, player, nose;
    private GUIStyle box, label, big;

    void Awake()
    {
        Debug.Log("--- Demo 4: dot tells you in front, cross tells you which side ---");

        DemoScene.SetUpCamera(6f);

        guard = DemoScene.MakeDot("Guard", new Color(0.45f, 0.70f, 1f), 1.0f).transform;
        nose = DemoScene.MakeDot("Facing", new Color(1f, 1f, 1f, 0.8f), 0.35f).transform;
        player = DemoScene.MakeDot("Player", new Color(1f, 0.45f, 0.25f), 0.8f).transform;

        guard.position = Vector3.zero;
    }

    void Update()
    {
        // Where the guard is looking, as a direction of length 1.
        Vector2 facing = Degrees(facingDegrees);
        nose.position = (Vector2)guard.position + facing * 1.6f;

        // Where the player is standing.
        player.position = (Vector2)guard.position + Degrees(targetDegrees) * targetDistance;
    }

    private static Vector2 Degrees(float d)
    {
        // Degrees to a direction: this is the Cos/Sin circle again.
        float r = d * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(r), Mathf.Sin(r));
    }

    void OnGUI()
    {
        if (box == null)
        {
            box = new GUIStyle(GUI.skin.box);
            box.fontSize = 18; box.alignment = TextAnchor.UpperLeft;
            box.padding = new RectOffset(14, 14, 12, 12);
            label = new GUIStyle(GUI.skin.label); label.fontSize = 17;
            big = new GUIStyle(GUI.skin.label); big.fontSize = 22; big.fontStyle = FontStyle.Bold;
        }

        Vector2 facing = Degrees(facingDegrees);
        Vector2 toPlayer = (Vector2)player.position - (Vector2)guard.position;
        Vector2 dirToPlayer = toPlayer.normalized;

        // ---- THE TWO LINES THE WHOLE DEMO IS ABOUT ----
        float dot = Vector2.Dot(facing, dirToPlayer);
        float cross = Vector3.Cross(facing, dirToPlayer).z;

        // A dot of 1 is straight ahead, 0 is exactly beside, -1 is behind.
        // Turning the half-angle of the cone into a dot lets you compare
        // them directly -- no angles, no square roots.
        float coneDot = Mathf.Cos(coneDegrees * 0.5f * Mathf.Deg2Rad);
        bool seen = dot >= coneDot;

        GUILayout.BeginArea(new Rect(20, 20, 520, 640));

        GUILayout.Label("DOT  --  is it in front of me?", box);
        GUILayout.Space(6);
        GUILayout.Label("Vector2.Dot(facing, toPlayer.normalized)", label);
        GUILayout.Label("   = " + dot.ToString("0.000"), big);
        GUILayout.Label(Describe(dot), label);

        GUILayout.Space(14);
        GUILayout.Label("CROSS  --  which side?", box);
        GUILayout.Space(6);
        GUILayout.Label("Vector3.Cross(facing, toPlayer.normalized).z", label);
        GUILayout.Label("   = " + cross.ToString("0.000"), big);
        GUILayout.Label(cross > 0.001f ? "positive  ->  on the LEFT"
            : cross < -0.001f ? "negative  ->  on the RIGHT"
            : "zero  ->  dead ahead or dead behind", label);

        GUILayout.Space(14);
        GUILayout.Label("THE GUARD", box);
        GUILayout.Space(6);
        GUILayout.Label("cone " + coneDegrees.ToString("0") + " degrees  needs dot >= "
            + coneDot.ToString("0.000"), label);
        GUILayout.Label(seen ? "SPOTTED YOU" : "has not seen you", big);

        GUILayout.Space(12);
        GUILayout.Label("Change Facing / Cone / Target in the Inspector\n"
            + "while this is running.", label);

        GUILayout.EndArea();
    }

    private static string Describe(float dot)
    {
        if (dot > 0.99f) return "1  ->  straight ahead";
        if (dot > 0.01f) return "positive  ->  somewhere in front";
        if (dot > -0.01f) return "0  ->  exactly beside, 90 degrees";
        if (dot > -0.99f) return "negative  ->  somewhere behind";
        return "-1  ->  directly behind";
    }
}
