using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSpawner : NetworkBehaviour
{
    [SerializeField] GameObject playerPrefab;
    [SerializeField] Transform[] spawnPoints;   // 4 entries

    public override void OnNetworkSpawn()
    {
        if (IsServer) NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnLoaded;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnLoaded;
    }

    void OnLoaded(string scene, LoadSceneMode mode, List<ulong> completed, List<ulong> timedOut)
    {
        Debug.Log("LevelSpawner: spawning for " + completed.Count + " clients");

        int i = 0;
        foreach (ulong id in completed)
        {
            int animal = LobbyManager.Choices.TryGetValue(id, out int a) ? a : i;

            // these 4 lines are the new part
            var go = Instantiate(playerPrefab, spawnPoints[i].position, Quaternion.identity);
            go.GetComponent<PlayerController>().SetSpawnServer(spawnPoints[i].position);
            go.GetComponent<PlayerCharacter>().SetCharacterServer(animal);
            go.GetComponent<NetworkObject>().SpawnAsPlayerObject(id);

            i++;
        }
    }

    public void DevSpawn()
    {
        if (!IsServer) return;
        if (FindObjectsByType<PlayerController>(FindObjectsSortMode.None).Length > 0) return;   // already spawned
        OnLoaded(gameObject.scene.name, LoadSceneMode.Single,
                 new List<ulong>(NetworkManager.Singleton.ConnectedClientsIds), new List<ulong>());
    }
}