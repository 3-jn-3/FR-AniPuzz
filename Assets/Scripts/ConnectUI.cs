using System.Net;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class ConnectUI : MonoBehaviour
{
    [SerializeField] TMP_InputField ipField;

    void Start()
    {
        if (ipField != null && (string.IsNullOrWhiteSpace(ipField.text) || ipField.text.Trim() == "Hah"))
        {
            ipField.text = "127.0.0.1";
        }

        var nm = NetworkManager.Singleton;
        if (nm == null) { Debug.LogError("No NetworkManager. Start Play from the MainMenu scene."); return; }
        nm.NetworkConfig.ConnectionApproval = true;
        nm.ConnectionApprovalCallback = Approve;
    }

    void Approve(NetworkManager.ConnectionApprovalRequest req,
                 NetworkManager.ConnectionApprovalResponse res)
    {
        res.Approved = NetworkManager.Singleton.ConnectedClientsIds.Count < 4;
        res.CreatePlayerObject = false;
        if (!res.Approved) res.Reason = "Game is full";
    }

    public void OnHostClicked()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || nm.IsListening) return;
        nm.GetComponent<UnityTransport>().SetConnectionData("127.0.0.1", 7777, "0.0.0.0");
        nm.StartHost();
    }

    public void OnJoinClicked()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null || nm.IsListening) return;

        string raw = ipField != null ? ipField.text.Trim() : "";
        string ip = string.IsNullOrEmpty(raw) ? "127.0.0.1" : raw;

        if (ip != "localhost" && !IPAddress.TryParse(ip, out _))
        {
            Debug.LogWarning($"Invalid IP address: '{ip}'");
            return;
        }

        nm.GetComponent<UnityTransport>().SetConnectionData(ip, 7777);
        nm.StartClient();
    }

    public void OnPasteClicked()
    {
        if (ipField != null) ipField.text = GUIUtility.systemCopyBuffer.Trim();
    }
}