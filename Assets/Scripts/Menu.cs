using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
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
}