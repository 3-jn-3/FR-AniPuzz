using Unity.Netcode;
using UnityEngine;

public class checker : MonoBehaviour
{
    [SerializeField] GameObject playerPrefab;
    bool logged;

    void Update()
    {
        var nm = NetworkManager.Singleton;
        if (logged || nm == null || !nm.IsListening) return;
        logged = true;
        Debug.Log($"[PrefabCheck] host={nm.IsServer} registered={nm.NetworkConfig.Prefabs.Contains(playerPrefab)}");
    }
}
