using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Door : MonoBehaviour
{
    [SerializeField] string nextScene = "Level2";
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

        // remove the old players so the next level's LevelSpawner can spawn fresh ones
        foreach (var p in FindObjectsByType<PlayerController>(FindObjectsSortMode.None))
            p.GetComponent<NetworkObject>().Despawn(true);

        nm.SceneManager.LoadScene(nextScene, LoadSceneMode.Single);
    }

    void UnlockNewLevel()
    {
        if(SceneManager.GetActiveScene().buildIndex >= PlayerPrefs.GetInt("ReachedIndex"))
        {
            PlayerPrefs.SetInt("ReachedIndex", SceneManager.GetActiveScene().buildIndex + 1);
            PlayerPrefs.SetInt("UnlockedLevels", PlayerPrefs.GetInt("UnlockedLevel", 1) + 1);
            PlayerPrefs.Save();
        }
    }

}