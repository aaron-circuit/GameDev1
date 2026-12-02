using UnityEngine;

// =====================================================================
//  DEMO 2 of 3  --  Unit 2, Lecture 8
//
//  HOW TO RUN
//    New scene, empty GameObject, drag this on, press Play.
//
//  WHAT YOU SHOULD SEE
//    Four dots racing to the same finish line, each moved by a
//    different piece of Mathf. They do not arrive together, and the
//    way each one travels is the point.
//
//  THE ONE IDEA
//    Mathf is a box of SHAPES OF CHANGE. Picking the right one is the
//    difference between movement that feels mechanical and movement
//    that feels good -- and it is usually a one-line change.
//
//      MoveTowards   constant speed, arrives exactly, stops
//      Lerp          eases in, never quite arrives
//      Sin           goes back and forth for ever
//      Clamp         goes wherever you like, inside a fence
//
//  THEN: APPLY IT
//    A chasing enemy wants MoveTowards. A camera following the player
//    wants Lerp. A floating pickup wants Sin. Health wants Clamp --
//    and your Health.cs has had one since Lecture 3.
// =====================================================================

public class Demo02_ShapesOfChange : MonoBehaviour
{
    private Transform moveTowards, lerp, sin, clamp;
    private Transform finishLine;

    [Header("Change these while it is playing")]
    [Range(1f, 7f)] public float goalX = 5f;
    [Range(0.5f, 8f)] public float speed = 2.5f;
    [Range(0.002f, 0.3f)] public float lerpFactor = 0.02f;
    [Range(0.5f, 6f)] public float sinHeight = 5f;
    [Range(0.2f, 6f)] public float sinSpeed = 1.5f;
    private float running;
    private bool playing;

    private GUIStyle box, button, label, small;

    void Awake()
    {
        Debug.Log("--- Demo 2: four shapes of change ---");

        DemoScene.SetUpCamera(5f);

        moveTowards = Row("MoveTowards", new Color(0.45f, 0.70f, 1.00f), 3f);
        lerp        = Row("Lerp",        new Color(1.00f, 0.45f, 0.25f), 1f);
        sin         = Row("Sin",         new Color(0.55f, 0.85f, 0.45f), -1f);
        clamp       = Row("Clamp",       new Color(0.85f, 0.60f, 1.00f), -3f);

        finishLine = DemoScene.MakeDot("Finish", new Color(1f, 1f, 1f, 0.5f), 0.35f).transform;
        finishLine.position = new Vector3(goalX, 0f, 0f);
        // finish line follows the Inspector value, see Update

        Reset();
    }

    private Transform Row(string name, Color c, float y)
    {
        GameObject go = DemoScene.MakeDot(name, c, 0.7f);
        go.transform.position = new Vector3(-6f, y, 0f);
        return go.transform;
    }

    void Update()
    {
        if (!playing)
        {
            return;
        }

        running += Time.deltaTime;
        finishLine.position = new Vector3(goalX, 0f, 0f);

        // 1. CONSTANT SPEED. Travels at exactly `speed` units a second and
        //    stops dead on the target. This is the one for chasing.
        moveTowards.position = Vector2.MoveTowards(
            moveTowards.position, new Vector2(goalX, 3f), speed * Time.deltaTime);

        // 2. EASING. Moves a FRACTION of the remaining gap every frame, so it
        //    starts fast and crawls at the end. Smooth, and never truly
        //    arrives. This is the one for cameras.
        lerp.position = Vector2.Lerp(
            lerp.position, new Vector2(goalX, 1f), lerpFactor);

        // 3. OSCILLATION. Sin goes between -1 and 1 for ever. Multiply to set
        //    how far, multiply the time to set how fast.

        float sinX = Mathf.Sin(running * sinSpeed);
        float sinY = Mathf.Cos(running * sinSpeed * 0.8f);

        sin.position = new Vector2(sinX * sinHeight, sinY * sinHeight);
        


        // 4. A FENCE. Moves at a constant speed but is not allowed out.
        float x = clamp.position.x + speed * Time.deltaTime;
        clamp.position = new Vector2(Mathf.Clamp(x, -6f, goalX), -3f);
    }

    private void Reset()
    {
        moveTowards.position = new Vector3(-6f, 3f, 0f);
        lerp.position = new Vector3(-6f, 1f, 0f);
        sin.position = new Vector3(-6f, -1f, 0f);
        clamp.position = new Vector3(-6f, -3f, 0f);
        running = 0f;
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
            small = new GUIStyle(GUI.skin.label); small.fontSize = 15; small.wordWrap = true;
        }

        GUILayout.BeginArea(new Rect(20, 20, 520, 680));

        GUILayout.Label("FOUR SHAPES OF CHANGE", box);
        GUILayout.Space(8);

        Line("MoveTowards", "constant speed, stops exactly on target",
            moveTowards.position.x);
        Line("Lerp", "a fraction of what is left, every frame",
            lerp.position.x);
        Line("Sin", "back and forth, for ever", sin.position.x);
        Line("Clamp", "constant speed, inside a fence", clamp.position.x);

        GUILayout.Space(12);
        GUILayout.Label("speed  " + speed.ToString("0.0"), label);
        speed = GUILayout.HorizontalSlider(speed, 0.5f, 8f);
        GUILayout.Label("lerp factor  " + lerpFactor.ToString("0.000"), label);
        lerpFactor = GUILayout.HorizontalSlider(lerpFactor, 0.002f, 0.2f);

        GUILayout.Space(14);

        if (GUILayout.Button(playing ? "PAUSE" : "PLAY", button))
        {
            playing = !playing;
        }

        if (GUILayout.Button("Reset to the start line", button))
        {
            Reset();
            playing = false;
        }

        GUILayout.Space(10);
        GUILayout.Label(
            "Watch the gap between the blue dot and the orange one. Blue "
            + "arrives and stops. Orange slows down for ever and never "
            + "quite gets there -- that is what 'a fraction of the gap' "
            + "means, and it is why Lerp feels smooth.", small);

        GUILayout.EndArea();
    }

    private void Line(string name, string what, float x)
    {
        GUILayout.Label(name.PadRight(13) + x.ToString("0.00").PadLeft(7)
            + "   " + what, label);
    }
}
