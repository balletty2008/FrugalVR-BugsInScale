using UnityEngine;
using UnityEngine.Events;

// Put on any object with a Collider that can be selected by looking at it.
public class GazeSelectable : MonoBehaviour
{
    public float dwellTime = 1.5f;
    public UnityEvent onSelect = new UnityEvent();

    public bool IsActivated { get; private set; } // true after dwell, while still looked at
    public float Progress { get; private set; }   // 0..1, drives the reticle
    float timer;

    public void Gaze(float deltaTime)
    {
        timer += deltaTime;
        Progress = Mathf.Clamp01(timer / dwellTime);
        if (!IsActivated && Progress >= 1f)
        {
            IsActivated = true;
            onSelect.Invoke(); // fires once; look away and back to repeat
        }
    }

    public void ResetGaze() { timer = 0f; Progress = 0f; IsActivated = false; }
    void OnDisable() => ResetGaze();
}
