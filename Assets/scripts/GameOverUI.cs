using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance;

    [Header("UI")]
    public GameObject popup;
    public TextMeshProUGUI resultText;

    [Header("Scenes")]
    public string menuSceneName = "SetupScene";

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        popup.SetActive(false);
    }

    // ---------- SHOW RESULT ----------

    public void ShowWin(bool whiteWon)
    {
        popup.SetActive(true);
        resultText.text = whiteWon ? "WHITE WON" : "BLACK WON";
    }

    public void ShowDraw()
    {
        popup.SetActive(true);
        resultText.text = "IT IS A DRAW";
    }

    public void ShowResult(string message)
    {
        popup.SetActive(true);
        resultText.text = message;
    }

    // ---------- BUTTONS ----------

    public void OnReplay()
    {
        popup.SetActive(false);

        // Reload SAME scene (restart game)
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnMainMenu()
    {
        popup.SetActive(false);
        SceneManager.LoadScene(menuSceneName);
    }
}
