using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class ConnectUI : MonoBehaviour
{
    [SerializeField] TMP_InputField ipField;

    void Start()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) { Debug.LogError("No NetworkManager. Start Play from the MainMenu scene."); return; }
        nm.NetworkConfig.ConnectionApproval = true;
        nm.ConnectionApprovalCallback = Approve;
    }

    void Approve(NetworkManager.ConnectionApprovalRequest req,
                 NetworkManager.ConnectionApprovalResponse res)
    {
        res.Approved = NetworkManager.Singleton.ConnectedClientsIds.Count < 4;
        res.CreatePlayerObject = false;   // players spawn when the level loads
        if (!res.Approved) res.Reason = "Game is full";
    }

    public void OnHostClicked()
    {
        var nm = NetworkManager.Singleton;
        if (nm.IsListening) return;
        nm.GetComponent<UnityTransport>().SetConnectionData("127.0.0.1", 7777, "0.0.0.0");
        nm.StartHost();
    }

    public void OnJoinClicked()
    {
        var nm = NetworkManager.Singleton;
        if (nm.IsListening) return;
        string ip = string.IsNullOrWhiteSpace(ipField.text) ? "127.0.0.1" : ipField.text.Trim();
        nm.GetComponent<UnityTransport>().SetConnectionData(ip, 7777);
        nm.StartClient();
    }

    public void OnPasteClicked() => ipField.text = GUIUtility.systemCopyBuffer.Trim();
}