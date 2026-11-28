using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject panel;   // the pause panel (starts disabled)

    void Start()
    {
        PlayerController.LocalPaused = false;
        panel.SetActive(false);
    }

    void OnDestroy() => PlayerController.LocalPaused = false;

    void Update()
    {
        bool pressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (pressed) SetPaused(!panel.activeSelf);
    }

    public void SetPaused(bool paused)
    {
        panel.SetActive(paused);
        PlayerController.LocalPaused = paused;
    }

    public void OnResumeClicked() => SetPaused(false);

    public void OnLeaveClicked()
    {
        PlayerController.LocalPaused = false;
        var nm = NetworkManager.Singleton;
        if (nm != null)
        {
            nm.Shutdown();
            Destroy(nm.gameObject);   // a fresh one is created when MainMenu loads
        }
        SceneManager.LoadScene("MainMenu");
    }

    public void LevelMenu()
    {
        SceneManager.LoadScene("LevelMenu");
    }
}