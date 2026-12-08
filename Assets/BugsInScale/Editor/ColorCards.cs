using UnityEditor;
using UnityEngine;

public static class ColorCards
{
    [MenuItem("Bugs In Scale/Color Cards")]
    static void Run()
    {
        var wall = GameObject.Find("PictureWall");
        if (!wall) { Debug.LogError("PictureWall not found (it must be active)."); return; }

        Color[] colors =
        {
            new Color(1.00f, 0.80f, 0.80f), new Color(1.00f, 0.90f, 0.75f), new Color(1.00f, 1.00f, 0.75f),
            new Color(0.80f, 1.00f, 0.80f), new Color(0.75f, 1.00f, 0.95f), new Color(0.75f, 0.90f, 1.00f),
            new Color(0.85f, 0.80f, 1.00f), new Color(1.00f, 0.80f, 0.95f), new Color(0.90f, 0.90f, 0.90f),
        };

        var tiles = wall.GetComponentsInChildren<BugTile>(true);
        for (int i = 0; i < tiles.Length; i++)
        {
            var c = colors[i % colors.Length];
            tiles[i].normalColor = c;
            if (tiles[i].background)
            {
                var m = tiles[i].background.sharedMaterial;
                m.color = c;
                EditorUtility.SetDirty(m);
            }
            EditorUtility.SetDirty(tiles[i]);
        }
        Debug.Log("Colored " + tiles.Length + " cards. Save the scene.");
    }
}