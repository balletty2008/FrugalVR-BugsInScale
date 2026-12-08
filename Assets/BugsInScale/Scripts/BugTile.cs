using UnityEngine;

[RequireComponent(typeof(GazeSelectable))]
public class BugTile : MonoBehaviour
{
    public BugData data;
    public BugDisplay display;
    public Renderer background;
    public Color normalColor = Color.white;
    public Color selectedColor = new Color(1f, 0.9f, 0.4f);

    void Start()
    {
        GetComponent<GazeSelectable>().onSelect.AddListener(() => display.Show(this));
    }

    public void SetSelected(bool on)
    {
        if (background) background.material.color = on ? selectedColor : normalColor;
    }
}
