using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Management;

public class DisableVR : MonoBehaviour
{
    private static DisableVR instance;
    private bool vrEnabled = false;

    private void Awake()
    {
        // keep only the first copy; duplicates from later ruler scenes are removed
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }

    private void Start()
    {
        if (instance != this) return;

        if (SceneManager.GetActiveScene().buildIndex <= 1)
        {
            DisableXR();
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("[DisableVR] scene loaded, index = " + scene.buildIndex);

        if (scene.buildIndex <= 1)
        {
            DisableXR();
            vrEnabled = false;
        }
        else
        {
            // ruler is finished: switch off the leftover ruler camera and listener
            Camera cam = GetComponent<Camera>();
            if (cam != null) cam.enabled = false;
            AudioListener al = GetComponent<AudioListener>();
            if (al != null) al.enabled = false;

            if (!vrEnabled)
            {
                StartCoroutine(StartXR());
                vrEnabled = true;
            }
        }
    }

    private void DisableXR()
    {
        if (XRGeneralSettings.Instance != null && XRGeneralSettings.Instance.Manager != null && XRGeneralSettings.Instance.Manager.isInitializationComplete)
        {
            XRGeneralSettings.Instance.Manager.StopSubsystems();
            XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        }
    }

    private System.Collections.IEnumerator StartXR()
    {
        Debug.Log("[DisableVR] StartXR begin");

        if (XRGeneralSettings.Instance == null || XRGeneralSettings.Instance.Manager == null)
            yield break;

        if (XRGeneralSettings.Instance.Manager.isInitializationComplete)
            yield break;

        yield return XRGeneralSettings.Instance.Manager.InitializeLoader();

        if (XRGeneralSettings.Instance.Manager.activeLoader != null)
        {
            XRGeneralSettings.Instance.Manager.StartSubsystems();
            yield return null;
            Google.XR.Cardboard.XRLoader.RecalculateRectangles(Screen.safeArea);
        }
    }
}