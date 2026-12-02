using UnityEngine;

// =====================================================================
//  Shared setup for the three Lecture 8 demos.
//
//  Copy the WHOLE Demos folder into a project, not a single file --
//  all three demos use this one.
//
//  It exists so each demo can build its own little 2D scene at runtime:
//  no prefabs, no sprites to import, no Inspector wiring. Nothing in
//  here is the lesson; it is stage dressing.
// =====================================================================

public static class DemoScene
{
    /// Makes sure there is an orthographic 2D camera looking at the origin.
    public static void SetUpCamera(float size)
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
        }

        cam.orthographic = true;
        cam.orthographicSize = size;
        cam.transform.position = new Vector3(0f, 0f, -10f);
        cam.transform.rotation = Quaternion.identity;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.13f, 0.12f, 0.16f);
    }

    /// A round sprite dot, built from a texture made in code.
    public static GameObject MakeDot(string name, Color colour, float size)
    {
        GameObject go = new GameObject(name);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = CircleSprite();
        sr.color = colour;

        go.transform.localScale = Vector3.one * size;
        return go;
    }

    private static Sprite cachedCircle;

    private static Sprite CircleSprite()
    {
        if (cachedCircle != null)
        {
            return cachedCircle;
        }

        const int R = 32;
        Texture2D tex = new Texture2D(R, R, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 centre = new Vector2(R * 0.5f - 0.5f, R * 0.5f - 0.5f);

        for (int y = 0; y < R; y++)
        {
            for (int x = 0; x < R; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), centre);
                // A soft edge, so the dot does not look like a staircase.
                float a = Mathf.Clamp01((R * 0.5f - 1f) - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }

        tex.Apply();

        cachedCircle = Sprite.Create(tex, new Rect(0, 0, R, R), new Vector2(0.5f, 0.5f), R);
        return cachedCircle;
    }
}
