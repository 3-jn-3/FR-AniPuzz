using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyManager : NetworkBehaviour
{
    public static Dictionary<ulong, int> Choices = new Dictionary<ulong, int>();

    // index = animal (0-3), value = clientId who took it, -1 = free
    public NetworkList<long> Taken;
    public NetworkVariable<int> PlayerCount = new NetworkVariable<int>(0);

    void Awake() => Taken = new NetworkList<long>();

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        Choices.Clear();
        for (int i = 0; i < 4; i++) Taken.Add(-1);

        NetworkManager.Singleton.OnClientConnectedCallback += OnConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnDisconnected;
        PlayerCount.Value = NetworkManager.Singleton.ConnectedClientsIds.Count;
    }

    public override void OnNetworkDespawn()
    {
        if (IsServer && NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnDisconnected;
        }
    }

    void OnConnected(ulong id) =>
        PlayerCount.Value = NetworkManager.Singleton.ConnectedClientsIds.Count;

    void OnDisconnected(ulong id)
    {
        Release(id);
        PlayerCount.Value = NetworkManager.Singleton.ConnectedClientsIds.Count;
    }

    void Release(ulong id)
    {
        for (int i = 0; i < Taken.Count; i++)
            if (Taken[i] == (long)id) Taken[i] = -1;
        Choices.Remove(id);
    }

    [Rpc(SendTo.Server)]
    public void ChooseAnimalRpc(int animal, RpcParams rpc = default)
    {
        ulong id = rpc.Receive.SenderClientId;
        if (animal < 0 || animal > 3) return;
        if (Taken[animal] != -1 && Taken[animal] != (long)id) return;
        Release(id);
        Taken[animal] = (long)id;
        Choices[id] = animal;
    }

    public bool CanStart() =>
        IsServer &&
        NetworkManager.Singleton.ConnectedClientsIds.Count == 4 &&
        Choices.Count == 4;

    public void StartGame()
    {
        if (!CanStart()) return;
        NetworkManager.Singleton.SceneManager.LoadScene("LevelMenu", LoadSceneMode.Single);
    }
}