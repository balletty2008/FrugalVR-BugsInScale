using UnityEngine;

[CreateAssetMenu(menuName = "Bugs In Scale/Bug Data")]
public class BugData : ScriptableObject
{
    public string bugName;
    [Tooltip("Real size of the model's LONGEST side, in millimetres")]
    public float longestSideMm = 10f;
    public string sizeText;
    public string habitat;
    public string danger;
    [TextArea] public string funFact;
    public Sprite pictureSprite;   // line drawing on the wall
    public Sprite habitatMap;      // world map with habitat in red
    public GameObject modelPrefab; // 3D bug model
}
