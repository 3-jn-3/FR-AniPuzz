using Unity.Netcode;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : NetworkBehaviour
{
    // Go to Host/Join lobby after clicking play
    public void OnPlayClicked() => SceneManager.LoadScene("Lobby");

    // stuff for audio sliders
    public AudioMixer audioMixer;
    public Slider mastervol, musicvol, sfxvol;
    public void ChangeMasterVolume ()
    {
        audioMixer.SetFloat("master", mastervol.value);
    }
    public void ChangeMusicVolume ()
    {
        audioMixer.SetFloat("music", musicvol.value);
    }
    public void ChangeSFXVolume ()
    {
        audioMixer.SetFloat("sfx", sfxvol.value);
    }

    // stuff for graphics settings
    public void SetQuality (int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    // Quit the game
    public void QuitGame()
    {
        Application.Quit();
    }

    public void OnRetryClicked()
    {
        if (!IsSpawned) return;
        RetryRpc();
    }

    [Rpc(SendTo.Server)]
    void RetryRpc()
    {
        foreach (var p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            p.GetComponent<NetworkObject>().Despawn(true);

        NetworkManager.SceneManager.LoadScene(gameObject.scene.name, LoadSceneMode.Single);
    }
}