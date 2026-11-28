using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelMenu : MonoBehaviour
{
    public Button[] buttons;

    void Start()
    {
        var nm = NetworkManager.Singleton;
        bool online = nm != null && nm.IsListening;
        bool canPick = !online || nm.IsServer;   // only the host picks the level

        int unlockedLevel = PlayerPrefs.GetInt("UnlockedLevel", 1);

        for (int i = 0; i < buttons.Length; i++)
            buttons[i].interactable = canPick && i < unlockedLevel;   // no out-of-range possible
    }

    public void OpenLevel(int levelId)
    {
        string levelName = "Level" + levelId;
        var nm = NetworkManager.Singleton;

        if (nm != null && nm.IsListening)
        {
            if (!nm.IsServer) return;   // clients wait and get pulled along
            nm.SceneManager.LoadScene(levelName, LoadSceneMode.Single);
        }
        else
        {
            SceneManager.LoadScene(levelName);   // offline fallback for testing
        }
    }
}