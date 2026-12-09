using UnityEngine;
using UnityEngine.UI;

// Put on the Main Camera. Builds its own dot + filling ring.
public class GazeReticle : MonoBehaviour
{
    public float maxDistance = 5f;
    public float idleDistance = 1.5f;
    public Color ringColor = new Color(0.35f, 0.05f, 0.55f);

    Transform reticle;
    Image ring;
    GazeSelectable current;

    void Start()
    {
        var go = new GameObject("Reticle", typeof(Canvas));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 100;
        reticle = go.transform;
        reticle.SetParent(transform, false);
        ((RectTransform)reticle).sizeDelta = new Vector2(100, 100);

        MakeImage("Dot", MakeSprite(0f), Color.white, 18);
        ring = MakeImage("Ring", MakeSprite(0.7f), ringColor, 100);
        ring.type = Image.Type.Filled;
        ring.fillMethod = Image.FillMethod.Radial360;
        ring.fillOrigin = (int)Image.Origin360.Top;
        ring.fillAmount = 0f;
    }

    Image MakeImage(string name, Sprite sprite, Color color, float size)
    {
        var go = new GameObject(name, typeof(Image));
        go.transform.SetParent(reticle, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        img.rectTransform.sizeDelta = new Vector2(size, size);
        return img;
    }

    // Circle (inner = 0) or ring (inner > 0)
    static Sprite MakeSprite(float inner)
    {
        const int s = 128;
        var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
            {
                float r = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(s / 2f, s / 2f)) / (s / 2f);
                tex.SetPixel(x, y, r <= 1f && r >= inner ? Color.white : Color.clear);
            }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f));
    }

    void Update()
    {
        GazeSelectable target = null;
        float distance = idleDistance;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, maxDistance))
        {
            target = hit.collider.GetComponentInParent<GazeSelectable>();
            if (target != null && !target.enabled) target = null;
            distance = hit.distance * 0.95f;
        }

        if (target != current)
        {
            if (current != null) current.ResetGaze();
            current = target;
        }
        if (current != null) current.Gaze(Time.deltaTime);

        // Keep the same apparent size at any distance
        reticle.localPosition = Vector3.forward * distance;
        reticle.localScale = Vector3.one * (0.0004f * distance);
        ring.fillAmount = current != null && !current.IsActivated ? current.Progress : 0f;
    }
}
