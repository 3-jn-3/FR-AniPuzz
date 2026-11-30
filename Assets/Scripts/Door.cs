using System.Collections.Generic;
using System.Linq;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : NetworkBehaviour
{
    [SerializeField] GameObject successPanel;
    [SerializeField] bool requireAllPlayers = true;

    readonly HashSet<ulong> inside = new HashSet<ulong>();
    bool loading;

    void OnTriggerEnter2D(Collider2D other)
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer || loading) return;

        var player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        inside.Add(player.OwnerClientId);
        CheckDoor();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || !nm.IsServer) return;

        var player = other.GetComponentInParent<PlayerController>();
        if (player != null) inside.Remove(player.OwnerClientId);
    }

    void CheckDoor()
    {
        var nm = NetworkManager.Singleton;
        int needed = requireAllPlayers ? nm.ConnectedClientsIds.Count : 1;
        if (inside.Count < needed) return;

        loading = true;

        ShowSuccessRpc();
    }

    [Rpc(SendTo.Everyone)]
    void ShowSuccessRpc()
    {
        successPanel.SetActive(true);
        PlayerController.LocalPaused = true;   // optional: stops everyone's input while the panel is up
    }

    public void OnContinueClicked()
    {
        var nm = NetworkManager.Singleton;
        if (!nm.IsServer) return;

        // unlock the next level, based on the current scene's name (Level1 -> 2, Level2 -> 3, ...)
        string digits = new string(SceneManager.GetActiveScene().name.Where(char.IsDigit).ToArray());
        if (int.TryParse(digits, out int current))
        {
            int next = current + 1;
            if (next > PlayerPrefs.GetInt("UnlockedLevel", 1))
            {
                PlayerPrefs.SetInt("UnlockedLevel", next);
                PlayerPrefs.Save();
            }
        }

        foreach (var p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            p.GetComponent<NetworkObject>().Despawn(true);

        nm.SceneManager.LoadScene("LevelMenu", LoadSceneMode.Single);
    }

}