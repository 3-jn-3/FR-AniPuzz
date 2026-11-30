using System.Net;
using System.Net.Sockets;
using TMPro;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

public class IPDisplay : MonoBehaviour
{
    [SerializeField] TMP_Text ipText;

    void Update()
    {
        if (ipText == null) { Debug.LogError("IPDisplay: Ip Text slot is empty"); enabled = false; return; }

        var nm = NetworkManager.Singleton;
        if (nm == null) ipText.text = "No NetworkManager";
        else if (!nm.IsListening) ipText.text = "Not hosting yet";
        else if (nm.IsServer) ipText.text = "Your IP: " + GetLocalIP();
        else if (nm.IsConnectedClient)
        {
            var utp = nm.GetComponent<UnityTransport>();
            ipText.text = "Connected to: " + utp.ConnectionData.Address;
        }
        else ipText.text = "Connecting...";
    }

    static string GetLocalIP()
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            s.Connect("8.8.8.8", 65530);
            return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
        }
        catch { return "unknown"; }
    }
}