using TMPro;
using UnityEngine;

public class BugDisplay : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text bodyText;
    public SpriteRenderer mapRenderer;
    public Vector2 mapSize = new Vector2(0.65f, 0.45f);
    public Transform trueScalePoint;  // beside the hand
    public Transform enlargedPoint;   // rotates with the twisters
    public float enlargedSize = 0.25f;

    GameObject small, big;
    BugTile selected;

    public void Show(BugTile tile)
    {
        BugData d = tile.data;
        if (d == null) return;

        if (selected) selected.SetSelected(false);
        selected = tile;
        selected.SetSelected(true);

        titleText.text = d.bugName;
        bodyText.text = $"<b>Size:</b> {d.sizeText}\n<b>Home:</b> {d.habitat}\n<b>Careful?</b> {d.danger}\n\n{d.funFact}";
        mapRenderer.sprite = d.habitatMap;
        if (d.habitatMap) Fit(mapRenderer.transform, d.habitatMap, mapSize);

        if (small) Destroy(small);
        if (big) Destroy(big);
        enlargedPoint.localRotation = Quaternion.identity;
        small = Spawn(d, trueScalePoint, d.longestSideMm / 1000f, true);
        big = Spawn(d, enlargedPoint, enlargedSize, false);
    }

    public static void Fit(Transform t, Sprite s, Vector2 box)
    {
        Vector3 size = s.bounds.size;
        t.localScale = Vector3.one * Mathf.Min(box.x / size.x, box.y / size.y);
    }

    // Scales any model so its longest side is exactly 'metres'.
    // Spawn points must have scale 1,1,1.
    GameObject Spawn(BugData d, Transform point, float metres, bool onSurface)
    {
        var root = new GameObject(d.bugName);
        root.transform.SetParent(point, false);

        GameObject model;
        if (d.modelPrefab) model = Instantiate(d.modelPrefab, root.transform);
        else
        {
            model = GameObject.CreatePrimitive(PrimitiveType.Capsule); // placeholder
            Destroy(model.GetComponent<Collider>());
            model.transform.SetParent(root.transform, false);
            model.transform.localRotation = Quaternion.Euler(90, 0, 0);
            model.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
        }
        // Bug colliders would block the gaze ray
        foreach (var c in model.GetComponentsInChildren<Collider>()) c.enabled = false;

        var renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return root;
        Bounds b = renderers[0].bounds;
        foreach (var r in renderers) b.Encapsulate(r.bounds);

        float longest = Mathf.Max(b.size.x, b.size.y, b.size.z);
        float k = metres / longest;
        // Centre the model on the point; optionally sit its bottom on it
        Vector3 anchor = onSurface ? new Vector3(b.center.x, b.min.y, b.center.z) : b.center;
        Vector3 offset = model.transform.position - anchor;
        model.transform.localScale *= k;
        model.transform.position = root.transform.position + offset * k;
        return root;
    }
}
