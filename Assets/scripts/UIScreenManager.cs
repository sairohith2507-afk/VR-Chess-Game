using UnityEngine;

public class UIScreenManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject setup;
    public GameObject selection;
    public GameObject tutorials;

    void Start()
    {
        ShowSetup();
    }

    // ---------- SETUP BUTTONS ----------

    public void OnNewGame()
    {
        setup.SetActive(false);
        selection.SetActive(true);
        tutorials.SetActive(false);
    }

    public void OnTutorials()
    {
        setup.SetActive(false);
        selection.SetActive(false);
        tutorials.SetActive(true);
    }

    public void OnExit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // ---------- OPTIONAL BACK ----------

    public void ShowSetup()
    {
        setup.SetActive(true);
        selection.SetActive(false);
        tutorials.SetActive(false);
    }
}
