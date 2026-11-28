using System.Net;
using System.Net.Sockets;
using TMPro;
using Unity.Netcode;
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
        else   // client
        {
            var utp = nm.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
            ipText.text = "Connected to: " + utp.ConnectionData.Address;
        }
    }

    static string GetLocalIP()
    {
        try
        {
            using var s = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, 0);
            s.Connect("8.8.8.8", 65530);   // nothing is sent, it just picks your network adapter
            return ((IPEndPoint)s.LocalEndPoint).Address.ToString();
        }
        catch { return "unknown"; }
    }
}