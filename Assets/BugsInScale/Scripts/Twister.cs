using UnityEngine;

// Rotates the target while the player keeps looking (after the dwell fills).
// You can replace this with your Project Part 3 twister.
[RequireComponent(typeof(GazeSelectable))]
public class Twister : MonoBehaviour
{
    public Transform target;
    public Vector3 axis = Vector3.up;
    public float degreesPerSecond = 45f;
    GazeSelectable gaze;

    void Awake()
    {
        gaze = GetComponent<GazeSelectable>();
        gaze.dwellTime = 0.8f;
    }

    void Update()
    {
        if (gaze.IsActivated && target)
            target.Rotate(axis, degreesPerSecond * Time.deltaTime, Space.World);
    }
}
