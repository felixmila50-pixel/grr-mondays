using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MobileUiFix : MonoBehaviour
{
    private int lastW;
    private int lastH;
    private float timer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (!TouchInput.IsMobile || FindObjectOfType<MobileUiFix>() != null)
        {
            return;
        }
        GameObject go = new GameObject("MobileUiFix");
        DontDestroyOnLoad(go);
        go.AddComponent<MobileUiFix>();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        timer = 0f;
    }

    private void Update()
    {
        timer -= Time.unscaledDeltaTime;
        if (timer <= 0f || Screen.width != lastW || Screen.height != lastH)
        {
            timer = 1f;
            lastW = Screen.width;
            lastH = Screen.height;
            Apply();
        }
    }

    private static bool IsGameplayScene()
    {
        string n = SceneManager.GetActiveScene().name;
        return n.StartsWith("School") || n == "TestRoom" || n == "Secret";
    }

    private static void Apply()
    {
        if (!IsGameplayScene())
        {
            return;
        }
        CanvasScaler[] scalers = FindObjectsOfType<CanvasScaler>(true);
        foreach (CanvasScaler cs in scalers)
        {
            if (cs.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize && cs.screenMatchMode != CanvasScaler.ScreenMatchMode.Expand)
            {
                cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            }
        }
    }
}
