using UnityEngine;

public class HomeScreen : MonoBehaviour
{
    [Tooltip("The home page object (title, logo, button)")]
    public GameObject homeRoot;

    [Tooltip("Objects that are hidden while the home page is showing")]
    public GameObject[] hideWhileHome;

    void Start()
    {
        SetHome(true);
    }

    public void StartDiscovery()
    {
        SetHome(false);
    }

    public void ShowHome()
    {
        SetHome(true);
    }

    void SetHome(bool showHome)
    {
        if (homeRoot != null) homeRoot.SetActive(showHome);
        foreach (var go in hideWhileHome)
            if (go != null) go.SetActive(!showHome);
    }
}