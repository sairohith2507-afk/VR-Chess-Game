using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSelectionManager : MonoBehaviour
{
    // ---------- ENVIRONMENT SELECTION ----------

    public void LoadGarden()
    {
        SceneManager.LoadScene("garden");

    }

    public void LoadMisticRoom()
    {
        SceneManager.LoadScene("Mistic room");
    }

    public void LoadLibrary()
    {
        SceneManager.LoadScene("small Library");

    }
}