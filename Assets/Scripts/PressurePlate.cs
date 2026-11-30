using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PressurePlate: NetworkBehaviour
{
    public NetworkVariable<bool> Pressed = new NetworkVariable<bool>(false);

    [SerializeField] SpriteRenderer sr;
    [SerializeField] Color offColor = Color.red;
    [SerializeField] Color onColor = Color.green;

    readonly HashSet<ulong> standing = new HashSet<ulong>();

    public override void OnNetworkSpawn()
    {
        Pressed.OnValueChanged += OnChanged;
        Show(Pressed.Value);
    }

    public override void OnNetworkDespawn() => Pressed.OnValueChanged -= OnChanged;

    void OnChanged(bool oldValue, bool newValue) => Show(newValue);
    void Show(bool on) { if (sr != null) sr.color = on ? onColor : offColor; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;
        var p = other.GetComponentInParent<PlayerController>();
        if (p == null) return;
        standing.Add(p.OwnerClientId);
        Pressed.Value = standing.Count > 0;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!IsServer) return;
        var p = other.GetComponentInParent<PlayerController>();
        if (p == null) return;
        standing.Remove(p.OwnerClientId);
        Pressed.Value = standing.Count > 0;
    }
}